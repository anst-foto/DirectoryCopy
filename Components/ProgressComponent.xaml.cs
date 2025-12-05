using System.Windows;
using System.Windows.Controls;

namespace DirectoryCopy.Components;

public partial class ProgressComponent : UserControl
{
    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(uint), typeof(ProgressComponent));

    public uint Minimum
    {
        get => (uint)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }
    
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(uint), typeof(ProgressComponent));

    public uint Maximum
    {
        get => (uint)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(uint), typeof(ProgressComponent), new PropertyMetadata(default(uint)));

    public uint Value
    {
        get => (uint)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    public ProgressComponent()
    {
        InitializeComponent();
    }
}