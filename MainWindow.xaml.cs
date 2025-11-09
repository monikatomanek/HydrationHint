using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace HydrationHint
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer intervalTimer;
        private readonly DispatcherTimer hideTimer;
        private readonly string animationStyle;
        private readonly TimeSpan reminderInterval;
        private readonly Random rng = new();
        private readonly MediaPlayer dropSound = new();
        private readonly MediaPlayer rainSound = new();
        private readonly double volume;

        public MainWindow() : this("Droplet", TimeSpan.FromMinutes(30), 0.5) { }

        public MainWindow(string animationStyle, TimeSpan interval, double volume)
        {
            InitializeComponent();

            this.animationStyle = animationStyle;
            this.reminderInterval = interval;
            this.volume = volume;

            Left = SystemParameters.PrimaryScreenWidth - Width - 20;
            Top = SystemParameters.PrimaryScreenHeight - Height - 60;

            dropSound.Open(new Uri("Assets/droplet.wav", UriKind.Relative));
            rainSound.Open(new Uri("Assets/rain.wav", UriKind.Relative));

            dropSound.Volume = volume;
            rainSound.Volume = volume;

            this.Hide();
            Loaded += (_, _) => RainCanvas.UpdateLayout();

            intervalTimer = new DispatcherTimer { Interval = reminderInterval };
            intervalTimer.Tick += ShowAnimation;
            intervalTimer.Start();

            hideTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) }; // Match sound duration
            hideTimer.Tick += HideAnimation;
        }

        private void ShowAnimation(object? sender, EventArgs e)
        {
            if (!IsLoaded || Visibility != Visibility.Visible)
            {
                try { Show(); }
                catch { return; }
            }

            for (int i = RainCanvas.Children.Count - 1; i >= 0; i--)
            {
                if (RainCanvas.Children[i] != Droplet)
                    RainCanvas.Children.RemoveAt(i);
            }

            switch (animationStyle)
            {
                case "Droplet":
                    AnimateDroplet();
                    PlayWithFade(dropSound);
                    break;
                case "Rain":
                    AnimateRain();
                    PlayWithFade(rainSound, loop: true);
                    break;
                case "Wave":
                    AnimateWave();
                    break;
                default:
                    AnimateDroplet();
                    PlayWithFade(dropSound);
                    break;
            }

            intervalTimer.Stop();
            hideTimer.Start();
        }

        private void HideAnimation(object? sender, EventArgs e)
        {
            FadeVolume(dropSound, 0, 2);
            FadeVolume(rainSound, 0, 2);

            hideTimer.Stop();
            intervalTimer.Start();

            DispatcherTimer closeTimer = new() { Interval = TimeSpan.FromSeconds(2.1) };
            closeTimer.Tick += (s, _) =>
            {
                closeTimer.Stop();
                this.Hide();
                if (animationStyle == "Rain")
                    rainSound.Stop();
            };
            closeTimer.Start();
        }

        private void AnimateDroplet()
        {
            var scaleTransform = new ScaleTransform(1.0, 1.0);
            Droplet.RenderTransform = scaleTransform;

            var opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(1),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(5),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };

            var scaleAnimation = new DoubleAnimation
            {
                From = 0.8,
                To = 1.2,
                Duration = TimeSpan.FromSeconds(1),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(5),
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseInOut }
            };

            var glow = new DropShadowEffect
            {
                Color = Colors.LightBlue,
                BlurRadius = 20,
                Opacity = 0.5,
                ShadowDepth = 0
            };
            Droplet.Effect = glow;

            Droplet.BeginAnimation(OpacityProperty, opacityAnimation);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
        }

        private void AnimateRain()
        {
            int dropCount = 12;

            for (int i = 0; i < dropCount; i++)
            {
                var drop = new Ellipse
                {
                    Width = 5,
                    Height = 10,
                    Fill = new SolidColorBrush(Color.FromArgb(180, 135, 206, 250)),
                    Opacity = 0.9
                };

                double left = rng.Next(0, (int)(RainCanvas.ActualWidth - 10));
                Canvas.SetLeft(drop, left);
                Canvas.SetTop(drop, -15);
                RainCanvas.Children.Add(drop);

                var animation = new DoubleAnimation
                {
                    From = -15,
                    To = RainCanvas.ActualHeight - 10,
                    Duration = TimeSpan.FromSeconds(10),
                    BeginTime = TimeSpan.FromSeconds(rng.NextDouble() * 2),
                    FillBehavior = FillBehavior.Stop
                };

                animation.Completed += (s, e) =>
                {
                    RainCanvas.Children.Remove(drop);
                    CreateSplash(left, RainCanvas.ActualHeight - 10);
                };

                drop.BeginAnimation(Canvas.TopProperty, animation);
            }
        }

        private void CreateSplash(double x, double y)
        {
            var splash = new Ellipse
            {
                Width = 5,
                Height = 5,
                Stroke = Brushes.LightBlue,
                StrokeThickness = 2,
                Opacity = 0.8
            };

            Canvas.SetLeft(splash, x);
            Canvas.SetTop(splash, y);
            RainCanvas.Children.Add(splash);

            var sizeAnimation = new DoubleAnimation { From = 5, To = 15, Duration = TimeSpan.FromSeconds(0.5) };
            var fadeAnimation = new DoubleAnimation { From = 0.8, To = 0, Duration = TimeSpan.FromSeconds(0.5) };

            sizeAnimation.Completed += (s, e) => RainCanvas.Children.Remove(splash);

            splash.BeginAnimation(WidthProperty, sizeAnimation);
            splash.BeginAnimation(HeightProperty, sizeAnimation);
            splash.BeginAnimation(OpacityProperty, fadeAnimation);
        }

        private void AnimateWave()
        {
            // Not implemented yet
        }

        private void PlayWithFade(MediaPlayer player, bool loop = false)
        {
            player.Position = TimeSpan.Zero;
            player.Volume = 0;
            player.Play();

            if (loop)
                player.MediaEnded += (s, e) =>
                {
                    player.Position = TimeSpan.Zero;
                    player.Play();
                };

            FadeVolume(player, volume, 2);
        }

        private void FadeVolume(MediaPlayer player, double targetVolume, double durationSeconds)
        {
            double step = 0.05;
            double interval = 50;
            double currentVolume = player.Volume;
            double steps = durationSeconds * 1000 / interval;
            double volumeStep = (targetVolume - currentVolume) / steps;

            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(interval) };
            timer.Tick += (s, e) =>
            {
                currentVolume += volumeStep;
                if ((volumeStep > 0 && currentVolume >= targetVolume) ||
                    (volumeStep < 0 && currentVolume <= targetVolume))
                {
                    player.Volume = targetVolume;
                    timer.Stop();
                }
                else
                {
                    player.Volume = currentVolume;
                }
            };
            timer.Start();
        }
    }
}
