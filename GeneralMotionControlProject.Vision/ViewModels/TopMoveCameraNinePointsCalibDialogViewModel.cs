using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class TopMoveCameraNinePointsCalibDialogViewModel : TopMoveCameraNinePointsCalibViewModel, IDialogAware
    {
        public string Title { get; set; }
        public TopMoveCameraNinePointsCalibDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
           
            Title = "移动相机9点标定";
        }

       

        public event Action<IDialogResult> RequestClose;

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            ExitAciton();
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            EntranceAction();
        }
    }
}
