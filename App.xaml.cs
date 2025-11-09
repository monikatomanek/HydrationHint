using System.Windows;

namespace HydrationHint
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var setupWindow = new SetupWindow();
            setupWindow.Show();
        }
    }
}
