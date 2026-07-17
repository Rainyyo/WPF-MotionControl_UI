using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Calibs
{
    /// <summary>
    /// BottomCameraTwelvePointsCalibView.xaml 的交互逻辑
    /// </summary>
    public partial class BottomCameraTwelvePointsCalibView : UserControl
    {
        public BottomCameraTwelvePointsCalibView()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is BottomCameraTwelvePointsCalibViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
