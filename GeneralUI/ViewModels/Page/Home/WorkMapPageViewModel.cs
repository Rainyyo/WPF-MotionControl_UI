using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Helpers;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model.Display;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Data;
using System.Windows.Forms;
using IPLCService = GeneralUI.Service.IPLCService;

namespace GeneralUI.ViewModels.Page.Home
{
    public class WorkMapPageViewModel:NavigationViewModel
    {
        #region 变量
        private MDbContext mdb;
        private readonly IPLCService pLC;
        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        bool isCameraCalibDialogShow = false;
        private readonly IDialogService _dialogService;
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private System.Timers.Timer aTimer;
        private bool isBusy1 = false;
        private bool[] lampStateArr = new bool[6];
        private List<PLCAlarmCoil> pLCAlarmCoilList = new List<PLCAlarmCoil>();
        private bool[] pLCAlarmArr = new bool[0];
#endregion
        #region 属性
        private double cycleTime;
        public double CycleTime
        {
            get { return cycleTime; }
            set { SetProperty(ref cycleTime, value); }
        }
        private string banci;
        public string Banci
        {
            get { return banci; }
            set { SetProperty(ref banci, value); }
        }
        private CompositeCollection compositeData = new CompositeCollection();
        public CompositeCollection CompositeData
        {
            get { return compositeData; }
            set { SetProperty(ref compositeData, value); }
        }
        private ObservableCollection<WeldPointDisp> weldPointDispList = new ObservableCollection<WeldPointDisp>();
        private ObservableCollection<WeldPathDisp> weldPathDispList = new ObservableCollection<WeldPathDisp>();
        private double drawWidth;
        public double DrawWidth
        {
            get { return drawWidth; }
            set { SetProperty(ref drawWidth, value); }
        }
        private double drawHeight;
        public double DrawHeight
        {
            get { return drawHeight; }
            set { SetProperty(ref drawHeight, value); }
        }
        private bool permissionEditParameter = true;
        public bool PermissionEditParameter
        {
            get { return permissionEditParameter; }
            set { SetProperty(ref permissionEditParameter, value); }
        }
        private string curOnDuration = string.Empty;
        public string CurOnDuration
        {
            get { return curOnDuration; }
            set { SetProperty(ref curOnDuration, value); }
        }
        private string curRunDuration = string.Empty;
        public string CurRunDuration
        {
            get { return curRunDuration; }
            set { SetProperty(ref curRunDuration, value); }
        }
        private string curFailureDuration = string.Empty;
        public string CurFailureDuration
        {
            get { return curFailureDuration; }
            set { SetProperty(ref curFailureDuration, value); }
        }
        private string totalOnDuration = string.Empty;
        public string TotalOnDuration
        {
            get { return totalOnDuration; }
            set { SetProperty(ref totalOnDuration, value); }
        }
        private string totalRunDuration = string.Empty;
        public string TotalRunDuration
        {
            get { return totalRunDuration; }
            set { SetProperty(ref totalRunDuration, value); }
        }
        private string totalFailureDuration = string.Empty;
        public string TotalFailureDuration
        {
            get { return totalFailureDuration; }
            set { SetProperty(ref totalFailureDuration, value); }
        }
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private string turnOnMoment;
        public string TurnOnMoment
        {
            get { return turnOnMoment; }
            set { SetProperty(ref turnOnMoment, value); }
        }
        private string turnOffMoment;
        public string TurnOffMoment
        {
            get { return turnOffMoment; }
            set { SetProperty(ref turnOffMoment, value); }
        }
        private DataPanelStatisticsDisp leftDataPanelStatistics = new DataPanelStatisticsDisp();
        public DataPanelStatisticsDisp LeftDataPanelStatistics
        {
            get { return leftDataPanelStatistics; }
            set { SetProperty(ref leftDataPanelStatistics, value); }
        }
        private DataPanelStatisticsDisp rightDataPanelStatistics = new DataPanelStatisticsDisp();
        public DataPanelStatisticsDisp RightDataPanelStatistics
        {
            get { return rightDataPanelStatistics; }
            set { SetProperty(ref rightDataPanelStatistics, value); }
        }
        private Role curRole;
        public Role CurRole
        {
            get { return curRole; }
            set { SetProperty(ref curRole, value); }
        }
        #endregion
        #region 命令
        private DelegateCommand<object> pcsButtonCommand;
        public DelegateCommand<object> PcsButtonCommand =>
            pcsButtonCommand ?? (pcsButtonCommand = new DelegateCommand<object>(ExecutePcsButtonCommand));
        private DelegateCommand testButtonCommand;
        public DelegateCommand TestButtonCommand =>
            testButtonCommand ?? (testButtonCommand = new DelegateCommand(ExecuteTestButtonCommand));

        void ExecuteTestButtonCommand()
        {
           
        }
        void ExecutePcsButtonCommand(object obj)
        {
            var loginstate = _authnAndAuthzService.GetLoginState();
            if (loginstate.IsAcitve && loginstate.Role >= Role.Engineer)
            {
                if (!isCameraCalibDialogShow)
                {
                    isCameraCalibDialogShow = true;
                    DialogParameters param = new DialogParameters();
                    param.Add("PointId", int.Parse(obj.ToString()));
                    dialogService.Show("CameraVisionDialog", param, arg =>
                    {
                        isCameraCalibDialogShow = false;
                    });
                }
            }
        }
        #endregion
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            //aTimer.Stop();
            //aTimer.Dispose();
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            using var mainDb = containerProvider.Resolve<MainDbContext>();
            var _param=mainDb.GlobalParams.FirstOrDefault(p => p.Name == "BorderWidth");
            if (_param != null)
            {
                DrawWidth =double.Parse( _param.Value);
            }
             _param = mainDb.GlobalParams.FirstOrDefault(p => p.Name == "BorderHeight");
            if (_param != null)
            {
                DrawHeight = double.Parse(_param.Value);
            }
            UpdateDispMap();
        }
        #endregion
        #region 构造函数       
        public WorkMapPageViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            IsBusy = false;
            mdb = containerProvider.Resolve<MDbContext>();
            pLC = containerProvider.Resolve<IPLCService>("PLC");
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
          
            SetTimer();
            CompositeData.Add(new CollectionContainer() { Collection = weldPointDispList });
            CompositeData.Add(new CollectionContainer() { Collection = weldPathDispList });
            _dialogService = containerProvider.Resolve<IDialogService>();
            aggregator.ResgiterMessage(arg => {
                try
                {
                    if (arg.Message != null)
                    {
                        string[] strs = arg.Message.Split(';');
                        switch (strs[0])
                        {
                            case "ChangePartNum":
                                mdb = containerProvider.Resolve<MDbContext>();
                                UpdateDispMap();
                                break;
                            case "UpdateDispMap":
                                UpdateDispMap();
                                break;
                            case "Reset":
                                {
                                    foreach (var item in weldPointDispList)
                                    {
                                        item.Select = false;
                                    }
                                }
                                break;
                            case "Select":
                                {
                                    if (int.TryParse(strs[1], out var id))
                                    {
                                        var vp = weldPointDispList.FirstOrDefault(p => p.Id == id);
                                        if (vp != null) { vp.Select = true; }
                                    }
                                }
                                break;                         
                            default:
                                break;
                        }
                    }

                }
                catch { }

            }, "Run");
            aggregator.ResgiterMessage(arg => {
                var strs = arg.Message!.Split(new char[] { ';' });
                switch (strs[0])
                {
                    case "EnableEditParameter":
                        PermissionEditParameter = true;
                        break;
                    case "DisableEditParameter":
                        PermissionEditParameter = false;
                        break;
                    default:
                        break;
                }
            }, "Permissions");
            aggregator.ResgiterMessageUI(arg => {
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
        }
        #endregion
        #region 功能函数
        private void SetTimer()
        {
            //// 创建一个每两秒触发一次事件的计时器
            //aTimer = new System.Timers.Timer(1000);
            //// 钩住计时器的 Elapsed 事件
            //aTimer.Elapsed += OnTimedEvent;
            //aTimer.AutoReset = true;
            //aTimer.Enabled = true;
        }
       
        
    
        void UpdateDispMap()
        {
            weldPointDispList.Clear();
            weldPathDispList.Clear();
            try
            {
                
                var points = mdb.XYZPoints.Where(p => p.Hand == 0).OrderBy(p => p.PcsOrderWork);
                if (points.Any())
                {
                    int _index = 0; double x1 = 0, y1 = 0;
                    points.ToList().ForEach(p =>
                    {
                        if (_index > 0)
                        {
                            weldPathDispList.Add(new WeldPathDisp
                            {
                                Left = 0,
                                Bottom = 0,
                                X1 = x1,
                                Y1 = y1,
                                X2 = p.X - 20,
                                Y2 = DrawHeight - (p.Y - 60),
                                Stroke = "#191970"
                            });
                        }
                        x1 = p.X - 20;
                        y1 = DrawHeight - (p.Y - 60);
                        _index++;

                        weldPointDispList.Add(new WeldPointDisp
                        {
                            Id = p.Id,
                            Width = 40,
                            Height = 40,
                            Left = (p.X - 40),
                            Bottom = DrawHeight + (p.Y - 40) * -1,
                            Name = p.Name,
                            Select = false
                        });

                    });

                }
                points = mdb.XYZPoints.Where(p => p.Hand == 1).OrderBy(p => p.PcsOrderWork);
                if (points.Any())
                {
                    int _index = 0; double x1 = 0, y1 = 0;
                    points.ToList().ForEach(p =>
                    {
                        weldPointDispList.Add(new WeldPointDisp
                        {
                            Id = p.Id,
                            Width = 40,
                            Height = 40,
                            Left = (p.X - 40),
                            Bottom = DrawHeight + (p.Y - 40) * -1,
                            Name = p.Name,
                            Select = false
                        });

                        if (_index > 0)
                        {
                            weldPathDispList.Add(new WeldPathDisp
                            {
                                Left = 0,
                                Bottom = 0,
                                X1 = x1,
                                Y1 = y1,
                                X2 = p.X - 20,
                                Y2 = DrawHeight - (p.Y - 60),
                                Stroke = "#8B0000"
                            });
                        }
                        x1 = p.X - 20;
                        y1 = DrawHeight - (p.Y - 60);
                        _index++;
                    });
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
            }
        }
       
        private void UpdateAuthState()
        {
            var loginstate = _authnAndAuthzService.GetLoginState();
            CurRole = loginstate.Role;
        }
        #endregion
       
    }
    public class PLCAlarmCoil
    {
        public string Address { get; set; }
        public string Content { get; set; }
    }
}
