using LeaderCCSLaserUI.ViewModels.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace LeaderCCSLaserUI.Views.Dialogs.VisionProgram
{
    /// <summary>
    /// FunctionTwoLineAndPointDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionTwoLineAndPointDialog : UserControl
    {
        public FunctionTwoLineAndPointDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionTwoLineAndPointDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
