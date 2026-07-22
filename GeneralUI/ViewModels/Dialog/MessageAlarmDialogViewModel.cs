using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GeneralUI.ViewModels.Dialog
{
    public class MessageAlarmDialogViewModel : DialogViewModel
    {
        #region 变量
        private CancellationTokenSource source0;
        private bool startButton = false, eMGButton = false, resetButton = false;
        #endregion
        #region 属性
        private string messageStr;
        public string MessageStr
        {
            get { return messageStr; }
            set { SetProperty(ref messageStr, value); }
        }
        #endregion
        #region 方法
        private DelegateCommand<object> operateCommad;
        public DelegateCommand<object> OperateCommad =>
            operateCommad ?? (operateCommad = new DelegateCommand<object>(ExecuteOperateCommad));

        void ExecuteOperateCommad(object obj)
        {
            switch (obj.ToString())
            {
                case "确定":
                    OnRequestClose(new DialogResult(ButtonResult.Yes));
                    break;
                case "取消":
                    OnRequestClose(new DialogResult(ButtonResult.No));
                    break;
                default:
                    break;
            }
        }
        #endregion
        #region 导航
        public override void OnDialogClosed()
        {
            if (source0 != null)
            {
                source0.Cancel();
            }
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            try
            {
                MessageStr = parameters.GetValue<string>("Message");

                source0 = new CancellationTokenSource();
                CancellationToken token = source0.Token;
                Task.Run(() => Run(token), token);
            }
            catch { }
        }
        #endregion
        #region 构造函数
        public MessageAlarmDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            MessageStr = string.Empty;
            Title = "报警";
            aggregator.ResgiterMessage(arg => {
                try
                {
                    string[] strs = arg.Message.Split(';');
                    switch (strs[0])
                    {
                        case "StartButton":
                            {
                                startButton = bool.Parse(strs[1]);
                            }
                            break;
                        case "ResetButton":
                            {
                                resetButton = bool.Parse(strs[1]);
                            }
                            break;
                        case "EMGButton":
                            {
                                eMGButton = bool.Parse(strs[1]);
                            }
                            break;
                        default:
                            break;
                    }
                }
                catch { }
            }, "GlobalFlag");
        }
        #endregion
        #region 功能函数
        private void Run(CancellationToken token)
        {
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                try
                {

                    if (eMGButton || resetButton)
                    {
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            OnRequestClose(new DialogResult(ButtonResult.No));
                        }));
                        break;
                    }
                    else if (startButton)
                    {
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            OnRequestClose(new DialogResult(ButtonResult.Yes));
                        }));
                        break;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(200);
            }
        }
        #endregion
    }
}
