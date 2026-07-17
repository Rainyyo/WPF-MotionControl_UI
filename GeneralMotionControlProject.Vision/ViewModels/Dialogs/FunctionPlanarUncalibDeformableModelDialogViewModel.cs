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
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using ViewROI;

namespace GeneralMotionControlProject.Vision.Dialogs.VisionProgram
{
    public class FunctionPlanarUncalibDeformableModelDialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        private HTuple hv_ModelID = new HTuple();
        public IDrawROI drawROI = new DrawROI();
        private bool isClosing = false;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly MVisionFunctions mVisionFunctions;
        private HObject _region;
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
        private GenPlanarUncalibDeformableModelParam mGenPlanarUncalibDeformableModelParam;
        public GenPlanarUncalibDeformableModelParam MGenPlanarUncalibDeformableModelParam
        {
            get { return mGenPlanarUncalibDeformableModelParam; }
            set { SetProperty(ref mGenPlanarUncalibDeformableModelParam, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private PlanarUncalibDeformableModelParamDisp mPlanarUncalibDeformableModelParamDisp;
        public PlanarUncalibDeformableModelParamDisp MPlanarUncalibDeformableModelParamDisp
        {
            get { return mPlanarUncalibDeformableModelParamDisp; }
            set { SetProperty(ref mPlanarUncalibDeformableModelParamDisp, value); }
        }
        private bool isUseAutoParam;
        public bool IsUseAutoParam
        {
            get { return isUseAutoParam; }
            set { SetProperty(ref isUseAutoParam, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand createShapeModelCommand;
        public DelegateCommand CreateShapeModelCommand =>
            createShapeModelCommand ?? (createShapeModelCommand = new DelegateCommand(ExecuteCreateShapeModelCommand));
        private DelegateCommand saveShapeModelCommand;
        public DelegateCommand SaveShapeModelCommand =>
            saveShapeModelCommand ?? (saveShapeModelCommand = new DelegateCommand(ExecuteSaveShapeModelCommand));
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand openFileCommand;
        public DelegateCommand OpenFileCommand =>
            openFileCommand ?? (openFileCommand = new DelegateCommand(ExecuteOpenFileCommand));
        private DelegateCommand createROICommand;
        public DelegateCommand CreateROICommand =>
            createROICommand ?? (createROICommand = new DelegateCommand(ExecuteCreateROICommand));
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));
        private DelegateCommand clearShapeModelCommand;
        public DelegateCommand ClearShapeModelCommand =>
            clearShapeModelCommand ?? (clearShapeModelCommand = new DelegateCommand(ExecuteClearShapeModelCommand));
        private DelegateCommand finishShapeModelCommand;
        public DelegateCommand FinishShapeModelCommand =>
            finishShapeModelCommand ?? (finishShapeModelCommand = new DelegateCommand(ExecuteFinishShapeModelCommand));

        void ExecuteFinishShapeModelCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HObject TemplateImage;
                    HOperatorSet.ReduceDomain(CameraImage0, _region, out TemplateImage);
                    if (IsUseAutoParam)
                    {
                        HOperatorSet.DetermineDeformableModelParams(TemplateImage,
                            "auto",
                            (new HTuple(MGenPlanarUncalibDeformableModelParam.AngleStart)).TupleRad(),
                            (new HTuple(MGenPlanarUncalibDeformableModelParam.AngleEnd - MGenPlanarUncalibDeformableModelParam.AngleStart)).TupleRad(),
                           0.9, 1.1, "auto", "use_polarity", "auto",
                            "auto", new HTuple(), new HTuple(), "all",
                            out var parameterName,
                            out var parameterValue);
                        Dictionary<string, object> dict = new Dictionary<string, object>();
                        for (int i = 0; i < parameterName.SArr.Length; i++)
                        {
                            dict.Add(parameterName.SArr[i], parameterValue.OArr[i]);
                        }
                        MGenPlanarUncalibDeformableModelParam.NumLevels = (int)(long)dict["num_levels"];
                        MGenPlanarUncalibDeformableModelParam.Optimization = (string)dict["optimization"];
                        MGenPlanarUncalibDeformableModelParam.AngleStep = Math.Round((double)dict["angle_step"] / Math.PI * 180, 3);
                        MGenPlanarUncalibDeformableModelParam.ThresholdLower = (int)(long)dict["contrast_low"];
                        MGenPlanarUncalibDeformableModelParam.ThresholdUpper = (int)(long)dict["contrast_high"];
                        MGenPlanarUncalibDeformableModelParam.MinContrast = (int)(long)dict["min_contrast"];
                    }

                    HOperatorSet.CreatePlanarUncalibDeformableModel(TemplateImage, MGenPlanarUncalibDeformableModelParam.NumLevels, (new HTuple(MGenPlanarUncalibDeformableModelParam.AngleStart)).TupleRad()
                        , (new HTuple(MGenPlanarUncalibDeformableModelParam.AngleEnd - MGenPlanarUncalibDeformableModelParam.AngleStart)).TupleRad(), (new HTuple(MGenPlanarUncalibDeformableModelParam.AngleStep)).TupleRad(),
                        1, 1, new HTuple(MGenPlanarUncalibDeformableModelParam.AngleStep).TupleRad(), 1, 1, new HTuple(MGenPlanarUncalibDeformableModelParam.AngleStep).TupleRad(), MGenPlanarUncalibDeformableModelParam.Optimization, "use_polarity", ((new HTuple(MGenPlanarUncalibDeformableModelParam.ThresholdLower)).TupleConcat(MGenPlanarUncalibDeformableModelParam.ThresholdUpper)),
                        MGenPlanarUncalibDeformableModelParam.MinContrast, new HTuple(),
                         new HTuple(), out hv_ModelID);
                    HOperatorSet.GetDeformableModelContours(out var ho_ModelContours, hv_ModelID, 1);
                    HTuple ModelRegionArea, RefRow, RefColumn;
                    HOperatorSet.AreaCenter(_region, out ModelRegionArea, out RefRow, out RefColumn);
                    HTuple HomMat2D;
                    HOperatorSet.VectorAngleToRigid(0, 0, 0, RefRow, RefColumn, 0, out HomMat2D);

                    HOperatorSet.AffineTransContourXld(ho_ModelContours, out var ho_SelectedRegion, HomMat2D);

                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    CameraAppendHObject0 = ho_SelectedRegion;
                    TemplateImage.Dispose();
                    ho_ModelContours.Dispose();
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
        void ExecuteClearShapeModelCommand()
        {
            try
            {
                CameraAppendHObject0 = null;
                CameraAppendHMessage0 = null;
                _region.Dispose();
                HOperatorSet.GenEmptyRegion(out _region);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    var MPlanarUncalibDeformableModelParam = new PlanarUncalibDeformableModelParam
                    {
                        NumLevels = MPlanarUncalibDeformableModelParamDisp.NumLevels,
                        AngleStart = MPlanarUncalibDeformableModelParamDisp.AngleStart,
                        AngleEnd = MPlanarUncalibDeformableModelParamDisp.AngleEnd,
                        FileName = MPlanarUncalibDeformableModelParamDisp.FileName,
                        MinScore = MPlanarUncalibDeformableModelParamDisp.MinScore,
                        Rec1Row1 = MPlanarUncalibDeformableModelParamDisp.Rec1Row1,
                        Rec1Column1 = MPlanarUncalibDeformableModelParamDisp.Rec1Column1,
                        Rec1Row2 = MPlanarUncalibDeformableModelParamDisp.Rec1Row2,
                        Rec1Column2 = MPlanarUncalibDeformableModelParamDisp.Rec1Column2,
                        ScaleCMax = MPlanarUncalibDeformableModelParamDisp.ScaleCMax,
                        ScaleCMin = MPlanarUncalibDeformableModelParamDisp.ScaleCMin,
                        ScaleRMax = MPlanarUncalibDeformableModelParamDisp.ScaleRMax,
                        ScaleRMin = MPlanarUncalibDeformableModelParamDisp.ScaleRMin,
                        IsIgnoreAngle = MPlanarUncalibDeformableModelParamDisp.IsIgnoreAngle,
                    };
                    HTuple row = new HTuple(0), column = new HTuple(0), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["PlanarUncalibDeformableModel"].Run(ref mImage, JsonConvert.SerializeObject(MPlanarUncalibDeformableModelParam, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    HOperatorSet.GenRectangle1(out var rec1, MPlanarUncalibDeformableModelParam.Rec1Row1, MPlanarUncalibDeformableModelParam.Rec1Column1, MPlanarUncalibDeformableModelParam.Rec1Row2, MPlanarUncalibDeformableModelParam.Rec1Column2);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                    CameraAppendHObject0 = rec1;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraAppendHObject0 = region;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        HOperatorSet.GenCrossContourXld(out var cross1, row, column, 24, angle);
                        CameraAppendHObject0 = cross1;
                        CameraAppendHMessage0 = new HMsgEntry($"分数:{score.D * 100:f0}\n角度:{angle.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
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

        void ExecuteCreateROICommand()
        {
            if (MessageBox.Show("确认画识别区域吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (CameraImage0 != null)
                    {
                        CameraAppendHObject0 = null;
                        CameraAppendHMessage0 = null;
                        IsDrawing = true;
                        var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE1);
                        IsDrawing = false;
                        if (!isClosing)
                        {
                            HRegion region = roi.getRegion();
                            CameraAppendHObject0 = null;
                            CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraAppendHObject0 = region;

                            HOperatorSet.RegionFeatures(region, "row1", out var row1);
                            HOperatorSet.RegionFeatures(region, "column1", out var column1);
                            HOperatorSet.RegionFeatures(region, "row2", out var row2);
                            HOperatorSet.RegionFeatures(region, "column2", out var column2);

                            MPlanarUncalibDeformableModelParamDisp.Rec1Row1 = Math.Round(row1.D, 0);
                            MPlanarUncalibDeformableModelParamDisp.Rec1Column1 = Math.Round(column1.D, 0);
                            MPlanarUncalibDeformableModelParamDisp.Rec1Row2 = Math.Round(row2.D, 0);
                            MPlanarUncalibDeformableModelParamDisp.Rec1Column2 = Math.Round(column2.D, 0);
                        }
                    }
                    else
                    {
                        MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        void ExecuteOpenFileCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "dfm files (*.dfm)|*.dfm";
            if (openFileDialog.ShowDialog() == true)
            {
                MPlanarUncalibDeformableModelParamDisp.FileName = openFileDialog.FileName;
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
                            var MPlanarUncalibDeformableModelParam = new PlanarUncalibDeformableModelParam
                            {
                                NumLevels = MPlanarUncalibDeformableModelParamDisp.NumLevels,
                                AngleStart = MPlanarUncalibDeformableModelParamDisp.AngleStart,
                                AngleEnd = MPlanarUncalibDeformableModelParamDisp.AngleEnd,
                                FileName = MPlanarUncalibDeformableModelParamDisp.FileName,
                                MinScore = MPlanarUncalibDeformableModelParamDisp.MinScore,
                                Rec1Row1 = MPlanarUncalibDeformableModelParamDisp.Rec1Row1,
                                Rec1Column1 = MPlanarUncalibDeformableModelParamDisp.Rec1Column1,
                                Rec1Row2 = MPlanarUncalibDeformableModelParamDisp.Rec1Row2,
                                Rec1Column2 = MPlanarUncalibDeformableModelParamDisp.Rec1Column2,
                                ScaleCMax = MPlanarUncalibDeformableModelParamDisp.ScaleCMax,
                                ScaleCMin = MPlanarUncalibDeformableModelParamDisp.ScaleCMin,
                                ScaleRMax = MPlanarUncalibDeformableModelParamDisp.ScaleRMax,
                                ScaleRMin = MPlanarUncalibDeformableModelParamDisp.ScaleRMin,
                                IsIgnoreAngle = MPlanarUncalibDeformableModelParamDisp.IsIgnoreAngle,
                            };
                            string jsonString = JsonConvert.SerializeObject(MPlanarUncalibDeformableModelParam, Formatting.Indented);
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
        void ExecuteSaveShapeModelCommand()
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                //saveFileDialog1.InitialDirectory = @"C:\";      
                saveFileDialog1.Title = "Save dfm Files";
                saveFileDialog1.CheckFileExists = false;
                saveFileDialog1.CheckPathExists = true;
                saveFileDialog1.DefaultExt = "dfm";
                saveFileDialog1.Filter = "dfm files (*.dfm)|*.dfm|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;
                if (saveFileDialog1.ShowDialog() == true)
                {
                    HOperatorSet.WriteDeformableModel(hv_ModelID, saveFileDialog1.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteCreateShapeModelCommand()
        {
            try
            {
                if (CameraImage0 != null)
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    IsDrawing = true;
                    var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_REGION);
                    IsDrawing = false;
                    if (!isClosing)
                    {
                        HRegion ModelRegion = roi.getRegion();
                        HOperatorSet.Union2(ModelRegion, _region, out _region);

                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = _region.CopyObj(1, -1);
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
            if (hv_ModelID != null)
            {
                try
                {
                    HOperatorSet.ClearShapeModel(hv_ModelID);
                }
                catch { }
            }
            CameraImage0 = null;
            _region.Dispose();
            mImage?.Dispose();
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            try
            {
                var jsonString = parameters.GetValue<string>("Parameter");
                var _image = parameters.GetValue<HObject>("Image");
                HOperatorSet.GenEmptyRegion(out _region);
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    CameraImage0 = new HImage(mImage.CopyObj(1, -1));
                }
                var MPlanarUncalibDeformableModelParam = JsonConvert.DeserializeObject<PlanarUncalibDeformableModelParam>(jsonString);
                MPlanarUncalibDeformableModelParamDisp = new PlanarUncalibDeformableModelParamDisp
                {
                    NumLevels = MPlanarUncalibDeformableModelParam.NumLevels,
                    AngleStart = MPlanarUncalibDeformableModelParam.AngleStart,
                    AngleEnd = MPlanarUncalibDeformableModelParam.AngleEnd,
                    FileName = MPlanarUncalibDeformableModelParam.FileName,
                    MinScore = MPlanarUncalibDeformableModelParam.MinScore,
                    Rec1Row1 = MPlanarUncalibDeformableModelParam.Rec1Row1,
                    Rec1Column1 = MPlanarUncalibDeformableModelParam.Rec1Column1,
                    Rec1Row2 = MPlanarUncalibDeformableModelParam.Rec1Row2,
                    Rec1Column2 = MPlanarUncalibDeformableModelParam.Rec1Column2,
                    ScaleCMax = MPlanarUncalibDeformableModelParam.ScaleCMax,
                    ScaleCMin = MPlanarUncalibDeformableModelParam.ScaleCMin,
                    ScaleRMax = MPlanarUncalibDeformableModelParam.ScaleRMax,
                    ScaleRMin = MPlanarUncalibDeformableModelParam.ScaleRMin,
                    IsIgnoreAngle = MPlanarUncalibDeformableModelParam.IsIgnoreAngle,
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                var MPlanarUncalibDeformableModelParam = new PlanarUncalibDeformableModelParam();
                MPlanarUncalibDeformableModelParam.NumLevels = 0;
                MPlanarUncalibDeformableModelParam.AngleStart = -10;
                MPlanarUncalibDeformableModelParam.AngleEnd = 10;
                MPlanarUncalibDeformableModelParam.FileName = "";
                MPlanarUncalibDeformableModelParam.MinScore = 0.7;
                MPlanarUncalibDeformableModelParam.ScaleCMax = 1;
                MPlanarUncalibDeformableModelParam.ScaleCMin = 1;
                MPlanarUncalibDeformableModelParam.ScaleRMax = 1;
                MPlanarUncalibDeformableModelParam.ScaleRMin = 1;
                MPlanarUncalibDeformableModelParam.IsIgnoreAngle = false;
                MPlanarUncalibDeformableModelParamDisp = new PlanarUncalibDeformableModelParamDisp
                {
                    NumLevels = MPlanarUncalibDeformableModelParam.NumLevels,
                    AngleStart = MPlanarUncalibDeformableModelParam.AngleStart,
                    AngleEnd = MPlanarUncalibDeformableModelParam.AngleEnd,
                    FileName = MPlanarUncalibDeformableModelParam.FileName,
                    MinScore = MPlanarUncalibDeformableModelParam.MinScore,
                    ScaleCMax = MPlanarUncalibDeformableModelParam.ScaleCMax,
                    ScaleCMin = MPlanarUncalibDeformableModelParam.ScaleCMin,
                    ScaleRMax = MPlanarUncalibDeformableModelParam.ScaleRMax,
                    ScaleRMin = MPlanarUncalibDeformableModelParam.ScaleRMin,
                    IsIgnoreAngle = MPlanarUncalibDeformableModelParam.IsIgnoreAngle,
                };
            }
        }
        #endregion
        #region 构造函数
        public FunctionPlanarUncalibDeformableModelDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "可变形模板识别功能";
            HOperatorSet.GenEmptyRegion(out _region);
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            MGenPlanarUncalibDeformableModelParam = new GenPlanarUncalibDeformableModelParam
            {
                NumLevels = 5,
                Optimization = "none",
                AngleStart = -10,
                AngleEnd = 10,
                AngleStep = 1,
                ThresholdLower = 30,
                ThresholdUpper = 30,
                MinContrast = 10
            };
            HOperatorSet.GenEmptyObj(out mImage);
            IsDrawing = false;
            IsUseAutoParam = true;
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
