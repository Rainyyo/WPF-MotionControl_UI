using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionBlobRectangleDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionBlobRectangleDialog : UserControl
    {
        public FunctionBlobRectangleDialog()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionBlobRectangleDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
