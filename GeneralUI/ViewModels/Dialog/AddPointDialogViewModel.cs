using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.WPF;
using GeneralUI.Service;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.ViewModels.Dialog
{
    public   class AddPointDialogViewModel: DialogViewModel
    {
        #region 变量
        private int handIndex = 0;
        private static Logger logger = LogManager.GetCurrentClassLogger();
        #endregion
        #region 属性
        private string name;
        public string Name
        {
            get { return name; }
            set { SetProperty(ref name, value); }
        }
        private double x;
        public double X
        {
            get { return x; }
            set { SetProperty(ref x, value); }
        }
        private double y;
        public double Y
        {
            get { return y; }
            set { SetProperty(ref y, value); }
        }
        private string alias;
        public string Alias
        {
            get { return alias; }
            set { SetProperty(ref alias, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> operateCommad;
        public DelegateCommand<object> OperateCommad =>
            operateCommad ?? (operateCommad = new DelegateCommand<object>(ExecuteOperateCommad));
        private DelegateCommand getPosCommand;
        private readonly IAxisCardService axisCardService;

        public DelegateCommand GetPosCommand =>
            getPosCommand ?? (getPosCommand = new DelegateCommand(ExecuteGetPosCommand));

        void ExecuteGetPosCommand()
        {
            X = Math.Round(GTSCard.GetEnc(handIndex == 0 ? axisCardService.A1 : axisCardService.A5), 3);
            Y = Math.Round(GTSCard.GetEnc(handIndex == 0 ? axisCardService.A2 : axisCardService.A6), 3);//一代机

        }
        void ExecuteOperateCommad(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    DialogParameters param = new DialogParameters();
                    param.Add("Name", Name);
                    param.Add("X", X);
                    param.Add("Y", Y);
                    param.Add("Alias", Alias);
                    OnRequestClose(new DialogResult(ButtonResult.Yes, param));
                    break;
                case "取消":
                    OnRequestClose(new DialogResult(ButtonResult.None));
                    break;
                default:
                    break;
            }
        }
        #endregion
        #region 导航

        public override void OnDialogOpened(IDialogParameters parameters)
        {
            handIndex = parameters.GetValue<int>("HandIndex");
            Name = parameters.GetValue<string>("Name");
            X = 0;
            Y = 0;
            Alias = string.Empty;
        }
        #endregion
        public AddPointDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "添加点位";
            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
        }
        #region 功能函数
        #endregion

    }
}
