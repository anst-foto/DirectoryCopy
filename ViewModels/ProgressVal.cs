using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DirectoryCopy.ViewModels;

public class ProgressVal : INotifyPropertyChanged
{
    public uint Min
    {
        get;
        set => SetField(ref field, value);
    }
    
    public uint Max
    {
        get;
        set => SetField(ref field, value);
    }
    
    public uint Value
    {
        get;
        set => SetField(ref field, value);
    }

    #region INotifyPropertyChanged
    
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
    
    #endregion
}