using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Views.Page.CameraPage;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.ViewModels.Page.CameraPage
{
    public class ACameraPageViewModel : NavigationViewModel
    {
        private readonly IRegionManager regionManager;      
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
            regionManager.Regions["CameraCalibPageRegion"].RequestNavigate("VisionProgramPage");
            //regionManager.RequestNavigate("CameraCalibPageRegion", "CameraCalibPage");
        }
        #endregion
        public ACameraPageViewModel(IContainerProvider containerProvider, IRegionManager _regionManager) : base(containerProvider)
        {
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
            regionManager = _regionManager;
        }
    }
}
