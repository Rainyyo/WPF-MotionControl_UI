using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GeneralMotionControlProject.WPF;
using Microsoft.Xaml.Behaviors.Core;
using Prism.Ioc;

namespace GeneralUI.ViewModels.Page
{
    public   class SidebarPageViewModel: NavigationViewModel
    {
        public SidebarPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
                    
        }
    }
}
