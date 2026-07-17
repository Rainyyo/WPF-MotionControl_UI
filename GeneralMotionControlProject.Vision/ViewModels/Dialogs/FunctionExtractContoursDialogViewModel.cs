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
    public class FunctionExtractContoursDialogViewModel : DialogViewModel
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
        private ExtractContoursParam mExtractContoursParamDisp;
        public ExtractContoursParam MExtractContoursParamDisp
        {
            get { return mExtractContoursParamDisp; }
            set { SetProperty(ref mExtractContoursParamDisp, value); }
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
            drawModelPosCommand ?? (drawModelPosCommand = new DelegateCommand(ExecuteDrawModelPosCommand));
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));
        private DelegateCommand drawRegionCommand;
        public DelegateCommand DrawRegionCommand =>
            drawRegionCommand ?? (drawRegionCommand = new DelegateCommand(ExecuteDrawRegionCommand));
        void ExecuteDrawRegionCommand()
        {
            if (CameraImage0 != null)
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
                        MExtractContoursParamDisp.RecRow1 = roi.row1;
                        MExtractContoursParamDisp.RecColumn1 = roi.col1;
                        MExtractContoursParamDisp.RecRow2 = roi.row2;
                        MExtractContoursParamDisp.RecColumn2 = roi.col2;
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                        CameraAppendHObject0 = roi.getRegion();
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
        void ExecuteActionCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HTuple row = new HTuple(MExtractContoursParamDisp.ST_Row), column = new HTuple(MExtractContoursParamDisp.ST_Column), angle = new HTuple(MExtractContoursParamDisp.ST_Angle).TupleRad(), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["ExtractContours"].Run(ref mImage, JsonConvert.SerializeObject(MExtractContoursParamDisp, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    HObject cross;
                    if (MExtractContoursParamDisp.IsImageCenter)
                    {
                        HOperatorSet.GetImageSize(mImage, out var hv_Width, out var hv_Height);
                        HOperatorSet.GenCrossContourXld(out cross, hv_Height / 2, hv_Width / 2, 24, 0);
                    }
                    else
                    {
                        HOperatorSet.GenCrossContourXld(out cross, MExtractContoursParamDisp.ST_Row, MExtractContoursParamDisp.ST_Column, 24, 0);
                    }
                    CameraAppendHObject0 = cross;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "fill");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                        CameraAppendHObject0 = region;

                        CameraAppendHMessage0 = new HMsgEntry($"长度:{v1.D:f0}", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "fill");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                        CameraAppendHObject0 = region;
                        CameraAppendHMessage0 = new HMsgEntry($"NG\n长度:{v1.D:f0}", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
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
                        MExtractContoursParamDisp.ST_Row = roi.midR;
                        MExtractContoursParamDisp.ST_Column = roi.midC;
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
                            MExtractContoursParamDisp.ST_Row = _height / 2;
                            MExtractContoursParamDisp.ST_Column = _width / 2;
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
        void ExecuteOperateCommandCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    {
                        try
                        {
                            string jsonString = JsonConvert.SerializeObject(MExtractContoursParamDisp, Formatting.Indented);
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
                if (mImage != null)
                {
                    mImage.Dispose();
                }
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
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            try
            {
                var jsonString = parameters.GetValue<string>("Parameter");
                MExtractContoursParamDisp = JsonConvert.DeserializeObject<ExtractContoursParam>(jsonString);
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
                            HOperatorSet.GenCrossContourXld(out var cross, MExtractContoursParamDisp.ST_Row, MExtractContoursParamDisp.ST_Column, 24, 0);
                            CameraAppendHObject0 = cross;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                            HOperatorSet.GenRectangle1(out var rec1, MExtractContoursParamDisp.RecRow1, MExtractContoursParamDisp.RecColumn1, MExtractContoursParamDisp.RecRow2, MExtractContoursParamDisp.RecColumn2);
                            CameraAppendHObject0 = rec1;

                        }));
                    });

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                MExtractContoursParamDisp = new ExtractContoursParam
                {
                    IsNecessary = false,
                    ContourslengthMin = 50,
                    MaskSize = 30,
                    Scale = 0.2,
                    LightDark = LightDarkEnum.dark,
                    ST_Angle = 0,
                    IsImageCenter = true,
                    ST_Row = 0,
                    ST_Column = 0,
                    RecRow1 = 0,
                    RecColumn1 = 0,
                    RecRow2 = 100,
                    RecColumn2 = 100
                };
            }

        }
        #endregion
        #region 构造函数
        public FunctionExtractContoursDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "提取轮廓";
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
