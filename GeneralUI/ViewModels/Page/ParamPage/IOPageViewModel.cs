using GeneralMotionControlProject.WPF;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.ViewModels.Page.ParamPage
{
    public class IOPageViewModel : NavigationViewModel
    {
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入

        }
        #endregion
        public IOPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            
        }
    }
}
