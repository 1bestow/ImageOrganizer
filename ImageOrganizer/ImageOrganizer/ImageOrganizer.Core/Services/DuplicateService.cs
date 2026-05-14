using System.Security.Cryptography;
using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using ImageOrganizer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageOrganizer.Core.Services;

/// <summary>
/// 去重服务实现
/// </summary>
public class DuplicateService : IDuplicateService
{
    private readonly ImageOrganizerDbContext _context;
    private readonly ILogger<DuplicateService> _logger;

    public DuplicateService(ImageOrganizerDbContext context, ILogger<DuplicateService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<DuplicateGroup>> DetectDuplicatesAsync(double similarityThreshold = 0.95)
    {
        var images = await _context.Images.ToListAsync();
        var groups = new List<DuplicateGroup>();
        var processed = new HashSet<Guid>();

        foreach (var image1 in images)
        {
            if (processed.Contains(image1.Id)) continue;

            var group = new DuplicateGroup { Similarity = similarityThreshold };

            foreach (var image2 in images)
            {
                if (image1.Id == image2.Id) continue;
                if (processed.Contains(image2.Id)) continue;

                // 首先检查哈希是否相同
                if (image1.Hash == image2.Hash)
                {
                    if (!group.Images.Contains(image1))
                        group.Images.Add(image1);
                    group.Images.Add(image2);
                    processed.Add(image2.Id);
                }
                else
                {
                    // 计算感知哈希相似度
                    var similarity = await CalculateSimilarityAsync(image1.Id, image2.Id);
                    if (similarity >= similarityThreshold)
                    {
                        if (!group.Images.Contains(image1))
                            group.Images.Add(image1);
                        group.Images.Add(image2);
                        processed.Add(image2.Id);
                    }
                }
            }

            if (group.Images.Any())
            {
                groups.Add(group);
                processed.Add(image1.Id);
            }
        }

        // 保存到数据库
        _context.DuplicateGroups.AddRange(groups);
        await _context.SaveChangesAsync();

        return groups;
    }

    public async Task<double> CalculateSimilarityAsync(Guid imageId1, Guid imageId2)
    {
        var image1 = await _context.Images.FindAsync(imageId1);
        var image2 = await _context.Images.FindAsync(imageId2);

        if (image1 == null || image2 == null) return 0;

        // 如果哈希相同，完全相似
        if (image1.Hash == image2.Hash) return 1.0;

        try
        {
            // 使用感知哈希计算相似度
            var hash1 = await ComputePerceptualHashAsync(image1.FilePath);
            var hash2 = await ComputePerceptualHashAsync(image2.FilePath);

            var distance = HammingDistance(hash1, hash2);
            var similarity = 1.0 - (double)distance / 64; // 64位哈希

            return similarity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "计算相似度失败: {ImageId1}, {ImageId2}", imageId1, imageId2);
            return 0;
        }
    }

    public async Task<BatchOperationResult> RemoveDuplicatesAsync(Guid groupId, Guid keepImageId)
    {
        var result = new BatchOperationResult();

        var group = await _context.DuplicateGroups
            .Include(g => g.Images)
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group == null)
        {
            result.Errors.Add("重复组不存在");
            return result;
        }

        var toDelete = group.Images.Where(i => i.Id != keepImageId).ToList();
        result.TotalCount = toDelete.Count;

        foreach (var image in toDelete)
        {
            try
            {
                if (File.Exists(image.FilePath))
                {
                    File.Delete(image.FilePath);
                }
                if (image.ThumbnailPath != null && File.Exists(image.ThumbnailPath))
                {
                    File.Delete(image.ThumbnailPath);
                }

                _context.Images.Remove(image);
                result.SuccessCount++;
            }
            catch (Exception ex)
            {
                result.FailedCount++;
                result.Errors.Add($"{image.FileName}: {ex.Message}");
            }
        }

        _context.DuplicateGroups.Remove(group);
        await _context.SaveChangesAsync();

        return result;
    }

    public async Task<DuplicateGroup?> GetDuplicateGroupAsync(Guid groupId)
    {
        return await _context.DuplicateGroups
            .Include(g => g.Images)
            .FirstOrDefaultAsync(g => g.Id == groupId);
    }

    public async Task<IEnumerable<DuplicateGroup>> GetAllDuplicateGroupsAsync()
    {
        return await _context.DuplicateGroups
            .Include(g => g.Images)
            .ToListAsync();
    }

    private async Task<ulong> ComputePerceptualHashAsync(string filePath)
    {
        using var image = await Image.LoadAsync(filePath);
        using var resized = image.Clone(ctx => ctx
            .Resize(8, 8)
            .Grayscale());

        var pixels = new byte[64];
        resized.CopyPixelDataTo(pixels);

        var average = pixels.Average(p => p);
        var hash = 0ul;

        for (var i = 0; i < 64; i++)
        {
            if (pixels[i] > average)
            {
                hash |= 1ul << i;
            }
        }

        return hash;
    }

    private int HammingDistance(ulong hash1, ulong hash2)
    {
        var xor = hash1 ^ hash2;
        var distance = 0;
        while (xor != 0)
        {
            distance++;
            xor &= xor - 1;
        }
        return distance;
    }
}

/// <summary>
/// 备份服务实现
/// </summary>
public class BackupService : IBackupService
{
    private readonly ImageOrganizerDbContext _context;
    private readonly ILogger<BackupService> _logger;
    private readonly string _defaultBackupPath;

    public BackupService(ImageOrganizerDbContext context, ILogger<BackupService> logger)
    {
        _context = context;
        _logger = logger;
        _defaultBackupPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "ImageOrganizer", "Backups");
        Directory.CreateDirectory(_defaultBackupPath);
    }

    public async Task<string> CreateBackupAsync(string backupPath, CancellationToken cancellationToken = default)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupFileName = $"ImageOrganizer_Backup_{timestamp}.iobak";
        var fullPath = Path.Combine(backupPath, backupFileName);

        var images = await _context.Images
            .Include(i => i.Categories)
            .Include(i => i.Tags)
            .ToListAsync();

        var categories = await _context.Categories.ToListAsync();
        var tags = await _context.Tags.ToListAsync();
        var albums = await _context.Albums
            .Include(a => a.Images)
            .ToListAsync();

        var backupData = new
        {
            Version = "1.0",
            CreatedTime = DateTime.Now,
            Images = images,
            Categories = categories,
            Tags = tags,
            Albums = albums.Select(a => new { a.Id, a.Name, a.Description, a.CoverImageId, ImageIds = a.Images.Select(i => i.Id) })
        };

        var json = System.Text.Json.JsonSerializer.Serialize(backupData, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(fullPath, json, cancellationToken);

        _logger.LogInformation("创建备份: {Path}", fullPath);
        return fullPath;
    }

    public async Task<bool> RestoreBackupAsync(string backupFilePath, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = await File.ReadAllTextAsync(backupFilePath, cancellationToken);
            var backupData = System.Text.Json.JsonSerializer.Deserialize<BackupData>(json);

            if (backupData == null) return false;

            // 清空现有数据
            _context.Images.RemoveRange(_context.Images);
            _context.Categories.RemoveRange(_context.Categories);
            _context.Tags.RemoveRange(_context.Tags);
            _context.Albums.RemoveRange(_context.Albums);
            await _context.SaveChangesAsync(cancellationToken);

            // 恢复数据
            _context.Categories.AddRange(backupData.Categories);
            _context.Tags.AddRange(backupData.Tags);
            _context.Images.AddRange(backupData.Images);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("恢复备份: {Path}", backupFilePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "恢复备份失败: {Path}", backupFilePath);
            return false;
        }
    }

    public async Task<IEnumerable<BackupInfo>> GetBackupListAsync()
    {
        var backupDir = _defaultBackupPath;
        if (!Directory.Exists(backupDir))
            return Enumerable.Empty<BackupInfo>();

        var files = Directory.GetFiles(backupDir, "*.iobak");
        var result = new List<BackupInfo>();

        foreach (var file in files)
        {
            var fileInfo = new FileInfo(file);
            result.Add(new BackupInfo
            {
                FilePath = file,
                CreatedTime = fileInfo.CreationTime,
                Size = fileInfo.Length,
                ImageCount = await GetImageCountFromBackupAsync(file)
            });
        }

        return result.OrderByDescending(b => b.CreatedTime);
    }

    public Task<bool> DeleteBackupAsync(string backupFilePath)
    {
        try
        {
            if (File.Exists(backupFilePath))
            {
                File.Delete(backupFilePath);
                _logger.LogInformation("删除备份: {Path}", backupFilePath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除备份失败: {Path}", backupFilePath);
            return Task.FromResult(false);
        }
    }

    public async Task ConfigureAutoBackupAsync(bool enabled, string backupPath, int intervalDays)
    {
        // 保存配置到设置文件
        var settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ImageOrganizer", "settings.json");

        var settings = new
        {
            AutoBackupEnabled = enabled,
            BackupPath = backupPath,
            BackupIntervalDays = intervalDays
        };

        var json = System.Text.Json.JsonSerializer.Serialize(settings, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(settingsPath, json);
        _logger.LogInformation("配置自动备份: {Enabled}, {Path}, {Interval}天", enabled, backupPath, intervalDays);
    }

    private async Task<int> GetImageCountFromBackupAsync(string backupFilePath)
    {
        try
        {
            var json = await File.ReadAllTextAsync(backupFilePath);
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("Images", out var images))
            {
                return images.GetArrayLength();
            }
        }
        catch { }
        return 0;
    }

    private class BackupData
    {
        public string Version { get; set; } = "";
        public DateTime CreatedTime { get; set; }
        public List<ImageItem> Images { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();
    }
}
