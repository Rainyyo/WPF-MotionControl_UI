using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Calibs
{
    /// <summary>
    /// TopMoveCameraNinePointsCalibView.xaml 的交互逻辑
    /// </summary>
    public partial class TopMoveCameraNinePointsCalibView : UserControl
    {
        public TopMoveCameraNinePointsCalibView()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is TopMoveCameraNinePointsCalibViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
