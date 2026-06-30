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
using System.Windows.Shapes;

namespace GeneralUI.Views
{
    /// <summary>
    /// 启动加载界面 — 显示真实进度，加载完成后关闭
    /// </summary>
    public partial class SplashWindow : Window
    {
        /// <summary>全局单例，方便各处报告进度</summary>
        public static SplashWindow? Instance { get; private set; }

        public SplashWindow()
        {
            InitializeComponent();
            Instance = this;
        }

        /// <summary>
        /// 更新进度
        /// </summary>
        /// <param name="percent">0-100</param>
        /// <param name="status">状态描述文字</param>
        public void Report(int percent, string status)
        {
            Dispatcher.Invoke(() =>
            {
                ProgressFill.Width = 320.0 * percent / 100.0;
                PercentText.Text = $"{percent}%";
                StatusText.Text = status;
            });
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Instance = null;
        }
    }
}

