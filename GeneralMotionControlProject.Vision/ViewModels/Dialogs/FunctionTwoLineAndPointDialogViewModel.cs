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

namespace LeaderCCSLaserUI.ViewModels.Dialogs.VisionProgram
{
    public class FunctionTwoLineAndPointDialogViewModel : DialogViewModel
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
        private TwoLineAndPointParam mTwoLineAndPointParamDisp;
        public TwoLineAndPointParam MTwoLineAndPointParamDisp
        {
            get { return mTwoLineAndPointParamDisp; }
            set { SetProperty(ref mTwoLineAndPointParamDisp, value); }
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

        private DelegateCommand drawColumnPosCommand;
        public DelegateCommand DrawColumnPosCommand =>
            drawColumnPosCommand ?? (drawColumnPosCommand = new DelegateCommand(ExecuteDrawColumnPosCommand));
        void ExecuteDrawColumnPosCommand()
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
                        MTwoLineAndPointParamDisp.PointRow = roi.midR;
                        MTwoLineAndPointParamDisp.PointColumn = roi.midC;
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
                            MTwoLineAndPointParamDisp.ST_Row = _height / 2;
                            MTwoLineAndPointParamDisp.ST_Column = _width / 2;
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
        //void ExecuteImageCenterCommand(object obj)
        //{
        //    if (obj is bool v1)
        //    {
        //        try
        //        {
        //            if (CameraImage0 != null)
        //            {
        //                if (v1)
        //                {
        //                    CameraAppendHObject0 = null;
        //                    CameraAppendHMessage0 = null;
        //                    HOperatorSet.GetImageSize(CameraImage0, out var _width, out var _height);
        //                    MTwoLineAndPointParamDisp.ST_Row = _height / 2;
        //                    MTwoLineAndPointParamDisp.ST_Column = _width / 2;
        //                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
        //                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
        //                    HOperatorSet.GenCrossContourXld(out var cross, _height / 2, _width / 2, 24, 0);
        //                    CameraAppendHObject0 = cross;
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //}
        void ExecuteActionCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HTuple row = new HTuple(MTwoLineAndPointParamDisp.ST_Row), column = new HTuple(MTwoLineAndPointParamDisp.ST_Column), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["TwoLineAndPoint"].Run(ref mImage, JsonConvert.SerializeObject(MTwoLineAndPointParamDisp, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);

                    if (MTwoLineAndPointParamDisp.IsEnhanceImage)
                    {
                        HOperatorSet.MedianRect(mImage, out var imageMedian, 5, 115);
                        HOperatorSet.Emphasize(imageMedian, out var imageEmphasize, 167, 3, 5);
                        CameraImage0 = new HImage(imageEmphasize);
                        imageMedian.Dispose();
                    }


                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    HObject cross;
                    if (MTwoLineAndPointParamDisp.IsImageCenter)
                    {
                        HOperatorSet.GetImageSize(mImage, out var hv_Width, out var hv_Height);
                        HOperatorSet.GenCrossContourXld(out cross, hv_Height / 2, hv_Width / 2, 24, 0);
                    }
                    else
                    {
                        HOperatorSet.GenCrossContourXld(out cross, MTwoLineAndPointParamDisp.ST_Row, MTwoLineAndPointParamDisp.ST_Column, 24, 0);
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

                        CameraAppendHMessage0 = new HMsgEntry($"角度:{angle.TupleDeg().D:f1}\n宽度:{v1.D:f0}", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        CameraAppendHObject0 = region;
                        CameraAppendHMessage0 = new HMsgEntry($"NG\n宽度:{v1.D:f0}", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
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
                        MTwoLineAndPointParamDisp.ST_Row = roi.midR;
                        MTwoLineAndPointParamDisp.ST_Column = roi.midC;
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
                            string jsonString = JsonConvert.SerializeObject(MTwoLineAndPointParamDisp, Formatting.Indented);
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
                                        MTwoLineAndPointParamDisp.L1_StartRow = roi.row1;
                                        MTwoLineAndPointParamDisp.L1_StartColumn = roi.col1;
                                        MTwoLineAndPointParamDisp.L1_EndRow = roi.row2;
                                        MTwoLineAndPointParamDisp.L1_EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                        CameraAppendHObject0 = roi.getRegion();
                                    }
                                    break;
                                case "2":
                                    {
                                        MTwoLineAndPointParamDisp.L3_StartRow = roi.row1;
                                        MTwoLineAndPointParamDisp.L3_StartColumn = roi.col1;
                                        MTwoLineAndPointParamDisp.L3_EndRow = roi.row2;
                                        MTwoLineAndPointParamDisp.L3_EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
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
                MTwoLineAndPointParamDisp = JsonConvert.DeserializeObject<TwoLineAndPointParam>(jsonString);
                var _image = parameters.GetValue<HObject>("Image");
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    Task.Run(() =>
                    {
                        Thread.Sleep(100);
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            CameraImage0 = new HImage(mImage.CopyObj(1, -1));

                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            HOperatorSet.GenCrossContourXld(out var cross, MTwoLineAndPointParamDisp.ST_Row, MTwoLineAndPointParamDisp.ST_Column, 24, 0);
                            CameraAppendHObject0 = cross;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                            HOperatorSet.GenCrossContourXld(out var cross1, MTwoLineAndPointParamDisp.PointRow, MTwoLineAndPointParamDisp.PointColumn, 24, 0);
                            CameraAppendHObject0 = cross1;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                            HOperatorSet.GenRegionLine(out var line1, MTwoLineAndPointParamDisp.L1_StartRow, MTwoLineAndPointParamDisp.L1_StartColumn, MTwoLineAndPointParamDisp.L1_EndRow, MTwoLineAndPointParamDisp.L1_EndColumn);
                            CameraAppendHObject0 = line1;

                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                            HOperatorSet.GenRegionLine(out var line3, MTwoLineAndPointParamDisp.L3_StartRow, MTwoLineAndPointParamDisp.L3_StartColumn, MTwoLineAndPointParamDisp.L3_EndRow, MTwoLineAndPointParamDisp.L3_EndColumn);
                            CameraAppendHObject0 = line3;
                        }));
                    });

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                MTwoLineAndPointParamDisp = new TwoLineAndPointParam
                {
                    IsImageCenter = true,
                    PointRow = 0,
                    PointColumn = 0,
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

                    L3_StartRow = 0,
                    L3_StartColumn = 0,
                    L3_EndRow = 10,
                    L3_EndColumn = 10,
                    L3_MeasureLength1 = 20,
                    L3_MeasureLength2 = 5,
                    L3_MeasureThreshold = 60,
                    L3_MeasureSigma = 1,
                    L3_MeasureSelect = MeasureSelecteEnum.first,
                    L3_MeasureTransition = MeasureTransitionEnum.positive,
                    L3_NumMeasures = 10,
                    L3_MinScore = 0.4,
                };
            }

        }
        #endregion
        #region 构造函数
        public FunctionTwoLineAndPointDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "两条直线和点功能";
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
