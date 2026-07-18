using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Service;
using Microsoft.Extensions.Logging;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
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
         private readonly IAuthnAndAuthzService _authnAndAuthzService;
        int handIndex = 0;
        private Logger logger = LogManager.GetLogger("logmodel1");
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

        #endregion
        #region 方法绑定
        private DelegateCommand _SelectionChangedCommand;
        public DelegateCommand SelectionChangedCommand => _SelectionChangedCommand ??= new DelegateCommand(() =>
        {
            handIndex = (int)CurHand;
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
            LoadParamFromDB(0);
            LoadGlobalParams();
        }
        #endregion
        #region 构造函数
        public SettingPageViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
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
                    PreDelay= Convert.ToDouble(_mParam.Value);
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
                    UltrasoundPreDelay= Convert.ToDouble(_mParam.Value);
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
    }
}
