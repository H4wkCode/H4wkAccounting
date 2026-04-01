using System.Windows;
using H4wkAccounting.Data;

namespace H4wkAccounting;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        AppDbContext.EnsureCreated();
    }
}
