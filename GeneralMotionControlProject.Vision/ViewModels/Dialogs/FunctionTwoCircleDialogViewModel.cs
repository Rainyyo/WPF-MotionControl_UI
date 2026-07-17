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
using System.Windows;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.Dialogs
{
    public class FunctionTwoCircleDialogViewModel : DialogViewModel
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
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private TwoCircleParam twoCircleParamDisp;
        public TwoCircleParam TwoCircleParamDisp
        {
            get { return twoCircleParamDisp; }
            set { SetProperty(ref twoCircleParamDisp, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand<object> imageCenterCommand;
        public DelegateCommand<object> ImageCenterCommand =>
            imageCenterCommand ?? (imageCenterCommand = new DelegateCommand<object>(ExecuteImageCenterCommand));
        private DelegateCommand drawModelPosCommand;
        public DelegateCommand DrawModelPosCommand =>
            drawModelPosCommand ?? (drawModelPosCommand = new DelegateCommand(ExecuteDrawModelPosCommand, CanExecuteDrawModelPosCommand))
            .ObservesProperty(() => IsDrawing)
            .ObservesProperty(() => TwoCircleParamDisp.IsImageCenter)
            .ObservesProperty(() => CameraImage0);
        private DelegateCommand<object> drawCircleCommand;
        public DelegateCommand<object> DrawCircleCommand =>
            drawCircleCommand ?? (drawCircleCommand = new DelegateCommand<object>(ExecuteDrawCircleCommand, CanExecuteDrawCircleCommand))
            .ObservesProperty(() => IsDrawing)
            .ObservesProperty(() => CameraImage0);
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand, CanExecuteActionCommand))
            .ObservesProperty(() => IsDrawing)
            .ObservesProperty(() => CameraImage0);
        private bool CanExecuteActionCommand()
        {
            return !IsDrawing && CameraImage0 != null;
        }
        void ExecuteActionCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HTuple row = new HTuple(TwoCircleParamDisp.ST_Row), column = new HTuple(TwoCircleParamDisp.ST_Column), angle = new HTuple(TwoCircleParamDisp.ST_Angle).TupleRad(), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["TwoCircle"].Run(ref mImage, JsonConvert.SerializeObject(TwoCircleParamDisp, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    HObject cross;
                    if (TwoCircleParamDisp.IsImageCenter)
                    {
                        HOperatorSet.GetImageSize(mImage, out var hv_Width, out var hv_Height);
                        HOperatorSet.GenCrossContourXld(out cross, hv_Height / 2, hv_Width / 2, 24, 0);
                    }
                    else
                    {
                        HOperatorSet.GenCrossContourXld(out cross, TwoCircleParamDisp.ST_Row, TwoCircleParamDisp.ST_Column, 24, 0);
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
                        CameraAppendHMessage0 = new HMsgEntry($"Row:{row.D:f1},Col:{column.D:f1}\nAngle:{angle.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        CameraGCStyle0 = new Tuple<string, object>("Color", "orange red");
                        HOperatorSet.GenCircle(out var circle1, TwoCircleParamDisp.C1_Row, TwoCircleParamDisp.C1_Column, TwoCircleParamDisp.C1_Radius);
                        CameraAppendHObject0 = circle1;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                        HOperatorSet.GenCircle(out var circle2, TwoCircleParamDisp.C2_Row, TwoCircleParamDisp.C2_Column, TwoCircleParamDisp.C2_Radius);
                        CameraAppendHObject0 = circle2;
                        CameraAppendHMessage0 = new HMsgEntry($"NG", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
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
        private bool CanExecuteDrawCircleCommand(object obj)
        {
            return !IsDrawing && CameraImage0 != null;
        }
        void ExecuteDrawCircleCommand(object obj)
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    IsDrawing = true;
                    var roi = (ROICircle)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_CIRCLE);
                    IsDrawing = false;
                    if (!isClosing)
                    {

                        if (obj is string str)
                        {
                            switch (str)
                            {
                                case "0":
                                    {
                                        TwoCircleParamDisp.C1_Row = roi.midR;
                                        TwoCircleParamDisp.C1_Column = roi.midC;
                                        TwoCircleParamDisp.C1_Radius = roi.radius;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "orange red");
                                        CameraAppendHObject0 = roi.getRegion();
                                    }
                                    break;
                                case "1":
                                    {
                                        TwoCircleParamDisp.C2_Row = roi.midR;
                                        TwoCircleParamDisp.C2_Column = roi.midC;
                                        TwoCircleParamDisp.C2_Radius = roi.radius;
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
        private bool CanExecuteDrawModelPosCommand()
        {
            return !IsDrawing && CameraImage0 != null && !TwoCircleParamDisp.IsImageCenter;
        }
        void ExecuteDrawModelPosCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    IsDrawing = true;
                    var roi = (ROICircle)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_CIRCLE);
                    IsDrawing = false;
                    if (!isClosing)
                    {
                        TwoCircleParamDisp.ST_Row = roi.midR;
                        TwoCircleParamDisp.ST_Column = roi.midC;
                        TwoCircleParamDisp.ST_Angle = 0;
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        HOperatorSet.GenCrossContourXld(out var cross, roi.midR, roi.midC, 24, 0);
                        CameraAppendHObject0 = cross;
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
        void ExecuteImageCenterCommand(object obj)
        {
            if (obj is bool v1)
            {
                if (CameraImage0 != null)
                {
                    if (v1)
                    {
                        try
                        {
                            CameraAppendHObject0 = null;
                            CameraAppendHMessage0 = null;
                            HOperatorSet.GetImageSize(CameraImage0, out var _width, out var _height);
                            TwoCircleParamDisp.ST_Row = _height / 2;
                            TwoCircleParamDisp.ST_Column = _width / 2;
                            TwoCircleParamDisp.ST_Angle = 0;
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            HOperatorSet.GenCrossContourXld(out var cross, _height / 2, _width / 2, 24, 0);
                            CameraAppendHObject0 = cross;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                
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
                            string jsonString = JsonConvert.SerializeObject(TwoCircleParamDisp, Formatting.Indented);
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
        void ExecuteOpenImageCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.png;*.bmp;*.jpg;*.tif";
            if (openFileDialog.ShowDialog() == true)
            {
                mImage?.Dispose();
                HOperatorSet.ReadImage(out mImage, openFileDialog.FileName);
                CameraImage0 = new HImage(mImage.CopyObj(1, -1));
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
            mImage = null;
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            try
            {
                var jsonString = parameters.GetValue<string>("Parameter");
                TwoCircleParamDisp = JsonConvert.DeserializeObject<TwoCircleParam>(jsonString);
                var _image = parameters.GetValue<HObject>("Image");
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        CameraImage0 = new HImage(mImage.CopyObj(1, -1));

                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 1);
                        HOperatorSet.GenCrossContourXld(out var cross, TwoCircleParamDisp.ST_Row, TwoCircleParamDisp.ST_Column, 24, 0);
                        CameraAppendHObject0 = cross;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "orange red");
                        HOperatorSet.GenCircle(out var circle1, TwoCircleParamDisp.C1_Row, TwoCircleParamDisp.C1_Column, TwoCircleParamDisp.C1_Radius);
                        CameraAppendHObject0 = circle1;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                        HOperatorSet.GenCircle(out var circle2, TwoCircleParamDisp.C2_Row, TwoCircleParamDisp.C2_Column, TwoCircleParamDisp.C2_Radius);
                        CameraAppendHObject0 = circle2;
                    }), System.Windows.Threading.DispatcherPriority.Loaded);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
            }
        }
        #endregion
        #region 构造函数
        public FunctionTwoCircleDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "双圆功能";
            IsDrawing = false;
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            HOperatorSet.GenEmptyObj(out mImage);
            TwoCircleParamDisp = new TwoCircleParam
            {
                IsImageCenter = true,
                ST_Row = 0,
                ST_Column = 0,
                ST_Angle = 0,
                C1_Row = 100,
                C1_Column = 100,
                C1_Radius = 50,
                C1_MeasureLength1 = 20,
                C1_MeasureLength2 = 5,
                C1_MeasureThreshold = 60,
                C1_MeasureSigma = 1,
                C1_MeasureSelect = MeasureSelecteEnum.first,
                C1_MeasureTransition = MeasureTransitionEnum.positive,
                C1_NumMeasures = 10,
                C1_MinScore = 0.4,
                C2_Row = 100,
                C2_Column = 100,
                C2_Radius = 50,
                C2_MeasureLength1 = 20,
                C2_MeasureLength2 = 5,
                C2_MeasureThreshold = 60,
                C2_MeasureSigma = 1,
                C2_MeasureSelect = MeasureSelecteEnum.first,
                C2_MeasureTransition = MeasureTransitionEnum.positive,
                C2_NumMeasures = 10,
                C2_MinScore = 0.4,
            };
            aggregator.ResgiterMessageUI(arg =>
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

    }
}
