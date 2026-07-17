using GeneralMotionControlProject.Vision.ViewModels.VisionPrograms;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class VisionProgramDialogViewModel : VisionProgramViewModel, IDialogAware
    {

        #region 变量

        #endregion
        #region 属性
        public string Title { set; get; }

        public event Action<IDialogResult> RequestClose;
        #endregion
        #region 导航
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
        #endregion
        #region 构造函数
        public VisionProgramDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "视觉程序";
        }
        #endregion
        #region 功能函数

        #endregion
    }
}
