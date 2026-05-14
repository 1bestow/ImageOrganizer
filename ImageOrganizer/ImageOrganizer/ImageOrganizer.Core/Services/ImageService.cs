using System.Security.Cryptography;
using System.Text;
using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using ImageOrganizer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Metadata;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

namespace ImageOrganizer.Core.Services;

/// <summary>
/// 图片服务实现
/// </summary>
public class ImageService : IImageService
{
    private readonly ImageOrganizerDbContext _context;
    private readonly ILogger<ImageService> _logger;
    private readonly string _thumbnailDirectory;

    public ImageService(ImageOrganizerDbContext context, ILogger<ImageService> logger)
    {
        _context = context;
        _logger = logger;
        _thumbnailDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), 
            "ImageOrganizer", "Thumbnails");
        Directory.CreateDirectory(_thumbnailDirectory);
    }

    public async Task<ImageItem> ImportImageAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fileInfo = new FileInfo(filePath);
        if (!fileInfo.Exists)
            throw new FileNotFoundException($"文件不存在: {filePath}");

        // 检查是否已导入
        var existing = await _context.Images.FirstOrDefaultAsync(i => i.FilePath == filePath, cancellationToken);
        if (existing != null)
            return existing;

        var imageItem = new ImageItem
        {
            FilePath = filePath,
            FileName = fileInfo.Name,
            FileSize = fileInfo.Length,
            CreatedTime = fileInfo.CreationTime,
            ModifiedTime = fileInfo.LastWriteTime,
            Format = fileInfo.Extension.TrimStart('.').ToUpper()
        };

        // 读取图片元数据
        await LoadImageMetadataAsync(imageItem, filePath);
        
        // 计算哈希
        imageItem.Hash = await CalculateHashAsync(filePath);

        // 生成缩略图
        imageItem.ThumbnailPath = await GenerateThumbnailAsync(imageItem.Id, 200);

        _context.Images.Add(imageItem);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("导入图片: {FileName}", imageItem.FileName);
        return imageItem;
    }

    public async Task<BatchOperationResult> ImportImagesAsync(IEnumerable<string> filePaths, CancellationToken cancellationToken = default)
    {
        var result = new BatchOperationResult();
        var pathList = filePaths.ToList();
        result.TotalCount = pathList.Count;

        foreach (var path in pathList)
        {
            try
            {
                await ImportImageAsync(path, cancellationToken);
                result.SuccessCount++;
            }
            catch (Exception ex)
            {
                result.FailedCount++;
                result.Errors.Add($"{path}: {ex.Message}");
                _logger.LogError(ex, "导入图片失败: {Path}", path);
            }
        }

        return result;
    }

    public async Task<ImageItem?> GetImageAsync(Guid id)
    {
        return await _context.Images
            .Include(i => i.Categories)
            .Include(i => i.Tags)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<IEnumerable<ImageItem>> GetAllImagesAsync()
    {
        return await _context.Images
            .Include(i => i.Categories)
            .Include(i => i.Tags)
            .OrderByDescending(i => i.CreatedTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<ImageItem>> SearchImagesAsync(ImageFilter filter)
    {
        var query = _context.Images.Include(i => i.Categories).Include(i => i.Tags).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            query = query.Where(i => i.FileName.Contains(filter.SearchText) || 
                                     (i.Description != null && i.Description.Contains(filter.SearchText)));
        }

        if (filter.CategoryIds != null && filter.CategoryIds.Any())
        {
            query = query.Where(i => i.Categories.Any(c => filter.CategoryIds.Contains(c.Id)));
        }

        if (filter.Tags != null && filter.Tags.Any())
        {
            query = query.Where(i => i.Tags.Any(t => filter.Tags.Contains(t.Name)));
        }

        if (filter.StartDate.HasValue)
        {
            query = query.Where(i => i.DateTaken >= filter.StartDate.Value || 
                                     (i.DateTaken == null && i.CreatedTime >= filter.StartDate.Value));
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(i => i.DateTaken <= filter.EndDate.Value || 
                                     (i.DateTaken == null && i.CreatedTime <= filter.EndDate.Value));
        }

        if (filter.MinRating.HasValue)
        {
            query = query.Where(i => i.Rating >= filter.MinRating.Value);
        }

        if (filter.IsFavorite.HasValue)
        {
            query = query.Where(i => i.IsFavorite == filter.IsFavorite.Value);
        }

        if (filter.Formats != null && filter.Formats.Any())
        {
            query = query.Where(i => filter.Formats.Contains(i.Format.ToLower()));
        }

        return await query.OrderByDescending(i => i.CreatedTime).ToListAsync();
    }

    public async Task<bool> UpdateImageAsync(ImageItem image)
    {
        var existing = await _context.Images.FindAsync(image.Id);
        if (existing == null) return false;

        _context.Entry(existing).CurrentValues.SetValues(image);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteImageAsync(Guid id, bool deleteFile = false)
    {
        var image = await _context.Images.FindAsync(id);
        if (image == null) return false;

        if (deleteFile && File.Exists(image.FilePath))
        {
            File.Delete(image.FilePath);
        }

        if (image.ThumbnailPath != null && File.Exists(image.ThumbnailPath))
        {
            File.Delete(image.ThumbnailPath);
        }

        _context.Images.Remove(image);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<BatchOperationResult> DeleteImagesAsync(IEnumerable<Guid> ids, bool deleteFile = false)
    {
        var result = new BatchOperationResult();
        var idList = ids.ToList();
        result.TotalCount = idList.Count;

        foreach (var id in idList)
        {
            try
            {
                await DeleteImageAsync(id, deleteFile);
                result.SuccessCount++;
            }
            catch (Exception ex)
            {
                result.FailedCount++;
                result.Errors.Add($"{id}: {ex.Message}");
            }
        }

        return result;
    }

    public async Task<bool> MoveToCategoryAsync(Guid imageId, Guid categoryId)
    {
        var image = await _context.Images.Include(i => i.Categories).FirstOrDefaultAsync(i => i.Id == imageId);
        var category = await _context.Categories.FindAsync(categoryId);

        if (image == null || category == null) return false;

        image.Categories.Clear();
        image.Categories.Add(category);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<BatchOperationResult> MoveToCategoryAsync(IEnumerable<Guid> imageIds, Guid categoryId)
    {
        var result = new BatchOperationResult();
        var idList = imageIds.ToList();
        result.TotalCount = idList.Count;

        foreach (var id in idList)
        {
            try
            {
                await MoveToCategoryAsync(id, categoryId);
                result.SuccessCount++;
            }
            catch (Exception ex)
            {
                result.FailedCount++;
                result.Errors.Add($"{id}: {ex.Message}");
            }
        }

        return result;
    }

    public async Task<bool> AddTagAsync(Guid imageId, string tagName)
    {
        var image = await _context.Images.Include(i => i.Tags).FirstOrDefaultAsync(i => i.Id == imageId);
        if (image == null) return false;

        var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Name == tagName);
        if (tag == null)
        {
            tag = new Tag { Name = tagName };
            _context.Tags.Add(tag);
        }

        if (!image.Tags.Contains(tag))
        {
            image.Tags.Add(tag);
            tag.UsageCount++;
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> RemoveTagAsync(Guid imageId, string tagName)
    {
        var image = await _context.Images.Include(i => i.Tags).FirstOrDefaultAsync(i => i.Id == imageId);
        if (image == null) return false;

        var tag = image.Tags.FirstOrDefault(t => t.Name == tagName);
        if (tag != null)
        {
            image.Tags.Remove(tag);
            tag.UsageCount--;
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<string> GenerateThumbnailAsync(Guid imageId, int size = 200)
    {
        var image = await _context.Images.FindAsync(imageId);
        if (image == null) throw new InvalidOperationException("图片不存在");

        var thumbnailPath = Path.Combine(_thumbnailDirectory, $"{imageId}.jpg");

        using var originalImage = await SixLabors.ImageSharp.Image.LoadAsync(image.FilePath);
        
        var (width, height) = CalculateThumbnailSize(originalImage.Width, originalImage.Height, size);
        
        using var thumbnail = originalImage.Clone(ctx => ctx.Resize(width, height));
        await thumbnail.SaveAsJpegAsync(thumbnailPath);

        image.ThumbnailPath = thumbnailPath;
        await _context.SaveChangesAsync();

        return thumbnailPath;
    }

    public async Task<string> CalculateHashAsync(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        using var sha256 = SHA256.Create();
        var hashBytes = await sha256.ComputeHashAsync(stream);
        return Convert.ToHexString(hashBytes);
    }

    private async Task LoadImageMetadataAsync(ImageItem imageItem, string filePath)
    {
        try
        {
            using var image = await SixLabors.ImageSharp.Image.LoadAsync(filePath);
            imageItem.Width = image.Width;
            imageItem.Height = image.Height;

            // 读取EXIF信息
            var directories = ImageMetadataReader.ReadMetadata(filePath);
            var exifIfd0Directory = directories.OfType<ExifIfd0Directory>().FirstOrDefault();
            var exifSubIfdDirectory = directories.OfType<ExifSubIfdDirectory>().FirstOrDefault();

            if (exifSubIfdDirectory != null)
            {
                var dateTaken = exifSubIfdDirectory.GetDateTime(ExifSubIfdDirectory.TagDateTimeOriginal);
                if (dateTaken.HasValue)
                    imageItem.DateTaken = dateTaken.Value;

                imageItem.CameraModel = exifSubIfdDirectory.GetDescription(ExifSubIfdDirectory.TagModel);
            }

            // 读取GPS信息
            var gpsDirectory = directories.OfType<GpsDirectory>().FirstOrDefault();
            if (gpsDirectory != null)
            {
                var location = gpsDirectory.GetGeoLocation();
                if (location != null)
                {
                    imageItem.Latitude = location.Latitude;
                    imageItem.Longitude = location.Longitude;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "读取图片元数据失败: {FilePath}", filePath);
        }
    }

    private (int width, int height) CalculateThumbnailSize(int originalWidth, int originalHeight, int maxSize)
    {
        if (originalWidth <= maxSize && originalHeight <= maxSize)
            return (originalWidth, originalHeight);

        double ratio = Math.Min((double)maxSize / originalWidth, (double)maxSize / originalHeight);
        return ((int)(originalWidth * ratio), (int)(originalHeight * ratio));
    }
}
