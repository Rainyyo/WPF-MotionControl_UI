using System;
using System.Threading;
using System.Windows;
using AssistService.Wpf_Service;
using GeneralUI.ViewModels.Page;
using GeneralUI.ViewModels.Dialog;
using GeneralUI.Views;
using GeneralUI.Views.Dialog;
using GeneralUI.Views.Page;
using Prism.Ioc;

namespace GeneralUI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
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

            // Prism 正常初始化
            base.OnStartup(e);
        }

        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void InitializeShell(Window shell)
        {
            Application.Current.MainWindow = shell;
            shell.Show();
            shell.Hide();

            var splashWindow = Container.Resolve<SplashWindow>();
            splashWindow.Show();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.Register<IDialogHostService, DialogHostService>();
            containerRegistry.RegisterDialog<AddNewPartNumView, AddNewPartNumViewModel>();


            containerRegistry.RegisterForNavigation<HomePage, HomePageViewModel>();
            containerRegistry.RegisterForNavigation<SidebarPage, SidebarPageViewModel>();
            containerRegistry.RegisterForNavigation<PartNumPage, PartNumPageViewModel>();

        }

    }
}
