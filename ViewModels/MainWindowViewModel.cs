using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DirectoryCopy.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private CancellationTokenSource? _cts = null;
    
    public string? SourcePath
    {
        get;
        set => SetField(ref field, value);
    }
    
    public string? DistPath
    {
        get;
        set => SetField(ref field, value);
    }

    public uint CountTasks
    {
        get;
        set => SetField(ref field, value);
    }
    public uint MinCountTasks => 1;
    public uint MaxCountTasks => 3;
    
    public ObservableCollection<ProgressVal> ProgressValues { get; } = [];
    
    public ICommand StartCopyCommand { get; }
    public ICommand StopCopyCommand { get; }

    public MainWindowViewModel()
    {
        StartCopyCommand = new LambdaCommand(
            execute: async void (_) =>
            {
                try
                {
                    _cts = new CancellationTokenSource();

                    var files = new List<FileInfo>[CountTasks];

                    for (var i = 0; i < CountTasks; i++)
                    {
                        files[i] = [];
                    }
                    
                    //FIXME Доделать программу. Связать списки файлов с прогресс барами
                    
                    await Parallel.ForEachAsync(ProgressValues, _cts.Token, async (progressVal, token) =>
                    {
                        var progress = new Progress<uint>(value => progressVal.Value = value);
                        await CopyAsync(files[], DistPath, progress, token);
                    });
                }
                catch (Exception e)
                {
                    //ignore
                }
            });
        StopCopyCommand = new LambdaCommand(execute: _ => _cts?.Cancel());
    }

    private static async Task CopyAsync(IEnumerable<FileInfo> files, string distPath, IProgress<uint> progress, CancellationToken token = default)
    {
        uint count = 1;

        foreach (var file in files)
        {
            token.ThrowIfCancellationRequested();

            file.CopyTo($"{distPath}/{file.Name}", overwrite: true);
            
            progress.Report(++count);
        }
    }
}