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

namespace GeneralUI.ViewModels.Page
{
    public class HomePageViewModel : NavigationViewModel
    {
        private DelegateCommand _clickCMD;
        public DelegateCommand ClickCMD => _clickCMD ??= new DelegateCommand(() =>
        {
            // TODO: 实现命令逻辑

        });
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
