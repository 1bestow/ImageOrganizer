using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using ImageOrganizer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ImageOrganizer.Core.Services;

/// <summary>
/// 标签服务实现
/// </summary>
public class TagService : ITagService
{
    private readonly ImageOrganizerDbContext _context;
    private readonly ILogger<TagService> _logger;

    public TagService(ImageOrganizerDbContext context, ILogger<TagService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Tag> CreateTagAsync(string name, string color = "#95a5a6")
    {
        var existing = await _context.Tags.FirstOrDefaultAsync(t => t.Name == name);
        if (existing != null)
            return existing;

        var tag = new Tag
        {
            Name = name,
            Color = color
        };

        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();

        _logger.LogInformation("创建标签: {Name}", name);
        return tag;
    }

    public async Task<Tag?> GetTagAsync(Guid id)
    {
        return await _context.Tags.FindAsync(id);
    }

    public async Task<Tag?> GetTagByNameAsync(string name)
    {
        return await _context.Tags.FirstOrDefaultAsync(t => t.Name == name);
    }

    public async Task<IEnumerable<Tag>> GetAllTagsAsync()
    {
        return await _context.Tags
            .OrderByDescending(t => t.UsageCount)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tag>> GetPopularTagsAsync(int count = 20)
    {
        return await _context.Tags
            .OrderByDescending(t => t.UsageCount)
            .Take(count)
            .ToListAsync();
    }

    public async Task<bool> UpdateTagAsync(Tag tag)
    {
        var existing = await _context.Tags.FindAsync(tag.Id);
        if (existing == null) return false;

        existing.Name = tag.Name;
        existing.Color = tag.Color;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTagAsync(Guid id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag == null) return false;

        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();

        _logger.LogInformation("删除标签: {Name}", tag.Name);
        return true;
    }

    public async Task<IEnumerable<ImageItem>> GetImagesByTagAsync(string tagName)
    {
        var tag = await _context.Tags
            .Include(t => t.Images)
            .ThenInclude(i => i.Categories)
            .FirstOrDefaultAsync(t => t.Name == tagName);

        return tag?.Images ?? Enumerable.Empty<ImageItem>();
    }

    public async Task<IEnumerable<Tag>> SearchTagsAsync(string keyword)
    {
        return await _context.Tags
            .Where(t => t.Name.Contains(keyword))
            .OrderByDescending(t => t.UsageCount)
            .ToListAsync();
    }

    public async Task<bool> MergeTagsAsync(Guid sourceTagId, Guid targetTagId)
    {
        if (sourceTagId == targetTagId) return false;

        var sourceTag = await _context.Tags
            .Include(t => t.Images)
            .FirstOrDefaultAsync(t => t.Id == sourceTagId);
        var targetTag = await _context.Tags
            .Include(t => t.Images)
            .FirstOrDefaultAsync(t => t.Id == targetTagId);

        if (sourceTag == null || targetTag == null) return false;

        // 将源标签的所有图片移动到目标标签
        foreach (var image in sourceTag.Images.ToList())
        {
            if (!targetTag.Images.Contains(image))
            {
                targetTag.Images.Add(image);
            }
            sourceTag.Images.Remove(image);
        }

        targetTag.UsageCount = targetTag.Images.Count;
        _context.Tags.Remove(sourceTag);
        await _context.SaveChangesAsync();

        _logger.LogInformation("合并标签: {SourceName} -> {TargetName}", sourceTag.Name, targetTag.Name);
        return true;
    }
}
