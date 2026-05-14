using ImageOrganizer.Core.Models;

namespace ImageOrganizer.Core.Interfaces;

/// <summary>
/// 标签服务接口
/// </summary>
public interface ITagService
{
    /// <summary>
    /// 创建标签
    /// </summary>
    Task<Tag> CreateTagAsync(string name, string color = "#95a5a6");
    
    /// <summary>
    /// 获取标签
    /// </summary>
    Task<Tag?> GetTagAsync(Guid id);
    
    /// <summary>
    /// 根据名称获取标签
    /// </summary>
    Task<Tag?> GetTagByNameAsync(string name);
    
    /// <summary>
    /// 获取所有标签
    /// </summary>
    Task<IEnumerable<Tag>> GetAllTagsAsync();
    
    /// <summary>
    /// 获取热门标签
    /// </summary>
    Task<IEnumerable<Tag>> GetPopularTagsAsync(int count = 20);
    
    /// <summary>
    /// 更新标签
    /// </summary>
    Task<bool> UpdateTagAsync(Tag tag);
    
    /// <summary>
    /// 删除标签
    /// </summary>
    Task<bool> DeleteTagAsync(Guid id);
    
    /// <summary>
    /// 获取标签下的图片
    /// </summary>
    Task<IEnumerable<ImageItem>> GetImagesByTagAsync(string tagName);
    
    /// <summary>
    /// 搜索标签
    /// </summary>
    Task<IEnumerable<Tag>> SearchTagsAsync(string keyword);
    
    /// <summary>
    /// 合并标签
    /// </summary>
    Task<bool> MergeTagsAsync(Guid sourceTagId, Guid targetTagId);
}
