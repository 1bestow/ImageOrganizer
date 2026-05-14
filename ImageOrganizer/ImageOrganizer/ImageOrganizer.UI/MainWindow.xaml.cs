using System.Windows;
using ImageOrganizer.Core.Models;

namespace ImageOrganizer.UI;

/// <summary>
/// MainWindow.xaml 的交互逻辑
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is Category category)
        {
            // 处理分类选择
            if (DataContext is ViewModels.MainViewModel vm)
            {
                // 可以触发显示该分类下的图片
            }
        }
    }
}
