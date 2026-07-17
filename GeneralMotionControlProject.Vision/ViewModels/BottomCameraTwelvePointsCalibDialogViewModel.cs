using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class BottomCameraTwelvePointsCalibDialogViewModel : BottomCameraTwelvePointsCalibViewModel, IDialogAware
    {
        public string Title { get; set; }
        public BottomCameraTwelvePointsCalibDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "下相机12点标定";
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
