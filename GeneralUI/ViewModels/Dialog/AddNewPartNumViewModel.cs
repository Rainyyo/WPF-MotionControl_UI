
using GeneralMotionControlProject.WPF;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;

namespace GeneralUI.ViewModels.Dialog
{
    public class AddNewPartNumViewModel : DialogViewModel
    {
        #region 属性绑定
        private string newPartNumName;
        public string NewPartNumName
        {
            get { return newPartNumName; }
            set { SetProperty(ref newPartNumName, value); }
        }
        #endregion

        private DelegateCommand<string> _addNewPartNumCommand;
        public DelegateCommand<string> AddNewPartNumCommand => _addNewPartNumCommand ??= new DelegateCommand<string>(ExecuteAddNewPartNumCommand);

        public AddNewPartNumViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
        }

        private void ExecuteAddNewPartNumCommand(string action)
        {
            if (action == "确认")
            {
                OnRequestClose(new DialogResult(ButtonResult.OK, new DialogParameters
                {
                    { nameof(NewPartNumName), NewPartNumName }
                }));
                return;
            }

            OnRequestClose(new DialogResult(ButtonResult.Cancel));
        }
    }
}
