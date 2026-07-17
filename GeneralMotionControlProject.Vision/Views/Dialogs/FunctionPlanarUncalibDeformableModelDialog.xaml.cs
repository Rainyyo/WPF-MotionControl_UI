using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Dialogs
{
    /// <summary>
    /// FunctionPlanarUncalibDeformableModelDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionPlanarUncalibDeformableModelDialog : UserControl
    {
        public FunctionPlanarUncalibDeformableModelDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionPlanarUncalibDeformableModelDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
