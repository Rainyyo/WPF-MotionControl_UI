using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.Vision.ViewModels.Barcodes;
using GeneralMotionControlProject.WPF;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using HalconDotNet;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewROI;
using IPLCService = GeneralUI.Service.IPLCService;

namespace GeneralUI.ViewModels.Page.CameraPage
{
    public class BarcodePageViewModel : NavigationViewModel
    {
        #region 变量
        private readonly IHIKCameraService leftCamera;
        private readonly IHIKCameraService rightCamera;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private CancellationTokenSource source1;
        private readonly IAxisCardService gTSCard;
        private readonly IDrawROI drawROI;
        double mxYJogSpeed = 0;
        private bool isClosing = false;
        private readonly IPLCService pLCService;
        #endregion
        #region 属性
        private HImage cameraImage0;
        public HImage CameraImage0
        {
            get { return cameraImage0; }
            set { SetProperty(ref cameraImage0, value); }
        }
        private bool cameraRepaint0;
        public bool CameraRepaint0
        {
            get { return cameraRepaint0; }
            set { SetProperty(ref cameraRepaint0, value); }
        }
        private ObservableCollection<ROI> cameraROIList0 = new ObservableCollection<ROI>();
        public ObservableCollection<ROI> CameraROIList0
        {
            get { return cameraROIList0; }
            set { SetProperty(ref cameraROIList0, value); }
        }
        private HObject cameraAppendHObject0;
        public HObject CameraAppendHObject0
        {
            get { return cameraAppendHObject0; }
            set { SetProperty(ref cameraAppendHObject0, value); }
        }
        private HMsgEntry cameraAppendHMessage0;
        public HMsgEntry CameraAppendHMessage0
        {
            get { return cameraAppendHMessage0; }
            set { SetProperty(ref cameraAppendHMessage0, value); }
        }
        private Tuple<string, object> cameraGCStyle0;
        public Tuple<string, object> CameraGCStyle0
        {
            get { return cameraGCStyle0; }
            set { SetProperty(ref cameraGCStyle0, value); }
        }
        private ObservableCollection<BarcodePointDisp> pointList1 = new ObservableCollection<BarcodePointDisp>();
        public ObservableCollection<BarcodePointDisp> PointList1
        {
            get { return pointList1; }
            set { SetProperty(ref pointList1, value); }
        }
        private BarcodePointDisp pointList1SelectedItem;
        public BarcodePointDisp PointList1SelectedItem
        {
            get { return pointList1SelectedItem; }
            set { SetProperty(ref pointList1SelectedItem, value); }
        }
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        #endregion
        #region 方法
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand scanBarcodeCommand;
        public DelegateCommand ScanBarcodeCommand =>
            scanBarcodeCommand ?? (scanBarcodeCommand = new DelegateCommand(ExecuteScanBarcodeCommand));
        private DelegateCommand grabImageCommand;
        public DelegateCommand GrabImageCommand =>
            grabImageCommand ?? (grabImageCommand = new DelegateCommand(ExecuteGrabImageCommand));
        private DelegateCommand<object> liveGrabCommand;
        public DelegateCommand<object> LiveGrabCommand =>
            liveGrabCommand ?? (liveGrabCommand = new DelegateCommand<object>(ExecuteLiveGrabCommand));
        private DelegateCommand<object> pointList1RowEditEndingCommand;
        public DelegateCommand<object> PointList1RowEditEndingCommand =>
            pointList1RowEditEndingCommand ?? (pointList1RowEditEndingCommand = new DelegateCommand<object>(ExecutePointList1RowEditEndingCommand));
        private DelegateCommand<object> pointList1JumpPosCommand;
        public DelegateCommand<object> PointList1JumpPosCommand =>
            pointList1JumpPosCommand ?? (pointList1JumpPosCommand = new DelegateCommand<object>(ExecutePointList1JumpPosCommand));
        private DelegateCommand<object> pointList1DeleteCommand;
        public DelegateCommand<object> PointList1DeleteCommand =>
            pointList1DeleteCommand ?? (pointList1DeleteCommand = new DelegateCommand<object>(ExecutePointList1DeleteCommand));
        private DelegateCommand pointList1AddCommand;
        public DelegateCommand PointList1AddCommand =>
            pointList1AddCommand ?? (pointList1AddCommand = new DelegateCommand(ExecutePointList1AddCommand));
        private DelegateCommand<object> pointList1TeachPosCommand;
        public DelegateCommand<object> PointList1TeachPosCommand =>
            pointList1TeachPosCommand ?? (pointList1TeachPosCommand = new DelegateCommand<object>(ExecutePointList1TeachPosCommand));
        private DelegateCommand createRec1RegionComman;
        public DelegateCommand CreateRec1RegionCommand =>
            createRec1RegionComman ?? (createRec1RegionComman = new DelegateCommand(ExecuteCreateRec1RegionCommand));

        void ExecuteCreateRec1RegionCommand()
        {
            if (CameraImage0 != null)
            {
                if (PointList1SelectedItem != null)
                {
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var point = mdb.BarcodePoints.FirstOrDefault(p => p.Id == PointList1SelectedItem.Id);
                        if (point != null)
                        {
                            if (MessageBox.Show($"确认要画识别区域吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                            {
                                try
                                {
                                    IsDrawing = true;
                                    var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE1);
                                    IsDrawing = false;
                                    if (!isClosing)
                                    {
                                        var region = roi.getRegion();

                                        CameraAppendHObject0 = null;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                        CameraAppendHObject0 = region;

                                        HOperatorSet.RegionFeatures(region, "row1", out var row1);
                                        HOperatorSet.RegionFeatures(region, "column1", out var column1);
                                        HOperatorSet.RegionFeatures(region, "row2", out var row2);
                                        HOperatorSet.RegionFeatures(region, "column2", out var column2);

                                        point.Rec1Row1 = Math.Round(row1.D, 0);
                                        point.Rec1Column1 = Math.Round(column1.D, 0);
                                        point.Rec1Row2 = Math.Round(row2.D, 0);
                                        point.Rec1Column2 = Math.Round(column2.D, 0);

                                        mdb.SaveChanges();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("请先选择点位", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("图像为空", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void ExecutePointList1TeachPosCommand(object obj)
        {
            if (obj is BarcodePointDisp barcodepoint)
            {
                if (MessageBox.Show($"确认示教吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        switch ((int)barcodepoint.Hand)
                        {
                            case 0:
                                barcodepoint.X = Math.Round(GTSCard.GetEnc(gTSCard.A1), 3);
                                barcodepoint.Y = Math.Round(GTSCard.GetEnc(gTSCard.A2), 3);
                                break;
                            case 1:
                            default:
                                barcodepoint.X = Math.Round(GTSCard.GetEnc(gTSCard.A5), 3);
                                barcodepoint.Y = Math.Round(GTSCard.GetEnc(gTSCard.A6), 3);
                                break;
                        }
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var point = mdb.BarcodePoints.FirstOrDefault(p => p.Id == barcodepoint.Id);
                        if (point != null)
                        {
                            point.X = barcodepoint.X;
                            point.Y = barcodepoint.Y;
                            point.Z = barcodepoint.Z;
                            mdb.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
        }
        void ExecutePointList1AddCommand()
        {
            DialogParameters param = new DialogParameters();
            dialogService.ShowDialog("AddBarcodePointDialog", param, arg => {
                if (arg.Result == ButtonResult.Yes)
                {
                    try
                    {
                        HandEnum Hand = arg.Parameters.GetValue<HandEnum>("Hand");
                        BarcodeEnum Kind = arg.Parameters.GetValue<BarcodeEnum>("Kind");
                        double X = arg.Parameters.GetValue<double>("X");
                        double Y = arg.Parameters.GetValue<double>("Y");
                        ProductEnum ProductIndex = arg.Parameters.GetValue<ProductEnum>("ProductIndex");
                        double ExposureTime = arg.Parameters.GetValue<double>("ExposureTime");
                        BarcodePoint barcodePoint = new BarcodePoint
                        {
                            Hand = Hand == HandEnum.Hand1 ? 0 : 1,
                            ProductIndex = (int)ProductIndex,
                            X = X,
                            Y = Y,
                            ExposureTime = ExposureTime,
                            Kind = (int)Kind,
                            Rec1Row1 = 2048 / 2 - 100,
                            Rec1Column1 = 2448 / 2 - 100,
                            Rec1Row2 = 2048 / 2 + 100,
                            Rec1Column2 = 2448 / 2 + 100
                        };
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        mdb.BarcodePoints.Add(barcodePoint);
                        mdb.SaveChanges();
                        LoadPoint();
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            });
        }
        void ExecutePointList1DeleteCommand(object obj)
        {
            if (obj is BarcodePointDisp barcodepoint)
            {
                if (MessageBox.Show("确认删除点位吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var point = mdb.BarcodePoints.FirstOrDefault(p => p.Id == barcodepoint.Id);
                        if (point != null)
                        {
                            mdb.BarcodePoints.Remove(point);
                            mdb.SaveChanges();
                        }
                        var pointdisp = PointList1.FirstOrDefault(p => p.Id == barcodepoint.Id);
                        if (pointdisp != null)
                        {
                            PointList1.Remove(pointdisp);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
        }
        async void ExecutePointList1JumpPosCommand(object obj)
        {
            if (obj is BarcodePointDisp barcodepoint)
            {
                if (MessageBox.Show("确认Jump运动吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                {
                    IsBusy = true;
                    AxisParm axisX, axisY;
                    switch ((int)barcodepoint.Hand)
                    {
                        case 0:
                            axisX = gTSCard.A1;
                            axisY = gTSCard.A2;
                            break;
                        case 1:
                        default:
                            axisX = gTSCard.A5;
                            axisY = gTSCard.A6;
                            break;
                    }
                    GTSCard.ServoOn(axisX);//X
                    GTSCard.ServoOn(axisY);//Y
                    GTSCard.AxisPosSet(axisX, GTSCard.GetEnc(axisX));
                    GTSCard.AxisPosSet(axisY, GTSCard.GetEnc(axisY));
                    source1 = new CancellationTokenSource();
                    CancellationToken token = source1.Token;
                    if (pLCService.Connected)
                    {
                        await Task.Run(() => JumpAction(token, barcodepoint.X, barcodepoint.Y, axisX, axisY, (int)barcodepoint.Hand), token).ContinueWith(t => { IsBusy = false; });
                    }
                    else
                    {
                        MessageBox.Show("PLC未连接，无法复位气缸！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        void ExecutePointList1RowEditEndingCommand(object obj)
        {
            if (obj is BarcodePointDisp barcodepoint)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var point = mdb.BarcodePoints.FirstOrDefault(p => p.Id == barcodepoint.Id);
                    if (point != null)
                    {
                        point.X = barcodepoint.X;
                        point.Y = barcodepoint.Y;
                        point.Z = barcodepoint.Z;
                        point.UseLight1 = barcodepoint.UseLight1;
                        point.UseLight2 = barcodepoint.UseLight2;
                        point.ProductIndex = (int)barcodepoint.ProductIndex;
                        point.BarcodeKind=(int)barcodepoint.BarcodeKind;
                        point.Kind = (int)barcodepoint.Kind;
                        point.ExposureTime = barcodepoint.ExposureTime;
                        point.Hand = (int)barcodepoint.Hand;
                        mdb.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show("请先选择点位", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        void ExecuteLiveGrabCommand(object obj)
        {
            if (PointList1SelectedItem != null)
            {
                if ((bool)obj)
                {
                    source1 = new CancellationTokenSource();
                    CancellationToken token = source1.Token;
                    Task.Run(() => ContinueGrab(token, (int)PointList1SelectedItem.Hand, PointList1SelectedItem.ExposureTime), token);
                    IsBusy = true;
                }
                else
                {
                    if (source1 != null)
                    {
                        source1.Cancel();
                    }
                    IsBusy = false;
                }
            }
            else
            {
                MessageBox.Show("请先选择点位", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        async void ExecuteGrabImageCommand()
        {
            if (PointList1SelectedItem != null)
            {
                IHIKCameraService cameraService = PointList1SelectedItem.Hand == 0 ? leftCamera : rightCamera;
                IsBusy = true;
                cameraService.ImageQueue.Clear();
                cameraService.SetTriggerMode(0);
                cameraService.SetExposureTime((float)PointList1SelectedItem.ExposureTime);
                cameraService.StartGrabe();
                await Task.Run(() => {
                    int mIndex = 0;
                    while (mIndex < 1)
                    {
                        HObject? hObj;
                        if (cameraService.ImageQueue.TryPeek(out hObj))
                        {
                            cameraService.ImageQueue.TryDequeue(out hObj);
                            CameraImage0 = new HImage(hObj);
                            mIndex++;
                        }
                    }
                }).ContinueWith(t => { cameraService.StopGrabe(); IsBusy = false; });
            }
            else
            {
                MessageBox.Show("请先选择点位", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void ExecuteScanBarcodeCommand()
        {
            if (CameraImage0 != null)
            {
                if (PointList1SelectedItem != null)
                {
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var point = mdb.BarcodePoints.FirstOrDefault(p => p.Id == PointList1SelectedItem.Id);
                        if (point != null)
                        {
                            CameraAppendHObject0 = null;
                            CameraAppendHMessage0 = null;
                            //Data Matrix ECC 200
                            string barcodekindstr = string.Empty;
                            switch (point.BarcodeKind)
                            {
                                case 0:
                                    barcodekindstr = "QR Code";
                                    break;
                                case 1:
                                    barcodekindstr = "Data Matrix ECC 200";
                                    break;
                                default:
                                    break;
                            }

                            HOperatorSet.CreateDataCode2dModel(barcodekindstr, new HTuple(), new HTuple(), out var DataCodeHandle);
                            HOperatorSet.SetDataCode2dParam(DataCodeHandle, "polarity", "any");
                            HOperatorSet.SetDataCode2dParam(DataCodeHandle, "timeout", 200);
                            HOperatorSet.SetDataCode2dParam(DataCodeHandle, "string_encoding", "locale");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "cornflower blue");
                            HOperatorSet.GenRectangle1(out var rec1, point.Rec1Row1, point.Rec1Column1, point.Rec1Row2, point.Rec1Column2);
                            CameraAppendHObject0 = rec1;
                            HOperatorSet.ReduceDomain(CameraImage0, rec1, out var imageReduced);
                            HOperatorSet.FindDataCode2d(imageReduced, out var symbolXLD1, DataCodeHandle, new HTuple(), new HTuple(), out var ResultHandles, out var DecodedDataStrings);
                            HOperatorSet.ClearDataCode2dModel(DataCodeHandle);
                            if (DecodedDataStrings.TupleLength() == 0)
                            {
                                HOperatorSet.CreateDataCode2dModel(barcodekindstr, new HTuple(), new HTuple(), out var DataCodeHandle1);
                                HOperatorSet.FindDataCode2d(imageReduced, out symbolXLD1, DataCodeHandle1, "train", "all", out ResultHandles, out DecodedDataStrings);
                                if (DecodedDataStrings.TupleLength() > 0)
                                {
                                    var trainfile = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, $"{barcodekindstr.Replace(" ", "")}_trained_model.dcm");
                                    HOperatorSet.WriteDataCode2dModel(DataCodeHandle1, trainfile);
                                    logger.Info("扫码训练成功");
                                    MessageBox.Show("扫码训练成功", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                HOperatorSet.ClearDataCode2dModel(DataCodeHandle1);
                            }
                            if (DecodedDataStrings.TupleLength() > 0)
                            {
                                CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                CameraAppendHObject0 = symbolXLD1;
                                string bar = DecodedDataStrings.TupleSelect(0).S;

                                CameraAppendHMessage0 = new HMsgEntry(bar, 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                            }
                            else
                            {
                                CameraAppendHMessage0 = new HMsgEntry($"NG", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("请先选择点位", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("图像为空", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void ExecuteOpenImageCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.png;*.bmp;*.jpg;*.tif";
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                HOperatorSet.ReadImage(out var mimage1, openFileDialog.FileName);
                CameraImage0 = new HImage(mimage1);
            }
        }
        #endregion
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            if (source1 != null)
            {
                source1.Cancel();
            }
            leftCamera.StopGrabe();
            rightCamera.StopGrabe();

            isClosing = true;
            if (IsDrawing)
            {
                MFunc.HIOCancelDraw();
            }
            CameraImage0 = null;
            CameraAppendHObject0 = null;
            CameraAppendHMessage0 = null;
        }
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            IsBusy = false;
            IsDrawing = false;
            isClosing = false;
            LoadFromDb();
            LoadPoint();
        }
        #endregion
        #region 构造函数
        public BarcodePageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            pLCService = containerProvider.Resolve<IPLCService>("PLC");
            gTSCard = containerProvider.Resolve<IAxisCardService>("GTSCard");
            leftCamera = containerProvider.Resolve<IHIKCameraService>("LeftCamera");
            rightCamera = containerProvider.Resolve<IHIKCameraService>("RightCamera");
            drawROI = containerProvider.Resolve<IDrawROI>("BarcodeDrawROI_Region");
            IsBusy = false;
            IsDrawing = false;
        }
        #endregion
        #region 功能函数
        void LoadPoint()
        {
            PointList1.Clear();
            using var mdb = containerProvider.Resolve<MDbContext>();
            var barcodePoints = mdb.BarcodePoints.Where(p => p.Id > 0);
            if (barcodePoints.Any())
            {
                barcodePoints.ToList().ForEach(p => {
                    PointList1.Add(new BarcodePointDisp
                    {
                        Id = p.Id,
                        Hand = (HandEnum)p.Hand,
                        Kind = (BarcodeEnum)p.Kind,
                        ProductIndex = (ProductEnum)p.ProductIndex,
                        BarcodeKind = (BarcodeKindEnum)p.BarcodeKind,
                        ExposureTime = p.ExposureTime,
                        UseLight1 = p.UseLight1,
                        UseLight2 = p.UseLight2,
                        X = p.X,
                        Y = p.Y,
                        Z = p.Z
                    });
                });
            }
        }
        void LoadFromDb()
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "XYJogSpeed");
            if (_mParam != null)
            {
                mxYJogSpeed = double.Parse(_mParam.Value);
            }
        }
        private void ContinueGrab(CancellationToken token, int handIndex, double exposureTime)
        {
            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
            cameraService.ImageQueue.Clear();
            cameraService.SetTriggerMode(0);
            cameraService.SetExposureTime((float)exposureTime);
            cameraService.StartGrabe();
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    cameraService.StopGrabe();
                    return;
                }
                HObject? hObj;
                if (cameraService.ImageQueue.TryPeek(out hObj))
                {
                    cameraService.ImageQueue.TryDequeue(out hObj);
                    CameraImage0 = new HImage(hObj);
                }
                System.Threading.Thread.Sleep(1);
            }
        }
        private void JumpAction(CancellationToken token, double tartgetX, double tartgetY, AxisParm axisX, AxisParm axisY, int CameraHand)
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
                                if (!GTSCard.GetDi(axisX.CardNo, 0) && CameraHand == 0 || !GTSCard.GetDi(axisX.CardNo, 4) && CameraHand == 1)
                                {
                                    if (CameraHand == 0)//复位气缸
                                    {
                                        pLCService.WriteMCoil(2103, true);
                                        pLCService.WriteMCoil(2102, false);
                                    }
                                    else
                                    {
                                        pLCService.WriteMCoil(2101, true);
                                        pLCService.WriteMCoil(2100, false);
                                    }
                                }
                                stepnum = 1;
                            }
                            break;
                        case 1:
                            if (true)
                            {
                                stepnum = 2;
                            }
                            break;
                        case 2:
                            {
                                GTSCard.AxisPosMove(ref axisX, tartgetX, mxYJogSpeed);
                                GTSCard.AxisPosMove(ref axisY, tartgetY, mxYJogSpeed);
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
            }
        }
        #endregion
    }
}
