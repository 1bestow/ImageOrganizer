namespace ImageOrganizer.Core.Models;

/// <summary>
/// 图片信息模型
/// </summary>
public class ImageItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// 文件路径
    /// </summary>
    public string FilePath { get; set; } = string.Empty;
    
    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; set; } = string.Empty;
    
    /// <summary>
    /// 文件大小（字节）
    /// </summary>
    public long FileSize { get; set; }
    
    /// <summary>
    /// 文件创建时间
    /// </summary>
    public DateTime CreatedTime { get; set; }
    
    /// <summary>
    /// 文件修改时间
    /// </summary>
    public DateTime ModifiedTime { get; set; }
    
    /// <summary>
    /// 拍摄日期（从EXIF读取）
    /// </summary>
    public DateTime? DateTaken { get; set; }
    
    /// <summary>
    /// 图片宽度
    /// </summary>
    public int Width { get; set; }
    
    /// <summary>
    /// 图片高度
    /// </summary>
    public int Height { get; set; }
    
    /// <summary>
    /// 文件格式
    /// </summary>
    public string Format { get; set; } = string.Empty;
    
    /// <summary>
    /// 文件哈希值（用于去重）
    /// </summary>
    public string? Hash { get; set; }
    
    /// <summary>
    /// 缩略图路径
    /// </summary>
    public string? ThumbnailPath { get; set; }
    
    /// <summary>
    /// 描述
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// 评分（1-5星）
    /// </summary>
    public int Rating { get; set; }
    
    /// <summary>
    /// 是否收藏
    /// </summary>
    public bool IsFavorite { get; set; }
    
    /// <summary>
    /// 所属分类
    /// </summary>
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
    
    /// <summary>
    /// 标签
    /// </summary>
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
    
    /// <summary>
    /// 相机型号
    /// </summary>
    public string? CameraModel { get; set; }
    
    /// <summary>
    /// GPS纬度
    /// </summary>
    public double? Latitude { get; set; }
    
    /// <summary>
    /// GPS经度
    /// </summary>
    public double? Longitude { get; set; }
}
