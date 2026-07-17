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
    public class FunctionOffsetPointDialogViewModel : DialogViewModel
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
        private OffsetPointParam mOffsetPointParamDisp;
        public OffsetPointParam MOffsetPointParamDisp
        {
            get { return mOffsetPointParamDisp; }
            set { SetProperty(ref mOffsetPointParamDisp, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand retateImageCommand;
        public DelegateCommand RetateImageCommand =>
            retateImageCommand ?? (retateImageCommand = new DelegateCommand(ExecuteRetateImageCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand drawOriginalPointCommand;
        public DelegateCommand DrawOriginalPointCommand =>
            drawOriginalPointCommand ?? (drawOriginalPointCommand = new DelegateCommand(ExecuteDrawOriginalPointCommand));
        private DelegateCommand drawTargetPointCommand;
        public DelegateCommand DrawTargetPointCommand =>
            drawTargetPointCommand ?? (drawTargetPointCommand = new DelegateCommand(ExecuteDrawTargetPointCommand));
        void ExecuteDrawTargetPointCommand()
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
                        MOffsetPointParamDisp.Target_Row = Math.Round(roi.row1, 3);
                        MOffsetPointParamDisp.Target_Column = Math.Round(roi.col1, 3);
                        HOperatorSet.AngleLx(roi.row1, roi.col1, roi.row2, roi.col2, out var angle);
                        MOffsetPointParamDisp.Target_Angle = Math.Round(angle.TupleDeg().D, 1);
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                        HOperatorSet.GenCrossContourXld(out var cross, roi.row1, roi.col1, 24, angle);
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
        void ExecuteDrawOriginalPointCommand()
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
                        MOffsetPointParamDisp.Original_Row = Math.Round(roi.row1, 3);
                        MOffsetPointParamDisp.Original_Column = Math.Round(roi.col1, 3);
                        HOperatorSet.AngleLx(roi.row1, roi.col1, roi.row2, roi.col2, out var angle);
                        MOffsetPointParamDisp.Original_Angle = Math.Round(angle.TupleDeg().D, 1);
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        HOperatorSet.GenCrossContourXld(out var cross, roi.row1, roi.col1, 24, angle);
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
                            string jsonString = JsonConvert.SerializeObject(MOffsetPointParamDisp, Formatting.Indented);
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
        void ExecuteRetateImageCommand()
        {
            if (CameraImage0 != null)
            {
                HOperatorSet.RotateImage(CameraImage0, out mImage, 90, "constant");
                CameraImage0 = new HImage(mImage.CopyObj(1, -1));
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
                var _image = parameters.GetValue<HObject>("Image");
                MOffsetPointParamDisp = JsonConvert.DeserializeObject<OffsetPointParam>(jsonString);
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    Task.Run(() => {
                        Thread.Sleep(100);
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() => {
                            CameraImage0 = new HImage(mImage.CopyObj(1, -1));

                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                            HOperatorSet.GenCrossContourXld(out var crossOriginal, MOffsetPointParamDisp.Original_Row, MOffsetPointParamDisp.Original_Column, 24, new HTuple(MOffsetPointParamDisp.Original_Angle));
                            CameraAppendHObject0 = crossOriginal;

                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            HOperatorSet.GenCrossContourXld(out var crossTarget, MOffsetPointParamDisp.Target_Row, MOffsetPointParamDisp.Target_Column, 24, new HTuple(MOffsetPointParamDisp.Target_Angle));
                            CameraAppendHObject0 = crossTarget;

                            CameraAppendHMessage0 = new HMsgEntry($"角度:{MOffsetPointParamDisp.Original_Angle}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                        }));
                    });
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                MOffsetPointParamDisp = new OffsetPointParam
                {
                    Original_Row = 1,
                    Original_Column = 1,
                    Original_Angle = 0,
                    Target_Row = 1,
                    Target_Column = 1
                };
            }
        }
        #endregion
        #region 构造函数
        public FunctionOffsetPointDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "点位偏移功能";
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            HOperatorSet.GenEmptyObj(out mImage);
            IsDrawing = false;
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

    }
}
