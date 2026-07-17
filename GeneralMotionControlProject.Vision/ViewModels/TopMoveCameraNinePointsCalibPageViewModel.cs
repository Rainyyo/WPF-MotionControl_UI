using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using Prism.Ioc;
using Prism.Regions;
using System;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class TopMoveCameraNinePointsCalibPageViewModel : TopMoveCameraNinePointsCalibViewModel, INavigationAware
    {
        public string Title { get; set; }
        public TopMoveCameraNinePointsCalibPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "上相机9点标定";
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            ExitAciton();
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            EntranceAction();
        }
    }
}
