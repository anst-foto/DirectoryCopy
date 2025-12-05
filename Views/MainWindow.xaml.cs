using System.Windows;
using System.Windows.Data;
using DirectoryCopy.Components;
using DirectoryCopy.ViewModels;

namespace DirectoryCopy.Views;


public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Input_CountTasks_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        Panel_Progresses?.Children.Clear();
        var progressValues = (this.DataContext as MainWindowViewModel)?.ProgressValues;
        progressValues?.Clear();

        for (int i = 1; i <= e.NewValue; i++)
        {
            var progressVal = new ProgressVal();
            var progressComponent = new ProgressComponent()
            {
                Name = $"Progress_{i}",
                DataContext = progressVal
            };

            var bindingMin = new Binding
            {
                Path = new PropertyPath(nameof(progressVal.Min))
            };
            progressComponent.SetBinding(ProgressComponent.MinimumProperty, bindingMin);
            
            var bindingMax = new Binding
            {
                Path = new PropertyPath(nameof(progressVal.Max))
            };
            progressComponent.SetBinding(ProgressComponent.MaximumProperty, bindingMax);
            
            var bindingValue = new Binding
            {
                Path = new PropertyPath(nameof(progressVal.Value))
            };
            progressComponent.SetBinding(ProgressComponent.ValueProperty, bindingValue);
            
            progressValues?.Add(progressVal);
            Panel_Progresses?.Children.Add(progressComponent);
        }
    }
}