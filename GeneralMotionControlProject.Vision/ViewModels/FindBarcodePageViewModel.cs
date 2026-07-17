using GeneralMotionControlProject.Vision.ViewModels.Barcodes;
using Prism.Ioc;
using Prism.Regions;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class FindBarcodePageViewModel : FindBarcodeViewModel, INavigationAware
    {
        public FindBarcodePageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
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
