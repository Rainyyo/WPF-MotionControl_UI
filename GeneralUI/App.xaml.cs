using System;
using System.Threading;
using System.Windows;
using GeneralUI.Views;
using Prism.Ioc;

namespace GeneralUI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        private SplashWindow? _splash;
        protected override void OnStartup(StartupEventArgs e)
        {
            const string appName = "GeneralUI";
            bool createdNew;
            _ = new Mutex(true, appName, out createdNew);

            if (!createdNew)
            {
                MessageBox.Show("GeneralUI软件已开启", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                Environment.Exit(0);
            }

            // 1. 显示加载界面（Topmost，覆盖在主窗口上面）
            _splash = new SplashWindow();
            _splash.Report(5, "正在启动...");
            _splash.Show();

            // 2. Prism 正常初始化（创建主窗口但不显示）
            base.OnStartup(e);
        }
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }
        protected override void InitializeShell(Window shell)
        {
            Application.Current.MainWindow = shell;
            // 不调用 shell.Show() —— 主窗口将在 Splash 关闭时显示
        }

        /// <summary>
        /// 外部可调用 — 先显示主窗口，再关闭启动界面
        /// </summary>
        public static void CloseSplash()
        {
            var inst = SplashWindow.Instance;
            if (inst != null)
            {
                inst.Dispatcher.Invoke(() =>
                {
                    // 先显示主窗口
                    if (Application.Current.MainWindow != null)
                    {
                        Application.Current.MainWindow.Show();
                    }
                    // 再关闭加载界面
                    inst.Close();
                });
            }
        }
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {

        }

    }
}
