using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ImageOrganizer.UI.ViewModels;

/// <summary>
/// 图片网格ViewModel
/// </summary>
public partial class ImageGridViewModel : ObservableObject
{
    private readonly IImageService _imageService;
    private readonly ICategoryService _categoryService;

    [ObservableProperty]
    private ObservableCollection<ImageItem> _images = new();

    [ObservableProperty]
    private ObservableCollection<ImageItem> _selectedImages = new();

    [ObservableProperty]
    private ImageItem? _selectedImage;

    [ObservableProperty]
    private SortMode _currentSortMode = SortMode.CreatedTime;

    [ObservableProperty]
    private string _viewMode = "grid"; // grid, list, detail

    [ObservableProperty]
    private int _thumbnailSize = 150;

    public ImageGridViewModel(IImageService imageService, ICategoryService categoryService)
    {
        _imageService = imageService;
        _categoryService = categoryService;
    }

    public async Task RefreshImages()
    {
        var images = await _imageService.GetAllImagesAsync();
        Images.Clear();
        foreach (var image in images)
        {
            Images.Add(image);
        }
    }

    [RelayCommand]
    private async Task DeleteSelected()
    {
        if (!SelectedImages.Any()) return;

        var result = await _imageService.DeleteImagesAsync(SelectedImages.Select(i => i.Id));
        
        foreach (var image in SelectedImages.ToList())
        {
            Images.Remove(image);
        }
        
        SelectedImages.Clear();
    }

    [RelayCommand]
    private async Task MoveToCategory(Guid categoryId)
    {
        if (!SelectedImages.Any()) return;

        await _imageService.MoveToCategoryAsync(SelectedImages.Select(i => i.Id), categoryId);
    }

    [RelayCommand]
    private async Task AddTag(string tagName)
    {
        if (SelectedImage == null) return;
        await _imageService.AddTagAsync(SelectedImage.Id, tagName);
    }

    [RelayCommand]
    private void SelectAll()
    {
        SelectedImages.Clear();
        foreach (var image in Images)
        {
            SelectedImages.Add(image);
        }
    }

    [RelayCommand]
    private void ClearSelection()
    {
        SelectedImages.Clear();
    }

    [RelayCommand]
    private async Task SortBy(string sortMode)
    {
        CurrentSortMode = sortMode switch
        {
            "name" => SortMode.FileName,
            "date" => SortMode.CreatedTime,
            "size" => SortMode.FileSize,
            "rating" => SortMode.Rating,
            _ => SortMode.CreatedTime
        };

        await ApplySort();
    }

    private async Task ApplySort()
    {
        var images = await _imageService.GetAllImagesAsync();
        var sorted = CurrentSortMode switch
        {
            SortMode.FileName => images.OrderBy(i => i.FileName),
            SortMode.CreatedTime => images.OrderByDescending(i => i.CreatedTime),
            SortMode.FileSize => images.OrderByDescending(i => i.FileSize),
            SortMode.Rating => images.OrderByDescending(i => i.Rating),
            _ => images.OrderByDescending(i => i.CreatedTime)
        };

        Images.Clear();
        foreach (var image in sorted)
        {
            Images.Add(image);
        }
    }

    [RelayCommand]
    private void SetViewMode(string mode)
    {
        ViewMode = mode;
    }

    [RelayCommand]
    private void ToggleFavorite()
    {
        if (SelectedImage == null) return;
        SelectedImage.IsFavorite = !SelectedImage.IsFavorite;
        _imageService.UpdateImageAsync(SelectedImage);
    }
}
