using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HydrationHint
{
    public partial class SetupWindow : Window
    {
        private MainWindow? mainWindow;

        public SetupWindow()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (mainWindow != null && mainWindow.IsVisible)
            {
                MessageBox.Show("Hydration hint is already running.");
                return;
            }

            string animationStyle = ((ComboBoxItem)AnimationSelector.SelectedItem)?.Content?.ToString() ?? "Droplet";
            string intervalText = ((ComboBoxItem)IntervalSelector.SelectedItem)?.Content?.ToString() ?? "30 min";
            double volume = VolumeSlider.Value;

            TimeSpan interval = intervalText switch
            {
                "1 min" => TimeSpan.FromMinutes(1),
                "30 min" => TimeSpan.FromMinutes(30),
                "1 hr" => TimeSpan.FromHours(1),
                _ => TimeSpan.FromMinutes(30)
            };

            mainWindow = new MainWindow(animationStyle, interval, volume);
            mainWindow.Show();

            StartButton.Background = Brushes.LightGreen;
            StopButton.ClearValue(Button.BackgroundProperty);
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            if (mainWindow != null)
            {
                mainWindow.Close();
                mainWindow = null;

                StopButton.Background = Brushes.IndianRed;
                StartButton.ClearValue(Button.BackgroundProperty);
            }
            else
            {
                MessageBox.Show("It's already stopped.");
            }
        }
    }
}
