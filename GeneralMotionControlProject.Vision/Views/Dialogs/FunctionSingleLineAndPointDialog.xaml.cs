using LeaderCCSLaserUI.ViewModels.Dialogs.VisionProgram;
using System.Windows;
using System.Windows.Controls;

namespace LeaderCCSLaserUI.Views.Dialogs.VisionProgram
{
    /// <summary>
    /// FunctionSingleLineAndPointDialog.xaml 的交互逻辑
    /// </summary>
    public partial class FunctionSingleLineAndPointDialog : UserControl
    {
        public FunctionSingleLineAndPointDialog()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FunctionSingleLineAndPointDialogViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
