using ImageOrganizer.Core.Models;

namespace ImageOrganizer.Core.Interfaces;

/// <summary>
/// 图片服务接口
/// </summary>
public interface IImageService
{
    /// <summary>
    /// 导入图片
    /// </summary>
    Task<ImageItem> ImportImageAsync(string filePath, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 批量导入图片
    /// </summary>
    Task<BatchOperationResult> ImportImagesAsync(IEnumerable<string> filePaths, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取图片信息
    /// </summary>
    Task<ImageItem?> GetImageAsync(Guid id);
    
    /// <summary>
    /// 获取所有图片
    /// </summary>
    Task<IEnumerable<ImageItem>> GetAllImagesAsync();
    
    /// <summary>
    /// 搜索图片
    /// </summary>
    Task<IEnumerable<ImageItem>> SearchImagesAsync(ImageFilter filter);
    
    /// <summary>
    /// 更新图片信息
    /// </summary>
    Task<bool> UpdateImageAsync(ImageItem image);
    
    /// <summary>
    /// 删除图片
    /// </summary>
    Task<bool> DeleteImageAsync(Guid id, bool deleteFile = false);
    
    /// <summary>
    /// 批量删除图片
    /// </summary>
    Task<BatchOperationResult> DeleteImagesAsync(IEnumerable<Guid> ids, bool deleteFile = false);
    
    /// <summary>
    /// 移动图片到分类
    /// </summary>
    Task<bool> MoveToCategoryAsync(Guid imageId, Guid categoryId);
    
    /// <summary>
    /// 批量移动到分类
    /// </summary>
    Task<BatchOperationResult> MoveToCategoryAsync(IEnumerable<Guid> imageIds, Guid categoryId);
    
    /// <summary>
    /// 添加标签
    /// </summary>
    Task<bool> AddTagAsync(Guid imageId, string tagName);
    
    /// <summary>
    /// 移除标签
    /// </summary>
    Task<bool> RemoveTagAsync(Guid imageId, string tagName);
    
    /// <summary>
    /// 生成缩略图
    /// </summary>
    Task<string> GenerateThumbnailAsync(Guid imageId, int size = 200);
    
    /// <summary>
    /// 计算图片哈希
    /// </summary>
    Task<string> CalculateHashAsync(string filePath);
}
