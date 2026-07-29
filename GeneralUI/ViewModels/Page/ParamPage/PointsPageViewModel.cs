using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using HalconDotNet;
using HandyControl.Tools.Extension;
using Microsoft.EntityFrameworkCore;
using Microsoft.Windows.Themes;
using netDxf;
using netDxf.Entities;
using netDxf.Header;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Xml.Linq;
using IPLCService = GeneralUI.Service.IPLCService;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels.Page.ParamPage
{
    public class PointsPageViewModel : NavigationViewModel
    {
        #region 变量
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private readonly IAxisCardService axisCardService;
        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        private CancellationTokenSource source1;
        string lostfocusColor = "";
        private double mz1SafePos, mz2SafePos, mxYJogSpeed, mzJogSpeed;
        private int prePointListSelectedIndex = 0;
        private bool isModified = false;
        private double mleftWeldH, mrightWeldH, mleftWeldZ, mrightWeldZ, mleftZUpDist, mrightZUpDist;
        private readonly IPLCService pLCService;
        private string LeftCameraCalib, RightCameraCalib, LeftDelta, RightDelta;
        private double BorderWidth, BorderHeight;
        #endregion
        #region 属性
        private XYPointDisp leftMarkDisp;
        public XYPointDisp LeftMarkDisp
        {
            get { return leftMarkDisp; }
            set { SetProperty(ref leftMarkDisp, value); }
        }
        private XYPointDisp leftDeltaDisp;
        public XYPointDisp LeftDeltaDisp
        {
            get { return leftDeltaDisp; }
            set { SetProperty(ref leftDeltaDisp, value); }
        }
        private XYPointDisp rightMarkDisp;
        public XYPointDisp RightMarkDisp
        {
            get { return rightMarkDisp; }
            set { SetProperty(ref rightMarkDisp, value); }
        }
        private XYPointDisp rightDeltaDisp;
        public XYPointDisp RightDeltaDisp
        {
            get { return rightDeltaDisp; }
            set { SetProperty(ref rightDeltaDisp, value); }
        }
        private XYPointDisp leftFirst;
        public XYPointDisp LeftFirst
        {
            get { return leftFirst; }
            set { SetProperty(ref leftFirst, value); }
        }
        private XYPointDisp rightFirst;
        public XYPointDisp RightFirst
        {
            get { return rightFirst; }
            set { SetProperty(ref rightFirst, value); }
        }
        private ObservableCollection<LwPolylineDisp> lwPolylineList;
        public ObservableCollection<LwPolylineDisp> LwPolylineList
        {
            get { return lwPolylineList; }
            set { SetProperty(ref lwPolylineList, value); }
        }
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private int handIndex;
        public int HandIndex
        {
            get { return handIndex; }
            set { SetProperty(ref handIndex, value); }
        }
        private ObservableCollection<XYZPointDisp> pointList1;
        public ObservableCollection<XYZPointDisp> PointList1
        {
            get { return pointList1; }
            set { SetProperty(ref pointList1, value); }
        }

        private int pointListSelectedIndex;
        public int PointListSelectedIndex
        {
            get { return pointListSelectedIndex; }
            set { SetProperty(ref pointListSelectedIndex, value); }
        }
        private double drawWidth;
        public double DrawWidth
        {
            get { return drawWidth; }
            set { SetProperty(ref drawWidth, value); }
        }
        private double drawHeight;
        public double DrawHeight
        {
            get { return drawHeight; }
            set { SetProperty(ref drawHeight, value); }
        }
        private ObservableCollection<ProductSelect1> productSelectList;
        public ObservableCollection<ProductSelect1> ProductSelectList
        {
            get { return productSelectList; }
            set { SetProperty(ref productSelectList, value); }
        }

        private Role curRole;
        public Role CurRole
        {
            get { return curRole; }
            set { SetProperty(ref curRole, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand openFileCommand;
        public DelegateCommand OpenFileCommand =>
            openFileCommand ?? (openFileCommand = new DelegateCommand(ExecuteOpenFileCommand));
        private DelegateCommand<object> teachPointCommand;
        public DelegateCommand<object> TeachPointCommand =>
            teachPointCommand ?? (teachPointCommand = new DelegateCommand<object>(ExecuteTeachPointCommand));
        private DelegateCommand<object> selectHandCommand;
        public DelegateCommand<object> SelectHandCommand =>
            selectHandCommand ?? (selectHandCommand = new DelegateCommand<object>(ExecuteSelectHandCommand));
        private DelegateCommand<object> pointList1RowEditEndingCommand;
        public DelegateCommand<object> PointList1RowEditEndingCommand =>
            pointList1RowEditEndingCommand ?? (pointList1RowEditEndingCommand = new DelegateCommand<object>(ExecutePointList1RowEditEndingCommand));
        private DelegateCommand<object> pointList1IsUseCheckCommand;
        public DelegateCommand<object> PointList1IsUseCheckCommand =>
            pointList1IsUseCheckCommand ?? (pointList1IsUseCheckCommand = new DelegateCommand<object>(ExecutePointList1IsUseCheckCommand));
        private DelegateCommand<object> pointList1TeachPosCommand;
        public DelegateCommand<object> PointList1TeachPosCommand =>
            pointList1TeachPosCommand ?? (pointList1TeachPosCommand = new DelegateCommand<object>(ExecutePointList1TeachPosCommand));
        private DelegateCommand<object> pointList1JumpPosCommand;
        public DelegateCommand<object> PointList1JumpPosCommand =>
            pointList1JumpPosCommand ?? (pointList1JumpPosCommand = new DelegateCommand<object>(ExecutePointList1JumpPosCommand));
        private DelegateCommand<object> pointList1SelectCommand;
        public DelegateCommand<object> PointList1SelectCommand =>
            pointList1SelectCommand ?? (pointList1SelectCommand = new DelegateCommand<object>(ExecutePointList1SelectCommand));
        private DelegateCommand<object> textBoxLostFocusCommand;
        public DelegateCommand<object> TextBoxLostFocusCommand =>
            textBoxLostFocusCommand ?? (textBoxLostFocusCommand = new DelegateCommand<object>(ExecuteTextBoxLostFocusCommand));
        private DelegateCommand<object> selectAllCommand;
        public DelegateCommand<object> SelectAllCommand =>
            selectAllCommand ?? (selectAllCommand = new DelegateCommand<object>(ExecuteSelectAllCommand));
        private DelegateCommand addCommand;
        public DelegateCommand AddCommand =>
            addCommand ?? (addCommand = new DelegateCommand(ExecuteAddCommand));
        private DelegateCommand<object> deletCommand;
        public DelegateCommand<object> DeletCommand =>
            deletCommand ?? (deletCommand = new DelegateCommand<object>(ExecuteDeletCommand));
        private DelegateCommand<object> shiftUpCommand;
        public DelegateCommand<object> ShiftUpCommand =>
            shiftUpCommand ?? (shiftUpCommand = new DelegateCommand<object>(ExecuteShiftUpCommand));
        private DelegateCommand<object> shiftDownCommand;
        public DelegateCommand<object> ShiftDownCommand =>
            shiftDownCommand ?? (shiftDownCommand = new DelegateCommand<object>(ExecuteShiftDownCommand));
        private DelegateCommand openFundationFileCommand;
        public DelegateCommand OpenFundationFileCommand =>
            openFundationFileCommand ?? (openFundationFileCommand = new DelegateCommand(ExecuteOpenFundationFileCommand));
        private DelegateCommand reConstructPhotoPositionCommand;
        public DelegateCommand ReConstructPhotoPositionCommand =>
            reConstructPhotoPositionCommand ?? (reConstructPhotoPositionCommand = new DelegateCommand(ExecuteReConstructPhotoPositionCommand));

        private DelegateCommand<object> sortPathCommand;
        public DelegateCommand<object> SortPathCommand =>
            sortPathCommand ?? (sortPathCommand = new DelegateCommand<object>(ExecuteSortPathCommand));

        void ExecuteSortPathCommand(object obj)
        {
            if (MessageBox.Show("确认自动调整焊接顺序吗？", "确认", MessageBoxButton.YesNo,  MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    using var mDb = containerProvider.Resolve<MDbContext>();
                    for (int handi = 0; handi < 2; handi++)
                    {
                        var points = mDb.XYZPoints.Where(x => x.Hand == handi);
                        if (points.Any())
                        {
                            var list = points.ToList();
                            switch (obj.ToString())
                            {
                                case "Bottom2Top":
                                    {
                                        const int gapCount = 9;
                                        var pcsMinx = list.Min(p => p.X);
                                        var pcsMaxx = list.Max(p => p.X);
                                        var gap = pcsMaxx - pcsMinx < 0.5 ? 0.5 : (pcsMaxx - pcsMinx) / gapCount;
                                        var halfgap = gap / 2;
                                        int index = 0; int effictiveRowIndex = 0;
                                        for (int i = 0; i < gapCount + 1; i++)
                                        {
                                            var selectedpcs = list.Where(p => p.X > pcsMinx - halfgap + i * gap && p.X <= pcsMinx + halfgap + i * gap);
                                            if (selectedpcs.Any())
                                            {
                                                var selectedpcsList = selectedpcs.ToList();
                                                if (effictiveRowIndex % 2 == 0)
                                                {
                                                    //升序
                                                    selectedpcsList.Sort((x, y) => x.Y.CompareTo(y.Y));
                                                }
                                                else
                                                {
                                                    //降序
                                                    selectedpcsList.Sort((x, y) => y.Y.CompareTo(x.Y));
                                                }
                                                foreach (var p1 in selectedpcsList)
                                                {
                                                    p1.PcsOrderWork = index++;
                                                }
                                                effictiveRowIndex++;
                                            }
                                        }
                                    }
                                    break;
                                case "Left2Right":
                                    {
                                        const int gapCount = 9;
                                        var pcsMinx = list.Min(p => p.Y);
                                        var pcsMaxx = list.Max(p => p.Y);
                                        var gap = pcsMaxx - pcsMinx < 0.5 ? 0.5 : (pcsMaxx - pcsMinx) / gapCount;
                                        var halfgap = gap / 2;
                                        int index = 0; int effictiveRowIndex = 0;
                                        for (int i = 0; i < gapCount + 1; i++)
                                        {
                                            var selectedpcs = list.Where(p => p.Y > pcsMinx - halfgap + i * gap && p.Y <= pcsMinx + halfgap + i * gap);
                                            if (selectedpcs.Any())
                                            {
                                                var selectedpcsList = selectedpcs.ToList();
                                                if (effictiveRowIndex % 2 == 0)
                                                {
                                                    //升序
                                                    selectedpcsList.Sort((x, y) => x.X.CompareTo(y.X));
                                                }
                                                else
                                                {
                                                    //降序
                                                    selectedpcsList.Sort((x, y) => y.X.CompareTo(x.X));
                                                }
                                                foreach (var p1 in selectedpcsList)
                                                {
                                                    p1.PcsOrderWork = index++;
                                                }
                                                effictiveRowIndex++;
                                            }
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }
                            mDb.SaveChanges();
                        }
                    }
                    selectProduct(0);
                    aggregator.SendMessage("UpdateDispMap", "Update");
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        async void ExecuteReConstructPhotoPositionCommand()
        {
            if (MessageBox.Show("确认重建\"拍照点\"吗？\n所有现有拍照点位将被删除，请谨慎考虑。", "确认", MessageBoxButton.YesNo,  MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                IsBusy = true;
                await Task.Run(() =>
                {
                    try
                    {
                        using var mDb1 = containerProvider.Resolve<MDbContext>();
                        mDb1.Database.ExecuteSqlRaw("DELETE FROM FlyGrabPoints");
                        mDb1.Database.ExecuteSqlRaw("DELETE FROM VisionPoints");
                        mDb1.SaveChanges();
                        isModified = true;
                        for (int i = 0; i < 2; i++)
                        {
                            string calibfilepath1 = $"Camera\\Calib\\{(i <= 0 ? "Left" : "Right")}";
                            HOperatorSet.ReadTuple(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath1, "CalibHomMat2D.tup"), out var CalibHomMat2D1);
                            HOperatorSet.AffineTransPoint2d(CalibHomMat2D1, 2048 / 2, 2448 / 2, out var qx, out var qy);
                            var _cameraCalib = JsonConvert.DeserializeObject<MPoint>(i <= 0 ? LeftCameraCalib : RightCameraCalib);
                            var deltaX = _cameraCalib.X - qx.D;
                            var deltaY = _cameraCalib.Y - qy.D;
                            var _xyzpoints = mDb1.XYZPoints.Where(p => p.Hand == i).OrderBy(p => p.PcsOrder);
                            if (_xyzpoints.Any())
                            {
                                int pcsorder = 0;

                                _xyzpoints.ToList().ForEach(point =>
                                {
                                    mDb1.VisionPoints.Add(new VisionPoint
                                    {
                                        Name = point.Name,
                                        Hand = i,
                                        PcsOrder = point.PcsOrder,
                                        Rec1Row1 = 2048 / 2 - 100,
                                        Rec1Column1 = 2448 / 2 - 100,
                                        Rec1Row2 = 2048 / 2 + 100,
                                        Rec1Column2 = 2448 / 2 + 100,
                                        ModelKind = 0,
                                        ST_X = 100,
                                        ST_Y = 100,
                                        ST_Angle = 0,
                                        Target_X = 100,
                                        Target_Y = 100,
                                        Track = 0,
                                        ImagePcsOrder = pcsorder,
                                        ImageKind = 0,
                                        CameraHand = i,
                                        ScriptFileName = string.Empty
                                    });
                                    mDb1.FlyGrabPoints.Add(new FlyGrabPoint
                                    {
                                        X = Math.Round(point.X - deltaX, 3),
                                        Y = Math.Round(point.Y - deltaY, 3),
                                        Z = 0,
                                        PcsOrder = pcsorder,
                                        Hand = i,
                                        Track = 0,
                                        Kind = 0,
                                        UseLight1 = true,
                                        UseLight2 = true
                                    });
                                    pcsorder++;
                                });
                                mDb1.SaveChanges();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                    }
                });
                IsBusy = false;
            }
        }
        async void ExecuteOpenFundationFileCommand()
        {
            IsBusy = true;
            using var mdb= containerProvider.Resolve<MainDbContext>();
            await Task.Delay(100);
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Dxf文件(*.dxf)|*.dxf|所有文件|*.*";
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string resultstr = string.Empty;
                await Task.Run(() =>
                {
                    // this check is optional but recommended before loading a DXF file
                    DxfVersion dxfVersion = DxfDocument.CheckDxfFileVersion(ofd.FileName, out var isBinary);
                    // netDxf is only compatible with AutoCad2000 and higher DXF version
                    if (dxfVersion < DxfVersion.AutoCad2000)
                    {
                        resultstr += "dxf版本异常";
                        return;
                    }
                    // load file
                    DxfDocument dxf = DxfDocument.Load(ofd.FileName);
                    LwPolyline? lwPolylinesBorder = dxf.LwPolylines.FirstOrDefault(p => p.Layer.Name == "外框");
                    if (lwPolylinesBorder != null)
                    {
                        var minx = lwPolylinesBorder.Vertexes.Min(p => p.Position.X);//载具图纸原点X
                        var miny = lwPolylinesBorder.Vertexes.Min(p => p.Position.Y);//载具图纸原点Y
                        var bwidth = lwPolylinesBorder.Vertexes.Max(p => p.Position.X) - minx;
                        var bheight = lwPolylinesBorder.Vertexes.Max(p => p.Position.Y) - miny;
                        BorderWidth = Math.Round(bwidth, 3);
                        BorderHeight = Math.Round(bheight, 3);
                        using var mdb = containerProvider.Resolve<MainDbContext>();
                        var _borderParam = mdb.GlobalParams.FirstOrDefault(param => param.Name == "BorderWidth");
                        if (_borderParam != null)
                        {
                            _borderParam.Value = BorderWidth.ToString();
                        }
                        _borderParam = mdb.GlobalParams.FirstOrDefault(param => param.Name == "BorderHeight");
                        if (_borderParam != null)
                        {
                            _borderParam.Value = BorderHeight.ToString();
                        }
                        if (mdb.ChangeTracker.HasChanges())
                        {
                            mdb.SaveChanges();
                        }    
                        Insert? insertleftmark = dxf.Inserts.FirstOrDefault(insert => insert.Block.Name == "YD" && insert.Layer.Name == "LYD");
                        if (insertleftmark != null)
                        {
                            var cadx = insertleftmark.Position.X - minx;
                            var cady = insertleftmark.Position.Y - miny;
                            var _leftDelta = new MPoint();
                            LeftDeltaDisp.X = _leftDelta.X = Math.Round(cadx - LeftMarkDisp.X, 3);
                            LeftDeltaDisp.Y = _leftDelta.Y = Math.Round(cady - LeftMarkDisp.Y, 3);
                            var _param = mdb.GlobalParams.FirstOrDefault(param =>  param.Name == "Delta1");
                            if (_param!=null)
                            {
                                _param.Value= JsonConvert.SerializeObject(LeftDeltaDisp);
                            }
                        }
                        else
                        {
                            resultstr += "未找到\"LYD\"图层内容";
                        }
                        Insert? insertrightmark = dxf.Inserts.FirstOrDefault(insert => insert.Block.Name == "YD" && insert.Layer.Name == "RYD");
                        if (insertrightmark != null)
                        {
                            var cadx = insertrightmark.Position.X - minx;
                            var cady = insertrightmark.Position.Y - miny;
                            var _rightDelta = new MPoint();
                            RightDeltaDisp.X = _rightDelta.X = Math.Round(cadx - RightMarkDisp.X, 3);
                            RightDeltaDisp.Y = _rightDelta.Y = Math.Round(cady - RightMarkDisp.Y, 3);
                            var _param = mdb.GlobalParams.FirstOrDefault(param => param.Name == "Delta2");
                            if (_param != null)
                            {
                                _param.Value = JsonConvert.SerializeObject(RightDeltaDisp);
                            }
                        }
                        else
                        {
                            if (resultstr != string.Empty)
                            {
                                resultstr += "\n";
                            }
                            resultstr += "未找到\"RYD\"图层内容";
                        }
                        if (mdb.ChangeTracker.HasChanges())
                        {
                            mdb.SaveChanges();
                        }
                    }
                    else
                    {
                        resultstr += "未找到\"外框\"图层内容";
                    }
                });
                if (resultstr != string.Empty)
                {
                    MessageBox.Show(resultstr, "信息");
                }
                else
                {
                    logger.Warn($"(本地)导入基准图纸，软件关闭。");
                    Environment.Exit(0);
                }

            }
            IsBusy = false;
        }
        void ExecuteShiftDownCommand(object obj)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            if (obj != null)
            {
                if (obj is XYZPointDisp xyzpoint)
                {
                    bool changed = false;
                    var p = mdb.XYZPoints.FirstOrDefault(p => p.Id == xyzpoint.Id);
                    if (p != null)
                    {
                        var wp1 = mdb.XYZPoints.Where(t => t.Hand == HandIndex && t.PcsOrderWork > xyzpoint.PcsOrderWork).OrderBy(t => t.PcsOrderWork).FirstOrDefault();
                        if (wp1 != null)
                        {
                            int box = wp1.PcsOrderWork;
                            int box1 = p.PcsOrderWork;
                            wp1.PcsOrderWork = box1;
                            p.PcsOrderWork = box;
                            mdb.SaveChanges();
                            isModified = true;
                            changed = true;
                        }
                    }

                    if (changed)
                    {
                        aggregator.SendMessage("UpdateDispMap", "Update");
                        PointList1.Clear();
                        var leftpoints = mdb.XYZPoints.Where(p => p.Hand == HandIndex).OrderBy(p => p.PcsOrderWork);
                        if (leftpoints.Any())
                        {
                            leftpoints.ToList().ForEach(p =>
                            {
                                PointList1.Add(new XYZPointDisp
                                {
                                    Id = p.Id,
                                    Alias = p.Alias,
                                    Name = p.Name,
                                    X = p.X,
                                    Y = p.Y,
                                    Z = p.Z,
                                    X1 = p.X1,
                                    Y1 = p.Y1,
                                    LazerDocumentIndex = p.LazerDocumentIndex,
                                    ProductIndex = p.ProductIndex + 1,
                                    PcsOrderWork = p.PcsOrderWork,
                                    IsUse = p.IsUse,
                                    HoldMilliseconde = p.HoldMilliseconde,
                                    TriggerPressure = p.TriggerPressure

                                });
                            });
                        }
                    }

                    if (prePointListSelectedIndex < PointList1.Count - 1)
                    {
                        PointListSelectedIndex = prePointListSelectedIndex + 1;
                    }
                    else
                    {
                        PointListSelectedIndex = prePointListSelectedIndex;
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择任何点位", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteShiftUpCommand(object obj)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            if (obj != null)
            {
                if (obj is XYZPointDisp xyzpoint)
                {
                    bool changed = false;
                    var p = mdb.XYZPoints.FirstOrDefault(p => p.Id == xyzpoint.Id);
                    if (p != null)
                    {
                        var wp1 = mdb.XYZPoints.Where(t => t.Hand == HandIndex && t.PcsOrderWork < xyzpoint.PcsOrderWork).OrderByDescending(t => t.PcsOrderWork).FirstOrDefault();
                        if (wp1 != null)
                        {
                            int box = wp1.PcsOrderWork;
                            int box1 = p.PcsOrderWork;
                            wp1.PcsOrderWork = box1;
                            p.PcsOrderWork = box;
                            mdb.SaveChanges();
                            isModified = true;
                            changed = true;
                        }
                    }

                    if (changed)
                    {
                        aggregator.SendMessage("UpdateDispMap", "Update");
                        PointList1.Clear();
                        var leftpoints = mdb.XYZPoints.Where(p => p.Hand == HandIndex).OrderBy(p => p.PcsOrderWork);
                        if (leftpoints.Any())
                        {
                            leftpoints.ToList().ForEach(p =>
                            {
                                PointList1.Add(new XYZPointDisp
                                {
                                    Id = p.Id,
                                    Name = p.Name,
                                    Alias = p.Alias,
                                    X = p.X,
                                    Y = p.Y,
                                    Z = p.Z,
                                    X1 = p.X1,
                                    Y1 = p.Y1,
                                    LazerDocumentIndex = p.LazerDocumentIndex,
                                    ProductIndex = p.ProductIndex + 1,
                                    PcsOrderWork = p.PcsOrderWork,
                                    IsUse = p.IsUse,
                                    HoldMilliseconde = p.HoldMilliseconde,
                                    TriggerPressure = p.TriggerPressure
                                });
                            });
                        }
                    }

                    if (prePointListSelectedIndex > 0)
                    {
                        PointListSelectedIndex = prePointListSelectedIndex - 1;
                    }
                    else
                    {
                        PointListSelectedIndex = prePointListSelectedIndex;
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择任何点位", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteDeletCommand(object obj)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            if (obj != null)
            {
                if (obj is XYZPointDisp xyzpoint)
                {
                    if (MessageBox.Show($"确认删除\"{xyzpoint.Alias}\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        try
                        {
                            var p = mdb.XYZPoints.FirstOrDefault(p => p.Id == xyzpoint.Id);
                            if (p != null)
                            {
                                mdb.XYZPoints.Remove(p);
                                mdb.SaveChanges();
                                isModified = true;
                            }
                            var lwp = LwPolylineList.FirstOrDefault(m => m.Id == xyzpoint.Id);
                            if (lwp != null)
                            {
                                LwPolylineList.Remove(lwp);
                            }
                            PointList1.Remove(xyzpoint);
                            MessageBox.Show("删除点位完成", "错误", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择任何点位", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteAddCommand()
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            DialogParameters param = new DialogParameters();
            int count = PointList1.Count;
            string name = HandIndex == 0 ? "LP" : "RP";
            param.Add("Name", name + count.ToString());
            param.Add("HandIndex", HandIndex);
            param.Add("WeldZ", HandIndex == 0 ? mleftWeldZ : mrightWeldZ);
            dialogService.ShowDialog("AddPointDialog", param, arg =>
            {
                if (arg.Result == ButtonResult.Yes)
                {
                    try
                    {
                        int pcsorder = 0;
                        if (mdb.XYZPoints.Where(w => w.Hand == HandIndex).Any())
                        {
                            pcsorder = mdb.XYZPoints.Where(w => w.Hand == HandIndex).Max(t => t.PcsOrder);
                        }
                        var p1 = new XYZPoint
                        {
                            Name = arg.Parameters.GetValue<string>("Name"),
                            X = arg.Parameters.GetValue<double>("X"),
                            Y = arg.Parameters.GetValue<double>("Y"),
                            Z = arg.Parameters.GetValue<double>("Z"),
                            Alias = arg.Parameters.GetValue<string>("Alias"),
                            LazerDocumentIndex = 0,
                            ProductIndex = 0,
                            X1 = 0,
                            Y1 = 0,
                            Hand = HandIndex,
                            IsUse = true,
                            PcsOrder = pcsorder + 1,
                            PcsOrderWork = pcsorder + 1,
                        };
                        mdb.XYZPoints.Add(p1);
                        mdb.SaveChanges();
                        isModified = true;

                        var p = mdb.XYZPoints.FirstOrDefault(p => p.PcsOrderWork == pcsorder + 1 && p.Hand == HandIndex);
                        if (p != null)
                        {
                            PointList1.Add(new XYZPointDisp
                            {
                                Id = p.Id,
                                Alias = p.Alias,
                                Name = p.Name,
                                X = p.X,
                                Y = p.Y,
                                X1 = p.X1,
                                Y1 = p.Y1,
                                LazerDocumentIndex = p.LazerDocumentIndex,
                                ProductIndex = p.ProductIndex + 1,
                                PcsOrderWork = p.PcsOrderWork,
                                IsUse = p.IsUse,
                                HoldMilliseconde = p.HoldMilliseconde,
                                TriggerPressure = p.TriggerPressure
                            });

                            LwPolylineList.Add(new LwPolylineDisp
                            {
                                Id = p.Id,
                                Kind = 2,
                                Hand = p.Hand,
                                Left = 10 + (p.X - 10) / 2,
                                Bottom = 10 + (p.Y - 10) / 2,
                                Width = 10,
                                Height = 10,
                                BorderColor = p.Hand == 0 ? "#7B68EE" : "#FF007F",
                                BorderThickness = 1
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            });
        }
        void ExecuteSelectAllCommand(object obj)
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                bool isHasChecked = false;
                foreach (var product in ProductSelectList)
                {
                    if (product.Checked)
                    {
                        isHasChecked = true;
                        break;
                    }
                }
                if (!isHasChecked)
                {
                    //一个都没选
                    var leftpoints = mdb.XYZPoints.Where(p => p.Hand == HandIndex).OrderBy(p => p.PcsOrderWork);
                    if (leftpoints.Any())
                    {
                        leftpoints.ToList().ForEach(p =>
                        {
                            p.IsUse = obj.ToString() == "0";
                        });
                        mdb.SaveChanges();
                        isModified = true;
                    }
                    foreach (var item in PointList1)
                    {
                        item.IsUse = obj.ToString() == "0";
                    }
                }
                else
                {
                    foreach (var product in ProductSelectList)
                    {
                        if (product.Checked)
                        {
                            var leftpoints = mdb.XYZPoints.Where(p => p.Hand == HandIndex && p.ProductIndex == product.Index).OrderBy(p => p.PcsOrderWork);
                            if (leftpoints.Any())
                            {
                                leftpoints.ToList().ForEach(p =>
                                {
                                    p.IsUse = obj.ToString() == "0";
                                });
                                mdb.SaveChanges();
                                isModified = true;
                            }
                            var list0 = PointList1.Where(x => x.ProductIndex == product.Index + 1);
                            foreach (var item in list0)
                            {
                                item.IsUse = obj.ToString() == "0";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }
        void ExecuteTextBoxLostFocusCommand(object obj)
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                switch (obj.ToString())
                {
                    case "LeftFirst":
                        {
                            var _pointParam = mdb.Params.FirstOrDefault(param => param.Hand == 0 && param.Name == "First");
                            if (_pointParam != null)
                            {
                                var _point = JsonConvert.DeserializeObject<MPoint>(_pointParam.Value);
                                _point.X = LeftFirst.X;
                                _point.Y = LeftFirst.Y;
                                _pointParam.Value = JsonConvert.SerializeObject(_point, Formatting.Indented);
                                mdb.SaveChanges();
                                isModified = true;
                            }
                        }
                        break;
                    case "RightFirst":
                        {
                            var _pointParam = mdb.Params.FirstOrDefault(param => param.Hand == 1 && param.Name == "First");
                            if (_pointParam != null)
                            {
                                var _point = JsonConvert.DeserializeObject<MPoint>(_pointParam.Value);
                                _point.X = RightFirst.X;
                                _point.Y = RightFirst.Y;
                                _pointParam.Value = JsonConvert.SerializeObject(_point, Formatting.Indented);
                                mdb.SaveChanges();
                                isModified = true;
                            }
                        }
                        break;
                    default:
                        break;
                }
                mdb.SaveChanges();
                isModified = true;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }
        void ExecutePointList1SelectCommand(object obj)
        {
            if (obj is XYZPointDisp xyzpoint)
            {
                prePointListSelectedIndex = PointListSelectedIndex;
                Debug.WriteLine(prePointListSelectedIndex);
                var _shaps = LwPolylineList.Where(l => l.BorderThickness == 3);
                if (_shaps.Any())
                {
                    _shaps.ToList().ForEach(l =>
                    {
                        l.BorderColor = lostfocusColor;
                        l.BorderThickness = 1;
                    });
                }
                var _shaps1 = LwPolylineList.FirstOrDefault(l => l.Id == xyzpoint.Id);
                if (_shaps1 != null)
                {
                    lostfocusColor = _shaps1.BorderColor;
                    _shaps1.BorderColor = "#00FF00";
                    _shaps1.BorderThickness = 3;
                }
            }
        }
        async void ExecutePointList1JumpPosCommand(object obj)
        {
            if (obj is XYZPointDisp xyzpoint)
            {
                if (MessageBox.Show($"确认Jump运动到\"{xyzpoint.Alias}\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    IsBusy = true;
                    AxisParm axisX, axisY;
                    double zSafePos;
                    switch (HandIndex)
                    {
                        case 0:
                            axisX = axisCardService.A1;
                            axisY = axisCardService.A2;//一代机
                            break;
                        case 1:
                        default:
                            axisX = axisCardService.A5;
                            axisY = axisCardService.A6;//一代机
                            break;
                    }
                    GTSCard.ServoOn(axisX);//X
                    GTSCard.ServoOn(axisY);//Y
                    GTSCard.AxisPosSet(axisX, GTSCard.GetEnc(axisX));
                    GTSCard.AxisPosSet(axisY, GTSCard.GetEnc(axisY));
                    source1 = new CancellationTokenSource();
                    CancellationToken token = source1.Token;
                    if (pLCService.Connected)
                    {
                        await Task.Run(() => JumpAction(token, (xyzpoint.X + xyzpoint.X1), (xyzpoint.Y + xyzpoint.Y1), axisX, axisY), token).ContinueWith(t => { IsBusy = false; });
                    }
                    else
                    {
                        MessageBox.Show("PLC未连接，无法复位气缸！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
            }
        }
        void ExecutePointList1TeachPosCommand(object obj)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            if (obj is XYZPointDisp xyzpoint)
            {
                if (MessageBox.Show($"确认示教\"{xyzpoint.Alias}\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    switch (HandIndex)
                    {
                        case 0:
                            xyzpoint.X = Math.Round(GTSCard.GetEnc(axisCardService.A5), 3);
                            xyzpoint.Y = Math.Round(GTSCard.GetEnc(axisCardService.A6), 3);
                            break;
                        case 1:
                        default:
                            xyzpoint.X = Math.Round(GTSCard.GetEnc(axisCardService.A1), 3);
                            xyzpoint.Y = Math.Round(GTSCard.GetEnc(axisCardService.A2), 3);
                            break;
                    }
                    var point = mdb.XYZPoints.FirstOrDefault(p => p.Id == xyzpoint.Id);
                    if (point != null)
                    {
                        point.X = xyzpoint.X;
                        point.Y = xyzpoint.Y;
                        mdb.SaveChanges();
                        isModified = true;
                    }
                }
            }
        }
        void ExecutePointList1IsUseCheckCommand(object obj)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            if (obj is XYZPointDisp xyzpoint)
            {
                try
                {
                    var point = mdb.XYZPoints.FirstOrDefault(p => p.Id == xyzpoint.Id);
                    if (point != null)
                    {
                        point.IsUse = xyzpoint.IsUse;
                        mdb.SaveChanges();
                        isModified = true;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                }
            }
        }
        void ExecutePointList1RowEditEndingCommand(object obj)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            if (obj is XYZPointDisp xyzpoint)
            {
                try
                {
                    var point = mdb.XYZPoints.FirstOrDefault(p => p.Id == xyzpoint.Id);
                    if (point != null)
                    {
                        point.X = xyzpoint.X;
                        point.Y = xyzpoint.Y;
                        point.X1 = xyzpoint.X1;
                        point.Y1 = xyzpoint.Y1;
                        point.Name = xyzpoint.Name;
                        point.Alias = xyzpoint.Alias;
                        point.ProductIndex = xyzpoint.ProductIndex - 1;
                        point.HoldMilliseconde = xyzpoint.HoldMilliseconde;
                        point.TriggerPressure = xyzpoint.TriggerPressure;
                        point.LazerDocumentIndex = xyzpoint.LazerDocumentIndex;
                        mdb.SaveChanges();
                        isModified = true;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                }
            }
        }
        void ExecuteSelectHandCommand(object obj)
        {
            selectProduct(int.Parse(obj.ToString()));
        }
        void ExecuteTeachPointCommand(object obj)
        {
            using var mainDb = containerProvider.Resolve<MainDbContext>();
            string dispName = string.Empty;
            switch (obj.ToString())
            {
                case "LeftMark":
                    dispName = "左Mark点";
                    break;
                case "RightMark":
                    dispName = "右Mark点";
                    break; 
                default:
                    break;
            }
            if (MessageBox.Show($"确定示教{dispName}吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                
                switch (obj.ToString())
                {
                    case "LeftMark":
                        {
                            //var _leftDelta = JsonConvert.DeserializeObject<MPoint>(LeftDelta);
                            var _leftMark = new MPoint();
                            LeftMarkDisp.X = _leftMark.X = Math.Round(GTSCard.GetEnc(axisCardService.A1) - LeftDeltaDisp.X, 3);
                            LeftMarkDisp.Y = _leftMark.Y = Math.Round(GTSCard.GetEnc(axisCardService.A2) - LeftDeltaDisp.Y, 3);
                            var _param = mainDb.GlobalParams.FirstOrDefault(param => param.Name == "Mark1");
                            if (_param!=null)
                            {
                                _param.Value = JsonConvert.SerializeObject(_leftMark);
                            }
                        }
                        break;
                    case "RightMark":
                        {
                            //var _rightDelta = JsonConvert.DeserializeObject<MPoint>(RightDelta);
                            var _rightMark = new MPoint();
                            RightMarkDisp.X = _rightMark.X = Math.Round(GTSCard.GetEnc(axisCardService.A5) - RightDeltaDisp.X, 3);
                            RightMarkDisp.Y = _rightMark.Y = Math.Round(GTSCard.GetEnc(axisCardService.A6) - RightDeltaDisp.Y, 3);
                            var _param = mainDb.GlobalParams.FirstOrDefault(param => param.Name == "Mark2");
                            if (_param != null)
                            {
                                _param.Value = JsonConvert.SerializeObject(_rightMark);
                            }
                        }
                        break;                

                    default:
                        break;
                }
            }
            if (mainDb.ChangeTracker.HasChanges())
            {
                mainDb.SaveChanges();
                LoadGlobalParams(); 
            }
        }
        async void ExecuteOpenFileCommand()
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            IsBusy = true;
            await Task.Delay(100);
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Dxf文件(*.dxf)|*.dxf|所有文件|*.*";
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                PointList1.Clear();
                await Task.Run(() =>
                {
                    try
                    {
                        // this check is optional but recommended before loading a DXF file
                        DxfVersion dxfVersion = DxfDocument.CheckDxfFileVersion(ofd.FileName, out var isBinary);
                        // netDxf is only compatible with AutoCad2000 and higher DXF version
                        if (dxfVersion < DxfVersion.AutoCad2000) throw new Exception("dxf版本异常");
                        // load file
                        DxfDocument dxf = DxfDocument.Load(ofd.FileName);
                        double lminx = 0, lminy = 0, rminx = 0, rminy = 0;
                        LwPolyline lwPolylinesBorder = dxf.LwPolylines.FirstOrDefault(p => p.Layer.Name == "外框");
                        if (lwPolylinesBorder != null)
                        {
                            var minx = lwPolylinesBorder.Vertexes.Min(p => p.Position.X);//载具图纸原点X
                            var miny = lwPolylinesBorder.Vertexes.Min(p => p.Position.Y);//载具图纸原点Y
                            var bwidth = lwPolylinesBorder.Vertexes.Max(p => p.Position.X) - minx;
                            var bheight = lwPolylinesBorder.Vertexes.Max(p => p.Position.Y) - miny;
                            BorderWidth = Math.Round(bwidth, 3);
                            BorderHeight = Math.Round(bheight, 3);
                            using var mdb = containerProvider.Resolve<MainDbContext>();
                            var _borderParam = mdb.GlobalParams.FirstOrDefault(param => param.Name == "BorderWidth");
                            if (_borderParam != null)
                            {
                                _borderParam.Value = BorderWidth.ToString();
                            }
                            _borderParam = mdb.GlobalParams.FirstOrDefault(param => param.Name == "BorderHeight");
                            if (_borderParam != null)
                            {
                                _borderParam.Value = BorderHeight.ToString();
                            }
                            if (mdb.ChangeTracker.HasChanges())
                            {
                                mdb.SaveChanges();
                            }
                        }
                        else
                        {
                            throw new Exception("没有外框");
                        }
                            Insert? myleftfirst = dxf.Inserts.FirstOrDefault(p => p.Block.Name == "YD" && p.Layer.Name == "LYD");
                        if (myleftfirst != null)
                        {
                            lminx = myleftfirst.Position.X;
                            lminy = myleftfirst.Position.Y;
                        }
                        else
                        {
                            throw new Exception("没有左原点");
                        }
                        Insert? myrightfirst = dxf.Inserts.FirstOrDefault(p => p.Block.Name == "YD" && p.Layer.Name == "RYD");
                        if (myrightfirst != null)
                        {
                            rminx = myrightfirst.Position.X;
                            rminy = myrightfirst.Position.Y;
                        }
                        else
                        {
                            throw new Exception("没有右原点");
                        }

                        string calibfilepath1 = $"Camera\\Calib\\Left";
                        string calibfilepath2 = $"Camera\\Calib\\Right";
                        if (!File.Exists(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath1, "CalibHomMat2D.tup")))
                        {
                            throw new Exception("未找到左相机标定文件，请先执行相机标定工作");
                        }
                        if (!File.Exists(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath2, "CalibHomMat2D.tup")))
                        {
                            throw new Exception("未找到右相机标定文件，请先执行相机标定工作");
                        }

                        mdb.Database.ExecuteSqlRaw("DELETE FROM XYZPoints");
                        mdb.Database.ExecuteSqlRaw("DELETE FROM FlyGrabPoints");
                        mdb.Database.ExecuteSqlRaw("DELETE FROM VisionPoints");
                        mdb.SaveChanges();
                        isModified = true;
                        #region 点位
                        var leftpcses = dxf.Inserts.Where(p => p.Block.Name == "LDD" && p.Layer.Name == "LHD");
                        if (leftpcses.Any())
                        {
                            var pcsMinx = leftpcses.Min(p => p.Position.X);
                            var pcsMaxx = leftpcses.Max(p => p.Position.X);
                            var gap = pcsMaxx - pcsMinx < 0.5 ? 0.5 : (pcsMaxx - pcsMinx) / 9;
                            var halfgap = gap / 2;
                            int index = 0; int effictiveRowIndex = 0;
                            for (int i = 0; i < 10; i++)
                            {
                                var selectedpcs = leftpcses.Where(p => p.Position.X > pcsMinx - halfgap + i * gap && p.Position.X <= pcsMinx + halfgap + i * gap);
                                if (selectedpcs.Any())
                                {
                                    var selectedpcsList = selectedpcs.ToList();
                                    if (effictiveRowIndex % 2 == 0)
                                    {
                                        //升序
                                        selectedpcsList.Sort((x, y) => x.Position.Y.CompareTo(y.Position.Y));
                                    }
                                    else
                                    {
                                        //降序
                                        selectedpcsList.Sort((x, y) => y.Position.Y.CompareTo(x.Position.Y));
                                    }
                                    foreach (var item in selectedpcsList)
                                    {
                                        var cadx = item.Position.X - lminx + LeftFirst.X;
                                        var cady = item.Position.Y - lminy + LeftFirst.Y;
                                        var text = dxf.MTexts.FirstOrDefault(t => t.Layer.Name == "LHD" && Math.Sqrt(Math.Pow(t.Position.X - item.Position.X, 2) + Math.Pow(t.Position.Y - item.Position.Y, 2)) < 20);
                                        string name = "NA";
                                        if (text != null)
                                        {
                                            name = text.Value;
                                        }
                                        int pcsorder = index++;
                                        mdb.XYZPoints.Add(new XYZPoint
                                        {
                                            Name = name,
                                            Alias = name,
                                            IsUse = true,
                                            PcsOrder = pcsorder,
                                            PcsOrderWork = pcsorder,
                                            X = Math.Round(cadx, 3),
                                            Y = Math.Round(cady, 3),
                                            Hand = 0,
                                            HoldMilliseconde = 0,
                                            TriggerPressure = 100,
                                        });
                                        mdb.VisionPoints.Add(new VisionPoint
                                        {
                                            Name = name,
                                            Hand = 0,
                                            PcsOrder = pcsorder,
                                            Rec1Row1 = 2048 / 2 - 100,
                                            Rec1Column1 = 2448 / 2 - 100,
                                            Rec1Row2 = 2048 / 2 + 100,
                                            Rec1Column2 = 2448 / 2 + 100,
                                            ModelKind = 0,
                                            ST_X = 100,
                                            ST_Y = 100,
                                            ST_Angle = 0,
                                            Target_X = 100,
                                            Target_Y = 100,
                                            Track = 0,
                                            ImagePcsOrder = 0,
                                            ImageKind = 0,
                                            CameraHand = 0,
                                            ScriptFileName = string.Empty
                                        });
                                    }
                                    effictiveRowIndex++;
                                }
                            }
                            mdb.SaveChanges();
                            isModified = true;
                        }

                        var rightpcses = dxf.Inserts.Where(p => p.Block.Name == "RDD" && p.Layer.Name == "RHD");
                        if (rightpcses.Any())
                        {
                            var pcsMinx = rightpcses.Min(p => p.Position.X);
                            var pcsMaxx = rightpcses.Max(p => p.Position.X);
                            var gap = pcsMaxx - pcsMinx < 0.5 ? 0.5 : (pcsMaxx - pcsMinx) / 9;
                            var halfgap = gap / 2;
                            int index = 0; int effictiveRowIndex = 0;
                            for (int i = 0; i < 10; i++)
                            {
                                var selectedpcs = rightpcses.Where(p => p.Position.X > pcsMinx - halfgap + i * gap && p.Position.X <= pcsMinx + halfgap + i * gap);
                                if (selectedpcs.Any())
                                {
                                    var selectedpcsList = selectedpcs.ToList();
                                    if (effictiveRowIndex % 2 == 0)
                                    {
                                        //升序
                                        selectedpcsList.Sort((x, y) => x.Position.Y.CompareTo(y.Position.Y));
                                    }
                                    else
                                    {
                                        //降序
                                        selectedpcsList.Sort((x, y) => y.Position.Y.CompareTo(x.Position.Y));
                                    }
                                    foreach (var item in selectedpcsList)
                                    {
                                        var cadx = item.Position.X - rminx + RightFirst.X;
                                        var cady = item.Position.Y - rminy + RightFirst.Y;
                                        var text = dxf.MTexts.FirstOrDefault(t => t.Layer.Name == "RHD" && Math.Sqrt(Math.Pow(t.Position.X - item.Position.X, 2) + Math.Pow(t.Position.Y - item.Position.Y, 2)) < 20);
                                        string name = "NA";
                                        if (text != null)
                                        {
                                            name = text.Value;
                                        }
                                        int pcsorder = index++;
                                        mdb.XYZPoints.Add(new XYZPoint
                                        {
                                            Name = name,
                                            Alias = name,
                                            IsUse = true,
                                            PcsOrder = pcsorder,
                                            PcsOrderWork = pcsorder,
                                            X = Math.Round(cadx, 3),
                                            Y = Math.Round(cady, 3),
                                            X1 = 0,
                                            Y1 = 0,
                                            Hand = 1,
                                            HoldMilliseconde = 0,
                                            TriggerPressure = 100,
                                        });
                                        mdb.VisionPoints.Add(new VisionPoint
                                        {
                                            Name = name,
                                            Hand = 1,
                                            PcsOrder = pcsorder,
                                            Rec1Row1 = 2048 / 2 - 100,
                                            Rec1Column1 = 2448 / 2 - 100,
                                            Rec1Row2 = 2048 / 2 + 100,
                                            Rec1Column2 = 2448 / 2 + 100,
                                            ModelKind = 0,
                                            ST_X = 100,
                                            ST_Y = 100,
                                            ST_Angle = 0,
                                            Target_X = 100,
                                            Target_Y = 100,
                                            Track = 0,
                                            ImagePcsOrder = 0,
                                            ImageKind = 0,
                                            CameraHand = 1,
                                            ScriptFileName = string.Empty
                                        });
                                    }
                                    effictiveRowIndex++;
                                }
                            }
                            mdb.SaveChanges();
                            isModified = true;
                        }
                        #endregion
                        #region 单拍
                        HOperatorSet.ReadTuple(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath1, "CalibHomMat2D.tup"), out var CalibHomMat2D1);
                        HOperatorSet.AffineTransPoint2d(CalibHomMat2D1, 2048 / 2, 2448 / 2, out var qx, out var qy);
                        var _leftCameraCalib = JsonConvert.DeserializeObject<MPoint>(LeftCameraCalib);
                        var leftdeltaX = _leftCameraCalib.X - qx.D;
                        var leftdeltaY = _leftCameraCalib.Y - qy.D;

                        var leftgrabs = dxf.Circles.Where(c => c.Layer.Name == "LDD");
                        if (leftgrabs.Any())
                        {
                            var pcsMinx = leftgrabs.Min(p => p.Center.X);
                            var pcsMaxx = leftgrabs.Max(p => p.Center.X);
                            var gap = pcsMaxx - pcsMinx < 0.5 ? 0.5 : (pcsMaxx - pcsMinx) / 5;
                            var halfgap = gap / 2;
                            int index = 0; int effictiveRowIndex = 0;
                            for (int i = 0; i < 6; i++)
                            {
                                var selectedpcs = leftgrabs.Where(p => p.Center.X > pcsMinx - halfgap + i * gap && p.Center.X <= pcsMinx + halfgap + i * gap);
                                if (selectedpcs.Any())
                                {
                                    var selectedpcsList = selectedpcs.ToList();
                                    if (effictiveRowIndex % 2 == 0)
                                    {
                                        //升序
                                        selectedpcsList.Sort((x, y) => x.Center.Y.CompareTo(y.Center.Y));
                                    }
                                    else
                                    {
                                        //降序
                                        selectedpcsList.Sort((x, y) => y.Center.Y.CompareTo(x.Center.Y));
                                    }
                                    foreach (var item in selectedpcsList)
                                    {
                                        var cadx = item.Center.X - lminx + LeftFirst.X;
                                        var cady = item.Center.Y - lminy + LeftFirst.Y;
                                        var hpoints = mdb.XYZPoints.Where(p => p.Hand == 0).Select(p => new { PcsOrder = p.PcsOrder, Distance = Math.Sqrt(Math.Pow(p.X - cadx, 2) + Math.Pow(p.Y - cady, 2)) }); //组成新集合                                    
                                        if (hpoints.Any())
                                        {
                                            var _arr = hpoints.ToList().OrderBy(p => p.Distance).ToArray();
                                            var vpoint = mdb.VisionPoints.FirstOrDefault(point => point.Hand == 0 && point.PcsOrder == _arr[0].PcsOrder);
                                            if (vpoint != null)
                                            {
                                                int pcsorder = index++;
                                                vpoint.Track = 0;
                                                vpoint.ImagePcsOrder = pcsorder;
                                                vpoint.ImageKind = 0;
                                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                                {
                                                    X = Math.Round(cadx + leftdeltaX, 3),
                                                    Y = Math.Round(cady + leftdeltaY, 3),
                                                    Z = 0,
                                                    PcsOrder = pcsorder,
                                                    Hand = 0,
                                                    Track = 0,
                                                    Kind = 0,
                                                    UseLight1 = true,
                                                    UseLight2 = true
                                                });
                                            }
                                        }
                                    }
                                    effictiveRowIndex++;
                                }
                            }
                            mdb.SaveChanges();
                            isModified = true;
                        }

                        HOperatorSet.ReadTuple(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath2, "CalibHomMat2D.tup"), out var CalibHomMat2D2);
                        HOperatorSet.AffineTransPoint2d(CalibHomMat2D2, 2048 / 2, 2448 / 2, out qx, out qy);
                        var _rightCameraCalib = JsonConvert.DeserializeObject<MPoint>(RightCameraCalib);
                        var rightdeltaX = _rightCameraCalib.X - qx.D;
                        var rightdeltaY = _rightCameraCalib.Y - qy.D;

                        var rightgrabs = dxf.Circles.Where(c => c.Layer.Name == "RDD");
                        if (rightgrabs.Any())
                        {
                            var pcsMinx = rightgrabs.Min(p => p.Center.X);
                            var pcsMaxx = rightgrabs.Max(p => p.Center.X);
                            var gap = pcsMaxx - pcsMinx < 0.5 ? 0.5 : (pcsMaxx - pcsMinx) / 5;
                            var halfgap = gap / 2;
                            int index = 0; int effictiveRowIndex = 0;
                            for (int i = 0; i < 6; i++)
                            {
                                var selectedpcs = rightgrabs.Where(p => p.Center.X > pcsMinx - halfgap + i * gap && p.Center.X <= pcsMinx + halfgap + i * gap);
                                if (selectedpcs.Any())
                                {
                                    var selectedpcsList = selectedpcs.ToList();
                                    if (effictiveRowIndex % 2 == 0)
                                    {
                                        //升序
                                        selectedpcsList.Sort((x, y) => x.Center.Y.CompareTo(y.Center.Y));
                                    }
                                    else
                                    {
                                        //降序
                                        selectedpcsList.Sort((x, y) => y.Center.Y.CompareTo(x.Center.Y));
                                    }
                                    foreach (var item in selectedpcsList)
                                    {
                                        var cadx = item.Center.X - rminx + RightFirst.X;
                                        var cady = item.Center.Y - rminy + RightFirst.Y;
                                        var hpoints = mdb.XYZPoints.Where(p => p.Hand == 1).Select(p => new { PcsOrder = p.PcsOrder, Distance = Math.Sqrt(Math.Pow(p.X - cadx, 2) + Math.Pow(p.Y - cady, 2)) }); //组成新集合                                    
                                        if (hpoints.Any())
                                        {
                                            var _arr = hpoints.ToList().OrderBy(p => p.Distance).ToArray();
                                            var vpoint = mdb.VisionPoints.FirstOrDefault(point => point.Hand == 1 && point.PcsOrder == _arr[0].PcsOrder);
                                            if (vpoint != null)
                                            {
                                                int pcsorder = index++;
                                                vpoint.Track = 0;
                                                vpoint.ImagePcsOrder = pcsorder;
                                                vpoint.ImageKind = 0;
                                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                                {
                                                    X = Math.Round(cadx + rightdeltaX, 3),
                                                    Y = Math.Round(cady + rightdeltaY, 3),
                                                    Z = 0,
                                                    PcsOrder = pcsorder,
                                                    Hand = 1,
                                                    Track = 0,
                                                    Kind = 0,
                                                    UseLight1 = true,
                                                    UseLight2 = true
                                                });
                                            }
                                        }
                                    }
                                    effictiveRowIndex++;
                                }
                            }
                            mdb.SaveChanges();
                            isModified = true;
                        }
                        #endregion

                        #region 飞拍
                        var leftpolylines = dxf.LwPolylines.Where(l => l.Layer.Name == "LFP");
                        if (leftpolylines.Any())
                        {
                            var polylinelist = leftpolylines.ToList();
                            // 升序
                            polylinelist.Sort((x, y) => x.Vertexes.Min(v => v.Position.Y).CompareTo(y.Vertexes.Min(v => v.Position.Y)));
                            for (int i = 0; i < polylinelist.Count; i++)
                            {
                                //插入路径
                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                {
                                    PcsOrder = 0,
                                    Hand = 0,
                                    Track = i,
                                    Kind = 2,
                                    X = Math.Round(polylinelist[i].Vertexes[0].Position.X - lminx + LeftFirst.X + leftdeltaX, 3),
                                    Y = Math.Round(polylinelist[i].Vertexes[0].Position.Y - lminy + LeftFirst.Y + leftdeltaY, 3),
                                    Z = 0,
                                    UseLight1 = true,
                                    UseLight2 = true
                                });
                                int _endIndx = polylinelist[i].Vertexes.Count - 1;
                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                {
                                    PcsOrder = 1,
                                    Hand = 0,
                                    Track = i,
                                    Kind = 2,
                                    X = Math.Round(polylinelist[i].Vertexes[_endIndx].Position.X - lminx + LeftFirst.X + leftdeltaX, 3),
                                    Y = Math.Round(polylinelist[i].Vertexes[_endIndx].Position.Y - lminy + LeftFirst.Y + leftdeltaY, 3),
                                    Z = 0,
                                    UseLight1 = true,
                                    UseLight2 = true
                                });

                                var _minY = polylinelist[i].Vertexes[0].Position.Y - 5;
                                var _maxY = polylinelist[i].Vertexes[0].Position.Y + 5;
                                int _pcsOrder = 0;
                                var circles = dxf.Circles.Where(circle => circle.Layer.Name == "LFP" && circle.Center.Y >= _minY && circle.Center.Y < _maxY);
                                if (circles != null)
                                {
                                    var circleList = circles.ToList();
                                    //升序
                                    circleList.Sort((x, y) => Math.Abs(x.Center.X - polylinelist[i].Vertexes[0].Position.X).CompareTo(Math.Abs(y.Center.X - polylinelist[i].Vertexes[0].Position.X)));

                                    foreach (var item in circleList)
                                    {
                                        var cadx = item.Center.X - lminx + LeftFirst.X;
                                        var cady = polylinelist[i].Vertexes[0].Position.Y - lminy + LeftFirst.Y;
                                        var hpoints = mdb.XYZPoints.Where(p => p.Hand == 0).Select(p => new { PcsOrder = p.PcsOrder, Distance = Math.Sqrt(Math.Pow(p.X - cadx, 2) + Math.Pow(p.Y - cady, 2)) }); //组成新集合                                    
                                        if (hpoints.Any())
                                        {
                                            var _arr = hpoints.ToList().OrderBy(p => p.Distance).ToArray();
                                            var vpoint = mdb.VisionPoints.FirstOrDefault(point => point.Hand == 0 && point.PcsOrder == _arr[0].PcsOrder);
                                            if (vpoint != null)
                                            {
                                                int pcsorder = _pcsOrder++;
                                                vpoint.Track = i;
                                                vpoint.ImagePcsOrder = pcsorder;
                                                vpoint.ImageKind = 1;
                                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                                {
                                                    PcsOrder = pcsorder,
                                                    Track = i,
                                                    Hand = 0,
                                                    Kind = 1,
                                                    X = Math.Round(cadx + leftdeltaX, 3),
                                                    Y = Math.Round(cady + leftdeltaY, 3),
                                                    Z = 0,
                                                    UseLight1 = true,
                                                    UseLight2 = true
                                                });
                                            }
                                        }

                                    }
                                }
                            }
                            mdb.SaveChanges();
                            isModified = true;
                        }

                        var rightpolylines = dxf.LwPolylines.Where(l => l.Layer.Name == "RFP");
                        if (rightpolylines.Any())
                        {
                            var polylinelist = rightpolylines.ToList();
                            // 升序
                            polylinelist.Sort((x, y) => x.Vertexes.Min(v => v.Position.Y).CompareTo(y.Vertexes.Min(v => v.Position.Y)));
                            for (int i = 0; i < polylinelist.Count; i++)
                            {
                                //插入路径
                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                {
                                    PcsOrder = 0,
                                    Hand = 1,
                                    Track = i,
                                    Kind = 2,
                                    X = Math.Round(polylinelist[i].Vertexes[0].Position.X - rminx + RightFirst.X + rightdeltaX, 3),
                                    Y = Math.Round(polylinelist[i].Vertexes[0].Position.Y - rminy + RightFirst.Y + rightdeltaY, 3),
                                    Z = 0,
                                    UseLight1 = true,
                                    UseLight2 = true
                                });
                                int _endIndx = polylinelist[i].Vertexes.Count - 1;
                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                {
                                    PcsOrder = 1,
                                    Hand = 1,
                                    Track = i,
                                    Kind = 2,
                                    X = Math.Round(polylinelist[i].Vertexes[_endIndx].Position.X - rminx + RightFirst.X + rightdeltaX, 3),
                                    Y = Math.Round(polylinelist[i].Vertexes[_endIndx].Position.Y - rminy + RightFirst.Y + rightdeltaY, 3),
                                    Z = 0,
                                    UseLight1 = true,
                                    UseLight2 = true
                                });

                                var _minY = polylinelist[i].Vertexes[0].Position.Y - 5;
                                var _maxY = polylinelist[i].Vertexes[0].Position.Y + 5;
                                int _pcsOrder = 0;
                                var circles = dxf.Circles.Where(circle => circle.Layer.Name == "RFP" && circle.Center.Y >= _minY && circle.Center.Y < _maxY);
                                if (circles != null)
                                {
                                    var circleList = circles.ToList();
                                    //升序
                                    circleList.Sort((x, y) => Math.Abs(x.Center.X - polylinelist[i].Vertexes[0].Position.X).CompareTo(Math.Abs(y.Center.X - polylinelist[i].Vertexes[0].Position.X)));

                                    foreach (var item in circleList)
                                    {
                                        var cadx = item.Center.X - rminx + RightFirst.X;
                                        var cady = polylinelist[i].Vertexes[0].Position.Y - rminy + RightFirst.Y;
                                        var hpoints = mdb.XYZPoints.Where(p => p.Hand == 1).Select(p => new { PcsOrder = p.PcsOrder, Distance = Math.Sqrt(Math.Pow(p.X - cadx, 2) + Math.Pow(p.Y - cady, 2)) }); //组成新集合                                    
                                        if (hpoints.Any())
                                        {
                                            var _arr = hpoints.ToList().OrderBy(p => p.Distance).ToArray();
                                            var vpoint = mdb.VisionPoints.FirstOrDefault(point => point.Hand == 1 && point.PcsOrder == _arr[0].PcsOrder);
                                            if (vpoint != null)
                                            {
                                                int pcsorder = _pcsOrder++;
                                                vpoint.Track = i;
                                                vpoint.ImagePcsOrder = pcsorder;
                                                vpoint.ImageKind = 1;
                                                mdb.FlyGrabPoints.Add(new FlyGrabPoint
                                                {
                                                    PcsOrder = pcsorder,
                                                    Track = i,
                                                    Hand = 1,
                                                    Kind = 1,
                                                    X = Math.Round(cadx + rightdeltaX, 3),
                                                    Y = Math.Round(cady + rightdeltaY, 3),
                                                    Z = 0,
                                                    UseLight1 = true,
                                                    UseLight2 = true
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                            mdb.SaveChanges();
                            isModified = true;
                        }
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }));
                    }
                });
                LoadLwPolyList();
                aggregator.SendMessage("UpdateDispMap", "Update");
                MessageBox.Show("导入图纸完成", "信息");
            }
            IsBusy = false;
        }
        #endregion
        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            if (source1 != null)
            {
                source1.Cancel();
            }
            if (isModified)
            {
                aggregator.SendMessage("ReLoadParam", "Run");
            }
        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入
            HandIndex = 0;
            using var mdb = containerProvider.Resolve<MainDbContext>();
            var _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "Mark1");
            if (_param != null)
            {
                var _leftMark = JsonConvert.DeserializeObject<MPoint>(_param.Value);
                LeftMarkDisp = new XYPointDisp
                {
                    X = _leftMark.X,
                    Y = _leftMark.Y
                };
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "Delta1");
            if (_param != null)
            {
                var _leftDelta = JsonConvert.DeserializeObject<MPoint>(_param.Value);
                LeftDeltaDisp = new XYPointDisp
                {
                    X = _leftDelta.X,
                    Y = _leftDelta.Y
                };
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "Mark2");
            if (_param != null)
            {
                var _rightMark = JsonConvert.DeserializeObject<MPoint>(_param.Value);
                RightMarkDisp = new XYPointDisp
                {
                    X = _rightMark.X,
                    Y = _rightMark.Y
                };
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "Delta2");
            if (_param != null)
            {
                var _rightDelta = JsonConvert.DeserializeObject<MPoint>(_param.Value);
                RightDeltaDisp = new XYPointDisp
                {
                    X = _rightDelta.X,
                    Y = _rightDelta.Y
                };
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "BorderWidth");
            if (_param != null)
            {
                BorderWidth = double.Parse(_param.Value);
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "BorderHeight");
            if (_param != null)
            {
                BorderHeight = double.Parse(_param.Value);
            }

            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "CameraCalib1");
            if (_param != null)
            {
                LeftCameraCalib = _param.Value;
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "CameraCalib2");
            if (_param != null)
            {
                RightCameraCalib = _param.Value;
            }
            {
                var loginstate = _authnAndAuthzService.GetLoginState();
                CurRole = loginstate.Role;
            }
            LoadLwPolyList();
            LoadParamFromDB();
        }
        #endregion
        #region 构造函数 
        public PointsPageViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            IsBusy = false;
            PointListSelectedIndex = -1;
            LwPolylineList = new ObservableCollection<LwPolylineDisp>();
            PointList1 = new ObservableCollection<XYZPointDisp>();
            ProductSelectList = new ObservableCollection<ProductSelect1>();
            pLCService = containerProvider.Resolve<IPLCService>("PLC");
            axisCardService = containerProvider.Resolve<IAxisCardService>("GTSCard");
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
            aggregator.ResgiterMessage(arg =>
            {
                switch (arg.Message)
                {
                    case "EMG":
                        {
                            if (source1 != null)
                            {
                                source1.Cancel();
                            }
                        }
                        break;
                    case "ChangePartNum":
                        LoadLwPolyList();
                        LoadParamFromDB();
                        break;
                    default:
                        break;
                }
            }, "Run");
            aggregator.ResgiterMessageUI(arg =>
            {
                try
                {
                    string[] strs = arg.Message.Split(";");
                    switch (strs[0])
                    {
                        case "UpdateState":
                            var loginstate = _authnAndAuthzService.GetLoginState();
                            CurRole = loginstate.Role;                            
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                }
            }, "Auth");
        }
        #endregion
        #region 功能函数 
        void LoadLwPolyList()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                DrawWidth = (BorderWidth + 40) / 2;
                DrawHeight = (BorderHeight + 40) / 2;
                LwPolylineList.Clear();
                LwPolylineList.Add(new LwPolylineDisp
                {
                    Id = 0,
                    Kind = 0,
                    Hand = 0,
                    Left = 10,
                    Bottom = 10,
                    Width = BorderWidth / 2,
                    Height = BorderHeight / 2,
                    BorderColor = "#0000FF",
                    BorderThickness = 1
                });
                var _leftpoints = mdb.XYZPoints.Where(p => p.Hand == 0).OrderByDescending(p => p.PcsOrder);
                if (_leftpoints.Any())
                {
                    _leftpoints.ToList().ForEach(p =>
                    {
                        LwPolylineList.Add(new LwPolylineDisp
                        {
                            Id = p.Id,
                            Kind = 2,
                            Hand = 0,
                            Left = 10 + (p.X - 10) / 2,
                            Bottom = 10 + (p.Y - 10) / 2,
                            Width = 10,
                            Height = 10,
                            BorderColor = "#7B68EE",
                            BorderThickness = 1
                        });
                    });
                }
                var _rightpoints = mdb.XYZPoints.Where(p => p.Hand == 1).OrderByDescending(p => p.PcsOrder);
                if (_rightpoints.Any())
                {
                    _rightpoints.ToList().ForEach(p =>
                    {
                        LwPolylineList.Add(new LwPolylineDisp
                        {
                            Id = p.Id,
                            Kind = 2,
                            Hand = 1,
                            Left = 10 + (p.X - 10) / 2,
                            Bottom = 10 + (p.Y - 10) / 2,
                            Width = 10,
                            Height = 10,
                            BorderColor = "#FF007F",
                            BorderThickness = 1
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }
        private void LoadParamFromDB()
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "XYJogSpeed");
            if (_mParam != null)
            {
                mxYJogSpeed = double.Parse(_mParam.Value);
            }
            _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ZJogSpeed");
            if (_mParam != null)
            {
                mzJogSpeed = double.Parse(_mParam.Value);
            }
            _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ZSafePos" && m.Hand == 0);
            if (_mParam != null)
            {
                mz1SafePos = double.Parse(_mParam.Value);
            }
            _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ZSafePos" && m.Hand == 1);
            if (_mParam != null)
            {
                mz2SafePos = double.Parse(_mParam.Value);
            }

            _mParam = mdb.Params.FirstOrDefault(m => m.Name == "First" && m.Hand == 0);
            if (_mParam != null)
            {
                try
                {
                    var _point = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                    LeftFirst = new XYPointDisp { X = _point.X, Y = _point.Y };
                }
                catch
                {
                    LeftFirst = new XYPointDisp { X = 0, Y = 0 };
                    MPoint _point1 = new MPoint { X = 0, Y = 0 };
                    _mParam.Value = JsonConvert.SerializeObject(_point1, Formatting.Indented);
                    _mParam.Type = typeof(MPoint).Name;
                    mdb.SaveChanges();
                    isModified = true;
                }
            }
            else
            {
                LeftFirst = new XYPointDisp { X = 0, Y = 0 };
                MPoint _point = new MPoint { X = 0, Y = 0 };
                mdb.Params.Add(new Param
                {
                    Name = "First",
                    Hand = 0,
                    Type = typeof(MPoint).Name,
                    Value = JsonConvert.SerializeObject(_point, Formatting.Indented)
                });
                mdb.SaveChanges();
                isModified = true;
            }
            _mParam = mdb.Params.FirstOrDefault(m => m.Name == "First" && m.Hand == 1);
            if (_mParam != null)
            {
                try
                {
                    var _point = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                    RightFirst = new XYPointDisp { X = _point.X, Y = _point.Y };
                }
                catch
                {
                    RightFirst = new XYPointDisp { X = 0, Y = 0 };
                    MPoint _point1 = new MPoint { X = 0, Y = 0 };
                    _mParam.Value = JsonConvert.SerializeObject(_point1, Formatting.Indented);
                    _mParam.Type = typeof(MPoint).Name;
                    mdb.SaveChanges();
                    isModified = true;
                }
            }
            else
            {
                RightFirst = new XYPointDisp { X = 0, Y = 0 };
                MPoint _point = new MPoint { X = 0, Y = 0 };
                mdb.Params.Add(new Param
                {
                    Name = "First",
                    Hand = 1,
                    Type = typeof(MPoint).Name,
                    Value = JsonConvert.SerializeObject(_point, Formatting.Indented)
                });
                mdb.SaveChanges();
                isModified = true;
            }

            ProductSelectList.Clear();
            PointList1.Clear();
            var leftpoints = mdb.XYZPoints.Where(p => p.Hand == 0).OrderBy(p => p.PcsOrderWork);
            if (leftpoints.Any())
            {
                leftpoints.ToList().ForEach(p =>
                {
                    var product = ProductSelectList.FirstOrDefault(x => x.Index == p.ProductIndex);
                    if (product == null)
                    {
                        ProductSelectList.Add(new ProductSelect1()
                        {
                            Index = p.ProductIndex,
                            Name = $"产品{p.ProductIndex + 1}",
                            Checked = false
                        });
                    }
                    PointList1.Add(new XYZPointDisp
                    {
                        Id = p.Id,
                        Alias = p.Alias,
                        Name = p.Name,
                        X = p.X,
                        Y = p.Y,
                        X1 = p.X1,
                        Y1 = p.Y1,
                        ProductIndex = p.ProductIndex + 1,
                        PcsOrderWork = p.PcsOrderWork,
                        IsUse = p.IsUse,
                        HoldMilliseconde = p.HoldMilliseconde,
                        TriggerPressure = p.TriggerPressure,
                        LazerDocumentIndex = p.LazerDocumentIndex
                    });
                });
            }
        }
        void LoadGlobalParams()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MainDbContext>();
                var
                    _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "Mark1");
                if (_mParam != null)
                {                   
                    var MarkDisp = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                    LeftMarkDisp.X = MarkDisp.X;
                    LeftMarkDisp.Y = MarkDisp.Y;
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "Mark2");
                if (_mParam != null)
                {
                    var MarkDisp = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                    RightMarkDisp.X = MarkDisp.X;
                    RightMarkDisp.Y = MarkDisp.Y;
                }
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "Delta1");
                if (_mParam != null)
                {
                  var Delta = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                    LeftDeltaDisp.X= Delta.X;
                    LeftDeltaDisp.Y= Delta.Y;
                }                
                _mParam = mdb.GlobalParams.FirstOrDefault(m => m.Name == "Delta2");
                if (_mParam != null)
                {
                    var Delta = JsonConvert.DeserializeObject<MPoint>(_mParam.Value);
                    RightDeltaDisp.X=Delta.X;
                    RightDeltaDisp.Y= Delta.Y;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void JumpAction(CancellationToken token, double tartgetX, double tartgetY, AxisParm axisX, AxisParm axisY)
        {
            try
            {
                int stepnum = 0;
                while (true)
                {
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                    switch (stepnum)
                    {
                        case 0:
                            if (!GTSCard.GetDi(axisX.CardNo, 0) && HandIndex == 0 || !GTSCard.GetDi(axisX.CardNo, 4) && HandIndex == 1)
                            {
                                if (HandIndex == 0)//复位气缸
                                {
                                    pLCService.WriteMCoil(2103, true);
                                    pLCService.WriteMCoil(2102, false);
                                }
                                else
                                {
                                    pLCService.WriteMCoil(2101, true);
                                    pLCService.WriteMCoil(2100, false);
                                }
                            }
                            stepnum = 1;
                            break;
                        case 1:
                            if (!GTSCard.GetDi(axisX.CardNo, 1) && HandIndex == 0 || !GTSCard.GetDi(axisX.CardNo, 5) && HandIndex == 1)
                            {
                                GTSCard.AxisPosMove(ref axisX, tartgetX, mxYJogSpeed);
                                GTSCard.AxisPosMove(ref axisY, tartgetY, mxYJogSpeed);
                                stepnum = 2;
                            }
                            break;
                        case 2:
                            if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                            {
                                //if (HandIndex == 0)//置位
                                //{
                                //    pLCService.WriteMCoil(2102, true);
                                //    pLCService.WriteMCoil(2103, false);
                                //}
                                //else
                                //{
                                //    pLCService.WriteMCoil(2100, true);
                                //    pLCService.WriteMCoil(2101, false);
                                //}
                                //stepnum = 3;
                                return;
                            }
                            break;
                        //case 3:
                        //    if (!GTSCard.GetDi(axisX.CardNo, 0) && HandIndex == 0 || !GTSCard.GetDi(axisX.CardNo, 4) && HandIndex == 1)
                        //    {
                        //        return;
                        //    }
                        //    break;
                        default:
                            break;
                    }
                    System.Threading.Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                Debug.WriteLine(ex.Message);
            }
        }
        private void GoAction(CancellationToken token, double tartgetX, double tartgetY, AxisParm axisX, AxisParm axisY)
        {
            try
            {
                int stepnum = 0;
                while (true)
                {
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                    switch (stepnum)
                    {
                        case 0:
                            {
                                GTSCard.AxisPosMove(ref axisX, tartgetX, mxYJogSpeed);
                                GTSCard.AxisPosMove(ref axisY, tartgetY, mxYJogSpeed);
                                stepnum = 1;
                            }
                            break;
                        case 1:
                            if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                            {
                                return;
                            }
                            break;
                        default:
                            break;
                    }
                    System.Threading.Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                Debug.WriteLine(ex.Message);
            }

        }

        private void selectProduct(int hand001)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            HandIndex = hand001;
            PointList1.Clear();
            var _shaps = LwPolylineList.Where(l => l.BorderThickness == 3);
            if (_shaps.Any())
            {
                _shaps.ToList().ForEach(l =>
                {
                    l.BorderColor = lostfocusColor;
                    l.BorderThickness = 1;
                });
            }
            ProductSelectList.Clear();
            var leftpoints = mdb.XYZPoints.Where(p => p.Hand == HandIndex).OrderBy(p => p.PcsOrderWork);
            if (leftpoints.Any())
            {
                leftpoints.ToList().ForEach(p =>
                {
                    var product = ProductSelectList.FirstOrDefault(x => x.Index == p.ProductIndex);
                    if (product == null)
                    {
                        ProductSelectList.Add(new ProductSelect1()
                        {
                            Index = p.ProductIndex,
                            Name = $"产品{p.ProductIndex + 1}",
                            Checked = false
                        });
                    }
                    PointList1.Add(new XYZPointDisp
                    {
                        Id = p.Id,
                        Alias = p.Alias,
                        Name = p.Name,
                        X = p.X,
                        Y = p.Y,
                        X1 = p.X1,
                        Y1 = p.Y1,
                        ProductIndex = p.ProductIndex + 1,
                        PcsOrderWork = p.PcsOrderWork,
                        IsUse = p.IsUse,
                        LazerDocumentIndex = p.LazerDocumentIndex,
                        TriggerPressure = p.TriggerPressure,
                    });
                });
            }
        }

        #endregion
    }
    public class ProductSelect1
    {
        public int Index { get; set; }
        public string Name { get; set; }
        public bool Checked { get; set; }
    }
}
