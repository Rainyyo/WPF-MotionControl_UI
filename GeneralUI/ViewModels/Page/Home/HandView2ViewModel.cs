using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Service;
using HalconDotNet;
using Newtonsoft.Json;
using NLog;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ViewROI;
using static System.Windows.Forms.AxHost;

namespace GeneralUI.ViewModels.Page.Home
{
    public class HandView2ViewModel : NavigationViewModel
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
        #region 导航
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (loadFirst)
            {
                axisX = gTSCard.A5;
                axisX1 = gTSCard.A1;
                axisY = gTSCard.A6;
                axisY1 = gTSCard.A2;


                LoadGlobalParams();
                LoadParamFromDB(1); 
                LoadCameraParam();

                BransonN01Config bransonConfig = new BransonN01Config()
                {
                    StartOut = 11,
                    RoofSensorIn = 6,
                    SerialPortCOM = HandParam2.UltrasonicSerialPortCOM,
                    WendingOn = 15,
                };
                ultrasonicService.Open(JsonConvert.SerializeObject(bransonConfig));
                ultrasonicService.RxDataInd = SerialPort_RxDataInd;
            }

        }
        #endregion
        public HandView2ViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            MessageStr = string.Empty;
            pLC = _containerProvider.Resolve<IPLCService>("PLC");
            gTSCard = _containerProvider.Resolve<IAxisCardService>("GTSCard");
            ultrasonicService = containerProvider.Resolve<IUltrasonicService>("rightUltrasonic");
            getBarcodeService = containerProvider.Resolve<IGetBarcodeService>();
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();

            source0 = new CancellationTokenSource();
            CancellationToken token = source0.Token;
            //Task.Run(() => Run(token), token);

            LoadParamFromDB(1);
            AddMessage("模块2加载完成");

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
                                LoadParamFromDB(1);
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
                        case "BoardBarcode":
                            {
                                BoardBarcode = strs[1];
                            }
                            break;
                        case "Start2":
                            {
                                start2 = true;
                            }
                            break;
                        case "CalcToken2":
                            {
                                calcToken = int.Parse(strs[1]);
                            }
                            break;
                        case "FinishCount1":
                            {
                                otherFinishCount = int.Parse(strs[1]);
                            }
                            break;
                        case "CalcStart":
                            {
                                Task.Run(() =>
                                {
                                    VisionResultList.Clear();
                                    using var mdb1 = containerProvider.Resolve<MDbContext>();
                                    var _points = mdb1.XYZPoints.Where(p => p.Hand == 1 && p.IsUse).OrderBy(p => p.PcsOrderWork);
                                    if (_points.Any())
                                    {
                                        _points.ToList().ForEach(p =>
                                        {
                                            var visionPcs = mdb1.VisionPoints.FirstOrDefault(v => v.Hand == 1 && v.PcsOrder == p.PcsOrder);
                                            if (visionPcs != null)
                                            {
                                                HOperatorSet.GenRectangle1(out var rec01, visionPcs.Rec1Row1, visionPcs.Rec1Column1, visionPcs.Rec1Row2, visionPcs.Rec1Column2);
                                                var flyimage = gTSCard.ImageList.FirstOrDefault(img => img.CameraHand == visionPcs.CameraHand && img.Kind == visionPcs.ImageKind && img.Track == visionPcs.Track && img.ImagePcsOrder == visionPcs.ImagePcsOrder);
                                                if (flyimage != null)
                                                {
                                                    //0:未做模板 1:没找到 2:超限 200:PASS
                                                    VisionResult vresult = new VisionResult();
                                                    vresult.PcsOrder = p.PcsOrder;
                                                    vresult.r_recScale = rec01;
                                                    vresult.r_name = p.Name;
                                                    while (calcToken % 2 != 1 && calcToken < 999)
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
                                                            string[] paths = new string[] { ImagePath, CurrentPartNum, "NG", "Right", DateTime.Now.ToString("yyyyMMdd") };
                                                            string dirpath = Path.Combine(paths);
                                                            Directory.CreateDirectory(dirpath);
                                                            HOperatorSet.WriteImage(vresult.r_image, "bmp", 0, Path.Combine(dirpath, $"{vresult.r_name}_{DateTime.Now:yyyyMMddHHmmss}.bmp"));
                                                        }
                                                        catch (Exception ex) { AddMessage(ex.Message); }
                                                    }
                                                    #endregion
                                                    aggregator.SendMessage($"CalcToken1;{calcToken}", "Run");
                                                }
                                                else
                                                {
                                                    AddMessage($"{visionPcs.CameraHand}_{visionPcs.Track}_{visionPcs.ImagePcsOrder}无图像");
                                                }
                                            }
                                            else
                                            {
                                                AddMessage($"{p.Name}未设置视觉数据");
                                            }
                                        });

                                    }
                                    aggregator.SendMessage($"CalcToken1;1000", "Run");
                                });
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
        private void XHome2(CancellationToken token)
        {
            int stepnum = 0;
            var axisX2 = axisX;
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
                            GTSCard.AxisHomeMove(axisX2);
                            stepnum = 4;
                        }
                        break;
                    case 4:
                        if (!PauseFlag)
                        {
                            if (GTSCard.AxisHomeCheckDone(axisX2))
                            {
                                actionCount++;
                                if (actionCount > 1)
                                {
                                    System.Threading.Thread.Sleep(2000);
                                    GTSCard.AxisZeroSet(axisX2);
                                    var _leftDelta = JsonConvert.DeserializeObject<MPoint>(LeftDelta);
                                    GTSCard.AxisPosSet(axisX2, _leftDelta.X);
                                    GTSCard.AxisEncSet(axisX2, _leftDelta.X);
                                    GTSCard.AxisSynchAxisPos(axisX2);
                                    GTSCard.SetSoftLimit(axisX2);
                                    GTSCard.ClearAlm1(axisX2);
                                    XHomed = true;
                                    aggregator.SendMessage($"X2Home;{XHomed}", "GlobalFlag");
                                    AddMessage("X轴回原点完成");
                                    return;
                                }
                                else
                                {
                                    GTSCard.AxisZeroSet(axisX2);
                                    GTSCard.ClearAlm1(axisX2);
                                    stepnum = 3;
                                }
                            }
                        }
                        else
                        {
                            GTSCard.AxisStop(axisX2, 0);
                            stepnum = 3;
                        }
                        break;
                    default:
                        break;
                }
                System.Threading.Thread.Sleep(100);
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
                _mParam = mdb.GlobalParams.FirstOrDefault(p => p.Name == "Delta2");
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
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == HandEnum.Hand2.GetEnumDescription());
                if (_mParam != null)
                {
                    HandParam2 = JsonConvert.DeserializeObject<AxisParamClass>(_mParam.Value);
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
        private void ResetAction()
        {
            GTSCard.AxisStop(axisX, 1);
            GTSCard.AxisStop(axisY, 1);
            GTSCard.ServoOff(axisX);
            GTSCard.ServoOff(axisY);
            GTSCard.ClearAlm1(axisX);
            GTSCard.ClearAlm1(axisY);

            GTSCard.SetDo(gTSCard.A1.CardNo, 0, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 1, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 2, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 3, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 4, 1);
            GTSCard.SetDo(gTSCard.A1.CardNo, 13, 1);//右吹气复位
            if (pLC.Connected)//右上气缸复位
            {
                pLC.WriteMCoil(2101, true);
                pLC.WriteMCoil(2100, false);
            }
        }
        void SerialPort_RxDataInd(byte[] data, uint length)
        {
            try
            {

                #region 保存CSV
                var _record = new Comparison
                {
                    WeldingNumber = ultrasonicService.WeldingNumber,
                    Time = ultrasonicService.Time,
                    Date = ultrasonicService.Date,
                    WeldingTime = ultrasonicService.WeldingTime,
                    PeakPower = ultrasonicService.PeakPower,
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
                    LazerDocumentIndex = curLazerDocumentIndex
                };
                AddMessage($"焊点:{curName},焊接次数:{ultrasonicService.WeldingNumber},时间:{ultrasonicService.Time},日期:{ultrasonicService.Date},焊接时间S:{ultrasonicService.WeldingTime:F3},峰值功率%:{ultrasonicService.PeakPower:F1},实际能量J:{ultrasonicService.ActualEnergy},绝对深度总值:{ultrasonicService.TotalAbsoluteDepth:F2}" +
                                     $"相对深度:{ultrasonicService.RelativeDepth:F2},相对深度总值:{ultrasonicService.TotalRelativeDepth:F2},触发压力:{ultrasonicService.TriggerPressure:F0},焊接压力:{ultrasonicService.WeldingPressure:F0},频率变化:{ultrasonicService.FrequencyChange}" +
                                     $"设定振幅A%:{ultrasonicService.SetAmplitudeA:F0},设定振幅B:{ultrasonicService.SetAmplitudeB},实际速率:{ultrasonicService.ActualSpeed:F0}");
                Task.Run(() =>
                {
                    Task.Run(() =>
                    {
                        string dirpath = Path.Combine(DataPath, CurrentPartNum, "Comparison");
                        string barstr = MFunc.GetFromBarService(getBarcodeService);
                        string fileName = $"{(string.IsNullOrEmpty(barstr) ? "NULL" : barstr)}_{curProductMoment}.csv";
                        MFunc.WriteCSV(dirpath, fileName, _record);
                    });
                });
                #endregion
                #region 保存MES
                string jsonString = JsonConvert.SerializeObject(_record, Formatting.Indented);
                aggregator.SendMessage(jsonString, "MES2");
                #endregion
            }
            catch (Exception ex)
            {
                AddMessage(ex.Message);
            }
        }
        #endregion
    }
}
