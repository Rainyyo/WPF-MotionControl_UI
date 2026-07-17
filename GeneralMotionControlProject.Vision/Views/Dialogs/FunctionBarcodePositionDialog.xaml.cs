using GeneralMotionControlProject.Vision.ViewModels.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Dialogs
{
    /// <summary>
    /// FunctionBarcodePositionDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionBarcodePositionDialog : UserControl
    {
        public FunctionBarcodePositionDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionBarcodePositionDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
