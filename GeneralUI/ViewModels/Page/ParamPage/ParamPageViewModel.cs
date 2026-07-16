using GeneralMotionControlProject.WPF;
using GeneralUI.Service;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.ViewModels.Page.ParamPage
{
    public class ParamPageViewModel : NavigationViewModel
    {
        private readonly IRegionManager regionManager;
        private DelegateCommand<object> _command;
        public DelegateCommand<object> Command => _command ??= new DelegateCommand<object>((param) =>
        {
            switch (param.ToString())
            {
                case "IO":
                    regionManager.RequestNavigate("SubContentRegion", "IOPage");
                    break;
                case "点位":
                    regionManager.RequestNavigate("SubContentRegion", "PointsPage");
                    break;
                case "相机":
                    regionManager.RequestNavigate("SubContentRegion", "CammeraPage");
                    break;
                case "配置":
                    regionManager.RequestNavigate("SubContentRegion", "SettingPage");
                    break;
                case "权限":
                    regionManager.RequestNavigate("SubContentRegion", "AuthPage");
                    break;
                default:
                    break;
            }

        });

        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入
            regionManager.RequestNavigate("SubContentRegion", "IOPage");
        }
        #endregion
        public ParamPageViewModel(IContainerProvider _containerProvider, IRegionManager _regionManager ) : base(_containerProvider)
        {
            regionManager = _regionManager;
        }
    }
}
