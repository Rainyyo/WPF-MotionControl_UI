using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.Vision.Data;
using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Service;
using GeneralUI.ViewModels.Dialog;
using GeneralUI.ViewModels.Dialog.Login;
using GeneralUI.ViewModels.Page;
using GeneralUI.ViewModels.Page.CameraPage;
using GeneralUI.ViewModels.Page.Home;
using GeneralUI.ViewModels.Page.ParamPage;
using GeneralUI.Views;
using GeneralUI.Views.Dialog;
using GeneralUI.Views.Dialog.Login;
using GeneralUI.Views.Page;
using GeneralUI.Views.Page.CameraPage;
using GeneralUI.Views.Page.Home;
using GeneralUI.Views.Page.Home.ParamPage;
using GeneralUI.Views.Page.ParamPage;
using Microsoft.EntityFrameworkCore;
using Prism.Ioc;
using Prism.Modularity;
using System;
using System.IO;
using System.Threading;
using System.Windows;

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
            containerRegistry.Register<MainDbContext>();
            containerRegistry.Register<MDbContext>();

            containerRegistry.RegisterSingleton<IDrawROI, DrawROI>("DrawROI_Dialog");
            containerRegistry.RegisterSingleton<IDrawROI, DrawROI>("CameraCalibDrawROI_Region");
            containerRegistry.RegisterSingleton<IDrawROI, DrawROI>("BarcodeDrawROI_Region");
         

            containerRegistry.RegisterSingleton<Service.IPLCService, PLCService>("PLC");
            containerRegistry.RegisterSingleton<IServoModbusService, ServoModbusService>("ServoModbus");
            containerRegistry.RegisterSingleton<IGetBarcodeService, GetBarcodeHttpService>();
            containerRegistry.RegisterSingleton<IAxisCardService, AxisCardService>("GTSCard")
                ;
            containerRegistry.RegisterSingleton<IHIKCameraService, HIKCameraService>("LeftCamera");
            containerRegistry.RegisterSingleton<IHIKCameraService, HIKCameraService>("RightCamera");

            containerRegistry.RegisterSingleton<IUltrasonicService, UltrasonicBransonN01Service>("leftUltrasonic");
            containerRegistry.RegisterSingleton<IUltrasonicService, UltrasonicBransonN01Service>("rightUltrasonic");

            containerRegistry.RegisterSingleton<IUltrasonicService, UltrasonicBransonN01Service>("leftUltrasonic");
            containerRegistry.RegisterSingleton<IUltrasonicService, UltrasonicBransonN01Service>("rightUltrasonic");

            containerRegistry.Register<IDialogHostService, DialogHostService>();
            containerRegistry.Register<IAuthnAndAuthzService, AuthnAndAuthzService>();
            containerRegistry.Register<IPropertisSettingsProvider, PropertisSettingsProvider>();
            containerRegistry.RegisterDialog<AddNewPartNumView, AddNewPartNumViewModel>();
            containerRegistry.RegisterDialog<LoginDialog, LoginDialogViewModel>();
            containerRegistry.RegisterDialog<SignUpDialog, SignUpDialogViewModel>();
            containerRegistry.RegisterDialog<AddPointDialog, AddPointDialogViewModel>();
            containerRegistry.RegisterDialog<AddBarcodePointDialog, AddBarcodePointDialogViewModel>();
            containerRegistry.RegisterDialog<CameraVisionDialog, CameraVisionDialogViewModel>();
            containerRegistry.RegisterDialog<MessageAlarmDialog, MessageAlarmDialogViewModel>();
            containerRegistry.RegisterDialog<VisionAlarmDialog, VisionAlarmDialogViewModel>();

            containerRegistry.RegisterForNavigation<HomePage, HomePageViewModel>();
            containerRegistry.RegisterForNavigation<AxisJogPage, AxisJogPageViewModel>();
            containerRegistry.RegisterForNavigation<SidebarPage, SidebarPageViewModel>();
            containerRegistry.RegisterForNavigation<PartNumPage, PartNumPageViewModel>();

            containerRegistry.RegisterForNavigation<ParamPage, ParamPageViewModel>();
            containerRegistry.RegisterForNavigation<IOPage, IOPageViewModel>();
            containerRegistry.RegisterForNavigation<PointsPage, PointsPageViewModel>();
            containerRegistry.RegisterForNavigation<SettingPage, SettingPageViewModel>();

            containerRegistry.RegisterForNavigation<ACameraPage, ACameraPageViewModel>();
            containerRegistry.RegisterForNavigation<CameraCalibPage, CameraCalibPageViewModel>();
            containerRegistry.RegisterForNavigation<BarcodePage,BarcodePageViewModel>();
            containerRegistry.RegisterForNavigation<TechFlyPointPage, TechFlyPointPageViewModel>();

            containerRegistry.RegisterForNavigation<HandView1, HandView1ViewModel>();
            containerRegistry.RegisterForNavigation<HandView2, HandView2ViewModel>();
            containerRegistry.RegisterForNavigation<WorkMapPage, WorkMapPageViewModel>();   

        }
        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            moduleCatalog.AddModule<GeneralMotionControlProject.Vision.VisionModule>();
        }

    }
}
