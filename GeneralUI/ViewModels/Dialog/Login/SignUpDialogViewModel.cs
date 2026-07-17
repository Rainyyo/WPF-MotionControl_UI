using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralUI.Data.MainDb;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels.Dialog.Login
{
    public class SignUpDialogViewModel : DialogViewModel
    {
        #region 属性
        private string userName;
        public string UserName
        {
            get { return userName; }
            set { SetProperty(ref userName, value); }
        }
        private Role roleSelected;
        public Role RoleSelected
        {
            get { return roleSelected; }
            set { SetProperty(ref roleSelected, value); }
        }
        private string invitationCode = "";
        public string InvitationCode
        {
            get { return invitationCode; }
            set { SetProperty(ref invitationCode, value); }
        }

        private string password = "";
        public string Password
        {
            get { return password; }
            set { SetProperty(ref password, value); }
        }
        private string confirmPassword = "";
        public string ConfirmPassword
        {
            get { return confirmPassword; }
            set { SetProperty(ref confirmPassword, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> _command;
        public DelegateCommand<object> Command => _command ??= new DelegateCommand<object>(async (param) =>
        {
            switch (param.ToString())
            {
                case "登录":
                    // TODO: 处理选项1
                    OnRequestClose(new DialogResult(ButtonResult.No));
                    break;
                case "注册":
                    // TODO: 处理选项2
                    {
                        if (InvitationCode != GetPassWord())
                        {
                            MessageBox.Show("邀请码错误！！！", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                            break;
                        }

                        if (Password != ConfirmPassword)
                        {
                            MessageBox.Show("密码不一致，请重新确认密码！！！", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                            break;
                        }
                        using var mdb = containerProvider.Resolve<MainDbContext>();
                        var user = mdb.UserInfo.FirstOrDefault(u => u.UserID == UserName);
                        if (user == null)
                        {
                            mdb.UserInfo.Add(new UserInfo
                            {
                                UserID = UserName,
                                Pwd = Password,
                                Role = RoleSelected.GetEnumDescription()
                            });
                            if (mdb.ChangeTracker.HasChanges())
                            {
                                mdb.SaveChanges();
                            }
                            if (MessageBox.Show($"{UserName}:注册成功！！！", "提示", MessageBoxButton.OK, MessageBoxImage.Information) == MessageBoxResult.Yes) ;
                            {
                                OnRequestClose(new DialogResult(ButtonResult.No));
                            }
                        }
                        else
                        {
                            MessageBox.Show("用户名已存在，请重新输入用户名！！！", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                            break;
                        }
                    }
                    break;
                default:
                    // TODO: 默认处理
                    break;
            }

        });
        #endregion
        public SignUpDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {

        }

        #region 方法
        private string GetPassWord()//00月+日
        {
            int day = System.DateTime.Now.Day;
            int month = System.DateTime.Now.Month;
            string ss = (day + month).ToString();
            string passwordstr = "";
            for (int i = 0; i < 4 - ss.Length; i++)
            {
                passwordstr += "0";
            }
            passwordstr += ss;
            return passwordstr;
        }
        #endregion
    }
}
