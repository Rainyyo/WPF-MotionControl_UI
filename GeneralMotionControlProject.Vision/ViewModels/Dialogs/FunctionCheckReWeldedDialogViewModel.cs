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

namespace GeneralMotionControlProject.Vision.Dialogs.VisionProgram
{
    public class FunctionCheckReWeldedDialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        private HObject ho_ModelContours;
        private HTuple hv_ModelID;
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
        private GenShapeModelParam mGenShapeModelParam;
        public GenShapeModelParam MGenShapeModelParam
        {
            get { return mGenShapeModelParam; }
            set { SetProperty(ref mGenShapeModelParam, value); }
        }
        private CheckReWeldedParam mCheckReWeldedParam;
        public CheckReWeldedParam MCheckReWeldedParam
        {
            get { return mCheckReWeldedParam; }
            set { SetProperty(ref mCheckReWeldedParam, value); }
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
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));
        private DelegateCommand<object> isUseSwitchCommand;
        public DelegateCommand<object> IsUseSwitchCommand =>
            isUseSwitchCommand ?? (isUseSwitchCommand = new DelegateCommand<object>(ExecuteIsUseSwitchCommand));
        private DelegateCommand createROICommand;
        public DelegateCommand CreateROICommand =>
            createROICommand ?? (createROICommand = new DelegateCommand(ExecuteCreateROICommand));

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

                            MCheckReWeldedParam.Rec1Row1 = Math.Round(row1.D, 0);
                            MCheckReWeldedParam.Rec1Column1 = Math.Round(column1.D, 0);
                            MCheckReWeldedParam.Rec1Row2 = Math.Round(row2.D, 0);
                            MCheckReWeldedParam.Rec1Column2 = Math.Round(column2.D, 0);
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
        void ExecuteIsUseSwitchCommand(object obj)
        {
            if (obj is bool v1)
            {
                MCheckReWeldedParam.IsUse = v1;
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
                    HTuple row = new HTuple(0), column = new HTuple(0), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["CheckReWelded"].Run(ref mImage, JsonConvert.SerializeObject(MCheckReWeldedParam, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    HOperatorSet.GenRectangle1(out var rec1, MCheckReWeldedParam.Rec1Row1, MCheckReWeldedParam.Rec1Column1, MCheckReWeldedParam.Rec1Row2, MCheckReWeldedParam.Rec1Column2);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                    CameraAppendHObject0 = rec1;
                    if (!r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraAppendHObject0 = region;
                        CameraAppendHMessage0 = new HMsgEntry($"NG\n分数:{v1.D * 100:f0}", 10, 10, "orange red", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        CameraAppendHMessage0 = new HMsgEntry($"OK", 40, 40, "magenta", "window", "box", "false", 24, "mono", "true", "false");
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
        void ExecuteOperateCommandCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    {
                        try
                        {
                            string jsonString = JsonConvert.SerializeObject(MCheckReWeldedParam, Formatting.Indented);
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
                MCheckReWeldedParam.FileName = openFileDialog.FileName;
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
                    string[] strs = saveFileDialog1.FileName.Split("\\");
                    int len = strs[strs.Length - 1].Length;
                    string contoursFileName = saveFileDialog1.FileName.Substring(0, saveFileDialog1.FileName.Length - len) + strs[strs.Length - 1].Replace(".shm", ".dxf");
                    HOperatorSet.WriteContourXldDxf(ho_ModelContours, contoursFileName);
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

                        HOperatorSet.CreateShapeModel(TemplateImage, MGenShapeModelParam.NumLevels, (new HTuple(MGenShapeModelParam.AngleStart)).TupleRad()
                            , (new HTuple(MGenShapeModelParam.AngleEnd - MGenShapeModelParam.AngleStart)).TupleRad(), (new HTuple(MGenShapeModelParam.AngleStep)).TupleRad(), (new HTuple("point_reduction_high")).TupleConcat(
                            "no_pregeneration"), "ignore_local_polarity", ((new HTuple(MGenShapeModelParam.ThresholdLower)).TupleConcat(
                            MGenShapeModelParam.ThresholdUpper)).TupleConcat(MGenShapeModelParam.Contrast), MGenShapeModelParam.MinContrast, out hv_ModelID);
                        ho_ModelContours.Dispose();
                        HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);
                        HTuple ModelRegionArea, RefRow, RefColumn;
                        HOperatorSet.AreaCenter(ModelRegion, out ModelRegionArea, out RefRow, out RefColumn);
                        HTuple HomMat2D;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, RefRow, RefColumn, 0, out HomMat2D);
                        HObject TransContours;
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out TransContours, HomMat2D);

                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = TransContours;
                        TemplateImage.Dispose();
                        ModelRegion.Dispose();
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
                MCheckReWeldedParam = JsonConvert.DeserializeObject<CheckReWeldedParam>(jsonString);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                MCheckReWeldedParam = new CheckReWeldedParam
                {
                    IsUse = true,
                    NumLevels = 0,
                    AngleStart = -10,
                    AngleEnd = 10,
                    FileName = "",
                    MinScore = 0.7
                };
            }
        }
        #endregion
        #region 构造函数
        public FunctionCheckReWeldedDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "检测重复焊接";
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            MGenShapeModelParam = new GenShapeModelParam
            {
                NumLevels = 3,
                AngleStart = -10,
                AngleEnd = 10,
                AngleStep = 1,
                ThresholdLower = 30,
                ThresholdUpper = 30,
                Contrast = 5,
                MinContrast = 10
            };
            HOperatorSet.GenEmptyObj(out mImage);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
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
