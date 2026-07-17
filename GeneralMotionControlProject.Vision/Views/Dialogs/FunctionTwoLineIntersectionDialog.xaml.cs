using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionTwoLineIntersectionDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionTwoLineIntersectionDialog : UserControl
    {
        public FunctionTwoLineIntersectionDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionTwoLineIntersectionDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
