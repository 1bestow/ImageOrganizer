namespace ImageOrganizer.Core.Models;

/// <summary>
/// 相册模型
/// </summary>
public class Album
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// 相册名称
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 相册描述
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// 封面图片ID
    /// </summary>
    public Guid? CoverImageId { get; set; }
    
    /// <summary>
    /// 封面图片
    /// </summary>
    public virtual ImageItem? CoverImage { get; set; }
    
    /// <summary>
    /// 相册中的图片
    /// </summary>
    public virtual ICollection<ImageItem> Images { get; set; } = new List<ImageItem>();
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedTime { get; set; } = DateTime.Now;
    
    /// <summary>
    /// 修改时间
    /// </summary>
    public DateTime ModifiedTime { get; set; } = DateTime.Now;
}
