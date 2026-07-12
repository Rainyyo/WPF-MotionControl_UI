
using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralUI.Model;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using MessageBox = HandyControl.Controls.MessageBox;
using Timer = System.Timers.Timer;

namespace GeneralUI.ViewModels.Page
{
    public class AxisJogPageViewModel : NavigationViewModel
    {
        private Logger logger = LogManager.GetLogger("logmodel1");
        private readonly IAxisCardService axisCardService;
        private int handIndex = 0;
        private AxisParm axisX, axisY;
        private Timer aTimer;
        private bool isJogButtonPressing = false, isPrtMoving = false;
        private CancellationTokenSource source0, source1;
        private DateTime lastJogClickDt = DateTime.Now;
        private HandEnum _previousHand; // 记录切换前的值
        #region 属性
        private HandEnum curHand;
        public HandEnum CurHand
        {
            get { return curHand; }
            set { SetProperty(ref curHand, value); }
        }
        private ObservableCollection<AxisStatusDisp> axisStatusDisps;
        public ObservableCollection<AxisStatusDisp> AxisStatusDisps
        {
            get { return axisStatusDisps; }
            set { SetProperty(ref axisStatusDisps, value); }
        }
        private double jogDist = 0.1;
        public double JogDist
        {
            get { return jogDist; }
            set { SetProperty(ref jogDist, value); }
        }

        private double jogSpeed = 50;
        public double JogSpeed
        {
            get { return jogSpeed; }
            set { SetProperty(ref jogSpeed, value); }
        }
        private double testPoint_X;
        public double TestPoint_X
        {
            get { return testPoint_X; }
            set { SetProperty(ref testPoint_X, value); }
        }
        private double testPoint_Y;
        public double TestPoint_Y
        {
            get { return testPoint_Y; }
            set { SetProperty(ref testPoint_Y, value); }
        }
        private double testPoint_Z;
        public double TestPoint_Z
        {
            get { return testPoint_Z; }
            set { SetProperty(ref testPoint_Z, value); }
        }
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private double auxiliaryPosEnc;
        public double AuxiliaryPosEnc
        {
            get { return auxiliaryPosEnc; }
            set { SetProperty(ref auxiliaryPosEnc, value); }
        }
        private double powerValue;
        public double PowerValue
        {
            get { return powerValue; }
            set { SetProperty(ref powerValue, value); }
        }
        private ObservableCollection<AxisNormalPointDisp> normalPointList1;
        public ObservableCollection<AxisNormalPointDisp> NormalPointList1
        {
            get { return normalPointList1; }
            set { SetProperty(ref normalPointList1, value); }
        }
        #endregion
        #region 绑定方法
        private DelegateCommand _SelectionChangedCommand;
        public DelegateCommand SelectionChangedCommand => _SelectionChangedCommand ??= new DelegateCommand(() =>
        {


            switch ((int)CurHand)
            {
                case 0:
                    {
                        //ultrasonicService = containerProvider.Resolve<IUltrasonicService>("leftUltrasonic");
                        axisX = axisCardService.A1;
                        axisY = axisCardService.A2;
                        logger = LogManager.GetLogger("logmodel1");
                    }
                    break;
                case 1:
                    {
                        //ultrasonicService = containerProvider.Resolve<IUltrasonicService>("rightUltrasonic");
                        axisX = axisCardService.A5;
                        axisY = axisCardService.A6;
                        logger = LogManager.GetLogger("logmodel2");
                    }
                    break;
                default:
                    break;
            }
            IsBusy = false;

            MessageBox.Show($"已切换为{CurHand.GetEnumDescription()}", "关闭", MessageBoxButton.OK, MessageBoxImage.Information);

        });
        private DelegateCommand<object> _ServoOnCommand;
        public DelegateCommand<object> ServoOnCommand => _ServoOnCommand ??= new DelegateCommand<object>((param) =>
        {
            switch (param.ToString())
            {
                case "0":
                    {
                        if (AxisStatusDisps[0].ServoOnState)
                        {
                            GTSCard.ServoOff(axisX);
                        }
                        else
                        {
                            GTSCard.ServoOn(axisX);
                            GTSCard.AxisPosSet(axisX, GTSCard.GetEnc(axisX));
                        }
                    }
                    break;
                case "1":
                    {
                        if (AxisStatusDisps[1].ServoOnState)
                        {
                            GTSCard.ServoOff(axisY);
                        }
                        else
                        {
                            GTSCard.ServoOn(axisY);
                            GTSCard.AxisPosSet(axisY, GTSCard.GetEnc(axisY));
                        }
                    }
                    break;
                default:
                    break;
            }

        });
        private DelegateCommand<object> _ClearAlarmCommand;
        public DelegateCommand<object> ClearAlarmCommand => _ClearAlarmCommand ??= new DelegateCommand<object>(async (param) =>
        {
            IsBusy = true;
            await Task.Run(() =>
            {
                switch (param.ToString())
                {
                    case "0":
                        GTSCard.ClearAlm(axisX);
                        break;
                    case "1":
                        GTSCard.ClearAlm(axisY);
                        break;
                    default:
                        break;
                }
            });
            IsBusy = false;

        });
        private DelegateCommand<object> jog_MouseDownCommand;
        public DelegateCommand<object> Jog_MouseDownCommand => jog_MouseDownCommand ??= new DelegateCommand<object>((param) =>
        {
            bool ismoving = false;
            foreach (var disp in AxisStatusDisps)
            {
                if (disp.MoveState)
                {
                    stopAllAxis();
                    ismoving = true;
                    break;
                }
            }
            if (ismoving || (DateTime.Now - lastJogClickDt).TotalSeconds < 0.2)
            {
                return;
            }
            int index = int.Parse(param.ToString());
            int _index = (index - 1) / 2;
            int dir = index % 2 != 0 ? 1 : 0;
            isJogButtonPressing = true;
            if (!isPrtMoving && !IsBusy)
            {
                IsBusy = true;
                isPrtMoving = true;
                AxisParm _axis;
                double _speed;
                switch (_index)
                {
                    case 0:
                        _axis = axisX;
                        _speed = JogSpeed;
                        break;
                    case 1:
                        _axis = axisY;
                        _speed = JogSpeed;
                        break;
                    default:
                        _axis = axisX;
                        _speed = JogSpeed;
                        break;
                }
                var curPos = GTSCard.GetPos(_axis);
                double _tarPos = 0;
                if (dir == 1)
                {
                    _tarPos = curPos + JogDist;
                }
                else
                {
                    _tarPos = curPos - JogDist;
                }
                source1 = new CancellationTokenSource();
                CancellationToken token = source1.Token;
                Task.Run(() => GoAction(token, _axis, _tarPos, _speed), token).ContinueWith(arg =>
                {

                    isPrtMoving = false;
                    if (isJogButtonPressing)
                    {
                        GTSCard.AxisJog(_axis, (ushort)dir, _speed);
                    }
                    else
                    {
                        IsBusy = false;
                    }
                });
            }

        });
        private DelegateCommand<object> jog_MouseUpCommand;
        public DelegateCommand<object> Jog_MouseUpCommand => jog_MouseUpCommand ??= new DelegateCommand<object>((param) =>
        {
            isJogButtonPressing = false;
            if (!isPrtMoving)
            {
                GTSCard.AxisStop(axisX, 0);
                GTSCard.AxisStop(axisY, 0);
                source1?.Cancel();
                IsBusy = false;
            }
        });
        private DelegateCommand<object> testPointCommand;
        public DelegateCommand<object> TestPointCommand => testPointCommand ??= new DelegateCommand<object>(async (param) =>
        {
            switch (param.ToString())
            {
                case "Get":
                    if (MessageBox.Show("确认示教当前位置到\"测试点\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        TestPoint_X = Math.Round(GTSCard.GetEnc(axisX), 3);
                        TestPoint_Y = Math.Round(GTSCard.GetEnc(axisY), 3);
                    }
                    break;
                case "Jump":
                    if (MessageBox.Show("确认Jump运动到\"测试点\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        IsBusy = true;
                        GTSCard.ServoOn(axisX);//X
                        GTSCard.ServoOn(axisY);//Y
                        GTSCard.AxisPosSet(axisX, GTSCard.GetEnc(axisX));
                        GTSCard.AxisPosSet(axisY, GTSCard.GetEnc(axisY));
                        source1 = new CancellationTokenSource();
                        CancellationToken token = source1.Token;
                        if (true)
                        {
                            await Task.Run(() => JumpAction(token, TestPoint_X, TestPoint_Y, axisX, axisY, 9, 15), token).ContinueWith(t => { IsBusy = false; });
                        }
                        else
                        {
                            MessageBox.Show("PLC未连接，无法复位气缸！", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                    }
                    break;
                default:
                    // TODO: 默认处理
                    break;
            }

        });
        private DelegateCommand _StopAllCommand;
        public DelegateCommand StopAllCommand => _StopAllCommand ??= new DelegateCommand(() =>
        {
            aTimer.Enabled = false;
            isJogButtonPressing = false;
            GTSCard.AxisStop(axisX, 0);
            GTSCard.AxisStop(axisY, 0);
            source0?.Cancel();
            source1?.Cancel();
            lastJogClickDt = DateTime.Now;            
            axisX = axisCardService.A1;
            axisY = axisCardService.A2;
            logger = LogManager.GetLogger("logmodel1");
            aTimer.Enabled = true;
        });
        #endregion
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入
            lastJogClickDt = DateTime.Now;
            CurHand = 0;
            axisX = axisCardService.A1;
            axisY = axisCardService.A2;
            logger = LogManager.GetLogger("logmodel1");
            aTimer.Enabled = true;
        }
        #endregion
        #region 构造函数
        public AxisJogPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
            AxisStatusDisps = new ObservableCollection<AxisStatusDisp>();
            NormalPointList1 = new ObservableCollection<AxisNormalPointDisp>();
            for (int i = 0; i < 2; i++)
            {
                AxisStatusDisps.Add(new AxisStatusDisp());
            }
            SetTimer();
        }
        #endregion
        #region 方法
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
            try
            {
                //X轴
                AxisStatus astatus = GTSCard.GetAxisStatus(axisX);
                AxisStatusDisps[0].AlmState = astatus.FlagAlm;
                AxisStatusDisps[0].HomeState = astatus.FlagHome;
                AxisStatusDisps[0].PosLimitState = astatus.FlagPosLimit;
                AxisStatusDisps[0].NeglimitState = astatus.FlagNeglimit;
                AxisStatusDisps[0].ServoOnState = astatus.FlagServoOn;
                AxisStatusDisps[0].MoveState = !astatus.FlagMoveEnd;
                AxisStatusDisps[0].PosPrf = Math.Round(astatus.PrfPos, 3);
                AxisStatusDisps[0].PosEnc = Math.Round(astatus.EncPos, 3);
                //Y轴
                astatus = GTSCard.GetAxisStatus(axisY);
                AxisStatusDisps[1].AlmState = astatus.FlagAlm;
                AxisStatusDisps[1].HomeState = astatus.FlagHome;
                AxisStatusDisps[1].PosLimitState = astatus.FlagPosLimit;
                AxisStatusDisps[1].NeglimitState = astatus.FlagNeglimit;
                AxisStatusDisps[1].ServoOnState = astatus.FlagServoOn;
                AxisStatusDisps[1].MoveState = !astatus.FlagMoveEnd;
                AxisStatusDisps[1].PosPrf = Math.Round(astatus.PrfPos, 3);
                AxisStatusDisps[1].PosEnc = Math.Round(astatus.EncPos, 3);
            }
            catch (Exception ex)
            {
            }
        }
        private void stopAllAxis()
        {
            GTSCard.AxisStop(axisX, 0);
            GTSCard.AxisStop(axisY, 0);
            if (source1 != null)
            {
                source1.Cancel();
            }
            IsBusy = false;
            isJogButtonPressing = false;
            isPrtMoving = false;
            lastJogClickDt = DateTime.Now;
        }
        private void GoAction(CancellationToken token, AxisParm axisN, double tartgetN, double speed)
        {
            try
            {
                int stepnum = 0;
                Stopwatch sw = Stopwatch.StartNew();
                while (true)
                {
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                    switch (stepnum)
                    {
                        case 0:
                            {
                                GTSCard.AxisPosMove(ref axisN, tartgetN, speed);
                                stepnum = 1;
                            }
                            break;
                        case 1:
                            if (GTSCard.AxisPosMoveCheckDone(axisN))
                            {
                                stepnum = 2;
                            }
                            break;
                        case 2:
                            if (sw.Elapsed.TotalSeconds > 0.5)
                            {
                                sw.Stop();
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
                Debug.WriteLine(ex.Message);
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
                            if (!GTSCard.GetDi(axisX.CardNo, 0) && handIndex == 0 || !GTSCard.GetDi(axisX.CardNo, 4) && handIndex == 1)
                            {
                                if (handIndex == 0)//复位气缸
                                {
                                    //pLCService.WriteMCoil(2103, true);
                                    //pLCService.WriteMCoil(2102, false);
                                }
                                else
                                {
                                    //pLCService.WriteMCoil(2101, true);
                                    //pLCService.WriteMCoil(2100, false);
                                }
                            }
                            stepnum = 1;
                            break;
                        case 1:
                            if (!GTSCard.GetDi(axisX.CardNo, 1) && handIndex == 0 || !GTSCard.GetDi(axisX.CardNo, 5) && handIndex == 1)
                            {
                                stepnum = 2;
                            }
                            break;
                        case 2:
                            {
                                GTSCard.AxisPosMove(ref axisX, tartgetX, JogSpeed);
                                GTSCard.AxisPosMove(ref axisY, tartgetY, JogSpeed);
                                stepnum = 3;
                            }
                            break;
                        case 3:
                            if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                            {
                                //if (handIndex == 0)//置位
                                //{
                                //    pLCService.WriteMCoil(2102, true);
                                //    pLCService.WriteMCoil(2103, false);
                                //}
                                //else
                                //{
                                //    pLCService.WriteMCoil(2100, true);
                                //    pLCService.WriteMCoil(2101, false);
                                //}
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
        #endregion

    }
}
