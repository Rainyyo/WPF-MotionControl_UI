using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using Prism.Ioc;
using Prism.Regions;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class TopMoveCamera3DCalibPageViewModel : TopMoveCamera3DCalibViewModel, INavigationAware
    {
        public TopMoveCamera3DCalibPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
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
