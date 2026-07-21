using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.WPF;
using GeneralUI.Model;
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
    public class AddBarcodePointDialogViewModel: DialogViewModel
    {
        #region 变量
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly IAxisCardService axisCardService;
        #endregion
        #region 属性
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
        public HandEnum Hand { get; set; }
        public BarcodeEnum Kind { get; set; }
        public ProductEnum ProductIndex { get; set; }
        public double ExposureTime { get; set; }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> operateCommad;
        public DelegateCommand<object> OperateCommad =>
            operateCommad ?? (operateCommad = new DelegateCommand<object>(ExecuteOperateCommad));
        private DelegateCommand getPosCommand;


        public DelegateCommand GetPosCommand =>
            getPosCommand ?? (getPosCommand = new DelegateCommand(ExecuteGetPosCommand));

        void ExecuteGetPosCommand()
        {
            X = Math.Round(GTSCard.GetEnc(Hand == HandEnum.Hand1 ? axisCardService.A1 : axisCardService.A5), 3);
            Y = Math.Round(GTSCard.GetEnc(Hand == HandEnum.Hand1 ? axisCardService.A2 : axisCardService.A6), 3);//一代机
        }
        void ExecuteOperateCommad(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    DialogParameters param = new DialogParameters();
                    param.Add("X", X);
                    param.Add("Y", Y);
                    param.Add("Hand", Hand);
                    param.Add("Kind", Kind);
                    param.Add("ProductIndex", ProductIndex);
                    param.Add("ExposureTime", ExposureTime);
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

        }
        #endregion
        #region 构造函数
        public AddBarcodePointDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "添加扫码设置";
            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
            Hand = HandEnum.Hand1;
            X = 0;
            Y = 0;
            Kind = BarcodeEnum.产品码;
            ProductIndex = ProductEnum.产品1;
            ExposureTime = 100;
        }
        #endregion
        #region 功能函数
        #endregion
    }
}
