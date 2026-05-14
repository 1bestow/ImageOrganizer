using ImageOrganizer.Core.Models;

namespace ImageOrganizer.Core.Interfaces;

/// <summary>
/// 分类服务接口
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// 创建分类
    /// </summary>
    Task<Category> CreateCategoryAsync(string name, Guid? parentId = null, string color = "#3498db");
    
    /// <summary>
    /// 获取分类
    /// </summary>
    Task<Category?> GetCategoryAsync(Guid id);
    
    /// <summary>
    /// 获取所有分类
    /// </summary>
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
    
    /// <summary>
    /// 获取分类树
    /// </summary>
    Task<IEnumerable<Category>> GetCategoryTreeAsync();
    
    /// <summary>
    /// 更新分类
    /// </summary>
    Task<bool> UpdateCategoryAsync(Category category);
    
    /// <summary>
    /// 删除分类
    /// </summary>
    Task<bool> DeleteCategoryAsync(Guid id, bool moveImagesToParent = true);
    
    /// <summary>
    /// 获取分类下的图片
    /// </summary>
    Task<IEnumerable<ImageItem>> GetImagesByCategoryAsync(Guid categoryId);
    
    /// <summary>
    /// 重命名分类
    /// </summary>
    Task<bool> RenameCategoryAsync(Guid id, string newName);
    
    /// <summary>
    /// 移动分类
    /// </summary>
    Task<bool> MoveCategoryAsync(Guid categoryId, Guid? newParentId);
}
