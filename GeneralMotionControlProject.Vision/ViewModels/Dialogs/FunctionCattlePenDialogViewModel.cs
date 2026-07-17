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
    public class FunctionCattlePenDialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        private HObject ho_ModelContours;
        private HTuple hv_ModelID;
        public IDrawROI drawROI = new DrawROI();
        private bool isClosing = false;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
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
        private CattlePenParam mCattlePenParam;
        public CattlePenParam MCattlePenParam
        {
            get { return mCattlePenParam; }
            set { SetProperty(ref mCattlePenParam, value); }
        }
        private GenShapeModelParam mGenShapeModelParam;
        public GenShapeModelParam MGenShapeModelParam
        {
            get { return mGenShapeModelParam; }
            set { SetProperty(ref mGenShapeModelParam, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand drawRegionCommand;
        public DelegateCommand DrawRegionCommand =>
            drawRegionCommand ?? (drawRegionCommand = new DelegateCommand(ExecuteDrawRegionCommand));
        private DelegateCommand createShapeModelCommand;
        public DelegateCommand CreateShapeModelCommand =>
            createShapeModelCommand ?? (createShapeModelCommand = new DelegateCommand(ExecuteCreateShapeModelCommand));
        private DelegateCommand saveShapeModelCommand;
        public DelegateCommand SaveShapeModelCommand =>
            saveShapeModelCommand ?? (saveShapeModelCommand = new DelegateCommand(ExecuteSaveShapeModelCommand));
        private DelegateCommand openFileCommand;
        public DelegateCommand OpenFileCommand =>
            openFileCommand ?? (openFileCommand = new DelegateCommand(ExecuteOpenFileCommand));
        private DelegateCommand findShapeModelCommand;
        public DelegateCommand FindShapeModelCommand =>
            findShapeModelCommand ?? (findShapeModelCommand = new DelegateCommand(ExecuteFindShapeModelCommand));
        private DelegateCommand saveAsStandardCommand;
        public DelegateCommand SaveAsStandardCommand =>
            saveAsStandardCommand ?? (saveAsStandardCommand = new DelegateCommand(ExecuteSaveAsStandardCommand));
        private DelegateCommand<object> selectStandartModeCommand;
        public DelegateCommand<object> SelectStandartModeCommand =>
            selectStandartModeCommand ?? (selectStandartModeCommand = new DelegateCommand<object>(ExecuteSelectStandartModeCommand));
        private DelegateCommand createROICommand;
        public DelegateCommand CreateROICommand =>
            createROICommand ?? (createROICommand = new DelegateCommand(ExecuteCreateROICommand));

        void ExecuteCreateROICommand()
        {
            if (MessageBox.Show("确认画识别区域吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) ==  MessageBoxResult.Yes)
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

                            MCattlePenParam.Rec1Row1 = Math.Round(row1.D, 0);
                            MCattlePenParam.Rec1Column1 = Math.Round(column1.D, 0);
                            MCattlePenParam.Rec1Row2 = Math.Round(row2.D, 0);
                            MCattlePenParam.Rec1Column2 = Math.Round(column2.D, 0);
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
        void ExecuteSelectStandartModeCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "0":
                    {
                        MCattlePenParam.ST_Mode = 0;
                    }
                    break;
                case "1":
                    {
                        MCattlePenParam.ST_Mode = 1;
                    }
                    break;
                default:
                    break;
            }
        }
        void ExecuteSaveAsStandardCommand()
        {
            try
            {
                if (CameraImage0 != null)
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HOperatorSet.GenRectangle1(out var rec1, MCattlePenParam.Rec1Row1, MCattlePenParam.Rec1Column1, MCattlePenParam.Rec1Row2, MCattlePenParam.Rec1Column2);
                    HOperatorSet.ReduceDomain(mImage, rec1, out var imageReduced);
                    var r = findShapeModel(imageReduced, MCattlePenParam, out var row, out var column, out var angle, out var score, out var xldSelected);
                    imageReduced.Dispose();
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                    CameraAppendHObject0 = rec1;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraAppendHObject0 = xldSelected;
                        CameraAppendHMessage0 = new HMsgEntry($"分数:{score.D * 100:f0}\n角度:{angle.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");

                        HOperatorSet.GenCrossContourXld(out var cross1, row, column, 24, 0);
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraAppendHObject0 = cross1;

                        if (MessageBox.Show("确认保存为\"基准位置\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                        {
                            MCattlePenParam.ST_Row = Math.Round(row.D, 1);
                            MCattlePenParam.ST_Column = Math.Round(column.D, 1);
                            MessageBox.Show("设为基准成功", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    else
                    {
                        CameraAppendHMessage0 = new HMsgEntry($"NG", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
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
        void ExecuteFindShapeModelCommand()
        {
            try
            {
                if (CameraImage0 != null)
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HOperatorSet.GenRectangle1(out var rec1, MCattlePenParam.Rec1Row1, MCattlePenParam.Rec1Column1, MCattlePenParam.Rec1Row2, MCattlePenParam.Rec1Column2);
                    HOperatorSet.ReduceDomain(mImage, rec1, out var imageReduced);
                    var r = findShapeModel(imageReduced, MCattlePenParam, out var row, out var column, out var angle, out var score, out var xldSelected);
                    imageReduced.Dispose();
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                    CameraAppendHObject0 = rec1;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraAppendHObject0 = xldSelected;
                        CameraAppendHMessage0 = new HMsgEntry($"分数:{score.D * 100:f0}\n角度:{angle.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        CameraAppendHMessage0 = new HMsgEntry($"NG", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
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
        void ExecuteOpenFileCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "shm files (*.shm)|*.shm";
            if (openFileDialog.ShowDialog() == true)
            {
                MCattlePenParam.FileName = openFileDialog.FileName;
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
        void ExecuteDrawRegionCommand()
        {
            if (CameraImage0 != null)
            {
                if (MessageBox.Show("确认重画\"焊点范围\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        IsDrawing = true;
                        var roi = (ROIRectangle1)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE1);
                        IsDrawing = false;
                        if (!isClosing)
                        {
                            MCattlePenParam.RecRow1 = roi.row1;
                            MCattlePenParam.RecColumn1 = roi.col1;
                            MCattlePenParam.RecRow2 = roi.row2;
                            MCattlePenParam.RecColumn2 = roi.col2;
                            CameraAppendHObject0 = null;
                            CameraAppendHMessage0 = null;
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                            CameraAppendHObject0 = roi.getRegion();

                            if (MCattlePenParam.ST_Mode == 0)
                            {
                                HOperatorSet.GetImageSize(CameraImage0, out var width, out var height);
                                HTuple row = height / 2;
                                HTuple column = width / 2;
                                MCattlePenParam.ST_Row = Math.Round(row.D, 1);
                                MCattlePenParam.ST_Column = Math.Round(column.D, 1);

                                HOperatorSet.GenCrossContourXld(out var cross1, row, column, 24, 0);
                                CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                CameraAppendHObject0 = cross1;
                            }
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
        void ExecuteOperateCommandCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    {
                        try
                        {
                            string jsonString = JsonConvert.SerializeObject(MCattlePenParam, Formatting.Indented);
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
                MCattlePenParam = JsonConvert.DeserializeObject<CattlePenParam>(jsonString);
                var _image = parameters.GetValue<HObject>("Image");
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    Task.Run(() => {
                        Thread.Sleep(100);
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() => {
                            CameraImage0 = new HImage(mImage.CopyObj(1, -1));

                            CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                            HOperatorSet.GenRectangle1(out var rec1, MCattlePenParam.RecRow1, MCattlePenParam.RecColumn1, MCattlePenParam.RecRow2, MCattlePenParam.RecColumn2);
                            CameraAppendHObject0 = rec1;

                            HOperatorSet.GenCrossContourXld(out var cross1, MCattlePenParam.ST_Row, MCattlePenParam.ST_Column, 24, 0);
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            CameraAppendHObject0 = cross1;

                        }));
                    });

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                MCattlePenParam = new CattlePenParam
                {
                    ST_Row = 1,
                    ST_Column = 1,
                    RecRow1 = 1,
                    RecColumn1 = 1,
                    RecRow2 = 100,
                    RecColumn2 = 100,
                    NumLevels = 0,
                    AngleStart = -10,
                    AngleEnd = 10,
                    FileName = "",
                    MinScore = 0.7,
                    ST_Mode = 0,
                };
            }

        }
        #endregion
        #region 构造函数
        public FunctionCattlePenDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "焊点范围功能";
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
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
        private bool findShapeModel(HObject img, CattlePenParam cattlePenParam, out HTuple hv_Row, out HTuple hv_Column, out HTuple hv_Angle, out HTuple hv_Score, out HObject ho_SelectedRegion)
        {
            HOperatorSet.ReadShapeModel(cattlePenParam.FileName, out var hv_ModelID);
            HOperatorSet.FindShapeModel(img, hv_ModelID, (new HTuple(cattlePenParam.AngleStart)).TupleRad()
                , (new HTuple(cattlePenParam.AngleEnd - cattlePenParam.AngleStart)).TupleRad(), cattlePenParam.MinScore, 1, 0.5, "least_squares", (new HTuple(cattlePenParam.NumLevels)).TupleConcat(
                1), 0.75, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
            HOperatorSet.ClearShapeModel(hv_ModelID);
            if (hv_Score.Length > 0)
            {
                HOperatorSet.ReadContourXldDxf(out var ModelContours, cattlePenParam.FileName.Replace(".shm", ".dxf"), new HTuple(), new HTuple(), out var hv_DxfStatus);
                HTuple HomMat2D;
                HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_Row, hv_Column, hv_Angle, out HomMat2D);
                HObject TransContours;
                HOperatorSet.AffineTransContourXld(ModelContours, out var contoursAffineTrans, HomMat2D);
                HOperatorSet.GenRegionContourXld(contoursAffineTrans, out ho_SelectedRegion, "margin");

                ModelContours.Dispose();
                contoursAffineTrans.Dispose();
                return true;
            }
            else
            {
                hv_Row = new HTuple(0);
                hv_Column = new HTuple(0);
                hv_Angle = new HTuple(0);
                hv_Score = new HTuple(0);
                HOperatorSet.GenEmptyObj(out ho_SelectedRegion);
                return false;
            }
        }
        #endregion
    }
}
