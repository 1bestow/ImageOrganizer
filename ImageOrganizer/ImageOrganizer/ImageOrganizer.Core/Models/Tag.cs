namespace ImageOrganizer.Core.Models;

/// <summary>
/// 标签模型
/// </summary>
public class Tag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// 标签名称
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 标签颜色
    /// </summary>
    public string Color { get; set; } = "#95a5a6";
    
    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }
    
    /// <summary>
    /// 关联的图片
    /// </summary>
    public virtual ICollection<ImageItem> Images { get; set; } = new List<ImageItem>();
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedTime { get; set; } = DateTime.Now;
}
