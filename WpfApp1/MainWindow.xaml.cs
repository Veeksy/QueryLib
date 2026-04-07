using Microsoft.Extensions.Configuration;
using Serilog;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using WpfApp1.Model;

namespace WpfApp1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private ObservableCollection<EnvVariable> _variables;
    private IConfiguration _config;

    public MainWindow()
    {
        InitializeComponent();
        InitConfig();
        InitLogger();
        LoadVariables();
    }

    private void InitConfig()
    {
        _config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
    }

    private void InitLogger()
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.File($"test-sms-wpf-app-{DateTime.Now:yyyyMMdd}.log",
                          rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }

    private void LoadVariables()
    {
        var names = _config.GetSection("EnvVariables").Get<string[]>();

        _variables = new ObservableCollection<EnvVariable>();

        foreach (var name in names)
        {
            var value = Environment.GetEnvironmentVariable($"VALUE_{name}", EnvironmentVariableTarget.User);
            var comment = Environment.GetEnvironmentVariable($"COMMENT_{name}", EnvironmentVariableTarget.User);

            _variables.Add(new EnvVariable
            {
                Name = name,
                Value = value ?? "default_value",
                Comment = comment ?? "default_value"
            });
        }

        EnvGrid.ItemsSource = _variables;
    }
}