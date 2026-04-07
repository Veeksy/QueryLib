using System.ComponentModel;
using System.Windows.Threading;

namespace WpfApp1.Model;

public class EnvVariable : INotifyPropertyChanged
{
    private string _value;
    private string _comment;
    private DispatcherTimer _valueTimer;
    private DispatcherTimer _commentTimer;

    public string Name { get; set; }

    public string Value
    {
        get => _value;
        set
        {
            if (_value == value) return;

            _value = value;
            OnPropertyChanged(nameof(Value));

            DebounceSaveValue();
        }
    }

    public string Comment
    {
        get => _comment;
        set
        {
            if (_comment == value) return;

            _comment = value;
            OnPropertyChanged(nameof(Comment));

            DebounceSaveComment();
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private void DebounceSaveValue()
    {
        _valueTimer?.Stop();
        _valueTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };
        _valueTimer.Tick += (s, e) =>
        {
            _valueTimer.Stop();
            SaveValueToEnvironment();
        };
        _valueTimer.Start();
    }

    private void DebounceSaveComment()
    {
        _commentTimer?.Stop();
        _commentTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };
        _commentTimer.Tick += (s, e) =>
        {
            _commentTimer.Stop();
            SaveCommentToEnvironment();
        };
        _commentTimer.Start();
    }

    private void SaveValueToEnvironment()
    {
        try
        {
            Environment.SetEnvironmentVariable(
                $"VALUE_{Name}",
                Value ?? "",
                EnvironmentVariableTarget.User);

            Serilog.Log.Information($"Auto update: {Name} = {Value}");
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, $"Failed to save {Name}");
        }
    }

    private void SaveCommentToEnvironment()
    {
        try
        {
            Environment.SetEnvironmentVariable(
                $"COMMENT_{Name}",
                Comment ?? "",
                EnvironmentVariableTarget.User);

            Serilog.Log.Information($"Auto update comment: {Name} = {Comment}");
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, $"Failed to save comment for {Name}");
        }
    }
}