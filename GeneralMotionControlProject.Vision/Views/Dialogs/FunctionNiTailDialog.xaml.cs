using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionNiTailDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionNiTailDialog : UserControl
    {
        public FunctionNiTailDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionNiTailDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
