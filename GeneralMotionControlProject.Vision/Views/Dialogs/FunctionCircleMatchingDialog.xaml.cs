using GeneralMotionControlProject.Vision.ViewModels.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Dialogs
{
    /// <summary>
    /// FunctionCircleMatchingDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionCircleMatchingDialog : UserControl
    {
        public FunctionCircleMatchingDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionCircleMatchingDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
