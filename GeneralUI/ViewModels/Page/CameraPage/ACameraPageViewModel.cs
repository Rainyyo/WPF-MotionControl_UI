using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Views.Page.CameraPage;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GeneralUI.ViewModels.Page.CameraPage
{
    public class ACameraPageViewModel : NavigationViewModel
    {
        private readonly IRegionManager _regionManager;
        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        private Role curRole;
        public Role CurRole
        {
            get { return curRole; }
            set { SetProperty(ref curRole, value); }
        }
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入
            var loginstate = _authnAndAuthzService.GetLoginState();
            CurRole = loginstate.Role;           
            // 🔥 关键：延迟执行，确保 Region 已经创建
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                _regionManager.Regions["VisionProgramsRegion"].RequestNavigate("VisionProgramPage");
                _regionManager.Regions["TechFlyPointRegion"].RequestNavigate("TechFlyPointPage");
                //_regionManager.Regions["FindBarcodePageRegion"].RequestNavigate("BarcodePage");
                _regionManager.Regions["CameraCalibPageRegion"].RequestNavigate("CameraCalibPage");
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }
        #endregion
        public ACameraPageViewModel(IContainerProvider containerProvider, IRegionManager regionManager) : base(containerProvider)
        {
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
            _regionManager = regionManager;
        }
    }
}
