using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using System.Collections.ObjectModel;

namespace ImageOrganizer.UI.ViewModels;

/// <summary>
/// 分类树ViewModel
/// </summary>
public partial class CategoryTreeViewModel : ObservableObject
{
    private readonly ICategoryService _categoryService;

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private string _newCategoryName = string.Empty;

    public CategoryTreeViewModel(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task LoadCategories()
    {
        var categories = await _categoryService.GetCategoryTreeAsync();
        Categories.Clear();
        foreach (var category in categories)
        {
            Categories.Add(category);
        }
    }

    [RelayCommand]
    private async Task AddCategory()
    {
        if (string.IsNullOrWhiteSpace(NewCategoryName)) return;

        var parentId = SelectedCategory?.Id;
        await _categoryService.CreateCategoryAsync(NewCategoryName, parentId);
        NewCategoryName = string.Empty;
        await LoadCategories();
    }

    [RelayCommand]
    private async Task DeleteCategory()
    {
        if (SelectedCategory == null) return;
        await _categoryService.DeleteCategoryAsync(SelectedCategory.Id);
        await LoadCategories();
    }

    [RelayCommand]
    private async Task RenameCategory(string newName)
    {
        if (SelectedCategory == null || string.IsNullOrWhiteSpace(newName)) return;
        await _categoryService.RenameCategoryAsync(SelectedCategory.Id, newName);
        await LoadCategories();
    }
}

/// <summary>
/// 标签云ViewModel
/// </summary>
public partial class TagCloudViewModel : ObservableObject
{
    private readonly ITagService _tagService;

    [ObservableProperty]
    private ObservableCollection<Tag> _tags = new();

    [ObservableProperty]
    private Tag? _selectedTag;

    [ObservableProperty]
    private string _newTagName = string.Empty;

    public TagCloudViewModel(ITagService tagService)
    {
        _tagService = tagService;
    }

    public async Task LoadTags()
    {
        var tags = await _tagService.GetPopularTagsAsync(50);
        Tags.Clear();
        foreach (var tag in tags)
        {
            Tags.Add(tag);
        }
    }

    [RelayCommand]
    private async Task AddTag()
    {
        if (string.IsNullOrWhiteSpace(NewTagName)) return;

        await _tagService.CreateTagAsync(NewTagName);
        NewTagName = string.Empty;
        await LoadTags();
    }

    [RelayCommand]
    private async Task DeleteTag()
    {
        if (SelectedTag == null) return;
        await _tagService.DeleteTagAsync(SelectedTag.Id);
        await LoadTags();
    }

    [RelayCommand]
    private async Task SearchByTag(string tagName)
    {
        // 触发搜索事件
    }
}

/// <summary>
/// 图片详情ViewModel
/// </summary>
public partial class ImageDetailViewModel : ObservableObject
{
    private readonly IImageService _imageService;
    private readonly IImageEditService _editService;

    [ObservableProperty]
    private ImageItem? _currentImage;

    [ObservableProperty]
    private double _zoomLevel = 1.0;

    [ObservableProperty]
    private double _brightness = 1.0;

    [ObservableProperty]
    private double _contrast = 1.0;

    [ObservableProperty]
    private double _saturation = 1.0;

    public ImageDetailViewModel(IImageService imageService, IImageEditService editService)
    {
        _imageService = imageService;
        _editService = editService;
    }

    public async Task LoadImage(Guid imageId)
    {
        CurrentImage = await _imageService.GetImageAsync(imageId);
    }

    [RelayCommand]
    private async Task RotateLeft()
    {
        if (CurrentImage == null) return;
        await _editService.RotateAsync(CurrentImage.Id, -90);
        await LoadImage(CurrentImage.Id);
    }

    [RelayCommand]
    private async Task RotateRight()
    {
        if (CurrentImage == null) return;
        await _editService.RotateAsync(CurrentImage.Id, 90);
        await LoadImage(CurrentImage.Id);
    }

    [RelayCommand]
    private async Task FlipHorizontal()
    {
        if (CurrentImage == null) return;
        await _editService.FlipAsync(CurrentImage.Id, true, false);
        await LoadImage(CurrentImage.Id);
    }

    [RelayCommand]
    private async Task ApplyAdjustments()
    {
        if (CurrentImage == null) return;

        if (Brightness != 1.0)
            await _editService.AdjustBrightnessAsync(CurrentImage.Id, Brightness);

        if (Contrast != 1.0)
            await _editService.AdjustContrastAsync(CurrentImage.Id, Contrast);

        if (Saturation != 1.0)
            await _editService.AdjustSaturationAsync(CurrentImage.Id, Saturation);

        await LoadImage(CurrentImage.Id);
    }

    [RelayCommand]
    private async Task Undo()
    {
        if (CurrentImage == null) return;
        await _editService.UndoAsync(CurrentImage.Id);
        await LoadImage(CurrentImage.Id);
    }

    [RelayCommand]
    private void ZoomIn()
    {
        ZoomLevel = Math.Min(ZoomLevel * 1.2, 5.0);
    }

    [RelayCommand]
    private void ZoomOut()
    {
        ZoomLevel = Math.Max(ZoomLevel / 1.2, 0.1);
    }

    [RelayCommand]
    private void ResetZoom()
    {
        ZoomLevel = 1.0;
    }
}

/// <summary>
/// 搜索ViewModel
/// </summary>
public partial class SearchViewModel : ObservableObject
{
    private readonly IImageService _imageService;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private DateTime? _startDate;

    [ObservableProperty]
    private DateTime? _endDate;

    [ObservableProperty]
    private int _minRating;

    [ObservableProperty]
    private bool _favoritesOnly;

    public SearchViewModel(IImageService imageService)
    {
        _imageService = imageService;
    }

    public async Task<IEnumerable<ImageItem>> Search()
    {
        var filter = new ImageFilter
        {
            SearchText = SearchText,
            StartDate = StartDate,
            EndDate = EndDate,
            MinRating = MinRating > 0 ? MinRating : null,
            IsFavorite = FavoritesOnly ? true : null
        };

        return await _imageService.SearchImagesAsync(filter);
    }
}
