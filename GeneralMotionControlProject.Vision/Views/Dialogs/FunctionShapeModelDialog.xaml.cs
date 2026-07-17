using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionShapeModelDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionShapeModelDialog
    {
        public FunctionShapeModelDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionShapeModelDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
