using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Views.Page.CameraPage;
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
            //regionManager?.Regions["CameraCalibPageRegion"].RequestNavigate("VisionProgramPage");
            //regionManager.RequestNavigate("CameraCalibPageRegion", "CameraCalibPage");
            // 🔥 关键：延迟执行，确保 Region 已经创建
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                _regionManager.Regions["CameraCalibPageRegion"].RequestNavigate("CameraCalibPage");
                _regionManager.Regions["VisionProgramsRegion"].RequestNavigate("VisionProgramPage");
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }
        #endregion
        public ACameraPageViewModel(IContainerProvider containerProvider, IRegionManager regionManager) : base(containerProvider)
        {
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
            _regionManager = regionManager;
        }
        private void NavigateToCameraCalibPage()
        {
            try
            {
                // 检查 Region 是否存在
                if (_regionManager.Regions.ContainsRegionWithName("CameraCalibPageRegion"))
                {
                    _regionManager.RequestNavigate("CameraCalibPageRegion", "CameraCalibPage");
                }
                else
                {
                    // Region 还不存在，监听添加事件
                    _regionManager.Regions.CollectionChanged += (s, e) =>
                    {
                        if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
                        {
                            foreach (IRegion region in e.NewItems)
                            {
                                if (region.Name == "CameraCalibPageRegion")
                                {
                                    _regionManager.RequestNavigate("CameraCalibPageRegion", "CameraCalibPage");
                                    break;
                                }
                            }
                        }
                    };

                    // 或者重试一次
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (_regionManager.Regions.ContainsRegionWithName("CameraCalibPageRegion"))
                        {
                            _regionManager.RequestNavigate("CameraCalibPageRegion", "VisionProgramPage");
                        }
                    }), System.Windows.Threading.DispatcherPriority.Render);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"导航失败: {ex.Message}");
            }
        }
    }
}
