using ImageOrganizer.Core.Models;

namespace ImageOrganizer.Core.Interfaces;

/// <summary>
/// 图片编辑服务接口
/// </summary>
public interface IImageEditService
{
    /// <summary>
    /// 裁剪图片
    /// </summary>
    Task<bool> CropAsync(Guid imageId, int x, int y, int width, int height);
    
    /// <summary>
    /// 调整大小
    /// </summary>
    Task<bool> ResizeAsync(Guid imageId, int width, int height, bool keepAspectRatio = true);
    
    /// <summary>
    /// 旋转图片
    /// </summary>
    Task<bool> RotateAsync(Guid imageId, double angle);
    
    /// <summary>
    /// 翻转图片
    /// </summary>
    Task<bool> FlipAsync(Guid imageId, bool horizontal, bool vertical);
    
    /// <summary>
    /// 调整亮度
    /// </summary>
    Task<bool> AdjustBrightnessAsync(Guid imageId, double value);
    
    /// <summary>
    /// 调整对比度
    /// </summary>
    Task<bool> AdjustContrastAsync(Guid imageId, double value);
    
    /// <summary>
    /// 调整饱和度
    /// </summary>
    Task<bool> AdjustSaturationAsync(Guid imageId, double value);
    
    /// <summary>
    /// 转换格式
    /// </summary>
    Task<bool> ConvertFormatAsync(Guid imageId, string targetFormat, int quality = 90);
    
    /// <summary>
    /// 添加水印
    /// </summary>
    Task<bool> AddWatermarkAsync(Guid imageId, string watermarkText, string position = "bottom-right", double opacity = 0.5);
    
    /// <summary>
    /// 批量调整大小
    /// </summary>
    Task<BatchOperationResult> BatchResizeAsync(IEnumerable<Guid> imageIds, int width, int height);
    
    /// <summary>
    /// 批量转换格式
    /// </summary>
    Task<BatchOperationResult> BatchConvertFormatAsync(IEnumerable<Guid> imageIds, string targetFormat);
    
    /// <summary>
    /// 批量重命名
    /// </summary>
    Task<BatchOperationResult> BatchRenameAsync(IEnumerable<Guid> imageIds, string pattern);
    
    /// <summary>
    /// 撤销编辑
    /// </summary>
    Task<bool> UndoAsync(Guid imageId);
    
    /// <summary>
    /// 恢复原始图片
    /// </summary>
    Task<bool> RestoreOriginalAsync(Guid imageId);
}
