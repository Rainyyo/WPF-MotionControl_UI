using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using GeneralMotionControlProject.WPF;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;

namespace GeneralUI.ViewModels.Page
{
    public class PartNumPageViewModel:NavigationViewModel
    {

        private DelegateCommand _addCommand;
        public DelegateCommand AddCommand => _addCommand ??= new DelegateCommand(() =>
        {
            // TODO: 实现命令逻辑
            IDialogParameters param = new DialogParameters();
            dialogService.ShowDialog("AddNewPartNumView", param, arg =>
            {
                if (arg.Result == ButtonResult.OK)
                {
                    if (!string.IsNullOrEmpty(param.GetValue<string>("PartNumName")))
                    {
                    }
                    else
                    {
                        MessageBox.Show("料号名不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {

                }
            });

        });
        public PartNumPageViewModel(IContainerProvider containerProvider):base(containerProvider)
        {
            
        }
    }
}
