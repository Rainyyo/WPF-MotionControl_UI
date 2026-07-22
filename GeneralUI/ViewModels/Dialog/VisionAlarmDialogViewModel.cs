using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using HalconDotNet;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ViewROI;

namespace GeneralUI.ViewModels.Dialog
{
    public class VisionAlarmDialogViewModel : DialogViewModel
    {
        #region 变量
        private HTuple row = new HTuple(0), column = new HTuple(0);
        private CancellationTokenSource source0;
        private bool cancloseFlag = false;
        private bool startButton = false, eMGButton = false, resetButton = false;
        private bool isConfirmAlarm = false;
        private string ConfirmPassword = string.Empty;
        #endregion
        #region 属性
        private HImage cameraIamge0;
        public HImage CameraIamge0
        {
            get { return cameraIamge0; }
            set { SetProperty(ref cameraIamge0, value); }
        }
        private HMsgEntry cameraAppendHMessage0;
        public HMsgEntry CameraAppendHMessage0
        {
            get { return cameraAppendHMessage0; }
            set { SetProperty(ref cameraAppendHMessage0, value); }
        }
        private HObject cameraAppendHObject0;
        public HObject CameraAppendHObject0
        {
            get { return cameraAppendHObject0; }
            set { SetProperty(ref cameraAppendHObject0, value); }
        }
        private Tuple<string, object> cameraGCStyle0;
        public Tuple<string, object> CameraGCStyle0
        {
            get { return cameraGCStyle0; }
            set { SetProperty(ref cameraGCStyle0, value); }
        }
        private ObservableCollection<ROI> cameraROIList0 = new ObservableCollection<ROI>();
        public ObservableCollection<ROI> CameraROIList0
        {
            get { return cameraROIList0; }
            set { SetProperty(ref cameraROIList0, value); }
        }
        private string pointName;
        public string PointName
        {
            get { return pointName; }
            set { SetProperty(ref pointName, value); }
        }
        public bool IsConfirmAlarm { get; set; }
        private string password = string.Empty;
        public string Password
        {
            get { return password; }
            set { SetProperty(ref password, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> operateCommad;

        public DelegateCommand<object> OperateCommad =>
            operateCommad ?? (operateCommad = new DelegateCommand<object>(ExecuteOperateCommad));

        void ExecuteOperateCommad(object obj)
        {
            if (IsConfirmAlarm)
            {
                if (Password == ConfirmPassword)
                {
                    cancloseFlag = true;
                    switch (obj.ToString())
                    {
                        case "确定":
                            {
                                var region = CameraROIList0[0].getRegion();
                                HOperatorSet.RegionFeatures(region, "row", out row);
                                HOperatorSet.RegionFeatures(region, "column", out column);
                                DialogParameters param = new DialogParameters();
                                param.Add("row", row);
                                param.Add("column", column);
                                OnRequestClose(new DialogResult(ButtonResult.Yes, param));
                            }
                            break;
                        case "取消":
                            OnRequestClose(new DialogResult(ButtonResult.No));
                            break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                switch (obj.ToString())
                {
                    case "确定":
                        {
                            var region = CameraROIList0[0].getRegion();
                            HOperatorSet.RegionFeatures(region, "row", out row);
                            HOperatorSet.RegionFeatures(region, "column", out column);
                            DialogParameters param = new DialogParameters();
                            param.Add("row", row);
                            param.Add("column", column);
                            OnRequestClose(new DialogResult(ButtonResult.Yes, param));
                        }
                        break;
                    case "取消":
                        OnRequestClose(new DialogResult(ButtonResult.No));
                        break;
                    default:
                        break;
                }
            }
        }
        #endregion
        #region 导航
        public override bool CanCloseDialog()
        {
            return cancloseFlag;
        }
        public override void OnDialogClosed()
        {
            if (source0 != null)
            {
                source0.Cancel();
            }
            CameraIamge0 = null;
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            LoadGlobalParams();
            if (IsConfirmAlarm)
            {
                cancloseFlag = false;
            }
            else
            {
                cancloseFlag = true;
            }
            try
            {
                PointName = parameters.GetValue<string>("PointName");
                var img = parameters.GetValue<HObject>("Image");
                var message = parameters.GetValue<string>("Message");
                var hand = parameters.GetValue<int>("Hand");
                var pcsOrder = parameters.GetValue<int>("PcsOrder");
                CameraIamge0 = new HImage(img);
                if (!string.IsNullOrEmpty(message))
                {
                    Task.Run(() =>
                    {
                        Thread.Sleep(100);
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            CameraAppendHMessage0 = new HMsgEntry(message, 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                        }));
                    });
                }
                HOperatorSet.GetImageSize(img, out var width, out var height);
                row = height / 2;
                column = width / 2;
                ROIRectangle1 rec = new ROIRectangle1();
                using var mdb1 = containerProvider.Resolve<MDbContext>();
                var visionPcs = mdb1.VisionPoints.FirstOrDefault(v => v.Hand == hand && v.PcsOrder == pcsOrder);

                if (visionPcs != null)
                {
                    HOperatorSet.GenRectangle1(out var rec1, visionPcs.Rec1Row1, visionPcs.Rec1Column1, visionPcs.Rec1Row2, visionPcs.Rec1Column2);
                    Task.Run(() =>
                    {
                        Thread.Sleep(100);
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                            CameraAppendHObject0 = rec1;
                        }));
                    });
                    row = new HTuple((visionPcs.Rec1Row1 + visionPcs.Rec1Row2) / 2);
                    column = new HTuple((visionPcs.Rec1Column1 + visionPcs.Rec1Column2) / 2);
                }
                var _mParam = mdb1.Params.FirstOrDefault(x => x.Name == "WeldingRec" && x.Hand == 0);
                if (_mParam != null)
                {
                    var mRec = JsonConvert.DeserializeObject<MRec>(_mParam.Value);
                    rec.createROI(row.D - mRec.Height / 2, column.D - mRec.Width / 2, row.D + mRec.Height / 2, column.D + mRec.Width / 2);
                }
                else
                {
                    rec.createROI(row.D - height / 8, column.D - height / 8, row.D + height / 8, column.D + height / 8);
                }
                rec.ROIColor = "blue";
                CameraROIList0.Add(rec);
                source0 = new CancellationTokenSource();
                CancellationToken token = source0.Token;
                Task.Run(() => Run(token), token);
            }
            catch { }
        }
        #endregion
        #region 构造函数
        public VisionAlarmDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "视觉报警";
            aggregator.ResgiterMessage(arg =>
            {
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
                    if (IsConfirmAlarm)
                    {
                        if (!eMGButton)
                        {
                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                cancloseFlag = true;
                                OnRequestClose(new DialogResult(ButtonResult.No));
                            }));
                            break;
                        }
                    }
                    else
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
                                var region = CameraROIList0[0].getRegion();
                                HOperatorSet.RegionFeatures(region, "row", out row);
                                HOperatorSet.RegionFeatures(region, "column", out column);
                                DialogParameters param = new DialogParameters();
                                param.Add("row", row);
                                param.Add("column", column);
                                OnRequestClose(new DialogResult(ButtonResult.Yes, param));
                            }));
                            break;
                        }
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(200);
            }
        }
        #endregion
        void LoadGlobalParams()
        {
           using var mdb = containerProvider.Resolve<MainDbContext>();
            var _param= mdb.GlobalParams.FirstOrDefault(p=>p.Name== "IsConfirmAlarm");
            if (_param != null)
            {
                IsConfirmAlarm = bool.Parse(_param.Value);
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "ConfirmPassword");
            if (_param != null)
            {
                ConfirmPassword =(_param.Value);
            }
        }
    }
}
