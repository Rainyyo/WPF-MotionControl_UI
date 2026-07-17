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
    public class FunctionShapeModelDialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        private HTuple hv_ModelID;
        public IDrawROI drawROI = new DrawROI();
        private bool isClosing = false;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly MVisionFunctions mVisionFunctions;
        private HTuple sampleRow = new HTuple(), sampleColumn = new HTuple(), sampleAngle = new HTuple();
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

        private GenShapeModelParam mGenShapeModelParam;
        public GenShapeModelParam MGenShapeModelParam
        {
            get { return mGenShapeModelParam; }
            set { SetProperty(ref mGenShapeModelParam, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private ShapeModelParamDisp mShapeModelParamDisp;
        public ShapeModelParamDisp MShapeModelParamDisp
        {
            get { return mShapeModelParamDisp; }
            set { SetProperty(ref mShapeModelParamDisp, value); }
        }
        private bool isUseAutoParam;
        public bool IsUseAutoParam
        {
            get { return isUseAutoParam; }
            set { SetProperty(ref isUseAutoParam, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand createShapeModelCommand;
        public DelegateCommand CreateShapeModelCommand =>
            createShapeModelCommand ?? (createShapeModelCommand = new DelegateCommand(ExecuteCreateShapeModelCommand));
        private DelegateCommand saveShapeModelCommand;
        public DelegateCommand SaveShapeModelCommand =>
            saveShapeModelCommand ?? (saveShapeModelCommand = new DelegateCommand(ExecuteSaveShapeModelCommand));
        private DelegateCommand openFileCommand;
        public DelegateCommand OpenFileCommand =>
            openFileCommand ?? (openFileCommand = new DelegateCommand(ExecuteOpenFileCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand retateImageCommand;
        public DelegateCommand RetateImageCommand =>
            retateImageCommand ?? (retateImageCommand = new DelegateCommand(ExecuteRetateImageCommand));
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));
        private DelegateCommand createROICommand;
        public DelegateCommand CreateROICommand =>
            createROICommand ?? (createROICommand = new DelegateCommand(ExecuteCreateROICommand));
        private DelegateCommand createOffsetLineCommand;
        public DelegateCommand CreateOffsetLineCommand =>
            createOffsetLineCommand ?? (createOffsetLineCommand = new DelegateCommand(ExecuteCreateOffsetLineCommand));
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
                        HOperatorSet.DetermineShapeModelParams(TemplateImage,
                            "auto",
                            (new HTuple(MGenShapeModelParam.AngleStart)).TupleRad(),
                            (new HTuple(MGenShapeModelParam.AngleEnd - MGenShapeModelParam.AngleStart)).TupleRad(),
                            0.9, 1.1,
                            "auto",
                            "use_polarity",
                            "auto",
                            "auto",
                            "all",
                            out var parameterName,
                            out var parameterValue);
                        Dictionary<string, object> dict = new Dictionary<string, object>();
                        for (int i = 0; i < parameterName.SArr.Length; i++)
                        {
                            dict.Add(parameterName.SArr[i], parameterValue.OArr[i]);
                        }
                        MGenShapeModelParam.NumLevels = (int)(long)dict["num_levels"];
                        MGenShapeModelParam.Optimization = (string)dict["optimization"];
                        MGenShapeModelParam.AngleStep = (double)dict["angle_step"] / Math.PI * 180;
                        MGenShapeModelParam.ThresholdLower = (int)(long)dict["contrast_low"];
                        MGenShapeModelParam.ThresholdUpper = (int)(long)dict["contrast_high"];
                        MGenShapeModelParam.Contrast = (int)(long)dict["min_size"];
                        MGenShapeModelParam.MinContrast = (int)(long)dict["min_contrast"];
                    }




                    HOperatorSet.CreateShapeModel(TemplateImage, MGenShapeModelParam.NumLevels, (new HTuple(MGenShapeModelParam.AngleStart)).TupleRad()
                        , (new HTuple(MGenShapeModelParam.AngleEnd - MGenShapeModelParam.AngleStart)).TupleRad(), (new HTuple(MGenShapeModelParam.AngleStep)).TupleRad(), MGenShapeModelParam.Optimization, "use_polarity", ((new HTuple(MGenShapeModelParam.ThresholdLower)).TupleConcat(
                        MGenShapeModelParam.ThresholdUpper)).TupleConcat(MGenShapeModelParam.Contrast), MGenShapeModelParam.MinContrast, out hv_ModelID);

                    HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                    HTuple ModelRegionArea, RefRow, RefColumn;
                    HOperatorSet.AreaCenter(_region, out ModelRegionArea, out RefRow, out RefColumn);
                    HTuple HomMat2D;
                    HOperatorSet.VectorAngleToRigid(0, 0, 0, RefRow, RefColumn, 0, out HomMat2D);
                    HObject TransContours;
                    HOperatorSet.AffineTransContourXld(ho_ModelContours, out TransContours, HomMat2D);
                    HOperatorSet.GenRegionContourXld(TransContours, out var ho_Region, "filled");
                    HOperatorSet.Union1(ho_Region, out var ho_SelectedRegion);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    CameraAppendHObject0 = ho_SelectedRegion;
                    TemplateImage.Dispose();
                    ho_ModelContours.Dispose();
                    TransContours.Dispose();
                    ho_Region.Dispose();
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
        void ExecuteCreateOffsetLineCommand()
        {
            if (MessageBox.Show("确认画偏移位置吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (CameraImage0 != null)
                    {
                        if (sampleRow.TupleLength() > 0)
                        {
                            CameraAppendHObject0 = null;
                            CameraAppendHMessage0 = null;
                            IsDrawing = true;
                            var roi = (ROILine)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_LINE);
                            IsDrawing = false;
                            if (!isClosing)
                            {
                                HRegion region = roi.getRegion();
                                CameraAppendHObject0 = null;
                                CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                                CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                CameraAppendHObject0 = region;

                                HOperatorSet.AngleLx(roi.row1, roi.col1, roi.row2, roi.col2, out var hv_Angle0);
                                HOperatorSet.VectorAngleToRigid(sampleRow, sampleColumn, sampleAngle, 0, 0, 0, out var homMat2D1);
                                HOperatorSet.AffineTransPoint2d(homMat2D1, roi.row1, roi.col1, out HTuple qx, out HTuple qy);
                                MShapeModelParamDisp.OffsetRow = Math.Round(qx.D, 1);
                                MShapeModelParamDisp.OffsetColumn = Math.Round(qy.D, 1);
                                MShapeModelParamDisp.OffsetDeg = Math.Round((hv_Angle0 - sampleAngle).TupleDeg().D, 3);
                            }
                        }
                        else
                        {
                            MessageBox.Show("请先识别模板", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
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

                            MShapeModelParamDisp.Rec1Row1 = Math.Round(row1.D, 0);
                            MShapeModelParamDisp.Rec1Column1 = Math.Round(column1.D, 0);
                            MShapeModelParamDisp.Rec1Row2 = Math.Round(row2.D, 0);
                            MShapeModelParamDisp.Rec1Column2 = Math.Round(column2.D, 0);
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
        void ExecuteActionCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    var MShapeModelParam = new ShapeModelParam
                    {
                        NumLevels = MShapeModelParamDisp.NumLevels,
                        AngleStart = MShapeModelParamDisp.AngleStart,
                        AngleEnd = MShapeModelParamDisp.AngleEnd,
                        FileName = MShapeModelParamDisp.FileName,
                        MinScore = MShapeModelParamDisp.MinScore,
                        Rec1Row1 = MShapeModelParamDisp.Rec1Row1,
                        Rec1Column1 = MShapeModelParamDisp.Rec1Column1,
                        Rec1Row2 = MShapeModelParamDisp.Rec1Row2,
                        Rec1Column2 = MShapeModelParamDisp.Rec1Column2,
                        IsForce = MShapeModelParamDisp.IsForce,
                        IsOffset = MShapeModelParamDisp.IsOffset,
                        OffsetRow = MShapeModelParamDisp.OffsetRow,
                        OffsetColumn = MShapeModelParamDisp.OffsetColumn,
                        OffsetDeg = MShapeModelParamDisp.OffsetDeg
                    };
                    HTuple row = new HTuple(0), column = new HTuple(0), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["ShapeModel"].Run(ref mImage, JsonConvert.SerializeObject(MShapeModelParam, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    HOperatorSet.GenRectangle1(out var rec1, MShapeModelParam.Rec1Row1, MShapeModelParam.Rec1Column1, MShapeModelParam.Rec1Row2, MShapeModelParam.Rec1Column2);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                    CameraAppendHObject0 = rec1;
                    if (r)
                    {
                        sampleRow = row;
                        sampleColumn = column;
                        sampleAngle = angle;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = region;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        HOperatorSet.GenCrossContourXld(out var cross1, row, column, 24, angle);

                        CameraAppendHObject0 = cross1;
                        CameraAppendHMessage0 = new HMsgEntry($"分数:{score.D * 100:f0}\nRow:{row.D:f1},Colunm:{column.D:f1}\n角度:{angle.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        if (score.TupleLength() > 0)
                        {
                            CameraAppendHMessage0 = new HMsgEntry($"分数:{score.D * 100:f0}", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                        }
                        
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
        void ExecuteOperateCommandCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    {
                        try
                        {
                            var MShapeModelParam = new ShapeModelParam
                            {
                                NumLevels = MShapeModelParamDisp.NumLevels,
                                AngleStart = MShapeModelParamDisp.AngleStart,
                                AngleEnd = MShapeModelParamDisp.AngleEnd,
                                FileName = MShapeModelParamDisp.FileName,
                                MinScore = MShapeModelParamDisp.MinScore,
                                Rec1Row1 = MShapeModelParamDisp.Rec1Row1,
                                Rec1Column1 = MShapeModelParamDisp.Rec1Column1,
                                Rec1Row2 = MShapeModelParamDisp.Rec1Row2,
                                Rec1Column2 = MShapeModelParamDisp.Rec1Column2,
                                IsForce = MShapeModelParamDisp.IsForce,
                                IsOffset = MShapeModelParamDisp.IsOffset,
                                OffsetRow = MShapeModelParamDisp.OffsetRow,
                                OffsetColumn = MShapeModelParamDisp.OffsetColumn,
                                OffsetDeg = MShapeModelParamDisp.OffsetDeg,
                            };
                            string jsonString = JsonConvert.SerializeObject(MShapeModelParam, Formatting.Indented);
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
        void ExecuteOpenFileCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "shm files (*.shm)|*.shm";
            if (openFileDialog.ShowDialog() == true)
            {
                MShapeModelParamDisp.FileName = openFileDialog.FileName;
            }
        }
        void ExecuteSaveShapeModelCommand()
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                //saveFileDialog1.InitialDirectory = @"C:\";      
                saveFileDialog1.Title = "Save shm Files";
                saveFileDialog1.CheckFileExists = false;
                saveFileDialog1.CheckPathExists = true;
                saveFileDialog1.DefaultExt = "shm";
                saveFileDialog1.Filter = "shm files (*.shm)|*.shm|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;
                if (saveFileDialog1.ShowDialog() == true)
                {
                    HOperatorSet.WriteShapeModel(hv_ModelID, saveFileDialog1.FileName);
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
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    CameraImage0 = new HImage(mImage.CopyObj(1, -1));
                }
                HOperatorSet.GenEmptyRegion(out _region);
                var MShapeModelParam = JsonConvert.DeserializeObject<ShapeModelParam>(jsonString);
                MShapeModelParamDisp = new ShapeModelParamDisp
                {
                    NumLevels = MShapeModelParam.NumLevels,
                    AngleStart = MShapeModelParam.AngleStart,
                    AngleEnd = MShapeModelParam.AngleEnd,
                    FileName = MShapeModelParam.FileName,
                    MinScore = MShapeModelParam.MinScore,
                    Rec1Row1 = MShapeModelParam.Rec1Row1,
                    Rec1Column1 = MShapeModelParam.Rec1Column1,
                    Rec1Row2 = MShapeModelParam.Rec1Row2,
                    Rec1Column2 = MShapeModelParam.Rec1Column2,
                    IsForce = MShapeModelParam.IsForce,
                    IsOffset = MShapeModelParam.IsOffset,
                    OffsetRow = MShapeModelParam.OffsetRow,
                    OffsetColumn = MShapeModelParam.OffsetColumn,
                    OffsetDeg = MShapeModelParam.OffsetDeg
                };
                sampleRow = new HTuple();
                sampleColumn = new HTuple();
                sampleAngle = new HTuple();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                var MShapeModelParam = new ShapeModelParam();
                MShapeModelParam.NumLevels = 0;
                MShapeModelParam.AngleStart = -10;
                MShapeModelParam.AngleEnd = 10;
                MShapeModelParam.FileName = "";
                MShapeModelParam.MinScore = 0.7;
                MShapeModelParam.IsForce = false;
                MShapeModelParam.IsOffset = false;
                MShapeModelParam.OffsetRow = 0;
                MShapeModelParam.OffsetColumn = 0;
                MShapeModelParam.OffsetDeg = 0;
                MShapeModelParamDisp = new ShapeModelParamDisp
                {
                    NumLevels = MShapeModelParam.NumLevels,
                    AngleStart = MShapeModelParam.AngleStart,
                    AngleEnd = MShapeModelParam.AngleEnd,
                    FileName = MShapeModelParam.FileName,
                    MinScore = MShapeModelParam.MinScore,
                    IsForce = MShapeModelParam.IsForce,
                    IsOffset = MShapeModelParam.IsOffset,
                    OffsetRow = MShapeModelParam.OffsetRow,
                    OffsetColumn = MShapeModelParam.OffsetColumn,
                    OffsetDeg = MShapeModelParam.OffsetDeg
                };
            }
        }
        #endregion
        #region 构造函数
        public FunctionShapeModelDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "模板识别功能";
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            IsUseAutoParam = true;
            HOperatorSet.GenEmptyRegion(out _region);
            MGenShapeModelParam = new GenShapeModelParam {
                NumLevels = 5,
                Optimization = "none",
                AngleStart = -10,
                AngleEnd = 10,
                AngleStep = 1,
                ThresholdLower = 30,
                ThresholdUpper = 30,
                Contrast = 5,
                MinContrast = 10
            };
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
        #region 功能函数

        #endregion
    }
}
