using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using GeneralUI.ViewModels.Dialog;
using HalconDotNet;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Xml.Serialization;
using ViewROI;
using MessageBox = HandyControl.Controls.MessageBox;
using MRec = GeneralUI.ViewModels.Dialog.MRec;
using IPLCService = GeneralUI.Service.IPLCService;

namespace GeneralUI.ViewModels.Page.Home
{
    public class HandView1ViewModel : NavigationViewModel
    {
        #region 变量
        private object lockObj = new object();
        private static readonly Logger logger = LogManager.GetLogger("logmain");

        string CurrentPartNum = string.Empty;

        string LeftDelta = string.Empty, ConfirmPassword, ImagePath = string.Empty, DataPath = string.Empty;
        double XMinDist, XYRunSpeed, LineScanSpeed, VxyLimit, FlyPreDelay, LeftFlyGrabPreDelay, RightFlyGrabPreDelay, LeftCameraExposureTime, RightCameraExposureTime, PreDelay, UltrasoundPreDelay;
        bool loadFirst = true, IsSimulate, IsUseVision, IsConfirmAlarm;
        private MPoint leftInitPoint, rightInitPoint;
        private AxisParamClass HandParam1, HandParam2;

        private Stopwatch scanSw = new Stopwatch();
        private Stopwatch sw = new Stopwatch();

        private CancellationTokenSource source0, source1, source2;
        private readonly MVisionFunctions mVisionFunctions;
        private readonly IPLCService pLC;
        private readonly IAxisCardService gTSCard;
        private readonly IHIKCameraService leftCamera, rightCamera;
        private readonly IGetBarcodeService getBarcodeService;
        private readonly IUltrasonicService ultrasonicService;

        RunStepEnum stepEnum = new RunStepEnum();
        bool XHomed = false, X2Home = false;
        private List<MonitorAlarm> monitorAlarms;
        private double TimeOutAlarm;

        private AxisParm axisX;
        private AxisParm axisY;
        private AxisParm axisX1;
        private AxisParm axisY1;

        private string curBarcode = string.Empty, curName = string.Empty;
        private DateTime curOperateMoment = DateTime.Now;
        private int curLazerDocumentIndex = 0;

        private int 上大气缸复位;
        //private int UpperCylinderReset;
        private int 上大气缸置位;
        private int 下气缸复位;
        private int 焊接机报警信号;

        HTuple calibHomMat2D1, calibHomMat2D2;
        ConcurrentBag<VisionResult> VisionResultList = new ConcurrentBag<VisionResult>();
        ConcurrentBag<Comparison> mesRecords = new ConcurrentBag<Comparison>();
        private MRec mRec = new MRec();

        bool errLock = false;
        private int LeftWaitCount;
        private string CameraCalib1, CameraCalib2;
        string curProductMoment = DateTime.Now.ToString("yyyyMMddHHmmss");
        /// <summary>
        /// 急停标识
        /// </summary>
        bool eMGButton = false;
        /// <summary>
        /// 暂停标识
        /// </summary>
        bool pauseButton = false;
        /// <summary>
        /// 启动标识
        /// </summary>
        bool startButton = false;
        /// <summary>
        /// 复位标识
        /// </summary>
        bool resetButton = false;
        /// <summary>
        /// hand1运动完成后到初始位标识
        /// </summary>
        bool XYfinishInitPoint = false;
        /// <summary>
        /// hand2运动完成后到初始位标识
        /// </summary>
        bool XYfinishInitPoint_r = false;

        bool isGrabing = false;
        int calcToken = 0, otherFinishCount = 0;
        double vx1 = 0, vy1 = 0; VResult vresult = VResult.Null;
        bool IsUseScanner, IsUseCamera;
        #endregion
        #region 属性
        private string messageStr;
        public string MessageStr
        {
            get { return messageStr; }
            set { SetProperty(ref messageStr, value); }
        }
        private string boardBarcode = string.Empty;
        public string BoardBarcode
        {
            get { return boardBarcode; }
            set { SetProperty(ref boardBarcode, value); }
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
        private HImage cameraImage0;
        public HImage CameraImage0
        {
            get { return cameraImage0; }
            set { SetProperty(ref cameraImage0, value); }
        }
        private ObservableCollection<ROI> cameraROIList0 = new ObservableCollection<ROI>();
        public ObservableCollection<ROI> CameraROIList0
        {
            get { return cameraROIList0; }
            set { SetProperty(ref cameraROIList0, value); }
        }
        private bool cameraRepaint0;
        public bool CameraRepaint0
        {
            get { return cameraRepaint0; }
            set { SetProperty(ref cameraRepaint0, value); }
        }

        private string _StepNumShow;
        public string StepNumShow
        {
            get { return _StepNumShow; }
            set
            {
                if (value != _StepNumShow)
                {
                    SetProperty(ref _StepNumShow, value);
                }
            }
        }
        private bool pauseFlag;
        public bool PauseFlag
        {
            get { return pauseFlag; }
            set
            {
                if (pauseFlag != value)
                {
                    pauseFlag = value;
                    try
                    {
                        AddMessage($"{(value ? "暂停" : "运行")}");
                    }
                    catch { }
                }
            }
        }
        #endregion
        #region 命令
        private DelegateCommand<object> _command;
        public DelegateCommand<object> Command => _command ??= new DelegateCommand<object>((param) =>
        {
            switch (param.ToString())
            {
                case "测试":


                    break;

                default:
                    // TODO: 默认处理
                    break;
            }

        });

        #endregion
        #region 导航
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (loadFirst)
            {
                axisX = gTSCard.A1;
                axisY = gTSCard.A2;
                axisX1 = gTSCard.A5;
                axisY1 = gTSCard.A6;

                上大气缸复位 = 1;
                上大气缸置位 = 0;
                下气缸复位 = 3;
                焊接机报警信号 = 8;

                LoadCameraParam();
                LoadGlobalParams();
                LoadParamFromDB(0);

                BransonN01Config bransonConfig = new BransonN01Config()
                {
                    StartOut = 3,
                    RoofSensorIn = 2,
                    SerialPortCOM = HandParam1.UltrasonicSerialPortCOM,
                    WendingOn = 11,
                };
                ultrasonicService.Open(JsonConvert.SerializeObject(bransonConfig));
                ultrasonicService.RxDataInd = SerialPort_RxDataInd;
            }

        }
        #endregion
        public HandView1ViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            MessageStr = string.Empty;
            pLC = _containerProvider.Resolve<IPLCService>("PLC");
            gTSCard = _containerProvider.Resolve<IAxisCardService>("GTSCard");
            ultrasonicService = containerProvider.Resolve<IUltrasonicService>("leftUltrasonic");
            leftCamera = containerProvider.Resolve<IHIKCameraService>("LeftCamera");
            rightCamera = containerProvider.Resolve<IHIKCameraService>("RightCamera");
            getBarcodeService = containerProvider.Resolve<IGetBarcodeService>();
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();

            aggregator.ResgiterMessageUI(MessageRecieved, "GlobalFlag");

            source0 = new CancellationTokenSource();
            CancellationToken token = source0.Token;
            Task.Run(() => Run(token), token);
            AddMessage("模块1加载完成");

            aggregator.ResgiterMessage(arg =>
            {
                try
                {
                    string[] strs = arg.Message.Split(';');
                    switch (strs[0])
                    {
                        case "Closing":
                            {
                                ultrasonicService.Stop();
                                ultrasonicService.Close();
                                source0?.Cancel();
                            }
                            break;
                        case "ReloadParam":
                            {
                                LoadParamFromDB(0);
                                LoadGlobalParams();
                            }
                            break;
                        case "ReloadCameraParam":
                            {
                                LoadCameraParam();
                            }
                            break;
                        case "ErrorLock":
                            {
                                errLock = true;
                            }
                            break;
                        case "GrabAction":
                            {
                                if (stepEnum == RunStepEnum.one12 && !isGrabing)
                                {
                                    source2 = new CancellationTokenSource();
                                    CancellationToken token2 = source2.Token;
                                    isGrabing = true;
                                    Task.Run(() => GrabAction(token2), token2).ContinueWith(art =>
                                    {
                                        isGrabing = false;
                                        aggregator.SendMessage("GrabActionDone", "Run");
                                    });
                                }
                                else
                                {
                                    if (stepEnum != RunStepEnum.one12)
                                    {
                                        AddMessage("未复位完成，不能飞拍");
                                    }
                                    if (isGrabing)
                                    {
                                        AddMessage("飞拍进行中，不响应重复指令");
                                    }
                                }
                            }
                            break;
                        case "CalcToken1":
                            {
                                calcToken = int.Parse(strs[1]);
                            }
                            break;
                        case "FinishCount2":
                            {
                                otherFinishCount = int.Parse(strs[1]);
                            }
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    AddMessage(ex.Message);
                }
            }, "Run");
            aggregator.ResgiterMessage(arg =>
            {
                try
                {
                    var _record = JsonConvert.DeserializeObject<Comparison>(arg.Message);
                    mesRecords.Add(_record);
                }
                catch { }
            }, "MES2");
        }
        #region 方法
        private void AddMessage(string str)
        {
            lock (lockObj)
            {
                logger.Info(str);
                string[] s = MessageStr.Split('\n');
                if (s.Length > 1000)
                {
                    MessageStr = string.Empty;
                }
                if (!string.IsNullOrEmpty(MessageStr))
                {
                    MessageStr += "\n";
                }
                MessageStr += DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " " + str;
            }
        }
        private void Run(CancellationToken token)
        {
            #region 变量
            bool LeftSafeDoor = false, RightSafeDoor = false;
            bool leftsafeDoor = false, rightsafeDoor = false;
            bool AxisLimitOK = true, AxisDangerMove = false, axisLimitOK = true;

            bool XHomeFinishFlag = false;
            bool weldinghead_ON = false;
            bool weldAlarm = false;
            Queue<XYZPoint> pcsQueue = new Queue<XYZPoint>(); int finishCount = 0; int weldPointsCount = 0;
            XYZPoint curPoint = new XYZPoint(), rightCurPoint = new XYZPoint();
            bool imageCalcFinishFlag = false; bool imageFailDone = false; bool LazerDone = false;
            bool AxisSafeGap = false;
            Stopwatch ctsw = new Stopwatch();
            #endregion

            #region 报警输出
            // 初始化：记录进入循环前的步骤和时刻
            DateTime _stepStartTime = DateTime.Now;
            RunStepEnum _lastStep = stepEnum;
            bool _timeoutTriggered = false;
            // 在循环开始前
            _stepStartTime = DateTime.Now;
            _lastStep = stepEnum;

            var monitors = new List<MonitorAlarm>
            {
                 new MonitorAlarm
                {
                    Step=RunStepEnum.one06_1,
                    AlarmMessage = "复位流程，左上大气缸复位传感器信号异常\n或者轨道和盖板 不在 安全位"
                },
                new MonitorAlarm
                {
                    Step = RunStepEnum.two02_1,
                    AlarmMessage = "左上大气缸置位传感器信号异常"
                },
                new MonitorAlarm
                {
                    Step = RunStepEnum.two09,
                    AlarmMessage = "焊接动作超时,检查焊接IO信号"
                },
                new MonitorAlarm
                {
                    Step=RunStepEnum.three01_01,
                    AlarmMessage = "左上大气缸复位传感器信号异常"
                }
            };
            #endregion

            while (true)
            {
                StepNumShow = stepEnum.ToString();
                if (token.IsCancellationRequested)
                {
                    return;
                }

                if (!pLC.Connected || errLock)//如果PLC没有连接则跳过;如果轴卡没好
                {
                    Thread.Sleep(100);
                    continue;
                }
                #region 安全检查和IO

                weldinghead_ON = !GTSCard.GetDi(axisX.CardNo, (ushort)上大气缸置位) || !GTSCard.GetDi(axisX.CardNo, (ushort)下气缸复位);
                weldAlarm = GTSCard.GetDi(axisX.CardNo, (ushort)焊接机报警信号);
                var X44 = pLC.ReadXCoils(36, 10);//十位*8+个位               
                if (X44 != null)
                {
                    leftsafeDoor = X44[0] && X44[1] && X44[2] && X44[7];

                    rightsafeDoor = X44[3] && X44[4] && X44[5] && X44[6];
                }
                var a1status = GTSCard.GetAxisStatus(axisX);
                var a2status = GTSCard.GetAxisStatus(axisY);
                var a5status = GTSCard.GetAxisStatus(axisX1);
                var a6status = GTSCard.GetAxisStatus(axisY1);
                axisLimitOK = !a1status.FlagPosLimit && !a1status.FlagNeglimit && !a2status.FlagPosLimit && !a2status.FlagNeglimit
                    && !a5status.FlagPosLimit && !a5status.FlagNeglimit && !a6status.FlagPosLimit && !a6status.FlagNeglimit;

                var axisDangerMove = !weldinghead_ON && (!a1status.FlagMoveEnd || !a2status.FlagMoveEnd);

                if (LeftSafeDoor != leftsafeDoor)
                {
                    AddMessage($"前安全门:{(leftsafeDoor ? "关闭" : "打开")}");
                    LeftSafeDoor = leftsafeDoor;
                }
                if (RightSafeDoor != rightsafeDoor)
                {
                    AddMessage($"后安全门:{(rightsafeDoor ? "关闭" : "打开")}");
                    RightSafeDoor = rightsafeDoor;
                }
                if (AxisLimitOK != axisLimitOK)
                {
                    if (XHomed && X2Home)
                    {
                        AddMessage($"轴极限:{(axisLimitOK ? "正常" : "异常")}");
                    }
                    AxisLimitOK = axisLimitOK;
                }
                if (AxisDangerMove != axisDangerMove)
                {
                    AddMessage($"轴危险移动:{(axisDangerMove ? "发生" : "解除")},weldinghead_ON:{weldinghead_ON},a1status.FlagMoveEnd:{a1status.FlagMoveEnd},a2status.FlagMoveEnd:{a2status.FlagMoveEnd}");
                    AxisDangerMove = axisDangerMove;
                }
                var x1pos = GTSCard.GetEnc(axisX);
                var x2pos = GTSCard.GetEnc(axisX1);
                var _axisSafeGap = x2pos - x1pos <= XMinDist && XHomed && X2Home;
                if (AxisSafeGap != _axisSafeGap)
                {
                    AddMessage($"两轴最小距离报警:{(_axisSafeGap ? "发生" : "解除")}");
                    if (_axisSafeGap)
                    {
                        GTSCard.AxisStop(axisX, 1);
                        GTSCard.AxisStop(axisY, 1);
                    }
                    AxisSafeGap = _axisSafeGap;
                }
                ////安全门或气缸不在复位状态，停轴  
                //if (!leftsafeDoor || !rightsafeDoor || !weldinghead_ON)
                //{
                //    GTSCard.AxisStop(axisX, 0);//平滑停止
                //    GTSCard.AxisStop(axisX, 0);
                //}

                //暂停 
                if (pauseButton || (!axisLimitOK && XHomed && X2Home) || axisDangerMove || !leftsafeDoor || !rightsafeDoor)//  || !leftsafeDoor || !rightsafeDoor  || weldAlarm|| _axisSafeGap
                {
                    pLC.WriteMCoil(2560, true);
                    PauseFlag = true;
                }
                else
                {
                    if (PauseFlag)
                    {
                        if (resetButton)
                        {
                            pLC.WriteMCoil(2560, false);
                            PauseFlag = false;
                        }
                    }
                }
                //急停 停所有轴
                if (eMGButton && stepEnum != RunStepEnum.emg)
                {
                    stepEnum = RunStepEnum.emg;
                    ResetAction();
                    XYfinishInitPoint = false;
                    XYfinishInitPoint_r = false;
                    isGrabing = false;
                    if (pLC.Connected)
                    {
                        pLC.WriteMCoil(2572, false);
                        pLC.WriteMCoil(2578, false);
                    }
                    ctsw.Stop();
                    sw.Stop();
                }
                #endregion
                #region 报警弹窗

                // 在每次循环中，检查步骤是否发生变化
                if (_lastStep != stepEnum && !PauseFlag)
                {
                    _stepStartTime = DateTime.Now;   // 步骤切换，重置计时
                    _lastStep = stepEnum;
                    _timeoutTriggered = false;
                }
                var alarmsInfo = monitors.FirstOrDefault(m => m.Step == stepEnum);
                if (alarmsInfo != null && !PauseFlag)
                {
                    {
                        //AddMessage($"当前时间: {DateTime.Now}，开始时间：{_stepStartTime}，相差时间：{(DateTime.Now - _stepStartTime).TotalSeconds}，超时报警时间：{TimeOutAlarm} ");
                        // 条件未满足，检查是否超时
                        if ((DateTime.Now - _stepStartTime).TotalSeconds > TimeOutAlarm)
                        {
                            // 防止重复弹窗
                            if (!_timeoutTriggered)
                            {
                                _timeoutTriggered = true;
                                AddMessage(alarmsInfo.AlarmMessage);
                                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                                {
                                    DialogParameters param = new DialogParameters();
                                    param.Add("Message", alarmsInfo.AlarmMessage);
                                    dialogService.Show("MessageAlarmDialog", param, arg =>
                                    {
                                        _stepStartTime = DateTime.Now;
                                        _timeoutTriggered = false;
                                        AddMessage($"监控项 {alarmsInfo.AlarmMessage} 复位，复位,人工取消弹窗");
                                    });
                                });
                            }
                        }
                        else
                        {
                            // 条件满足，重置超时标志（可选）
                            _timeoutTriggered = false;
                        }
                    }
                }
                #endregion
                try
                {
                    //流程步骤
                    switch (stepEnum)
                    {
                        case RunStepEnum.emg:
                            if (!eMGButton)
                            {
                                AddMessage($"{stepEnum} 急停按钮松开，复位按钮按下，按【启动】开始");
                                stepEnum = RunStepEnum.one;
                            }
                            break;
                        case RunStepEnum.rest:

                            break;
                        case RunStepEnum.pause:

                            break;
                        #region 启动 回原点 初始位

                        case RunStepEnum.one:
                            if (!PauseFlag)
                            {
                                if (resetButton)
                                {
                                    GTSCard.SetDo(axisX.CardNo, 0, 0);//复位超声波焊接机报警
                                    if (pLC.Connected)//复位上气缸
                                    {
                                        pLC.WriteMCoil(2103, true);
                                        pLC.WriteMCoil(2102, false);
                                    }
                                    pLC.WriteYCoil(23, true);
                                    stepEnum = RunStepEnum.one01;
                                }
                            }
                            break;
                        case RunStepEnum.one01:
                            if (!PauseFlag)
                            {
                                GTSCard.ClearAlm1(axisX);
                                GTSCard.ClearAlm1(axisY);
                                stepEnum = RunStepEnum.one02;
                            }
                            break;
                        case RunStepEnum.one02:
                            if (!PauseFlag)
                            {
                                AddMessage($"{stepEnum} 开励磁,等待2秒。。。");
                                //励磁
                                GTSCard.ServoOn(axisX);
                                GTSCard.ServoOn(axisY);
                                sw.Restart();
                                stepEnum = RunStepEnum.one06;
                            }
                            break;

                        case RunStepEnum.one06:
                            if (!PauseFlag)
                            {
                                if (sw.Elapsed.TotalSeconds > 2)
                                {
                                    sw.Stop();
                                    GTSCard.AxisPosSet(axisX, GTSCard.GetEnc(axisX));
                                    GTSCard.AxisPosSet(axisY, GTSCard.GetEnc(axisY));
                                    AddMessage($"等待【M2530】盖板安全信号");
                                    stepEnum = RunStepEnum.one06_1;
                                }
                            }
                            break;
                        case RunStepEnum.one06_1:
                            if (!PauseFlag)
                            {
                                var plc2530 = pLC.ReadMCoils(2530, 1);
                                if (!GTSCard.GetDi(axisX.CardNo, (ushort)上大气缸复位) && plc2530[0])
                                {
                                    AddMessage($"【M2530】盖板安全,回零开始");
                                    source1 = new CancellationTokenSource();
                                    CancellationToken token1 = source1.Token;
                                    XHomeFinishFlag = false;
                                    Task.Run(() => XHome(token1), token1).ContinueWith(t => XHomeFinishFlag = true);
                                    stepEnum = RunStepEnum.one07;
                                }
                            }

                            break;
                        case RunStepEnum.one07:
                            if (!PauseFlag)
                            {
                                if (XHomeFinishFlag)
                                {
                                    AddMessage("回零结束");
                                    AddMessage($"{stepEnum} 已到原点 左");
                                    stepEnum = RunStepEnum.one08;
                                }
                            }

                            break;

                        //回初始位
                        case RunStepEnum.one08:
                            if (!PauseFlag)
                            {
                                AddMessage($"{stepEnum} 开始回初始位");
                                //GTSCard.SetDo(axisX.CardNo, (short)UpperCylinderReset, 1);
                                GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed / 2);
                                GTSCard.AxisPosMove(ref axisY, leftInitPoint.Y, XYRunSpeed / 2);
                                stepEnum = RunStepEnum.one09;
                            }
                            break;

                        case RunStepEnum.one09:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                                {
                                    aggregator.SendMessage($"XYfinishInitPoint;true", "GlobalFlag");

                                    XYfinishInitPoint = true;

                                    AddMessage($"{stepEnum} 已到初始位 左");

                                    stepEnum = RunStepEnum.one10;
                                }
                            }
                            else//停轴
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                stepEnum = RunStepEnum.one08;
                            }

                            break;

                        case RunStepEnum.one10:
                            if (!PauseFlag)
                            {
                                if (XYfinishInitPoint_r)
                                {
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2572, true);
                                        pLC.WriteMCoil(2578, true);
                                    }
                                    stepEnum = RunStepEnum.one11;
                                }
                            }
                            break;
                        case RunStepEnum.one11:
                            if (!PauseFlag)
                            {
                                if (XYfinishInitPoint_r)
                                {
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2578, true);
                                    }
                                    stepEnum = RunStepEnum.one20;
                                    AddMessage("等待【M2540】。。。");
                                }
                            }
                            break;
                        case RunStepEnum.one20:
                            if (!PauseFlag)
                            {
                                var m2540 = pLC.ReadMCoils(2540, 1);
                                var m4009 = pLC.ReadMCoils(4009, 1);
                                var plc2530 = pLC.ReadMCoils(2530, 1);
                                if (m2540[0] && plc2530[0])
                                {
                                    pLC.WriteMCoil(2540, false);
                                    AddMessage("收到【M2540】");
                                    if (m4009[0])//屏蔽扫码
                                    {
                                        AddMessage("屏蔽扫码,单机动作");
                                        stepEnum = RunStepEnum.one12;
                                    }
                                    else
                                    {
                                        AddMessage($"扫码状态：{(IsUseCamera ? "扫码" : "不扫码")}");
                                        //扫码
                                        stepEnum = RunStepEnum.twenty;
                                    }
                                    var plc2520 = pLC.ReadMCoils(2520, 1); //左焊接开始
                                    if (plc2520[0])
                                    {
                                        pLC.WriteMCoil(2520, false);
                                        stepEnum = RunStepEnum.one12;
                                    }
                                }
                            }
                            break;
                        case RunStepEnum.one12:
                            if (!PauseFlag)
                            {
                                {
                                    AddMessage("开始工作");
                                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        aggregator.SendMessage("Reset", "Run");
                                    }));
                                    curProductMoment = DateTime.Now.ToString("yyyyMMddHHmmss");
                                    ctsw.Restart();
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2570, false);//焊接完成标志
                                        pLC.WriteMCoil(2578, false);//Z安全标志
                                    }
                                    VisionResultList.Clear();
                                    AddMessage($"{(IsUseVision ? "使用视觉" : "不使用视觉")}");
                                    if (IsUseVision)
                                    {
                                        //飞拍
                                        stepEnum = RunStepEnum.thirty;
                                        AddMessage($"isGrabing：{isGrabing}");
                                    }
                                    else
                                    {
                                        //作业
                                        stepEnum = RunStepEnum.forty;
                                    }
                                }
                            }
                            break;
                        #endregion
                        #region 扫码
                        case RunStepEnum.twenty:
                            if (!PauseFlag)
                            {
                                if (isGrabing)
                                {
                                    AddMessage("拍照正忙");
                                    stepEnum = RunStepEnum.twenty01;
                                }
                                else
                                {
                                    stepEnum = RunStepEnum.twenty02;
                                }
                            }
                            break;
                        case RunStepEnum.twenty01:
                            if (!PauseFlag)
                            {
                                if (!isGrabing)//等拍照结束
                                {
                                    stepEnum = RunStepEnum.twenty02;
                                }
                            }
                            break;
                        case RunStepEnum.twenty02:
                            if (!PauseFlag)
                            {
                                source2 = new CancellationTokenSource();
                                CancellationToken token2 = source2.Token;
                                isGrabing = true;
                                if (IsUseCamera)
                                {
                                    Task.Run(() => CameraScannerAction(token2), token2).ContinueWith(art => { isGrabing = false; });
                                }
                                if (IsUseScanner)
                                {
                                    Task.Run(() => ScannerAction(token2), token2).ContinueWith(art => { isGrabing = false; });
                                }
                                stepEnum = RunStepEnum.one21;
                            }
                            break;
                        case RunStepEnum.one21:
                            if (!PauseFlag)
                            {
                                if (!isGrabing)
                                {
                                    AddMessage("扫码完成，等待开始焊接信号M2520");
                                    stepEnum = RunStepEnum.one20;
                                }
                            }
                            break;
                        case RunStepEnum.twenty03:
                            if (!PauseFlag)
                            {
                                if (!isGrabing)
                                {
                                    if (IsUseVision)
                                    {
                                        //飞拍
                                        stepEnum = RunStepEnum.thirty;
                                    }
                                    else
                                    {
                                        //作业
                                        stepEnum = RunStepEnum.forty;
                                    }
                                }
                            }
                            break;
                        #endregion
                        #region 飞拍
                        case RunStepEnum.thirty:
                            if (!PauseFlag)
                            {
                                if (isGrabing)
                                {
                                    AddMessage("拍照正忙");
                                    stepEnum = RunStepEnum.thirty01;
                                }
                                else
                                {
                                    stepEnum = RunStepEnum.thirty02;
                                    AddMessage($"进入拍照流程");
                                }
                            }
                            break;
                        case RunStepEnum.thirty01:
                            if (!PauseFlag)
                            {
                                if (!isGrabing)//等拍照结束
                                {
                                    stepEnum = RunStepEnum.thirty02;
                                }
                            }
                            break;
                        case RunStepEnum.thirty02:
                            if (!PauseFlag)
                            {
                                source2 = new CancellationTokenSource();
                                CancellationToken token2 = source2.Token;
                                isGrabing = true;
                                Task.Run(() => GrabAction(token2), token2).ContinueWith(art => { isGrabing = false; });
                                stepEnum = RunStepEnum.thirty03;
                            }
                            break;
                        case RunStepEnum.thirty03:
                            if (!PauseFlag)
                            {
                                if (!isGrabing)
                                {
                                    stepEnum = RunStepEnum.thirty04;
                                }
                            }
                            break;
                        case RunStepEnum.thirty04:
                            if (!PauseFlag)
                            {
                                aggregator.SendMessage("CalcStart", "Run");//右侧开始计算
                                #region 存图
                                Task.Run(() =>
                                {
                                    List<string> strlist = new List<string>();
                                    for (int i = 0; i < getBarcodeService.Barcodes.Length; i++)
                                    {
                                        if (!string.IsNullOrEmpty(getBarcodeService.Barcodes[i]))
                                        {
                                            strlist.Add(getBarcodeService.Barcodes[i].Substring(0));
                                        }
                                    }
                                    string dirpath = Path.Combine(ImagePath, CurrentPartNum, DateTime.Now.ToString("yyyyMMddHHmmss"));
                                    if (strlist.Count > 0)
                                    {
                                        StringBuilder rBuilder = new StringBuilder(string.Join('_', strlist));
                                        foreach (var rInvalidChar in Path.GetInvalidFileNameChars())
                                        {
                                            rBuilder.Replace(rInvalidChar.ToString(), string.Empty);
                                        }
                                        dirpath += $"_{rBuilder}";
                                    }
                                    try
                                    {
                                        Directory.CreateDirectory(dirpath);
                                        foreach (var item in gTSCard.ImageList)
                                        {
                                            try
                                            {
                                                HOperatorSet.WriteImage(item.MImage, "jpeg", 0, Path.Combine(dirpath, $"{DateTime.Now:yyyyMMddHHmmss}_{item.Kind}_{item.CameraHand}_{item.Track}_{item.ImagePcsOrder}.jpg"));
                                            }
                                            catch (Exception ex)
                                            {
                                                logger.Error(ex);
                                                AddMessage(ex.Message);
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        AddMessage(ex.Message);
                                    }
                                });
                                #endregion
                                #region 计算图1
                                imageCalcFinishFlag = false;
                                Task.Run(() =>
                                {
                                    using var mdb1 = containerProvider.Resolve<MDbContext>();
                                    var _points = mdb1.XYZPoints.Where(p => p.Hand == 0 && p.IsUse).OrderBy(p => p.PcsOrderWork);

                                    if (_points.Any())
                                    {
                                        _points.ToList().ForEach(p =>
                                        {
                                            var visionPcs = mdb1.VisionPoints.FirstOrDefault(v => v.Hand == 0 && v.PcsOrder == p.PcsOrder);
                                            if (visionPcs != null)
                                            {
                                                HOperatorSet.GenRectangle1(out var rec01, visionPcs.Rec1Row1, visionPcs.Rec1Column1, visionPcs.Rec1Row2, visionPcs.Rec1Column2);

                                                var flyimage = gTSCard.ImageList.FirstOrDefault(img => img.CameraHand == visionPcs.CameraHand && img.Kind == visionPcs.ImageKind && img.Track == visionPcs.Track && img.ImagePcsOrder == visionPcs.ImagePcsOrder);
                                                if (flyimage != null)
                                                {
                                                    //0:未做模板 1:没找到 2:超限 200:PASS
                                                    VisionResult vresult = new VisionResult();
                                                    vresult.PcsOrder = p.PcsOrder;
                                                    vresult.r_name = p.Name;
                                                    vresult.r_recScale = rec01;
                                                    while (calcToken % 2 != 0 && calcToken < 999)
                                                    {
                                                        System.Threading.Thread.Sleep(100);
                                                    }
                                                    calcToken++;
                                                    try
                                                    {
                                                        HOperatorSet.CopyObj(flyimage.MImage, out var imaga1, 1, -1);
                                                        vresult.r_image = imaga1;

                                                        var scripts = mdb1.VisionScripts.Where(script => script.PointId == p.Id && script.IsUse).OrderBy(script => script.PcsOrder);
                                                        if (scripts.Any())
                                                        {
                                                            var list = scripts.ToList();
                                                            foreach (var script in list)
                                                            {
                                                                MFunc.VisionAction(mdb1, mVisionFunctions, script.ScriptFileName, imaga1, out var r_row, out var r_column, out var r_angle, out var result, out var r_region, out var additionalMessage);

                                                                vresult.r_additional_msg = additionalMessage;
                                                                bool rflag = result.I == 1 && r_row.TupleLength() > 0 && r_column.TupleLength() > 0 && r_angle.TupleLength() > 0;
                                                                if (rflag)
                                                                {
                                                                    HTuple _calc_qx, _calc_qy;
                                                                    if (visionPcs.CameraHand == 0)
                                                                    {
                                                                        HOperatorSet.AffineTransPoint2d(calibHomMat2D1, r_row, r_column, out _calc_qx, out _calc_qy);
                                                                    }
                                                                    else
                                                                    {
                                                                        HOperatorSet.AffineTransPoint2d(calibHomMat2D2, r_row, r_column, out _calc_qx, out _calc_qy);
                                                                    }

                                                                    var _leftCameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib1);
                                                                    var _rightCameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib2);
                                                                    var calibPoint = visionPcs.CameraHand == 0 ? _leftCameraCalib : _rightCameraCalib;
                                                                    var flypoint = mdb1.FlyGrabPoints.FirstOrDefault(fly => fly.Hand == visionPcs.CameraHand && fly.Kind == visionPcs.ImageKind && fly.Track == visionPcs.Track && fly.PcsOrder == visionPcs.ImagePcsOrder);
                                                                    if (flypoint != null)
                                                                    {
                                                                        var calc_qx = _calc_qx + flypoint.X - calibPoint.X;
                                                                        var calc_qy = _calc_qy + flypoint.Y - calibPoint.Y;
                                                                        double deltaX = (p.X - calc_qx.D) * -1;
                                                                        double deltaY = (p.Y - calc_qy.D) * -1;
                                                                        double deltaAngle = ((visionPcs.ST_Angle - r_angle) * -1).TupleDeg().D;



                                                                        HOperatorSet.TestRegionPoint(rec01, r_row - mRec.Height / 2, r_column - mRec.Width / 2, out var isInside1);
                                                                        HOperatorSet.TestRegionPoint(rec01, r_row + mRec.Height / 2, r_column + mRec.Width / 2, out var isInside2);

                                                                        if (Math.Abs(deltaX) > VxyLimit || Math.Abs(deltaY) > VxyLimit || (isInside1.I == 0 || isInside2.I == 0))
                                                                        {
                                                                            vresult.result = VResult.Limit;
                                                                            if (string.IsNullOrEmpty(vresult.r_additional_msg))
                                                                            {
                                                                                vresult.r_additional_msg = "Limit";
                                                                            }
                                                                            else
                                                                            {
                                                                                vresult.r_additional_msg += ";Limit";
                                                                            }
                                                                            r_region.Dispose();
                                                                            AddMessage($"{p.Name}用程序\"{script.ScriptFileName}\"偏差超限! ΔX={deltaX:f1}mm,ΔY={deltaY:f1}mm,Inside={isInside1.I == 1 && isInside2.I == 1}");
                                                                        }
                                                                        else
                                                                        {
                                                                            vresult.r_row = r_row;
                                                                            vresult.r_column = r_column;
                                                                            vresult.r_region = r_region;

                                                                            vresult.result = VResult.PASS;
                                                                            vresult.deltaX = deltaX;
                                                                            vresult.deltaY = deltaY;
                                                                            vresult.deltaAngle = deltaAngle;
                                                                            break;
                                                                        }

                                                                    }
                                                                    else
                                                                    {
                                                                        vresult.result = VResult.NG;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    AddMessage($"{p.Name}用\"{script.ScriptFileName}\"识别失败");
                                                                    vresult.result = VResult.NG;
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            vresult.result = VResult.NG;
                                                            AddMessage($"{p.Name}未选视觉脚本");
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        vresult.result = VResult.NG;
                                                        AddMessage(ex.Message);
                                                    }
                                                    VisionResultList.Add(vresult);
                                                    #region 存NG图片
                                                    if (vresult.result != VResult.PASS)
                                                    {
                                                        try
                                                        {
                                                            string[] paths = new string[] { ImagePath, CurrentPartNum, "NG", "Left", DateTime.Now.ToString("yyyyMMdd") };
                                                            string dirpath = Path.Combine(paths);
                                                            Directory.CreateDirectory(dirpath);
                                                            HOperatorSet.WriteImage(vresult.r_image, "bmp", 0, Path.Combine(dirpath, $"{vresult.r_name}_{DateTime.Now:yyyyMMddHHmmss}.bmp"));
                                                        }
                                                        catch (Exception ex) { AddMessage(ex.Message); }
                                                    }
                                                    #endregion
                                                    aggregator.SendMessage($"CalcToken2;{calcToken}", "Run");
                                                }
                                                else
                                                {
                                                    AddMessage($"{visionPcs.CameraHand}_{visionPcs.Track}_{visionPcs.ImagePcsOrder}无图像");
                                                }
                                            }
                                            else
                                            {
                                                AddMessage($"{p.PcsOrder}未设置视觉数据");
                                            }
                                        });

                                    }
                                    aggregator.SendMessage($"CalcToken2;1000", "Run");
                                }).ContinueWith(arg => { imageCalcFinishFlag = true; });
                                #endregion
                                stepEnum = RunStepEnum.thirty05;
                            }
                            break;
                        case RunStepEnum.thirty05:
                            if (!PauseFlag)
                            {
                                var mdb = containerProvider.Resolve<MDbContext>();
                                var leftPoints = mdb.XYZPoints.Where(p => p.Hand == 0).OrderBy(p => p.PcsOrderWork);
                                if (leftPoints.Any())
                                {
                                    curPoint = leftPoints.ToArray()[0];
                                }
                                else
                                {
                                    curPoint = new XYZPoint
                                    {
                                        X = leftInitPoint.X,
                                        Y = leftInitPoint.Y,
                                    };
                                }
                                var rightPoints = mdb.XYZPoints.Where(p => p.Hand == 1).OrderBy(p => p.PcsOrderWork);
                                if (rightPoints.Any())
                                {
                                    rightCurPoint = rightPoints.ToArray()[0];
                                }
                                else
                                {
                                    rightCurPoint = new XYZPoint
                                    {
                                        X = rightInitPoint.X,
                                        Y = rightInitPoint.Y,
                                    };
                                }
                                stepEnum = RunStepEnum.thirty06;
                            }
                            break;
                        case RunStepEnum.thirty06:
                            if (!PauseFlag)
                            {
                                if (LeftWaitCount >= 0)
                                {
                                    GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY, leftInitPoint.Y, XYRunSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX, curPoint.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY, curPoint.Y, XYRunSpeed);
                                }
                                GTSCard.AxisPosMove(ref axisX1, rightCurPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY1, rightCurPoint.Y, XYRunSpeed);
                                stepEnum = RunStepEnum.thirty07;
                            }
                            break;
                        case RunStepEnum.thirty07:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY) &&
                                 GTSCard.AxisPosMoveCheckDone(axisX1) && GTSCard.AxisPosMoveCheckDone(axisY1))
                                {
                                    stepEnum = RunStepEnum.thirty08;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                GTSCard.AxisStop(axisX1, 0);
                                GTSCard.AxisStop(axisY1, 0);
                                stepEnum = RunStepEnum.thirty06;
                            }
                            break;
                        case RunStepEnum.thirty08:
                            if (!PauseFlag)
                            {
                                if (imageCalcFinishFlag)
                                {
                                    stepEnum = RunStepEnum.forty;
                                }
                            }
                            break;
                        #endregion
                        #region 发命令给右边
                        case RunStepEnum.forty:
                            if (!PauseFlag)
                            {
                                aggregator.SendMessage("Start2", "Run");
                                otherFinishCount = 0;
                                XYfinishInitPoint_r = false;
                                mesRecords.Clear();

                                stepEnum = RunStepEnum.two;
                            }
                            break;
                        #endregion
                        #region 运动焊接 

                        case RunStepEnum.two:
                            if (!PauseFlag)
                            {
                                finishCount = 0;
                                AddMessage($"{stepEnum} 开始加载点位");
                                pcsQueue.Clear();
                                using var dbm = containerProvider.Resolve<MDbContext>();
                                var points = dbm?.XYZPoints?.Where(v => v.Hand == 0);
                                if (points.Any())
                                {
                                    var list = points.OrderBy(x => x.PcsOrderWork).ToList();
                                    foreach (var _point in list)
                                    {
                                        pcsQueue.Enqueue(_point);
                                    }
                                    weldPointsCount = points.Where(p => p.IsUse).Count();
                                    AddMessage($"{stepEnum} 点位加载完成 共启用 {weldPointsCount} 个点");
                                    GTSCard.SetDo(gTSCard.A1.CardNo, 5, 0);
                                }
                                stepEnum = RunStepEnum.two01;
                            }
                            break;
                        case RunStepEnum.two01:
                            if (!PauseFlag)
                            {
                                if (pcsQueue.TryPeek(out var _pcs))
                                {
                                    if (LeftWaitCount <= 0)
                                    {
                                        curPoint = _pcs;
                                        stepEnum = RunStepEnum.two02_1;
                                    }
                                    else
                                    {
                                        finishCount = LeftWaitCount;
                                        aggregator.SendMessage($"FinishCount1;{finishCount}", "Run");
                                        stepEnum = RunStepEnum.two14;//等右边先做
                                    }
                                }
                                else
                                {
                                    stepEnum = RunStepEnum.two03;
                                }
                            }
                            break;
                        #region 左手等待个数
                        case RunStepEnum.two14:
                            if (!PauseFlag)
                            {
                                GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY, leftInitPoint.Y, XYRunSpeed);
                                stepEnum = RunStepEnum.two15;
                            }
                            break;
                        case RunStepEnum.two15:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                                {
                                    stepEnum = RunStepEnum.two16;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                stepEnum = RunStepEnum.two14;
                            }
                            break;
                        case RunStepEnum.two16:
                            {
                                if (otherFinishCount > LeftWaitCount)
                                {
                                    stepEnum = RunStepEnum.two02_1; //左边开始动作
                                }
                            }
                            break;


                        #endregion
                        case RunStepEnum.two02_1:
                            if (!PauseFlag)
                            {
                                if ((weldPointsCount <= 0 || weldPointsCount > 0) && GTSCard.GetDi(axisX.CardNo, (ushort)上大气缸置位))//前左上超声波气缸1置位
                                {
                                    stepEnum = RunStepEnum.two02;
                                }
                            }
                            break;
                        case RunStepEnum.two02:
                            if (!PauseFlag)
                            {
                                GTSCard.AxisPosMove(ref axisX, curPoint.X + curPoint.X1, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY, curPoint.Y + curPoint.Y1, XYRunSpeed);
                                stepEnum = RunStepEnum.two02_2;
                            }
                            break;
                        case RunStepEnum.two02_2:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                                {
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2102, true);//降大气杠
                                        pLC.WriteMCoil(2103, false);
                                    }
                                    GTSCard.SetDo(gTSCard.A1.CardNo, 5, 1);
                                    stepEnum = RunStepEnum.two02_3;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                stepEnum = RunStepEnum.two02_2;
                            }
                            break;
                        case RunStepEnum.two02_3:
                            if (!PauseFlag)
                            {
                                if ((weldPointsCount == 0 || !IsUseVision || (IsUseVision && VisionResultList.Count > 0)) && GTSCard.GetDi(axisX.CardNo, 0))//大气缸置位
                                {
                                    stepEnum = RunStepEnum.two03;
                                }
                            }
                            break;
                        case RunStepEnum.two03:
                            if (!PauseFlag)
                            {
                                if (pcsQueue.TryPeek(out var _pcs))
                                {
                                    #region Comparison 复位
                                    //WeldingNumber = 0;
                                    //Time = string.Empty;
                                    //Date = string.Empty;
                                    //WeldingTime = 0;
                                    //PeakPower = 0;
                                    //ActualEnergy = 0;
                                    //TotalAbsoluteDepth = 0;
                                    //RelativeDepth = 0;
                                    //TotalRelativeDepth = 0;
                                    //TriggerPressure = 0;
                                    //WeldingPressure = 0;
                                    //FrequencyChange = string.Empty;
                                    //SetAmplitudeA = 0;
                                    //SetAmplitudeB = string.Empty;
                                    //ActualSpeed = 0;
                                    #endregion
                                    curPoint = pcsQueue.Dequeue();
                                    stepEnum = RunStepEnum.two04;
                                }
                                else
                                {
                                    aggregator.SendMessage($"FinishCount1;999", "Run");

                                    stepEnum = RunStepEnum.three;
                                }
                            }
                            break;

                        case RunStepEnum.two04:
                            if (!PauseFlag)
                            {
                                vresult = VResult.Null;
                                vx1 = 0;
                                vy1 = 0;
                                if (curPoint.IsUse)
                                {
                                    if (IsUseVision)
                                    {
                                        var vp = VisionResultList.FirstOrDefault(p => p.PcsOrder == curPoint.PcsOrder);
                                        if (vp != null)
                                        {
                                            vresult = vp.result;
                                            if (vp.result == VResult.PASS)
                                            {
                                                vx1 = vp.deltaX;
                                                vy1 = vp.deltaY;
                                                stepEnum = RunStepEnum.two05;
                                            }
                                            else
                                            {
                                                imageFailDone = false;
                                                if (pLC.Connected)
                                                {
                                                    pLC.WriteMCoil(2560, true);
                                                }
                                                //视觉处理失败的
                                                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                                {
                                                    DialogParameters param = new DialogParameters();
                                                    param.Add("PointName", curPoint.Name);
                                                    param.Add("Hand", curPoint.Hand);
                                                    param.Add("PcsOrder", curPoint.PcsOrder);
                                                    param.Add("Image", vp.r_image.CopyObj(1, -1));

                                                    var strs = vp.r_additional_msg.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                                                    string[] str1 = new string[strs.Length];
                                                    for (int i = 0; i < strs.Length; i++)
                                                    {
                                                        str1[i] = mVisionFunctions.FunResutlDictionary.ContainsKey(strs[i]) ? mVisionFunctions.FunResutlDictionary[strs[i]] : "未知错误";
                                                    }

                                                    AddMessage(vp.r_additional_msg);
                                                    param.Add("Message", string.Join('\n', str1));
                                                    dialogService.Show("VisionAlarmDialog", param, arg =>
                                                    {
                                                        if (arg.Result == ButtonResult.Yes)
                                                        {
                                                            try
                                                            {
                                                                using var mdb1 = containerProvider.Resolve<MDbContext>();
                                                                var row = arg.Parameters.GetValue<HTuple>("row");
                                                                var column = arg.Parameters.GetValue<HTuple>("column");
                                                                var visionPcs = mdb1.VisionPoints.FirstOrDefault(v => v.Hand == 0 && v.PcsOrder == curPoint.PcsOrder);
                                                                if (visionPcs != null)
                                                                {
                                                                    HOperatorSet.GenRectangle1(out var rec01, visionPcs.Rec1Row1, visionPcs.Rec1Column1, visionPcs.Rec1Row2, visionPcs.Rec1Column2);
                                                                    HTuple _calc_qx, _calc_qy;
                                                                    if (visionPcs.CameraHand == 0)
                                                                    {
                                                                        HOperatorSet.AffineTransPoint2d(calibHomMat2D1, row, column, out _calc_qx, out _calc_qy);
                                                                    }
                                                                    else
                                                                    {
                                                                        HOperatorSet.AffineTransPoint2d(calibHomMat2D2, row, column, out _calc_qx, out _calc_qy);
                                                                    }
                                                                    var _leftCameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib1);
                                                                    var _rightCameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib2);
                                                                    var calibPoint = visionPcs.CameraHand == 0 ? _leftCameraCalib : _rightCameraCalib;
                                                                    var flypoint = mdb1.FlyGrabPoints.FirstOrDefault(fly => fly.Hand == visionPcs.CameraHand && fly.Kind == visionPcs.ImageKind && fly.Track == visionPcs.Track && fly.PcsOrder == visionPcs.ImagePcsOrder);
                                                                    if (flypoint != null)
                                                                    {
                                                                        var calc_qx = _calc_qx + flypoint.X - calibPoint.X;
                                                                        var calc_qy = _calc_qy + flypoint.Y - calibPoint.Y;
                                                                        double deltaX = (curPoint.X - calc_qx.D) * -1;
                                                                        double deltaY = (curPoint.Y - calc_qy.D) * -1;
                                                                        vp.r_row = row;
                                                                        vp.r_column = column;
                                                                        HOperatorSet.GenRectangle1(out var rec02, vp.r_row - mRec.Height / 2, vp.r_column - mRec.Width / 2, vp.r_row + mRec.Height / 2, vp.r_column + mRec.Width / 2);
                                                                        CameraGCStyle0 = new Tuple<string, object>("Color", "forest green");
                                                                        CameraAppendHObject0 = rec02;
                                                                        HOperatorSet.GenCrossContourXld(out var cross, vp.r_row, vp.r_column, 24, 0);
                                                                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                                                        CameraAppendHObject0 = cross;
                                                                        CameraAppendHMessage0 = new HMsgEntry($"{curPoint.Name}\nΔX:{vp.deltaX:f3}mm\nΔY:{vp.deltaY:f3}mm\nΔR:{vp.deltaAngle:f2}°",
                                                                            40, 40, "green", "window", "box", "false", 24, "mono", "true", "false");

                                                                        HOperatorSet.TestRegionPoint(rec01, row - mRec.Height / 2, column - mRec.Width / 2, out var isInside1);
                                                                        HOperatorSet.TestRegionPoint(rec01, row + mRec.Height / 2, column + mRec.Width / 2, out var isInside2);

                                                                        if (Math.Abs(deltaX) > VxyLimit || Math.Abs(deltaY) > VxyLimit || isInside1.I == 0 || isInside2.I == 0)
                                                                        {
                                                                            vresult = VResult.Limit;
                                                                            vx1 = 0;
                                                                            vy1 = 0;
                                                                            AddMessage($"手动{curPoint.Name}偏差超限! ΔX={deltaX:f1}mm,ΔY={deltaY:f1}mm,Inside={isInside1.I == 1 && isInside2.I == 1}");
                                                                        }
                                                                        else
                                                                        {
                                                                            AddMessage($"{curPoint.Name}视觉失败，人工确认，继续焊接。");
                                                                            vresult = VResult.PASS;
                                                                            vx1 = deltaX;
                                                                            vy1 = deltaY;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                AddMessage(ex.Message);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            AddMessage($"{curPoint.Name}视觉失败，人工确认，取消焊接。");
                                                        }
                                                        imageFailDone = true;
                                                    });
                                                }));
                                                stepEnum = RunStepEnum.two04_1;
                                            }
                                            System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                            {
                                                try
                                                {

                                                    CameraImage0 = new HImage(vp.r_image.CopyObj(1, -1));
                                                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                                    CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                                    CameraAppendHObject0 = vp.r_recScale?.CopyObj(1, -1);
                                                    if (vp.result == VResult.PASS)
                                                    {

                                                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                                                        CameraAppendHObject0 = vp.r_region?.CopyObj(1, -1);

                                                        HOperatorSet.GenRectangle1(out var rec02, vp.r_row - mRec.Height / 2, vp.r_column - mRec.Width / 2, vp.r_row + mRec.Height / 2, vp.r_column + mRec.Width / 2);
                                                        CameraGCStyle0 = new Tuple<string, object>("Color", "forest green");
                                                        CameraAppendHObject0 = rec02;

                                                        HOperatorSet.GenCrossContourXld(out var cross, vp.r_row, vp.r_column, 24, 0);
                                                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                                        CameraAppendHObject0 = cross;
                                                        CameraAppendHMessage0 = new HMsgEntry($"{curPoint.Name}\nΔX:{vp.deltaX:f3}mm\nΔY:{vp.deltaY:f3}mm\nΔR:{vp.deltaAngle:f2}°",
                                                            40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
                                                    }
                                                }
                                                catch { }
                                            }));
                                        }
                                        else
                                        {
                                            CameraImage0 = null;
                                            AddMessage($"{curPoint.Name} 视觉未设置");
                                            stepEnum = RunStepEnum.two05;
                                        }
                                    }
                                    else
                                        stepEnum = RunStepEnum.two05;
                                }
                                else
                                {
                                    stepEnum = RunStepEnum.two05;
                                }
                            }
                            break;
                        case RunStepEnum.two04_1:
                            if (!PauseFlag)
                            {
                                if (imageFailDone)
                                {
                                    imageFailDone = false;
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2560, false);
                                    }
                                    stepEnum = RunStepEnum.two05;
                                }
                            }
                            break;
                        case RunStepEnum.two05:
                            {
                                finishCount++;
                                aggregator.SendMessage($"FinishCount1;{finishCount}", "Run");
                                stepEnum = RunStepEnum.two06;
                            }
                            break;
                        case RunStepEnum.two06:
                            if (!PauseFlag)
                            {
                                if (finishCount <= otherFinishCount)
                                {
                                    #region 准备数据
                                    List<M1Point> m1PointList = new List<M1Point>();
                                    var axisZ = gTSCard.A3;
                                    m1PointList.Add(new M1Point()
                                    {
                                        X = curPoint.X + vx1 + curPoint.X1,
                                        Y = curPoint.Y + vy1 + curPoint.Y1,
                                        //Y = curPoint.Y + curPoint.Y1,
                                        Z = GTSCard.GetPos(axisZ),
                                        Speed = XYRunSpeed,
                                        Acc = axisX.Acc,
                                        Type = 0
                                    });//横移
                                    #endregion
                                    GTSCard.SetCrd3D(axisX.CardNo, 1, true, axisX.AxisId, axisY.AxisId, axisZ.AxisId, (XYRunSpeed + 1) / axisX.Equiv / 1000, axisX.Acc * 1.1);
                                    GTSCard.AxisLnXYMove3D(axisX, axisY, axisZ, m1PointList, 1, 0);
                                    AddMessage($"{curPoint.Name}:ΔX:{vx1:F3},ΔY:{vy1:F3},气压写入{curPoint.TriggerPressure}");
                                    pLC.WriteRegisters(4018, new int[] { (int)curPoint.TriggerPressure });
                                    stepEnum = RunStepEnum.two07;
                                }
                            }
                            break;
                        case RunStepEnum.two07:
                            if (!PauseFlag)
                            {
                                GTSCard.AxisStartCrd(axisX.CardNo, 1);
                                stepEnum = RunStepEnum.two08;

                            }
                            break;
                        case RunStepEnum.two08:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisCheckCrdDone(axisX.CardNo, 1))
                                {

                                    if (curPoint.IsUse && ((IsUseVision && vresult == VResult.PASS) || !IsUseVision))
                                    {
                                        sw.Restart();

                                        //AddMessage($"{curPoint.Name}超声波：{(GTSCard.GetDi(axisX.CardNo,10)?"准备True": "准备False")}");

                                        stepEnum = RunStepEnum.two12;
                                    }
                                    else
                                    {
                                        if (curPoint.IsUse && (IsUseVision && vresult != VResult.PASS))
                                        {
                                            int _index = curPoint.ProductIndex < getBarcodeService.Barcodes.Length ? curPoint.ProductIndex : 0;
                                            var _curBarcode = getBarcodeService.Barcodes[_index];
                                            var _curName = curPoint.Name;
                                            var _curLazerDocumentIndex = curPoint.LazerDocumentIndex;
                                            var _curOperateMoment = DateTime.Now;
                                            #region 保存CSV
                                            var _record = new Comparison
                                            {
                                                WeldingNumber = 0,
                                                Time = DateTime.Now.ToString("HH:mm:ss"),
                                                Date = DateTime.Now.ToString("yyyy/MM/dd"),
                                                WeldingTime = 0,
                                                PeakPower = 0,
                                                ActualEnergy = 0,
                                                TotalAbsoluteDepth = 0,
                                                RelativeDepth = 0,
                                                TotalRelativeDepth = 0,
                                                TriggerPressure = 0,
                                                WeldingPressure = 0,
                                                FrequencyChange = "0",
                                                SetAmplitudeA = 0,
                                                SetAmplitudeB = "0",
                                                ActualSpeed = 0,
                                                BoardBarcode = getBarcodeService.BoardBarcode,
                                                Barcode = _curBarcode,
                                                Name = _curName,
                                                OperateMoment = _curOperateMoment,
                                                Hand = 0,
                                                LazerDocumentIndex = _curLazerDocumentIndex
                                            };
                                            Task.Run(() =>
                                            {
                                                string dirpath = Path.Combine(DataPath, CurrentPartNum, "Comparison");
                                                string barstr = MFunc.GetFromBarService(getBarcodeService);
                                                string fileName = $"{(string.IsNullOrEmpty(barstr) ? "NULL" : barstr)}_{curProductMoment}.csv";
                                                MFunc.WriteCSV(dirpath, fileName, _record);
                                            });
                                            #endregion
                                            #region 保存MES
                                            mesRecords.Add(_record);
                                            #endregion
                                        }
                                        stepEnum = RunStepEnum.two03;
                                    }
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX.CardNo, 1, 0);//暂停坐标系
                                stepEnum = RunStepEnum.two07;
                            }
                            break;
                        case RunStepEnum.two12:
                            if (!PauseFlag)
                            {
                                if (weldAlarm)
                                {
                                    var alarmstr = $"左焊接机{curPoint.Name}焊点报警,请人工确认！"; AddMessage($"左焊接机{curPoint.Name}焊点报警");
                                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        DialogParameters param = new DialogParameters();
                                        param.Add("Message", alarmstr);
                                        dialogService.Show("MessageAlarmDialog", param, arg =>
                                        {
                                            imageFailDone = true;
                                        });
                                    }));
                                    stepEnum = RunStepEnum.two13;
                                }
                                else
                                {
                                    stepEnum = RunStepEnum.two09;
                                }
                            }
                            break;
                        case RunStepEnum.two13:
                            if (!PauseFlag)
                            {
                                if (imageFailDone)
                                {
                                    imageFailDone = false;
                                    pLC.WriteMCoil(2560, false);
                                    sw.Restart();
                                    stepEnum = RunStepEnum.two09;
                                }
                            }
                            break;
                        case RunStepEnum.two09:
                            if (!PauseFlag)
                            {
                                if (sw.Elapsed.TotalSeconds >= PreDelay && !GTSCard.GetDi(axisX.CardNo, 0))
                                {
                                    int _index = curPoint.ProductIndex < getBarcodeService.Barcodes.Length ? curPoint.ProductIndex : 0;
                                    curBarcode = getBarcodeService.Barcodes[_index];
                                    curName = curPoint.Name;
                                    curOperateMoment = DateTime.Now;
                                    curLazerDocumentIndex = curPoint.LazerDocumentIndex;
                                    GTSCard.SetDo(gTSCard.A1.CardNo, 5, 1);//吹气复位
                                    sw.Stop();
                                    if (IsSimulate)
                                    {
                                        sw.Restart();
                                    }
                                    else
                                    {
                                        LazerDone = false;
                                        ExecuteReadyButtonCommand1.Execute((object)curPoint.LazerDocumentIndex);
                                        Task.Run(() =>
                                        {
                                            Stopwatch sw01 = new Stopwatch();
                                            sw01.Start();
                                            int stepnum2 = 0;
                                            double _delayTime = UltrasoundPreDelay;
                                            while (true)
                                            {
                                                switch (stepnum2)
                                                {
                                                    case 0:
                                                        if (sw01.Elapsed.TotalSeconds > _delayTime)
                                                        {
                                                            GTSCard.SetDo(axisX.CardNo, 3, 0);
                                                            stepnum2 = 1;
                                                            AddMessage($"stepnum2 = 1;{curPoint.Name}调用配方：{curPoint.LazerDocumentIndex}");
                                                        }
                                                        break;
                                                    case 1:
                                                        if (GTSCard.GetDi(axisX.CardNo, 2))
                                                        {
                                                            stepnum2 = 2;
                                                            AddMessage("stepnum2 = 2");
                                                        }
                                                        break;
                                                    case 2:
                                                        if (GTSCard.GetDi(axisX.CardNo, 9) && sw01.Elapsed.TotalSeconds > _delayTime)//左焊接机焊接完成信号
                                                        {
                                                            GTSCard.SetDo(axisX.CardNo, 3, 1);
                                                            stepnum2 = 3;
                                                            AddMessage("stepnum2 = 3");
                                                        }
                                                        break;
                                                    default:
                                                        break;
                                                }
                                                if ((!GTSCard.GetDi(axisX.CardNo, 3) && stepnum2 == 3 && sw01.Elapsed.TotalSeconds > _delayTime) || eMGButton)//左焊接机上传感器复位
                                                {
                                                    sw01.Stop();
                                                    GTSCard.SetDo(axisX.CardNo, 3, 1);
                                                    break;
                                                }
                                                System.Threading.Thread.Sleep(100);
                                            }
                                        }).ContinueWith(arg => LazerDone = true);
                                    }
                                    stepEnum = RunStepEnum.two10;
                                }
                            }
                            break;
                        case RunStepEnum.two10:
                            if (!PauseFlag)
                            {
                                if ((IsSimulate && sw.Elapsed.TotalSeconds > 1) || (!IsSimulate && LazerDone))
                                {
                                    if (pLC.Connected)
                                    {
                                        GTSCard.SetDo(gTSCard.A1.CardNo, 5, 0);
                                    }
                                    sw.Stop();

                                    //更新界面
                                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        aggregator.SendMessage($"Select;{curPoint.Id}", "Run");
                                    }));
                                    stepEnum = RunStepEnum.two11;
                                }
                            }
                            break;
                        case RunStepEnum.two11:
                            if (!PauseFlag)
                            {
                                stepEnum = RunStepEnum.two03;//返回上面;NEXT
                            }
                            break;

                        #endregion
                        #region 焊接完成
                        case RunStepEnum.three:
                            if (!PauseFlag)
                            {
                                if (pLC.Connected)//复位大气缸
                                {
                                    pLC.WriteMCoil(2103, true);
                                    pLC.WriteMCoil(2102, false);
                                }
                                GTSCard.SetDo(gTSCard.A1.CardNo, 5, 1);//吹气复位
                                sw.Restart();
                                stepEnum = RunStepEnum.three01_01;
                            }
                            break;
                        case RunStepEnum.three01_01:
                            if (!PauseFlag)
                            {
                                if (sw.Elapsed.TotalSeconds > 1 && !GTSCard.GetDi(axisX.CardNo, (ushort)上大气缸复位))
                                {
                                    sw.Stop();
                                    stepEnum = RunStepEnum.three02;
                                }
                            }
                            break;
                        case RunStepEnum.three02:
                            if (!PauseFlag)
                            {
                                GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY, leftInitPoint.Y, XYRunSpeed);
                                stepEnum = RunStepEnum.three03;
                            }
                            break;
                        case RunStepEnum.three03:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                                {
                                    stepEnum = RunStepEnum.three04;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                stepEnum = RunStepEnum.three02;
                            }
                            break;
                        case RunStepEnum.three04:
                            if (!PauseFlag)
                            {
                                if (otherFinishCount == 999 && XYfinishInitPoint_r)//右边工作完成，并且回初始位
                                {
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2570, true);//焊接完成
                                        pLC.WriteMCoil(2578, true);//焊机Z轴在安全位，可以流板
                                    }    
                                    if (!IsSimulate)
                                    {
                                       
                                    }
                                    else
                                    {
                                        AddMessage("空跑，不上传MES。");                                       
                                    }
                                    //清空条码

                                    for (int i = 0; i < getBarcodeService.Barcodes.Length; i++)
                                    {
                                        getBarcodeService.SetBarcode(string.Empty, i);
                                    }
                                    #region 计数
                                    var CycleTime = Math.Round(ctsw.Elapsed.TotalSeconds, 1);
                                    ctsw.Stop();
                                    #endregion
                                    stepEnum = RunStepEnum.one11;
                                }
                            }
                            break;
                        #endregion
                        default:
                            break;
                    }
                }
                catch { }


                Thread.Sleep(10);
            }
        }

        /// <summary>
        /// 停止所有轴动作
        /// </summary>
        private void ResetAction()
        {
            GTSCard.AxisStop(axisX, 1);//紧急停止
            GTSCard.AxisStop(axisY, 1);
            GTSCard.ServoOff(axisX);
            GTSCard.ServoOff(axisY);

            GTSCard.SetDo(gTSCard.A1.CardNo, 8, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 9, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 10, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 11, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 12, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 5, 1);
            if (pLC.Connected)//复位上气缸
            {
                pLC.WriteMCoil(2103, true);
                pLC.WriteMCoil(2102, false);
            }
            if (source2 != null)
            {
                source2.Cancel();
            }
        }

        /// <summary>
        /// 回原点
        /// </summary>
        /// <param name="token"></param>
        private void XHome(CancellationToken token)
        {
            int stepnum = 0;
            int actionCount = 0;
            AddMessage("X轴回原点中");
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                switch (stepnum)
                {
                    case 0:
                        if (!XHomed)
                        {
                            stepnum = 3;
                        }
                        else
                        {
                            AddMessage("X轴已回原点");
                            return;
                        }
                        break;
                    case 3:
                        if (!PauseFlag)
                        {
                            GTSCard.AxisHomeMove(axisX);
                            stepnum = 4;
                        }
                        break;
                    case 4:
                        if (!PauseFlag)
                        {
                            if (GTSCard.AxisHomeCheckDone(axisX))
                            {
                                actionCount++;
                                if (actionCount > 1)
                                {
                                    System.Threading.Thread.Sleep(2000);
                                    GTSCard.AxisZeroSet(axisX);
                                    var _leftDelta = JsonConvert.DeserializeObject<MPoint>(LeftDelta);
                                    GTSCard.AxisPosSet(axisX, _leftDelta.X);
                                    GTSCard.AxisEncSet(axisX, _leftDelta.X);

                                    GTSCard.AxisSynchAxisPos(axisX);
                                    GTSCard.SetSoftLimit(axisX);
                                    GTSCard.ClearAlm1(axisX);
                                    XHomed = true;
                                    aggregator.SendMessage($"X1Home;{XHomed}", "GlobalFlag");
                                    AddMessage("X轴回原点完成");
                                    return;
                                }
                                else
                                {
                                    GTSCard.AxisZeroSet(axisX);
                                    GTSCard.ClearAlm1(axisX);
                                    stepnum = 3;
                                }
                            }
                        }
                        else
                        {
                            GTSCard.AxisStop(axisX, 0);
                            stepnum = 3;
                        }
                        break;
                    default:
                        break;
                }
                System.Threading.Thread.Sleep(100);
            }
        }
        private void GrabAction(CancellationToken token)
        {
            AddMessage("开始拍照动作");
            #region 变量
            int stepnum = 500;
            Queue<FlyGrabPoint> leftGrabPointQueue = new Queue<FlyGrabPoint>();
            Queue<FlyGrabPoint> rightGrabPointQueue = new Queue<FlyGrabPoint>();
            FlyGrabPoint leftGrabPoint = new FlyGrabPoint(), rightGrabPoint = new FlyGrabPoint();
            Stopwatch sw = new Stopwatch();
            bool leftGrabDone = false, rightGrabDone = false;
            bool leftGrabResutl = false, rightGrabResult = false;
            bool leftFlyFinish = false, rightFlyFinish = false;
            FlyGrabPoint[] leftPathFlyGrabPoint = new FlyGrabPoint[0], rightPathFlyGrabPoint = new FlyGrabPoint[0];
            int[] Buf1 = new int[0], Buf2 = new int[0];
            int leftImageCount = 0, rightImageCount = 0;
            int trackCount = 0; bool imageFailDone = false;
            using var mdb = containerProvider.Resolve<MDbContext>();
            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == 0);
            if (_mParam != null)
            {
                LeftCameraExposureTime = double.Parse(_mParam.Value);
            }
            _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == 1);
            if (_mParam != null)
            {
                RightCameraExposureTime = double.Parse(_mParam.Value);
            }
            #endregion
            gTSCard.ImageList.Clear();
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                try
                {
                    switch (stepnum)
                    {
                        #region 单拍
                        case 500:
                            if (!PauseFlag)
                            {
                                leftGrabPointQueue.Clear();
                                var leftgrabpoints = mdb.FlyGrabPoints.Where(f => f.Hand == 0 && f.Kind == 0).OrderBy(f => f.PcsOrder);
                                if (leftgrabpoints.Any())
                                {
                                    leftgrabpoints.ToList().ForEach(p =>
                                    {
                                        leftGrabPointQueue.Enqueue(p);
                                    });
                                }
                                rightGrabPointQueue.Clear();
                                var rightgrabpoints = mdb.FlyGrabPoints.Where(f => f.Hand == 1 && f.Kind == 0).OrderBy(f => f.PcsOrder);
                                if (rightgrabpoints.Any())
                                {
                                    rightgrabpoints.ToList().ForEach(p =>
                                    {
                                        rightGrabPointQueue.Enqueue(p);
                                    });
                                }
                                stepnum = 501;
                            }
                            break;
                        case 501:
                            if (!PauseFlag)
                            {
                                if (leftGrabPointQueue.TryPeek(out var leftp) || rightGrabPointQueue.TryPeek(out var rightp))
                                {
                                    if (leftGrabPointQueue.TryPeek(out leftp))
                                    {
                                        leftGrabPoint = leftGrabPointQueue.Dequeue();
                                    }
                                    else
                                    {
                                        leftGrabPoint = new FlyGrabPoint
                                        {
                                            Id = -1,
                                            X = leftInitPoint.X,
                                            Y = leftInitPoint.Y,
                                            Z = leftInitPoint.Z,
                                            UseLight1 = true,
                                            UseLight2 = true
                                        };
                                    }
                                    if (rightGrabPointQueue.TryPeek(out rightp))
                                    {
                                        rightGrabPoint = rightGrabPointQueue.Dequeue();
                                    }
                                    else
                                    {
                                        //leftGrabPoint
                                        rightGrabPoint = new FlyGrabPoint
                                        {
                                            Id = -1,
                                            X = rightInitPoint.X,
                                            Y = rightInitPoint.Y,
                                            Z = rightInitPoint.Z,
                                            UseLight1 = true,
                                            UseLight2 = true
                                        };
                                    }
                                    stepnum = 502;
                                }
                                else
                                {
                                    stepnum = 600;
                                }
                            }
                            break;
                        case 502:
                            if (!PauseFlag)
                            {
                                GTSCard.AxisPosMove(ref axisX, leftGrabPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY, leftGrabPoint.Y, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisX1, rightGrabPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY1, rightGrabPoint.Y, XYRunSpeed);
                                stepnum = 503;
                            }
                            break;
                        case 503:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY) &&
                                 GTSCard.AxisPosMoveCheckDone(axisX1) && GTSCard.AxisPosMoveCheckDone(axisY1))
                                {
                                    sw.Restart();
                                    stepnum = 504;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                GTSCard.AxisStop(axisX1, 0);
                                GTSCard.AxisStop(axisY1, 0);
                                stepnum = 502;
                            }
                            break;
                        case 504:
                            if (!PauseFlag)
                            {
                                if (sw.Elapsed.TotalSeconds > FlyPreDelay)
                                {
                                    stepnum = 505;
                                }
                            }
                            break;
                        case 505:
                            if (!PauseFlag)
                            {

                                leftGrabResutl = true;
                                if (leftGrabPoint.Id > 0)
                                {
                                    leftGrabDone = false;
                                    leftCamera.ImageQueue.Clear();
                                    leftCamera.SetTriggerMode(0);
                                    leftCamera.SetExposureTime((float)LeftCameraExposureTime);
                                    leftCamera.StartGrabe();
                                    Task.Run(async () =>
                                    {
                                        bool breakFlag = false;
                                        Task task = new Task(() =>
                                        {
                                            int mIndex = 0;
                                            while (mIndex < 1 && !breakFlag)
                                            {
                                                HObject? hObj;
                                                if (leftCamera.ImageQueue.TryPeek(out hObj))
                                                {
                                                    leftCamera.ImageQueue.TryDequeue(out hObj);
                                                    gTSCard.ImageList.Add(new FlyImage
                                                    {
                                                        CameraHand = 0,
                                                        MImage = hObj,
                                                        Track = 0,
                                                        ImagePcsOrder = leftGrabPoint.PcsOrder,
                                                        Kind = leftGrabPoint.Kind
                                                    });
                                                    mIndex++;
                                                }
                                            }
                                        });
                                        task.Start();
                                        var delay = Task.Delay(3000);
                                        if (await Task.WhenAny(task, delay) == delay)
                                        {
                                            leftGrabResutl = false;
                                            breakFlag = true;
                                        }
                                        leftCamera.StopGrabe();

                                    }).ContinueWith(t => { leftGrabDone = true; });
                                }
                                else
                                {
                                    leftGrabDone = true;
                                }

                                rightGrabResult = true;
                                if (rightGrabPoint.Id > 0)
                                {
                                    rightGrabDone = false;
                                    rightCamera.ImageQueue.Clear();
                                    rightCamera.SetTriggerMode(0);
                                    rightCamera.SetExposureTime((float)RightCameraExposureTime);
                                    rightCamera.StartGrabe();
                                    Task.Run(async () =>
                                    {
                                        bool breakFlag = false;
                                        Task task = new Task(() =>
                                        {
                                            int mIndex = 0;
                                            while (mIndex < 1 && !breakFlag)
                                            {
                                                HObject? hObj;
                                                if (rightCamera.ImageQueue.TryPeek(out hObj))
                                                {
                                                    rightCamera.ImageQueue.TryDequeue(out hObj);
                                                    gTSCard.ImageList.Add(new FlyImage
                                                    {
                                                        CameraHand = 1,
                                                        MImage = hObj,
                                                        Track = 0,
                                                        ImagePcsOrder = rightGrabPoint.PcsOrder,
                                                        Kind = rightGrabPoint.Kind
                                                    });
                                                    mIndex++;
                                                }
                                            }
                                        });
                                        task.Start();
                                        var delay = Task.Delay(3000);
                                        if (await Task.WhenAny(task, delay) == delay)
                                        {
                                            rightGrabResult = false;
                                            breakFlag = true;
                                        }
                                        rightCamera.StopGrabe();

                                    }).ContinueWith(t => { rightGrabDone = true; });
                                }
                                else
                                {
                                    rightGrabDone = true;
                                }
                                stepnum = 506;
                            }
                            break;
                        case 506:
                            if (leftGrabDone && rightGrabDone)
                            {
                                leftGrabDone = false;
                                rightGrabDone = false;
                                if (!leftGrabResutl || !rightGrabResult)
                                {
                                    string alarmstr = string.Empty;
                                    if (!leftGrabResutl)
                                    {
                                        alarmstr += "左相机拍照失败";
                                        AddMessage("左相机拍照失败");
                                    }
                                    if (!rightGrabResult)
                                    {
                                        if (!leftGrabResutl)
                                        {
                                            alarmstr += "\n";
                                        }
                                        alarmstr += "右相机拍照失败";
                                        AddMessage("右相机拍照失败");
                                    }
                                    imageFailDone = false;
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2560, true);
                                    }
                                    AddMessage(alarmstr);
                                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        DialogParameters param = new DialogParameters();
                                        param.Add("Message", alarmstr);
                                        dialogService.Show("MessageAlarmDialog", param, arg =>
                                        {
                                            imageFailDone = true;
                                        });
                                    }));
                                    stepnum = 507;
                                }
                                else
                                {
                                    stepnum = 501;
                                }
                            }
                            break;
                        case 507:
                            if (!PauseFlag)
                            {
                                if (imageFailDone)
                                {
                                    imageFailDone = false;
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2560, false);
                                    }
                                    stepnum = 505;
                                }
                            }
                            break;
                        #endregion
                        #region 飞拍

                        case 600:
                            if (!PauseFlag)
                            {
                                leftFlyFinish = false; rightFlyFinish = false;

                                var pathFlyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == 0 && f.Kind == 2 && f.Track == trackCount).OrderBy(f => f.PcsOrder);
                                if (pathFlyPoints.Any())
                                {
                                    leftPathFlyGrabPoint = pathFlyPoints.ToArray();
                                    var flyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == 0 && f.Kind == 1 && f.Track == trackCount).OrderBy(f => f.PcsOrder);
                                    if (flyPoints.Any())
                                    {
                                        var pointArr = flyPoints.ToArray();
                                        leftImageCount = pointArr.Length;
                                        Buf1 = new int[pointArr.Length];
                                        double cameraGrabMovSpace = pointArr[0].X > pointArr[pointArr.Length - 1].X ? LeftFlyGrabPreDelay / 1000 * LineScanSpeed : LeftFlyGrabPreDelay / 1000 * LineScanSpeed * -1;
                                        for (int i = 0; i < pointArr.Length; i++)
                                        {
                                            Buf1[i] = (int)((pointArr[i].X - leftPathFlyGrabPoint[0].X + cameraGrabMovSpace) / axisX.Equiv);
                                        }
                                    }
                                    else
                                    {
                                        leftImageCount = 0;
                                    }
                                }
                                else
                                {
                                    leftFlyFinish = true;
                                }

                                pathFlyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == 1 && f.Kind == 2 && f.Track == trackCount).OrderBy(f => f.PcsOrder);
                                if (pathFlyPoints.Any())
                                {
                                    rightPathFlyGrabPoint = pathFlyPoints.ToArray();
                                    var flyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == 1 && f.Kind == 1 && f.Track == trackCount).OrderBy(f => f.PcsOrder);
                                    if (flyPoints.Any())
                                    {
                                        var pointArr = flyPoints.ToArray();
                                        rightImageCount = pointArr.Length;
                                        Buf2 = new int[pointArr.Length];
                                        double cameraGrabMovSpace = pointArr[0].X > pointArr[pointArr.Length - 1].X ? RightFlyGrabPreDelay / 1000 * LineScanSpeed : RightFlyGrabPreDelay / 1000 * LineScanSpeed * -1;
                                        for (int i = 0; i < pointArr.Length; i++)
                                        {
                                            Buf2[i] = (int)((pointArr[i].X - rightPathFlyGrabPoint[0].X + cameraGrabMovSpace) / axisX.Equiv);
                                        }
                                    }
                                    else
                                    {
                                        rightImageCount = 0;
                                    }

                                }
                                else
                                {
                                    rightFlyFinish = true;
                                }
                                if (leftFlyFinish && rightFlyFinish)
                                {
                                    return;//飞拍完成
                                }
                                else
                                {
                                    stepnum = 601;
                                }
                            }
                            break;


                        case 601:
                            if (!PauseFlag)
                            {
                                if (!leftFlyFinish)
                                {
                                    GTSCard.AxisPosMove(ref axisX, leftPathFlyGrabPoint[0].X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY, leftPathFlyGrabPoint[0].Y, XYRunSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY, leftInitPoint.Y, XYRunSpeed);
                                }
                                if (!rightFlyFinish)
                                {
                                    GTSCard.AxisPosMove(ref axisX1, rightPathFlyGrabPoint[0].X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY1, rightPathFlyGrabPoint[0].Y, XYRunSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX1, rightInitPoint.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY1, rightInitPoint.Y, XYRunSpeed);
                                }
                                stepnum = 602;
                            }
                            break;
                        case 602:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY) &&
                                 GTSCard.AxisPosMoveCheckDone(axisX1) && GTSCard.AxisPosMoveCheckDone(axisY1))
                                {
                                    sw.Restart();
                                    stepnum = 603;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                GTSCard.AxisStop(axisX1, 0);
                                GTSCard.AxisStop(axisY1, 0);
                                stepnum = 601;
                            }
                            break;
                        case 603:
                            if (!PauseFlag)
                            {
                                if (sw.Elapsed.TotalSeconds > FlyPreDelay)
                                {
                                    stepnum = 604;
                                }
                            }
                            break;
                        case 604:
                            if (!PauseFlag)
                            {
                                if (leftImageCount > 0)
                                {
                                    GTSCard.AxisCompareUse1(0, axisX.AxisId, Buf1);//设置飞拍数据

                                    leftCamera.ImageQueue.Clear();
                                    leftCamera.SetExposureTime((float)LeftCameraExposureTime);
                                    leftCamera.SetTriggerMode(1);
                                    leftCamera.StartGrabe();
                                }
                                if (rightImageCount > 0)
                                {
                                    GTSCard.AxisCompareUse2(0, axisX1.AxisId, Buf2);//设置飞拍数据
                                    rightCamera.ImageQueue.Clear();
                                    rightCamera.SetExposureTime((float)RightCameraExposureTime);
                                    rightCamera.SetTriggerMode(1);
                                    rightCamera.StartGrabe();
                                }
                                stepnum = 605;
                            }
                            break;
                        case 605:
                            if (!PauseFlag)
                            {
                                if (!leftFlyFinish)
                                {
                                    GTSCard.AxisPosMove(ref axisX, leftPathFlyGrabPoint[1].X, LineScanSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed);
                                }
                                if (!rightFlyFinish)
                                {
                                    GTSCard.AxisPosMove(ref axisX1, rightPathFlyGrabPoint[1].X, LineScanSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX1, rightInitPoint.X, XYRunSpeed);
                                }
                                stepnum = 606;
                            }
                            break;
                        case 606:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisX1))
                                {
                                    leftGrabResutl = true; rightGrabResult = true;
                                    int leftl = 0, rightl = 0;
                                    if (leftImageCount > 0)
                                    {
                                        int _index = 0;
                                        var flyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == 0 && f.Track == trackCount && f.Kind == 1).OrderBy(f => f.PcsOrder);
                                        var _arr = flyPoints.ToArray();
                                        leftCamera.StopGrabe();
                                        leftl = leftCamera.ImageQueue.Count;
                                        if (leftCamera.ImageQueue.Count >= _arr.Length)
                                        {
                                            while (leftCamera.ImageQueue.TryDequeue(out var _img))
                                            {
                                                //先查有没有拍过
                                                var _imgrecord = gTSCard.ImageList.FirstOrDefault(img => img.CameraHand == 0 && img.Kind == 1 && img.Track == trackCount && img.ImagePcsOrder == _arr[_index].PcsOrder);
                                                if (_imgrecord == null)
                                                {
                                                    gTSCard.ImageList.Add(new FlyImage
                                                    {
                                                        CameraHand = 0,
                                                        MImage = _img,
                                                        Track = trackCount,
                                                        ImagePcsOrder = _arr[_index].PcsOrder,
                                                        Kind = 1
                                                    });
                                                }
                                                else
                                                {
                                                    //拍过→更新
                                                    _imgrecord.MImage.Dispose();
                                                    _imgrecord.MImage = _img;
                                                }
                                                _index++;
                                            }
                                        }
                                        else
                                        {
                                            //图片长度不对
                                            leftGrabResutl = false;
                                        }
                                    }
                                    if (rightImageCount > 0)
                                    {
                                        int _index = 0;
                                        var flyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == 1 && f.Track == trackCount && f.Kind == 1).OrderBy(f => f.PcsOrder);
                                        var _arr = flyPoints.ToArray();
                                        rightCamera.StopGrabe();
                                        rightl = rightCamera.ImageQueue.Count;
                                        if (rightCamera.ImageQueue.Count >= _arr.Length)
                                        {
                                            while (rightCamera.ImageQueue.TryDequeue(out var _img))
                                            {
                                                //先查有没有拍过
                                                var _imgrecord = gTSCard.ImageList.FirstOrDefault(img => img.CameraHand == 1 && img.Kind == 1 && img.Track == trackCount && img.ImagePcsOrder == _arr[_index].PcsOrder);
                                                if (_imgrecord == null)
                                                {
                                                    gTSCard.ImageList.Add(new FlyImage
                                                    {
                                                        CameraHand = 1,
                                                        MImage = _img,
                                                        Track = trackCount,
                                                        ImagePcsOrder = _arr[_index].PcsOrder,
                                                        Kind = 1
                                                    });
                                                }
                                                else
                                                {
                                                    //拍过→更新
                                                    _imgrecord.MImage.Dispose();
                                                    _imgrecord.MImage = _img;
                                                }
                                                _index++;
                                            }
                                        }
                                        else
                                        {
                                            //图片长度不对
                                            rightGrabResult = false;
                                        }
                                    }
                                    if (leftGrabResutl && rightGrabResult)
                                    {
                                        trackCount++;
                                        stepnum = 600;
                                    }
                                    else
                                    {
                                        string alarmstr = string.Empty;
                                        if (!leftGrabResutl)
                                        {
                                            string str = $"左相机拍照失败:应拍{leftImageCount}张，实拍{leftl}张";
                                            alarmstr += str;
                                            AddMessage(str);
                                        }
                                        if (!rightGrabResult)
                                        {
                                            if (!leftGrabResutl)
                                            {
                                                alarmstr += "\n";
                                            }
                                            string str = $"右相机拍照失败:应拍{rightImageCount}张，实拍{rightl}张";
                                            alarmstr += str;
                                            AddMessage(str);
                                        }
                                        alarmstr += "\n关闭窗口或按复位、启动按钮重新飞拍";
                                        imageFailDone = false;
                                        if (pLC.Connected)
                                        {
                                            pLC.WriteMCoil(2560, true);
                                        }
                                        AddMessage(alarmstr);
                                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            DialogParameters param = new DialogParameters();
                                            param.Add("Message", alarmstr);
                                            dialogService.Show("MessageAlarmDialog", param, arg =>
                                            {
                                                imageFailDone = true;
                                            });
                                        }));
                                        stepnum = 607;
                                    }
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisX1, 0);
                                stepnum = 605;
                            }
                            break;
                        case 607:
                            if (!PauseFlag)
                            {
                                if (imageFailDone)
                                {
                                    imageFailDone = false;
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2560, false);
                                    }
                                    stepnum = 600;
                                }
                            }
                            break;
                        #endregion
                        default:
                            break;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(10);

            }
        }
        void LoadParamFromDB(int handIndex)
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                var _mParam = mdb.Params.FirstOrDefault(x => x.Name == "XYRunSpeed" && x.Hand == 0);
                if (_mParam != null)
                {
                    XYRunSpeed = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【XYRunSpeed】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "LineScanSpeed" && m.Hand == 0);
                if (_mParam != null)
                {
                    LineScanSpeed = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【LineScanSpeed】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "VxyLimit" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    VxyLimit = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【VxyLimit】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyPreDelay" && m.Hand == 0);
                if (_mParam != null)
                {
                    FlyPreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【FlyPreDelay】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyGrabPreDelay" && m.Hand == 0);
                if (_mParam != null)
                {
                    LeftFlyGrabPreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【LeftFlyGrabPreDelay】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyGrabPreDelay" && m.Hand == 1);
                if (_mParam != null)
                {
                    RightFlyGrabPreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【RightFlyGrabPreDelay】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == 0);
                if (_mParam != null)
                {
                    LeftCameraExposureTime = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【LeftCameraExposureTime】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == 1);
                if (_mParam != null)
                {
                    RightCameraExposureTime = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【RightCameraExposureTime】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "PreDelay" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    PreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【PreDelay】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "UltrasoundPreDelay" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    UltrasoundPreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【UltrasoundPreDelay】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "LeftWaitCount" && m.Hand == 0);
                if (_mParam != null)
                {
                    LeftWaitCount = Convert.ToInt32(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【LeftWaitCount】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ImagePath" && m.Hand == 0);
                if (_mParam != null)
                {
                    ImagePath = _mParam.Value;
                }
                else
                {
                    MessageBox.Show("【ImagePath】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "DataPath" && m.Hand == 0);
                if (_mParam != null)
                {
                    DataPath = _mParam.Value;
                }
                else
                {
                    MessageBox.Show("【DataPath】未查找到");
                }
                var _pointParam = mdb.Params.FirstOrDefault(m => m.Name == "PointInit" && m.Hand == 0);
                if (_pointParam != null)
                {
                    leftInitPoint = JsonConvert.DeserializeObject<MPoint>(_pointParam.Value);
                }
                else
                {
                    MessageBox.Show("【leftInitPoint】未查找到");
                }
                _pointParam = mdb.Params.FirstOrDefault(m => m.Name == "PointInit" && m.Hand == 0);
                if (_pointParam != null)
                {
                    rightInitPoint = JsonConvert.DeserializeObject<MPoint>(_pointParam.Value);
                }
                else
                {
                    MessageBox.Show("【rightInitPoint】未查找到");
                }
                _mParam = mdb.Params.FirstOrDefault(x => x.Name == "WeldingRec" && x.Hand == 0);
                if (_mParam != null)
                {
                    mRec = JsonConvert.DeserializeObject<MRec>(_mParam.Value);
                }
                else
                {
                    var MRec = new MRec
                    {
                        Column1 = 0,
                        Column2 = 0.0,
                        Row1 = 0,
                        Row2 = 0,
                        Height = 0,
                        Width = 0,
                    };
                    string jsonValue = JsonConvert.SerializeObject(MRec);
                    mdb.Params.Add(new Param
                    {
                        Name = "WeldingRec",
                        Value = jsonValue,
                        Type = typeof(MRec).Name,
                        Hand = 0,
                    });
                    mdb.SaveChanges();
                }
                _mParam = mdb.Params.FirstOrDefault(x => x.Name == "WeldingRec" && x.Hand == 0);
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "IsUseCamera" && m.Hand == 0);
                if (_mParam != null)
                {
                    IsUseCamera = Convert.ToBoolean(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "IsUseScanner" && m.Hand == 0);
                if (_mParam != null)
                {
                    IsUseScanner = Convert.ToBoolean(_mParam.Value);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void LoadGlobalParams()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var
                    _mParam = mdb.GlobalParams.FirstOrDefault(p => p.Name == "CurPartNum");
                if (_mParam != null)
                {
                    CurrentPartNum = _mParam.Value;
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(p => p.Name == "Delta1");
                if (_mParam != null)
                {
                    LeftDelta = _mParam.Value;
                }
                else
                {
                    MessageBox.Show("【Delta1】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "XMinDist");
                if (_mParam != null)
                {
                    XMinDist = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【XMinDist】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsSimulate");
                if (_mParam != null)
                {
                    IsSimulate = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【IsSimulate】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsUseVision");
                if (_mParam != null)
                {
                    IsUseVision = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【IsUseVision】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "TimeOutAlarm");
                if (_mParam != null)
                {
                    TimeOutAlarm = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【TimeOutAlarm】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsConfirmAlarm");
                if (_mParam != null)
                {
                    IsConfirmAlarm = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【IsConfirmAlarm】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "ConfirmPassword");
                if (_mParam != null)
                {
                    ConfirmPassword = (_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【ConfirmPassword】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib1");
                if (_mParam != null)
                {
                    CameraCalib1 = (_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【CameraCalib1】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib2");
                if (_mParam != null)
                {
                    CameraCalib2 = (_mParam.Value);
                }
                else
                {
                    MessageBox.Show("【CameraCalib2】未查找到");
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == HandEnum.Hand1.GetEnumDescription());
                if (_mParam != null)
                {
                    HandParam1 = JsonConvert.DeserializeObject<AxisParamClass>(_mParam.Value);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void LoadCameraParam()
        {
            try
            {
                string calibfilepath1 = "Camera\\Calib\\Left";
                string calibfilepath2 = "Camera\\Calib\\Right";

                HOperatorSet.ReadTuple(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath1, "CalibHomMat2D.tup"), out calibHomMat2D1);

                HOperatorSet.ReadTuple(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath2, "CalibHomMat2D.tup"), out calibHomMat2D2);

            }
            catch (Exception ex)
            {
                AddMessage(ex.Message);
            }
        }
        private void CameraScannerAction(CancellationToken token)
        {

        }
        private void ScannerAction(CancellationToken token)
        {
            #region 变量
            int stepnum = 400;
            Queue<BarcodePoint> barQueue = new Queue<BarcodePoint>();
            BarcodePoint curBar = new BarcodePoint();
            bool grabDone = false; HObject scanImage;
            bool imageFailDone = false;
            scanSw.Restart();
            #endregion
            HOperatorSet.GenEmptyObj(out scanImage);
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                try
                {
                    switch (stepnum)
                    {
                        case 400:
                            if (!PauseFlag)
                            {
                                if (scanSw.Elapsed.TotalSeconds > 0.5)
                                {
                                    Task.Run(() =>
                                    {
                                        getBarcodeService.BoardBarcode = MFunc.ScannerTcpClient(HandParam1.ScannerIP, "TRIGGER", HandParam1.ScannerPort, true);
                                        BoardBarcode = getBarcodeService.BoardBarcode;
                                        MFunc.ScannerTcpClient(HandParam1.ScannerIP, "RELEASE", HandParam1.ScannerPort, false);
                                        scanSw.Stop();

                                    }).ContinueWith(arg => { grabDone = true; });
                                    stepnum = 401;
                                }
                            }
                            break;
                        case 401:
                            if (!PauseFlag)
                            {
                                if (!string.IsNullOrEmpty(BoardBarcode) && (BoardBarcode != "NoRead" || BoardBarcode != "NR") && grabDone)
                                {
                                    AddMessage($"扫码成功，条码：{BoardBarcode}");
                                    stepnum = 402;
                                }
                                if (scanSw.Elapsed.TotalSeconds > 3)
                                {
                                    stepnum = 403;
                                }
                            }
                            break;
                        case 402:
                            if (!PauseFlag)
                            {
                                CheckBarCode(getBarcodeService.GetBarcode(BoardBarcode));
                                return;
                            }
                            break;
                        case 403:
                            if (!PauseFlag)
                            {
                                imageFailDone = false;
                                if (pLC.Connected)
                                {
                                    pLC.WriteMCoil(2560, true);
                                }
                                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    DialogParameters param = new DialogParameters();
                                    param.Add("Message", "扫码失败");
                                    dialogService.Show("MessageAlarmDialog", param, arg =>
                                    {
                                        imageFailDone = true;
                                    });
                                }));
                                stepnum = 404;
                            }
                            break;
                        case 404:
                            if (!PauseFlag)
                            {
                                if (imageFailDone)
                                {
                                    imageFailDone = false;
                                    if (pLC.Connected)
                                    {
                                        pLC.WriteMCoil(2560, false);
                                    }
                                    stepnum = 400;
                                }
                            }
                            break;

                        default:
                            break;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(100);
            }
        }
        bool CheckBarCode(RemoteBarcodeInfo? remoteBarcodeInfo)
        {
            bool r = false;
            if (remoteBarcodeInfo?.ProductList != null)
            {
                for (int i = 0; i < remoteBarcodeInfo.ProductList.Count; i++)
                {
                    var product = remoteBarcodeInfo.ProductList[i];
                    bool shouldUse = product.IsUse;

                    if (shouldUse && !string.IsNullOrEmpty(product.ProductBarcode))
                    {
                        getBarcodeService.SetBarcode(product.ProductBarcode, i);
                        AddMessage($"产品索引[{i}] - 条码: {product.ProductBarcode}");
                        r = true;
                    }
                }
            }
            else
            {
                AddMessage("获取条码为空");
            }
            AddMessage($"【M2580】True；【M2584】{!r}:{(!r ? "流板" : "工作")}");
            pLC.WriteMCoil(2584, !r);
            pLC.WriteMCoil(2580, true);
            return r;
        }
        private DelegateCommand<object> _executeReadyButtonCommand1;
        public DelegateCommand<object> ExecuteReadyButtonCommand1 => _executeReadyButtonCommand1 ??= new DelegateCommand<object>((param) =>
        {

            GTSCard.SetDo(axisX.CardNo, 7, 1);
            GTSCard.SetDo(axisX.CardNo, 2, 1);
            GTSCard.SetDo(axisX.CardNo, 1, 1);
            switch (param.ToString())
            {
                //J3- 19,33,32
                //EXO 7,2,1
                case "1":
                    GTSCard.SetDo(axisX.CardNo, 7, 1);
                    GTSCard.SetDo(axisX.CardNo, 2, 1);
                    GTSCard.SetDo(axisX.CardNo, 1, 0);
                    break;
                case "2":
                    GTSCard.SetDo(axisX.CardNo, 7, 1);
                    GTSCard.SetDo(axisX.CardNo, 2, 0);
                    GTSCard.SetDo(axisX.CardNo, 1, 1);
                    break;
                case "3":
                    GTSCard.SetDo(axisX.CardNo, 7, 1);
                    GTSCard.SetDo(axisX.CardNo, 2, 0);
                    GTSCard.SetDo(axisX.CardNo, 1, 0);
                    break;
                case "4":
                    GTSCard.SetDo(axisX.CardNo, 7, 0);
                    GTSCard.SetDo(axisX.CardNo, 2, 1);
                    GTSCard.SetDo(axisX.CardNo, 1, 1);
                    break;
                case "5":
                    GTSCard.SetDo(axisX.CardNo, 7, 0);
                    GTSCard.SetDo(axisX.CardNo, 2, 1);
                    GTSCard.SetDo(axisX.CardNo, 1, 0);
                    break;
                case "6":
                    GTSCard.SetDo(axisX.CardNo, 7, 0);
                    GTSCard.SetDo(axisX.CardNo, 2, 0);
                    GTSCard.SetDo(axisX.CardNo, 1, 1);
                    break;
                case "7":
                    GTSCard.SetDo(axisX.CardNo, 7, 0);
                    GTSCard.SetDo(axisX.CardNo, 2, 0);
                    GTSCard.SetDo(axisX.CardNo, 1, 0);
                    break;
                default:
                    break;
            }
        });
        void SerialPort_RxDataInd(byte[] data, uint length)
        {
            try
            {
                var d4018 = pLC.ReadDRegisters(4018, 1);
                #region 保存CSV
                var _record = new Comparison
                {
                    WeldingNumber = ultrasonicService.WeldingNumber,
                    Time = ultrasonicService.Time,
                    Date = ultrasonicService.Date,
                    WeldingTime = ultrasonicService.WeldingTime,
                    PeakPower = ultrasonicService.PeakPower,
                    SetActualEnergy = (int)(ultrasonicService.ActualEnergy),
                    ActualEnergy = ultrasonicService.ActualEnergy,
                    TotalAbsoluteDepth = ultrasonicService.TotalAbsoluteDepth,
                    RelativeDepth = ultrasonicService.RelativeDepth,
                    TotalRelativeDepth = ultrasonicService.TotalRelativeDepth,
                    TriggerPressure = ultrasonicService.TriggerPressure,
                    WeldingPressure = ultrasonicService.WeldingPressure,
                    FrequencyChange = ultrasonicService.FrequencyChange,
                    SetAmplitudeA = ultrasonicService.SetAmplitudeA,
                    SetAmplitudeB = ultrasonicService.SetAmplitudeB,
                    ActualSpeed = ultrasonicService.ActualSpeed,
                    BoardBarcode = getBarcodeService.BoardBarcode,
                    Barcode = curBarcode,
                    Name = curName,
                    OperateMoment = curOperateMoment,
                    Hand = 0,
                    LazerDocumentIndex = curLazerDocumentIndex,
                    Pressure = d4018[0],
                    Result = GTSCard.GetDi(axisX.CardNo, 8) ? "NG" : "OK"
                };
                AddMessage($"焊点:{curName},焊接次数:{ultrasonicService.WeldingNumber},时间:{ultrasonicService.Time},日期:{ultrasonicService.Date},焊接时间S:{ultrasonicService.WeldingTime:F3},峰值功率%:{ultrasonicService.PeakPower:F1},实际能量J:{ultrasonicService.ActualEnergy},绝对深度总值:{ultrasonicService.TotalAbsoluteDepth:F2}" +
                                       $"相对深度:{ultrasonicService.RelativeDepth:F2},相对深度总值:{ultrasonicService.TotalRelativeDepth:F2},触发压力:{ultrasonicService.TriggerPressure:F0},焊接压力:{ultrasonicService.WeldingPressure:F0},频率变化:{ultrasonicService.FrequencyChange}" +
                                       $"设定振幅A%:{ultrasonicService.SetAmplitudeA:F0},设定振幅B:{ultrasonicService.SetAmplitudeB},实际速率:{ultrasonicService.ActualSpeed:F0},压力:{d4018[0]},结果:{(GTSCard.GetDi(axisX.CardNo, 8) ? "NG" : "OK")}");
                AddMessage($"焊点:{curName},焊接次数:{ultrasonicService.WeldingNumber},时间:{ultrasonicService.Time},日期:{ultrasonicService.Date},焊接时间S:{ultrasonicService.WeldingTime:F3},峰值功率%:{ultrasonicService.PeakPower:F1},实际能量J:{ultrasonicService.ActualEnergy},绝对深度总值:{ultrasonicService.TotalAbsoluteDepth:F2}" +
                                       $"相对深度:{ultrasonicService.RelativeDepth:F2},相对深度总值:{ultrasonicService.TotalRelativeDepth:F2},触发压力:{ultrasonicService.TriggerPressure:F0},焊接压力:{ultrasonicService.WeldingPressure:F0},频率变化:{ultrasonicService.FrequencyChange}" +
                                       $"设定振幅A%:{ultrasonicService.SetAmplitudeA:F0},设定振幅B:{ultrasonicService.SetAmplitudeB},实际速率:{ultrasonicService.ActualSpeed:F0}");
                Task.Run(() =>
                {
                    string dirpath = Path.Combine(DataPath, CurrentPartNum, "Comparison");
                    string barstr = MFunc.GetFromBarService(getBarcodeService);
                    string fileName = $"{(string.IsNullOrEmpty(barstr) ? "NULL" : barstr)}_{curProductMoment}.csv";
                    MFunc.WriteCSV(dirpath, fileName, _record);
                });
                #endregion
                #region 保存MES
                mesRecords.Add(_record);
                #endregion
            }
            catch (Exception ex)
            {
                AddMessage(ex.Message);
            }
        }
        private void MessageRecieved(MessageModel @event)
        {
            try
            {
                if (@event.Filter == "GlobalFlag")
                {
                    string[] str = @event.Message.Split(';');
                    if (str.Length == 2)
                    {
                        switch (str[0])
                        {
                            case "StartButton":
                                if (startButton != (str[1].ToUpper() == "TRUE"))
                                {
                                    if (str[1].ToUpper() == "TRUE")
                                    {
                                        AddMessage("H1 启动按钮按下！");
                                    }
                                    else
                                    {
                                        AddMessage("H1 启动按钮松开！");
                                    }
                                    startButton = str[1].ToUpper() == "TRUE";
                                }
                                break;
                            case "ResetButton":
                                if (resetButton != (str[1].ToUpper() == "TRUE"))
                                {
                                    if (str[1].ToUpper() == "TRUE")
                                    {
                                        AddMessage("H1 复位按钮按下！");
                                    }
                                    else
                                    {
                                        AddMessage("H1 复位按钮松开！");
                                        pLC.WriteMCoil(3050, true);
                                    }
                                    resetButton = str[1].ToUpper() == "TRUE";
                                }
                                break;
                            case "EMGButton":
                                if (eMGButton != (str[1].ToUpper() == "TRUE"))
                                {
                                    if (str[1].ToUpper() == "TRUE")
                                    {
                                        AddMessage("H1 急停按钮按下！");
                                    }
                                    else
                                    {
                                        AddMessage("H1 急停按钮松开！");
                                    }
                                    eMGButton = str[1].ToUpper() == "TRUE";
                                }
                                break;
                            case "PauseButton":
                                {
                                    if (str[1].ToUpper() == "TRUE")
                                    {
                                        AddMessage("H1 停止按钮按下！");
                                    }
                                    else
                                    {
                                        AddMessage("H1 停止按钮松开！");
                                    }
                                    pauseButton = str[1].ToUpper() == "TRUE";
                                }
                                pauseButton = str[1].ToUpper() == "TRUE";
                                break;
                            case "XYfinishInitPoint_r":
                                XYfinishInitPoint_r = Convert.ToBoolean(str[1].ToUpper());
                                if (XYfinishInitPoint_r)
                                {
                                    AddMessage("Hand 2 已到初始位！");
                                }
                                else
                                {
                                    AddMessage("Hand 2 未到初始位！");
                                }
                                break;
                            case "X2Home":
                                X2Home = Convert.ToBoolean(str[1].ToUpper());
                                break;
                        }
                    }
                    else
                    {
                        AddMessage($"消息格式错误：{str} ");
                    }
                }
            }
            catch (Exception ex)
            {
                AddMessage($"消息接收错误：{ex.Message} ");
            }
        }
        #endregion
    }
}
