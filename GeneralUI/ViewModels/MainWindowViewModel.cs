using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Service;
using GeneralUI.ViewModels.Page.CameraPage;
using GeneralUI.Views.Dialog.Login;
using GeneralUI.Views.Page;
using HalconDotNet;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using MvCamCtrl.NET;
using MvCamCtrl.NET.CameraParams;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using IPLCService = GeneralUI.Service.IPLCService;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        #region 变量
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly IAxisCardService axisCardService;
        private readonly IEventAggregator aggregator;
        private readonly IRegionManager regionManager;
        private readonly IServoModbusService servoModbus;
        private readonly IPLCService pLC;
        private readonly IHIKCameraService leftCamera;
        private readonly IHIKCameraService rightCamera;
        private CancellationTokenSource source1;
        private bool isFiest = true;
        private MainDbContext maindb;
        private string ServoAbsCOM = "COM7", PlcIp = "127.0.0.1";
        private bool isSignInDialogShow = false;
        private readonly IDialogService _dialogService;
        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        #endregion
        #region 属性
        public AxisParamClass HandParam1 { get; set; }
        public AxisParamClass HandParam2 { get; set; }
        public MPoint RightDelta { get; set; }
        public MPoint LeftDelta { get; set; }
        public string Title { get; set; } = "超声波焊接机";
        public string Version { get; set; } = "1.0.0";
        private bool _sidebarVisible = false;
        public bool SidebarVisible
        {
            get { return _sidebarVisible; }
            set { SetProperty(ref _sidebarVisible, value); }
        }
        private string _curPartNum;
        public string CurPartNum
        {
            get { return _curPartNum; }
            set { SetProperty(ref _curPartNum, value); }
        }
        private bool axisState;
        public bool AxisState
        {
            get { return axisState; }
            set { SetProperty(ref axisState, value); }
        }
        private bool leftCameraState;
        public bool LeftCameraState
        {
            get { return leftCameraState; }
            set { SetProperty(ref leftCameraState, value); }
        }
        private bool rightCameraState;
        public bool RightCameraState
        {
            get { return rightCameraState; }
            set { SetProperty(ref rightCameraState, value); }
        }
        private bool pLCState;
        public bool PLCState
        {
            get { return pLCState; }
            set { SetProperty(ref pLCState, value); }
        }
        private string loginStateStr;
        public string LoginStateStr
        {
            get { return loginStateStr; }
            set { SetProperty(ref loginStateStr, value); }
        }
        private Role curRole;
        public Role CurRole
        {
            get { return curRole; }
            set { SetProperty(ref curRole, value); }
        }
        private bool isActive;
        public bool IsActive
        {
            get { return isActive; }
            set { SetProperty(ref isActive, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand _AppLoadedEventCommand;
        public DelegateCommand AppLoadedEventCommand => _AppLoadedEventCommand ??= new DelegateCommand(() =>
        {
            LoginStateStr = "未登录";
            logger.Info("软件打开");
            try
            {
                List<AxisParm> axisParmList;
                string jsonString = File.ReadAllText(System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Top_A8.json"));
                axisParmList = JsonConvert.DeserializeObject<List<AxisParm>>(jsonString);
                axisCardService.A1 = axisParmList[0];
                axisCardService.A2 = axisParmList[1];
                axisCardService.A3 = axisParmList[2];
                axisCardService.A4 = axisParmList[3];
                axisCardService.A5 = axisParmList[4];
                axisCardService.A6 = axisParmList[5];
                axisCardService.A7 = axisParmList[6];
                axisCardService.A8 = axisParmList[7];
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }

            bool gtsCardInitResult = axisCardService.Init(8, "Top_A8", "Top_A8");
            if (!gtsCardInitResult)
            {
                logger.Error("轴卡初始化失败");
            }
            else
            {
                Task.Run(() =>
                {
                    var r = servoModbus.Connect(ServoAbsCOM);
                    if (r)
                    {
                        try
                        {
                            {
                                int pls = servoModbus.ReadInovance(HandParam1.Station);
                                GTSCard.AxisPosSet(axisCardService.A2, pls * axisCardService.A2.Equiv - HandParam1.AbsY + LeftDelta.Y);
                                GTSCard.AxisEncSet(axisCardService.A2, pls * axisCardService.A2.Equiv - HandParam1.AbsY + LeftDelta.Y);

                                GTSCard.AxisSynchAxisPos(axisCardService.A2);
                                GTSCard.SetSoftLimit(axisCardService.A2);
                            }
                            {
                                int pls = servoModbus.ReadInovance(HandParam2.Station);
                                GTSCard.AxisPosSet(axisCardService.A6, pls * axisCardService.A6.Equiv - HandParam2.AbsY + RightDelta.Y);
                                GTSCard.AxisEncSet(axisCardService.A6, pls * axisCardService.A6.Equiv - HandParam2.AbsY + RightDelta.Y);


                                GTSCard.AxisSynchAxisPos(axisCardService.A6);
                                GTSCard.SetSoftLimit(axisCardService.A6);

                            }
                        }
                        catch (Exception ex)
                        {
                            r = false;
                            aggregator.SendMessage("ErrorLock;绝对值伺服读取出错", "Run");
                            aggregator.SendMessage("绝对值伺服读取出错", "Print");
                            logger.Error(ex);
                        }
                        AxisState = r;
                    }
                    else
                    {
                        logger.Error("伺服位置端口连接失败");
                        aggregator.SendMessage("伺服位置端口连接失败", "Print");
                    }
                });
            }
            Task.Run(() =>
            {
                try
                {
                    var r = PLCState = pLC.Connect(PlcIp);
                    if (r)
                    {
                        System.Threading.Thread.Sleep(100);
                    }
                    aggregator.SendMessage($"PLC连接:{(r ? "成功" : "失败")}", "Print");
                    if (!r)
                    {
                        logger.Error("PLC连接失败");
                    }
                    //读PLC
                    source1 = new CancellationTokenSource();
                    CancellationToken token = source1.Token;

                    Task.Run(() => Run(token), token);

                }
                catch (Exception ex)
                {
                    logger.Error("PLC连接失败" + ex);
                }
            });
            Task.Run(() =>
            {
                try
                {

                    var r = leftCamera.OpenCamera(HandParam1.CameraIP);
                    LeftCameraState = r;
                    if (!r)
                    {
                        logger.Error("左相机连接失败");
                    }
                    aggregator.SendMessage($"左相机连接:{(r ? "成功" : "失败")}", "Print");
                    r = rightCamera.OpenCamera(HandParam2.CameraIP);
                    RightCameraState = r;
                    if (!r)
                    {
                        logger.Error("右相机连接失败");
                    }
                    aggregator.SendMessage($"右相机连接:{(r ? "成功" : "失败")}", "Print");
                }
                catch (Exception ex)
                {
                    logger.Error("相机连接失败" + ex);
                    throw;
                }
            });
            {
                //读PLC
                source1 = new CancellationTokenSource();
                CancellationToken token = source1.Token;

                //Task.Run(() => Run(token), token);
            }
            {
                Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                  {
                      regionManager.RequestNavigate("ContentRegion", "HomePage");
                      regionManager.RequestNavigate("SidebarRegion", "AxisJogPage");
                      //regionManager.RequestNavigate("ContentRegion", "MESPage");
                  }), System.Windows.Threading.DispatcherPriority.ContextIdle);
            }

        });
        private DelegateCommand _AppClosedEventCommand;
        public DelegateCommand AppClosedEventCommand => _AppClosedEventCommand ??= new DelegateCommand(async() =>
        {
            // TODO: 实现命令逻辑
            LoginState loginState = new LoginState()
            {
                LoginMoment = DateTime.Now,
                IsAcitve = false,
            };
            _authnAndAuthzService.SetLoginState(loginState);
            logger.Info("软件关闭");
            aggregator.SendMessage("Closing", "Run");
            if (source1 != null)
            {
                source1.Cancel();
            }
            GTSCard.AxisStop(axisCardService.A1, 1);
            GTSCard.AxisStop(axisCardService.A2, 1);
            GTSCard.AxisStop(axisCardService.A5, 1);
            GTSCard.AxisStop(axisCardService.A6, 1);
            GTSCard.ServoOff(axisCardService.A1);
            GTSCard.ServoOff(axisCardService.A2);
            GTSCard.ServoOff(axisCardService.A5);
            GTSCard.ServoOff(axisCardService.A6);
            GTSCard.SetDoPort1(axisCardService.A1.CardNo, 0xFFFF);
            leftCamera.CloseCamera();
            rightCamera.CloseCamera();
            if (pLC.Connected)
            {
                pLC.WriteYCoil(20, false);
                pLC.WriteYCoil(21, false);
            }
            await Task.Delay(200);
            servoModbus.Close();
            pLC.Close();

        });
        // 侧边栏切换命令
        private DelegateCommand _toggleSidebarCommand;
        public DelegateCommand ToggleSidebarCommand => _toggleSidebarCommand ??= new DelegateCommand(() =>
        {
            SidebarVisible = !SidebarVisible;

        });
        private DelegateCommand<object> _command;
        public DelegateCommand<object> Command => _command ??= new DelegateCommand<object>((param) =>
        {
            switch (param.ToString())
            {
                case "主页":
                    regionManager.RequestNavigate("ContentRegion", "HomePage");
                    break;
                case "参数":
                    regionManager.RequestNavigate("ContentRegion", "ParamPage");
                    break;
                case "料号":
                    regionManager.RequestNavigate("ContentRegion", "PartNumPage");
                    break;
                case "MES":
                    try
                    {
                        //regionManager.RequestNavigate("ContentRegion", "MESPage");
                    }
                    catch (Exception)
                    {
                        throw;
                    }

                    break;
                default:
                    // TODO: 默认处理
                    break;
            }
            SidebarVisible = false;
        });
        private DelegateCommand<object> _loginCommand;
        public DelegateCommand<object> LoginCommand => _loginCommand ??= new DelegateCommand<object>((param) =>
        {
            switch (param.ToString())
            {
                case "登录":
                    // TODO: 处理选项1
                    {
                        if (!isSignInDialogShow)
                        {
                            isSignInDialogShow = true;
                            DialogParameters _param = new DialogParameters();
                            //param.Add("PartNum", paramService.GetPart());
                            _dialogService.Show("LoginDialog", _param, arg =>
                            {
                                isSignInDialogShow = false;
                            });
                        }
                    }
                    break;
                case "登出":
                    // TODO: 处理选项2
                    {
                        if (MessageBox.Show("确认登出吗?", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                            LoginState loginState = new LoginState()
                            {
                                LoginMoment = DateTime.Now,
                                IsAcitve = false,
                            };
                            _authnAndAuthzService.SetLoginState(loginState);
                            //登出TODO: 登出逻辑
                            {
                                logger.Info("用户登出");
                                LoginStateStr = "未登录";
                                CurRole = loginState.Role;
                                SidebarVisible = false;
                                IsActive = loginState.IsAcitve;
                                regionManager.RequestNavigate("ContentRegion", "HomePage");
                            }
                        }
                    }
                    break;
                default:
                    // TODO: 默认处理
                    break;
            }

        });
        #endregion
        #region 构造函数
        public MainWindowViewModel(IRegionManager _regionManager, IContainerProvider containerProvider)
        {

            regionManager = _regionManager;
            aggregator = containerProvider.Resolve<IEventAggregator>();
            maindb = containerProvider.Resolve<MainDbContext>();

            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
            pLC = containerProvider.Resolve<IPLCService>("PLC");
            servoModbus = containerProvider.Resolve<IServoModbusService>("ServoModbus");

            leftCamera = containerProvider.Resolve<IHIKCameraService>("LeftCamera");
            leftCamera.ImageQueue = new ConcurrentQueue<HObject>();
            leftCamera.ImageCallback = ImageCallbackFunc1;

            rightCamera = containerProvider.Resolve<IHIKCameraService>("RightCamera");
            rightCamera.ImageQueue = new ConcurrentQueue<HObject>();
            rightCamera.ImageCallback = ImageCallbackFunc2;

            _dialogService = containerProvider.Resolve<IDialogService>();
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();

            aggregator.ResgiterMessageUI(arg =>
            {
                string[] strs = arg.Message.Split(';');
                switch (strs[0])
                {
                    case "ok":
                        {
                            AppLoadedEventCommand.Execute();//执行
                        }
                        break;
                    case "ChangePartNum":
                        {
                            CurPartNum = strs[1];
                            logger.Info($"切换到料号{CurPartNum}");
                        }
                        break;
                    default:
                        break;
                }
            }, "load");
            aggregator.ResgiterMessageUI(arg =>
            {
                try
                {
                    string[] strs = arg.Message.Split(";");
                    switch (strs[0])
                    {
                        case "UpdateState":
                            UpdateAuthState();
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                }
            }, "Auth");
            NlogConfig();
            LoadGlobalParams();
        }
        private void NlogConfig()
        {
            var config = new NLog.Config.LoggingConfiguration();

            // Targets where to log to: File and Console
            var logfile = new NLog.Targets.FileTarget("logfile") { FileName = "${basedir}/logs/Main/main_${shortdate}.log", Layout = "${longdate}|${level:uppercase=true}|${message}" };

            //var logfile1 = new NLog.Targets.FileTarget("logfile1") { FileName = "${basedir}/logs/model1/model1_${shortdate}.log", Layout = "${longdate}|${level:uppercase=true}|${message}" };
            //var logfile2 = new NLog.Targets.FileTarget("logfile2") { FileName = "${basedir}/logs/model2/model2_${shortdate}.log", Layout = "${longdate}|${level:uppercase=true}|${message}" };

            var logmes = new NLog.Targets.FileTarget("logmes") { FileName = "${basedir}/logs/MES/mes_${shortdate}.log", Layout = "${longdate}|${level:uppercase=true}|${message}" };
            //var logconsole = new NLog.Targets.ConsoleTarget("logconsole");

            // Rules for mapping loggers to targets            
            //config.AddRule(NLog.LogLevel.Info, NLog.LogLevel.Fatal, logconsole);
            config.AddRule(NLog.LogLevel.Debug, NLog.LogLevel.Fatal, logfile, "logmain");

            //config.AddRule(NLog.LogLevel.Debug, NLog.LogLevel.Fatal, logfile1, "logmodel1");
            //config.AddRule(NLog.LogLevel.Debug, NLog.LogLevel.Fatal, logfile2, "logmodel2");

            config.AddRule(NLog.LogLevel.Debug, NLog.LogLevel.Fatal, logmes, "logmes");
            // Apply config           
            NLog.LogManager.Configuration = config;
        }
        void ImageCallbackFunc1(IntPtr pData, ref MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser)
        {
            if (leftCamera.m_bIsDeviceOpen)
            {
                if (pFrameInfo.enPixelType == MvGvspPixelType.PixelType_Gvsp_Mono8)
                {
                    HObject Hobj;
                    HOperatorSet.GenImage1Extern(out Hobj, "byte", pFrameInfo.nWidth, pFrameInfo.nHeight, pData, IntPtr.Zero);
                    leftCamera.ImageQueue.Enqueue(Hobj.Clone());

                }
            }
        }
        void ImageCallbackFunc2(IntPtr pData, ref MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser)
        {
            if (rightCamera.m_bIsDeviceOpen)
            {
                if (pFrameInfo.enPixelType == MvGvspPixelType.PixelType_Gvsp_Mono8)
                {
                    HObject Hobj;
                    HOperatorSet.GenImage1Extern(out Hobj, "byte", pFrameInfo.nWidth, pFrameInfo.nHeight, pData, IntPtr.Zero);
                    rightCamera.ImageQueue.Enqueue(Hobj.Clone());
                }
            }
        }
        #endregion
        #region 方法函数  
        private void LoadGlobalParams()
        {
            try
            {
                // 1. 确保数据库存在
                maindb.Database.EnsureCreated();//不存在数据库和表自动进行创建

                // 2. 确保所有字段存在
                EnsureRemarkColumnExists();
                var _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == "ServoAbsCOM");
                if (_mParam != null)
                {
                    ServoAbsCOM = _mParam.Value;
                }
                else
                {
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "ServoAbsCOM",
                        Value = ServoAbsCOM,
                        Type = typeof(string).Name,
                        Remark = "轴绝对值串口"
                    });
                }

                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == "PlcIp");
                if (_mParam != null)
                {
                    PlcIp = _mParam.Value;
                }
                else
                {
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "PlcIp",
                        Value = PlcIp,
                        Type = typeof(string).Name,
                        Remark = "PLC IP地址"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == HandEnum.Hand1.GetEnumDescription());
                if (_mParam != null)
                {
                    HandParam1 = JsonConvert.DeserializeObject<AxisParamClass>(_mParam.Value);
                }
                else
                {
                    var defaultHandParam = new AxisParamClass
                    {
                        Hand = HandEnum.Hand1,
                        Station = 1,
                        AbsY = 0.0,
                        CameraIP = "192.168.100.1",
                        UltrasonicSerialPortCOM = "COM1",
                        ScannerIP = "192.168.100.1",
                        ScannerPort = 3000
                    };

                    // 序列化为 JSON 字符串
                    string jsonValue = JsonConvert.SerializeObject(defaultHandParam);

                    // 保存到数据库
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = HandEnum.Hand1.GetEnumDescription(),
                        Value = jsonValue,
                        Type = typeof(AxisParamClass).Name,
                        Remark = $"{HandEnum.Hand1.GetEnumDescription()}参数配置"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == HandEnum.Hand2.GetEnumDescription());
                if (_mParam != null)
                {
                    HandParam2 = JsonConvert.DeserializeObject<AxisParamClass>(_mParam.Value);
                }
                else
                {
                    var defaultHandParam = new AxisParamClass
                    {
                        Hand = HandEnum.Hand2,
                        Station = 2,
                        AbsY = 0.0,
                        CameraIP = "192.168.101.1",
                        UltrasonicSerialPortCOM = "COM2",
                        ScannerIP = "192.168.101.1",
                        ScannerPort = 3000
                    };

                    // 序列化为 JSON 字符串
                    string jsonValue = JsonConvert.SerializeObject(defaultHandParam);

                    // 保存到数据库
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = HandEnum.Hand2.GetEnumDescription(),
                        Value = jsonValue,
                        Type = typeof(AxisParamClass).Name,
                        Remark = $"{HandEnum.Hand2.GetEnumDescription()}参数配置"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == "CurPartNum");
                if (_mParam != null)
                {
                    CurPartNum = _mParam.Value;
                }
                else
                {
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "CurPartNum",
                        Value = "Test",
                        Type = "",
                        Remark = "当前料号"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == "PartList");
                if (_mParam == null)
                {
                    var myList = new List<string> { "Test" };
                    string jsonValue = JsonConvert.SerializeObject(myList);
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "PartList",
                        Value = jsonValue,
                        Type = "",
                        Remark = $"料号列表"
                    });
                }

                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name.Contains("CameraCalib"));
                if (_mParam == null)
                {
                    var CameraCalib = new MPoint
                    {
                        X = 0,
                        Y = 0.0,
                        Z = 0
                    };
                    string jsonValue = JsonConvert.SerializeObject(CameraCalib);
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "CameraCalib1",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "CameraCalib1"
                    });
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "CameraCalib2",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "CameraCalib2"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name.Contains("Border"));
                if (_mParam == null)
                {
                    var BorderSize = 0.0;
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "BorderWidth",
                        Value = BorderSize.ToString(),
                        Type = "",
                        Remark = "大板长"
                    });
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "BorderHeight",
                        Value = BorderSize.ToString(),
                        Type = "",
                        Remark = "大板长"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name.Contains("Mark"));
                if (_mParam == null)
                {
                    var Mrak = new MPoint
                    {
                        X = 0,
                        Y = 0.0,
                        Z = 0
                    };
                    string jsonValue = JsonConvert.SerializeObject(Mrak);
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "Mark1",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "Mark1"
                    });
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "Mark2",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "Mrak2"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == "Delta1");
                if (_mParam != null)
                {
                    LeftDelta = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == "Delta2");
                if (_mParam != null)
                {
                    RightDelta = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);                    RightDelta = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name.Contains("Delta"));
                if (_mParam == null)
                {
                    var Delta = new MPoint
                    {
                        X = 0,
                        Y = 0.0,
                        Z = 0
                    };
                    string jsonValue = JsonConvert.SerializeObject(Delta);
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "Delta1",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "Delta1"
                    });
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "Delta2",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "Delta2"
                    });
                }
                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name.Contains("CalibOffsetPixel"));
                if (_mParam == null)
                {
                    var CalibOffsetPixel = new OffsetPixel1
                    {
                        Row0 = 0,
                        Column0 = 0.0,
                        Row1 = 0,
                        Column1 = 0.0,
                    };
                    string jsonValue = JsonConvert.SerializeObject(CalibOffsetPixel);
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "CalibOffsetPixel1",
                        Value = jsonValue,
                        Type = typeof(OffsetPixel1).Name,
                        Remark = "CalibOffsetPixel1"
                    });
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "CalibOffsetPixel2",
                        Value = jsonValue,
                        Type = typeof(OffsetPixel1).Name,
                        Remark = "CalibOffsetPixel2"
                    });
                }

                _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name.Contains("CameraCalibLazer"));
                if (_mParam == null)
                {
                    var CameraCalibLazer = new MPoint
                    {
                        X = 0,
                        Y = 0.0,
                        Z = 0
                    };
                    string jsonValue = JsonConvert.SerializeObject(CameraCalibLazer);
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "CameraCalibLazer1",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "CameraCalibLazer1"
                    });
                    maindb.GlobalParams.Add(new GlobalParams
                    {
                        Name = "CameraCalibLazer2",
                        Value = jsonValue,
                        Type = typeof(MPoint).Name,
                        Remark = "CameraCalibLazer2"
                    });
                }

                if (maindb.ChangeTracker.HasChanges())
                {
                    maindb.SaveChanges();
                    if (MessageBox.Show("初始化完成，程序即将关闭", "关闭", MessageBoxButton.OK, MessageBoxImage.Information) == MessageBoxResult.Yes)
                    {
                        AppClosedEventCommand.Execute();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// 确保 GlobalParams 表包含所有必要的字段
        /// </summary>
        private void EnsureRemarkColumnExists()
        {
            try
            {
                // 直接尝试添加字段
                //maindb.Database.ExecuteSqlRaw("ALTER TABLE \"GlobalParams\" ADD COLUMN \"Name\" TEXT NOT NULL DEFAULT ''");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 1)
            {
                // 错误码 1 表示 SQLite 错误
                // 如果是 "duplicate column name" 则忽略
                if (ex.Message.Contains("duplicate column name"))
                {
                    // 字段已存在，正常
                }
                else if (ex.Message.Contains("no such table"))
                {
                    // 表不存在，但 EnsureCreated 已经处理了
                }
                else
                {
                    MessageBox.Show(ex.Message);
                    throw;
                }
            }
        }
        private void UpdateAuthState()
        {
            var loginstate = _authnAndAuthzService.GetLoginState();
            CurRole = loginstate.Role;
            LoginStateStr = $"{loginstate.UserName}";
            IsActive = loginstate.IsAcitve;
        }
        private void Run(CancellationToken token)
        {
            System.Threading.Thread.Sleep(1000);
            bool startButton = false, resetButton = false, eMGButton = false, plc2530 = false, plc2520 = false, pauseButton = false, vehicielReady = false;
            bool Exo5 = true, Exo13 = true;

            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                try
                {
                    if (!pLC.Connected)
                    {
                        System.Threading.Thread.Sleep(200);
                        continue;
                    }
                    /*
                     * X3 X4 | 启动按钮
                     * M3001 | 复位按钮
                     *  X3 X4 | 急停按钮
                     * M3003 | 
                     * M3004 | 暂停[常闭]
                     * M3005 | 载具已到位
                     */

                    var x0 = pLC.ReadXCoils(0, 5);
                    if (x0 != null)
                    {
                        if (startButton != x0[0])
                        {
                            if (x0[0])
                            {
                                logger.Info("启动按钮按下");
                            }
                            else
                            {
                                logger.Info("启动按钮松开");
                            }
                            startButton = x0[0];
                            aggregator.SendMessage($"StartButton;{startButton}", "GlobalFlag");
                        }
                        if (resetButton != x0[1])
                        {
                            if (x0[1])
                            {
                                logger.Info("复位按钮按下");
                            }
                            else
                            {
                                logger.Info("复位按钮松开");
                            }
                            resetButton = x0[1];
                            aggregator.SendMessage($"ResetButton;{resetButton}", "GlobalFlag");
                        }
                        if (pauseButton != !x0[2])
                        {
                            if (!x0[2])
                            {
                                logger.Info("停止按钮按下");
                            }
                            else
                            {
                                logger.Info("停止按钮松开");
                            }
                            pauseButton = !x0[2];
                            aggregator.SendMessage($"PauseButton;{pauseButton}", "GlobalFlag");
                        }
                    }

                    var MP = pLC.ReadMCoils(2500, 96);
                    if (MP != null)
                    {
                        if (eMGButton != MP[26])
                        {
                            if (MP[26])
                            {
                                logger.Info("急停按钮按下");
                            }
                            else
                            {
                                logger.Info("急停按钮松开");
                            }
                            eMGButton = MP[26];
                            aggregator.SendMessage($"EMGButton;{eMGButton}", "GlobalFlag");
                        }
                    }
                }
                catch (Exception ex)
                {
                    //PLC重连
                    if (ex is SocketException || ex is InvalidOperationException)
                    {
                        pLC.Close();
                        bool r = pLC.Connect(PlcIp);
                        logger.Error($"PLC重连{(r ? "成功" : "失败")}");
                    }
                }
                System.Threading.Thread.Sleep(200);
            }
        }
        #endregion
    }
}