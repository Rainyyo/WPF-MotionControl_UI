using System;
using System.Text;
using System.Windows;
using System.Windows.Input;
using AssistService.Wpf_Service;
using GeneralUI.Views.Page;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;

namespace GeneralUI.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IEventAggregator aggregator;
        private readonly IRegionManager regionManager;
        public string Title { get; set; } = "Prism Application";        
        public string Version { get; set; } = "1.0.0";
        private bool _sidebarVisible = false;
        public bool SidebarVisible
        {
            get { return _sidebarVisible; }
            set { SetProperty(ref _sidebarVisible, value); }
        }
        private string _curPartNum="Test";
        public string CurPartNum
        {
            get { return _curPartNum; }
            set { SetProperty(ref _curPartNum, value); }
        }
        private DelegateCommand _AppLoadedEventCommand;
        public DelegateCommand AppLoadedEventCommand => _AppLoadedEventCommand ??= new DelegateCommand(() =>
        {
            // TODO: 实现命令逻辑
            {
                Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                  {
                      regionManager.RequestNavigate("ContentRegion", "HomePage");
                      regionManager.RequestNavigate("SidebarRegion", "SidebarPage");
                  }), System.Windows.Threading.DispatcherPriority.ContextIdle); 
            }

        });
        // 侧边栏切换命令
        private DelegateCommand _toggleSidebarCommand;
        public DelegateCommand ToggleSidebarCommand => _toggleSidebarCommand ??= new DelegateCommand(() =>
        {
            SidebarVisible = !SidebarVisible;
           
        });

        // 主页导航命令
        private DelegateCommand _homeCommand;
        public DelegateCommand HomeCommand => _homeCommand ??= new DelegateCommand(() =>
        {
            // TODO: 切换到主页Region
            regionManager.RequestNavigate("ContentRegion", "HomePage");
        });

        // 参数配置导航命令
        private DelegateCommand _paramsConfigCommand;
        public DelegateCommand ParamsConfigCommand => _paramsConfigCommand ??= new DelegateCommand(() =>
        {
            // TODO: 切换到参数配置Region
        });

        // 料号导航命令
        private DelegateCommand _materialCommand;
        public DelegateCommand MaterialCommand => _materialCommand ??= new DelegateCommand(() =>
        {
            // TODO: 切换到料号Region            
            regionManager.RequestNavigate("ContentRegion", "PartNumPage");
        });

        public MainWindowViewModel(IRegionManager _regionManager, IContainerProvider containerProvider)
        {
            regionManager = _regionManager;
            aggregator = containerProvider.Resolve<IEventAggregator>();
            aggregator.ResgiterMessageUI(arg => {
                string[] strs = arg.Message.Split(';');
                switch (strs[0])
                {
                    case "ok":
                        {
                            AppLoadedEventCommand.Execute();//执行
                        }
                        break;
                    case "ChangePartNum":
                        {
                        
                        }
                        break;
                    default:
                        break;
                }
            }, "load");
        }
    }
}