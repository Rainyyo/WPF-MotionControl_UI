using GeneralMotionControlProject.WPF.Models;
using HalconDotNet;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.Calibs
{
    public class CameraParamCalibViewModel : BindableBase
    {
        #region 变量
        private bool IsClosing = false;
        private HTuple CamParam = new HTuple(), CamPose = new HTuple();
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        #endregion
        #region 属性
        private ObservableCollection<StepItemDisp> steps;
        public ObservableCollection<StepItemDisp> Steps
        {
            get { return steps; }
            set { SetProperty(ref steps, value); }
        }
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
        private int currentIndex;
        public int CurrentIndex
        {
            get { return currentIndex; }
            set { SetProperty(ref currentIndex, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private string calibrationPlateFileName;
        public string CalibrationPlateFileName
        {
            get { return calibrationPlateFileName; }
            set { SetProperty(ref calibrationPlateFileName, value); }
        }
        private double preFocus;
        public double PreFocus
        {
            get { return preFocus; }
            set { SetProperty(ref preFocus, value); }
        }
        private double preSxy;
        public double PreSxy
        {
            get { return preSxy; }
            set { SetProperty(ref preSxy, value); }
        }
        private int preImageWidth;
        public int PreImageWidth
        {
            get { return preImageWidth; }
            set { SetProperty(ref preImageWidth, value); }
        }
        private int preImageHeight;
        public int PreImageHeight
        {
            get { return preImageHeight; }
            set { SetProperty(ref preImageHeight, value); }
        }
        private string imageDirectoryPath;
        public string ImageDirectoryPath
        {
            get { return imageDirectoryPath; }
            set { SetProperty(ref imageDirectoryPath, value); }
        }
        private ObservableCollection<ImageFile> imageList;
        public ObservableCollection<ImageFile> ImageList
        {
            get { return imageList; }
            set { SetProperty(ref imageList, value); }
        }
        private double calibrationPlateThickness;
        public double CalibrationPlateThickness
        {
            get { return calibrationPlateThickness; }
            set { SetProperty(ref calibrationPlateThickness, value); }
        }
        private string doneResultStr;
        public string DoneResultStr
        {
            get { return doneResultStr; }
            set { SetProperty(ref doneResultStr, value); }
        }
        private double doneAverageError;
        public double DoneAverageError
        {
            get { return doneAverageError; }
            set { SetProperty(ref doneAverageError, value); }
        }
        private double doneSx;
        public double DoneSx
        {
            get { return doneSx; }
            set { SetProperty(ref doneSx, value); }
        }
        private double doneSy;
        public double DoneSy
        {
            get { return doneSy; }
            set { SetProperty(ref doneSy, value); }
        }
        private double doneFocus;
        public double DoneFocus
        {
            get { return doneFocus; }
            set { SetProperty(ref doneFocus, value); }
        }
        private double doneKappa;
        public double DoneKappa
        {
            get { return doneKappa; }
            set { SetProperty(ref doneKappa, value); }
        }
        private double doneCenterX;
        public double DoneCenterX
        {
            get { return doneCenterX; }
            set { SetProperty(ref doneCenterX, value); }
        }
        private double doneCenterY;
        public double DoneCenterY
        {
            get { return doneCenterY; }
            set { SetProperty(ref doneCenterY, value); }
        }
        private double doneImageWidth;
        public double DoneImageWidth
        {
            get { return doneImageWidth; }
            set { SetProperty(ref doneImageWidth, value); }
        }
        private double doneImageHeight;
        public double DoneImageHeight
        {
            get { return doneImageHeight; }
            set { SetProperty(ref doneImageHeight, value); }
        }
        private double donePosX;
        public double DonePosX
        {
            get { return donePosX; }
            set { SetProperty(ref donePosX, value); }
        }
        private double donePosY;
        public double DonePosY
        {
            get { return donePosY; }
            set { SetProperty(ref donePosY, value); }
        }
        private double donePosZ;
        public double DonePosZ
        {
            get { return donePosZ; }
            set { SetProperty(ref donePosZ, value); }
        }
        private double donePosRoll;
        public double DonePosRoll
        {
            get { return donePosRoll; }
            set { SetProperty(ref donePosRoll, value); }
        }
        private double donePitch;
        public double DonePitch
        {
            get { return donePitch; }
            set { SetProperty(ref donePitch, value); }
        }
        private double doneYaw;
        public double DoneYaw
        {
            get { return doneYaw; }
            set { SetProperty(ref doneYaw, value); }
        }
        private int imageListSelectedIndex;
        public int ImageListSelectedIndex
        {
            get { return imageListSelectedIndex; }
            set { SetProperty(ref imageListSelectedIndex, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand<object> naviCommand;
        public DelegateCommand<object> NaviCommand =>
            naviCommand ?? (naviCommand = new DelegateCommand<object>(ExecuteNaviCommand));
        private DelegateCommand<object> openFileCommand;
        public DelegateCommand<object> OpenFileCommand =>
            openFileCommand ?? (openFileCommand = new DelegateCommand<object>(ExecuteOpenFileCommand));
        private DelegateCommand openDirectoryCommand;
        public DelegateCommand OpenDirectoryCommand =>
            openDirectoryCommand ?? (openDirectoryCommand = new DelegateCommand(ExecuteOpenDirectoryCommand));
        private DelegateCommand<object> selectImageCommand;
        public DelegateCommand<object> SelectImageCommand =>
            selectImageCommand ?? (selectImageCommand = new DelegateCommand<object>(ExecuteSelectImageCommand));
        private DelegateCommand startCalibCommand;
        public DelegateCommand StartCalibCommand =>
            startCalibCommand ?? (startCalibCommand = new DelegateCommand(ExecuteStartCalibCommand));
        private DelegateCommand saveParamToDiskCommand;
        public DelegateCommand SaveParamToDiskCommand =>
            saveParamToDiskCommand ?? (saveParamToDiskCommand = new DelegateCommand(ExecuteSaveParamToDiskCommand));
        private DelegateCommand<object> imageListComboBoxSelectionChangedCommand;
        public DelegateCommand<object> ImageListComboBoxSelectionChangedCommand =>
            imageListComboBoxSelectionChangedCommand ?? (imageListComboBoxSelectionChangedCommand = new DelegateCommand<object>(ExecuteImageListComboBoxSelectionChangedCommand));

        void ExecuteImageListComboBoxSelectionChangedCommand(object obj)
        {
            if (obj is ImageFile display)
            {
                HOperatorSet.ReadImage(out var image, display.FullFileName);
                CameraImage0 = new HImage(image);
            }
        }
        void ExecuteSaveParamToDiskCommand()
        {
            if (CamParam.TupleLength() > 0 && CamPose.TupleLength() > 0)
            {
                try
                {
                    using (var fbd = new FolderBrowserDialog())
                    {
                        DialogResult result = fbd.ShowDialog();
                        if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                        {
                            HOperatorSet.WriteCamPar(CamParam, Path.Combine(fbd.SelectedPath, "camera_parameters.dat"));
                            HOperatorSet.WritePose(CamPose, Path.Combine(fbd.SelectedPath, "camera_pose.dat"));
                            System.Windows.MessageBox.Show("参数保存完成", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }

                }
                catch (Exception ex)
                {
                    logger.Error(ex.Message);
                    System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else 
            {
                System.Windows.MessageBox.Show("请先执行标定", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
        async void ExecuteStartCalibCommand()
        {
            if (ImageList.Count >= 6)//Plate with hexagonally arranged marks: At least 6 images
            {
                if (!string.IsNullOrEmpty(CalibrationPlateFileName))
                {
                    IsBusy = true;
                    HTuple CalibDataID = new HTuple();
                    DoneResultStr = string.Empty;
                    DoneAverageError = 0;
                    DoneSx = 0;
                    DoneSy = 0;
                    DoneFocus = 0;
                    DoneKappa = 0;
                    DoneCenterX = 0;
                    DoneCenterY = 0;
                    DoneImageWidth = 0;
                    DoneImageHeight = 0;
                    DonePosX = 0;
                    DonePosY = 0;
                    DonePosZ = 0;
                    DonePosRoll = 0;
                    DonePitch = 0;
                    DoneYaw = 0;
                    try
                    {
                        CalibDataID.Dispose();
                        HOperatorSet.CreateCalibData("calibration_object", 1, 1, out CalibDataID);
                        gen_cam_par_area_scan_division(PreFocus * 0.001, 0, PreSxy * 1e-6, PreSxy * 1e-6, PreImageWidth / 2.0, PreImageHeight / 2.0, PreImageWidth,
                            PreImageHeight, out var hv_StartCamPar);
                        HOperatorSet.SetCalibDataCamParam(CalibDataID, 0, "area_scan_division", hv_StartCamPar);
                        HOperatorSet.SetCalibDataCalibObject(CalibDataID, 0, CalibrationPlateFileName);
                        int hv_I = 1;
                        foreach (var img in ImageList)
                        {
                            if (IsClosing)
                            {
                                return;
                            }
                            HOperatorSet.ReadImage(out var ho_Image, img.FullFileName);
                            CameraImage0 = new HImage(ho_Image);
                            HOperatorSet.CountChannels(ho_Image,out HTuple channels);
                            if (channels.I > 1)
                            {
                                HOperatorSet.Rgb1ToGray(ho_Image,out var grayImage);
                                HOperatorSet.FindCalibObject(grayImage, CalibDataID, 0, 0, hv_I, new HTuple(), new HTuple());
                                grayImage.Dispose();
                            }
                            else
                            {
                                HOperatorSet.FindCalibObject(ho_Image, CalibDataID, 0, 0, hv_I, new HTuple(), new HTuple());
                            }
                            
                         
                            HOperatorSet.GetCalibDataObservContours(out var ho_Contours, CalibDataID, "marks",0, 0, hv_I);
                            hv_I++;
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("LineWidth", 1);
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            CameraAppendHObject0 = ho_Contours;
                            await Task.Delay(200);
                        }
                        HOperatorSet.CalibrateCameras(CalibDataID, out var hv_Errors);
                        HOperatorSet.GetCalibData(CalibDataID, "camera", 0, "params", out CamParam);
                        HOperatorSet.GetCalibData(CalibDataID, "calib_obj_pose", (new HTuple(0)).TupleConcat(ImageList[ImageListSelectedIndex].Index), "pose", out var hv_CamPose);
                        HOperatorSet.SetOriginPose(hv_CamPose, 0, 0, CalibrationPlateThickness * 0.001, out CamPose);
                        DoneResultStr = "标定成功";
                        DoneAverageError = hv_Errors.D;
                        DoneFocus = CamParam.TupleSelect(1).D * 1000;
                        DoneKappa = CamParam.TupleSelect(2).D;
                        DoneSx = CamParam.TupleSelect(3).D * 1e6;
                        DoneSy = CamParam.TupleSelect(4).D * 1e6;
                        DoneCenterX = CamParam.TupleSelect(5).D;
                        DoneCenterY = CamParam.TupleSelect(6).D;
                        DoneImageWidth = CamParam.TupleSelect(7).D;
                        DoneImageHeight = CamParam.TupleSelect(8).D;

                        DonePosX = CamPose.TupleSelect(0).D * 1000;
                        DonePosY = CamPose.TupleSelect(1).D * 1000;
                        DonePosZ = CamPose.TupleSelect(2).D * 1000;
                        DonePosRoll = CamPose.TupleSelect(3).D;
                        DonePitch = CamPose.TupleSelect(4).D;
                        DoneYaw = CamPose.TupleSelect(5).D;

                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    finally
                    {
                        HOperatorSet.ClearCalibData(CalibDataID);
                        IsBusy = false;
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("标定板文件为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                System.Windows.MessageBox.Show("图片少于6张", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteSelectImageCommand(object obj)
        {
            if (obj is ImageFile imgfile)
            {
                HOperatorSet.ReadImage(out var image, imgfile.FullFileName);
                CameraImage0 = new HImage(image);
            }
        }
        void ExecuteOpenDirectoryCommand()
        {
            using (var fbd = new FolderBrowserDialog())
            {
                DialogResult result = fbd.ShowDialog();
                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    ImageDirectoryPath = fbd.SelectedPath;
                    var bmpFiles = Directory.GetFiles(fbd.SelectedPath, "*.bmp");
                    var jpgFiles = Directory.GetFiles(fbd.SelectedPath, "*.jpg");

                    // 合并到一个数组
                    var allFiles = bmpFiles.Concat(jpgFiles).OrderBy(f => File.GetLastWriteTime(f))
                               .ToArray();
                    ImageList.Clear();
                    int _index = 1;
                    foreach (var file in allFiles)
                    {
                        ImageList.Add(new ImageFile()
                        {
                            Index = _index++,
                            FileName = Path.GetFileName(file),
                            FullFileName = file
                        });
                    }
                    if (ImageList.Count > 0)
                    {
                        ImageListSelectedIndex = 0;
                    }
                }
            }
        }
        void ExecuteOpenFileCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "CalibrationPlate":
                    {
                        Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
                        openFileDialog.Filter = "cpd files (*.cpd)|*.cpd";
                        if (openFileDialog.ShowDialog() == true)
                        {
                            CalibrationPlateFileName = openFileDialog.FileName;
                        }
                    }
                    break;
                default:
                    break;
            }
        }
        void ExecuteNaviCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "Back":
                    {
                        if (CurrentIndex > 0)
                        {
                            CurrentIndex--;
                        }
                    }
                    break;
                case "Next":
                    {
                        if (CurrentIndex < Steps.Count - 1)
                        {
                            CurrentIndex++;
                        }
                    }
                    break;
                default:
                    break;
            }
            foreach (var step in Steps)
            {
                step.IsCurrent = step.Index == CurrentIndex;
                if (step.Index < CurrentIndex)
                {
                    step.IsCompleted = true;
                }
                else
                {
                    step.IsCompleted = false;
                }
            }
        }
        #endregion
        #region 导航
        public void ExitAciton()
        {
            IsClosing = true;
            ImageList.Clear();

            CameraImage0 = null;
            CameraAppendHObject0 = null;
        }
        public void EntranceAction()
        {
            CalibrationPlateFileName = string.Empty;
            ImageDirectoryPath = string.Empty;
            PreFocus = 16;
            PreSxy = 2.4;
            PreImageWidth = 5472;
            PreImageHeight = 3648;
            CalibrationPlateThickness = 3;

            DoneResultStr = string.Empty;
            DoneAverageError = 0;
            DoneSx = 0;
            DoneSy = 0;
            DoneFocus = 0;
            DoneKappa = 0;
            DoneCenterX = 0;
            DoneCenterY = 0;
            DoneImageWidth = 0;
            DoneImageHeight = 0;
            DonePosX = 0;
            DonePosY = 0;
            DonePosZ = 0;
            DonePosRoll = 0;
            DonePitch = 0;
            DoneYaw = 0;

            IsClosing = false;
        }
        #endregion
        #region 构造函数
        public CameraParamCalibViewModel(IContainerProvider _containerProvider)
        {
            IsDrawing = false;
            IsBusy = false;
            ImageList = new ObservableCollection<ImageFile>();
            Steps = new ObservableCollection<StepItemDisp>
            {
                new StepItemDisp { Title = "预设参数", Index = 0, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "选择图片", Index = 1, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "标定", Index = 2, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "完成", Index = 3, IsCompleted = false, IsCurrent = false },
            };
            CalibrationPlateFileName = string.Empty;
            PreFocus = 16;
            PreSxy = 2.4;
            PreImageWidth = 5472;
            PreImageHeight = 3648;
            CalibrationPlateThickness = 3;

            DoneResultStr = string.Empty;
            DoneAverageError = 0;
            DoneSx = 0;
            DoneSy = 0;
            DoneFocus = 0;
            DoneKappa = 0;
            DoneCenterX = 0;
            DoneCenterY = 0;
            DoneImageWidth = 0;
            DoneImageHeight = 0;
            DonePosX = 0;
            DonePosY = 0;
            DonePosZ = 0;
            DonePosRoll = 0;
            DonePitch = 0;
            DoneYaw = 0;
        }
        #endregion
        #region 功能函数
        // Procedures 
        // Chapter: Calibration / Camera Parameters
        // Short Description: Generate a camera parameter tuple for an area scan camera with distortions modeled by the division model. 
        public void gen_cam_par_area_scan_division(HTuple hv_Focus, HTuple hv_Kappa, HTuple hv_Sx,
            HTuple hv_Sy, HTuple hv_Cx, HTuple hv_Cy, HTuple hv_ImageWidth, HTuple hv_ImageHeight,
            out HTuple hv_CameraParam)
        {
            // Local iconic variables 
            // Initialize local and output iconic variables 
            hv_CameraParam = new HTuple();
            //Generate a camera parameter tuple for an area scan camera
            //with distortions modeled by the division model.
            //
            hv_CameraParam.Dispose();
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_CameraParam = new HTuple();
                hv_CameraParam[0] = "area_scan_division";
                hv_CameraParam = hv_CameraParam.TupleConcat(hv_Focus, hv_Kappa, hv_Sx, hv_Sy, hv_Cx, hv_Cy, hv_ImageWidth, hv_ImageHeight);
            }
            return;
        }
        #endregion
    }
}
