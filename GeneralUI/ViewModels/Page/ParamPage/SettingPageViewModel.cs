using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using HandyControl.Tools.Extension;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels.Page.ParamPage
{
    public class SettingPageViewModel : NavigationViewModel
    {
        private readonly IAxisCardService axisCardService;
        private readonly IServoModbusService servoModbus;
        private readonly IAuthnAndAuthzService _authnAndAuthzService;

        int handIndex = 0;
        private Logger logger = LogManager.GetLogger("logmodel1");
        private string PointInit = string.Empty;
        private AxisParm axisX, axisY;
        private CancellationTokenSource source0, source1;
        #region 属性   
        private Role curRole;
        public Role CurRole
        {
            get { return curRole; }
            set { SetProperty(ref curRole, value); }
        }
        private HandEnum curHand;
        public HandEnum CurHand
        {
            get { return curHand; }
            set { SetProperty(ref curHand, value); }
        }
        private bool isUseScanner;
        public bool IsUseScanner
        {
            get { return isUseScanner; }
            set { SetProperty(ref isUseScanner, value); }
        }
        private bool isUseCamera;
        public bool IsUseCamera
        {
            get { return isUseCamera; }
            set { SetProperty(ref isUseCamera, value); }
        }
        private bool isSimulate;
        public bool IsSimulate
        {
            get { return isSimulate; }
            set { SetProperty(ref isSimulate, value); }
        }
        private bool isUseVision;
        public bool IsUseVision
        {
            get { return isUseVision; }
            set { SetProperty(ref isUseVision, value); }
        }

        private double preDelay;
        public double PreDelay
        {
            get { return preDelay; }
            set { SetProperty(ref preDelay, value); }
        }
        private double _ultrasoundPreDelay;
        public double UltrasoundPreDelay
        {
            get { return _ultrasoundPreDelay; }
            set { SetProperty(ref _ultrasoundPreDelay, value); }
        }
        private int leftWaitCount;
        public int LeftWaitCount
        {
            get { return leftWaitCount; }
            set { SetProperty(ref leftWaitCount, value); }
        }
        private double xYRunSpeed;
        public double XYRunSpeed
        {
            get { return xYRunSpeed; }
            set { SetProperty(ref xYRunSpeed, value); }
        }
        private double cameraExposureTime;
        public double CameraExposureTime
        {
            get { return cameraExposureTime; }
            set { SetProperty(ref cameraExposureTime, value); }
        }
        private double vxyLimit;
        public double VxyLimit
        {
            get { return vxyLimit; }
            set { SetProperty(ref vxyLimit, value); }
        }
        private double flyPreDelay;
        public double FlyPreDelay
        {
            get { return flyPreDelay; }
            set { SetProperty(ref flyPreDelay, value); }
        }
        private double flyGrabPreDelay;
        public double FlyGrabPreDelay
        {
            get { return flyGrabPreDelay; }
            set { SetProperty(ref flyGrabPreDelay, value); }
        }
        private double lineScanSpeed;
        public double LineScanSpeed
        {
            get { return lineScanSpeed; }
            set { SetProperty(ref lineScanSpeed, value); }
        }
        private double xMinDist;
        public double XMinDist
        {
            get { return xMinDist; }
            set { SetProperty(ref xMinDist, value); }
        }
        private double yAbs;
        public double YAbs
        {
            get { return yAbs; }
            set { SetProperty(ref yAbs, value); }
        }
        private string imagePath;
        public string ImagePath
        {
            get { return imagePath; }
            set { SetProperty(ref imagePath, value); }
        }
        private string dataPath;
        public string DataPath
        {
            get { return dataPath; }
            set { SetProperty(ref dataPath, value); }
        }
        private ObservableCollection<AxisNormalPointDisp> normalPointList1;
        public ObservableCollection<AxisNormalPointDisp> NormalPointList1
        {
            get { return normalPointList1; }
            set { SetProperty(ref normalPointList1, value); }
        }

        private double timeOutAlarm;
        public double TimeOutAlarm
        {
            get { return timeOutAlarm; }
            set { SetProperty(ref timeOutAlarm, value); }
        }
        private bool isConfirmAlarm;
        public bool IsConfirmAlarm
        {
            get { return isConfirmAlarm; }
            set { SetProperty(ref isConfirmAlarm, value); }
        }
        private string confirmPassword = string.Empty;
        public string ConfirmPassword
        {
            get { return confirmPassword; }
            set { SetProperty(ref confirmPassword, value); }
        }

        private string cameraIP;
        public string CameraIP
        {
            get { return cameraIP; }
            set { SetProperty(ref cameraIP, value); }
        }
        private string ultrasonicSerialPortCOM;
        public string UltrasonicSerialPortCOM
        {
            get { return ultrasonicSerialPortCOM; }
            set { SetProperty(ref ultrasonicSerialPortCOM, value); }
        }
        private string plcIp;
        public string PlcIp
        {
            get { return plcIp; }
            set { SetProperty(ref plcIp, value); }
        }
        private string servoAbsCOM;
        public string ServoAbsCOM
        {
            get { return servoAbsCOM; }
            set { SetProperty(ref servoAbsCOM, value); }
        }
        private byte station;
        public byte Station
        {
            get { return station; }
            set { SetProperty(ref station, value); }
        }
        private string scannerIP;
        public string ScannerIP
        {
            get { return scannerIP; }
            set { SetProperty(ref scannerIP, value); }
        }
        private int scannerPort;
        public int ScannerPort
        {
            get { return scannerPort; }
            set { SetProperty(ref scannerPort, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> _isUseCameraCMD;
        public DelegateCommand<object> IsUseCameraCMD => _isUseCameraCMD ??= new DelegateCommand<object>((param) =>
        {
            if (param is bool r)
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsUseCamera");
                if (_mParam != null)
                {
                    _mParam.Value = r.ToString();
                    mdb.SaveChanges();
                }
            }

        });

        private DelegateCommand<object> _isUseScannerCMD;
        public DelegateCommand<object> IsUseScannerCMD => _isUseScannerCMD ??= new DelegateCommand<object>((param) =>
        {
            if (param is bool r)
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsUseScanner");
                if (_mParam != null)
                {
                    _mParam.Value = r.ToString();
                    mdb.SaveChanges();
                }
            }

        });
        private DelegateCommand _SelectionChangedCommand;
        public DelegateCommand SelectionChangedCommand => _SelectionChangedCommand ??= new DelegateCommand(() =>
        {
            handIndex = (int)CurHand;
            if (handIndex == 0)
            {
                axisX = axisCardService.A1;
                axisY = axisCardService.A2;
            }
            else if (handIndex == 1)
            {
                axisX = axisCardService.A5;
                axisY = axisCardService.A6;
            }
            LoadParamFromDB((int)CurHand);
            LoadGlobalParams();
            MessageBox.Show($"已切换为{CurHand.GetEnumDescription()}", "关闭", MessageBoxButton.OK, MessageBoxImage.Information);

        });
        private DelegateCommand<object> simulateSwitchCommand;
        public DelegateCommand<object> SimulateSwitchCommand => simulateSwitchCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param is bool r)
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsSimulate");
                if (_mParam != null)
                {
                    _mParam.Value = r.ToString();
                    mdb.SaveChanges();
                }
            }

        });
        private DelegateCommand<object> useVisionSwitchCommand;
        public DelegateCommand<object> UseVisionSwitchCommand => useVisionSwitchCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param is bool r)
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsUseVision");
                if (_mParam != null)
                {
                    _mParam.Value = r.ToString();
                    mdb.SaveChanges();
                }
            }

        });
        private DelegateCommand<object> textBoxLostFocusCommand;
        public DelegateCommand<object> TextBoxLostFocusCommand => textBoxLostFocusCommand ??= new DelegateCommand<object>((param) =>
        {
            try
            {
                switch (param.ToString())
                {
                    case "XYRunSpeed":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(x => x.Name == "XYRunSpeed" && x.Hand == 0);
                            if (_mParam != null)
                            {
                                _mParam.Value = XYRunSpeed.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "LineScanSpeed":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "LineScanSpeed" && m.Hand == 0);
                            if (_mParam != null)
                            {
                                _mParam.Value = LineScanSpeed.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "XMinDist":
                        {
                            using var mdb = containerProvider.Resolve<MainDbContext>();
                            var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "XMinDist");
                            if (_mParam != null)
                            {
                                _mParam.Value = XMinDist.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "VxyLimit":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "VxyLimit" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = VxyLimit.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "FlyPreDelay":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyPreDelay" && m.Hand == 0);
                            if (_mParam != null)
                            {
                                _mParam.Value = FlyPreDelay.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "FlyGrabPreDelay":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyGrabPreDelay" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = FlyGrabPreDelay.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "CameraExposureTime":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = CameraExposureTime.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "PreDelay":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "PreDelay" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = PreDelay.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "UltrasoundPreDelay":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "UltrasoundPreDelay" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = UltrasoundPreDelay.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "LeftWaitCount":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "LeftWaitCount" && m.Hand == 0);
                            if (_mParam != null)
                            {
                                _mParam.Value = LeftWaitCount.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "TimeOutAlarm":
                        {
                            using var mdb = containerProvider.Resolve<MainDbContext>();
                            var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "TimeOutAlarm");
                            if (_mParam != null)
                            {
                                _mParam.Value = TimeOutAlarm.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "IsConfirmAlarm":
                        {
                            using var mdb = containerProvider.Resolve<MainDbContext>();
                            var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsConfirmAlarm");
                            if (_mParam != null)
                            {
                                _mParam.Value = IsConfirmAlarm.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "ConfirmPassword":
                        {
                            using var mdb = containerProvider.Resolve<MainDbContext>();
                            var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "ConfirmPassword");
                            if (_mParam != null)
                            {
                                _mParam.Value = ConfirmPassword.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        });
        private DelegateCommand<object> _openDirectoryCommand;
        public DelegateCommand<object> OpenDirectoryCommand => _openDirectoryCommand ??= new DelegateCommand<object>((param) =>
        {
            using (var fbd = new FolderBrowserDialog())
            {
                System.Windows.Forms.DialogResult result = fbd.ShowDialog();
                if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    switch (param.ToString())
                    {
                        case "Image":
                            {
                                ImagePath = fbd.SelectedPath;
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ImagePath" && m.Hand == 0);
                                if (_mParam != null)
                                {
                                    _mParam.Value = fbd.SelectedPath;
                                    _mParam.Type = typeof(string).Name;
                                    mdb.SaveChanges();
                                }
                            }
                            break;
                        case "DataPath":
                            {
                                DataPath = fbd.SelectedPath;
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "DataPath" && m.Hand == 0);
                                if (_mParam != null)
                                {
                                    _mParam.Value = fbd.SelectedPath;
                                    _mParam.Type = typeof(string).Name;
                                    mdb.SaveChanges();
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        });
        private DelegateCommand<object> _teachNormalPointCommand;
        public DelegateCommand<object> TeachNormalPointCommand => _teachNormalPointCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param is AxisNormalPointDisp point)
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                if (MessageBox.Show($"确认示教\"{point.Name}\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    switch (point.Name)
                    {
                        case "初始点":
                            {
                                switch (handIndex)
                                {
                                    case 0:
                                        {
                                            var _pointInitb = JsonConvert.DeserializeObject<MPoint>(PointInit);
                                            point.X = _pointInitb.X = Math.Round(GTSCard.GetEnc(axisX), 3);
                                            point.Y = _pointInitb.Y = Math.Round(GTSCard.GetEnc(axisY), 3);
                                            var _param = mdb.Params.FirstOrDefault(m => m.Name == "PointInit" && m.Hand == 0);
                                            if (_param != null)
                                            {
                                                PointInit = _param.Value = JsonConvert.SerializeObject(_pointInitb);
                                            }

                                        }
                                        break;
                                    case 1:
                                        {
                                            var _pointInitb = JsonConvert.DeserializeObject<MPoint>(PointInit);
                                            point.X = _pointInitb.X = Math.Round(GTSCard.GetEnc(axisX), 3);
                                            point.Y = _pointInitb.Y = Math.Round(GTSCard.GetEnc(axisY), 3);
                                            var _param = mdb.Params.FirstOrDefault(m => m.Name == "PointInit" && m.Hand == 1);
                                            if (_param != null)
                                            {
                                                PointInit = _param.Value = JsonConvert.SerializeObject(_pointInitb);
                                            }
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                            break;
                        default:
                            break;
                    }
                    if (mdb.ChangeTracker.HasChanges())
                    {
                        mdb.SaveChanges();
                    }
                }
            }

        });
        private DelegateCommand<object> _jumpNormalPointCommand;
        public DelegateCommand<object> JumpNormalPointCommand => _jumpNormalPointCommand ??= new DelegateCommand<object>(async (param) =>
        {
            if (param is AxisNormalPointDisp point)
            {
                if (MessageBox.Show($"确认Jump运动到\"{point.Name}\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {

                    GTSCard.ServoOn(axisX);//X
                    GTSCard.ServoOn(axisY);//Y
                    GTSCard.AxisPosSet(axisX, GTSCard.GetEnc(axisX));
                    GTSCard.AxisPosSet(axisY, GTSCard.GetEnc(axisY));
                    source1 = new CancellationTokenSource();
                    CancellationToken token = source1.Token;
                    await Task.Run(() => JumpAction(token, point.X, point.Y, axisX, axisY, 9, 15), token);

                }
            }

        });
        private DelegateCommand<object> _confirmAlarCommand;
        public DelegateCommand<object> ConfirmAlarCommand => _confirmAlarCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param is bool r)
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsConfirmAlarm");
                if (_mParam != null)
                {
                    _mParam.Value = r.ToString();
                    mdb.SaveChanges();
                }
            }
        });

        private DelegateCommand<object> cmd;
        public DelegateCommand<object> CMD => cmd ??= new DelegateCommand<object>((param) =>
        {
            switch (param.ToString())
            {
                case "Get":
                    if (MessageBox.Show($"确定更新吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        try
                        {
                            int pls = servoModbus.ReadInovance((byte)(handIndex == 0 ? 1 : 2));
                            var pos = Math.Round(pls * axisY.Equiv, 3);
                            GTSCard.AxisPosSet(axisY, 0);
                            GTSCard.AxisEncSet(axisY, 0);
                            YAbs = pos;
                        }
                        catch (Exception ex)
                        {
                            logger.Error(ex);
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    break;
                case "保存":
                    if (MessageBox.Show($"确认保存参数吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using var mdb = containerProvider.Resolve<MainDbContext>();
                        var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == CurHand.GetEnumDescription());
                        if (_mParam != null)
                        {
                            var _param = new AxisParamClass
                            {
                                Hand = CurHand,
                                CameraIP = CameraIP,
                                UltrasonicSerialPortCOM = UltrasonicSerialPortCOM,
                                Station = Station,
                                AbsY = YAbs,
                                ScannerIP = ScannerIP,
                                ScannerPort = ScannerPort
                            };
                            // 序列化为 JSON 字符串
                            string jsonValue = JsonConvert.SerializeObject(_param);
                            _mParam.Value = jsonValue;
                        }
                        _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == PlcIp);
                        if (_mParam != null)
                        {
                            _mParam.Value = PlcIp;
                        }
                        _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == ServoAbsCOM);
                        if (_mParam != null)
                        {
                            _mParam.Value = ServoAbsCOM;
                        }
                        if (mdb.ChangeTracker.HasChanges())
                        {
                            mdb.SaveChanges();
                            MessageBox.Show("保存成功");
                        }
                    }
                    break;
                default:
                    // TODO: 默认处理
                    break;
            }

        });
        #endregion
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            aggregator.SendMessage("ReLoadParam", "Run");//重新加载参数
        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入
            var loginstate = _authnAndAuthzService.GetLoginState();
            CurRole = loginstate.Role;
            axisX = axisCardService.A1;
            axisY = axisCardService.A2;
            LoadParamFromDB(0);
            LoadGlobalParams();
        }
        #endregion
        #region 构造函数
        public SettingPageViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
            servoModbus = containerProvider.Resolve<IServoModbusService>("ServoModbus");
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
            NormalPointList1 = new ObservableCollection<AxisNormalPointDisp>();
        }
        #endregion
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
                    XYRunSpeed = 100;
                    mdb.Params.Add(new Param
                    {
                        Name = "XYRunSpeed",
                        Value = XYRunSpeed.ToString(),
                        Type = typeof(double).Name,
                        Hand = 0,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "LineScanSpeed" && m.Hand == 0);
                if (_mParam != null)
                {
                    LineScanSpeed = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    LineScanSpeed = 100;
                    mdb.Params.Add(new Param
                    {
                        Name = "LineScanSpeed",
                        Value = LineScanSpeed.ToString(),
                        Type = typeof(double).Name,
                        Hand = 0,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "VxyLimit" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    VxyLimit = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    VxyLimit = 10;
                    mdb.Params.Add(new Param
                    {
                        Name = "VxyLimit",
                        Value = VxyLimit.ToString(),
                        Type = typeof(double).Name,
                        Hand = handIndex,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyPreDelay" && m.Hand == 0);
                if (_mParam != null)
                {
                    FlyPreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    FlyPreDelay = 0.5;
                    mdb.Params.Add(new Param
                    {
                        Name = "FlyPreDelay",
                        Value = FlyPreDelay.ToString(),
                        Type = typeof(double).Name,
                        Hand = 0,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyGrabPreDelay" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    FlyGrabPreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    FlyGrabPreDelay = 0.91;
                    mdb.Params.Add(new Param
                    {
                        Name = "FlyGrabPreDelay",
                        Value = FlyGrabPreDelay.ToString(),
                        Type = typeof(double).Name,
                        Hand = handIndex,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    CameraExposureTime = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    CameraExposureTime = 200;
                    mdb.Params.Add(new Param
                    {
                        Name = "CameraExposureTime",
                        Value = CameraExposureTime.ToString(),
                        Type = typeof(double).Name,
                        Hand = handIndex,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "PreDelay" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    PreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    PreDelay = 0;
                    mdb.Params.Add(new Param
                    {
                        Name = "PreDelay",
                        Value = PreDelay.ToString(),
                        Type = typeof(double).Name,
                        Hand = handIndex,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "UltrasoundPreDelay" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    UltrasoundPreDelay = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    UltrasoundPreDelay = 0;
                    mdb.Params.Add(new Param
                    {
                        Name = "UltrasoundPreDelay",
                        Value = UltrasoundPreDelay.ToString(),
                        Type = typeof(double).Name,
                        Hand = handIndex,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "LeftWaitCount" && m.Hand == 0);
                if (_mParam != null)
                {
                    LeftWaitCount = Convert.ToInt32(_mParam.Value);
                }
                else
                {
                    LeftWaitCount = 0;
                    mdb.Params.Add(new Param
                    {
                        Name = "LeftWaitCount",
                        Value = LeftWaitCount.ToString(),
                        Type = typeof(int).Name,
                        Hand = 0,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ImagePath" && m.Hand == 0);
                if (_mParam != null)
                {
                    ImagePath = _mParam.Value;
                }
                else
                {
                    ImagePath = @"D:\存图";
                    mdb.Params.Add(new Param
                    {
                        Name = "ImagePath",
                        Value = ImagePath,
                        Type = typeof(string).Name,
                        Hand = 0,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "DataPath" && m.Hand == 0);
                if (_mParam != null)
                {
                    DataPath = _mParam.Value;
                }
                else
                {
                    DataPath = @"D:\数据报表";
                    mdb.Params.Add(new Param()
                    {
                        Name = "DataPath",
                        Value = DataPath,
                        Type = typeof(string).Name,
                        Hand = 0
                    });
                }
                NormalPointList1.Clear();
                var _pointParam = mdb.Params.FirstOrDefault(m => m.Name == "PointInit" && m.Hand == handIndex);
                if (_pointParam != null)
                {
                    PointInit = _pointParam.Value;
                    var pointInit = JsonConvert.DeserializeObject<MPoint>(_pointParam.Value);
                    NormalPointList1.Add(new AxisNormalPointDisp
                    {
                        X = pointInit.X,
                        Y = pointInit.Y,
                        Z = pointInit.Z,
                        Name = "初始点",
                        Unit = "mm"
                    });
                }
                else
                {
                    var pointInit = new MPoint
                    {
                        X = 0,
                        Y = 0.0,
                        Z = 0
                    };
                    string jsonValue = JsonConvert.SerializeObject(pointInit);
                    mdb.Params.Add(new Param
                    {
                        Name = "PointInit",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Hand = handIndex
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "IsUseScanner" && m.Hand == 0);
                if (_mParam != null)
                {
                    IsUseScanner = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    IsUseScanner = false;
                    mdb.Params.Add(new Param
                    {
                        Name = "IsUseScanner",
                        Value = IsUseScanner.ToString(),
                        Type = typeof(bool).Name,
                        Hand = 0,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "IsUseScanner" && m.Hand == 0);
                if (_mParam != null)
                {
                    IsUseScanner = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    IsUseScanner = false;
                    mdb.Params.Add(new Param
                    {
                        Name = "IsUseScanner",
                        Value = IsUseScanner.ToString(),
                        Type = typeof(bool).Name,
                        Hand = 0,
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "IsUseCamera" && m.Hand == 0);
                if (_mParam != null)
                {
                    IsUseCamera = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    IsUseCamera = false;
                    mdb.Params.Add(new Param
                    {
                        Name = "IsUseCamera",
                        Value = IsUseCamera.ToString(),
                        Type = typeof(bool).Name,
                        Hand = 0,
                    });
                }

                if (mdb.ChangeTracker.HasChanges())
                {
                    mdb.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void LoadGlobalParams()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "XMinDist");
                if (_mParam != null)
                {
                    XMinDist = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    XMinDist = 300;
                    mdb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "XMinDist",
                        Value = XMinDist.ToString(),
                        Type = typeof(double).Name,
                        Remark = "X轴最小间距"
                    });
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsSimulate");
                if (_mParam != null)
                {
                    IsSimulate = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    IsSimulate = true;
                    mdb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "IsSimulate",
                        Value = IsSimulate.ToString(),
                        Type = typeof(Boolean).Name,
                        Remark = "是否空跑"
                    });
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsUseVision");
                if (_mParam != null)
                {
                    IsUseVision = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    IsUseVision = false;
                    mdb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "IsUseVision",
                        Value = IsUseVision.ToString(),
                        Type = typeof(Boolean).Name,
                        Remark = "是否启用视觉"
                    });
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "TimeOutAlarm");
                if (_mParam != null)
                {
                    TimeOutAlarm = Convert.ToDouble(_mParam.Value);
                }
                else
                {
                    TimeOutAlarm = 5;
                    mdb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "TimeOutAlarm",
                        Value = TimeOutAlarm.ToString(),
                        Type = typeof(int).Name,
                        Remark = "超时报警"
                    });
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "IsConfirmAlarm");
                if (_mParam != null)
                {
                    IsConfirmAlarm = Convert.ToBoolean(_mParam.Value);
                }
                else
                {
                    IsConfirmAlarm = false;
                    mdb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "IsConfirmAlarm",
                        Value = IsConfirmAlarm.ToString(),
                        Type = typeof(Boolean).Name,
                        Remark = "是否启用报警确认"
                    });
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "ConfirmPassword");
                if (_mParam != null)
                {
                    ConfirmPassword = (_mParam.Value);
                }
                else
                {
                    ConfirmPassword = "12345";
                    mdb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "ConfirmPassword",
                        Value = ConfirmPassword.ToString(),
                        Type = typeof(int).Name,
                        Remark = "报警确认密码"
                    });
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "PlcIp");
                if (_mParam != null)
                {
                    plcIp = (_mParam.Value);
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "ServoAbsCOM");
                if (_mParam != null)
                {
                    ServoAbsCOM = (_mParam.Value);
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == CurHand.GetEnumDescription());
                if (_mParam != null)
                {
                    var json = JsonConvert.DeserializeObject<AxisParamClass>(_mParam.Value);
                    Station = json.Station;
                    YAbs=json.AbsY;
                    CameraIP=json.CameraIP;
                    UltrasonicSerialPortCOM=json.UltrasonicSerialPortCOM;
                    ScannerIP=json.ScannerIP;
                    ScannerPort=json.ScannerPort;
                }
                if (mdb.ChangeTracker.HasChanges())
                {
                    mdb.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void JumpAction(CancellationToken token, double tartgetX, double tartgetY, AxisParm axisX, AxisParm axisY, int CylinderIndex, int SensorIndex)
        {
            try
            {
                int stepnum = 0;
                while (true)
                {
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                    switch (stepnum)
                    {
                        case 0://Z运动到安全位
                            {
                                //pLC.WriteYCoil(CylinderIndex, false);
                                stepnum = 1;
                            }
                            break;
                        case 1:
                            //var xCoils = pLC.ReadXCoils(SensorIndex, 1);
                            //if (xCoils != null)
                            {
                                //if (xCoils[0])
                                {
                                    stepnum = 2;
                                }
                            }
                            break;
                        case 2:
                            {
                                GTSCard.AxisPosMove(ref axisX, tartgetX, 50);
                                GTSCard.AxisPosMove(ref axisY, tartgetY, 50);
                                stepnum = 3;
                            }
                            break;
                        case 3:
                            if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                            {
                                return;
                            }
                            break;
                        default:
                            break;
                    }
                    System.Threading.Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                Debug.WriteLine(ex.Message);
            }
        }
    }
}
