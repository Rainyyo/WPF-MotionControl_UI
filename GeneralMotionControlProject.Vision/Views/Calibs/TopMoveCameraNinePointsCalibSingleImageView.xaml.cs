using GeneralMotionControlProject.Vision.ViewModels.Calibs;
using System.Windows;
using System.Windows.Controls;

namespace GeneralMotionControlProject.Vision.Views.Calibs
{
    /// <summary>
    /// TopMoveCameraNinePointsCalibSingleImageView.xaml 的交互逻辑
    /// </summary>
    public partial class TopMoveCameraNinePointsCalibSingleImageView : UserControl
    {
        public TopMoveCameraNinePointsCalibSingleImageView()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is TopMoveCameraNinePointsCalibSingleImageViewModel vm)
            {
                vm.drawROI.ImageViewer1 = CameraImageViewer;
            }
        }
    }
}
