using GeneralMotionControlProject.Vision.Services;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GeneralUI.Views.Page.CameraPage
{
    /// <summary>
    /// CameraCalibPage.xaml 的交互逻辑
    /// </summary>
    public partial class CameraCalibPage : UserControl
    {
        public CameraCalibPage(IContainerProvider containerProvider)
        {
            InitializeComponent();
            var _drawROI = containerProvider.Resolve<IDrawROI>("CameraCalibDrawROI_Region");
            _drawROI.ImageViewer1 = CameraImageViewer;
        }
    }
}
