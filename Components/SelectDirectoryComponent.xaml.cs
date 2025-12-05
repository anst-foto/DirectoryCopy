using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace DirectoryCopy.Components;

public partial class SelectDirectoryComponent : UserControl
{
    public static readonly DependencyProperty LabelProperty = 
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(SelectDirectoryComponent));
    public string Label
    {
        get => (string)GetValue(PathProperty);
        set => SetValue(PathProperty, value);
    }
    
    public static readonly DependencyProperty PathProperty = 
        DependencyProperty.Register(nameof(Path), typeof(string), typeof(SelectDirectoryComponent));
    public string? Path
    {
        get => GetValue(PathProperty) as string;
        set => SetValue(PathProperty, value);
    }
    
    public SelectDirectoryComponent()
    {
        InitializeComponent();
    }

    private void ButtonSelect_OnClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog();
        var result = dialog.ShowDialog();
        switch (result)
        {
            case true: 
                Path = dialog.FolderName;
                break;
            case false:
            case null: 
                break;
        }
    }
}