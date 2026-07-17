using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class BottomCameraTwelvePointsCalibPageViewModel : BottomCameraTwelvePointsCalibViewModel, INavigationAware
    {
        public BottomCameraTwelvePointsCalibPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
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
