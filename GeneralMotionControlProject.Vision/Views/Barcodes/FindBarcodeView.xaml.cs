using GeneralMotionControlProject.Vision.ViewModels.Barcodes;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Barcodes
{
    /// <summary>
    /// FindBarcodeView.xaml 的交互逻辑
    /// </summary>
    public partial class FindBarcodeView : UserControl
    {
        public FindBarcodeView()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is FindBarcodeViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
