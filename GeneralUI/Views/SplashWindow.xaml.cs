using System;
using System.Windows;
using System.Windows.Threading;
using GeneralMotionControlProject.WPF.Extensions;
using Prism.Events;

namespace GeneralUI.Views
{
    /// <summary>
    /// 启动加载界面。加载完成后恢复 Prism 已创建的主窗口。
    /// </summary>
    public partial class SplashWindow : Window
    {
        private readonly IEventAggregator _aggregator;
        public static SplashWindow? Instance { get; private set; }

        public int CurrentProgress { get; private set; }

        public SplashWindow(IEventAggregator aggregator)
        {
            _aggregator = aggregator;
            InitializeComponent();
            Instance = this;

            Report(5, "正在启动...");

            var progressTimer = new DispatcherTimer(
                TimeSpan.FromMilliseconds(200),
                DispatcherPriority.Normal,
                (s, e) =>
                {
                    var timer = (DispatcherTimer)s;
                    var current = CurrentProgress;
                    if (current >= 100)
                    {
                        timer.Stop();
                        return;
                    }

                    int next = Math.Min(current + 10, 100);
                    string status = next >= 100
                        ? "加载完成，正在进入..."
                        : $"正在加载... ({next}%)";
                    Report(next, status);
                },
                Dispatcher);
            progressTimer.Start();
        }

        public void Report(int percent, string status)
        {
            Dispatcher.Invoke(() =>
            {
                CurrentProgress = percent;
                ProgressFill.Width = 320.0 * percent / 100.0;
                PercentText.Text = $"{percent}%";
                StatusText.Text = status;

                if (percent >= 100)
                {
                    //EnterButton.IsEnabled = true;

                    //// 停止之前的定时器（如果有）
                    //_switchTimer?.Stop();

                    //// 500ms后切换到主窗口
                    //_switchTimer = new DispatcherTimer(
                    //    TimeSpan.FromMilliseconds(500),
                    //    DispatcherPriority.Normal,
                    //    (s, e) =>
                    //    {
                    //        ((DispatcherTimer)s).Stop();
                    //        _switchTimer = null;

                    //        // 先创建并显示主窗口，再关闭启动窗口
                    //        // 这样WPF不会认为所有窗口都关闭了
                    //        var mainWindow = new Views.MainWindow();
                    //        Application.Current.MainWindow = mainWindow;
                    //        mainWindow.Show();

                    //        // 延迟一小会儿再关闭启动窗口，确保主窗口已渲染
                    //        Dispatcher.BeginInvoke(new Action(() =>
                    //        {
                    //            Close();
                    //        }), DispatcherPriority.ContextIdle);
                    //    },
                    //    Dispatcher);
                    //_switchTimer.Start();

                    _aggregator.SendMessage("ok", "load");
                    ShowMainWindow();
                    Close();
                }
            });
        }

        private void ShowMainWindow()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null && !mainWindow.IsVisible)
            {
                mainWindow.Show();
            }

            mainWindow?.Activate();
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentProgress >= 100)
            {
                ShowMainWindow();
                Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Instance = null;
        }
    }
}
