using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionTwoLineDistanceDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionTwoLineDistanceDialog : UserControl
    {
        public FunctionTwoLineDistanceDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionTwoLineDistanceDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
