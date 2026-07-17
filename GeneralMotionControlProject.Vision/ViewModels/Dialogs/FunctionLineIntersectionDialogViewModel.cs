using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using HalconDotNet;
using Microsoft.Win32;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ViewROI;

namespace GeneralMotionControlProject.Vision.Dialogs.VisionProgram
{
    public class FunctionLineIntersectionDialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        public IDrawROI drawROI = new DrawROI();
        private bool isClosing = false;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly MVisionFunctions mVisionFunctions;
        #endregion
        #region 属性
        private HImage cameraImage0;
        public HImage CameraImage0
        {
            get { return cameraImage0; }
            set { SetProperty(ref cameraImage0, value); }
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
        private ObservableCollection<ROI> cameraROIList0 = new ObservableCollection<ROI>();
        public ObservableCollection<ROI> CameraROIList0
        {
            get { return cameraROIList0; }
            set { SetProperty(ref cameraROIList0, value); }
        }

        private HMsgEntry cameraAppendHMessage0;
        public HMsgEntry CameraAppendHMessage0
        {
            get { return cameraAppendHMessage0; }
            set { SetProperty(ref cameraAppendHMessage0, value); }
        }
        private LineIntersectionParam mLineIntersectionParamDisp;
        public LineIntersectionParam MLineIntersectionParamDisp
        {
            get { return mLineIntersectionParamDisp; }
            set { SetProperty(ref mLineIntersectionParamDisp, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand<object> drawLineCommand;
        public DelegateCommand<object> DrawLineCommand =>
            drawLineCommand ?? (drawLineCommand = new DelegateCommand<object>(ExecuteDrawLineCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand drawModelPosCommand;
        public DelegateCommand DrawModelPosCommand =>
            drawModelPosCommand ?? (drawModelPosCommand = new DelegateCommand(ExecuteDrawModelPosCommand));
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));
        private DelegateCommand<object> imageCenterCommand;
        public DelegateCommand<object> ImageCenterCommand =>
            imageCenterCommand ?? (imageCenterCommand = new DelegateCommand<object>(ExecuteImageCenterCommand));

        void ExecuteImageCenterCommand(object obj)
        {
            if (obj is bool v1)
            {
                try
                {
                    if (CameraImage0 != null)
                    {
                        if (v1)
                        {
                            CameraAppendHObject0 = null;
                            CameraAppendHMessage0 = null;
                            HOperatorSet.GetImageSize(CameraImage0, out var _width, out var _height);
                            MLineIntersectionParamDisp.ST_Row = _height / 2;
                            MLineIntersectionParamDisp.ST_Column = _width / 2;
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            HOperatorSet.GenCrossContourXld(out var cross, _height / 2, _width / 2, 24, 0);
                            CameraAppendHObject0 = cross;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        void ExecuteActionCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HTuple row = new HTuple(MLineIntersectionParamDisp.ST_Row), column = new HTuple(MLineIntersectionParamDisp.ST_Column), angle = new HTuple(MLineIntersectionParamDisp.ST_Angle).TupleRad(), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["LineIntersection"].Run(ref mImage, JsonConvert.SerializeObject(MLineIntersectionParamDisp, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    HObject cross;
                    if (MLineIntersectionParamDisp.IsImageCenter)
                    {
                        HOperatorSet.GetImageSize(mImage, out var hv_Width, out var hv_Height);
                        HOperatorSet.GenCrossContourXld(out cross, hv_Height / 2, hv_Width / 2, 24, 0);
                    }
                    else
                    {
                        HOperatorSet.GenCrossContourXld(out cross, MLineIntersectionParamDisp.ST_Row, MLineIntersectionParamDisp.ST_Column, 24, 0);
                    }
                    CameraAppendHObject0 = cross;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        CameraAppendHObject0 = region;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                        HOperatorSet.GenCrossContourXld(out var cross1, row, column, 24, angle);
                        CameraAppendHObject0 = cross1;
                        CameraAppendHMessage0 = new HMsgEntry($"Row:{row.D:f1},Colunm:{column.D:f1}\n角度:{angle.TupleDeg().D:f1}\n角度差:{v1.TupleDeg().D:f1}", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        CameraAppendHObject0 = region;
                        CameraAppendHMessage0 = new HMsgEntry($"NG\n角度差:{v1.TupleDeg().D:f1}", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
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
        void ExecuteOpenImageCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.png;*.bmp;*.jpg;*.tif";
            if (openFileDialog.ShowDialog() == true)
            {
                if (mImage != null)
                {
                    mImage.Dispose();
                }
                HOperatorSet.ReadImage(out mImage, openFileDialog.FileName);
                CameraImage0 = new HImage(mImage.CopyObj(1, -1));
            }
        }
        void ExecuteDrawModelPosCommand()
        {
            try
            {
                if (CameraImage0 != null)
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    IsDrawing = true;
                    var roi = (ROICircle)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_CIRCLE);
                    IsDrawing = false;
                    if (!isClosing)
                    {
                        MLineIntersectionParamDisp.ST_Row = Math.Round(roi.midR, 1);
                        MLineIntersectionParamDisp.ST_Column = Math.Round(roi.midC, 1);
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        HOperatorSet.GenCrossContourXld(out var cross, roi.midR, roi.midC, 24, 0);
                        CameraAppendHObject0 = cross;
                    }
                }
                else
                {
                    MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteOperateCommandCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    {
                        try
                        {
                            string jsonString = JsonConvert.SerializeObject(MLineIntersectionParamDisp, Formatting.Indented);
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", jsonString);
                            OnRequestClose(new Prism.Services.Dialogs.DialogResult(ButtonResult.Yes, param));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    break;
                case "取消":
                    OnRequestClose(new Prism.Services.Dialogs.DialogResult(ButtonResult.Cancel));
                    break;
                default:
                    break;
            }
        }
        void ExecuteDrawLineCommand(object obj)
        {
            try
            {
                if (CameraImage0 != null)
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    IsDrawing = true;
                    var roi = (ROILine)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_LINE);
                    IsDrawing = false;
                    if (!isClosing)
                    {

                        if (obj is string str)
                        {
                            switch (str)
                            {
                                case "0":
                                    {
                                        MLineIntersectionParamDisp.L1_StartRow = roi.row1;
                                        MLineIntersectionParamDisp.L1_StartColumn = roi.col1;
                                        MLineIntersectionParamDisp.L1_EndRow = roi.row2;
                                        MLineIntersectionParamDisp.L1_EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                        CameraAppendHObject0 = roi.getRegion();
                                    }
                                    break;
                                case "1":
                                    {
                                        MLineIntersectionParamDisp.L2_StartRow = roi.row1;
                                        MLineIntersectionParamDisp.L2_StartColumn = roi.col1;
                                        MLineIntersectionParamDisp.L2_EndRow = roi.row2;
                                        MLineIntersectionParamDisp.L2_EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "orange red");
                                        CameraAppendHObject0 = roi.getRegion();
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
        #region 导航
        public override void OnDialogClosed()
        {
            isClosing = true;
            if (IsDrawing)
            {
                MVisionFunctions.HIOCancelDraw();
            }
            CameraImage0 = null;
            mImage?.Dispose();
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            try
            {
                var jsonString = parameters.GetValue<string>("Parameter");
                MLineIntersectionParamDisp = JsonConvert.DeserializeObject<LineIntersectionParam>(jsonString);
                var _image = parameters.GetValue<HObject>("Image");
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    Task.Run(() => {
                        Thread.Sleep(100);
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() => {
                            CameraImage0 = new HImage(mImage.CopyObj(1, -1));

                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            HOperatorSet.GenCrossContourXld(out var cross, MLineIntersectionParamDisp.ST_Row, MLineIntersectionParamDisp.ST_Column, 24, 0);
                            CameraAppendHObject0 = cross;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                            HOperatorSet.GenRegionLine(out var line1, MLineIntersectionParamDisp.L1_StartRow, MLineIntersectionParamDisp.L1_StartColumn, MLineIntersectionParamDisp.L1_EndRow, MLineIntersectionParamDisp.L1_EndColumn);
                            CameraAppendHObject0 = line1;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "orange red");
                            HOperatorSet.GenRegionLine(out var line2, MLineIntersectionParamDisp.L2_StartRow, MLineIntersectionParamDisp.L2_StartColumn, MLineIntersectionParamDisp.L2_EndRow, MLineIntersectionParamDisp.L2_EndColumn);
                            CameraAppendHObject0 = line2;
                        }));
                    });

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                MLineIntersectionParamDisp = new LineIntersectionParam
                {
                    IsImageCenter = true,
                    ST_Row = 0,
                    ST_Column = 0,
                    L1_StartRow = 0,
                    L1_StartColumn = 0,
                    L1_EndRow = 10,
                    L1_EndColumn = 10,
                    L1_MeasureLength1 = 20,
                    L1_MeasureLength2 = 5,
                    L1_MeasureThreshold = 60,
                    L1_MeasureSigma = 1,
                    L1_MeasureSelect = MeasureSelecteEnum.first,
                    L1_MeasureTransition = MeasureTransitionEnum.positive,
                    L1_NumMeasures = 10,
                    L1_MinScore = 0.4,
                    L2_StartRow = 0,
                    L2_StartColumn = 0,
                    L2_EndRow = 10,
                    L2_EndColumn = 10,
                    L2_MeasureLength1 = 20,
                    L2_MeasureLength2 = 5,
                    L2_MeasureThreshold = 60,
                    L2_MeasureSigma = 1,
                    L2_MeasureSelect = MeasureSelecteEnum.first,
                    L2_MeasureTransition = MeasureTransitionEnum.positive,
                    L2_NumMeasures = 10,
                    L2_MinScore = 0.4
                };
            }

        }
        #endregion
        #region 构造函数
        public FunctionLineIntersectionDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "直线交点功能";
            IsDrawing = false;
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            aggregator.ResgiterMessage(arg =>
            {
                switch (arg.Message)
                {
                    case "ChangePartNum":
                        OnRequestClose(new Prism.Services.Dialogs.DialogResult(ButtonResult.No));
                        break;
                    default:
                        break;
                }
            }, "Run");
           
        }
        #endregion
        #region 功能函数
        
        #endregion
    }
}
