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

namespace GeneralUI.Views.Page.Home
{
    /// <summary>
    /// HandView2.xaml 的交互逻辑
    /// </summary>
    public partial class HandView2 : UserControl
    {
        public HandView2()
        {
            InitializeComponent();
        }
        private void MsgTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            MsgTextBox.ScrollToEnd();
        }

        private void ClearMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MsgTextBox.Clear();
        }
    }
}
