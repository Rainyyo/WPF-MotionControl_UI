using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace GeneralUI.Views.Dialog.Login
{
    public class PasswordHelper
    {
        public static string GetPassword(DependencyObject obj)
        {
            return (string)obj.GetValue(PasswordProperty);
        }

        public static void SetPassword(DependencyObject obj, string value)
        {
            obj.SetValue(PasswordProperty, value);
        }

        // Using a DependencyProperty as the backing store for Password.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordHelper), new PropertyMetadata(null, new PropertyChangedCallback((s, e) => {
                var pwd = s as PasswordBox;
                //pwd.Password = e.NewValue.ToString();//Password我们一般不需要初始值
                pwd.PasswordChanged -= Pwd_PasswordChanged;
                pwd.PasswordChanged += Pwd_PasswordChanged;//输入变化事件
            })));

        private static void Pwd_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox passwordBox = sender as PasswordBox;
            SetPassword(passwordBox, passwordBox.Password);//把密码内容更新出去
        }
    }
}
