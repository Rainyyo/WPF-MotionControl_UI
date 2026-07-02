using System.Windows.Input;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;

namespace GeneralUI.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IRegionManager regionManager;

        private string _title = "Prism Application";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        private bool _sidebarVisible = false;
        public bool SidebarVisible
        {
            get { return _sidebarVisible; }
            set { SetProperty(ref _sidebarVisible, value); }
        }
        private DelegateCommand _AppLoadedEventCommand;
        public DelegateCommand AppLoadedEventCommand => _AppLoadedEventCommand ??= new DelegateCommand(() =>
        {
            // TODO: 实现命令逻辑
            regionManager.Regions["ContentRegion"].RequestNavigate("HomePage");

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
        });

        public MainWindowViewModel(IRegionManager _regionManager, IContainerProvider containerProvider)
        {
            regionManager = _regionManager;
            regionManager.Regions["ContentRegion"].RequestNavigate("HomePage");
            regionManager.Regions["SidebarVisible"].RequestNavigate("SidebarPage");
        }
    }
}