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

    public class BottomCameraTwelvePointsCalibViewModel : BindableBase
    {
        #region 变量
        private bool isClosing = false;
        private HTuple hv_ModelID;
        public IDrawROI drawROI = new DrawROI();
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private double shapemodel_row = 0, shapemodel_column = 0, shapemodel_angle = 0;
        private HTuple HomMat2DF = new HTuple();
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
        private DelegateCommand saveParamToDiskCommand;
        public DelegateCommand SaveParamToDiskCommand =>
            saveParamToDiskCommand ?? (saveParamToDiskCommand = new DelegateCommand(ExecuteSaveParamToDiskCommand));

        void ExecuteSaveParamToDiskCommand()
        {
            if (HomMat2DF.TupleLength() == 0)
            {
                System.Windows.MessageBox.Show("请先执行标定", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                Microsoft.Win32.SaveFileDialog saveFileDialog1 = new Microsoft.Win32.SaveFileDialog();
                saveFileDialog1.Title = "Save tup Files";
                saveFileDialog1.CheckFileExists = false;
                saveFileDialog1.CheckPathExists = true;
                saveFileDialog1.DefaultExt = "tup";
                saveFileDialog1.Filter = "tup files (*.tup)|*.tup|All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.RestoreDirectory = true;
                if (saveFileDialog1.ShowDialog() == true)
                {
                    HOperatorSet.WriteTuple(HomMat2DF, saveFileDialog1.FileName);
                    System.Windows.MessageBox.Show("参数保存完成", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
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
                using (var reader = new StreamReader(PointFilePath, Encoding.UTF8))
                {
                    _ = reader.ReadLine();//第一行

                    double calibX = 0, calibY = 0;//第二行
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    calibX = double.Parse(values[1]);
                    calibY = double.Parse(values[2]);
                    string PointKindStr = values[5];

                    switch (PointKindStr)
                    {
                        case "\"5*5":
                            {
                                List<MPoint> mPointsList = new List<MPoint>();
                                for (int i = 0; i < 37; i++)
                                {
                                    line = reader.ReadLine();
                                    values = line.Split(',');
                                    mPointsList.Add(new MPoint
                                    {
                                        X = double.Parse(values[1]),
                                        Y = double.Parse(values[2]),
                                        FileName = values[4]
                                    });
                                }
                                foreach (var point in mPointsList)
                                {
                                    var imageitem = ImageList.FirstOrDefault(x => x.FileName == point.FileName);
                                    if (imageitem != null)
                                    {
                                        HOperatorSet.ReadImage(out var image, imageitem.FullFileName);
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
                                            point.Row = hv_Row;
                                            point.Column = hv_Column;
                                            point.Angle = hv_Angle;
                                        }
                                        await Task.Delay(500); // 等待图像加载
                                    }
                                }
                                CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                                int _mindex1 = 0;
                                foreach (var point in mPointsList)
                                {
                                    if (point.Angle != null)
                                    {
                                        if (_mindex1 == 25)
                                        {
                                            CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                                        }
                                        HOperatorSet.GenCrossContourXld(out var cross1, point.Row, point.Column, 36, point.Angle);
                                        CameraAppendHObject0 = cross1;
                                    }
                                    _mindex1++;
                                }

                                var mPointsListArr = mPointsList.ToArray();
                                HTuple _mrow = new HTuple();
                                HTuple _mcolumn = new HTuple();
                                HTuple _mx = new HTuple();
                                HTuple _my = new HTuple();
                                for (int i = 0; i < 25; i++)
                                {
                                    _mrow = _mrow.TupleConcat(mPointsListArr[i].Row);
                                    _mcolumn = _mcolumn.TupleConcat(mPointsListArr[i].Column);
                                    _mx = _mx.TupleConcat(mPointsListArr[i].X);
                                    _my = _my.TupleConcat(mPointsListArr[i].Y);
                                }

                                HOperatorSet.VectorToHomMat2d(_mrow, _mcolumn, _mx, _my, out var HomMat2DF0);

                                double[,] center_pos = new double[3, 2];
                                for (int i = 0; i < 3; i++)//3组点算圆心
                                {
                                    HTuple _row1 = new HTuple();
                                    HTuple _column1 = new HTuple();
                                    for (int j = 0; j < 12; j++)
                                    {
                                        if (j % 3 != i)
                                        {
                                            _row1 = _row1.TupleConcat(mPointsListArr[25 + j].Row);
                                            _column1 = _column1.TupleConcat(mPointsListArr[25 + j].Column);
                                        }
                                       
                                    }
                                    HOperatorSet.GenContourPolygonXld(out var contour, _row1, _column1);
                                    HOperatorSet.FitCircleContourXld(contour, "algebraic", -1, 0, 0, 3, 2, out var _Row2, out var _Column2, out var _Radius2, out var _StartPhi2, out var _EndPhi2, out var _PointOrder2);
                                    center_pos[i, 0] = _Row2.D;
                                    center_pos[i, 1] = _Column2.D;
                                    contour.Dispose();
                                }
                                //(var centerR1, var centerC1) = FindCircleCenter(mPointsListArr[25].Row, mPointsListArr[25].Column, mPointsListArr[29].Row, mPointsListArr[29].Column, mPointsListArr[33].Row, mPointsListArr[33].Column);
                                double centerR = (center_pos[0, 0] + center_pos[1, 0] + center_pos[2, 0]) / 3;
                                double centerC = (center_pos[0, 1] + center_pos[1, 1] + center_pos[2, 1]) / 3;
                                HOperatorSet.AffineTransPoint2d(HomMat2DF0, centerR, centerC, out var qx22, out var qy22);
                                double centerX = qx22.D;
                                double centerY = qy22.D;
                                double deltaX = (calibX - centerX) * 1;
                                double deltaY = (calibY - centerY) * 1;

                                _mrow = new HTuple();
                                _mcolumn = new HTuple();
                                _mx = new HTuple();
                                _my = new HTuple();
                                for (int i = 0; i < 25; i++)
                                {
                                    _mrow = _mrow.TupleConcat(mPointsListArr[i].Row);
                                    _mcolumn = _mcolumn.TupleConcat(mPointsListArr[i].Column);
                                    _mx = _mx.TupleConcat(mPointsListArr[i].X + deltaX);
                                    _my = _my.TupleConcat(mPointsListArr[i].Y + deltaY);
                                }
                                HOperatorSet.VectorToHomMat2d(_mrow, _mcolumn, _mx, _my, out HomMat2DF);

                                MessageStr = "标定误差:\n";
                                for (int i = 0; i < 25; i++)
                                {
                                    HOperatorSet.AffineTransPoint2d(HomMat2DF, mPointsListArr[i].Row, mPointsListArr[i].Column, out var qx23, out var qy23);
                                    double dx = mPointsListArr[i].X + deltaX - qx23.D;
                                    double dy = mPointsListArr[i].Y + deltaY - qy23.D;
                                    MessageStr += $"点{i + 1}:△X={dx:F3}mm,△Y={dy:F3}mm\n";
                                }
                            }
                            break;
                        case "\"3*3":
                        default:
                            {
                                List<MPoint> mPointsList = new List<MPoint>();
                                for (int i = 0; i < 12; i++)
                                {
                                    line = reader.ReadLine();
                                    values = line.Split(',');
                                    mPointsList.Add(new MPoint
                                    {
                                        X = double.Parse(values[1]),
                                        Y = double.Parse(values[2]),
                                        FileName = values[4]
                                    });
                                }
                                foreach (var point in mPointsList)
                                {
                                    var imageitem = ImageList.FirstOrDefault(x => x.FileName == point.FileName);
                                    if (imageitem != null)
                                    {
                                        HOperatorSet.ReadImage(out var image, imageitem.FullFileName);
                                        CameraImage0 = new HImage(image);
                                        HTuple hv_Row, hv_Column, hv_Angle, hv_Score;
                                        HOperatorSet.CountChannels(CameraImage0, out HTuple channels);
                                        if (channels.I > 1)
                                        {
                                            HOperatorSet.Rgb1ToGray(CameraImage0, out var grayImage);
                                            HOperatorSet.FindShapeModel(grayImage, hv_ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", 0, 0.75, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
                                            grayImage.Dispose();
                                        }
                                        else
                                        {
                                            HOperatorSet.FindShapeModel(CameraImage0, hv_ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", 0, 0.75, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
                                        }
                                        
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
                                            point.Row = hv_Row;
                                            point.Column = hv_Column;
                                            point.Angle = hv_Angle;
                                        }
                                        await Task.Delay(500); // 等待图像加载
                                    }
                                }
                                CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                                int _mindex1 = 0;
                                foreach (var point in mPointsList)
                                {
                                    if (point.Angle != null)
                                    {
                                        if (_mindex1 == 9)
                                        {
                                            CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                                        }
                                        HOperatorSet.GenCrossContourXld(out var cross1, point.Row, point.Column, 36, point.Angle);
                                        CameraAppendHObject0 = cross1;
                                    }
                                    _mindex1++;
                                }

                                var mPointsListArr = mPointsList.ToArray();
                                HTuple rows = new HTuple();
                                HTuple cols = new HTuple();
                                HTuple xs = new HTuple();
                                HTuple ys = new HTuple();

                                for (int i = 0; i < 9; i++)
                                {
                                    rows = rows.TupleConcat(mPointsListArr[i].Row);
                                    cols = cols.TupleConcat(mPointsListArr[i].Column);
                                    xs = xs.TupleConcat(mPointsListArr[i].X);
                                    ys = ys.TupleConcat(mPointsListArr[i].Y);
                                }
                                HOperatorSet.VectorToHomMat2d(rows, cols, xs, ys, out var HomMat2DF0);

                                (var centerR, var centerC) = FindCircleCenter(mPointsListArr[9].Row, mPointsListArr[9].Column, mPointsListArr[10].Row, mPointsListArr[10].Column, mPointsListArr[11].Row, mPointsListArr[11].Column);//图片坐标系找圆心
                                HOperatorSet.AffineTransPoint2d(HomMat2DF0, centerR, centerC, out var qx22, out var qy22);
                                double centerX = qx22.D;
                                double centerY = qy22.D;
                                double deltaX = (calibX - centerX) * 1;
                                double deltaY = (calibY - centerY) * 1;

                                HTuple xs1 = new HTuple();
                                HTuple ys1 = new HTuple();
                                for (int i = 0; i < 9; i++)
                                {
                                    xs1 = xs1.TupleConcat(mPointsListArr[i].X + deltaX);
                                    ys1 = ys1.TupleConcat(mPointsListArr[i].Y + deltaY);
                                }
                                HOperatorSet.VectorToHomMat2d(rows, cols, xs1, ys1, out HomMat2DF);
                                MessageStr = "标定误差:\n";
                                for (int i = 0; i < 9; i++)
                                {
                                    HOperatorSet.AffineTransPoint2d(HomMat2DF, mPointsListArr[i].Row, mPointsListArr[i].Column, out var qx23, out var qy23);
                                    double dx = mPointsListArr[i].X + deltaX - qx23.D;
                                    double dy = mPointsListArr[i].Y + deltaY - qy23.D;
                                    MessageStr += $"点{i + 1}:△X={dx:F3}mm,△Y={dy:F3}mm\n";
                                }
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsBusy = false;
        }
        /// <summary>
        /// 已知3点求圆心
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public (double, double) FindCircleCenter(
                                                   double x1, double y1,
                                                   double x2, double y2,
                                                   double x3, double y3)
        {
            // 利用方程组解圆心
            double a1 = 2 * (x2 - x1);
            double b1 = 2 * (y2 - y1);
            double c1 = x2 * x2 + y2 * y2 - x1 * x1 - y1 * y1;

            double a2 = 2 * (x3 - x1);
            double b2 = 2 * (y3 - y1);
            double c2 = x3 * x3 + y3 * y3 - x1 * x1 - y1 * y1;

            double d = a1 * b2 - a2 * b1;
            if (Math.Abs(d) < 1e-10)
            {
                throw new Exception("三点共线，无法确定唯一圆心。");
            }

            double cx = (c1 * b2 - c2 * b1) / d;
            double cy = (a1 * c2 - a2 * c1) / d;

            return (cx, cy);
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
                        HTuple hv_Row, hv_Column, hv_Angle, hv_Score;
                        HOperatorSet.CountChannels(CameraImage0, out HTuple channels);
                        if (channels.I > 1)
                        {
                            HOperatorSet.Rgb1ToGray(CameraImage0, out var grayImage);
                            HOperatorSet.FindShapeModel(grayImage, hv_ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", 0, 0.75, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
                            grayImage.Dispose();
                        }
                        else
                        {
                            HOperatorSet.FindShapeModel(CameraImage0, hv_ModelID, new HTuple(-180).TupleRad(), new HTuple(360).TupleRad(), 0.5, 1, 0.5, "least_squares", 0, 0.75, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
                        }
                        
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
                        HOperatorSet.CountChannels(CameraImage0, out HTuple channels);
                        if (channels.I > 1)
                        {
                            HOperatorSet.Rgb1ToGray(CameraImage0, out var grayImage);
                            HOperatorSet.ReduceDomain(grayImage, ModelRegion, out TemplateImage);
                            grayImage.Dispose();
                        }
                        else
                        {
                            HOperatorSet.ReduceDomain(CameraImage0, ModelRegion, out TemplateImage);
                        }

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
                    string[] headers = { "点位", "X", "Y", "Deg", "图片名称", "标定类型" };
                    string[] rows0 = { "标定位", "0", "0", "0", "", "\"3*3,3\"" };
                    string[,] rows = {
                                                { "1", "0", "0","0","1.bmp" },
                                                { "2", "5", "0" ,"0","2.bmp" },
                                                { "3", "5", "5" ,"0","3.bmp" },
                                                { "4", "0", "5" ,"0","4.bmp" },
                                                { "5", "-5", "5","0","5.bmp"  },
                                                { "6", "-5", "0" ,"0","6.bmp" },
                                                { "7", "-5", "-5","0","7.bmp"  },
                                                { "8", "0", "-5" ,"0","8.bmp" },
                                                { "9", "5", "-5" ,"0","9.bmp" },
                                                { "10", "0", "0" ,"30","10.bmp" },
                                                { "11", "0", "0" ,"0","11.bmp" },
                                                { "12", "0", "0" ,"-30","12.bmp" },
                                            };
                    using (var writer = new StreamWriter(saveFileDialog1.FileName, false, Encoding.UTF8))
                    {
                        // 写入标题行
                        writer.WriteLine(string.Join(",", headers));
                        // 写入标定位置坐标
                        writer.WriteLine(string.Join(",", rows0));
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
                    hv_ModelID = null;
                }
                catch { }
            }
        }
        public void EntranceAction()
        {
            CurrentIndex = 0;
            foreach (var step in steps)
            {
                step.IsCurrent = false;
                step.IsCompleted = false;
            }
            ImageList.Clear();
            isClosing = false;
            IsDrawing = false;
            MessageStr = string.Empty;
            ImageDirectoryPath = string.Empty;
            PointFilePath = string.Empty;
        }
        #endregion
        #region 构造函数
        public BottomCameraTwelvePointsCalibViewModel(IContainerProvider _containerProvider)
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
                AngleStart = -180,
                AngleEnd = 180,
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
}
