using System.ComponentModel;
using System.Windows;
using AssistService.Wpf_Service;
using GeneralUI.ViewModels;

namespace GeneralUI.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            if (MessageBox.Show("你确定关闭软件吗?", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                // 直接触发当前活动页面的保存逻辑(在窗口销毁前执行)
                try
                {
                    if (DataContext is MainWindowViewModel vm)
                    {
                        foreach (var view in vm.regionManager.Regions["ContentRegion"].ActiveViews)
                        {
                            if (view is FrameworkElement fe && fe.DataContext is NavigationViewModel navVm)
                            {
                                navVm.OnNavigatedFrom(null!);
                            }
                        }
                    }
                }
                catch { /* 关闭前保存失败不阻止退出 */ }
            }
            else
            {
                e.Cancel = true;
                return;  // 关键修复:取消关闭时提前返回,不调用 base.OnClosing(e)
            }
            base.OnClosing(e);
        }
    }
}