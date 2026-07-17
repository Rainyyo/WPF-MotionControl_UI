using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.WPF;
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
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.Calibs
{
    public class TopMoveCameraNinePointsCalibSingleImageViewModel : BindableBase
    {
        #region 变量
        private bool isClosing = false;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        public IDrawROI drawROI = new DrawROI();
        private HTuple rec2_center_row, rec2_center_col, rec2_phi, rec2_length1, rec2_length2, homMat2d1, HomMat2DF;
        private List<MPointDisp> bigCircleList = new List<MPointDisp>();
        private List<MPointDisp> smallCircleList = new List<MPointDisp>();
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
        private string messageStr;
        public string MessageStr
        {
            get { return messageStr; }
            set { SetProperty(ref messageStr, value); }
        }
        private MPointDisp calibPoint;
        public MPointDisp CalibPoint
        {
            get { return calibPoint; }
            set { SetProperty(ref calibPoint, value); }
        }
        private MPointDisp centerPoint;
        public MPointDisp CenterPoint
        {
            get { return centerPoint; }
            set { SetProperty(ref centerPoint, value); }
        }
        private MPointDisp centerPoint2;
        public MPointDisp CenterPoint2
        {
            get { return centerPoint2; }
            set { SetProperty(ref centerPoint2, value); }
        }
        private MPointDisp centerPoint3;
        public MPointDisp CenterPoint3
        {
            get { return centerPoint3; }
            set { SetProperty(ref centerPoint3, value); }
        }
        private double pointDist;
        public double PointDist
        {
            get { return pointDist; }
            set { SetProperty(ref pointDist, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand<object> naviCommand;
        public DelegateCommand<object> NaviCommand =>
            naviCommand ?? (naviCommand = new DelegateCommand<object>(ExecuteNaviCommand));
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand createRecCommand;
        public DelegateCommand CreateRecCommand =>
            createRecCommand ?? (createRecCommand = new DelegateCommand(ExecuteCreateRecCommand));
        private DelegateCommand importPointCommand;
        public DelegateCommand ImportPointCommand =>
            importPointCommand ?? (importPointCommand = new DelegateCommand(ExecuteImportPointCommand));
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
                using (var fbd = new FolderBrowserDialog())
                {
                    DialogResult result = fbd.ShowDialog();
                    if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                    {
                        HOperatorSet.WriteTuple(HomMat2DF, Path.Combine(fbd.SelectedPath, "HomMat2DF.tup"));
                        HTuple grabPoint = new HTuple();
                        grabPoint = grabPoint.TupleConcat(CalibPoint.X);
                        grabPoint = grabPoint.TupleConcat(CalibPoint.Y);
                        grabPoint = grabPoint.TupleConcat(CalibPoint.Z);
                        grabPoint = grabPoint.TupleConcat(CalibPoint.J1);
                        grabPoint = grabPoint.TupleConcat(CalibPoint.J2);
                        HOperatorSet.WriteTuple(grabPoint, Path.Combine(fbd.SelectedPath, "CalibPoint.tup"));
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
        void ExecuteStartCalibCommand()
        {
            MessageStr = string.Empty;
            CameraAppendHObject0 = null;
            CameraAppendHMessage0 = null;
            if (CameraImage0 == null)
            {
                System.Windows.MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (CalibPoint.X == 0 || CenterPoint.X == 0)
            {
                System.Windows.MessageBox.Show("坐标数据不能为0", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (homMat2d1 == null)
            {
                System.Windows.MessageBox.Show("请先框选范围", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            IsBusy = true;
            HObject grayImage;
            HOperatorSet.GenEmptyObj(out grayImage);
            try
            {
                double[,] matrax1 = new double[8, 2]
            {{ 1,0},{ 1,1},{ 0,1},{ -1,1},{ -1,0},{ -1,-1},{ 0,-1},{ 1,-1} };

                (double, double)[] xyarr = new (double, double)[matrax1.GetLength(0)];
                for (int i = 0; i < matrax1.GetLength(0); i++)
                {
                    xyarr[i] = new(CenterPoint.X + PointDist * matrax1[i, 0], CenterPoint.Y + PointDist * matrax1[i, 1]);
                }
                HTuple originX = new HTuple();
                HTuple originY = new HTuple();
                HTuple worldX = new HTuple();
                HTuple worldY = new HTuple();
                for (int i = 0; i < 3; i++)
                {
                    originX = originX.TupleConcat(bigCircleList[i].X);
                    originY = originY.TupleConcat(bigCircleList[i].Y);

                }
                worldX = worldX.TupleConcat(CenterPoint.X);
                worldY = worldY.TupleConcat(CenterPoint.Y);
                worldX = worldX.TupleConcat(CenterPoint2.X);
                worldY = worldY.TupleConcat(CenterPoint2.Y);
                worldX = worldX.TupleConcat(CenterPoint3.X);
                worldY = worldY.TupleConcat(CenterPoint3.Y);
                HOperatorSet.VectorToRigid(originX, originY, worldX, worldY, out HTuple dxfToWorldHomMat2D);

                for (int i = 0; i < 8; i++)
                {
                    HOperatorSet.AffineTransPoint2d(dxfToWorldHomMat2D, smallCircleList[i].X, smallCircleList[i].Y, out HTuple qx1151, out HTuple qy1151);
                    xyarr[i] = new(qx1151.D, qy1151.D);
                }


                (double, double)[] centerrowcolarr = new (double, double)[matrax1.GetLength(0)];
                for (int i = 0; i < matrax1.GetLength(0); i++)
                {
                    HTuple row1 = new HTuple(rec2_center_row + rec2_length1 * matrax1[i, 1] * -1);
                    HTuple col1 = new HTuple(rec2_center_col + rec2_length1 * matrax1[i, 0]);
                    HOperatorSet.AffineTransPoint2d(homMat2d1, row1, col1, out HTuple qx1, out HTuple qy1);
                    centerrowcolarr[i] = new(qx1.D, qy1.D);
                }

                HOperatorSet.CountChannels(CameraImage0, out HTuple channels);

                if (channels.I > 1)
                {
                    HOperatorSet.Rgb1ToGray(CameraImage0, out grayImage);
                }
                else
                {
                    HOperatorSet.CopyObj(CameraImage0, out grayImage, 1, -1);
                }


                CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                CameraGCStyle0 = new Tuple<string, object>("LineWidth", 3);
                CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                (double, double)[] circlerowcolarr = new (double, double)[matrax1.GetLength(0)];
                for (int i = 0; i < centerrowcolarr.Length; i++)
                {
                    HOperatorSet.GenCircle(out HObject cirlce1, centerrowcolarr[i].Item1, centerrowcolarr[i].Item2, rec2_length1 / 4);

                    CameraAppendHMessage0 = new HMsgEntry((i + 1).ToString(), (int)centerrowcolarr[i].Item1, (int)centerrowcolarr[i].Item2, "magenta", "image", "box", "false", 24, "mono", "true", "false");
                    HOperatorSet.ReduceDomain(grayImage, cirlce1, out HObject imageReduced);
                    HOperatorSet.Threshold(imageReduced, out HObject blackRegion, 0, 128);
                    HOperatorSet.Connection(blackRegion, out HObject connectedRegions);
                    HOperatorSet.AreaCenter(connectedRegions, out HTuple area2, out HTuple row2, out HTuple col2);
                    HTuple maxArea = area2.TupleMax();
                    HOperatorSet.SelectShape(connectedRegions, out HObject selectedRegions, "area", "and", maxArea - 1, maxArea + 1);
                    HObject selectedFirst = selectedRegions.SelectObj(1);


                    HOperatorSet.RegionFeatures(selectedFirst, "row", out HTuple row3);
                    HOperatorSet.RegionFeatures(selectedFirst, "column", out HTuple col3);
                    HOperatorSet.RegionFeatures(selectedFirst, "outer_radius", out HTuple outer_radiu3);

                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);

                    HOperatorSet.GetImageSize(grayImage, out var hv_Width, out var hv_Height);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, row3, col3, outer_radiu3,
                        20, 5, 1.0, 30, new HTuple(), new HTuple(), out var hv_Index1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "measure_transition", "all");
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "measure_select", "all");
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "num_measures", 10);//小卡尺个数
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "min_score", 0.5);
                    HOperatorSet.ApplyMetrologyModel(grayImage, hv_MetrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", 0, "result_type", "all_param", out var hv_Parameter);

                    cirlce1.Dispose();
                    imageReduced.Dispose();
                    blackRegion.Dispose();
                    connectedRegions.Dispose();
                    selectedRegions.Dispose();
                    selectedFirst.Dispose();
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                    if (hv_Parameter.TupleLength() > 0)
                    {
                        HTuple row4 = hv_Parameter.TupleSelect(0);
                        HTuple col4 = hv_Parameter.TupleSelect(1);
                        HTuple radius4 = hv_Parameter.TupleSelect(2);//Radius

                        HOperatorSet.GenCircle(out HObject findCircle, row4, col4, radius4);
                        CameraAppendHObject0 = findCircle;
                        circlerowcolarr[i] = new(row4.D, col4.D);
                    }
                    else
                    {
                        throw new Exception("拟合圆失败");
                    }
                }
                HTuple xtuple = new HTuple(), ytuple = new HTuple(), rowtuple = new HTuple(), coltuple = new HTuple();
                for (int i = 0; i < circlerowcolarr.Length; i++)
                {
                    xtuple = xtuple.TupleConcat(xyarr[i].Item1);
                    ytuple = ytuple.TupleConcat(xyarr[i].Item2);
                    rowtuple = rowtuple.TupleConcat(circlerowcolarr[i].Item1);
                    coltuple = coltuple.TupleConcat(circlerowcolarr[i].Item2);
                }
                HOperatorSet.VectorToHomMat2d(rowtuple, coltuple, xtuple, ytuple, out HomMat2DF);
                MessageStr = "标定误差:\n";
                for (int i = 0; i < circlerowcolarr.Length; i++)
                {
                    HOperatorSet.AffineTransPoint2d(HomMat2DF, circlerowcolarr[i].Item1, circlerowcolarr[i].Item2, out var qx23, out var qy23);
                    double dx = xyarr[i].Item1 - qx23.D;
                    double dy = xyarr[i].Item2 - qy23.D;
                    MessageStr += $"点{i + 1}:△X={dx:F3}mm,△Y={dy:F3}mm\n";
                }
                double originDeltaX = bigCircleList[2].X - bigCircleList[0].X;
                double originDeltaY = bigCircleList[2].Y - bigCircleList[0].Y;
                double worldDeltaX = CenterPoint3.X - CenterPoint.X;
                double worldDeltaY = CenterPoint3.Y - CenterPoint.Y;
                double originLength = Math.Sqrt(originDeltaX * originDeltaX + originDeltaY * originDeltaY);
                double worldLength = Math.Sqrt(worldDeltaX * worldDeltaX + worldDeltaY * worldDeltaY);
                MessageStr += $"理论距离:{originLength:f3}mm，实际距离:{worldLength:f3}mm，相差:{originLength - worldLength:f3}mm";
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally 
            {
                grayImage.Dispose();
            }
            IsBusy = false;
        }
        void ExecuteImportPointCommand()
        {
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "csv files (*.csv)|*.csv";
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string PointFilePath = openFileDialog.FileName;
                    using (var reader = new StreamReader(PointFilePath, Encoding.UTF8))
                    {
                        _ = reader.ReadLine();//第一行
                        var line = reader.ReadLine();//第二行
                        var values = line.Split(',');
                        CalibPoint.X = double.Parse(values[1]);
                        CalibPoint.Y = double.Parse(values[2]);
                        CalibPoint.Z = double.Parse(values[3]);
                        CalibPoint.J1 = double.Parse(values[5]);
                        CalibPoint.J2 = double.Parse(values[6]);
                        line = reader.ReadLine();//第三行
                        values = line.Split(',');
                        CenterPoint.X = double.Parse(values[1]);
                        CenterPoint.Y = double.Parse(values[2]);
                        CenterPoint.Z = double.Parse(values[3]);

                        line = reader.ReadLine();//第四行
                        values = line.Split(',');
                        CenterPoint2.X = double.Parse(values[1]);
                        CenterPoint2.Y = double.Parse(values[2]);
                        CenterPoint2.Z = double.Parse(values[3]);

                        line = reader.ReadLine();//第五行
                        values = line.Split(',');
                        CenterPoint3.X = double.Parse(values[1]);
                        CenterPoint3.Y = double.Parse(values[2]);
                        CenterPoint3.Z = double.Parse(values[3]);

                        line = reader.ReadLine();
                        values = line.Split(',');//第六行
                        PointDist = double.Parse(values[1]);

                        bigCircleList.Clear();
                        for (int i = 0; i < 3; i++)
                        {
                            line = reader.ReadLine();
                            values = line.Split(',');
                            MPointDisp mPointDisp = new MPointDisp()
                            {
                                X = double.Parse(values[1]),
                                Y = double.Parse(values[2]),
                            };
                            bigCircleList.Add(mPointDisp);
                        }
                        smallCircleList.Clear();
                        for (int i = 0; i < 8; i++)
                        {
                            line = reader.ReadLine();
                            values = line.Split(',');
                            MPointDisp mPointDisp = new MPointDisp()
                            {
                                X = double.Parse(values[1]),
                                Y = double.Parse(values[2]),
                            };
                            smallCircleList.Add(mPointDisp);
                        }
                    }
                    System.Windows.MessageBox.Show("导入点位完成", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    logger.Error(ex.Message);
                    System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        void ExecuteCreateRecCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHObject0 = null;
                    CameraAppendHMessage0 = null;
                    IsDrawing = true;
                    var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE2);
                    IsDrawing = false;
                    if (!isClosing)
                    {
                        ROIRectangle2 rec2 = (ROIRectangle2)roi;
                        rec2_center_row = new HTuple(rec2.midR);
                        rec2_center_col = new HTuple(rec2.midC);
                        rec2_phi = new HTuple(rec2.phi);
                        rec2_length1 = new HTuple(rec2.length1);
                        rec2_length2 = new HTuple(rec2.length2);

                        HObject region1 = roi.getRegion();

                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = region1;

                        HOperatorSet.VectorAngleToRigid(rec2_center_row, rec2_center_col, 0, rec2_center_row, rec2_center_col, rec2_phi, out homMat2d1);
                        HTuple row2 = rec2_center_row;
                        HTuple col2 = rec2_center_col + rec2_length1;

                        HTuple row3 = row2 - rec2_length1 / 3 * new HTuple(135).TupleRad().TupleSin();
                        HTuple col3 = col2 + rec2_length1 / 3 * new HTuple(135).TupleRad().TupleCos();

                        HTuple row4 = row2 + rec2_length1 / 3 * new HTuple(135).TupleRad().TupleSin();
                        HTuple col4 = col2 + rec2_length1 / 3 * new HTuple(135).TupleRad().TupleCos();
                        HOperatorSet.GenRegionLine(out var line1, rec2_center_row, rec2_center_col, row2, col2);
                        HOperatorSet.GenRegionLine(out var line2, row2, col2, row3, col3);
                        HOperatorSet.GenRegionLine(out var line3, row2, col2, row4, col4);

                        HOperatorSet.Union2(line1, line2,out HObject regionUnion1);
                        HOperatorSet.Union2(regionUnion1, line3,out regionUnion1);

                        HOperatorSet.AffineTransRegion(regionUnion1, out HObject regonAffineTrans1, homMat2d1, "nearest_neighbor");

                        line1.Dispose();
                        line2.Dispose();
                        line3.Dispose();
                        regionUnion1.Dispose();
                      
                        CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                        CameraGCStyle0 = new Tuple<string, object>("LineWidth", 10);
                        CameraAppendHObject0 = regonAffineTrans1;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                System.Windows.MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteOpenImageCommand()
        {
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "图片文件|*.jpg;*.png;*.bmp;*.tif;*.tiff";
            if (openFileDialog.ShowDialog() == true)
            {
                CameraImage0 = new HImage(openFileDialog.FileName);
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
        }
        public void EntranceAction()
        {
            CurrentIndex = 0;
            foreach (var step in steps)
            {
                step.IsCurrent = false;
                step.IsCompleted = false;
            }
            IsDrawing = false;
            isClosing = false;
            CalibPoint = new MPointDisp();
            CenterPoint = new MPointDisp();
            CenterPoint2 = new MPointDisp();
            CenterPoint3 = new MPointDisp();
            PointDist = 150;
        }
        #endregion
        #region 构造函数
        public TopMoveCameraNinePointsCalibSingleImageViewModel(IContainerProvider _containerProvider)
        {
            Steps = new ObservableCollection<StepItemDisp>
            {
                new StepItemDisp { Title = "导入图片", Index = 0, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "框选范围", Index = 1, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "导入点位", Index = 2, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "标定", Index = 3, IsCompleted = false, IsCurrent = false },
                new StepItemDisp { Title = "完成", Index = 4, IsCompleted = false, IsCurrent = false },
            };
        }
        #endregion
    }
    public class MPointDisp : DispBase
    {
        private double x;

        public double X
        {
            get { return x; }
            set { x = value; OnPropertyChanged(); }
        }
        private double y;

        public double Y
        {
            get { return y; }
            set { y = value; OnPropertyChanged(); }
        }
        private double z;

        public double Z
        {
            get { return z; }
            set { z = value; OnPropertyChanged(); }
        }
        private double j1;

        public double J1
        {
            get { return j1; }
            set { j1 = value; OnPropertyChanged(); }
        }
        private double j2;

        public double J2
        {
            get { return j2; }
            set { j2 = value; OnPropertyChanged(); }
        }
    }
}
