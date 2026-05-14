using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using ImageOrganizer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ImageOrganizer.Core.Services;

/// <summary>
/// 分类服务实现
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ImageOrganizerDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ImageOrganizerDbContext context, ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Category> CreateCategoryAsync(string name, Guid? parentId = null, string color = "#3498db")
    {
        var category = new Category
        {
            Name = name,
            ParentId = parentId,
            Color = color,
            SortOrder = await _context.Categories.CountAsync()
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("创建分类: {Name}", name);
        return category;
    }

    public async Task<Category?> GetCategoryAsync(Guid id)
    {
        return await _context.Categories
            .Include(c => c.Children)
            .Include(c => c.Images)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .Include(c => c.Children)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetCategoryTreeAsync()
    {
        var allCategories = await _context.Categories
            .Include(c => c.Children)
            .ToListAsync();

        return allCategories.Where(c => c.ParentId == null).OrderBy(c => c.SortOrder);
    }

    public async Task<bool> UpdateCategoryAsync(Category category)
    {
        var existing = await _context.Categories.FindAsync(category.Id);
        if (existing == null) return false;

        _context.Entry(existing).CurrentValues.SetValues(category);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(Guid id, bool moveImagesToParent = true)
    {
        var category = await _context.Categories
            .Include(c => c.Children)
            .Include(c => c.Images)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return false;

        if (moveImagesToParent && category.ParentId.HasValue)
        {
            var parent = await _context.Categories.FindAsync(category.ParentId.Value);
            if (parent != null)
            {
                foreach (var image in category.Images)
                {
                    image.Categories.Remove(category);
                    image.Categories.Add(parent);
                }
            }
        }

        // 将子分类移动到父分类
        foreach (var child in category.Children)
        {
            child.ParentId = category.ParentId;
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("删除分类: {Name}", category.Name);
        return true;
    }

    public async Task<IEnumerable<ImageItem>> GetImagesByCategoryAsync(Guid categoryId)
    {
        var category = await _context.Categories
            .Include(c => c.Images)
            .ThenInclude(i => i.Tags)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        return category?.Images ?? Enumerable.Empty<ImageItem>();
    }

    public async Task<bool> RenameCategoryAsync(Guid id, string newName)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return false;

        category.Name = newName;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveCategoryAsync(Guid categoryId, Guid? newParentId)
    {
        var category = await _context.Categories.FindAsync(categoryId);
        if (category == null) return false;

        // 防止循环引用
        if (newParentId.HasValue)
        {
            var parent = await _context.Categories.FindAsync(newParentId.Value);
            var current = parent;
            while (current != null)
            {
                if (current.Id == categoryId)
                    return false; // 会形成循环
                current = await _context.Categories.FindAsync(current.ParentId);
            }
        }

        category.ParentId = newParentId;
        await _context.SaveChangesAsync();
        return true;
    }
}
