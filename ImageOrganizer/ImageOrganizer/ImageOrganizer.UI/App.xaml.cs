using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ImageOrganizer.Data;
using ImageOrganizer.Core.Interfaces;
using ImageOrganizer.Core.Services;
using ImageOrganizer.UI.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ImageOrganizer.UI;

/// <summary>
/// App.xaml 的交互逻辑
/// </summary>
public partial class App : Application
{
    public IServiceProvider Services { get; }
    public new static App Current => (App)Application.Current;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // 数据库
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ImageOrganizer", "imageorganizer.db");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        
        services.AddDbContext<ImageOrganizerDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // 服务
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IImageEditService, ImageEditService>();
        services.AddScoped<IDuplicateService, DuplicateService>();
        services.AddScoped<IBackupService, BackupService>();

        // ViewModels
        services.AddTransient<MainViewModel>();
        services.AddTransient<ImageGridViewModel>();
        services.AddTransient<CategoryTreeViewModel>();
        services.AddTransient<TagCloudViewModel>();
        services.AddTransient<ImageDetailViewModel>();
        services.AddTransient<SearchViewModel>();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 确保数据库创建
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ImageOrganizerDbContext>();
        await context.Database.EnsureCreatedAsync();

        // 显示主窗口
        var mainWindow = new MainWindow
        {
            DataContext = Services.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();
    }
}
