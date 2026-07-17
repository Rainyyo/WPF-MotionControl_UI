using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using HalconDotNet;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using ViewROI;
using MessageBox = System.Windows.MessageBox;

namespace GeneralMotionControlProject.Vision.ViewModels.Dialogs
{
    public class FunctionTwoIntersectionDialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        public IDrawROI drawROI = new DrawROI();
        private bool isClosing = false;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly MVisionFunctions mVisionFunctions;
        private TwoIntersectionParam twoIntersectionParam;
        private HTuple hv_Shape_ModelID;
        private HTuple mrow1, mcolum1, mangle1;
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
        private GenShapeModelParam mGenShapeModelParam;
        public GenShapeModelParam MGenShapeModelParam
        {
            get { return mGenShapeModelParam; }
            set { SetProperty(ref mGenShapeModelParam, value); }
        }
        private ShapeModelParamDisp mShapeModelParamDisp;
        public ShapeModelParamDisp MShapeModelParamDisp
        {
            get { return mShapeModelParamDisp; }
            set { SetProperty(ref mShapeModelParamDisp, value); }
        }
        private LineParam line1ParamDisp;
        public LineParam Line1ParamDisp
        {
            get { return line1ParamDisp; }
            set { SetProperty(ref line1ParamDisp, value); }
        }
        private LineParam line2ParamDisp;
        public LineParam Line2ParamDisp
        {
            get { return line2ParamDisp; }
            set { SetProperty(ref line2ParamDisp, value); }
        }
        private LineParam line3ParamDisp;
        public LineParam Line3ParamDisp
        {
            get { return line3ParamDisp; }
            set { SetProperty(ref line3ParamDisp, value); }
        }
        private LineParam line4ParamDisp;
        public LineParam Line4ParamDisp
        {
            get { return line4ParamDisp; }
            set { SetProperty(ref line4ParamDisp, value); }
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
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand createShapeModelCommand;
        public DelegateCommand CreateShapeModelCommand =>
            createShapeModelCommand ?? (createShapeModelCommand = new DelegateCommand(ExecuteCreateShapeModelCommand));
        private DelegateCommand saveShapeModelCommand;
        public DelegateCommand SaveShapeModelCommand =>
            saveShapeModelCommand ?? (saveShapeModelCommand = new DelegateCommand(ExecuteSaveShapeModelCommand));
        private DelegateCommand<object> drawLineCommand;
        public DelegateCommand<object> DrawLineCommand =>
            drawLineCommand ?? (drawLineCommand = new DelegateCommand<object>(ExecuteDrawLineCommand));
        private DelegateCommand openShapeModelFileCommand;
        public DelegateCommand OpenShapeModelFileCommand =>
            openShapeModelFileCommand ?? (openShapeModelFileCommand = new DelegateCommand(ExecuteOpenShapeModelFileCommand));
        private DelegateCommand<object> createROICommand;
        public DelegateCommand<object> CreateROICommand =>
            createROICommand ?? (createROICommand = new DelegateCommand<object>(ExecuteCreateROICommand));
        private DelegateCommand calc3Command;
        public DelegateCommand Calc3Command =>
            calc3Command ?? (calc3Command = new DelegateCommand(ExecuteCalc3Command));
        private DelegateCommand saveAsStandardCommand;
        public DelegateCommand SaveAsStandardCommand =>
            saveAsStandardCommand ?? (saveAsStandardCommand = new DelegateCommand(ExecuteSaveAsStandardCommand));
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));
        void ExecuteActionCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    setToltalValue();
                    HTuple row = new HTuple(0), column = new HTuple(0), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["TwoIntersection"].Run(ref mImage, JsonConvert.SerializeObject(twoIntersectionParam, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    CameraGCStyle0 = new Tuple<string, object>("LineWidth", 1);
                    {
                        HOperatorSet.GenRectangle1(out var rec1, MShapeModelParamDisp.Rec1Row1, MShapeModelParamDisp.Rec1Column1, MShapeModelParamDisp.Rec1Row2, MShapeModelParamDisp.Rec1Column2);
                        CameraGCStyle0 = new Tuple<string, object>("Color", "orange");
                        CameraAppendHObject0 = rec1;
                    }
                    var v2length = v2.TupleLength();
                    if (v2length > 0)
                    {
                        string mes1 = string.Empty;
                        for (int i = 0; i < v2length; i++)
                        {
                            mes1 += v2.TupleSelect(i).S;
                            if (i < v2length - 1)
                            {
                                mes1 += "\n";
                            }
                        }
                        CameraAppendHMessage0 = new HMsgEntry(mes1, 80, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    CameraAppendHObject0 = region;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 10);
                        HOperatorSet.GenCrossContourXld(out var cross1, row, column, 128, angle);
                        CameraAppendHObject0 = cross1;
                        CameraAppendHMessage0 = new HMsgEntry($"OK", 40, 40, "green", "window", "box", "false", 24, "mono", "true", "false");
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
        void ExecuteSaveAsStandardCommand()
        {
            if (mrow1.TupleLength() > 0)
            {
                if (MessageBox.Show("确认新设定基准位置吗?", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    twoIntersectionParam.ST_Row = Math.Round(mrow1.D, 1);
                    twoIntersectionParam.ST_Column = Math.Round(mcolum1.D, 1);
                    twoIntersectionParam.ST_Angle = Math.Round(mangle1.D, 1);
                    if (CameraImage0 != null)
                    {
                        CameraAppendHObject0 = null;

                        CameraAppendHMessage0 = null;
                        try
                        {
                            HOperatorSet.ReadShapeModel(MShapeModelParamDisp.FileName, out var hv_ModelID);
                            HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                            HTuple HomMat2D;
                            HOperatorSet.VectorAngleToRigid(0, 0, 0, mrow1, mcolum1, mangle1, out HomMat2D);
                            HObject TransContours;
                            HOperatorSet.AffineTransContourXld(ho_ModelContours, out TransContours, HomMat2D);
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("LineWidth", 1);
                            CameraAppendHObject0 = TransContours;
                            ho_ModelContours.Dispose();
                            HOperatorSet.ClearShapeModel(hv_ModelID);
                        }
                        catch (Exception ex)
                        {
                            logger.Error(ex.Message);
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }

                }
            }
            else
            {
                MessageBox.Show("请先识别模板", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteCalc3Command()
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
                    CameraGCStyle0 = new Tuple<string, object>("LineWidth", 1);
                    CameraAppendHObject0 = rec1;
                    if (r)
                    {
                        mrow1 = row;
                        mcolum1 = column;
                        mangle1 = angle;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraAppendHObject0 = region;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 10);
                        HOperatorSet.GenCrossContourXld(out var cross1, row, column, 128, angle);
                        CameraAppendHObject0 = cross1;
                        CameraAppendHMessage0 = new HMsgEntry($"分数:{score.D * 100:f0}\n角度:{angle.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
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
        void ExecuteCreateROICommand(object obj)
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

                            switch (obj.ToString())
                            {
                                case "shapemodel":
                                    {
                                        MShapeModelParamDisp.Rec1Row1 = Math.Round(row1.D, 0);
                                        MShapeModelParamDisp.Rec1Column1 = Math.Round(column1.D, 0);
                                        MShapeModelParamDisp.Rec1Row2 = Math.Round(row2.D, 0);
                                        MShapeModelParamDisp.Rec1Column2 = Math.Round(column2.D, 0);
                                    }
                                    break;
                                default:
                                    break;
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
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        void ExecuteOpenShapeModelFileCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "shm files (*.shm)|*.shm";
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                MShapeModelParamDisp.FileName = openFileDialog.FileName;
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
                                        Line1ParamDisp.StartRow = roi.row1;
                                        Line1ParamDisp.StartColumn = roi.col1;
                                        Line1ParamDisp.EndRow = roi.row2;
                                        Line1ParamDisp.EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);
                                        CameraAppendHObject0 = roi.getRegion();
                                    }
                                    break;
                                case "1":
                                    {
                                        Line2ParamDisp.StartRow = roi.row1;
                                        Line2ParamDisp.StartColumn = roi.col1;
                                        Line2ParamDisp.EndRow = roi.row2;
                                        Line2ParamDisp.EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);
                                        CameraAppendHObject0 = roi.getRegion();
                                    }
                                    break;
                                case "2":
                                    {
                                        Line3ParamDisp.StartRow = roi.row1;
                                        Line3ParamDisp.StartColumn = roi.col1;
                                        Line3ParamDisp.EndRow = roi.row2;
                                        Line3ParamDisp.EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);
                                        CameraAppendHObject0 = roi.getRegion();
                                    }
                                    break;
                                case "3":
                                    {
                                        Line4ParamDisp.StartRow = roi.row1;
                                        Line4ParamDisp.StartColumn = roi.col1;
                                        Line4ParamDisp.EndRow = roi.row2;
                                        Line4ParamDisp.EndColumn = roi.col2;
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);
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
                if (saveFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    HOperatorSet.WriteShapeModel(hv_Shape_ModelID, saveFileDialog1.FileName);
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
                        HObject TemplateImage;
                        HOperatorSet.ReduceDomain(CameraImage0, ModelRegion, out TemplateImage);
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
                            MGenShapeModelParam.AngleStep = Math.Round((double)dict["angle_step"] / Math.PI * 180, 3);
                            MGenShapeModelParam.ThresholdLower = (int)(long)dict["contrast_low"];
                            MGenShapeModelParam.ThresholdUpper = (int)(long)dict["contrast_high"];
                            MGenShapeModelParam.Contrast = (int)(long)dict["min_size"];
                            MGenShapeModelParam.MinContrast = (int)(long)dict["min_contrast"];
                        }
                        HOperatorSet.CreateShapeModel(TemplateImage, MGenShapeModelParam.NumLevels, (new HTuple(MGenShapeModelParam.AngleStart)).TupleRad()
                             , (new HTuple(MGenShapeModelParam.AngleEnd - MGenShapeModelParam.AngleStart)).TupleRad(), (new HTuple(MGenShapeModelParam.AngleStep)).TupleRad(), MGenShapeModelParam.Optimization, "use_polarity", ((new HTuple(MGenShapeModelParam.ThresholdLower)).TupleConcat(
                             MGenShapeModelParam.ThresholdUpper)).TupleConcat(MGenShapeModelParam.Contrast), MGenShapeModelParam.MinContrast, out hv_Shape_ModelID);

                        HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_Shape_ModelID, 1);
                        HTuple ModelRegionArea, RefRow, RefColumn;
                        HOperatorSet.AreaCenter(ModelRegion, out ModelRegionArea, out RefRow, out RefColumn);
                        HTuple HomMat2D;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, RefRow, RefColumn, 0, out HomMat2D);

                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out var ho_SelectedRegion, HomMat2D);

                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = ho_SelectedRegion;
                        TemplateImage.Dispose();
                        ModelRegion.Dispose();
                        ho_ModelContours.Dispose();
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
        void setToltalValue()
        {
            twoIntersectionParam.shapeModelParam.Rec1Row1 = MShapeModelParamDisp.Rec1Row1;
            twoIntersectionParam.shapeModelParam.Rec1Column1 = MShapeModelParamDisp.Rec1Column1;
            twoIntersectionParam.shapeModelParam.Rec1Row2 = MShapeModelParamDisp.Rec1Row2;
            twoIntersectionParam.shapeModelParam.Rec1Column2 = MShapeModelParamDisp.Rec1Column2;
            twoIntersectionParam.shapeModelParam.NumLevels = MShapeModelParamDisp.NumLevels;
            twoIntersectionParam.shapeModelParam.AngleStart = MShapeModelParamDisp.AngleStart;
            twoIntersectionParam.shapeModelParam.AngleEnd = MShapeModelParamDisp.AngleEnd;
            twoIntersectionParam.shapeModelParam.FileName = MShapeModelParamDisp.FileName;
            twoIntersectionParam.shapeModelParam.MinScore = MShapeModelParamDisp.MinScore;
            twoIntersectionParam.shapeModelParam.IsForce = MShapeModelParamDisp.IsForce;

            twoIntersectionParam.line1Param = Line1ParamDisp;
            twoIntersectionParam.line2Param = Line2ParamDisp;
            twoIntersectionParam.line3Param = Line3ParamDisp;
            twoIntersectionParam.line4Param = Line4ParamDisp;
        }
        void ExecuteOperateCommandCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    {
                        try
                        {
                            setToltalValue();
                            string jsonString = JsonConvert.SerializeObject(twoIntersectionParam, Formatting.Indented);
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
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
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
                twoIntersectionParam = JsonConvert.DeserializeObject<TwoIntersectionParam>(jsonString);
                if (twoIntersectionParam != null)
                {
                    MShapeModelParamDisp.Rec1Row1 = twoIntersectionParam.shapeModelParam.Rec1Row1;
                    MShapeModelParamDisp.Rec1Column1 = twoIntersectionParam.shapeModelParam.Rec1Column1;
                    MShapeModelParamDisp.Rec1Row2 = twoIntersectionParam.shapeModelParam.Rec1Row2;
                    MShapeModelParamDisp.Rec1Column2 = twoIntersectionParam.shapeModelParam.Rec1Column2;
                    MShapeModelParamDisp.NumLevels = twoIntersectionParam.shapeModelParam.NumLevels;
                    MShapeModelParamDisp.AngleStart = twoIntersectionParam.shapeModelParam.AngleStart;
                    MShapeModelParamDisp.AngleEnd = twoIntersectionParam.shapeModelParam.AngleEnd;
                    MShapeModelParamDisp.FileName = twoIntersectionParam.shapeModelParam.FileName;
                    MShapeModelParamDisp.MinScore = twoIntersectionParam.shapeModelParam.MinScore;
                    MShapeModelParamDisp.IsForce = twoIntersectionParam.shapeModelParam.IsForce;
                    Line1ParamDisp = twoIntersectionParam.line1Param;
                    Line2ParamDisp = twoIntersectionParam.line2Param;
                    Line3ParamDisp = twoIntersectionParam.line3Param;
                    Line4ParamDisp = twoIntersectionParam.line4Param;
                }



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

                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                            CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);
                            HOperatorSet.GenRegionLine(out var line1, Line1ParamDisp.StartRow, Line1ParamDisp.StartColumn, Line1ParamDisp.EndRow, Line1ParamDisp.EndColumn);
                            CameraAppendHObject0 = line1;
                            HOperatorSet.GenRegionLine(out var line2, Line2ParamDisp.StartRow, Line2ParamDisp.StartColumn, Line2ParamDisp.EndRow, Line2ParamDisp.EndColumn);
                            CameraAppendHObject0 = line2;
                            HOperatorSet.GenRegionLine(out var line3, Line3ParamDisp.StartRow, Line3ParamDisp.StartColumn, Line3ParamDisp.EndRow, Line3ParamDisp.EndColumn);
                            CameraAppendHObject0 = line3;
                            HOperatorSet.GenRegionLine(out var line4, Line4ParamDisp.StartRow, Line4ParamDisp.StartColumn, Line4ParamDisp.EndRow, Line4ParamDisp.EndColumn);
                            CameraAppendHObject0 = line4;
                        }));
                    });

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }
        #endregion
        #region 构造函数
        public FunctionTwoIntersectionDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "两个交点功能";
            IsDrawing = false;
            IsUseAutoParam = true;
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            hv_Shape_ModelID = new HTuple();
            mrow1 = new HTuple();
            mcolum1 = new HTuple();
            mangle1 = new HTuple();
            MGenShapeModelParam = new GenShapeModelParam
            {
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
            MShapeModelParamDisp = new ShapeModelParamDisp();
            Line1ParamDisp = new LineParam();
            Line2ParamDisp = new LineParam();
            Line3ParamDisp = new LineParam();
            Line4ParamDisp = new LineParam();
            twoIntersectionParam = new TwoIntersectionParam()
            {
                shapeModelParam = new ShapeModelParam(),
                line1Param = new LineParam(),
                line2Param = new LineParam(),
                line3Param = new LineParam(),
                line4Param = new LineParam(),
            };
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
