using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.WPF.Models;
using HalconDotNet;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.Calibs
{
    public class TopMoveCameraNinePointsCalibViewModel : BindableBase
    {
        #region 变量
        private bool isClosing = false;
        private HTuple hv_ModelID;
        public IDrawROI drawROI = new DrawROI();
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private double shapemodel_row = 0, shapemodel_column = 0, shapemodel_angle = 0;
        private double offset_row = 0,offset_column = 0;
        private HTuple HomMat2DF, HomMat2D_RevF;
        private MPoint grabPoint, concidentPoint;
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
        private string imageDirectoryPath;
        public string ImageDirectoryPath
        {
            get { return imageDirectoryPath; }
            set { SetProperty(ref imageDirectoryPath, value); }
        }
        private string pointFilePath;
        public string PointFilePath
        {
            get { return pointFilePath; }
            set { SetProperty(ref pointFilePath, value); }
        }
        private ObservableCollection<ImageFile> imageList;
        public ObservableCollection<ImageFile> ImageList
        {
            get { return imageList; }
            set { SetProperty(ref imageList, value); }
        }
        private bool isUseAutoParam;
        public bool IsUseAutoParam
        {
            get { return isUseAutoParam; }
            set { SetProperty(ref isUseAutoParam, value); }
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
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private string messageStr;
        public string MessageStr
        {
            get { return messageStr; }
            set { SetProperty(ref messageStr, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand<object> naviCommand;
        public DelegateCommand<object> NaviCommand =>
            naviCommand ?? (naviCommand = new DelegateCommand<object>(ExecuteNaviCommand));
        private DelegateCommand openDirectoryCommand;
        public DelegateCommand OpenDirectoryCommand =>
            openDirectoryCommand ?? (openDirectoryCommand = new DelegateCommand(ExecuteOpenDirectoryCommand));
        private DelegateCommand generateExamplePointFileCommand;
        public DelegateCommand GenerateExamplePointFileCommand =>
            generateExamplePointFileCommand ?? (generateExamplePointFileCommand = new DelegateCommand(ExecuteGenerateExamplePointFileCommand));
        private DelegateCommand<object> openFileCommand;
        public DelegateCommand<object> OpenFileCommand =>
            openFileCommand ?? (openFileCommand = new DelegateCommand<object>(ExecuteOpenFileCommand));
        private DelegateCommand<object> selectImageCommand;
        public DelegateCommand<object> SelectImageCommand =>
            selectImageCommand ?? (selectImageCommand = new DelegateCommand<object>(ExecuteSelectImageCommand));
        private DelegateCommand createShapeModelCommand;
        public DelegateCommand CreateShapeModelCommand =>
            createShapeModelCommand ?? (createShapeModelCommand = new DelegateCommand(ExecuteCreateShapeModelCommand));
        private DelegateCommand findShapeModelCommand;
        public DelegateCommand FindShapeModelCommand =>
            findShapeModelCommand ?? (findShapeModelCommand = new DelegateCommand(ExecuteFindShapeModelCommand));
        private DelegateCommand startCalibCommand;
        public DelegateCommand StartCalibCommand =>
            startCalibCommand ?? (startCalibCommand = new DelegateCommand(ExecuteStartCalibCommand));
        private DelegateCommand createCenterPosCommand;
        public DelegateCommand CreateCenterPosCommand =>
            createCenterPosCommand ?? (createCenterPosCommand = new DelegateCommand(ExecuteCreateCenterPosCommand));
        private DelegateCommand saveParamToDiskCommand;
        public DelegateCommand SaveParamToDiskCommand =>
            saveParamToDiskCommand ?? (saveParamToDiskCommand = new DelegateCommand(ExecuteSaveParamToDiskCommand));

        void ExecuteSaveParamToDiskCommand()
        {
            if (grabPoint == null || concidentPoint == null || HomMat2DF == null || HomMat2D_RevF == null)
            {
                System.Windows.MessageBox.Show("请先执行标定", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    DialogResult result = fbd.ShowDialog();
                    if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                    {
                        HTuple GrabPoint = new HTuple();
                        GrabPoint[0] = grabPoint.X;
                        GrabPoint[1] = grabPoint.Y;
                        HTuple ConcidentPoint = new HTuple();
                        ConcidentPoint[0] = concidentPoint.X;
                        ConcidentPoint[1] = concidentPoint.Y;
                        HOperatorSet.WriteTuple(GrabPoint, Path.Combine(fbd.SelectedPath, "GrabPoint.tup"));
                        HOperatorSet.WriteTuple(ConcidentPoint, Path.Combine(fbd.SelectedPath, "ConcidentPoint.tup"));
                        HOperatorSet.WriteTuple(HomMat2DF, Path.Combine(fbd.SelectedPath, "CalibHomMat2D.tup"));
                        HOperatorSet.WriteTuple(HomMat2D_RevF, Path.Combine(fbd.SelectedPath, "CalibHomMat2D_Rev.tup"));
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
        void ExecuteCreateCenterPosCommand()
        {
            if (hv_ModelID == null)
            {
                System.Windows.MessageBox.Show("请先创建模板", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (shapemodel_row == 0 && shapemodel_column == 0 && shapemodel_angle == 0)
            {
                System.Windows.MessageBox.Show("请先识别模板", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                if (CameraImage0 != null)
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    IsDrawing = true;
                    ROICircle roi = (ROICircle)drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_CIRCLE);
                    IsDrawing = false;
                    if (!isClosing)
                    {
                        HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                        HTuple HomMat2D;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, shapemodel_row, shapemodel_column, shapemodel_angle, out HomMat2D);
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out var contoursAffineTrans, HomMat2D);


                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 3);
                        CameraAppendHObject0 = contoursAffineTrans;
                        ho_ModelContours.Dispose();

                        HOperatorSet.GenCrossContourXld(out var cross1, roi.midR, roi.midC, 36, 0);
                        CameraAppendHObject0 = cross1;

                        offset_row = Math.Round(roi.midR - shapemodel_row, 0);
                        offset_column = Math.Round(roi.midC - shapemodel_column, 0);
                        CameraAppendHMessage0 = new HMsgEntry($"△Row:{offset_row:f0}\n△Column:{offset_column:f0}", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        //D:\WORK\力德尔\CCS样机流水线\南通协诚\20230915\net6.0-windows\Camera\Calib\Right\images
        async void ExecuteStartCalibCommand()
        {
            MessageStr = string.Empty;
            if (ImageList.Count < 9)
            {
                System.Windows.MessageBox.Show("图片数量小于9张", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (hv_ModelID == null)
            {
                System.Windows.MessageBox.Show("请先创建模板", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(PointFilePath))
            {
                System.Windows.MessageBox.Show("请先选择点位文件", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            IsBusy = true;
            try
            {
                /*点位	X	Y	图片名称
拍照位	100	200	
重合位	120	220	
点1	0	0	CalibImage1.jpg
点2	5	0	CalibImage2.jpg
点3	5	5	CalibImage3.jpg
点4	0	5	CalibImage4.jpg
点5	-5	5	CalibImage5.jpg
点6	-5	0	CalibImage6.jpg
点7	-5	-5	CalibImage7.jpg
点8	0	-5	CalibImage8.jpg
点9	5	-5	CalibImage9.jpg

                 */
                using (var reader = new StreamReader(PointFilePath, Encoding.UTF8))
                {
                    _ = reader.ReadLine();//第一行
                    string line = reader.ReadLine();
                    var values = line.Split(',');
                    grabPoint = new MPoint
                    {
                        X = double.Parse(values[1]),
                        Y = double.Parse(values[2]),
                    };
                    line = reader.ReadLine();
                    values = line.Split(',');
                    concidentPoint = new MPoint
                    {
                        X = double.Parse(values[1]),
                        Y = double.Parse(values[2]),
                    };
                    List<MPoint> mPointsList = new List<MPoint>();
                    for (int i = 0; i < 9; i++)
                    {
                        line = reader.ReadLine();
                        values = line.Split(',');
                        mPointsList.Add(new MPoint
                        {
                            X = concidentPoint.X + double.Parse(values[1]) * -1,//相机移动，相当于相机不动，物体反向移动
                            Y = concidentPoint.Y + double.Parse(values[2]) * -1,
                            FileName = values[3]
                        });
                    }
                    foreach (var point in mPointsList)
                    {
                        var imageitem = ImageList.FirstOrDefault(x => x.FileName == point.FileName);
                        if (imageitem != null)
                        {
                            HOperatorSet.ReadImage(out var image,imageitem.FullFileName);
                            CameraImage0 = new HImage(image);
                            HOperatorSet.FindShapeModel(CameraImage0, hv_ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", 0, 0.75, out var hv_Row, out var hv_Column, out var hv_Angle, out var hv_Score);
                            if (hv_Score.TupleLength() > 0)
                            {
                                HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                                HTuple HomMat2D;
                                HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_Row, hv_Column, hv_Angle, out HomMat2D);
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out var contoursAffineTrans, HomMat2D);
                                CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                CameraAppendHObject0 = contoursAffineTrans;
                                ho_ModelContours.Dispose();
                                point.Row = hv_Row + offset_row;
                                point.Column = hv_Column + offset_column;
                                point.Angle = hv_Angle;
                            }
                            await Task.Delay(500); // 等待图像加载
                        }
                    }
                    CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                    foreach (var point in mPointsList)
                    {
                        if (point.Angle != null)
                        {
                            HOperatorSet.GenCrossContourXld(out var cross1, point.Row, point.Column, 36, point.Angle);
                            CameraAppendHObject0 = cross1;
                        }
                    }
                    var mPointsListArr = mPointsList.ToArray();
                    HOperatorSet.VectorToHomMat2d(new HTuple(mPointsListArr[0].Row).TupleConcat(mPointsListArr[1].Row).TupleConcat(mPointsListArr[2].Row).TupleConcat(mPointsListArr[3].Row).TupleConcat(mPointsListArr[4].Row).TupleConcat(mPointsListArr[5].Row).TupleConcat(mPointsListArr[6].Row).TupleConcat(mPointsListArr[7].Row).TupleConcat(mPointsListArr[8].Row),
                                            new HTuple(mPointsListArr[0].Column).TupleConcat(mPointsListArr[1].Column).TupleConcat(mPointsListArr[2].Column).TupleConcat(mPointsListArr[3].Column).TupleConcat(mPointsListArr[4].Column).TupleConcat(mPointsListArr[5].Column).TupleConcat(mPointsListArr[6].Column).TupleConcat(mPointsListArr[7].Column).TupleConcat(mPointsListArr[8].Column),
                                            new HTuple(mPointsListArr[0].X).TupleConcat(mPointsListArr[1].X).TupleConcat(mPointsListArr[2].X).TupleConcat(mPointsListArr[3].X).TupleConcat(mPointsListArr[4].X).TupleConcat(mPointsListArr[5].X).TupleConcat(mPointsListArr[6].X).TupleConcat(mPointsListArr[7].X).TupleConcat(mPointsListArr[8].X),
                                            new HTuple(mPointsListArr[0].Y).TupleConcat(mPointsListArr[1].Y).TupleConcat(mPointsListArr[2].Y).TupleConcat(mPointsListArr[3].Y).TupleConcat(mPointsListArr[4].Y).TupleConcat(mPointsListArr[5].Y).TupleConcat(mPointsListArr[6].Y).TupleConcat(mPointsListArr[7].Y).TupleConcat(mPointsListArr[8].Y), out HomMat2DF);

                    MessageStr = "标定误差:\n";
                    for (int i = 0; i < 9; i++)
                    {
                        HOperatorSet.AffineTransPoint2d(HomMat2DF, mPointsListArr[i].Row, mPointsListArr[i].Column, out var qx23, out var qy23);
                        double dx = mPointsListArr[i].X - qx23.D;
                        double dy = mPointsListArr[i].Y - qy23.D;
                        MessageStr += $"点{i + 1}:△X={dx:F3}mm,△Y={dy:F3}mm\n";
                    }


                    HOperatorSet.VectorToHomMat2d(new HTuple(mPointsListArr[0].X).TupleConcat(mPointsListArr[1].X).TupleConcat(mPointsListArr[2].X).TupleConcat(mPointsListArr[3].X).TupleConcat(mPointsListArr[4].X).TupleConcat(mPointsListArr[5].X).TupleConcat(mPointsListArr[6].X).TupleConcat(mPointsListArr[7].X).TupleConcat(mPointsListArr[8].X),
                                            new HTuple(mPointsListArr[0].Y).TupleConcat(mPointsListArr[1].Y).TupleConcat(mPointsListArr[2].Y).TupleConcat(mPointsListArr[3].Y).TupleConcat(mPointsListArr[4].Y).TupleConcat(mPointsListArr[5].Y).TupleConcat(mPointsListArr[6].Y).TupleConcat(mPointsListArr[7].Y).TupleConcat(mPointsListArr[8].Y),
                                            new HTuple(mPointsListArr[0].Row).TupleConcat(mPointsListArr[1].Row).TupleConcat(mPointsListArr[2].Row).TupleConcat(mPointsListArr[3].Row).TupleConcat(mPointsListArr[4].Row).TupleConcat(mPointsListArr[5].Row).TupleConcat(mPointsListArr[6].Row).TupleConcat(mPointsListArr[7].Row).TupleConcat(mPointsListArr[8].Row),
                                            new HTuple(mPointsListArr[0].Column).TupleConcat(mPointsListArr[1].Column).TupleConcat(mPointsListArr[2].Column).TupleConcat(mPointsListArr[3].Column).TupleConcat(mPointsListArr[4].Column).TupleConcat(mPointsListArr[5].Column).TupleConcat(mPointsListArr[6].Column).TupleConcat(mPointsListArr[7].Column).TupleConcat(mPointsListArr[8].Column), out HomMat2D_RevF);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsBusy = false;
        }
        void ExecuteFindShapeModelCommand()
        {
            if (CameraImage0 != null)
            {
                if (hv_ModelID != null)
                {
                    try
                    {
                        CameraAppendHObject0 = null;
                        CameraAppendHMessage0 = null;
                        HOperatorSet.FindShapeModel(CameraImage0, hv_ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", 0, 0.75, out var hv_Row, out var hv_Column, out var hv_Angle, out var hv_Score);
                        if (hv_Score.TupleLength() > 0)
                        {
                            shapemodel_row = hv_Row.D;
                            shapemodel_column = hv_Column.D;
                            shapemodel_angle = hv_Angle.D;
                            HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                            HTuple HomMat2D;
                            HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_Row, hv_Column, hv_Angle, out HomMat2D);
                            HOperatorSet.AffineTransContourXld(ho_ModelContours, out var contoursAffineTrans, HomMat2D);
                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraAppendHObject0 = contoursAffineTrans;
                            ho_ModelContours.Dispose();
                            CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                            HOperatorSet.GenCrossContourXld(out var cross1, hv_Row, hv_Column, 24, hv_Angle);
                            CameraAppendHObject0 = cross1;
                            CameraAppendHMessage0 = new HMsgEntry($"分数:{hv_Score.D * 100:f0}\n角度:{hv_Angle.TupleDeg().D:f1}°", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                        }
                        else
                        {
                            CameraAppendHMessage0 = new HMsgEntry($"NG", 40, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");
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
                    System.Windows.MessageBox.Show("请先创建模板", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                System.Windows.MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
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
                        HOperatorSet.AreaCenter(ModelRegion, out ModelRegionArea, out RefRow, out RefColumn);
                        HTuple HomMat2D;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, RefRow, RefColumn, 0, out HomMat2D);
                        HObject TransContours;
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out TransContours, HomMat2D);
                        //HOperatorSet.GenRegionContourXld(TransContours, out var ho_Region, "filled");
                        //HOperatorSet.Union1(ho_Region, out var ho_SelectedRegion);
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = TransContours;
                        TemplateImage.Dispose();
                        ModelRegion.Dispose();
                        ho_ModelContours.Dispose();
                        //TransContours.Dispose();
                        //ho_Region.Dispose();
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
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
        void ExecuteOpenFileCommand(object obj)
        {
           
            switch (obj.ToString())
            {
                case "PointFile":
                    {
                        Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
                        openFileDialog.Filter = "csv files (*.csv)|*.csv";
                        if (openFileDialog.ShowDialog() == true)
                        {
                            PointFilePath = openFileDialog.FileName;
                        }
                    }
                    break;
                default:
                    break;
            }
        }
        void ExecuteGenerateExamplePointFileCommand()
        {
            try
            {
                Microsoft.Win32.SaveFileDialog saveFileDialog1 = new Microsoft.Win32.SaveFileDialog();
                //saveFileDialog1.InitialDirectory = @"C:\";      
                saveFileDialog1.Title = "Save csv Files";
                saveFileDialog1.CheckFileExists = false;
                saveFileDialog1.CheckPathExists = true;
                saveFileDialog1.DefaultExt = "csv";
                saveFileDialog1.Filter = "csv files (*.csv)|*.csv|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;
                if (saveFileDialog1.ShowDialog() == true)
                {
                    string[] headers = { "点位", "X", "Y", "图片名称" };
                    string[,] rows = {
                                                { "拍照位", "100", "200","" },
                                                { "重合位", "120", "220", ""},
                                                { "点1", "0", "0","1.bmp" },
                                                { "点2", "5", "0" ,"2.bmp" },
                                                { "点3", "5", "5" ,"3.bmp" },
                                                { "点4", "0", "5" ,"4.bmp" },
                                                { "点5", "-5", "5","5.bmp"  },
                                                { "点6", "-5", "0" ,"6.bmp" },
                                                { "点7", "-5", "-5","7.bmp"  },
                                                { "点8", "0", "-5" ,"8.bmp" },
                                                { "点9", "5", "-5" ,"9.bmp" }
                                            };
                    using (var writer = new StreamWriter(saveFileDialog1.FileName, false, Encoding.UTF8))
                    {
                        // 写入标题行
                        writer.WriteLine(string.Join(",", headers));
                        // 写入数据行
                        for (int i = 0; i < rows.GetLength(0); i++)
                        {
                            string[] rowData = new string[rows.GetLength(1)];
                            for (int j = 0; j < rows.GetLength(1); j++)
                            {
                                rowData[j] = rows[i, j];
                            }
                            writer.WriteLine(string.Join(",", rowData));
                        }
                    }
                    System.Windows.MessageBox.Show("示例文件保存完成", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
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
        public void ExitAciton()
        {
            CameraImage0 = null;
            CameraAppendHObject0 = null;
            CameraAppendHMessage0 = null;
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
        }
        public void EntranceAction()
        {
            CurrentIndex = 0;
            offset_row = 0; offset_column = 0;
            foreach (var step in steps)
            {
                step.IsCurrent = false;
                step.IsCompleted = false;
            }
            ImageList.Clear();
            IsDrawing = false;
            isClosing = false;
        }
        #endregion
        #region 构造函数
        public TopMoveCameraNinePointsCalibViewModel(IContainerProvider _containerProvider)
        {
            MessageStr = string.Empty;
            CurrentIndex = 0;
            ImageDirectoryPath = string.Empty;
            PointFilePath = string.Empty;
            IsUseAutoParam = true;
            IsDrawing = false;
            IsBusy = false;
              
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
            Steps = new ObservableCollection<StepItemDisp>
            {
                new StepItemDisp { Title = "导入图片", Index = 0, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "做模板", Index = 1, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "导入点位", Index = 2, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "标定", Index = 3, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "完成", Index = 4, IsCompleted = false, IsCurrent = false },
            };
            ImageList = new ObservableCollection<ImageFile>();
        }
        #endregion
    }
    public class ImageFile
    {
        public int Index { get; set; }
        public string FileName { get; set; }
        public string FullFileName { get; set; }
    }
    public class MPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string FileName { get; set; }
        public HTuple Row { get; set; }
        public HTuple Column { get; set; }
        public HTuple Angle { get; set; }
    }
}
