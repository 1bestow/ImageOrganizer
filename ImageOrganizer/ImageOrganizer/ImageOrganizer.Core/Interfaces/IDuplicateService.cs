using ImageOrganizer.Core.Models;

namespace ImageOrganizer.Core.Interfaces;

/// <summary>
/// 去重服务接口
/// </summary>
public interface IDuplicateService
{
    /// <summary>
    /// 检测重复图片
    /// </summary>
    Task<IEnumerable<DuplicateGroup>> DetectDuplicatesAsync(double similarityThreshold = 0.95);
    
    /// <summary>
    /// 计算两张图片的相似度
    /// </summary>
    Task<double> CalculateSimilarityAsync(Guid imageId1, Guid imageId2);
    
    /// <summary>
    /// 删除重复图片（保留一张）
    /// </summary>
    Task<BatchOperationResult> RemoveDuplicatesAsync(Guid groupId, Guid keepImageId);
    
    /// <summary>
    /// 获取重复组
    /// </summary>
    Task<DuplicateGroup?> GetDuplicateGroupAsync(Guid groupId);
    
    /// <summary>
    /// 获取所有重复组
    /// </summary>
    Task<IEnumerable<DuplicateGroup>> GetAllDuplicateGroupsAsync();
}

/// <summary>
/// 备份服务接口
/// </summary>
public interface IBackupService
{
    /// <summary>
    /// 创建备份
    /// </summary>
    Task<string> CreateBackupAsync(string backupPath, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 恢复备份
    /// </summary>
    Task<bool> RestoreBackupAsync(string backupFilePath, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取备份列表
    /// </summary>
    Task<IEnumerable<BackupInfo>> GetBackupListAsync();
    
    /// <summary>
    /// 删除备份
    /// </summary>
    Task<bool> DeleteBackupAsync(string backupFilePath);
    
    /// <summary>
    /// 自动备份设置
    /// </summary>
    Task ConfigureAutoBackupAsync(bool enabled, string backupPath, int intervalDays);
}

/// <summary>
/// 备份信息
/// </summary>
public class BackupInfo
{
    public string FilePath { get; set; } = string.Empty;
    public DateTime CreatedTime { get; set; }
    public long Size { get; set; }
    public int ImageCount { get; set; }
}
