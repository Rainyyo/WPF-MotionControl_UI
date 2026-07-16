using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels.Dialog.Login
{
    public class LoginDialogViewModel : DialogViewModel
    {
        #region 变量
        public static Logger logger = LogManager.GetLogger("logmain");
        private readonly IDialogService _dialogService;
        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        bool isSignupDialogShow = false;
        #endregion
        #region 属性
        private string loginUserName = "";
        public string LoginUserName
        {
            get { return loginUserName; }
            set { SetProperty(ref loginUserName, value); }
        }
        private string loginPassword = "";
        public string LoginPassword
        {
            get { return loginPassword; }
            set { SetProperty(ref loginPassword, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand _loginCmd;
        public DelegateCommand LoginCmd => _loginCmd ??= new DelegateCommand(() =>
        {
            using var mdb = containerProvider.Resolve<MainDbContext>();
            var user = mdb.UserInfo.FirstOrDefault(u => u.UserID == LoginUserName);
            if (user == null)
            {
                logger.Info($"用户名:{LoginUserName}不存在");
                MessageBox.Show($"用户名:{LoginUserName}不存在");
            }
            else
            {
                if (user.Pwd == LoginPassword)
                {
                    logger.Info($"用户:{LoginUserName}进行登录操作_用户等级：{user.Role}");
                    LoginState loginState = new LoginState()
                    {
                        UserName = user.UserID,
                        LoginMoment = DateTime.Now,
                        Role = RoleMap.TryGetValue(user.Role, out var role) ? role : Role.Operator, // 默认操作员
                        IsAcitve = true
                    };
                    _authnAndAuthzService.SetLoginState(loginState);
                    aggregator.SendMessage("UpdateState", "Auth");
                    OnRequestClose(new DialogResult(ButtonResult.Yes));
                }
                else
                {
                    logger.Info($"用户:{LoginUserName}，登录密码错误");
                    MessageBox.Show($"用户:{LoginUserName}，登录密码错误");
                }
            }
        });
        private DelegateCommand _hyperlinkCommand;
        public DelegateCommand HyperlinkCommand => _hyperlinkCommand ??= new DelegateCommand(() =>
        {
            if (!isSignupDialogShow)
            {
                isSignupDialogShow = true;
                DialogParameters param = new DialogParameters();
                //param.Add("PartNum", paramService.GetPart());
                _dialogService.Show("SignUpDialog", param, arg =>
                {
                    isSignupDialogShow = false;
                });
            }
        });
        #endregion
        public LoginDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {

            _dialogService = containerProvider.Resolve<IDialogService>();
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
        }
        private static readonly Dictionary<string, Role> RoleMap = new Dictionary<string, Role>
        {
            { "操作员", Role.Operator },
            { "工程师", Role.Engineer },
            { "管理员", Role.Admin }
        };
    }

}
