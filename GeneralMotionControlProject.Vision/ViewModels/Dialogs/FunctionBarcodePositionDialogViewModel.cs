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
    public class FunctionBarcodePositionDialogViewModel : DialogViewModel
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
        private BarcodePositionParam barcodePositionParamDisp;
        public BarcodePositionParam BarcodePositionParamDisp
        {
            get { return barcodePositionParamDisp; }
            set { SetProperty(ref barcodePositionParamDisp, value); }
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
            .ObservesProperty(() => BarcodePositionParamDisp.IsImageCenter)
            .ObservesProperty(() => CameraImage0);
        private DelegateCommand drawRec1Command;
        public DelegateCommand DrawRec1Command =>
            drawRec1Command ?? (drawRec1Command = new DelegateCommand(ExecuteDrawRec1Command, CanExecuteDrawRec1Command))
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
                    HTuple row = new HTuple(BarcodePositionParamDisp.ST_Row), column = new HTuple(BarcodePositionParamDisp.ST_Column), angle = new HTuple(BarcodePositionParamDisp.ST_Angle).TupleRad(), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["BarcodePosition"].Run(ref mImage, JsonConvert.SerializeObject(BarcodePositionParamDisp, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    HObject cross;
                    if (BarcodePositionParamDisp.IsImageCenter)
                    {
                        HOperatorSet.GetImageSize(mImage, out var hv_Width, out var hv_Height);
                        HOperatorSet.GenCrossContourXld(out cross, hv_Height / 2, hv_Width / 2, 24, 0);
                    }
                    else
                    {
                        HOperatorSet.GenCrossContourXld(out cross, BarcodePositionParamDisp.ST_Row, BarcodePositionParamDisp.ST_Column, 24, 0);
                    }
                    CameraAppendHObject0 = cross;
                    HOperatorSet.GenRectangle1(out var rec1, BarcodePositionParamDisp.RecRow1, BarcodePositionParamDisp.RecColumn1, BarcodePositionParamDisp.RecRow2, BarcodePositionParamDisp.RecColumn2);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                    CameraGCStyle0 = new Tuple<string, object>("LineWidth", 1);
                    CameraAppendHObject0 = rec1;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        CameraAppendHObject0 = region;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                        HOperatorSet.GenCrossContourXld(out var cross1, row, column, 24, angle);
                        CameraAppendHObject0 = cross1;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 2);
                        CameraAppendHObject0 = region;
                        HTuple row1 = row.TupleSelect(0);
                        HTuple col1 = column.TupleSelect(0);
                        HTuple angle1 = angle.TupleSelect(0);
                        HTuple bar1 = v1.TupleSelect(0);
                        CameraAppendHMessage0 = new HMsgEntry($"{bar1.S}\nRow:{row1.D:f1},Col:{col1.D:f1}\nAngle:{angle1.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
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
        private bool CanExecuteDrawRec1Command()
        {
            return !IsDrawing && CameraImage0 != null;
        }
        void ExecuteDrawRec1Command()
        {
            if (CameraImage0 != null)
            {
                if (MessageBox.Show("确认重新画范围吗？", "信息", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    try
                    {
                        CameraAppendHObject0 = null;
                        CameraAppendHMessage0 = null;
                        IsDrawing = true;
                        var roi = (ROIRectangle1)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE1);
                        IsDrawing = false;
                        if (!isClosing)
                        {
                            BarcodePositionParamDisp.RecRow1 = roi.row1;
                            BarcodePositionParamDisp.RecColumn1 = roi.col1;
                            BarcodePositionParamDisp.RecRow2 = roi.row2;
                            BarcodePositionParamDisp.RecColumn2 = roi.col2;
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                            CameraGCStyle0 = new Tuple<string, object>("LineWidth", 1);
                            CameraAppendHObject0 = roi.getRegion();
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
        private bool CanExecuteDrawModelPosCommand()
        {
            return !IsDrawing && CameraImage0 != null && !BarcodePositionParamDisp.IsImageCenter;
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
                        BarcodePositionParamDisp.ST_Row = roi.midR;
                        BarcodePositionParamDisp.ST_Column = roi.midC;
                        BarcodePositionParamDisp.ST_Angle = 0;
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
                            BarcodePositionParamDisp.ST_Row = _height / 2;
                            BarcodePositionParamDisp.ST_Column = _width / 2;
                            BarcodePositionParamDisp.ST_Angle = 0;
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
                            string jsonString = JsonConvert.SerializeObject(BarcodePositionParamDisp, Formatting.Indented);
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
                BarcodePositionParamDisp = JsonConvert.DeserializeObject<BarcodePositionParam>(jsonString);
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
                        HOperatorSet.GenCrossContourXld(out var cross, BarcodePositionParamDisp.ST_Row, BarcodePositionParamDisp.ST_Column, 24, 0);
                        CameraAppendHObject0 = cross;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "orange red");
                        HOperatorSet.GenRectangle1(out var rec1, BarcodePositionParamDisp.RecRow1, BarcodePositionParamDisp.RecColumn1, BarcodePositionParamDisp.RecRow2, BarcodePositionParamDisp.RecColumn2);
                        CameraAppendHObject0 = rec1;
                       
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
        public FunctionBarcodePositionDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "条码位置功能";
            IsDrawing = false;
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            HOperatorSet.GenEmptyObj(out mImage);
            BarcodePositionParamDisp = new BarcodePositionParam()
            {
                IsImageCenter = true,
                ST_Row = 0,
                ST_Column = 0,
                ST_Angle = 0,
                SymbolType = SymbolTypeEnum.QR_Code,
                RecRow1 = 1,
                RecColumn1 = 1,
                RecRow2 = 100,
                RecColumn2 = 100,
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
