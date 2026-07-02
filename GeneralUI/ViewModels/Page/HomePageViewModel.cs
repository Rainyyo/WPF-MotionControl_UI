using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssistService.Wpf_Service;
using DryIoc;
using Prism.Ioc;
using Prism.Regions;

namespace GeneralUI.ViewModels.Page
{
    public class HomePageViewModel : NavigationViewModel
    {
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }

        /// <summary>进入页面时加载料盘位置数据</summary>
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
          
        }
        public HomePageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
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
