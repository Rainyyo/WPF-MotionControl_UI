using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssistService.Wpf_Service;
using Prism.Ioc;

namespace GeneralUI.ViewModels.Page
{
    public class PartNumPageViewModel:NavigationViewModel
    {
        public PartNumPageViewModel(IContainerProvider containerProvider):base(containerProvider)
        {
            
        }
    }
}
