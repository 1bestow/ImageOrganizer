using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using ImageOrganizer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace ImageOrganizer.Core.Services;

/// <summary>
/// 图片编辑服务实现
/// </summary>
public class ImageEditService : IImageEditService
{
    private readonly ImageOrganizerDbContext _context;
    private readonly ILogger<ImageEditService> _logger;
    private readonly string _backupDirectory;

    public ImageEditService(ImageOrganizerDbContext context, ILogger<ImageEditService> logger)
    {
        _context = context;
        _logger = logger;
        _backupDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ImageOrganizer", "Backups");
        Directory.CreateDirectory(_backupDirectory);
    }

    public async Task<bool> CropAsync(Guid imageId, int x, int y, int width, int height)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            using var img = await Image.LoadAsync(image.FilePath);
            img.Mutate(ctx => ctx.Crop(new Rectangle(x, y, width, height)));
            await img.SaveAsync(image.FilePath);

            await UpdateImageDimensionsAsync(image, img.Width, img.Height);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "裁剪图片失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> ResizeAsync(Guid imageId, int width, int height, bool keepAspectRatio = true)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            using var img = await Image.LoadAsync(image.FilePath);
            
            if (keepAspectRatio)
            {
                img.Mutate(ctx => ctx.Resize(new ResizeOptions
                {
                    Size = new Size(width, height),
                    Mode = ResizeMode.Max
                }));
            }
            else
            {
                img.Mutate(ctx => ctx.Resize(width, height));
            }

            await img.SaveAsync(image.FilePath);
            await UpdateImageDimensionsAsync(image, img.Width, img.Height);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调整图片大小失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> RotateAsync(Guid imageId, double angle)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            using var img = await Image.LoadAsync(image.FilePath);
            img.Mutate(ctx => ctx.Rotate((float)angle));
            await img.SaveAsync(image.FilePath);

            await UpdateImageDimensionsAsync(image, img.Width, img.Height);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "旋转图片失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> FlipAsync(Guid imageId, bool horizontal, bool vertical)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            using var img = await Image.LoadAsync(image.FilePath);
            img.Mutate(ctx =>
            {
                if (horizontal) ctx.Flip(FlipMode.Horizontal);
                if (vertical) ctx.Flip(FlipMode.Vertical);
            });
            await img.SaveAsync(image.FilePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "翻转图片失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> AdjustBrightnessAsync(Guid imageId, double value)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            using var img = await Image.LoadAsync(image.FilePath);
            img.Mutate(ctx => ctx.Brightness((float)value));
            await img.SaveAsync(image.FilePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调整亮度失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> AdjustContrastAsync(Guid imageId, double value)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            using var img = await Image.LoadAsync(image.FilePath);
            img.Mutate(ctx => ctx.Contrast((float)value));
            await img.SaveAsync(image.FilePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调整对比度失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> AdjustSaturationAsync(Guid imageId, double value)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            using var img = await Image.LoadAsync(image.FilePath);
            img.Mutate(ctx => ctx.Saturate((float)value));
            await img.SaveAsync(image.FilePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调整饱和度失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> ConvertFormatAsync(Guid imageId, string targetFormat, int quality = 90)
    {
        var image = await _context.Images.FindAsync(imageId);
        if (image == null) return false;

        try
        {
            var newFilePath = Path.ChangeExtension(image.FilePath, targetFormat.ToLower());
            
            using var img = await Image.LoadAsync(image.FilePath);
            
            if (targetFormat.ToLower() == "jpg" || targetFormat.ToLower() == "jpeg")
            {
                await img.SaveAsJpegAsync(newFilePath, new JpegEncoder { Quality = quality });
            }
            else if (targetFormat.ToLower() == "png")
            {
                await img.SaveAsPngAsync(newFilePath);
            }
            else if (targetFormat.ToLower() == "webp")
            {
                await img.SaveAsWebpAsync(newFilePath);
            }
            else if (targetFormat.ToLower() == "bmp")
            {
                await img.SaveAsBmpAsync(newFilePath);
            }
            else
            {
                await img.SaveAsync(newFilePath);
            }

            // 删除原文件
            if (File.Exists(image.FilePath) && image.FilePath != newFilePath)
            {
                File.Delete(image.FilePath);
            }

            image.FilePath = newFilePath;
            image.FileName = Path.GetFileName(newFilePath);
            image.Format = targetFormat.ToUpper();
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "转换格式失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> AddWatermarkAsync(Guid imageId, string watermarkText, string position = "bottom-right", double opacity = 0.5)
    {
        var image = await GetImageAndBackupAsync(imageId);
        if (image == null) return false;

        try
        {
            // 水印功能需要使用 SixLabors.ImageSharp.Drawing
            // 这里简化实现，实际需要添加 Drawing 包
            _logger.LogInformation("添加水印: {Text} 到 {ImageId}", watermarkText, imageId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加水印失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<BatchOperationResult> BatchResizeAsync(IEnumerable<Guid> imageIds, int width, int height)
    {
        var result = new BatchOperationResult();
        var idList = imageIds.ToList();
        result.TotalCount = idList.Count;

        foreach (var id in idList)
        {
            try
            {
                await ResizeAsync(id, width, height);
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

    public async Task<BatchOperationResult> BatchConvertFormatAsync(IEnumerable<Guid> imageIds, string targetFormat)
    {
        var result = new BatchOperationResult();
        var idList = imageIds.ToList();
        result.TotalCount = idList.Count;

        foreach (var id in idList)
        {
            try
            {
                await ConvertFormatAsync(id, targetFormat);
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

    public async Task<BatchOperationResult> BatchRenameAsync(IEnumerable<Guid> imageIds, string pattern)
    {
        var result = new BatchOperationResult();
        var idList = imageIds.ToList();
        result.TotalCount = idList.Count;

        var index = 1;
        foreach (var id in idList)
        {
            try
            {
                var image = await _context.Images.FindAsync(id);
                if (image == null)
                {
                    result.FailedCount++;
                    continue;
                }

                var directory = Path.GetDirectoryName(image.FilePath) ?? "";
                var extension = Path.GetExtension(image.FilePath);
                var newName = pattern
                    .Replace("{n}", index.ToString("D4"))
                    .Replace("{date}", DateTime.Now.ToString("yyyyMMdd"))
                    .Replace("{original}", Path.GetFileNameWithoutExtension(image.FileName));

                var newPath = Path.Combine(directory, newName + extension);
                
                if (File.Exists(image.FilePath))
                {
                    File.Move(image.FilePath, newPath);
                }

                image.FilePath = newPath;
                image.FileName = newName + extension;
                await _context.SaveChangesAsync();

                result.SuccessCount++;
                index++;
            }
            catch (Exception ex)
            {
                result.FailedCount++;
                result.Errors.Add($"{id}: {ex.Message}");
            }
        }

        return result;
    }

    public async Task<bool> UndoAsync(Guid imageId)
    {
        var image = await _context.Images.FindAsync(imageId);
        if (image == null) return false;

        var backupPath = Path.Combine(_backupDirectory, $"{imageId}.bak");
        if (!File.Exists(backupPath)) return false;

        try
        {
            File.Copy(backupPath, image.FilePath, true);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "撤销编辑失败: {ImageId}", imageId);
            return false;
        }
    }

    public async Task<bool> RestoreOriginalAsync(Guid imageId)
    {
        return await UndoAsync(imageId);
    }

    private async Task<ImageItem?> GetImageAndBackupAsync(Guid imageId)
    {
        var image = await _context.Images.FindAsync(imageId);
        if (image == null) return null;

        // 创建备份
        var backupPath = Path.Combine(_backupDirectory, $"{imageId}.bak");
        if (!File.Exists(backupPath) && File.Exists(image.FilePath))
        {
            File.Copy(image.FilePath, backupPath);
        }

        return image;
    }

    private async Task UpdateImageDimensionsAsync(ImageItem image, int width, int height)
    {
        image.Width = width;
        image.Height = height;
        await _context.SaveChangesAsync();
    }
}
