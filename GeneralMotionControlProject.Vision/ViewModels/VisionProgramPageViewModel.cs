using GeneralMotionControlProject.Vision.ViewModels.VisionPrograms;
using Prism.Ioc;
using Prism.Regions;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class VisionProgramPageViewModel : VisionProgramViewModel, INavigationAware
    {
        public VisionProgramPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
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
