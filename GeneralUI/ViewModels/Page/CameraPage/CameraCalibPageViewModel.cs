using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using HalconDotNet;
using HandyControl.Tools.Extension;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using ViewROI;
using MessageBox = HandyControl.Controls.MessageBox;
namespace GeneralUI.ViewModels.Page.CameraPage
{
    public class CameraCalibPageViewModel : NavigationViewModel
    {

        #region 变量
        private readonly IAxisCardService axisCardService;
        private readonly IDrawROI drawROI;
        private CancellationTokenSource source0, source1;
        private Logger logger = LogManager.GetLogger("logmodel1");
        private AxisParm axisX, axisY;
        private double mxYJogSpeed = 0;
        private int handIndex = 0; private string handDir = string.Empty;
        private bool isClosing = false;
        private readonly IHIKCameraService leftCamera;
        private readonly IHIKCameraService rightCamera;
        private string CalibOffsetPixel1, CalibOffsetPixel2;
        private string CameraCalib1, CameraCalib2;
        private string CameraCalibLazer1, CameraCalibLazer2;

        #endregion
        #region 属性
        private HandEnum curHand;
        public HandEnum CurHand
        {
            get { return curHand; }
            set { SetProperty(ref curHand, value); }
        }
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
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private double cameraExposureTime;
        public double CameraExposureTime
        {
            get { return cameraExposureTime; }
            set { SetProperty(ref cameraExposureTime, value); }
        }
        private double cameraCalibDist;
        public double CameraCalibDist
        {
            get { return cameraCalibDist; }
            set { SetProperty(ref cameraCalibDist, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private ObservableCollection<AxisNormalPointDisp> normalPointList1;
        public ObservableCollection<AxisNormalPointDisp> NormalPointList1
        {
            get { return normalPointList1; }
            set { SetProperty(ref normalPointList1, value); }
        }
        #endregion
        #region 命令
        private DelegateCommand _SelectionChangedCommand;
        public DelegateCommand SelectionChangedCommand => _SelectionChangedCommand ??= new DelegateCommand(() =>
        {
            switch ((int)CurHand)
            {
                case 0:
                    {
                        handDir = "Left";
                        axisX = axisCardService.A1;
                        axisY = axisCardService.A2;
                        handIndex = (int)CurHand;
                    }
                    break;
                case 1:
                    {
                        handDir = "Right";
                        axisX = axisCardService.A5;
                        axisY = axisCardService.A6;
                        handIndex = (int)CurHand;
                    }
                    break;
                default:
                    break;
            }
            IsBusy = false;
            LoadParamFromDB();
            LoadGlobalParams();
            MessageBox.Show($"已切换为{CurHand.GetEnumDescription()}", "关闭", MessageBoxButton.OK, MessageBoxImage.Information);

        });

        private DelegateCommand<object> _teachNormalPointCommand;
        public DelegateCommand<object> TeachNormalPointCommand => _teachNormalPointCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param is AxisNormalPointDisp point)
            {
                using var mainDb = containerProvider.Resolve<MainDbContext>();
                if (MessageBox.Show($"确认示教\"{point.Name}\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.OK)
                {
                    switch (point.Name)
                    {
                        case "相机标定点-拍照":
                            {
                                switch (handIndex)
                                {
                                    case 0:
                                        {
                                            var _cameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib1);
                                            point.X = _cameraCalib.X = Math.Round(GTSCard.GetEnc(axisX), 3);
                                            point.Y = _cameraCalib.Y = Math.Round(GTSCard.GetEnc(axisY), 3);
                                            var _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib1");
                                            if (_param != null)
                                            {
                                                CameraCalib1 = _param.Value = JsonConvert.SerializeObject(_cameraCalib);
                                            }

                                        }
                                        break;
                                    case 1:
                                        {
                                            var _cameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib2);
                                            point.X = _cameraCalib.X = Math.Round(GTSCard.GetEnc(axisX), 3);
                                            point.Y = _cameraCalib.Y = Math.Round(GTSCard.GetEnc(axisY), 3);
                                            var _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib2");
                                            if (_param != null)
                                            {
                                                CameraCalib2 = _param.Value = JsonConvert.SerializeObject(_cameraCalib);
                                            }
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                            break;
                        case "相机标定点-焊接":
                            {
                                switch (handIndex)
                                {
                                    case 0:
                                        {
                                            var _cameraCalibLazer = JsonConvert.DeserializeObject<MPoint>(CameraCalibLazer1);
                                            point.X = _cameraCalibLazer.X = Math.Round(GTSCard.GetEnc(axisX), 3);
                                            point.Y = _cameraCalibLazer.Y = Math.Round(GTSCard.GetEnc(axisY), 3);
                                            var _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalibLazer1");
                                            if (_param != null)
                                            {
                                                CameraCalib1 = _param.Value = JsonConvert.SerializeObject(_cameraCalibLazer);
                                            }
                                        }
                                        break;
                                    case 1:
                                        {
                                            var _cameraCalibLazer = JsonConvert.DeserializeObject<MPoint>(CameraCalibLazer2);
                                            point.X = _cameraCalibLazer.X = Math.Round(GTSCard.GetEnc(axisX), 3);
                                            point.Y = _cameraCalibLazer.Y = Math.Round(GTSCard.GetEnc(axisY), 3);
                                            var _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalibLazer2");
                                            if (_param != null)
                                            {
                                                CameraCalib2 = _param.Value = JsonConvert.SerializeObject(_cameraCalibLazer);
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
                    if (mainDb.ChangeTracker.HasChanges())
                    {
                        mainDb.SaveChanges();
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


        private DelegateCommand<object> cameraOperateCommand;
        public DelegateCommand<object> CameraOperateCommand =>
            cameraOperateCommand ?? (cameraOperateCommand = new DelegateCommand<object>(ExecuteCameraOperateCommand));
        private DelegateCommand startCalibCommand;
        public DelegateCommand StartCalibCommand =>
            startCalibCommand ?? (startCalibCommand = new DelegateCommand(ExecuteStartCalibCommand));
        private DelegateCommand calcCalibCommand;
        public DelegateCommand CalcCalibCommand =>
            calcCalibCommand ?? (calcCalibCommand = new DelegateCommand(ExecuteCalcCalibCommand));
        private DelegateCommand createShapeModelCommand;
        public DelegateCommand CreateShapeModelCommand =>
            createShapeModelCommand ?? (createShapeModelCommand = new DelegateCommand(ExecuteCreateShapeModelCommand));
        private DelegateCommand findShapeModelCommand;
        public DelegateCommand FindShapeModelCommand =>
            findShapeModelCommand ?? (findShapeModelCommand = new DelegateCommand(ExecuteFindShapeModelCommand));
        private DelegateCommand<object> liveGrabCommand;
        public DelegateCommand<object> LiveGrabCommand =>
            liveGrabCommand ?? (liveGrabCommand = new DelegateCommand<object>(ExecuteLiveGrabCommand));
        private DelegateCommand createLaserCenterCommand;
        public DelegateCommand CreateLaserCenterCommand =>
            createLaserCenterCommand ?? (createLaserCenterCommand = new DelegateCommand(ExecuteCreateLaserCenterCommand));
        private DelegateCommand<object> textBoxLostFocusCommand;
        public DelegateCommand<object> TextBoxLostFocusCommand =>
            textBoxLostFocusCommand ?? (textBoxLostFocusCommand = new DelegateCommand<object>(ExecuteTextBoxLostFocusCommand));

        void ExecuteTextBoxLostFocusCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "CameraExposureTime":
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == handIndex);
                        if (_mParam != null)
                        {
                            _mParam.Value = CameraExposureTime.ToString();

                        }
                        else
                        {
                            mdb.Params.Add(new Param()
                            {
                                Name = "CameraExposureTime",
                                Type = typeof(double).Name,
                                Value = CameraExposureTime.ToString(),
                                Hand = handIndex
                            });
                        }
                        mdb.SaveChanges();
                    }
                    break;
                case "CameraCalibDist":
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraCalibDist" && m.Hand == handIndex);
                        if (_mParam != null)
                        {
                            _mParam.Value = CameraCalibDist.ToString();
                        }
                        else
                        {
                            mdb.Params.Add(new Param()
                            {
                                Name = "CameraCalibDist",
                                Type = typeof(double).Name,
                                Value = CameraCalibDist.ToString(),
                                Hand = handIndex
                            });
                        }
                        mdb.SaveChanges();
                    }
                    break;
                default:
                    break;
            }
        }
        void ExecuteCreateLaserCenterCommand()
        {
            if (CameraImage0 != null)
            {
                if (MessageBox.Show("确认要画激光中心位置吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        IsDrawing = true;
                        var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_CIRCLE);
                        IsDrawing = false;
                        if (!isClosing)
                        {
                            var region = roi.getRegion();

                            HOperatorSet.RegionFeatures(region, "row", out var RefRow);
                            HOperatorSet.RegionFeatures(region, "column", out var RefColumn);

                            CameraAppendHObject0 = null;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "turquoise");
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");

                            HOperatorSet.GenCrossContourXld(out var cross1, RefRow, RefColumn, 24, 0);
                            CameraAppendHObject0 = cross1;

                            region.Dispose();

                            OffsetPixel1 op = JsonConvert.DeserializeObject<OffsetPixel1>(handIndex == 0 ? CalibOffsetPixel1 : CalibOffsetPixel2);
                            if (op != null)
                            {
                                op.Row1 = Math.Round(RefRow.D, 1);
                                op.Column1 = Math.Round(RefColumn.D, 1);
                            }
                            else
                            {
                                op = new OffsetPixel1
                                {
                                    Row0 = Math.Round(RefRow.D, 1),
                                    Column0 = Math.Round(RefColumn.D, 1),
                                    Row1 = Math.Round(RefRow.D, 1),
                                    Column1 = Math.Round(RefColumn.D, 1)
                                };
                            }
                            using var mainDb = containerProvider.Resolve<MainDbContext>();
                            switch (handIndex)
                            {
                                case 0:
                                    var _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CalibOffsetPixel1");
                                    if (_param != null)
                                    {
                                        CalibOffsetPixel1 = _param.Value = JsonConvert.SerializeObject(op);
                                    }

                                    break;
                                case 1:
                                    _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CalibOffsetPixel2");
                                    if (_param != null)
                                    {
                                        CalibOffsetPixel2 = _param.Value = JsonConvert.SerializeObject(op);
                                    }
                                    break;
                                default:
                                    break;
                            }
                            if (mainDb.ChangeTracker.HasChanges())
                            {
                                mainDb.SaveChanges();
                                MessageBox.Show($"手{handIndex}中心参数保存", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteLiveGrabCommand(object isLiveGrab)
        {
            if ((bool)isLiveGrab)
            {
                source1 = new CancellationTokenSource();
                CancellationToken token = source1.Token;
                Task.Run(() => ContinueGrab(token), token);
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
        void ExecuteFindShapeModelCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    string dirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Camera\\Calib\\{handDir}");
                    HTuple ModelID;
                    HOperatorSet.ReadShapeModel(System.IO.Path.Combine(System.Environment.CurrentDirectory, dirPath, $"CalibShapeModelID.shm"), out ModelID);
                    HTuple Row, Column, Angle, Score;
                    HOperatorSet.FindShapeModel(CameraImage0, ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", new HTuple(5).TupleConcat(1), 0.75, out Row, out Column, out Angle, out Score);
                    HOperatorSet.ClearShapeModel(ModelID);
                    if (Score.TupleLength() > 0)
                    {
                        HTuple HomMat2D;
                        HOperatorSet.HomMat2dIdentity(out HomMat2D);
                        HOperatorSet.HomMat2dRotate(HomMat2D, Angle, 0, 0, out HomMat2D);
                        HOperatorSet.HomMat2dTranslate(HomMat2D, Row, Column, out HomMat2D);
                        HTuple hv_DxfStatus; HObject ModelContours;
                        HOperatorSet.ReadContourXldDxf(out ModelContours, System.IO.Path.Combine(dirPath, $"CalibShapeModelContours.dxf"), new HTuple(), new HTuple(), out hv_DxfStatus);
                        HObject TransContours;
                        HOperatorSet.AffineTransContourXld(ModelContours, out TransContours, HomMat2D);
                        CameraAppendHObject0 = null;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = TransContours;
                        CameraAppendHMessage0 = null;
                        CameraAppendHMessage0 = new HMsgEntry($"坐标:{Row.D:F1},{Column.D:F1},{Angle.TupleDeg().D:F1}° 分数:{Score.D:F1}", 100, 100);

                        OffsetPixel1 op = JsonConvert.DeserializeObject<OffsetPixel1>(handIndex == 0 ? CalibOffsetPixel1 : CalibOffsetPixel2);
                        double _offsetRow = 0, _offsetColumn = 0;
                        if (op != null)
                        {
                            _offsetRow = op.Row1 - op.Row0;
                            _offsetColumn = op.Column1 - op.Column0;
                        }
                        CameraGCStyle0 = new Tuple<string, object>("Color", "turquoise");
                        HOperatorSet.GenCrossContourXld(out var cross1, Row + _offsetRow, Column + _offsetColumn, 24, 0);
                        CameraAppendHObject0 = cross1;
                    }
                    else
                    {
                        MessageBox.Show("未来找到模板", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteCreateShapeModelCommand()
        {
            if (CameraImage0 != null)
            {
                if (MessageBox.Show("确认要创建模板吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    string dirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Camera\\Calib\\{handDir}");
                    try
                    {
                        IsDrawing = true;
                        var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_REGION);
                        IsDrawing = false;
                        if (!isClosing)
                        {
                            HRegion ModelRegion = roi.getRegion();
                            HObject TemplateImage;
                            HOperatorSet.ReduceDomain(CameraImage0, ModelRegion, out TemplateImage);
                            HTuple ModelID;
                            HOperatorSet.CreateShapeModel(TemplateImage, 3, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), new HTuple(1).TupleRad(), new HTuple("none").TupleConcat("no_pregeneration"), "use_polarity", new HTuple(30).TupleConcat(30).TupleConcat(0), 10, out ModelID);
                            HObject ModelContours;
                            HOperatorSet.GetShapeModelContours(out ModelContours, ModelID, 1);
                            HTuple ModelRegionArea, RefRow, RefColumn;
                            HOperatorSet.AreaCenter(ModelRegion, out ModelRegionArea, out RefRow, out RefColumn);
                            HTuple HomMat2D;
                            HOperatorSet.VectorAngleToRigid(0, 0, 0, RefRow, RefColumn, 0, out HomMat2D);
                            HObject TransContours;
                            HOperatorSet.AffineTransContourXld(ModelContours, out TransContours, HomMat2D);
                            CameraAppendHObject0 = null;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraAppendHObject0 = TransContours;
                            CameraAppendHMessage0 = null;
                            CameraAppendHMessage0 = new HMsgEntry($"坐标:{RefRow.D:F1},{RefColumn.D:F1}", 100, 100);
                            HOperatorSet.WriteShapeModel(ModelID, System.IO.Path.Combine(dirPath, "CalibShapeModelID.shm"));
                            HOperatorSet.ClearShapeModel(ModelID);
                            HOperatorSet.WriteContourXldDxf(ModelContours, System.IO.Path.Combine(dirPath, "CalibShapeModelContours.dxf"));


                            OffsetPixel1 op = JsonConvert.DeserializeObject<OffsetPixel1>(handIndex == 0 ? CalibOffsetPixel1 : CalibOffsetPixel2);
                            if (op != null)
                            {
                                op.Row0 = Math.Round(RefRow.D, 1);
                                op.Column0 = Math.Round(RefColumn.D, 1);
                            }
                            else
                            {
                                op = new OffsetPixel1
                                {
                                    Row0 = Math.Round(RefRow.D, 1),
                                    Column0 = Math.Round(RefColumn.D, 1),
                                    Row1 = Math.Round(RefRow.D, 1),
                                    Column1 = Math.Round(RefColumn.D, 1)
                                };
                            }
                            using var mainDb = containerProvider.Resolve<MainDbContext>();
                            switch (handIndex)
                            {
                                case 0:
                                    var _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CalibOffsetPixel1");
                                    if (_param != null)
                                    {
                                        CalibOffsetPixel1 = _param.Value = JsonConvert.SerializeObject(op);
                                    }
                                    break;
                                case 1:
                                    _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CalibOffsetPixel2");
                                    if (_param != null)
                                    {
                                        CalibOffsetPixel2 = _param.Value = JsonConvert.SerializeObject(op);
                                    }
                                    break;
                                default:
                                    break;
                            }
                            if (mainDb.ChangeTracker.HasChanges())
                            {
                                mainDb.SaveChanges();
                                MessageBox.Show($"手{handIndex}模板参数保存", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteCalcCalibCommand()
        {
            if (CameraImage0 != null)
            {
                if (MessageBox.Show("确认要计算标定吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        string dirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Camera\\Calib\\{handDir}");
                        string filepath_image = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Camera\\Calib\\{handDir}\\images");
                        OffsetPixel1 op;
                        double dist;
                        MPoint calibPoint;
                        switch (handIndex)
                        {
                            case 0:
                                {
                                    calibPoint = JsonConvert.DeserializeObject<MPoint>(CameraCalibLazer1);
                                    dist = CameraCalibDist;
                                    op = JsonConvert.DeserializeObject<OffsetPixel1>(CalibOffsetPixel1);
                                }
                                break;
                            default:
                                {
                                    calibPoint = JsonConvert.DeserializeObject<MPoint>(CameraCalibLazer2);
                                    dist = CameraCalibDist;
                                    op = JsonConvert.DeserializeObject<OffsetPixel1>(CalibOffsetPixel2);
                                }
                                break;
                        }
                        double _offsetRow = 0, _offsetColumn = 0;
                        if (op != null)
                        {
                            _offsetRow = op.Row1 - op.Row0;
                            _offsetColumn = op.Column1 - op.Column0;
                        }
                        double[][] diffArray = new double[9][]
                       { new double[]{ 0,0,0},
                                     new double[]{ dist * 1, 0,0} ,
                                     new double[]{ dist * 1, dist * 1,0},
                                     new double[]{ 0, dist * 1,0},
                                     new double[]{ dist * -1, dist * 1,0},
                                     new double[]{ dist * -1,0,0},
                                     new double[]{ dist * -1, dist * -1,0},
                                     new double[]{ 0, dist * -1,0},
                                     new double[]{ dist * 1, dist * -1,0}};
                        double[][] Array1 = new double[9][];
                        CameraAppendHObject0 = null;
                        CameraAppendHMessage0 = null;

                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        HOperatorSet.ReadShapeModel(System.IO.Path.Combine(dirPath, $"CalibShapeModelID.shm"), out var ModelID);
                        HOperatorSet.ReadContourXldDxf(out var ModelContours, System.IO.Path.Combine(dirPath, $"CalibShapeModelContours.dxf"), new HTuple(), new HTuple(), out var hv_DxfStatus);
                        for (int i = 0; i < 9; i++)
                        {
                            try
                            {
                                HObject img;
                                HOperatorSet.ReadImage(out img, System.IO.Path.Combine(System.Environment.CurrentDirectory, filepath_image, $"CalibImage{i + 1}.jpg"));
                                HTuple Row, Column, Angle, Score;
                                HOperatorSet.FindShapeModel(img, ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", new HTuple(5).TupleConcat(1), 0.75, out Row, out Column, out Angle, out Score);

                                HTuple HomMat2D;
                                HOperatorSet.HomMat2dIdentity(out HomMat2D);
                                HOperatorSet.HomMat2dRotate(HomMat2D, Angle, 0, 0, out HomMat2D);
                                HOperatorSet.HomMat2dTranslate(HomMat2D, Row, Column, out HomMat2D);

                                HObject TransContours;
                                HOperatorSet.AffineTransContourXld(ModelContours, out TransContours, HomMat2D);


                                Array1[i] = new double[4] { (Row + _offsetRow).D, (Column + _offsetColumn).D, calibPoint.X + diffArray[i][0] * -1, calibPoint.Y + diffArray[i][1] * -1 };//这里是相机移动了，而产品没有动。


                                CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                CameraAppendHObject0 = TransContours;

                                CameraAppendHMessage0 = new HMsgEntry($"{i + 1}", (int)(Row + _offsetRow - 5).D, (int)(Column + _offsetColumn + 5).D);

                                CameraGCStyle0 = new Tuple<string, object>("Color", "turquoise");
                                HOperatorSet.GenCrossContourXld(out var cross1, Row + _offsetRow, Column + _offsetColumn, 24, 0);
                                CameraAppendHObject0 = cross1;

                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine(ex.Message);
                                Array1[i] = new double[4] { 0, 0, calibPoint.X + diffArray[i][0] * -1, calibPoint.Y + diffArray[i][1] * -1 };
                            }
                        }

                        HOperatorSet.VectorToHomMat2d(new HTuple(Array1[0][0]).TupleConcat(Array1[1][0]).TupleConcat(Array1[2][0]).TupleConcat(Array1[3][0]).TupleConcat(Array1[4][0]).TupleConcat(Array1[5][0]).TupleConcat(Array1[6][0]).TupleConcat(Array1[7][0]).TupleConcat(Array1[8][0]),
                                                        new HTuple(Array1[0][1]).TupleConcat(Array1[1][1]).TupleConcat(Array1[2][1]).TupleConcat(Array1[3][1]).TupleConcat(Array1[4][1]).TupleConcat(Array1[5][1]).TupleConcat(Array1[6][1]).TupleConcat(Array1[7][1]).TupleConcat(Array1[8][1]),
                                                        new HTuple(Array1[0][2]).TupleConcat(Array1[1][2]).TupleConcat(Array1[2][2]).TupleConcat(Array1[3][2]).TupleConcat(Array1[4][2]).TupleConcat(Array1[5][2]).TupleConcat(Array1[6][2]).TupleConcat(Array1[7][2]).TupleConcat(Array1[8][2]),
                                                        new HTuple(Array1[0][3]).TupleConcat(Array1[1][3]).TupleConcat(Array1[2][3]).TupleConcat(Array1[3][3]).TupleConcat(Array1[4][3]).TupleConcat(Array1[5][3]).TupleConcat(Array1[6][3]).TupleConcat(Array1[7][3]).TupleConcat(Array1[8][3])
                                                        , out var homMat2D);

                        HOperatorSet.WriteTuple(homMat2D, System.IO.Path.Combine(dirPath, "CalibHomMat2D.tup"));

                        HOperatorSet.VectorToHomMat2d(new HTuple(Array1[0][2]).TupleConcat(Array1[1][2]).TupleConcat(Array1[2][2]).TupleConcat(Array1[3][2]).TupleConcat(Array1[4][2]).TupleConcat(Array1[5][2]).TupleConcat(Array1[6][2]).TupleConcat(Array1[7][2]).TupleConcat(Array1[8][2]),
                                                  new HTuple(Array1[0][3]).TupleConcat(Array1[1][3]).TupleConcat(Array1[2][3]).TupleConcat(Array1[3][3]).TupleConcat(Array1[4][3]).TupleConcat(Array1[5][3]).TupleConcat(Array1[6][3]).TupleConcat(Array1[7][3]).TupleConcat(Array1[8][3]),
                                                  new HTuple(Array1[0][0]).TupleConcat(Array1[1][0]).TupleConcat(Array1[2][0]).TupleConcat(Array1[3][0]).TupleConcat(Array1[4][0]).TupleConcat(Array1[5][0]).TupleConcat(Array1[6][0]).TupleConcat(Array1[7][0]).TupleConcat(Array1[8][0]),
                                                  new HTuple(Array1[0][1]).TupleConcat(Array1[1][1]).TupleConcat(Array1[2][1]).TupleConcat(Array1[3][1]).TupleConcat(Array1[4][1]).TupleConcat(Array1[5][1]).TupleConcat(Array1[6][1]).TupleConcat(Array1[7][1]).TupleConcat(Array1[8][1])
                                                  , out var homMat2D1);

                        HOperatorSet.WriteTuple(homMat2D1, System.IO.Path.Combine(dirPath, "CalibHomMat2D_Rev.tup"));
                        aggregator.SendMessage("ReloadCameraParam", "Run");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK);
                    }
                }
            }
            else
            {
                MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        async void ExecuteStartCalibCommand()
        {
            if (MessageBox.Show($"确认{CurHand.GetEnumDescription()}要执行标定动作吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                IsBusy = true;
                AxisParm axisX, axisY;
                MPoint calibPoint;
                double calibDist;
                IHIKCameraService cameraService;
                switch (handIndex)
                {
                    case 0:
                        axisX = axisCardService.A1;
                        axisY = axisCardService.A2;//一代机
                        calibPoint = JsonConvert.DeserializeObject<MPoint>(CameraCalib1);
                        calibDist = CameraCalibDist;
                        cameraService = leftCamera;
                        break;
                    default:
                        axisX = axisCardService.A5;
                        axisY = axisCardService.A6;//一代机
                        calibPoint = JsonConvert.DeserializeObject<MPoint>(CameraCalib2);
                        calibDist = CameraCalibDist;
                        cameraService = rightCamera;
                        break;
                }
                GTSCard.ServoOn(axisX);//X
                GTSCard.ServoOn(axisY);//Y
                GTSCard.AxisPosSet(axisX, GTSCard.GetEnc(axisX));
                GTSCard.AxisPosSet(axisY, GTSCard.GetEnc(axisY));
                source0 = new CancellationTokenSource();
                CancellationToken token = source0.Token;
                await Task.Run(() =>
                {
                    CalibMoveAction(token, cameraService, calibPoint, calibDist, axisX, axisY);
                }, token).ContinueWith(t => { IsBusy = false; });
            }
        }
        async void ExecuteCameraOperateCommand(object obj)
        {
            if (obj is string str)
            {
                switch (str)
                {
                    case "打开":
                        {
                            OpenFileDialog openFileDialog = new OpenFileDialog();
                            openFileDialog.Filter = "Image Files|*.png;*.bmp;*.jpg;*.tif";
                            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                            {
                                HObject image;
                                HOperatorSet.ReadImage(out image, openFileDialog.FileName);
                                CameraImage0 = new HImage(image);
                            }
                        }
                        break;
                    case "拍照":
                        {
                            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
                            cameraService.ImageQueue?.Clear();
                            cameraService.SetTriggerMode(0);
                            cameraService.SetExposureTime((float)CameraExposureTime);
                            cameraService.StartGrabe();
                            IsBusy = true;
                            bool breakFlag = false;
                            Task task = new Task(() =>
                            {
                                int mIndex = 0;
                                while (mIndex < 1 && !breakFlag)
                                {
                                    HObject? hObj;
                                    if (cameraService.ImageQueue != null && cameraService.ImageQueue.TryPeek(out hObj))
                                    {
                                        cameraService.ImageQueue.TryDequeue(out hObj);
                                        CameraImage0 = new HImage(hObj);
                                        mIndex++;
                                    }
                                }
                            });
                            task.Start();
                            var delay = Task.Delay(10000);
                            if (await Task.WhenAny(task, delay) == delay)
                            {
                                breakFlag = true;
                            }
                            cameraService.StopGrabe(); IsBusy = false;
                            if (breakFlag)
                            {
                                MessageBox.Show("拍照超时", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        #endregion
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            if (source0 != null)
            {
                source0.Cancel();
            }
            if (source1 != null)
            {
                source1.Cancel();
            }
            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
            cameraService.StopGrabe();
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
            //进入
            handIndex = 0;
            handDir = "Left";
            axisX = axisCardService.A1;
            axisY = axisCardService.A2;
            LoadParamFromDB();
            // Get the subdirectories for the specified directory.
            DirectoryInfo dir = new DirectoryInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Camera\\Calib\\{handDir}"));
            if (!dir.Exists)
            {
                // If the destination directory doesn't exist, create it.       
                Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Camera\\Calib\\{handDir}"));
            }
            isClosing = false;
            IsDrawing = false;
            LoadGlobalParams();
        }
        #endregion
        #region 构造函数
        public CameraCalibPageViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
            drawROI = containerProvider.Resolve<IDrawROI>("CameraCalibDrawROI_Region");
            leftCamera = containerProvider.Resolve<IHIKCameraService>("LeftCamera");
            rightCamera = containerProvider.Resolve<IHIKCameraService>("RightCamera");
            NormalPointList1 = new ObservableCollection<AxisNormalPointDisp>();
        }
        #endregion
        #region 功能函数
        private void ContinueGrab(CancellationToken token)
        {
            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
            cameraService.ImageQueue?.Clear();
            cameraService.SetTriggerMode(0);
            cameraService.SetExposureTime((float)CameraExposureTime);
            cameraService.StartGrabe();
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    cameraService.StopGrabe();
                    return;
                }
                HObject? hObj;
                if (cameraService.ImageQueue != null && cameraService.ImageQueue.TryPeek(out hObj))
                {
                    cameraService.ImageQueue.TryDequeue(out hObj);
                    CameraImage0 = new HImage(hObj);
                }
                System.Threading.Thread.Sleep(1);
            }
        }
        void LoadParamFromDB()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "XYJogSpeed" && m.Hand == 0);
                if (_mParam != null)
                {
                    mxYJogSpeed = double.Parse(_mParam.Value);
                }
                else
                {
                    mxYJogSpeed = 50;
                    mdb.Params.Add(new Param()
                    {
                        Name = "XYJogSpeed",
                        Type = typeof(double).Name,
                        Value = mxYJogSpeed.ToString(),
                        Hand = handIndex
                    });
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    CameraExposureTime = double.Parse(_mParam.Value);
                }
                else
                {
                    CameraExposureTime = 500;
                    mdb.Params.Add(new Param()
                    {
                        Name = "CameraExposureTime",
                        Type = typeof(double).Name,
                        Value = CameraCalibDist.ToString(),
                        Hand = handIndex
                    });
                    mdb.SaveChanges();
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraCalibDist" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    CameraCalibDist = double.Parse(_mParam.Value);
                }
                else
                {
                    CameraCalibDist = 5;
                    mdb.Params.Add(new Param()
                    {
                        Name = "CameraCalibDist",
                        Type = typeof(double).Name,
                        Value = CameraCalibDist.ToString(),
                        Hand = handIndex
                    });
                    mdb.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }
        private void LoadGlobalParams()
        {
            try
            {
                using var mainDb = containerProvider.Resolve<MainDbContext>();
                var _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib1");
                if (_param != null)
                {
                    CameraCalib1 = _param.Value;
                }
                _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib2");
                if (_param != null)
                {
                    CameraCalib2 = _param.Value;
                }
                _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalibLazer1");
                if (_param != null)
                {
                    CameraCalibLazer1 = _param.Value;
                }
                _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalibLazer2");
                if (_param != null)
                {
                    CameraCalibLazer2 = _param.Value;
                }
                _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CalibOffsetPixel1");
                if (_param != null)
                {
                    CalibOffsetPixel1 = _param.Value;
                }
                _param = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CalibOffsetPixel2");
                if (_param != null)
                {
                    CalibOffsetPixel2 = _param.Value;
                }

                NormalPointList1.Clear();
                var _cameraCalib = mainDb.GlobalParams.FirstOrDefault(m => m.Name == (handIndex == 0 ? "CameraCalib1" : "CameraCalib2"));
                if (_cameraCalib != null)
                {
                    var point = JsonConvert.DeserializeObject<MPoint>(_cameraCalib.Value);
                    NormalPointList1.Add(new AxisNormalPointDisp
                    {
                        X = point.X,
                        Y = point.Y,
                        Name = "相机标定点-拍照",
                        Unit = "mm"
                    });
                }

                var _cameraCalibLazer = mainDb.GlobalParams.FirstOrDefault(m => m.Name == (handIndex == 0 ? "CameraCalibLazer1" : "CameraCalibLazer2"));
                if (_cameraCalibLazer != null)
                {
                    var point = JsonConvert.DeserializeObject<MPoint>(_cameraCalibLazer.Value);
                    NormalPointList1.Add(new AxisNormalPointDisp
                    {
                        X = point.X,
                        Y = point.Y,
                        Name = "相机标定点-焊接",
                        Unit = "mm"
                    });
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void CalibMoveAction(CancellationToken token, IHIKCameraService hIKCameraService, MPoint calibPoint, double dist, AxisParm axisX, AxisParm axisY)
        {
            Stopwatch sw = new Stopwatch();
            string dirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Camera\\Calib\\{handDir}\\images");
            try
            {
                double[][] diffArray = new double[9][]
                              { new double[]{ 0,0,0},
                                     new double[]{ dist * 1, 0,0} ,
                                     new double[]{ dist * 1, dist * 1,0},
                                     new double[]{ 0, dist * 1,0},
                                     new double[]{ dist * -1, dist * 1,0},
                                     new double[]{ dist * -1,0,0},
                                     new double[]{ dist * -1, dist * -1,0},
                                     new double[]{ 0, dist * -1,0},
                                     new double[]{ dist * 1, dist * -1,0}};
                int stepnum = 0;
                int moveIndex = 0;
                while (true)
                {
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                    switch (stepnum)
                    {
                        case 0:
                            if (moveIndex >= 9)
                            {
                                return;
                            }
                            else
                            {
                                stepnum = 3;
                            }
                            break;

                        case 3:
                            GTSCard.AxisPosMove(ref axisX, calibPoint.X + diffArray[moveIndex][0], mxYJogSpeed);
                            GTSCard.AxisPosMove(ref axisY, calibPoint.Y + diffArray[moveIndex][1], mxYJogSpeed);
                            stepnum = 4;
                            break;
                        case 4:
                            if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                            {
                                moveIndex++;
                                sw.Restart();
                                stepnum = 7;
                            }
                            break;
                        case 7:
                            if (sw.Elapsed.TotalSeconds > 0.2)
                            {
                                sw.Stop();
                                hIKCameraService.ImageQueue.Clear();
                                hIKCameraService.SetExposureTime((float)CameraExposureTime);
                                hIKCameraService.SetTriggerMode(0);
                                hIKCameraService.StartGrabe();
                                stepnum = 8;
                            }
                            break;
                        case 8:
                            if (hIKCameraService.ImageQueue.Count > 0)
                            {
                                hIKCameraService.StopGrabe();
                                hIKCameraService.ImageQueue.TryDequeue(out var hObj);
                                CameraImage0 = new HImage(hObj);
                                Directory.CreateDirectory(dirPath);
                                HOperatorSet.WriteImage(hObj, "jpeg", 0, System.IO.Path.Combine(dirPath, $"CalibImage{moveIndex}.jpg"));
                                stepnum = 0;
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
        #endregion
    }
    class OffsetPixel1
    {
        public double Row0 { get; set; }
        public double Column0 { get; set; }
        public double Row1 { get; set; }
        public double Column1 { get; set; }
    }
}
