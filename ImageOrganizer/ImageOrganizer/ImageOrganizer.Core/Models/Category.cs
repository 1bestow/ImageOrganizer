namespace ImageOrganizer.Core.Models;

/// <summary>
/// 分类模型
/// </summary>
public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// 分类名称
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 分类描述
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// 分类颜色
    /// </summary>
    public string Color { get; set; } = "#3498db";
    
    /// <summary>
    /// 分类图标
    /// </summary>
    public string? Icon { get; set; }
    
    /// <summary>
    /// 父分类ID
    /// </summary>
    public Guid? ParentId { get; set; }
    
    /// <summary>
    /// 父分类
    /// </summary>
    public virtual Category? Parent { get; set; }
    
    /// <summary>
    /// 子分类
    /// </summary>
    public virtual ICollection<Category> Children { get; set; } = new List<Category>();
    
    /// <summary>
    /// 分类下的图片
    /// </summary>
    public virtual ICollection<ImageItem> Images { get; set; } = new List<ImageItem>();
    
    /// <summary>
    /// 排序顺序
    /// </summary>
    public int SortOrder { get; set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
