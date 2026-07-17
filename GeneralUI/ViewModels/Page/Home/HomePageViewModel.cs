using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DryIoc;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;

namespace GeneralUI.ViewModels.Page.Home
{
    public class HomePageViewModel : NavigationViewModel
    {
        private readonly IRegionManager regionManager;
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            regionManager.RequestNavigate("LeftHandRegion", "HandView1");
            regionManager.RequestNavigate("RightHandRegion", "HandView2");
            regionManager.RequestNavigate("WorkMapRegion", "WorkMapPage");
            regionManager.Regions["CameraCalibPageRegion"].RequestNavigate("VisionProgramPage");
        }
        public HomePageViewModel(IContainerProvider _containerProvider, IRegionManager _regionManager) : base(_containerProvider)
        {
            regionManager = _regionManager;
            aggregator.ResgiterMessage((arg) => 
            {
                string[] strs = arg.Message.Split(":");
                switch (strs[0])
                {
                    case "ChangePartNum":
                        {
                           
                        }
                        break;
                    default:
                        break;
                }
            });
        }
    }
}
