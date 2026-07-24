using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.WPF;
using GeneralUI.Service;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using IPLCService = GeneralUI.Service.IPLCService;

namespace GeneralUI.ViewModels.Page.ParamPage
{
    public class IOPageViewModel : NavigationViewModel
    {
        #region 变量
        private static readonly Logger logger = LogManager.GetLogger("logmodel1");
        private System.Timers.Timer aTimer;
        private readonly IAxisCardService axisCardService;
        private readonly IPLCService pLCService;
        #endregion
        #region 属性
        private ObservableCollection<bool> eXI;
        public ObservableCollection<bool> EXI
        {
            get { return eXI; }
            set { SetProperty(ref eXI, value); }
        }
        private ObservableCollection<bool> eXO;
        public ObservableCollection<bool> EXO
        {
            get { return eXO; }
            set { SetProperty(ref eXO, value); }
        }
        private string onoffButtonContext;
        public string OnoffButtonContext
        {
            get { return onoffButtonContext; }
            set { SetProperty(ref onoffButtonContext, value); }
        }
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private bool isAutoReset;
        public bool IsAutoReset
        {
            get { return isAutoReset; }
            set { SetProperty(ref isAutoReset, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand<object> iOOutCommand;
        public DelegateCommand<object> IOOutCommand =>
            iOOutCommand ?? (iOOutCommand = new DelegateCommand<object>(ExecuteIOOutCommand));
        private DelegateCommand leftGrabTriggerCommand;
        public DelegateCommand LeftGrabTriggerCommand =>
            leftGrabTriggerCommand ?? (leftGrabTriggerCommand = new DelegateCommand(ExecuteLeftGrabTriggerCommand));
        private DelegateCommand rightGrabTriggerCommand;
        public DelegateCommand RightGrabTriggerCommand =>
            rightGrabTriggerCommand ?? (rightGrabTriggerCommand = new DelegateCommand(ExecuteRightGrabTriggerCommand));
        private DelegateCommand<object> presetCommand;
        public DelegateCommand<object> PresetCommand =>
            presetCommand ?? (presetCommand = new DelegateCommand<object>(ExecutePresetCommand));
        async void ExecutePresetCommand(object obj)
        {
            await Task.Run(() =>
            {
                switch (obj.ToString())
                {
                    // 左配方
                    //J3- 19,33,32
                    //EXO 7,2,1
                    case "L1":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 7, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 2, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 1, 0);
                        break;
                    case "L2":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 7, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 2, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 1, 1);
                        break;
                    case "L3":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 7, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 2, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 1, 0);
                        break;
                    case "L4":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 7, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 2, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 1, 1);
                        break;
                    case "L5":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 7, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 2, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 1, 0);
                        break;
                    case "L6":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 7, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 2, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 1, 1);
                        break;
                    case "L7":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 7, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 2, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 1, 0);
                        break;

                    // 右配方
                    //J3- 19,33,32
                    //EXO 15,10,9
                    case "R1":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 15, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 10, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 9, 0);
                        break;
                    case "R2":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 15, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 10, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 9, 1);
                        break;
                    case "R3":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 15, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 10, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 9, 0);
                        break;
                    case "R4":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 15, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 10, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 9, 1);
                        break;
                    case "R5":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 15, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 10, 1);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 9, 0);
                        break;
                    case "R6":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 15, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 10, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 9, 1);
                        break;
                    case "R7":
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 15, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 10, 0);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, 9, 0);
                        break;
                }
            });
        }
        void ExecuteRightGrabTriggerCommand()
        {
            if (axisCardService.Connected)
            {
                GTSCard.ComparePulseTrigger(0, 2);
            }
        }
        void ExecuteLeftGrabTriggerCommand()
        {
            if (axisCardService.Connected)
            {
                GTSCard.ComparePulseTrigger(0, 1);
            }
        }
        async void ExecuteIOOutCommand(object obj)
        {
            //////25true 27fasle 上
            //////25false 27true 下
            IsBusy = true;

            await Task.Run(() =>
            {
                int i = int.Parse(obj.ToString());
                if (i == 6 || i == 7 || i == 14 || i == 15)
                {
                    switch (i)
                    {
                        //左大气缸
                        case 6://置位
                            if (pLCService.Connected)
                            {
                                pLCService.WriteMCoil(2102, true);
                                pLCService.WriteMCoil(2103, false);
                            }
                            break;
                        case 7://复位
                            if (pLCService.Connected)
                            {
                                pLCService.WriteMCoil(2103, true);
                                pLCService.WriteMCoil(2102, false);
                            }
                            break;
                        //右大气缸
                        case 14://置位
                            if (pLCService.Connected)
                            {
                                pLCService.WriteMCoil(2100, true);
                                pLCService.WriteMCoil(2101, false);
                            }
                            break;
                        case 15://复位
                            if (pLCService.Connected)
                            {
                                pLCService.WriteMCoil(2101, true);
                                pLCService.WriteMCoil(2100, false);
                            }
                            break;
                        default:
                            break;
                    }
                }
                if (i == 5 || i == 13)//焊头吹气
                {
                    GTSCard.SetDo((short)axisCardService.A1.CardNo, (short)i, (short)(EXO[i] ? 1 : 0));
                }
                else
                {
                    GTSCard.SetDo((short)axisCardService.A1.CardNo, (short)i, (short)(EXO[i] ? 1 : 0));
                    if (IsAutoReset && (i == 3 || i == 11))
                    {
                        System.Threading.Thread.Sleep(1000);
                        GTSCard.SetDo((short)axisCardService.A1.CardNo, (short)i, (short)(1));
                    }
                }
                System.Threading.Thread.Sleep(100);
            });

            IsBusy = false;
        }
        #endregion
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            aTimer.Enabled = false;
        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入
            IsAutoReset = true;
            aTimer.Enabled = true;
        }
        #endregion
        #region 构造函数
        public IOPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            pLCService = _containerProvider.Resolve<IPLCService>("PLC");
            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
            EXI = new ObservableCollection<bool>();
            for (int i = 0; i < 16; i++)
            {
                EXI.Add(false);
            }
            EXO = new ObservableCollection<bool>();
            for (int i = 0; i < 16; i++)
            {
                EXO.Add(false);
            }
            SetTimer();
        }
        #endregion
        #region 功能函数
        private void SetTimer()
        {
            // 创建一个每两秒触发一次事件的计时器
            aTimer = new System.Timers.Timer(500);
            // 钩住计时器的 Elapsed 事件
            aTimer.Elapsed += OnTimedEvent;
            aTimer.AutoReset = true;
        }

        private void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            //IO
            var diport = GTSCard.GetDiPort1((short)axisCardService.A1.CardNo);
            for (int i = 0; i < 8; i++)
            {
                EXI[i] = (diport & (1 << i)) != 0;
            }
            var diport1 = GTSCard.GetDiPort1((short)axisCardService.A1.CardNo);
            for (int i = 8; i < 16; i++)
            {
                EXI[i] = (diport1 & (1 << i)) == 0;
            }
            var doport = GTSCard.GetDoPort1((short)axisCardService.A1.CardNo);
            for (int i = 0; i < 16; i++)
            {
                EXO[i] = (doport & (1 << i)) == 0;
            }
        }
        #endregion
    }
}
