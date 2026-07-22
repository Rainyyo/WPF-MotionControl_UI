using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Service;
using HalconDotNet;
using HandyControl.Tools.Extension;
using Microsoft.EntityFrameworkCore;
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
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using ViewROI;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels.Page.CameraPage
{
    public class TechFlyPointPageViewModel: NavigationViewModel
    {
        #region 变量
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        private readonly IAxisCardService gTSCard;
        private int handIndex = 0;
        private CancellationTokenSource? source0, source1, source3;
        private readonly IHIKCameraService leftCamera;
        private readonly IHIKCameraService rightCamera;
        private int SigleGrabSCPD = 2000;
        private double CameraExposureTime = 200;
        private AxisParm axisX, axisY, axisZ;
        private double ZSafe, mzJogSpeed, mxYJogSpeed;
        private double BornH;
        private HTuple CalibHomMat2D2;
        private MPoint CameraCalib;
        #endregion
        #region 属性
        private int flyLineCount;
        public int FlyLineCount
        {
            get { return flyLineCount; }
            set { SetProperty(ref flyLineCount, value); }
        }
        private int selectedLineNumer;
        public int SelectedLineNumer
        {
            get { return selectedLineNumer; }
            set { SetProperty(ref selectedLineNumer, value); }
        }
        private ObservableCollection<int> lineNumbers;
        public ObservableCollection<int> LineNumbers
        {
            get { return lineNumbers; }
            set { SetProperty(ref lineNumbers, value); }
        }
        private ObservableCollection<ManulFlyPoint> pointList1;
        public ObservableCollection<ManulFlyPoint> PointList1
        {
            get { return pointList1; }
            set { SetProperty(ref pointList1, value); }
        }
        #region halcon
        private HImage cameraImage0;
        public HImage CameraImage0
        {
            get { return cameraImage0; }
            set { SetProperty(ref cameraImage0, value); }
        }
        private bool cameraRepaint0;
        public bool CameraRepaint0
        {
            get { return cameraRepaint0; }
            set { SetProperty(ref cameraRepaint0, value); }
        }
        private ObservableCollection<ROI> cameraROIList0 = new ObservableCollection<ROI>();
        public ObservableCollection<ROI> CameraROIList0
        {
            get { return cameraROIList0; }
            set { SetProperty(ref cameraROIList0, value); }
        }
        private HObject cameraAppendHObject0;
        public HObject CameraAppendHObject0
        {
            get { return cameraAppendHObject0; }
            set { SetProperty(ref cameraAppendHObject0, value); }
        }
        private HMsgEntry cameraAppendHMessage0;
        public HMsgEntry CameraAppendHMessage0
        {
            get { return cameraAppendHMessage0; }
            set { SetProperty(ref cameraAppendHMessage0, value); }
        }
        private Tuple<string, object> cameraGCStyle0;
        public Tuple<string, object> CameraGCStyle0
        {
            get { return cameraGCStyle0; }
            set { SetProperty(ref cameraGCStyle0, value); }
        }
        #endregion
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private double pathStartPointX;
        public double PathStartPointX
        {
            get { return pathStartPointX; }
            set { SetProperty(ref pathStartPointX, value); }
        }
        private double pathStartPointY;
        public double PathStartPointY
        {
            get { return pathStartPointY; }
            set { SetProperty(ref pathStartPointY, value); }
        }
        private double pathEndPointX;
        public double PathEndPointX
        {
            get { return pathEndPointX; }
            set { SetProperty(ref pathEndPointX, value); }
        }
        private double pathEndPointY;
        public double PathEndPointY
        {
            get { return pathEndPointY; }
            set { SetProperty(ref pathEndPointY, value); }
        }
        private ObservableCollection<VisionProgramDisp> scriptNameList = new ObservableCollection<VisionProgramDisp>();
        public ObservableCollection<VisionProgramDisp> ScriptNameList
        {
            get { return scriptNameList; }
            set { SetProperty(ref scriptNameList, value); }
        }
        private double zUpDist;
        public double ZUpDist
        {
            get { return zUpDist; }
            set { SetProperty(ref zUpDist, value); }
        }
        private double cameraGrabZPos;
        public double CameraGrabZPos
        {
            get { return cameraGrabZPos; }
            set { SetProperty(ref cameraGrabZPos, value); }
        }
        private double weldZ;
        public double WeldZ
        {
            get { return weldZ; }
            set { SetProperty(ref weldZ, value); }
        }
        private double weldD;
        public double WeldD
        {
            get { return weldD; }
            set { SetProperty(ref weldD, value); }
        }
        private double holdMilliseconde;
        public double HoldMilliseconde
        {
            get { return holdMilliseconde; }
            set { SetProperty(ref holdMilliseconde, value); }
        }
        private int mLazerDocumentIndex;
        public int MLazerDocumentIndex
        {
            get { return mLazerDocumentIndex; }
            set { SetProperty(ref mLazerDocumentIndex, value); }
        }
        private int mProductIndex;
        public int MProductIndex
        {
            get { return mProductIndex; }
            set { SetProperty(ref mProductIndex, value); }
        }
        private VisionProgramDisp scriptNameSelectedItem;
        public VisionProgramDisp ScriptNameSelectedItem
        {
            get { return scriptNameSelectedItem; }
            set { SetProperty(ref scriptNameSelectedItem, value); }
        }
        private double posEncX;
        public double PosEncX
        {
            get { return posEncX; }
            set { SetProperty(ref posEncX, value); }
        }
        private double posEncY;
        public double PosEncY
        {
            get { return posEncY; }
            set { SetProperty(ref posEncY, value); }
        }
        private double posEncZ;
        public double PosEncZ
        {
            get { return posEncZ; }
            set { SetProperty(ref posEncZ, value); }
        }
        private Role curRole;
        public Role CurRole
        {
            get { return curRole; }
            set { SetProperty(ref curRole, value); }
        }
        #endregion
        #region 命令
        private DelegateCommand<object> setFlyLineCountCommand;
        public DelegateCommand<object> SetFlyLineCountCommand =>
            setFlyLineCountCommand ?? (setFlyLineCountCommand = new DelegateCommand<object>(ExecuteSetFlyLineCountCommand));
        private DelegateCommand<object> liveGrabCommand;
        public DelegateCommand<object> LiveGrabCommand =>
            liveGrabCommand ?? (liveGrabCommand = new DelegateCommand<object>(ExecuteLiveGrabCommand));
        private DelegateCommand<object> selectHandCommand;
        public DelegateCommand<object> SelectHandCommand =>
            selectHandCommand ?? (selectHandCommand = new DelegateCommand<object>(ExecuteSelectHandCommand));
        private DelegateCommand<object> lineNumberSelectionChangedCommand;
        public DelegateCommand<object> LineNumberSelectionChangedCommand =>
            lineNumberSelectionChangedCommand ?? (lineNumberSelectionChangedCommand = new DelegateCommand<object>(ExecuteLineNumberSelectionChangedCommand));
        private DelegateCommand<object> pointList1IsUseCheckCommand;
        public DelegateCommand<object> PointList1IsUseCheckCommand =>
            pointList1IsUseCheckCommand ?? (pointList1IsUseCheckCommand = new DelegateCommand<object>(ExecutePointList1IsUseCheckCommand));
        private DelegateCommand<object> textBoxLostFocusCommand;
        public DelegateCommand<object> TextBoxLostFocusCommand =>
            textBoxLostFocusCommand ?? (textBoxLostFocusCommand = new DelegateCommand<object>(ExecuteTextBoxLostFocusCommand));
        private DelegateCommand autoSortCurrentLineCommand;
        public DelegateCommand AutoSortCurrentLineCommand =>
            autoSortCurrentLineCommand ?? (autoSortCurrentLineCommand = new DelegateCommand(ExecuteAutoSortCurrentLineCommand));
        private DelegateCommand modifyFlyDirectionCommand;
        public DelegateCommand ModifyFlyDirectionCommand =>
            modifyFlyDirectionCommand ?? (modifyFlyDirectionCommand = new DelegateCommand(ExecuteModifyFlyDirectionCommand));
        private DelegateCommand<object> teachFlyPointCommand;
        public DelegateCommand<object> TeachFlyPointCommand =>
            teachFlyPointCommand ?? (teachFlyPointCommand = new DelegateCommand<object>(ExecuteTeachFlyPointCommand));
        private DelegateCommand<object> jumpFlyPointCommand;
        public DelegateCommand<object> JumpFlyPointCommand =>
            jumpFlyPointCommand ?? (jumpFlyPointCommand = new DelegateCommand<object>(ExecuteJumpFlyPointCommand));
        private DelegateCommand<object> teachPointCommand;
        public DelegateCommand<object> TeachPointCommand =>
            teachPointCommand ?? (teachPointCommand = new DelegateCommand<object>(ExecuteTeachPointCommand));
        private DelegateCommand<object> jumpPointCommand;
        public DelegateCommand<object> JumpPointCommand =>
            jumpPointCommand ?? (jumpPointCommand = new DelegateCommand<object>(ExecuteJumpPointCommand));
        private DelegateCommand<object> oneKeySetIsUseCommand;
        public DelegateCommand<object> OneKeySetIsUseCommand =>
            oneKeySetIsUseCommand ?? (oneKeySetIsUseCommand = new DelegateCommand<object>(ExecuteOneKeySetIsUseCommand));
        private DelegateCommand resetCommand;
        public DelegateCommand ResetCommand =>
            resetCommand ?? (resetCommand = new DelegateCommand(ExecuteResetCommand));
        private DelegateCommand addPointCommand;
        public DelegateCommand AddPointCommand =>
            addPointCommand ?? (addPointCommand = new DelegateCommand(ExecuteAddPointCommand));
        private DelegateCommand<object> deletePointCommand;
        public DelegateCommand<object> DeletePointCommand =>
            deletePointCommand ?? (deletePointCommand = new DelegateCommand<object>(ExecuteDeletePointCommand));
        private DelegateCommand setLazerDocumentIndexLineCommand;
        public DelegateCommand SetLazerDocumentIndexLineCommand =>
            setLazerDocumentIndexLineCommand ?? (setLazerDocumentIndexLineCommand = new DelegateCommand(ExecuteSetLazerDocumentIndexLineCommand));
        private DelegateCommand<object> setLazerDocumentIndexCommand;
        public DelegateCommand<object> SetLazerDocumentIndexCommand =>
            setLazerDocumentIndexCommand ?? (setLazerDocumentIndexCommand = new DelegateCommand<object>(ExecuteSetLazerDocumentIndexCommand));
        private DelegateCommand setProductIndexLineCommand;
        public DelegateCommand SetProductIndexLineCommand =>
            setProductIndexLineCommand ?? (setProductIndexLineCommand = new DelegateCommand(ExecuteSetProductIndexLineCommand));
        private DelegateCommand<object> setProductIndexCommand;
        public DelegateCommand<object> SetProductIndexCommand =>
            setProductIndexCommand ?? (setProductIndexCommand = new DelegateCommand<object>(ExecuteSetProductIndexCommand));
        private DelegateCommand setScriptNameLineCommand;
        public DelegateCommand SetScriptNameLineCommand =>
            setScriptNameLineCommand ?? (setScriptNameLineCommand = new DelegateCommand(ExecuteSetScriptNameLineCommand));
        private DelegateCommand<object> setScriptNameCommand;
        public DelegateCommand<object> SetScriptNameCommand =>
            setScriptNameCommand ?? (setScriptNameCommand = new DelegateCommand<object>(ExecuteSetScriptNameCommand));
        private DelegateCommand<object> setAllParamCommand;
        public DelegateCommand<object> SetAllParamCommand =>
            setAllParamCommand ?? (setAllParamCommand = new DelegateCommand<object>(ExecuteSetAllParamCommand));

        void ExecuteSetAllParamCommand(object obj)
        {
            try
            {
                switch (obj.ToString())
                {
                    case "CameraGrabZPos":
                        {
                            if (MessageBox.Show($"确认设置全部\"{(handIndex == 0 ? "左" : "右")}手拍照高度\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                            {
                                using var mDb = containerProvider.Resolve<MDbContext>();
                                var points = mDb.FlyGrabPoints.Where(x => x.Hand == handIndex);
                                if (points.Any())
                                {
                                    var list = points.ToList();
                                    foreach (var point in list)
                                    {
                                        point.Z = CameraGrabZPos;
                                    }
                                    mDb.SaveChanges();
                                }
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteSetScriptNameCommand(object obj)
        {
            if (obj is ManulFlyPoint disp)
            {
                if (ScriptNameSelectedItem != null)
                {
                    if (MessageBox.Show($"确认设置\"{SelectedLineNumer + 1}\"行\"{disp.MIndex}\"点模型吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        disp.ScriptFileName = $"{ScriptNameSelectedItem.Id}|{ScriptNameSelectedItem.Name}";
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var scripts = mdb.VisionScripts.Where(x => x.PointId == disp.PointId);
                        if (scripts.Any())
                        {
                            var list = scripts.ToList();
                            //有脚本
                            var script = list.FirstOrDefault(x => x.ScriptFileName == JsonConvert.SerializeObject(ScriptNameSelectedItem));
                            if (script == null)
                            {
                                //但是没有这一个
                                int pcsorder = list.Min(x => x.PcsOrder);

                                foreach (var script1 in list)
                                {
                                    script1.PcsOrder += 1;
                                }
                                mdb.VisionScripts.Add(new VisionScript()
                                {
                                    PointId = disp.PointId,
                                    ScriptFileName = JsonConvert.SerializeObject(ScriptNameSelectedItem),
                                    PcsOrder = pcsorder,
                                    IsUse = true
                                });
                                mdb.SaveChanges();
                            }
                        }
                        else
                        {
                            //没有脚本
                            mdb.VisionScripts.Add(new VisionScript()
                            {
                                PointId = disp.PointId,
                                ScriptFileName = JsonConvert.SerializeObject(ScriptNameSelectedItem),
                                PcsOrder = 0,
                                IsUse = true
                            });
                            mdb.SaveChanges();
                        }
                    }
                }

            }
        }
        void ExecuteSetScriptNameLineCommand()
        {
            if (PointList1.Count > 0 && ScriptNameSelectedItem != null)
            {
                if (MessageBox.Show($"确认设置\"{SelectedLineNumer + 1}\"整行模型吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    foreach (var disp in PointList1)
                    {
                        disp.ScriptFileName = $"{ScriptNameSelectedItem.Id}|{ScriptNameSelectedItem.Name}";
                        var scripts = mdb.VisionScripts.Where(x => x.PointId == disp.PointId);
                        if (scripts.Any())
                        {
                            var list = scripts.ToList();
                            //有脚本
                            var script = list.FirstOrDefault(x => x.ScriptFileName == JsonConvert.SerializeObject(ScriptNameSelectedItem));
                            if (script == null)
                            {
                                //但是没有这一个
                                int pcsorder = list.Min(x => x.PcsOrder);

                                foreach (var script1 in list)
                                {
                                    script1.PcsOrder += 1;
                                }
                                mdb.VisionScripts.Add(new VisionScript()
                                {
                                    PointId = disp.PointId,
                                    ScriptFileName = JsonConvert.SerializeObject(ScriptNameSelectedItem),
                                    PcsOrder = pcsorder,
                                    IsUse = true
                                });
                                mdb.SaveChanges();
                            }
                        }
                        else
                        {
                            //没有脚本
                            mdb.VisionScripts.Add(new VisionScript()
                            {
                                PointId = disp.PointId,
                                ScriptFileName = JsonConvert.SerializeObject(ScriptNameSelectedItem),
                                PcsOrder = 0,
                                IsUse = true
                            });
                            mdb.SaveChanges();
                        }
                    }
                }
            }
        }
        void ExecuteSetProductIndexCommand(object obj)
        {
            if (obj is ManulFlyPoint disp)
            {
                if (MessageBox.Show($"确认设置\"{SelectedLineNumer + 1}\"行\"{disp.MIndex}\"点产品号吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    disp.ProductIndex = MProductIndex;
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var point = mdb.XYZPoints.FirstOrDefault(x => x.Id == disp.PointId);
                    if (point != null)
                    {
                        point.ProductIndex = MProductIndex - 1;
                    }
                    mdb.SaveChanges();
                }
            }
        }
        void ExecuteSetProductIndexLineCommand()
        {
            if (PointList1.Count > 0)
            {
                if (MessageBox.Show($"确认设置\"{SelectedLineNumer + 1}\"整行产品号吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    foreach (var disp in PointList1)
                    {
                        disp.ProductIndex = MProductIndex;
                        var point = mdb.XYZPoints.FirstOrDefault(x => x.Id == disp.PointId);
                        if (point != null)
                        {
                            point.ProductIndex = MProductIndex - 1;
                        }
                    }
                    mdb.SaveChanges();
                }
            }
        }
        void ExecuteSetLazerDocumentIndexCommand(object obj)
        {
            if (obj is ManulFlyPoint disp)
            {
                if (MessageBox.Show($"确认设置\"{SelectedLineNumer + 1}\"行\"{disp.MIndex}\"点文档号吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    disp.LazerDocumentIndex = MLazerDocumentIndex;
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var point = mdb.XYZPoints.FirstOrDefault(x => x.Id == disp.PointId);
                    if (point != null)
                    {
                        point.LazerDocumentIndex = MLazerDocumentIndex - 1;
                    }
                    mdb.SaveChanges();
                }
            }
        }
        void ExecuteSetLazerDocumentIndexLineCommand()
        {
            if (PointList1.Count > 0)
            {
                if (MessageBox.Show($"确认设置\"{SelectedLineNumer + 1}\"整行文档号吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    foreach (var disp in PointList1)
                    {
                        disp.LazerDocumentIndex = MLazerDocumentIndex;
                        var point = mdb.XYZPoints.FirstOrDefault(x => x.Id == disp.PointId);
                        if (point != null)
                        {
                            point.LazerDocumentIndex = MLazerDocumentIndex - 1;
                        }
                    }
                    mdb.SaveChanges();
                }
            }
        }
        void ExecuteDeletePointCommand(object obj)
        {
            if (obj is ManulFlyPoint disp)
            {
                if (MessageBox.Show($"确认删除\"{SelectedLineNumer + 1}\"行\"{disp.MIndex}\"飞拍点位吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var flyPoints = mdb.FlyGrabPoints.Where(x => x.Id == disp.FlyPointId);
                        if (flyPoints.Any())
                        {
                            mdb.FlyGrabPoints.RemoveRange(flyPoints);
                            mdb.SaveChanges();
                        }
                        var visionPoints = mdb.VisionPoints.Where(x => x.Id == disp.VisionPointId);
                        if (visionPoints.Any())
                        {
                            var list = visionPoints.ToList();
                            foreach (var visionPoint in list)
                            {
                                var points1 = mdb.XYZPoints.Where(x => x.PcsOrder == visionPoint.PcsOrder && x.Hand == visionPoint.Hand);
                                if (points1.Any())
                                {
                                    var pointList = points1.ToList();
                                    foreach (var point in pointList)
                                    {
                                        var scripts = mdb.VisionScripts.Where(x => x.PointId == point.Id);
                                        if (scripts.Any())
                                        {
                                            mdb.VisionScripts.RemoveRange(scripts);
                                        }
                                    }
                                    mdb.XYZPoints.RemoveRange(points1);
                                }
                            }
                            mdb.VisionPoints.RemoveRange(visionPoints);
                            mdb.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                        logger.Error(msg);
                        MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    LoadPointFromDb(SelectedLineNumer, handIndex);
                }
            }
        }
        void ExecuteAddPointCommand()
        {
            if (MessageBox.Show($"确认添加\"{SelectedLineNumer + 1}\"行飞拍点位吗", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    int pcsOrder = 0;
                    if (PointList1.Count > 0)
                    {
                        pcsOrder = PointList1.Max(x => x.ImagePcsOrder) + 1;
                    }
                    double xpos = Math.Round(GTSCard.GetEnc(axisX), 3);
                    double ypos = Math.Round(GTSCard.GetEnc(axisY), 3);
                    double zpos = Math.Round(GTSCard.GetEnc(axisZ), 3);
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    mdb.FlyGrabPoints.Add(new FlyGrabPoint()
                    {
                        PcsOrder = pcsOrder,
                        Hand = handIndex,
                        Track = SelectedLineNumer,
                        Kind = 1,
                        X = xpos,
                        Y = ypos,
                        Z = CameraGrabZPos,
                        UseLight1 = true,
                        UseLight2 = true
                    });
                    //mdb.SaveChanges();
                    var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Hand == handIndex && x.Track == SelectedLineNumer && x.Kind == 1 && x.PcsOrder == pcsOrder);
                    if (flyPoint != null)
                    {
                        int pointPcsOrder = 0;
                        var _points = mdb.XYZPoints.Where(x => x.Hand == handIndex);
                        if (_points.Any())
                        {
                            pointPcsOrder = _points.Max(x => x.PcsOrder) + 1;
                        }
                        string name = $"{(handIndex == 0 ? "L" : "R")}{SelectedLineNumer + 1}{pcsOrder + 1}";
                        HOperatorSet.AffineTransPoint2d(CalibHomMat2D2, 2048 / 2, 2448 / 2, out var qx, out var qy);
                        var deltaX = qx.D - CameraCalib.X;
                        var deltaY = qy.D - CameraCalib.Y;
                        mdb.XYZPoints.Add(new XYZPoint
                        {
                            Name = name,
                            Alias = name,
                            IsUse = true,
                            PcsOrder = pointPcsOrder,
                            PcsOrderWork = pointPcsOrder,
                            X = Math.Round(flyPoint.X + deltaX, 3),
                            Y = Math.Round(flyPoint.Y + deltaY, 3),
                            Z = WeldZ,
                           
                         
                            Hand = handIndex,
                            HoldMilliseconde = HoldMilliseconde
                        });
                        mdb.VisionPoints.Add(new VisionPoint
                        {
                            Name = name,
                            Hand = handIndex,
                            PcsOrder = pointPcsOrder,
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
                            Track = flyPoint.Track,
                            ImagePcsOrder = flyPoint.PcsOrder,
                            ImageKind = 1,
                            CameraHand = handIndex
                        });
                        //mdb.SaveChanges();
                    }
                    if (mdb.ChangeTracker.HasChanges())
                    {
                        mdb.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    var msg= $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                    logger.Error(msg);
                    MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                LoadPointFromDb(SelectedLineNumer, handIndex);
                aggregator.SendMessage("UpdateDispMap", "Run");
            }
        }
        void ExecuteResetCommand()
        {
            if (MessageBox.Show("确定重置所有数据吗？\n操作将清空所有点位数据。\n请谨慎操作！", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    mdb.Database.ExecuteSqlRaw("DELETE FROM XYZPoints");
                    mdb.Database.ExecuteSqlRaw("DELETE FROM FlyGrabPoints");
                    mdb.Database.ExecuteSqlRaw("DELETE FROM VisionPoints");
                    mdb.Database.ExecuteSqlRaw("DELETE FROM VisionScripts");
                    mdb.SaveChanges();
                    for (int i = 0; i < FlyLineCount; i++)
                    {
                        for (int hand_i = 0; hand_i < 2; hand_i++)
                        {
                            mdb.FlyGrabPoints.Add(new FlyGrabPoint()
                            {
                                PcsOrder = 0,
                                Hand = hand_i,
                                Track = i,
                                Kind = 2,
                                X = 0,
                                Y = 0,
                                Z = CameraGrabZPos,
                                UseLight1 = true,
                                UseLight2 = true
                            });
                            mdb.FlyGrabPoints.Add(new FlyGrabPoint()
                            {
                                PcsOrder = 1,
                                Hand = hand_i,
                                Track = i,
                                Kind = 2,
                                X = 0,
                                Y = 0,
                                Z = CameraGrabZPos,
                                UseLight1 = true,
                                UseLight2 = true
                            });
                        }
                    }
                    mdb.SaveChanges();
                }
                catch (Exception ex)
                {
                    var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                    logger.Error(msg);
                    MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                LoadPointFromDb(SelectedLineNumer, handIndex);
                aggregator.SendMessage("UpdateDispMap", "Run");
            }
        }
        void ExecuteOneKeySetIsUseCommand(object obj)
        {
            if (PointList1.Count > 0)
            {
                if (MessageBox.Show($"确定一键{(obj.ToString() == "0" ? "启用" : "禁用")}\"{SelectedLineNumer + 1}\"行所有点吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        foreach (var disp in PointList1)
                        {
                            disp.IsUse = obj.ToString() == "0";
                            var point = mdb.XYZPoints.FirstOrDefault(x => x.Id == disp.PointId);
                            if (point != null)
                            {
                                point.IsUse = obj.ToString() == "0";
                            }
                        }
                        mdb.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                        logger.Error(msg);
                        MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        void ExecuteJumpPointCommand(object obj)
        {
            try
            {
                switch (obj.ToString())
                {
                    case "StartPoint":
                        {
                            if (MessageBox.Show($"确定运动到\"{SelectedLineNumer + 1}\"行\"起始\"点吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                IsBusy = true;
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Track == SelectedLineNumer && x.Hand == handIndex && x.Kind == 2 && x.PcsOrder == 0);
                                if (flyPoint != null)
                                {
                                    source0 = new CancellationTokenSource();
                                    CancellationToken token = source0.Token;
                                    Task.Run(() => JumpAction(token, flyPoint.X, flyPoint.Y, flyPoint.Z), token).ContinueWith(t => { IsBusy = false; });
                                }
                            }
                        }
                        break;
                    case "EndPoint":
                        {
                            if (MessageBox.Show($"确定运动到\"{SelectedLineNumer + 1}\"行\"终止\"点坐标吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                IsBusy = true;
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Track == SelectedLineNumer && x.Hand == handIndex && x.Kind == 2 && x.PcsOrder == 1);
                                if (flyPoint != null)
                                {
                                    source0 = new CancellationTokenSource();
                                    CancellationToken token = source0.Token;
                                    Task.Run(() => JumpAction(token, flyPoint.X, flyPoint.Y, flyPoint.Z), token).ContinueWith(t => { IsBusy = false; });
                                }
                            }
                        }
                        break;
                    case "CameraGrabZPos":
                        {
                            if (MessageBox.Show($"确定运动到\"拍照高度\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                source0 = new CancellationTokenSource();
                                CancellationToken token = source0.Token;
                                Task.Run(() => GoAction(token, axisZ, CameraGrabZPos, mzJogSpeed), token).ContinueWith(t => { IsBusy = false; });
                            }
                        }
                        break;
                    case "WeldZ":
                        {
                            if (MessageBox.Show($"确定运动到\"默认焊接高度\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                source0 = new CancellationTokenSource();
                                CancellationToken token = source0.Token;
                                Task.Run(() => GoAction(token, axisZ, WeldZ, mzJogSpeed), token).ContinueWith(t => { IsBusy = false; });
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteTeachPointCommand(object obj)
        {
            try
            {
                switch (obj.ToString())
                {
                    case "StartPoint":
                        {
                            if (MessageBox.Show($"确定示教\"{SelectedLineNumer + 1}\"行\"起始\"点坐标吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                double xpos = Math.Round(GTSCard.GetEnc(axisX), 3);
                                double ypos = Math.Round(GTSCard.GetEnc(axisY), 3);
                                double zpos = Math.Round(GTSCard.GetEnc(axisZ), 3);
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Track == SelectedLineNumer && x.Hand == handIndex && x.Kind == 2 && x.PcsOrder == 0);
                                if (flyPoint != null)
                                {
                                    PathStartPointX = flyPoint.X = xpos;
                                    PathStartPointY = flyPoint.Y = ypos;
                                    flyPoint.Z = zpos;
                                    mdb.SaveChanges();
                                }
                            }
                        }
                        break;
                    case "EndPoint":
                        {
                            if (MessageBox.Show($"确定示教\"{SelectedLineNumer + 1}\"行\"终止\"点坐标吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                double xpos = Math.Round(GTSCard.GetEnc(axisX), 3);
                                double ypos = Math.Round(GTSCard.GetEnc(axisY), 3);
                                double zpos = Math.Round(GTSCard.GetEnc(axisZ), 3);
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Track == SelectedLineNumer && x.Hand == handIndex && x.Kind == 2 && x.PcsOrder == 1);
                                if (flyPoint != null)
                                {
                                    PathEndPointX = flyPoint.X = xpos;
                                    PathEndPointY = flyPoint.Y = ypos;
                                    flyPoint.Z = zpos;
                                    mdb.SaveChanges();
                                }
                            }
                        }
                        break;
                    case "CameraGrabZPos":
                        {
                            if (MessageBox.Show($"确定示教\"拍照高度\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                double zpos = Math.Round(GTSCard.GetEnc(axisZ), 3);
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraGrabZPos" && m.Hand == handIndex);
                                if (_mParam != null)
                                {
                                    CameraGrabZPos = zpos;
                                    _mParam.Value = CameraGrabZPos.ToString();
                                    mdb.SaveChanges();
                                }
                            }
                        }
                        break;
                    case "WeldD":
                        {
                            if (MessageBox.Show($"确定示教\"测高基准值\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                //编码器
                                var auxiliaryPosEnc = Math.Round(GTSCard.GetEnc(0, (short)(handIndex == 0 ? 9 : 10)) / 1000, 3);
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "WeldD" && m.Hand == handIndex);
                                if (_mParam != null)
                                {
                                    WeldD = auxiliaryPosEnc;
                                    _mParam.Value = WeldD.ToString();
                                    mdb.SaveChanges();
                                }
                            }
                        }
                        break;
                    case "WeldZ":
                        {
                            if (MessageBox.Show($"确定示教\"默认焊接高度\"吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                double zpos = Math.Round(GTSCard.GetEnc(axisZ), 3);
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "WeldZ" && m.Hand == handIndex);
                                if (_mParam != null)
                                {
                                    WeldZ = zpos;
                                    _mParam.Value = WeldZ.ToString();
                                    mdb.SaveChanges();
                                }
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        void ExecuteJumpFlyPointCommand(object obj)
        {
            if (obj is ManulFlyPoint disp)
            {
                if (MessageBox.Show($"确定运动到\"{SelectedLineNumer + 1}\"行\"{disp.MIndex}\"点吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        IsBusy = true;
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Id == disp.FlyPointId);
                        if (flyPoint != null)
                        {
                            source0 = new CancellationTokenSource();
                            CancellationToken token = source0.Token;
                            Task.Run(() => JumpAction(token, flyPoint.X, flyPoint.Y, flyPoint.Z), token).ContinueWith(t => { IsBusy = false; });
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                        logger.Error(msg);
                        MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        void ExecuteTeachFlyPointCommand(object obj)
        {
            if (obj is ManulFlyPoint disp)
            {
                if (MessageBox.Show($"确定示教\"{SelectedLineNumer + 1}\"行\"{disp.MIndex}\"点坐标吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        double xpos = Math.Round(GTSCard.GetEnc(axisX), 3);
                        double ypos = Math.Round(GTSCard.GetEnc(axisY), 3);
                        double zpos = Math.Round(GTSCard.GetEnc(axisZ), 3);
                        disp.XPos = xpos;
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Id == disp.FlyPointId);
                        if (flyPoint != null)
                        {
                            flyPoint.X = xpos;
                            flyPoint.Y = ypos;
                            flyPoint.Z = zpos;
                            mdb.SaveChanges();

                            var point = mdb.XYZPoints.FirstOrDefault(x => x.Id == disp.PointId);
                            if (point != null)
                            {
                                HOperatorSet.AffineTransPoint2d(CalibHomMat2D2, 2048 / 2, 2448 / 2, out var qx, out var qy);
                                var deltaX = qx.D - CameraCalib.X;
                                var deltaY = qy.D - CameraCalib.Y;

                                point.X = xpos + deltaX;
                                point.Y = ypos + deltaY;
                                mdb.SaveChanges();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                        logger.Error(msg);
                        MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    aggregator.SendMessage("UpdateDispMap", "Run");
                }
            }
        }
        void ExecuteModifyFlyDirectionCommand()
        {
            if (LineNumbers.Count > 0 && PointList1.Count > 0)
            {
                if (MessageBox.Show($"确定调整\"{SelectedLineNumer + 1}\"行左右扫描方向吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var pathPoints = mdb.FlyGrabPoints.Where(x => x.Kind == 2 && x.Track == SelectedLineNumer && x.Hand == handIndex);
                        if (pathPoints.Any())
                        {
                            var list1 = pathPoints.OrderBy(x => x.PcsOrder).ToList();

                            int box01 = list1[list1.Count - 1].PcsOrder;
                            list1[list1.Count - 1].PcsOrder = list1[0].PcsOrder;
                            list1[0].PcsOrder = box01;
                            mdb.SaveChanges();
                        }

                        AutoSortCurrentLine();
                        LoadPointFromDb(SelectedLineNumer, handIndex);
                    }
                    catch (Exception ex)
                    {
                        var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                        logger.Error(msg);
                        MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
            }
        }
        void ExecuteAutoSortCurrentLineCommand()
        {
            if (LineNumbers.Count > 0 && PointList1.Count > 0)
            {
                if (MessageBox.Show($"确定重新排\"{SelectedLineNumer + 1}\"行方向吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    AutoSortCurrentLine();
                    LoadPointFromDb(SelectedLineNumer, handIndex);
                }
            }
        }
        void ExecuteTextBoxLostFocusCommand(object obj)
        {
            try
            {
                switch (obj.ToString())
                {
                    case "ZUpDist":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ZUpDist" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = ZUpDist.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "PathStartPointX":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var pathPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Kind == 2 && x.Track == SelectedLineNumer && x.Hand == handIndex && x.PcsOrder == 0);
                            if (pathPoint != null)
                            {
                                pathPoint.X = PathStartPointX;
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "PathStartPointY":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var pathPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Kind == 2 && x.Track == SelectedLineNumer && x.Hand == handIndex && x.PcsOrder == 0);
                            if (pathPoint != null)
                            {
                                pathPoint.Y = PathStartPointY;
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "PathEndPointX":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var pathPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Kind == 2 && x.Track == SelectedLineNumer && x.Hand == handIndex && x.PcsOrder == 1);
                            if (pathPoint != null)
                            {
                                pathPoint.X = PathEndPointX;
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "PathEndPointY":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var pathPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Kind == 2 && x.Track == SelectedLineNumer && x.Hand == handIndex && x.PcsOrder == 1);
                            if (pathPoint != null)
                            {
                                pathPoint.Y = PathEndPointY;
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "CameraGrabZPos":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraGrabZPos" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = CameraGrabZPos.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "WeldZ":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "WeldZ" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = WeldZ.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    case "WeldD":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "WeldD" && m.Hand == handIndex);
                            if (_mParam != null)
                            {
                                _mParam.Value = WeldZ.ToString();
                                mdb.SaveChanges();
                                double WeldH = Math.Round(BornH - WeldD, 3);
                                var _mParam2 = mdb.Params.FirstOrDefault(m => m.Name == "WeldH" && m.Hand == handIndex);
                                if (_mParam2 != null)
                                {
                                    _mParam2.Value = WeldH.ToString();
                                    mdb.SaveChanges();
                                }
                            }
                        }
                        break;
                    case "HoldMilliseconde":
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "HoldMilliseconde" && m.Hand == 0);
                            if (_mParam != null)
                            {
                                _mParam.Value = HoldMilliseconde.ToString();
                                mdb.SaveChanges();
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecutePointList1IsUseCheckCommand(object obj)
        {
            if (obj is ManulFlyPoint flypoint)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var point = mdb.XYZPoints.FirstOrDefault(p => p.Id == flypoint.PointId);
                    if (point != null)
                    {
                        point.IsUse = flypoint.IsUse;
                        mdb.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                    logger.Error(msg);
                    MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        void ExecuteLineNumberSelectionChangedCommand(object obj)
        {
            LoadPointFromDb(int.Parse(obj.ToString()), handIndex);
        }
        void ExecuteSelectHandCommand(object obj)
        {
            handIndex = obj.ToString() == "0" ? 0 : 1;

            switch (handIndex)
            {
                case 0:
                    {
                        axisX = gTSCard.A1;
                        axisY = gTSCard.A2;
                        axisZ = gTSCard.A3;
                    }
                    break;
                case 1:
                    {
                        axisX = gTSCard.A5;
                        axisY = gTSCard.A6;
                        axisZ = gTSCard.A7;
                    }
                    break;
                default:
                    break;
            }

            LoadParamFromDb();
            LoadPointFromDb(SelectedLineNumer, handIndex);
        }
        void ExecuteLiveGrabCommand(object obj)
        {
            if ((bool)obj)
            {
                source1 = new CancellationTokenSource();
                CancellationToken token = source1.Token;
                Task.Run(() => ContinueGrab(token), token);
            }
            else
            {
                source1?.Cancel();
            }
        }
        void ExecuteSetFlyLineCountCommand(object obj)
        {
            try
            {
                if (obj is bool v1)
                {
                    if (!v1)
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyLineCount");
                        if (_mParam != null)
                        {
                            _mParam.Value = FlyLineCount.ToString();
                            mdb.SaveChanges();
                        }
                        PointList1.Clear();
                        LineNumbers.Clear();
                        for (int i = 0; i < FlyLineCount; i++)
                        {
                            LineNumbers.Add(i + 1);
                            //添加飞拍起点和终点
                            for (int hand_i = 0; hand_i < 2; hand_i++)
                            {
                                var pathPoints2 = mdb.FlyGrabPoints.Where(x => x.Kind == 2 && x.Track == i && x.Hand == hand_i);
                                if (!pathPoints2.Any())
                                {
                                    mdb.FlyGrabPoints.Add(new FlyGrabPoint()
                                    {
                                        PcsOrder = 0,
                                        Hand = hand_i,
                                        Track = i,
                                        Kind = 2,
                                        X = 0,
                                        Y = 0,
                                        Z = CameraGrabZPos,
                                        UseLight1 = true,
                                        UseLight2 = true
                                    });
                                    mdb.FlyGrabPoints.Add(new FlyGrabPoint()
                                    {
                                        PcsOrder = 1,
                                        Hand = hand_i,
                                        Track = i,
                                        Kind = 2,
                                        X = 0,
                                        Y = 0,
                                        Z = CameraGrabZPos,
                                        UseLight1 = true,
                                        UseLight2 = true
                                    });
                                    mdb.SaveChanges();
                                }
                            }
                        }
                        if (LineNumbers.Count > 0)
                        {
                            SelectedLineNumer = 0;
                        }
                        LoadPointFromDb(SelectedLineNumer, handIndex);
                        //删除飞拍路径
                        var pathPoints = mdb.FlyGrabPoints.Where(x => x.Kind == 2 && x.Track >= FlyLineCount);
                        if (pathPoints.Any())
                        {
                            mdb.FlyGrabPoints.RemoveRange(pathPoints);
                            mdb.SaveChanges();
                        }
                        //删除单拍点
                        var flyPoints1 = mdb.FlyGrabPoints.Where(x => x.Kind == 0);
                        if (flyPoints1.Any())
                        {
                            mdb.FlyGrabPoints.RemoveRange(flyPoints1);
                            mdb.SaveChanges();
                        }
                        var visionPoints1 = mdb.VisionPoints.Where(x => x.ImageKind == 0);
                        if (visionPoints1.Any())
                        {
                            var list = visionPoints1.ToList();
                            foreach (var visionPoint in list)
                            {
                                var points1 = mdb.XYZPoints.Where(x => x.PcsOrder == visionPoint.PcsOrder);
                                if (points1.Any())
                                {
                                    var pointList = points1.ToList();
                                    foreach (var point in pointList)
                                    {
                                        var scripts = mdb.VisionScripts.Where(x => x.PointId == point.Id);
                                        if (scripts.Any())
                                        {
                                            mdb.VisionScripts.RemoveRange(scripts);
                                        }
                                    }
                                    mdb.XYZPoints.RemoveRange(points1);
                                }
                            }
                            mdb.VisionPoints.RemoveRange(visionPoints1);
                            mdb.SaveChanges();
                        }

                        var flyPoints = mdb.FlyGrabPoints.Where(x => x.Kind == 1 && x.Track >= FlyLineCount);
                        if (flyPoints.Any())
                        {
                            mdb.FlyGrabPoints.RemoveRange(flyPoints);
                            mdb.SaveChanges();
                        }

                        var visionPoints = mdb.VisionPoints.Where(x => x.Track >= FlyLineCount);
                        if (visionPoints.Any())
                        {
                            var list = visionPoints.ToList();
                            foreach (var visionPoint in list)
                            {
                                var points1 = mdb.XYZPoints.Where(x => x.PcsOrder == visionPoint.PcsOrder);
                                if (points1.Any())
                                {
                                    var pointList = points1.ToList();
                                    foreach (var point in pointList)
                                    {
                                        var scripts = mdb.VisionScripts.Where(x => x.PointId == point.Id);
                                        if (scripts.Any())
                                        {
                                            mdb.VisionScripts.RemoveRange(scripts);
                                        }
                                    }
                                    mdb.XYZPoints.RemoveRange(points1);
                                }
                            }
                            mdb.VisionPoints.RemoveRange(visionPoints);
                            mdb.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        #endregion
        #region 导航
        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            UpdateAuthState();
            LoadParamFromDb();
            LoadVisionProgramFromDb();
            LineNumbers.Clear();
            for (int i = 0; i < FlyLineCount; i++)
            {
                LineNumbers.Add(i + 1);
            }
            SelectedLineNumer = 0;
            axisX = gTSCard.A1;
            axisY = gTSCard.A2;
            axisZ = gTSCard.A3;
            LoadPointFromDb(SelectedLineNumer, handIndex);
            source3 = new CancellationTokenSource();
            CancellationToken token = source3.Token;
            Task.Run(() => UpdateAction(token), token);
        }
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {
            source0?.Cancel();
            source1?.Cancel();
            source3?.Cancel();
            CameraImage0 = null;
        }
        #endregion
        public TechFlyPointPageViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            IsBusy = false;
            PathStartPointX = 0;
            PathStartPointY = 0;
            MLazerDocumentIndex = 1;
            MProductIndex = 1;
            LineNumbers = new ObservableCollection<int>();
            PointList1 = new ObservableCollection<ManulFlyPoint>();
            _authnAndAuthzService = containerProvider.Resolve<IAuthnAndAuthzService>();
            gTSCard = containerProvider.Resolve<IAxisCardService>("GTSCard");
            leftCamera = containerProvider.Resolve<IHIKCameraService>("LeftCamera");
            rightCamera = containerProvider.Resolve<IHIKCameraService>("RightCamera");
            aggregator.ResgiterMessageUI(arg =>
            {
                switch (arg.Message)
                {                   
                    case "ChangePartNum":
                        LoadParamFromDb();
                        LoadVisionProgramFromDb();
                        LoadPointFromDb(SelectedLineNumer, handIndex);
                        break;
                    default:
                        break;
                }
            }, "Run");
            aggregator.ResgiterMessageUI(arg => {
                try
                {
                    string[] strs = arg.Message.Split(";");
                    switch (strs[0])
                    {
                        case "UpdateState":
                            UpdateAuthState();
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                    logger.Error(msg);
                    MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }, "Auth");
        }
        #region 功能函数
        private void LoadParamFromDb()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "FlyLineCount");
                if (_mParam != null)
                {
                    FlyLineCount = int.Parse(_mParam.Value);
                }
                else
                {
                    FlyLineCount = 4;
                    mdb.Params.Add(new Param()
                    {
                        Name = "FlyLineCount",
                        Type = typeof(string).Name,
                        Value = FlyLineCount.ToString(),
                        Hand = 0
                    });
                    mdb.SaveChanges();
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "HoldMilliseconde");
                if (_mParam != null)
                {
                    HoldMilliseconde = double.Parse(_mParam.Value);
                }
                else
                {
                    HoldMilliseconde = 0;
                    mdb.Params.Add(new Param()
                    {
                        Name = "HoldMilliseconde",
                        Type = typeof(double).Name,
                        Value = HoldMilliseconde.ToString(),
                        Hand = 0
                    });
                    mdb.SaveChanges();
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    CameraExposureTime = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ZUpDist" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    ZUpDist = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraGrabZPos" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    CameraGrabZPos = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "WeldZ" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    WeldZ = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "WeldD" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    WeldD = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "SigleGrabSCPD");
                if (_mParam != null)
                {
                    if (int.TryParse(_mParam.Value, out var _v))
                    {
                        SigleGrabSCPD = _v;
                    }
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "XYJogSpeed");
                if (_mParam != null)
                {
                    mxYJogSpeed = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ZJogSpeed");
                if (_mParam != null)
                {
                    mzJogSpeed = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "ZSafePos" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    ZSafe = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "BornH" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    BornH = double.Parse(_mParam.Value);
                }
                #region 标定
                string calibfilepath2 = string.Empty;
                switch (handIndex)
                {
                    case 0:
                        {
                            using var mainDb = containerProvider.Resolve<MainDbContext>();
                            var _param = mainDb.GlobalParams.FirstOrDefault(x => x.Name == "CameraCalib1");
                            if (_param!=null)
                            {
                                CameraCalib = JsonConvert.DeserializeObject<MPoint>(_param.Value);
                                calibfilepath2 = $"Camera\\Calib\\Left";
                            }
                           
                        }
                        break;
                    case 1:
                        {
                            using var mainDb = containerProvider.Resolve<MainDbContext>();
                            var _param = mainDb.GlobalParams.FirstOrDefault(x => x.Name == "CameraCalib2");
                            if (_param != null)
                            {
                                CameraCalib = JsonConvert.DeserializeObject<MPoint>(_param.Value);
                                calibfilepath2 = $"Camera\\Calib\\Right";
                            }
                        }
                        break;
                    default:
                        break;
                }
                HOperatorSet.ReadTuple(System.IO.Path.Combine(System.Environment.CurrentDirectory, calibfilepath2, "CalibHomMat2D.tup"), out CalibHomMat2D2);
                #endregion
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadPointFromDb(int track, int hand)
        {
            try
            {
                PointList1.Clear();
                using var mdb = containerProvider.Resolve<MDbContext>();
                var pathPoints = mdb.FlyGrabPoints.Where(x => x.Kind == 2 && x.Track == track && x.Hand == hand);
                if (pathPoints.Any())
                {
                    var arr = pathPoints.OrderBy(x => x.PcsOrder).ToArray();
                    PathStartPointX = arr[0].X;
                    PathStartPointY = arr[0].Y;

                    PathEndPointX = arr[arr.Length - 1].X;
                    PathEndPointY = arr[arr.Length - 1].Y;

                    var flyPoints = mdb.FlyGrabPoints.Where(x => x.Kind == 1 && x.Track == track && x.Hand == hand);
                    if (flyPoints.Any())
                    {
                        var list = flyPoints.OrderBy(x => x.PcsOrder).ToList();
                        int mindex = 1;
                        foreach (var flyPoint in list)
                        {
                            var visionPoint = mdb.VisionPoints.FirstOrDefault(x => x.Hand == hand && x.ImageKind == 1 && x.Track == track && x.ImagePcsOrder == flyPoint.PcsOrder);
                            if (visionPoint != null)
                            {
                                var point1 = mdb.XYZPoints.FirstOrDefault(x => x.Hand == hand && x.PcsOrder == visionPoint.PcsOrder);
                                if (point1 != null)
                                {
                                    string scriptFileName = string.Empty;
                                    var script = mdb.VisionScripts.FirstOrDefault(x => x.PointId == point1.Id && x.IsUse);
                                    if (script != null)
                                    {
                                        VisionProgramDisp disp = JsonConvert.DeserializeObject<VisionProgramDisp>(script.ScriptFileName);
                                        scriptFileName = $"{disp.Id}|{disp.Name}";
                                    }
                                    PointList1.Add(new ManulFlyPoint()
                                    {
                                        MIndex = mindex,
                                        FlyPointId = flyPoint.Id,
                                        VisionPointId = visionPoint.Id,
                                        PointId = point1.Id,
                                        XPos = flyPoint.X,
                                        ScriptFileName = scriptFileName,
                                        ProductIndex = point1.ProductIndex + 1,
                                        LazerDocumentIndex = point1.LazerDocumentIndex + 1,
                                        IsUse = point1.IsUse,
                                        ImagePcsOrder = flyPoint.PcsOrder
                                    });
                                    mindex++;
                                }
                            }
                        }
                    }
                }
                else
                {
                    PathStartPointX = 0;
                    PathStartPointY = 0;
                    PathEndPointX = 0;
                    PathEndPointY = 0;
                }
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadVisionProgramFromDb()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                ScriptNameList.Clear();
                var programs = mdb.VisionPrograms.Where(m => m.Id > 0);
                if (programs.Any())
                {
                    programs.ToList().ForEach(program =>
                    {
                        ScriptNameList.Add(new VisionProgramDisp
                        {
                            Id = program.Id,
                            Name = program.Name
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ContinueGrab(CancellationToken token)
        {
            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
            cameraService.ImageQueue.Clear();
            cameraService.SetGEV_SCPD(SigleGrabSCPD);
            cameraService.SetTriggerMode(0);
            cameraService.SetExposureTime((float)CameraExposureTime);
            cameraService.StartGrabe();
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    cameraService.StopGrabe();
                    return;
                }
                HObject? hObj;
                if (cameraService.ImageQueue.TryPeek(out hObj))
                {
                    cameraService.ImageQueue.TryDequeue(out hObj);
                    CameraImage0 = new HImage(hObj);
                }
                System.Threading.Thread.Sleep(1);
            }
        }
        private void AutoSortCurrentLine()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                bool isAsc = true;//是否升序
                #region 检测数据范围
                bool isDataRangeOk = true;
                {
                    double maxX0 = 0, minX0 = 0;
                    var pathPoints = mdb.FlyGrabPoints.Where(x => x.Kind == 2 && x.Track == SelectedLineNumer && x.Hand == handIndex);
                    if (pathPoints.Any())
                    {
                        var list1 = pathPoints.OrderBy(x => x.PcsOrder).ToList();
                        isAsc = list1[0].X < list1[list1.Count - 1].X;
                        maxX0 = pathPoints.Max(x => x.X);
                        minX0 = pathPoints.Min(x => x.X);
                        var flyPoints = mdb.FlyGrabPoints.Where(x => x.Kind == 1 && x.Track == SelectedLineNumer && x.Hand == handIndex);
                        if (flyPoints.Any())
                        {
                            double maxX1 = 0, minX1 = 0;
                            maxX1 = flyPoints.Max(x => x.X);
                            minX1 = flyPoints.Min(x => x.X);
                            if (maxX1 > maxX0)
                            {
                                isDataRangeOk = false;
                                MessageBox.Show($"坐标超上限:{maxX1} > {maxX0} mm", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                            else if (minX1 < minX0)
                            {
                                isDataRangeOk = false;
                                MessageBox.Show($"坐标超下限:{minX1} < {minX0} mm", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                }
                #endregion
                #region 排序
                if (isDataRangeOk)
                {
                    var originalPcsOrderArr = PointList1.Select(x => x.ImagePcsOrder).ToArray();
                    var newList = PointList1.ToList();//复制一个列表
                    if (isAsc)
                    {
                        newList.Sort((x, y) => x.XPos.CompareTo(y.XPos));
                    }
                    else
                    {
                        newList.Sort((x, y) => y.XPos.CompareTo(x.XPos));
                    }
                    var newPcsOrderArr = newList.Select(x => x.ImagePcsOrder).ToArray();
                    for (int i = 0; i < originalPcsOrderArr.Length; i++)
                    {
                        if (newPcsOrderArr[i] != originalPcsOrderArr[i])
                        {
                            var flyPoint = mdb.FlyGrabPoints.FirstOrDefault(x => x.Id == newList[i].FlyPointId);
                            if (flyPoint != null)
                            {
                                flyPoint.PcsOrder = originalPcsOrderArr[i];
                            }
                            var visionPoint = mdb.VisionPoints.FirstOrDefault(x => x.Id == newList[i].VisionPointId);
                            if (visionPoint != null)
                            {
                                visionPoint.ImagePcsOrder = originalPcsOrderArr[i];
                            }
                            mdb.SaveChanges();
                        }
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void JumpAction(CancellationToken token, double tartgetX, double tartgetY, double tartgetZ)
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
                        case 0://Z运动到安全位
                            {
                                GTSCard.AxisPosMove(ref axisZ, ZSafe, mzJogSpeed);
                                stepnum = 1;
                            }
                            break;
                        case 1:
                            if (GTSCard.AxisPosMoveCheckDone(axisZ))
                            {
                                stepnum = 2;
                            }
                            break;
                        case 2:
                            {
                                GTSCard.AxisPosMove(ref axisX, tartgetX, mxYJogSpeed);
                                GTSCard.AxisPosMove(ref axisY, tartgetY, mxYJogSpeed);
                                stepnum = 3;
                            }
                            break;
                        case 3:
                            if (GTSCard.AxisPosMoveCheckDone(axisX) && GTSCard.AxisPosMoveCheckDone(axisY))
                            {
                                stepnum = 4;
                            }
                            break;
                        case 4:
                            {
                                GTSCard.AxisPosMove(ref axisZ, tartgetZ, mzJogSpeed);
                                stepnum = 5;
                            }
                            break;
                        case 5:
                            if (GTSCard.AxisPosMoveCheckDone(axisZ))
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
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void GoAction(CancellationToken token, AxisParm axisN, double tartgetN, double speed)
        {
            try
            {
                int stepnum = 0;
                Stopwatch sw = Stopwatch.StartNew();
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
                                GTSCard.AxisPosMove(ref axisN, tartgetN, speed);
                                stepnum = 1;
                            }
                            break;
                        case 1:
                            if (GTSCard.AxisPosMoveCheckDone(axisN))
                            {
                                stepnum = 2;
                            }
                            break;
                        case 2:
                            if (sw.Elapsed.TotalSeconds > 0.5)
                            {
                                sw.Stop();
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
                var msg = $"捕获异常{ex.Message}\r\n内部异常: {ex.InnerException.Message}";
                logger.Error(msg);
                MessageBox.Show(msg, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void UpdateAuthState()
        {
            var loginstate = _authnAndAuthzService.GetLoginState();
            CurRole = loginstate.Role;           
        }
        private void UpdateAction(CancellationToken token)
        {
            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                try
                {
                    PosEncX = Math.Round(GTSCard.GetEnc(axisX.CardNo, axisX.AxisId) * axisX.Equiv, 3);
                    PosEncY = Math.Round(GTSCard.GetEnc(axisY.CardNo, axisY.AxisId) * axisY.Equiv, 3);
                    PosEncZ = Math.Round(GTSCard.GetEnc(axisZ.CardNo, axisZ.AxisId) * axisZ.Equiv, 3);
                }
                catch { }
                System.Threading.Thread.Sleep(200);
            }
        }
        #endregion
    }
    public class ManulFlyPoint : DispBase
    {
        public int MIndex { get; set; }
        public int PointId { get; set; }//焊点的Id
        public int VisionPointId { get; set; }//视觉点的Id
        public int FlyPointId { get; set; }//飞拍点的Id
        private double xPos;
        public double XPos
        {
            get
            {
                return xPos;
            }
            set
            {
                xPos = value;
                OnPropertyChanged();
            }
        }
        private string scriptFileName;
        public string ScriptFileName
        {
            get
            {
                return scriptFileName;
            }
            set
            {
                scriptFileName = value;
                OnPropertyChanged();
            }
        }
        private int productIndex;
        public int ProductIndex
        {
            get
            {
                return productIndex;
            }
            set
            {
                productIndex = value;
                OnPropertyChanged();
            }
        }
        private int lazerDocumentIndex;
        public int LazerDocumentIndex
        {
            get
            {
                return lazerDocumentIndex;
            }
            set
            {
                lazerDocumentIndex = value;
                OnPropertyChanged();
            }
        }
        private bool isUse;
        public bool IsUse
        {
            get
            {
                return isUse;
            }
            set
            {
                isUse = value;
                OnPropertyChanged();
            }
        }
        public int ImagePcsOrder { get; set; }
    }
}
