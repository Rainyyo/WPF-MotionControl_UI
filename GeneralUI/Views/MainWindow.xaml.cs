using HandyControl.Tools.Extension;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using MessageBox = HandyControl.Controls.MessageBox;
namespace GeneralUI.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // 最小化
        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        // 最大化/还原切换
        private void MaximizeRestore_Click(object sender, RoutedEventArgs e)
        {
            WindowState = (WindowState == WindowState.Maximized)
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        // 关闭
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // 拖拽移动窗口
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (e.GetPosition(this).Y < 32)
            {
                DragMove();
            }
            base.OnMouseLeftButtonDown(e);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if( MessageBox.Show("你确定关闭软件吗?", "关闭", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // TODO: 在此添加关闭前的保存逻辑
            }
            else
            {
                e.Cancel = true;
                return;
            }
            base.OnClosing(e);
        }
    }
}