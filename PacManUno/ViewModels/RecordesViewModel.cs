using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PacManUno.Services;

namespace PacManUno.ViewModels;

public class RecordesViewModel : INotifyPropertyChanged
{
    private List<string> _recordes = new List<string>();
    public List<string> Recordes
    {
        get => _recordes;
        set
        {
            _recordes = value;
            OnPropertyChanged();
        }
    }

    public RecordesViewModel()
    {
        LoadScores();
    }

    private async void LoadScores()
    {
        var scores = await ScoreService.LoadScoresAsync();
        var list = new List<string>();
        foreach (var s in scores)
        {
            list.Add($"{s.Name} - {s.Score}");
        }
        Recordes = list;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
