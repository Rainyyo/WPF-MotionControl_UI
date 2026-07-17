using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class TopMoveCamera3DCalibDialogViewModel : TopMoveCamera3DCalibViewModel, IDialogAware
    {
        public string Title { get; set; }
        public TopMoveCamera3DCalibDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "上移动相机空间标定";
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
