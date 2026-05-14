namespace ImageOrganizer.Core.Models;

/// <summary>
/// 重复图片组
/// </summary>
public class DuplicateGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    /// <summary>
    /// 相似度百分比
    /// </summary>
    public double Similarity { get; set; }
    
    /// <summary>
    /// 组内的图片
    /// </summary>
    public virtual ICollection<ImageItem> Images { get; set; } = new List<ImageItem>();
    
    /// <summary>
    /// 检测时间
    /// </summary>
    public DateTime DetectedTime { get; set; } = DateTime.Now;
}

/// <summary>
/// 图片排序方式
/// </summary>
public enum SortMode
{
    FileName,
    CreatedTime,
    ModifiedTime,
    DateTaken,
    FileSize,
    Rating,
    Random
}

/// <summary>
/// 图片筛选条件
/// </summary>
public class ImageFilter
{
    public string? SearchText { get; set; }
    public List<Guid>? CategoryIds { get; set; }
    public List<string>? Tags { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? MinRating { get; set; }
    public bool? IsFavorite { get; set; }
    public List<string>? Formats { get; set; }
    public long? MinSize { get; set; }
    public long? MaxSize { get; set; }
}

/// <summary>
/// 图片编辑操作
/// </summary>
public class EditOperation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OperationType { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
}

/// <summary>
/// 批量操作结果
/// </summary>
public class BatchOperationResult
{
    public int TotalCount { get; set; }
    public int SuccessCount { get; set; }
    public int FailedCount { get; set; }
    public List<string> Errors { get; set; } = new();
}
