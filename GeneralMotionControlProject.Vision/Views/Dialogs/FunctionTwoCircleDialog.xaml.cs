using GeneralMotionControlProject.Vision.ViewModels.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Dialogs
{
    /// <summary>
    /// FunctionTwoCircleDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionTwoCircleDialog : UserControl
    {
        public FunctionTwoCircleDialog()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionTwoCircleDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
