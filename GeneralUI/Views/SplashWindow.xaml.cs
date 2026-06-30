using System;
using System.Windows;
using System.Windows.Threading;

namespace GeneralUI.Views
{
    /// <summary>
    /// 启动加载界面 — 显示真实进度，加载完成后自动切换到主窗口
    /// </summary>
    public partial class SplashWindow : Window
    {
        /// <summary>全局单例，方便各处报告进度</summary>
        public static SplashWindow? Instance { get; private set; }

        /// <summary>当前进度 0-100</summary>
        public int CurrentProgress { get; private set; }

        private DispatcherTimer? _switchTimer;

        public SplashWindow()
        {
            InitializeComponent();
            Instance = this;

            // 启动时报告初始进度
            Report(5, "正在启动...");

            // 每200毫秒增加一点进度，10秒内从5%走到100%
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

                    // 均匀增加，10秒走完剩余95%
                    int next = Math.Min(current + 10, 100);
                    string status = next >= 100
                        ? "加载完成，正在进入..."
                        : $"正在加载... ({next}%)";
                    Report(next, status);
                },
                Dispatcher);
            progressTimer.Start();
        }

        /// <summary>
        /// 更新进度
        /// </summary>
        /// <param name="percent">0-100</param>
        /// <param name="status">状态描述文字</param>
        public void Report(int percent, string status)
        {
            Dispatcher.Invoke(() =>
            {
                CurrentProgress = percent;
                ProgressFill.Width = 320.0 * percent / 100.0;
                PercentText.Text = $"{percent}%";
                StatusText.Text = status;

                // 进度到100%时，用定时器延迟切换，避免Close()导致程序退出
                if (percent >= 100)
                {
                    EnterButton.IsEnabled = true;

                    // 停止之前的定时器（如果有）
                    _switchTimer?.Stop();

                    // 500ms后切换到主窗口
                    _switchTimer = new DispatcherTimer(
                        TimeSpan.FromMilliseconds(500),
                        DispatcherPriority.Normal,
                        (s, e) =>
                        {
                            ((DispatcherTimer)s).Stop();
                            _switchTimer = null;

                            // 先创建并显示主窗口，再关闭启动窗口
                            // 这样WPF不会认为所有窗口都关闭了
                            var mainWindow = new Views.MainWindow();
                            Application.Current.MainWindow = mainWindow;
                            mainWindow.Show();

                            // 延迟一小会儿再关闭启动窗口，确保主窗口已渲染
                            Dispatcher.BeginInvoke(new Action(() =>
                            {
                                Close();
                            }), DispatcherPriority.ContextIdle);
                        },
                        Dispatcher);
                    _switchTimer.Start();
                }
            });
        }

        /// <summary>
        /// 按钮点击 — 手动切换到主窗口
        /// </summary>
        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentProgress >= 100)
            {
                Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Instance = null;

            // 清理定时器
            _switchTimer?.Stop();
        }
    }
}