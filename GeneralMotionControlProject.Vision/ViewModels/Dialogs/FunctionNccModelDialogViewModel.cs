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
    public class FunctionNccModelDialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        private HTuple hv_ModelID;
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
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private GenNccModelParam mGenNccModelParam;
        public GenNccModelParam MGenNccModelParam
        {
            get { return mGenNccModelParam; }
            set { SetProperty(ref mGenNccModelParam, value); }
        }
        private NccModelParamDisp mNccModelParamDisp;
        public NccModelParamDisp MNccModelParamDisp
        {
            get { return mNccModelParamDisp; }
            set { SetProperty(ref mNccModelParamDisp, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand retateImageCommand;
        public DelegateCommand RetateImageCommand =>
            retateImageCommand ?? (retateImageCommand = new DelegateCommand(ExecuteRetateImageCommand));
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand createNccModelCommand;
        public DelegateCommand CreateNccModelCommand =>
            createNccModelCommand ?? (createNccModelCommand = new DelegateCommand(ExecuteCreateNccModelCommand));
        private DelegateCommand saveNccModelCommand;
        public DelegateCommand SaveNccModelCommand =>
            saveNccModelCommand ?? (saveNccModelCommand = new DelegateCommand(ExecuteSaveNccModelCommand));
        private DelegateCommand openFileCommand;
        public DelegateCommand OpenFileCommand =>
            openFileCommand ?? (openFileCommand = new DelegateCommand(ExecuteOpenFileCommand));
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));
        private DelegateCommand createROICommand;
        public DelegateCommand CreateROICommand =>
            createROICommand ?? (createROICommand = new DelegateCommand(ExecuteCreateROICommand));
        private DelegateCommand clearNccModelCommand;
        public DelegateCommand ClearNccModelCommand =>
            clearNccModelCommand ?? (clearNccModelCommand = new DelegateCommand(ExecuteClearNccModelCommand));
        private DelegateCommand finishNccModelCommand;
        public DelegateCommand FinishNccModelCommand =>
            finishNccModelCommand ?? (finishNccModelCommand = new DelegateCommand(ExecuteFinishNccModelCommand));

        void ExecuteFinishNccModelCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    HObject TemplateImage;
                    HOperatorSet.ReduceDomain(CameraImage0, _region, out TemplateImage);
                    HOperatorSet.CreateNccModel(TemplateImage, "auto", (new HTuple(MGenNccModelParam.AngleStart)).TupleRad()
                            , (new HTuple(MGenNccModelParam.AngleEnd - MGenNccModelParam.AngleStart)).TupleRad(), "auto", "use_polarity", out hv_ModelID);
                    HOperatorSet.AreaCenter(_region, out var hv_ModelRegionArea, out var hv_RefRow, out var hv_RefColumn);
                    HOperatorSet.GenCrossContourXld(out var ho_TransContours, hv_RefRow, hv_RefColumn, 20, 0.0);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    CameraAppendHObject0 = ho_TransContours;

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
        void ExecuteClearNccModelCommand()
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

                            MNccModelParamDisp.Rec1Row1 = Math.Round(row1.D, 0);
                            MNccModelParamDisp.Rec1Column1 = Math.Round(column1.D, 0);
                            MNccModelParamDisp.Rec1Row2 = Math.Round(row2.D, 0);
                            MNccModelParamDisp.Rec1Column2 = Math.Round(column2.D, 0);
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
                    var MNccModelParam = new NccModelParam
                    {
                        NumLevels = MNccModelParamDisp.NumLevels,
                        AngleStart = MNccModelParamDisp.AngleStart,
                        AngleEnd = MNccModelParamDisp.AngleEnd,
                        FileName = MNccModelParamDisp.FileName,
                        MinScore = MNccModelParamDisp.MinScore,
                        Rec1Row1 = MNccModelParamDisp.Rec1Row1,
                        Rec1Column1 = MNccModelParamDisp.Rec1Column1,
                        Rec1Row2 = MNccModelParamDisp.Rec1Row2,
                        Rec1Column2 = MNccModelParamDisp.Rec1Column2,
                    };
                    HTuple row = new HTuple(0), column = new HTuple(0), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    HObject region, maxRegion;
                    HOperatorSet.GenEmptyObj(out region);
                    HOperatorSet.GenEmptyObj(out maxRegion);
                    var r = mVisionFunctions.FunDictionary["NccModel"].Run(ref mImage, JsonConvert.SerializeObject(MNccModelParam, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    HOperatorSet.GenRectangle1(out var rec1, MNccModelParam.Rec1Row1, MNccModelParam.Rec1Column1, MNccModelParam.Rec1Row2, MNccModelParam.Rec1Column2);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                    CameraAppendHObject0 = rec1;
                    if (r)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        HOperatorSet.GenCrossContourXld(out var cross, row, column, 24, angle);
                        CameraAppendHObject0 = cross;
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
        void ExecuteOpenFileCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "ncm files (*.ncm)|*.ncm";
            if (openFileDialog.ShowDialog() == true)
            {
                MNccModelParamDisp.FileName = openFileDialog.FileName;
            }
        }

        void ExecuteSaveNccModelCommand()
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                //saveFileDialog1.InitialDirectory = @"C:\";
                saveFileDialog1.Title = "Save ncm Files";
                saveFileDialog1.CheckFileExists = false;
                saveFileDialog1.CheckPathExists = true;
                saveFileDialog1.DefaultExt = "shm";
                saveFileDialog1.Filter = "ncm files (*.ncm)|*.ncm|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;
                if (saveFileDialog1.ShowDialog() == true)
                {
                    HOperatorSet.WriteNccModel(hv_ModelID, saveFileDialog1.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteCreateNccModelCommand()
        {
            if (CameraImage0 != null)
            {
                try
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
                            var MShapeModelParam = new NccModelParam
                            {
                                NumLevels = MNccModelParamDisp.NumLevels,
                                AngleStart = MNccModelParamDisp.AngleStart,
                                AngleEnd = MNccModelParamDisp.AngleEnd,
                                FileName = MNccModelParamDisp.FileName,
                                MinScore = MNccModelParamDisp.MinScore,
                                Rec1Row1 = MNccModelParamDisp.Rec1Row1,
                                Rec1Column1 = MNccModelParamDisp.Rec1Column1,
                                Rec1Row2 = MNccModelParamDisp.Rec1Row2,
                                Rec1Column2 = MNccModelParamDisp.Rec1Column2,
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
                    HOperatorSet.ClearNccModel(hv_ModelID);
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
                var MNccModelParam = JsonConvert.DeserializeObject<NccModelParam>(jsonString);
                MNccModelParamDisp = new NccModelParamDisp
                {
                    NumLevels = MNccModelParam.NumLevels,
                    AngleStart = MNccModelParam.AngleStart,
                    AngleEnd = MNccModelParam.AngleEnd,
                    FileName = MNccModelParam.FileName,
                    MinScore = MNccModelParam.MinScore,
                    Rec1Row1 = MNccModelParam.Rec1Row1,
                    Rec1Column1 = MNccModelParam.Rec1Column1,
                    Rec1Row2 = MNccModelParam.Rec1Row2,
                    Rec1Column2 = MNccModelParam.Rec1Column2,
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                var MNccModelParam = new NccModelParam();
                MNccModelParam.NumLevels = 0;
                MNccModelParam.AngleStart = -10;
                MNccModelParam.AngleEnd = 10;
                MNccModelParam.FileName = "";
                MNccModelParam.MinScore = 0.5;
                MNccModelParamDisp = new NccModelParamDisp
                {
                    NumLevels = MNccModelParam.NumLevels,
                    AngleStart = MNccModelParam.AngleStart,
                    AngleEnd = MNccModelParam.AngleEnd,
                    FileName = MNccModelParam.FileName,
                    MinScore = MNccModelParam.MinScore
                };
            }
        }
        #endregion
        #region 构造函数
        public FunctionNccModelDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "Ncc模板识别功能";
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            HOperatorSet.GenEmptyRegion(out _region);
            MGenNccModelParam = new GenNccModelParam
            {
                AngleStart = -10,
                AngleEnd = 10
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

    }
}
