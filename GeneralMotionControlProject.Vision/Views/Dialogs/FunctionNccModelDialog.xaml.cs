using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionNccModelDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionNccModelDialog : UserControl
    {
        public FunctionNccModelDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionNccModelDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
