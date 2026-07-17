using GeneralMotionControlProject.Vision.ViewModels.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Dialogs
{
    /// <summary>
    /// FunctionTwoIntersectionDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionTwoIntersectionDialog : UserControl
    {
        public FunctionTwoIntersectionDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionTwoIntersectionDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
