using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ImageOrganizer.UI.ViewModels;

/// <summary>
/// 主窗口ViewModel
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly IImageService _imageService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;

    [ObservableProperty]
    private ObservableObject _currentView;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = "就绪";

    public ImageGridViewModel ImageGridViewModel { get; }
    public CategoryTreeViewModel CategoryTreeViewModel { get; }
    public TagCloudViewModel TagCloudViewModel { get; }

    public MainViewModel(
        IImageService imageService,
        ICategoryService categoryService,
        ITagService tagService,
        ImageGridViewModel imageGridViewModel,
        CategoryTreeViewModel categoryTreeViewModel,
        TagCloudViewModel tagCloudViewModel)
    {
        _imageService = imageService;
        _categoryService = categoryService;
        _tagService = tagService;
        ImageGridViewModel = imageGridViewModel;
        CategoryTreeViewModel = categoryTreeViewModel;
        TagCloudViewModel = tagCloudViewModel;
        _currentView = imageGridViewModel;
    }

    [RelayCommand]
    private async Task ImportFiles()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Multiselect = true,
            Filter = "图片文件|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.webp|所有文件|*.*",
            Title = "选择要导入的图片"
        };

        if (dialog.ShowDialog() == true)
        {
            IsLoading = true;
            StatusMessage = "正在导入图片...";

            try
            {
                var result = await _imageService.ImportImagesAsync(dialog.FileNames);
                StatusMessage = $"导入完成: 成功 {result.SuccessCount} 张, 失败 {result.FailedCount} 张";
                await ImageGridViewModel.RefreshImages();
            }
            catch (Exception ex)
            {
                StatusMessage = $"导入失败: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    [RelayCommand]
    private async Task ImportFolder()
    {
        var dialog = new FolderBrowserDialog
        {
            Description = "选择要导入的文件夹"
        };

        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            IsLoading = true;
            StatusMessage = "正在扫描文件夹...";

            try
            {
                var extensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
                var files = Directory.GetFiles(dialog.SelectedPath, "*.*", SearchOption.AllDirectories)
                    .Where(f => extensions.Contains(Path.GetExtension(f).ToLower()))
                    .ToList();

                StatusMessage = $"发现 {files.Count} 张图片，正在导入...";

                var result = await _imageService.ImportImagesAsync(files);
                StatusMessage = $"导入完成: 成功 {result.SuccessCount} 张, 失败 {result.FailedCount} 张";
                await ImageGridViewModel.RefreshImages();
            }
            catch (Exception ex)
            {
                StatusMessage = $"导入失败: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    [RelayCommand]
    private async Task Search()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await ImageGridViewModel.RefreshImages();
            return;
        }

        IsLoading = true;
        StatusMessage = "正在搜索...";

        try
        {
            var filter = new ImageFilter { SearchText = SearchText };
            var results = await _imageService.SearchImagesAsync(filter);
            ImageGridViewModel.Images.Clear();
            foreach (var image in results)
            {
                ImageGridViewModel.Images.Add(image);
            }
            StatusMessage = $"找到 {results.Count()} 张图片";
        }
        catch (Exception ex)
        {
            StatusMessage = $"搜索失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ToggleView(string viewName)
    {
        CurrentView = viewName switch
        {
            "grid" => ImageGridViewModel,
            _ => ImageGridViewModel
        };
    }
}

// 用于文件夹选择的兼容性类
public class FolderBrowserDialog : System.Windows.Forms.FolderBrowserDialog { }
