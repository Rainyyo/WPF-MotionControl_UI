using GeneralMotionControlProject.WPF.Models;
using HalconDotNet;
using Microsoft.Win32;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.Calibs
{
    public class TopMoveCamera3DCalibViewModel : BindableBase
    {
        #region 变量
        private bool IsClosing = false;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private HTuple ToolInCamPose = new HTuple();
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
        private string cameraParameterFileName;
        public string CameraParameterFileName
        {
            get { return cameraParameterFileName; }
            set { SetProperty(ref cameraParameterFileName, value); }
        }
        private double calibrationPlateThickness;
        public double CalibrationPlateThickness
        {
            get { return calibrationPlateThickness; }
            set { SetProperty(ref calibrationPlateThickness, value); }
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
        private string pointsFileName;
        public string PointsFileName
        {
            get { return pointsFileName; }
            set { SetProperty(ref pointsFileName, value); }
        }
        private string doneResultStr;
        public string DoneResultStr
        {
            get { return doneResultStr; }
            set { SetProperty(ref doneResultStr, value); }
        }
        private double translationalRootMeanSquareError;
        public double TranslationalRootMeanSquareError
        {
            get { return translationalRootMeanSquareError; }
            set { SetProperty(ref translationalRootMeanSquareError, value); }
        }
        private double rotationalRootMeanSquareError;
        public double RotationalRootMeanSquareError
        {
            get { return rotationalRootMeanSquareError; }
            set { SetProperty(ref rotationalRootMeanSquareError, value); }
        }
        private double translationalMaximumError;
        public double TranslationalMaximumError
        {
            get { return translationalMaximumError; }
            set { SetProperty(ref translationalMaximumError, value); }
        }
        private double rotationalMaximumError;
        public double RotationalMaximumError
        {
            get { return rotationalMaximumError; }
            set { SetProperty(ref rotationalMaximumError, value); }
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

        void ExecuteSaveParamToDiskCommand()
        {
            if (ToolInCamPose.TupleLength() > 0)
            {
                Microsoft.Win32.SaveFileDialog saveFileDialog1 = new Microsoft.Win32.SaveFileDialog();
                saveFileDialog1.Title = "Save dat Files";
                saveFileDialog1.CheckFileExists = false;
                saveFileDialog1.CheckPathExists = true;
                saveFileDialog1.DefaultExt = "dat";
                saveFileDialog1.Filter = "dat files (*.dat)|*.dat|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;
                if (saveFileDialog1.ShowDialog() == true)
                {
                    HOperatorSet.WritePose(ToolInCamPose, saveFileDialog1.FileName);
                    System.Windows.MessageBox.Show("参数保存完成", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else 
            {
                System.Windows.MessageBox.Show("请先执行标定", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        async void ExecuteStartCalibCommand()
        {
            if (!string.IsNullOrEmpty(CalibrationPlateFileName) && !string.IsNullOrEmpty(CameraParameterFileName) && !string.IsNullOrEmpty(PointsFileName))
            {
                IsBusy = true;
                ToolInCamPose = new HTuple();
                DoneResultStr = string.Empty;
                TranslationalRootMeanSquareError = 0;
                RotationalRootMeanSquareError = 0;
                TranslationalMaximumError = 0;
                RotationalMaximumError = 0;
                DonePosX = 0;
                DonePosY = 0;
                DonePosZ = 0;
                DonePosRoll = 0;
                DonePitch = 0;
                DoneYaw = 0;
                try
                {
                    var bmpFiles = Directory.GetFiles(ImageDirectoryPath, "*.bmp");
                    var jpgFiles = Directory.GetFiles(ImageDirectoryPath, "*.jpg");
                    // 合并到一个数组
                    var imgFilesList = bmpFiles.Concat(jpgFiles).ToList();
                 
                    HTuple CalibDataID = new HTuple();
                    HOperatorSet.CreateCalibData("hand_eye_scara_moving_cam", 1, 1, out CalibDataID);
                    HOperatorSet.ReadCamPar(CameraParameterFileName, out var cameraParam);
                    HOperatorSet.SetCalibDataCamParam(CalibDataID, 0, new HTuple(), cameraParam);
                    HOperatorSet.SetCalibDataCalibObject(CalibDataID, 0, CalibrationPlateFileName);
                    HOperatorSet.SetCalibData(CalibDataID, "model", "general", "optimization_method", "nonlinear");
                    using var reader = new StreamReader(PointsFileName, Encoding.UTF8);
                    _ = reader.ReadLine();//第一行
                    int hv_I = 0;
                    while (!reader.EndOfStream)
                    {
                        if (IsClosing)
                        {
                            return;
                        }
                        string line = reader.ReadLine();
                        var values = line.Split(',');
                        var _file = imgFilesList.FirstOrDefault(x => x.Contains(values[6]));
                        if (_file != null)
                        {
                            HOperatorSet.ReadImage(out var ho_Image, _file);
                            HOperatorSet.CountChannels(ho_Image, out HTuple channels);
                            if (channels.I > 1)
                            {
                                HOperatorSet.Rgb1ToGray(ho_Image, out var grayImage);
                                HOperatorSet.FindCalibObject(grayImage, CalibDataID, 0, 0, hv_I, new HTuple(), new HTuple());
                                grayImage.Dispose();
                            }
                            else
                            {
                                HOperatorSet.FindCalibObject(ho_Image, CalibDataID, 0, 0, hv_I, new HTuple(), new HTuple());
                            }

                            
                            HOperatorSet.GetCalibDataObservContours(out var ho_Caltab, CalibDataID, "caltab", 0, 0, hv_I);
                            var _X = double.Parse(values[1]) / 1000;
                            var _Y = double.Parse(values[2]) / 1000;
                            var _Deg = double.Parse(values[3]);
                            HOperatorSet.CreatePose(_X, _Y, 0, 0, 0, _Deg, "Rp+T", "gba", "point", out var hv_ToolInBasePose);
                            HOperatorSet.SetCalibData(CalibDataID, "tool", hv_I, "tool_in_base_pose", hv_ToolInBasePose);
                            CameraImage0 = new HImage(ho_Image);
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            CameraAppendHObject0 = ho_Caltab;
                            await Task.Delay(200);
                        }
                        hv_I++;
                    }
                    HOperatorSet.CalibrateHandEye(CalibDataID, out var hv_Errors);
                    HOperatorSet.GetCalibData(CalibDataID, "camera", 0, "tool_in_cam_pose", out ToolInCamPose);
                    HOperatorSet.ClearCalibData(CalibDataID);

                    DoneResultStr = "标定成功";
                    TranslationalRootMeanSquareError = hv_Errors.TupleSelect(0).D * 1000;
                    RotationalRootMeanSquareError = hv_Errors.TupleSelect(1).D;
                    TranslationalMaximumError = hv_Errors.TupleSelect(2).D * 1000;
                    RotationalMaximumError = hv_Errors.TupleSelect(3).D;
                    DonePosX = ToolInCamPose.TupleSelect(0).D * 1000;
                    DonePosY = ToolInCamPose.TupleSelect(1).D * 1000;
                    DonePosZ = ToolInCamPose.TupleSelect(2).D * 1000;
                    DonePosRoll = ToolInCamPose.TupleSelect(3).D;
                    DonePitch = ToolInCamPose.TupleSelect(4).D;
                    DoneYaw = ToolInCamPose.TupleSelect(5).D;
                }
                catch (Exception ex)
                {
                    logger.Error(ex.Message);
                    System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                { 
                    IsBusy = false;
                }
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
                    foreach (var file in allFiles)
                    {
                        ImageList.Add(new ImageFile()
                        {
                            FileName = Path.GetFileName(file),
                            FullFileName = file
                        });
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
                case "CameraParameter":
                    {
                        Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
                        openFileDialog.Filter = "dat files (*.dat)|*.dat";
                        if (openFileDialog.ShowDialog() == true)
                        {
                            CameraParameterFileName = openFileDialog.FileName;
                        }
                    }
                    break;
                case "Points":
                    {
                        Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
                        openFileDialog.Filter = "csv files (*.csv)|*.csv";
                        if (openFileDialog.ShowDialog() == true)
                        {
                            PointsFileName = openFileDialog.FileName;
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
            CameraImage0 = null;
        }
        public void EntranceAction()
        {
            IsClosing = false;
            CurrentIndex = 0;
            CalibrationPlateFileName = string.Empty;
            CameraParameterFileName = string.Empty;
            CalibrationPlateThickness = 3;
            ImageList.Clear();
            ImageDirectoryPath = string.Empty;
            PointsFileName = string.Empty;
            DoneResultStr = string.Empty;
            TranslationalRootMeanSquareError = 0;
            RotationalRootMeanSquareError = 0;
            TranslationalMaximumError = 0;
            RotationalMaximumError = 0;
            DonePosX = 0;
            DonePosY = 0;
            DonePosZ = 0;
            DonePosRoll = 0;
            DonePitch = 0;
            DoneYaw = 0;
            ToolInCamPose = new HTuple();
        }
        #endregion
        #region 构造函数
        public TopMoveCamera3DCalibViewModel(IContainerProvider _containerProvider)
        {
            Steps = new ObservableCollection<StepItemDisp>
            {
                new StepItemDisp { Title = "预设参数", Index = 0, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "选择图片", Index = 1, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "标定", Index = 2, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "完成", Index = 3, IsCompleted = false, IsCurrent = false },
            };
            ImageList = new ObservableCollection<ImageFile>();
            CurrentIndex = 0;
            CalibrationPlateFileName = string.Empty;
            CameraParameterFileName = string.Empty;
            CalibrationPlateThickness = 3;
            ImageDirectoryPath = string.Empty;
            PointsFileName = string.Empty;
            DoneResultStr = string.Empty;
        }
        #endregion
    }
}
