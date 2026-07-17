using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionBoundaryDeterminationDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionBoundaryDeterminationDialog : UserControl
    {
        public FunctionBoundaryDeterminationDialog()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionBoundaryDeterminationDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
