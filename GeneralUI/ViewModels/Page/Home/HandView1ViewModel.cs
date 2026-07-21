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
using System.Windows.Forms;
using System.Xml.Serialization;
using ViewROI;
using static GeneralUI.Model.Class;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels.Page.Home
{
    public class HandView1ViewModel : NavigationViewModel
    {
        #region 变量
        private object lockObj = new object();
        private static readonly Logger logger = LogManager.GetLogger("logmain");

        string LeftDelta = string.Empty, ConfirmPassword, ImagePath = string.Empty, DataPath = string.Empty;
        double XMinDist, XYRunSpeed, LineScanSpeed, VxyLimit, FlyPreDelay, LeftFlyGrabPreDelay, RightFlyGrabPreDelay, LeftCameraExposureTime, RightCameraExposureTime, PreDelay, UltrasoundPreDelay;
        bool loadFirst = true, IsSimulate, IsUseVision, IsConfirmAlarm;
        private MPoint leftInitPoint, rightInitPoint;

        private Stopwatch scansSw = new Stopwatch();

        private CancellationTokenSource source0, source1, source2;
        private readonly MVisionFunctions mVisionFunctions;
        private readonly IPLCService pLCService;
        private readonly IAxisCardService gTSCard;
        private readonly IHIKCameraService leftCamera, rightCamera;


        RunStepEnum stepEnum = new RunStepEnum();
        bool XHomed = false, X2Home = false;
        private List<MonitorAlarm> monitorAlarms;
        private double TimeOutAlarm;

        private AxisParm axisX;
        private AxisParm axisY;
        private AxisParm axisX2;
        private AxisParm axisY2;
        private int 上大气缸置位信号, 下气缸复位信号;
        HTuple calibHomMat2D1, calibHomMat2D2;
        ConcurrentBag<VisionResult> VisionResultList = new ConcurrentBag<VisionResult>();

        private int LeftWaitCount;
        #endregion
        #region 属性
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
        private string messageStr;
        public string MessageStr
        {
            get { return messageStr; }
            set { SetProperty(ref messageStr, value); }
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
                axisX2 = gTSCard.A5;
                axisY2 = gTSCard.A6;

                LoadCameraParam();
                LoadGlobalParams();
                LoadParamFromDB(0);
            }

        }
        #endregion
        public HandView1ViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            MessageStr = string.Empty;
            pLCService = _containerProvider.Resolve<IPLCService>("PLC");
            gTSCard = _containerProvider.Resolve<IAxisCardService>("GTSCard");
            leftCamera = containerProvider.Resolve<IHIKCameraService>("LeftCamera");
            rightCamera = containerProvider.Resolve<IHIKCameraService>("RightCamera");
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();

            source0 = new CancellationTokenSource();
            CancellationToken token = source0.Token;
            AddMessage("模块1加载完成");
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
            if (pLCService.Connected)//复位上气缸
            {
                pLCService.WriteMCoil(2103, true);
                pLCService.WriteMCoil(2102, false);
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
                                GTSCard.AxisPosMove(ref axisX2, rightGrabPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY2, rightGrabPoint.Y, XYRunSpeed);
                                stepnum = 503;
                            }
                            break;
                        case 503:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY) &&
                                 GTSCard.AxisPosMoveCheckDone(axisX2) && GTSCard.AxisPosMoveCheckDone(axisY2))
                                {
                                    sw.Restart();
                                    stepnum = 504;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                GTSCard.AxisStop(axisX2, 0);
                                GTSCard.AxisStop(axisY2, 0);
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
                                    if (pLCService.Connected)
                                    {
                                        pLCService.WriteMCoil(2560, true);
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
                                    if (pLCService.Connected)
                                    {
                                        pLCService.WriteMCoil(2560, false);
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
                                    GTSCard.AxisPosMove(ref axisX2, rightPathFlyGrabPoint[0].X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY2, rightPathFlyGrabPoint[0].Y, XYRunSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX2, rightInitPoint.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY2, rightInitPoint.Y, XYRunSpeed);
                                }
                                stepnum = 602;
                            }
                            break;
                        case 602:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY) &&
                                 GTSCard.AxisPosMoveCheckDone(axisX2) && GTSCard.AxisPosMoveCheckDone(axisY2))
                                {
                                    sw.Restart();
                                    stepnum = 603;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                GTSCard.AxisStop(axisX2, 0);
                                GTSCard.AxisStop(axisY2, 0);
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
                                    GTSCard.AxisCompareUse2(0, axisX2.AxisId, Buf2);//设置飞拍数据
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
                                    GTSCard.AxisPosMove(ref axisX2, rightPathFlyGrabPoint[1].X, LineScanSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX2, rightInitPoint.X, XYRunSpeed);
                                }
                                stepnum = 606;
                            }
                            break;
                        case 606:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisX2))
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
                                        if (pLCService.Connected)
                                        {
                                            pLCService.WriteMCoil(2560, true);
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
                                GTSCard.AxisStop(axisX2, 0);
                                stepnum = 605;
                            }
                            break;
                        case 607:
                            if (!PauseFlag)
                            {
                                if (imageFailDone)
                                {
                                    imageFailDone = false;
                                    if (pLCService.Connected)
                                    {
                                        pLCService.WriteMCoil(2560, false);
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
        private void ScanAction(CancellationToken token)
        {
            #region 变量
            int stepnum = 400;
            Queue<BarcodePoint> barQueue = new Queue<BarcodePoint>();
            BarcodePoint curBar = new BarcodePoint();
            bool grabDone = false; HObject scanImage;
            bool imageFailDone = false;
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
                                barQueue.Clear();
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var barPoints = mdb.BarcodePoints.Where(p => p.Id > 0).OrderBy(p => p.Kind);
                                if (barPoints.Any())
                                {
                                    barPoints.ToList().ForEach(p =>
                                    {
                                        barQueue.Enqueue(p);
                                    });
                                }
                                var boardBarPoint = mdb.BarcodePoints.FirstOrDefault(p => p.Kind == (int)BarcodeEnum.大板码);
                                if (boardBarPoint == null)
                                {
                                    //扫码，但是不扫大板码;
                                    if (BoardBarcode != string.Empty)
                                    {
                                        BoardBarcode = string.Empty;
                                        aggregator.SendMessage($"BoardBarcode;", "Run");                                       
                                    }
                                }
                                stepnum = 401;
                            }
                            break;
                        case 401:
                            if (!PauseFlag)
                            {
                                if (barQueue.TryPeek(out var _bar))
                                {
                                    curBar = barQueue.Dequeue();
                                    stepnum = 402;
                                }
                                else
                                {
                                    stepnum = 420;
                                }
                            }
                            break;
                        case 402:
                            if (!PauseFlag)
                            {
                                if (curBar.Hand == 0)
                                {
                                    GTSCard.AxisPosMove(ref axisX, curBar.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY, curBar.Y, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisX2, rightInitPoint.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY2, rightInitPoint.Y, XYRunSpeed);
                                }
                                else
                                {
                                    GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY, leftInitPoint.Y, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisX2, curBar.X, XYRunSpeed);
                                    GTSCard.AxisPosMove(ref axisY2, curBar.Y, XYRunSpeed);
                                }
                                stepnum = 403;
                            }
                            break;
                        case 403:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY) &&
                                    GTSCard.AxisPosMoveCheckDone(axisX2) && GTSCard.AxisPosMoveCheckDone(axisY2))
                                {
                                    scansSw.Restart();
                                    stepnum = 404;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                GTSCard.AxisStop(axisX2, 0);
                                GTSCard.AxisStop(axisY2, 0);
                                stepnum = 402;
                            }
                            break;
                        case 404:
                            if (!PauseFlag)
                            {
                                if (scansSw.Elapsed.TotalSeconds > FlyPreDelay)
                                {
                                    stepnum = 405;
                                }
                            }
                            break;
                        case 405:
                            if (!PauseFlag)
                            {
                                if (curBar.Hand == 0)
                                {
                                    grabDone = false;
                                    leftCamera.ImageQueue.Clear();
                                    leftCamera.SetTriggerMode(0);
                                    leftCamera.SetExposureTime((float)curBar.ExposureTime);
                                    leftCamera.StartGrabe();
                                    Task.Run(() =>
                                    {
                                        int mIndex = 0;
                                        while (mIndex < 1)
                                        {
                                            HObject? hObj;
                                            if (leftCamera.ImageQueue.TryPeek(out hObj))
                                            {
                                                leftCamera.ImageQueue.TryDequeue(out scanImage);
                                                mIndex++;
                                            }
                                        }
                                    }).ContinueWith(t => { leftCamera.StopGrabe(); grabDone = true; });
                                }
                                else
                                {
                                    grabDone = false;
                                    rightCamera.ImageQueue.Clear();
                                    rightCamera.SetTriggerMode(0);
                                    rightCamera.SetExposureTime((float)curBar.ExposureTime);
                                    rightCamera.StartGrabe();
                                    Task.Run(() =>
                                    {
                                        int mIndex = 0;
                                        while (mIndex < 1)
                                        {
                                            HObject? hObj;
                                            if (rightCamera.ImageQueue.TryPeek(out hObj))
                                            {
                                                rightCamera.ImageQueue.TryDequeue(out scanImage);
                                                mIndex++;
                                            }
                                        }
                                    }).ContinueWith(t => { rightCamera.StopGrabe(); grabDone = true; });
                                }
                                stepnum = 406;
                            }
                            break;
                        case 406:
                            if (!PauseFlag)
                            {
                                if (grabDone)
                                {
                                    grabDone = false;
                                    try
                                    {
                                        HOperatorSet.GenRectangle1(out var rec1, curBar.Rec1Row1, curBar.Rec1Column1, curBar.Rec1Row2, curBar.Rec1Column2);

                                        var bresutl = MFunc.Find2DBarcode(scanImage, rec1);
                                        if (bresutl.Item1)
                                        {
                                            string barcode = bresutl.Item2;
                                            int startIndex = barcode.IndexOf("HCXN");
                                            if (startIndex != -1)
                                            {
                                                // 提取从"HCXN"开始的子字符串
                                                string processedBarcode = barcode.Substring(startIndex);
                                                barcode = processedBarcode;
                                                AddMessage($"扫到条码: {curBar.ProductIndex + 1}: {barcode}");
                                            }
                                            else
                                            {
                                                AddMessage($"扫到条码: {curBar.ProductIndex + 1}: {barcode}");
                                            }
                                            ////AddMessage($"扫到条码:{curBar.ProductIndex + 1}:{barcode}");
                                            //var _barcodeRecord = new BarcodeCheck
                                            //{
                                            //    Barcode = barcode,
                                            //    Dates = curOperateMoment.ToString("yyyyMMddHHmmss")

                                            //};
                                            //barcodeCheck.Add(_barcodeRecord);
                                            ////var mesResult3 = GlobalMesInteraction.OnLdrBarcodeCheckOutApi(barcodeCheck.ToArray());
                                            ////AddMessage($"MES:{mesResult3.Result}:{mesResult3.ResultStr}");
                                            //switch ((BarcodeEnum)curBar.Kind)
                                            //{
                                            //    case BarcodeEnum.产品码:
                                            //        {
                                            //            getBarcodeService.SetBarcode(barcode, curBar.ProductIndex);
                                            //            //if (IsRemoteSetBarcode)
                                            //            //{
                                            //            //    ApiSendBarcode(barcode);
                                            //            //    AddMessage($"发送条码: {barcode}");
                                            //            //}
                                            //        }
                                            //        break;
                                            //    case BarcodeEnum.大板码:
                                            //        {
                                            //            getBarcodeService.BoardBarcode = barcode;
                                            //            AddMessage($"远程条码启用状态:{(IsRemoteSetBarcode ? "启用" : "不启用")}");
                                            //            BoardBarcode = getBarcodeService.BoardBarcode;
                                            //            SaveBoardBarcode(BoardBarcode);
                                            //            if (IsRemoteSetBarcode)
                                            //            {
                                            //                AddMessage($"远程条码获取成功大板码：{BoardBarcode}");
                                            //                var barinfo = getBarcodeService.GetBarcodeFromBoardBar(BoardBarcode);
                                            //                CheckBarCode(barinfo);
                                            //            }
                                            //            aggregator.SendMessage($"BoardBarcode;{BoardBarcode}", "Run");
                                            //        }
                                            //        break;
                                            //    default:
                                            //        break;
                                            //}
                                            //扫码成功
                                            stepnum = 401;
                                        }
                                        else
                                        {
                                            //扫码失败
                                            stepnum = 407;
                                        }

                                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            CameraImage0 = new HImage(scanImage);
                                            CameraGCStyle0 = new Tuple<string, object>("Color", "cornflower blue");
                                            CameraAppendHObject0 = rec1;
                                            if (bresutl.Item1)
                                            {
                                                CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                                CameraAppendHObject0 = bresutl.Item3;
                                                CameraAppendHMessage0 = new HMsgEntry(bresutl.Item2, 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                                            }
                                            else
                                            {
                                                CameraAppendHMessage0 = new HMsgEntry($"NG", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
                                            }
                                        }));
                                    }
                                    catch (Exception ex)
                                    {
                                        AddMessage(ex.Message);
                                        //扫码失败
                                        stepnum = 407;
                                    }
                                }
                            }
                            break;
                        case 407:
                            if (!PauseFlag)
                            {
                                imageFailDone = false;
                                if (pLCService.Connected)
                                {
                                    pLCService.WriteMCoil(2560, true);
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
                                stepnum = 408;
                            }
                            break;
                        case 408:
                            if (!PauseFlag)
                            {
                                if (imageFailDone)
                                {
                                    imageFailDone = false;
                                    if (pLCService.Connected)
                                    {
                                        pLCService.WriteMCoil(2560, false);
                                    }
                                    stepnum = 405;
                                }
                            }
                            break;
                        case 420:
                            if (!PauseFlag)
                            {
                                stepnum = 421;
                            }
                            break;
                        case 421:
                            if (!PauseFlag)
                            {
                                GTSCard.AxisPosMove(ref axisX, leftInitPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY, leftInitPoint.Y, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisX2, rightInitPoint.X, XYRunSpeed);
                                GTSCard.AxisPosMove(ref axisY2, rightInitPoint.Y, XYRunSpeed);
                                stepnum = 422;
                            }
                            break;
                        case 422:
                            if (!PauseFlag)
                            {
                                if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY) &&
                                 GTSCard.AxisPosMoveCheckDone(axisX2) && GTSCard.AxisPosMoveCheckDone(axisY2))
                                {
                                    return;
                                }
                            }
                            else
                            {
                                GTSCard.AxisStop(axisX, 0);
                                GTSCard.AxisStop(axisY, 0);
                                GTSCard.AxisStop(axisX2, 0);
                                GTSCard.AxisStop(axisY2, 0);
                                stepnum = 421;
                            }
                            break;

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
                var _mParam = mdb.GlobalParams.FirstOrDefault(p => p.Name == "Delta1");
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
        #endregion
    }
}
