using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class TopMoveCameraNinePointsCalibSingleImageDialogViewModel : TopMoveCameraNinePointsCalibSingleImageViewModel, IDialogAware
    {
        public string Title { get; set; }
        public TopMoveCameraNinePointsCalibSingleImageDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "上相机单图片标定";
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
