using GeneralMotionControlProject.Axis;
using GeneralMotionControlProject.Axis.googoltech.GTS;
using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.Vision.Services;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using HalconDotNet;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewROI;
using IPLCService = GeneralUI.Service.IPLCService;

namespace GeneralUI.ViewModels.Dialog
{
    public class CameraVisionDialogViewModel : DialogViewModel
    {
        #region 变量
        private readonly IDrawROI drawROI;
        private int handIndex = 0; private string handDir = string.Empty;
        private static readonly Logger logger = LogManager.GetLogger("logmain");

        int CameraHand = 0;
        double mxYJogSpeed = 0;
        private readonly IHIKCameraService leftCamera;
        private readonly IHIKCameraService rightCamera;
        private readonly IAxisCardService gTSCard;
        private CancellationTokenSource source0, source1;
        private bool isClosing = false;
        private bool isGrabActionDone = false;
        private int pointId = 0;
        int FlyTrack = 0;
        private bool isModified = false;
        private readonly MVisionFunctions mVisionFunctions;
        private MRec mRec = new MRec();
        private readonly IPLCService pLCService;
        private  AxisParamClass HandParam1, HandParam2;
        private string CameraCalib1, CameraCalib2;
        #endregion
        #region 属性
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
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }

        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        private int modelKind;
        public int ModelKind
        {
            get { return modelKind; }
            set { SetProperty(ref modelKind, value); }
        }
        private ObservableCollection<int> imageList = new ObservableCollection<int>();
        public ObservableCollection<int> ImageList
        {
            get { return imageList; }
            set { SetProperty(ref imageList, value); }
        }
        private ObservableCollection<int> imagePcsOrderList;
        public ObservableCollection<int> ImagePcsOrderList
        {
            get { return imagePcsOrderList; }
            set { SetProperty(ref imagePcsOrderList, value); }
        }
        private double cameraExposureTime;
        public double CameraExposureTime
        {
            get { return cameraExposureTime; }
            set { SetProperty(ref cameraExposureTime, value); }
        }
        private ObservableCollection<FlyPointDisp> pointList1 = new ObservableCollection<FlyPointDisp>();
        public ObservableCollection<FlyPointDisp> PointList1
        {
            get { return pointList1; }
            set { SetProperty(ref pointList1, value); }
        }
        private ObservableCollection<FlyPointDisp> pointList2 = new ObservableCollection<FlyPointDisp>();
        public ObservableCollection<FlyPointDisp> PointList2
        {
            get { return pointList2; }
            set { SetProperty(ref pointList2, value); }
        }
        private ObservableCollection<FlyPointDisp> pointList3 = new ObservableCollection<FlyPointDisp>();
        public ObservableCollection<FlyPointDisp> PointList3
        {
            get { return pointList3; }
            set { SetProperty(ref pointList3, value); }
        }
        private int imagePcsOrderSelectedIndex;
        public int ImagePcsOrderSelectedIndex
        {
            get { return imagePcsOrderSelectedIndex; }
            set { SetProperty(ref imagePcsOrderSelectedIndex, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private ObservableCollection<VisionProgramDisp> scriptNameList = new ObservableCollection<VisionProgramDisp>();
        public ObservableCollection<VisionProgramDisp> ScriptNameList
        {
            get { return scriptNameList; }
            set { SetProperty(ref scriptNameList, value); }
        }
        private ObservableCollection<VisionScriptDisp> visionScriptList1 = new ObservableCollection<VisionScriptDisp>();
        public ObservableCollection<VisionScriptDisp> VisionScriptList1
        {
            get { return visionScriptList1; }
            set { SetProperty(ref visionScriptList1, value); }
        }
        private bool isFlyGrab;
        public bool IsFlyGrab
        {
            get { return isFlyGrab; }
            set { SetProperty(ref isFlyGrab, value); }
        }
        private ObservableCollection<int> flyTrackList = new ObservableCollection<int>();
        public ObservableCollection<int> FlyTrackList
        {
            get { return flyTrackList; }
            set { SetProperty(ref flyTrackList, value); }
        }
        private ObservableCollection<FlyTrackDisp> flyTrackList2 = new ObservableCollection<FlyTrackDisp>();
        public ObservableCollection<FlyTrackDisp> FlyTrackList2
        {
            get { return flyTrackList2; }
            set { SetProperty(ref flyTrackList2, value); }
        }
        private int visionScriptList1SelectedIndex = -1;
        public int VisionScriptList1SelectedIndex
        {
            get { return visionScriptList1SelectedIndex; }
            set { SetProperty(ref visionScriptList1SelectedIndex, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> cameraOperateCommand;
        public DelegateCommand<object> CameraOperateCommand =>
            cameraOperateCommand ?? (cameraOperateCommand = new DelegateCommand<object>(ExecuteCameraOperateCommand));
        private DelegateCommand<object> createRec1RegionCommand;
        public DelegateCommand<object> CreateRec1RegionCommand =>
            createRec1RegionCommand ?? (createRec1RegionCommand = new DelegateCommand<object>(ExecuteCreateRec1RegionCommand));
        private DelegateCommand<object> calcCommand;
        public DelegateCommand<object> CalcCommand =>
            calcCommand ?? (calcCommand = new DelegateCommand<object>(ExecuteCalcCommand));

        private DelegateCommand grabImageCommand;
        public DelegateCommand GrabImageCommand =>
            grabImageCommand ?? (grabImageCommand = new DelegateCommand(ExecuteGrabImageCommand));
        private DelegateCommand<object> flyGrabImageCommand;
        public DelegateCommand<object> FlyGrabImageCommand =>
            flyGrabImageCommand ?? (flyGrabImageCommand = new DelegateCommand<object>(ExecuteFlyGrabImageCommand));

        private DelegateCommand<object> openImageCommand;
        public DelegateCommand<object> OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand<object>(ExecuteOpenImageCommand));

        private DelegateCommand<object> selectModelKindCommand;
        public DelegateCommand<object> SelectModelKindCommand =>
            selectModelKindCommand ?? (selectModelKindCommand = new DelegateCommand<object>(ExecuteSelectModelKindCommand));

        private DelegateCommand<object> imageListSelectCommand;
        public DelegateCommand<object> ImageListSelectCommand =>
            imageListSelectCommand ?? (imageListSelectCommand = new DelegateCommand<object>(ExecuteImageListSelectCommand));
        private DelegateCommand<object> liveGrabCommand;
        public DelegateCommand<object> LiveGrabCommand =>
            liveGrabCommand ?? (liveGrabCommand = new DelegateCommand<object>(ExecuteLiveGrabCommand));
        private DelegateCommand<object> pointList1RowEditEndingCommand;
        public DelegateCommand<object> PointList1RowEditEndingCommand =>
            pointList1RowEditEndingCommand ?? (pointList1RowEditEndingCommand = new DelegateCommand<object>(ExecutePointList1RowEditEndingCommand));
        private DelegateCommand<object> pointList1TeachPosCommand;
        public DelegateCommand<object> PointList1TeachPosCommand =>
            pointList1TeachPosCommand ?? (pointList1TeachPosCommand = new DelegateCommand<object>(ExecutePointList1TeachPosCommand));
        private DelegateCommand<object> pointList1JumpPosCommand;
        public DelegateCommand<object> PointList1JumpPosCommand =>
            pointList1JumpPosCommand ?? (pointList1JumpPosCommand = new DelegateCommand<object>(ExecutePointList1JumpPosCommand));

        private DelegateCommand saveFlyImageCommand;
        public DelegateCommand SaveFlyImageCommand =>
            saveFlyImageCommand ?? (saveFlyImageCommand = new DelegateCommand(ExecuteSaveFlyImageCommand));
        private DelegateCommand loadFlyImageCommand;
        public DelegateCommand LoadFlyImageCommand =>
            loadFlyImageCommand ?? (loadFlyImageCommand = new DelegateCommand(ExecuteLoadFlyImageCommand));
        private DelegateCommand<object> selectTrackCommand;
        public DelegateCommand<object> SelectTrackCommand =>
            selectTrackCommand ?? (selectTrackCommand = new DelegateCommand<object>(ExecuteSelectTrackCommand));
        private DelegateCommand<object> imageList2SelectCommand;
        public DelegateCommand<object> ImageList2SelectCommand =>
            imageList2SelectCommand ?? (imageList2SelectCommand = new DelegateCommand<object>(ExecuteImageList2SelectCommand));
        private DelegateCommand<object> selectDataGridFlyTrackCommand;
        public DelegateCommand<object> SelectDataGridFlyTrackCommand =>
            selectDataGridFlyTrackCommand ?? (selectDataGridFlyTrackCommand = new DelegateCommand<object>(ExecuteSelectDataGridFlyTrackCommand));
        private DelegateCommand<object> textBoxLostFocusCommand;
        public DelegateCommand<object> TextBoxLostFocusCommand =>
            textBoxLostFocusCommand ?? (textBoxLostFocusCommand = new DelegateCommand<object>(ExecuteTextBoxLostFocusCommand));
        private DelegateCommand<object> isFlyGrabCommand;
        public DelegateCommand<object> IsFlyGrabCommand =>
            isFlyGrabCommand ?? (isFlyGrabCommand = new DelegateCommand<object>(ExecuteIsFlyGrabCommand));
        private DelegateCommand<object> refreshCommand;
        public DelegateCommand<object> RefreshCommand =>
            refreshCommand ?? (refreshCommand = new DelegateCommand<object>(ExecuteRefreshCommand));
        private DelegateCommand reConnectCameraCommand;
        public DelegateCommand ReConnectCameraCommand =>
            reConnectCameraCommand ?? (reConnectCameraCommand = new DelegateCommand(ExecuteReConnectCameraCommand));
        private DelegateCommand addScriptCommand;
        public DelegateCommand AddScriptCommand =>
            addScriptCommand ?? (addScriptCommand = new DelegateCommand(ExecuteAddScriptCommand));
        private DelegateCommand<object> visionScriptList1RowEditEndingCommand;
        public DelegateCommand<object> VisionScriptList1RowEditEndingCommand =>
            visionScriptList1RowEditEndingCommand ?? (visionScriptList1RowEditEndingCommand = new DelegateCommand<object>(ExecuteVisionScriptList1RowEditEndingCommand));
        private DelegateCommand<object> deleteScriptCommand;
        public DelegateCommand<object> DeleteScriptCommand =>
            deleteScriptCommand ?? (deleteScriptCommand = new DelegateCommand<object>(ExecuteDeleteScriptCommand));
        private DelegateCommand<object> upShiftScriptCommand;
        public DelegateCommand<object> UpShiftScriptCommand =>
            upShiftScriptCommand ?? (upShiftScriptCommand = new DelegateCommand<object>(ExecuteUpShiftScriptCommand));
        private DelegateCommand<object> downShiftScriptCommand;
        public DelegateCommand<object> DownShiftScriptCommand =>
            downShiftScriptCommand ?? (downShiftScriptCommand = new DelegateCommand<object>(ExecuteDownShiftScriptCommand));
        private DelegateCommand<object> visionScriptList1IsUseCheckCommand;
        public DelegateCommand<object> VisionScriptList1IsUseCheckCommand =>
            visionScriptList1IsUseCheckCommand ?? (visionScriptList1IsUseCheckCommand = new DelegateCommand<object>(ExecuteVisionScriptList1IsUseCheckCommand));
        private DelegateCommand synchronizeRec1RegionToAllCommand;
        public DelegateCommand SynchronizeRec1RegionToAllCommand =>
            synchronizeRec1RegionToAllCommand ?? (synchronizeRec1RegionToAllCommand = new DelegateCommand(ExecuteSynchronizeRec1RegionToAllCommand));
        private DelegateCommand createRecWeldingRegionCommand;
        public DelegateCommand CreateRecWeldingRegionCommand =>
            createRecWeldingRegionCommand ?? (createRecWeldingRegionCommand = new DelegateCommand(ExecuteCreateRecWeldingRegionCommand));

        void ExecuteCreateRecWeldingRegionCommand()
        {
            if (MessageBox.Show("确认要画焊头大小吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
            {
                try
                {
                    IsDrawing = true;
                    var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE1);
                    IsDrawing = false;
                    if (!isClosing)
                    {
                        var region = roi.getRegion();

                        CameraAppendHObject0 = null;
                        CameraGCStyle0 = new Tuple<string, object>("Color", "forest green");
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraAppendHObject0 = region;

                        HOperatorSet.RegionFeatures(region, "row1", out var row1);
                        HOperatorSet.RegionFeatures(region, "column1", out var column1);
                        HOperatorSet.RegionFeatures(region, "row2", out var row2);
                        HOperatorSet.RegionFeatures(region, "column2", out var column2);
                        using var mdb = containerProvider.Resolve<MDbContext>();

                        var param = mdb.Params.FirstOrDefault(x => x.Name == "WeldingRec" && x.Hand == handIndex);
                        if (param != null)
                        {
                            mRec = new MRec()
                            {
                                Row1 = Math.Round(row1.D, 0),
                                Column1 = Math.Round(column1.D, 0),
                                Row2 = Math.Round(row2.D, 0),
                                Column2 = Math.Round(column2.D, 0),
                                Width = Math.Round((column2 - column1).D, 0),
                                Height = Math.Round((row2 - row1).D, 0)
                            };
                            param.Value = JsonConvert.SerializeObject(mRec);
                            mdb.SaveChanges();
                            isModified = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        async void ExecuteSynchronizeRec1RegionToAllCommand()
        {
            if (MessageBox.Show($"确认要同步{handDir}所有点的区域吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
            {
                IsBusy = true;
                await Task.Run(() =>
                {
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var point = mdb.XYZPoints.FirstOrDefault(point => point.Id == pointId);
                        if (point != null)
                        {
                            var visionPcs = mdb.VisionPoints.FirstOrDefault(vi => vi.Hand == point.Hand && vi.PcsOrder == point.PcsOrder);
                            if (visionPcs != null)
                            {
                                double Rec1Row1 = visionPcs.Rec1Row1;
                                double Rec1Column1 = visionPcs.Rec1Column1;
                                double Rec1Row2 = visionPcs.Rec1Row2;
                                double Rec1Column2 = visionPcs.Rec1Column2;
                                var visionPeses = mdb.VisionPoints.Where(vi => vi.Hand == point.Hand && vi.Id != visionPcs.Id);
                                if (visionPeses.Any())
                                {
                                    var list = visionPeses.ToList();
                                    foreach (var item in list)
                                    {
                                        item.Rec1Row1 = Rec1Row1;
                                        item.Rec1Column1 = Rec1Column1;
                                        item.Rec1Row2 = Rec1Row2;
                                        item.Rec1Column2 = Rec1Column2;
                                    }
                                    mdb.SaveChanges();
                                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        MessageBox.Show($"更新了{list.Count}个点位", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }));
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                });
                IsBusy = false;
            }
        }
        void ExecuteVisionScriptList1IsUseCheckCommand(object obj)
        {
            if (obj is VisionScriptDisp disp)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var _script = mdb.VisionScripts.FirstOrDefault(script => script.Id == disp.Id);
                    if (_script != null)
                    {
                        _script.IsUse = disp.IsUse;
                        mdb.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        void ExecuteDownShiftScriptCommand(object obj)
        {
            if (obj is VisionScriptDisp disp)
            {
                try
                {
                    int _visionScriptList1SelectedIndex = VisionScriptList1SelectedIndex;//记录当前位置
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var scripts = mdb.VisionScripts.Where(script => script.PointId == pointId && script.PcsOrder > disp.PcsOrder).OrderBy(script => script.PcsOrder);
                    if (scripts.Any())
                    {
                        var arr = scripts.ToArray();
                        var _script0 = mdb.VisionScripts.FirstOrDefault(script => script.Id == arr[0].Id);
                        var _script1 = mdb.VisionScripts.FirstOrDefault(script => script.Id == disp.Id);
                        if (_script0 != null && _script1 != null)
                        {
                            int box0 = _script0.PcsOrder;
                            int box1 = _script1.PcsOrder;
                            _script0.PcsOrder = box1;
                            _script1.PcsOrder = box0;
                            mdb.SaveChanges();
                            LoadScriptsFromDb();
                            VisionScriptList1SelectedIndex = _visionScriptList1SelectedIndex + 1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        void ExecuteUpShiftScriptCommand(object obj)
        {
            if (obj is VisionScriptDisp disp)
            {
                try
                {
                    int _visionScriptList1SelectedIndex = VisionScriptList1SelectedIndex;//记录当前位置
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var scripts = mdb.VisionScripts.Where(script => script.PointId == pointId && script.PcsOrder < disp.PcsOrder).OrderByDescending(script => script.PcsOrder);
                    if (scripts.Any())
                    {
                        var arr = scripts.ToArray();
                        var _script0 = mdb.VisionScripts.FirstOrDefault(script => script.Id == arr[0].Id);
                        var _script1 = mdb.VisionScripts.FirstOrDefault(script => script.Id == disp.Id);
                        if (_script0 != null && _script1 != null)
                        {
                            int box0 = _script0.PcsOrder;
                            int box1 = _script1.PcsOrder;
                            _script0.PcsOrder = box1;
                            _script1.PcsOrder = box0;
                            mdb.SaveChanges();
                            LoadScriptsFromDb();
                            VisionScriptList1SelectedIndex = _visionScriptList1SelectedIndex - 1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        void ExecuteDeleteScriptCommand(object obj)
        {
            if (obj is not null)
            {
                if (obj is VisionScriptDisp disp)
                {
                    if (MessageBox.Show($"确认要删除\"{disp.ScriptFileName.Id}_{disp.ScriptFileName.Name}\"视觉方案吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                    {
                        try
                        {
                            using var mdb = containerProvider.Resolve<MDbContext>();
                            var _script = mdb.VisionScripts.FirstOrDefault(script => script.Id == disp.Id);
                            if (_script != null)
                            {
                                mdb.VisionScripts.Remove(_script);
                                mdb.SaveChanges();
                                LoadScriptsFromDb();
                            }
                        }
                        catch (Exception ex)
                        {
                            logger.Error(ex);
                            MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择任何项目", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void ExecuteVisionScriptList1RowEditEndingCommand(object obj)
        {
            if (obj is VisionScriptDisp disp)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var _script = mdb.VisionScripts.FirstOrDefault(script => script.Id == disp.Id);
                    if (_script != null)
                    {
                        _script.ScriptFileName = JsonConvert.SerializeObject(disp.ScriptFileName);
                        mdb.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        void ExecuteAddScriptCommand()
        {
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                int _pcsorder = 0;
                var scripts = mdb.VisionScripts.Where(script => script.PointId == pointId);
                if (scripts.Any())
                {
                    var pcsorders = scripts.Select(scrip => scrip.PcsOrder);
                    _pcsorder = pcsorders.Max() + 1;
                }

                mdb.VisionScripts.Add(new VisionScript()
                {
                    PointId = pointId,
                    ScriptFileName = JsonConvert.SerializeObject(new VisionProgramDisp()),
                    PcsOrder = _pcsorder
                });
                mdb.SaveChanges();
                LoadScriptsFromDb();
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        async void ExecuteReConnectCameraCommand()
        {
            if (MessageBox.Show($"确认要重连{handDir}相机吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
            {
                IsBusy = true;
                aggregator.SendMessage($"CameraState;{handIndex};{false}", "Run");
                IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
                cameraService.CloseCamera();
                await Task.Delay(1000);
                var r = cameraService.OpenCamera(handIndex == 0 ? HandParam1.CameraIP : HandParam2.CameraIP);
                aggregator.SendMessage($"CameraState;{handIndex};{r}", "Run");
                IsBusy = false;
                MessageBox.Show($"{handDir}相机重连{(r ? "成功" : "失败")}", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void ExecuteRefreshCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "刷新":
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var point = mdb.XYZPoints.FirstOrDefault(point => point.Id == pointId);
                        if (point != null)
                        {
                            var vision = mdb.VisionPoints.FirstOrDefault(vi =>
                                vi.Hand == point.Hand && vi.PcsOrder == point.PcsOrder);
                            if (vision != null)
                            {
                                ModelKind = vision.ModelKind;
                                FlyTrack = vision.Track;
                                ChangeImagePcsOrderList(vision.Hand, vision.Track, vision.ImageKind);
                                ImagePcsOrderSelectedIndex = vision.ImagePcsOrder;
                                IsFlyGrab = vision.ImageKind != 0;
                                LoadImage(vision.Track, vision.ImageKind, vision.ImagePcsOrder);
                                if (CameraImage0 != null)
                                {
                                    CameraAppendHObject0 = null;
                                    HOperatorSet.GenRectangle1(out var rec, vision.Rec1Row1, vision.Rec1Column1,
                                        vision.Rec1Row2, vision.Rec1Column2);
                                    CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                    CameraAppendHObject0 = rec;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
                case "一键同步算法":
                    try
                    {

                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var scripts = mdb.VisionScripts.Where(script => script.PointId == pointId);
                        if (VisionScriptList1.Any())
                        {
                            if (MessageBox.Show($"确认同步对应行的所有算法模型吗", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                            {
                                var point = mdb.XYZPoints.FirstOrDefault(point => point.Id == pointId);
                                var _pointY = point.Y;
                                var _pointHand = point.Hand;
                                var pointYList = mdb.XYZPoints.Where(point => point.Y == _pointY && point.Hand == _pointHand).ToList();
                                var visionScriptsList = mdb.VisionScripts.Where(script => script.PointId == pointId).ToList();
                                int count = 0;
                                if (pointYList.Count() > 0)
                                {
                                    foreach (var p in pointYList)
                                    {
                                        if (p.Id != pointId)
                                        {

                                            var existingScripts = mdb.VisionScripts.Where(script => script.PointId == p.Id).ToList();
                                            if (existingScripts.Any())
                                            {
                                                mdb.VisionScripts.RemoveRange(existingScripts);
                                            }
                                            mdb.SaveChanges();
                                            var othervisionScriptsList = mdb.VisionScripts.Where(script => script.PointId == p.Id).ToList();
                                            for (int i = 0; i < visionScriptsList.Count; i++)
                                            {
                                                VisionProgramDisp disp = JsonConvert.DeserializeObject<VisionProgramDisp>(visionScriptsList[i].ScriptFileName);
                                                // 检查目标点位是否已存在同名脚本
                                                bool nameExists = othervisionScriptsList.Any(script =>
                                                {
                                                    try
                                                    {
                                                        var existingDisp = JsonConvert.DeserializeObject<VisionProgramDisp>(script.ScriptFileName);
                                                        return existingDisp.Name == disp.Name;
                                                    }
                                                    catch
                                                    {
                                                        return false; // 如果JSON解析失败，视为不匹配
                                                    }
                                                });
                                                if (!nameExists)
                                                {
                                                    mdb.VisionScripts.Add(new VisionScript()
                                                    {
                                                        PointId = p.Id,
                                                        ScriptFileName = JsonConvert.SerializeObject(new VisionProgramDisp()
                                                        {
                                                            Id = disp.Id,
                                                            Name = disp.Name
                                                        }),
                                                        IsUse = true,
                                                        PcsOrder = i
                                                    });
                                                }
                                            }
                                        }
                                        count++;
                                    }
                                    mdb.SaveChanges();
                                    MessageBox.Show($"同步{count}个点位的算法模型成功", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("没有找到对应点位", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }

                            }
                            else
                            {
                                MessageBox.Show("请先添加对应算法，再同步数据", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
            }
        }

        void ExecuteIsFlyGrabCommand(object obj)
        {
            if (obj is bool v1)
            {
                if (!v1)
                {
                    ChangeImagePcsOrderList(CameraHand, 0, 0);
                }
            }
        }
        void ExecuteTextBoxLostFocusCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "CameraExposureTime":
                    try
                    {
                        using var mdb = containerProvider.Resolve<MDbContext>();
                        var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == handIndex);
                        if (_mParam != null)
                        {
                            _mParam.Value = CameraExposureTime.ToString();
                            mdb.SaveChanges();
                            isModified = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
            }
        }
        void ExecuteSelectDataGridFlyTrackCommand(object obj)
        {
            LoadFlyPoint(int.Parse(obj.ToString()) - 1);
        }

        void ExecuteImageList2SelectCommand(object obj)
        {
            if (obj is int _index)
            {
                LoadImage(FlyTrack, IsFlyGrab ? 1 : 0, _index);
            }
        }
        void ExecuteSelectTrackCommand(object obj)
        {
            if (int.TryParse(obj.ToString(), out var v1))
            {
                FlyTrack = v1 - 1;
                FlyTrackList2[v1 - 1].IsChecked = true;
            }
            ChangeImagePcsOrderList(CameraHand, FlyTrack, 1);
        }
        void ExecuteLoadFlyImageCommand()
        {
            using (var fbd = new FolderBrowserDialog())
            {
                System.Windows.Forms.DialogResult result = fbd.ShowDialog();
                if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    try
                    {
                        gTSCard.ImageList.Clear();
                        ImageList.Clear();
                        int imageCount = 0;
                        string[] fileNames = Directory.GetFiles(fbd.SelectedPath, "*.jpg", SearchOption.TopDirectoryOnly);
                        for (int m = 0; m < 2; m++)
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    for (int j = 0; j < 20; j++)
                                    {
                                        var _file = fileNames.FirstOrDefault(file => Path.GetFileNameWithoutExtension(file).EndsWith($"{m}_{k}_{i}_{j}"));
                                        if (_file != null)
                                        {
                                            HOperatorSet.ReadImage(out var mimage1, _file);
                                            gTSCard.ImageList.Add(new FlyImage
                                            {
                                                Kind = m,
                                                CameraHand = k,
                                                Track = i,
                                                ImagePcsOrder = j,
                                                MImage = mimage1
                                            });
                                            ImageList.Add(imageCount + 1);
                                            imageCount++;
                                        }
                                    }
                                }
                            }
                        }


                        MessageBox.Show($"加载了{imageCount}张图片", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        void ExecuteSaveFlyImageCommand()
        {
            using (var fbd = new FolderBrowserDialog())
            {
                System.Windows.Forms.DialogResult result = fbd.ShowDialog();
                if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    try
                    {
                        foreach (var item in gTSCard.ImageList)
                        {
                            HOperatorSet.WriteImage(item.MImage, "jpeg", 0, Path.Combine(fbd.SelectedPath, $"{item.Kind}_{item.CameraHand}_{item.Track}_{item.ImagePcsOrder}.jpg"));
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        async void ExecutePointList1JumpPosCommand(object obj)
        {
            if (obj is FlyPointDisp flypoint)
            {
                if (MessageBox.Show("确认Jump运动吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                {
                    IsBusy = true;
                    AxisParm axisX, axisY;
                    switch (handIndex)
                    {
                        case 0:
                            axisX = gTSCard.A1;
                            axisY = gTSCard.A2;//一代机
                            break;
                        case 1:
                        default:
                            axisX = gTSCard.A5;
                            axisY = gTSCard.A6;//一代机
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
                        await Task.Run(() => JumpAction(token, flypoint.X, flypoint.Y, axisX, axisY), token).ContinueWith(t => { IsBusy = false; });
                    }
                    else
                    {
                        MessageBox.Show("PLC未连接，无法复位气缸！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        void ExecutePointList1TeachPosCommand(object obj)
        {
            if (obj is FlyPointDisp flypoint)
            {
                if (MessageBox.Show("确认示教吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                {
                    switch (handIndex)
                    {
                        case 0:
                            flypoint.X = Math.Round(GTSCard.GetEnc(gTSCard.A1), 3);
                            flypoint.Y = Math.Round(GTSCard.GetEnc(gTSCard.A2), 3);
                            flypoint.Z = Math.Round(GTSCard.GetEnc(gTSCard.A3), 3);//一代机
                            break;
                        case 1:
                        default:
                            flypoint.X = Math.Round(GTSCard.GetEnc(gTSCard.A5), 3);
                            flypoint.Y = Math.Round(GTSCard.GetEnc(gTSCard.A6), 3);
                            flypoint.Z = Math.Round(GTSCard.GetEnc(gTSCard.A7), 3);//一代机
                            break;
                    }
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var point = mdb.FlyGrabPoints.FirstOrDefault(p => p.Id == flypoint.Id);
                    if (point != null)
                    {
                        point.X = flypoint.X;
                        point.Y = flypoint.Y;
                        point.Z = flypoint.Z;
                        mdb.SaveChanges();
                        isModified = true;
                    }
                }
            }
        }
        void ExecutePointList1RowEditEndingCommand(object obj)
        {
            if (obj is FlyPointDisp flypoint)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<MDbContext>();
                    var point = mdb.FlyGrabPoints.FirstOrDefault(p => p.Id == flypoint.Id);
                    if (point != null)
                    {
                        point.X = flypoint.X;
                        point.Y = flypoint.Y;
                        point.Z = flypoint.Z;
                        point.UseLight1 = flypoint.UseLight1;
                        point.UseLight2 = flypoint.UseLight2;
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
        void ExecuteLiveGrabCommand(object obj)
        {
            if ((bool)obj)
            {
                source1 = new CancellationTokenSource();
                CancellationToken token = source1.Token;
                Task.Run(() => ContinueGrab(token), token);
                IsBusy = true;
            }
            else
            {
                if (source1 != null)
                {
                    source1.Cancel();
                }
                IsBusy = false;
            }
        }
        void ExecuteImageListSelectCommand(object obj)
        {
            if (obj is int _index)
            {
                try
                {
                    CameraImage0 = new HImage(gTSCard.ImageList.ToArray()[_index - 1].MImage.CopyObj(1, -1));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        void ExecuteSelectModelKindCommand(object obj)
        {
            ModelKind = int.Parse(obj.ToString());
            using var mdb = containerProvider.Resolve<MDbContext>();
            var point = mdb.XYZPoints.FirstOrDefault(point => point.Id == pointId);
            if (point != null)
            {
                var vision = mdb.VisionPoints.FirstOrDefault(vi => vi.Hand == point.Hand && vi.PcsOrder == point.PcsOrder);
                if (vision != null)
                {
                    vision.ModelKind = ModelKind;
                    mdb.SaveChanges();
                    isModified = true;
                }
            }

        }
        void ExecuteOpenImageCommand(object obj)
        {
            //int index = int.Parse(obj.ToString());
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.png;*.bmp;*.jpg;*.tif";
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                HOperatorSet.ReadImage(out var mimage1, openFileDialog.FileName);
                CameraImage0 = new HImage(mimage1);
            }
        }
        async void ExecuteGrabImageCommand()
        {
            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
            IsBusy = true;
            cameraService.ImageQueue.Clear();
            cameraService.SetTriggerMode(0);
            cameraService.SetExposureTime((float)CameraExposureTime);
            cameraService.StartGrabe();
            bool breakFlag = false;
            Task task = new Task(() =>
            {
                int mIndex = 0;
                while (mIndex < 1 && !breakFlag)
                {
                    HObject hObj;
                    if (cameraService.ImageQueue.TryPeek(out hObj))
                    {
                        cameraService.ImageQueue.TryDequeue(out hObj);
                        CameraImage0 = new HImage(hObj);
                        mIndex++;
                    }
                }
            });
            task.Start();
            var delay = Task.Delay(10000);
            if (await Task.WhenAny(task, delay) == delay)
            {
                breakFlag = true;
            }
            cameraService.StopGrabe(); IsBusy = false;
            if (breakFlag)
            {
                MessageBox.Show("拍照超时", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        async void ExecuteFlyGrabImageCommand(object obj)
        {
            if (MessageBox.Show("确认要飞拍吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
            {

                ImageList.Clear();
                gTSCard.ImageList.Clear();
                IsBusy = true;
                source0 = new CancellationTokenSource();
                CancellationToken token = source0.Token;
                await Task.Run(() =>
                {
                    ScanGrabImageAction(token);
                }, token).ContinueWith(t => { IsBusy = false; });

            }
        }
        void ExecuteCalcCommand(object obj)
        {
            using var mdb = containerProvider.Resolve<MDbContext>();
            var point = mdb.XYZPoints.FirstOrDefault(point => point.Id == pointId);
            if (point != null)
            {
                var visionPcs = mdb.VisionPoints.FirstOrDefault(vi => vi.Hand == point.Hand && vi.PcsOrder == point.PcsOrder);
                if (visionPcs != null)
                {
                    try
                    {
                        var flyimg = gTSCard.ImageList.FirstOrDefault(fly => fly.Track == visionPcs.Track && fly.Kind == visionPcs.ImageKind && fly.ImagePcsOrder == visionPcs.ImagePcsOrder && fly.CameraHand == visionPcs.CameraHand);
                        if (flyimg != null)
                        {
                            HOperatorSet.CopyObj(flyimg.MImage, out var imaga1, 1, -1);
                            CameraImage0 = new HImage(imaga1);
                        }
                        if (CameraImage0 != null)
                        {
                            CameraAppendHObject0 = null;
                            CameraAppendHMessage0 = null;
                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");

                            HOperatorSet.GenRectangle1(out var rec01, visionPcs.Rec1Row1, visionPcs.Rec1Column1, visionPcs.Rec1Row2, visionPcs.Rec1Column2);
                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                            CameraAppendHObject0 = rec01;

                            var scripts = mdb.VisionScripts.Where(script => script.PointId == pointId && script.IsUse).OrderBy(script => script.PcsOrder);
                            if (scripts.Any())
                            {
                                var list = scripts.ToList();
                                foreach (var script in list)
                                {
                                    if (isClosing)
                                    {
                                        break;
                                    }
                                    HTuple r_row = new HTuple(0), r_column = new HTuple(0), r_angle = new HTuple(0), result = new HTuple(0); HObject r_region;

                                    MFunc.VisionAction(mdb, mVisionFunctions, script.ScriptFileName, CameraImage0, out r_row, out r_column, out r_angle, out result, out r_region, out var additionalMessage);

                                    if (result.I == 1 && r_row.TupleLength() > 0 && r_column.TupleLength() > 0 && r_angle.TupleLength() > 0)
                                    {
                                        var _vscript = VisionScriptList1.FirstOrDefault(vscript => vscript.Id == script.Id);
                                        if (_vscript != null)
                                        {
                                            _vscript.Result = "PASS";
                                        }
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                                        CameraAppendHObject0 = r_region;

                                        HOperatorSet.TupleDeg(r_angle, out var _angle);
                                        CameraAppendHMessage0 = new HMsgEntry($"{_angle.D:f2}°", 10, 10, _Size: 16, _coordSystem: "window");
                                        HOperatorSet.GenCrossContourXld(out var cross1, r_row, r_column, 24, 0);
                                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                        CameraAppendHObject0 = cross1;

                                    }
                                    else
                                    {
                                        var _vscript = VisionScriptList1.FirstOrDefault(vscript => vscript.Id == script.Id);
                                        if (_vscript != null)
                                        {
                                            _vscript.Result = "FAIL";
                                        }
                                        if (!string.IsNullOrEmpty(additionalMessage))
                                        {
                                            var strs = additionalMessage.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                                            string[] str1 = new string[strs.Length];
                                            for (int i = 0; i < strs.Length; i++)
                                            {
                                                str1[i] = mVisionFunctions.FunResutlDictionary.ContainsKey(strs[i]) ? mVisionFunctions.FunResutlDictionary[strs[i]] : "未知错误";
                                            }
                                            CameraAppendHMessage0 = new HMsgEntry($"{string.Join('\n', str1)}", 40, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                                        }
                                        CameraAppendHMessage0 = new HMsgEntry($"NG", 10, 40, "orange red", "window", "box", "false", 24, "mono", "true", "false");

                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("无图像", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }
        void ExecuteCreateRec1RegionCommand(object obj)
        {
            if (CameraImage0 != null)
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                var point = mdb.XYZPoints.FirstOrDefault(point => point.Id == pointId);
                if (point != null)
                {
                    var visionPcs = mdb.VisionPoints.FirstOrDefault(vi => vi.Hand == point.Hand && vi.PcsOrder == point.PcsOrder);
                    if (visionPcs != null)
                    {
                        if (MessageBox.Show($"确认要画\"{visionPcs.Name}\"的限制区域吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.Yes)
                        {
                            try
                            {
                                IsDrawing = true;
                                var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE1);
                                IsDrawing = false;
                                if (!isClosing)
                                {
                                    var region = roi.getRegion();

                                    CameraAppendHObject0 = null;
                                    CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                    CameraAppendHObject0 = region;

                                    HOperatorSet.RegionFeatures(region, "row1", out var row1);
                                    HOperatorSet.RegionFeatures(region, "column1", out var column1);
                                    HOperatorSet.RegionFeatures(region, "row2", out var row2);
                                    HOperatorSet.RegionFeatures(region, "column2", out var column2);

                                    visionPcs.Rec1Row1 = Math.Round(row1.D, 0);
                                    visionPcs.Rec1Column1 = Math.Round(column1.D, 0);
                                    visionPcs.Rec1Row2 = Math.Round(row2.D, 0);
                                    visionPcs.Rec1Column2 = Math.Round(column2.D, 0);

                                    mdb.SaveChanges();
                                    isModified = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }
        async void ExecuteCameraOperateCommand(object obj)
        {
            if (obj is string str)
            {
                switch (str)
                {
                    case "测试":
                        {
                            IsBusy = true;
                            try
                            {
                                string calibfilepath1 = "Camera\\Calib\\Left";
                                string calibfilepath2 = "Camera\\Calib\\Right";

                                HOperatorSet.ReadTuple(Path.Combine(Environment.CurrentDirectory, calibfilepath1, "CalibHomMat2D.tup"), out var CalibHomMat2D1);
                                HOperatorSet.ReadTuple(Path.Combine(Environment.CurrentDirectory, calibfilepath2, "CalibHomMat2D.tup"), out var CalibHomMat2D2);

                                CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                using var mdb = containerProvider.Resolve<MDbContext>();
                                var _points = mdb.XYZPoints.Where(p => p.Hand == handIndex).OrderBy(p => p.PcsOrderWork);
                                if (_points.Any())
                                {
                                    var _list = _points.ToList();
                                    foreach (var p in _list)
                                    {
                                        if (isClosing)
                                        {
                                            break;
                                        }

                                        var visionPcs = mdb.VisionPoints.FirstOrDefault(v => v.Hand == handIndex && v.PcsOrder == p.PcsOrder);
                                        if (visionPcs != null)
                                        {
                                            var flyimg = gTSCard.ImageList.FirstOrDefault(fly => fly.Track == visionPcs.Track && fly.Kind == visionPcs.ImageKind && fly.ImagePcsOrder == visionPcs.ImagePcsOrder && fly.CameraHand == visionPcs.CameraHand);
                                            if (flyimg != null)
                                            {
                                                //HOperatorSet.CropPart(flyimg.MImage, out var imagePart, visionPcs.Rec1Row1, visionPcs.Rec1Column1, visionPcs.Rec1Column2 - visionPcs.Rec1Column1, visionPcs.Rec1Row2 - visionPcs.Rec1Row1);
                                                HOperatorSet.CopyObj(flyimg.MImage, out var imaga1, 1, -1);
                                                CameraImage0 = new HImage(imaga1);

                                                var scripts = mdb.VisionScripts.Where(script => script.PointId == p.Id && script.IsUse).OrderBy(script => script.PcsOrder);
                                                if (scripts.Any())
                                                {
                                                    var list = scripts.ToList();
                                                    foreach (var script in list)
                                                    {
                                                        if (isClosing)
                                                        {
                                                            break;
                                                        }
                                                        CameraAppendHObject0 = null;
                                                        CameraAppendHMessage0 = null;
                                                        HTuple r_row = new HTuple(0), r_column = new HTuple(0), r_angle = new HTuple(0), result = new HTuple(0); HObject r_region;
                                                        MFunc.VisionAction(mdb, mVisionFunctions, script.ScriptFileName, imaga1, out r_row, out r_column, out r_angle, out result, out r_region, out var additionalMessage);
                                                        if (result.I == 1 && r_row.TupleLength() > 0 && r_column.TupleLength() > 0 && r_angle.TupleLength() > 0)
                                                        {

                                                            HOperatorSet.GenRectangle1(out var rec01, visionPcs.Rec1Row1, visionPcs.Rec1Column1, visionPcs.Rec1Row2, visionPcs.Rec1Column2);

                                                            HOperatorSet.GenRectangle1(out var rec02, r_row - mRec.Height / 2, r_column - mRec.Width / 2, r_row + mRec.Height / 2, r_column + mRec.Width / 2);

                                                            HOperatorSet.TestRegionPoint(rec01, r_row - mRec.Height / 2, r_column - mRec.Width / 2, out var isInside1);
                                                            HOperatorSet.TestRegionPoint(rec01, r_row + mRec.Height / 2, r_column + mRec.Width / 2, out var isInside2);
                                                            CameraGCStyle0 = new Tuple<string, object>("Color", "cyan");
                                                            CameraAppendHObject0 = r_region;
                                                            CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                                            CameraAppendHObject0 = rec01;
                                                            CameraGCStyle0 = new Tuple<string, object>("Color", "forest green");
                                                            CameraAppendHObject0 = rec02;
                                                            //HOperatorSet.GenCrossContourXld(out var cross1, r_row, r_column, 24, 0);
                                                            //CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                                            //CameraAppendHObject0 = cross1;

                                                            HOperatorSet.GenCrossContourXld(out var cross0, r_row, r_column, 24, r_angle - visionPcs.ST_Angle);
                                                            CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                                                            CameraAppendHObject0 = cross0;

                                                            var _leftCameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib1);
                                                            var _rightCameraCalib = JsonConvert.DeserializeObject<MPoint>(CameraCalib2);
                                                            var calibPoint = visionPcs.CameraHand == 0 ? _leftCameraCalib : _rightCameraCalib;
                                                            var flypoint = mdb.FlyGrabPoints.FirstOrDefault(fly => fly.Hand == visionPcs.CameraHand && fly.Kind == visionPcs.ImageKind && fly.Track == visionPcs.Track && fly.PcsOrder == visionPcs.ImagePcsOrder);
                                                            if (flypoint != null)
                                                            {
                                                                HTuple _calc_qx, _calc_qy;
                                                                if (visionPcs.CameraHand == 0)
                                                                {
                                                                    HOperatorSet.AffineTransPoint2d(CalibHomMat2D1, r_row, r_column, out _calc_qx, out _calc_qy);
                                                                }
                                                                else
                                                                {
                                                                    HOperatorSet.AffineTransPoint2d(CalibHomMat2D2, r_row, r_column, out _calc_qx, out _calc_qy);
                                                                }

                                                                var calc_qx1 = _calc_qx + flypoint.X - calibPoint.X;
                                                                var calc_qy1 = _calc_qy + flypoint.Y - calibPoint.Y;


                                                                CameraAppendHMessage0 = new HMsgEntry($"{p.Name}: \nΔX:{(p.X - calc_qx1.D) * -1:f3}mm\nΔY:{(p.Y - calc_qy1.D) * -1:f3}mm\nΔR:{((visionPcs.ST_Angle - r_angle) * -1).TupleDeg().D:f2}°\nInside={isInside1.I == 1 && isInside2.I == 1}", 10, 10, _Size: 16, _coordSystem: "window");
                                                            }
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            if (!string.IsNullOrEmpty(additionalMessage))
                                                            {
                                                                var strs = additionalMessage.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                                                                string[] str1 = new string[strs.Length];
                                                                for (int i = 0; i < strs.Length; i++)
                                                                {
                                                                    str1[i] = mVisionFunctions.FunResutlDictionary.ContainsKey(strs[i]) ? mVisionFunctions.FunResutlDictionary[strs[i]] : "未知错误";
                                                                }
                                                                CameraAppendHMessage0 = new HMsgEntry($"{string.Join('\n', str1)}", 40, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                                                            }
                                                            CameraAppendHMessage0 = new HMsgEntry($"{p.Name}: NG", 10, 10, _genParamName: new HTuple().TupleConcat("box_color"), _genParamValue: new HTuple().TupleConcat("red"),
                                                                _color: "white", _Size: 22, _coordSystem: "window");
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    CameraAppendHMessage0 = new HMsgEntry($"{p.Name}: NG", 10, 10, _genParamName: new HTuple().TupleConcat("box_color"), _genParamValue: new HTuple().TupleConcat("red"),
                                                                _color: "white", _Size: 22, _coordSystem: "window");
                                                }
                                                await Task.Delay(1000);
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            IsBusy = false;
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        #endregion
        #region 导航
        public override void OnDialogClosed()
        {

            if (source0 != null)
            {
                source0.Cancel();
            }
            if (source1 != null)
            {
                source1.Cancel();
            }
            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
            cameraService.StopGrabe();

            isClosing = true;
            if (IsDrawing)
            {
                MFunc.HIOCancelDraw();
            }
            if (isModified)
            {
                aggregator.SendMessage("ReLoadParam", "Run");
            }
            aggregator.SendMessage("FocusWindow");
            CameraImage0 = null;
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            pointId = parameters.GetValue<int>("PointId");
            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                using var mainDb = containerProvider.Resolve<MainDbContext>();
                var point = mdb.XYZPoints.FirstOrDefault(point => point.Id == pointId);
                if (point != null)
                {
                    CameraHand = handIndex = point.Hand;

                    switch (handIndex)
                    {
                        case 0:
                            Title = $"相机1-算法:{point.Name}";
                            handDir = "Left";
                            var _mParam = mainDb.GlobalParams.FirstOrDefault(m => m.Name == HandEnum.Hand1.GetEnumDescription());
                            if (_mParam!= null)
                            {
                                HandParam1=JsonConvert.DeserializeObject<AxisParamClass>(_mParam.Value);
                            }
                            _mParam = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib1");
                            if (_mParam != null)
                            {
                                CameraCalib1 =(_mParam.Value);
                            }
                            break;
                        case 1:
                            Title = $"相机2-算法:{point.Name}";
                            handDir = "Right";
                             _mParam = mainDb.GlobalParams.FirstOrDefault(m => m.Name == HandEnum.Hand2.GetEnumDescription());
                            if (_mParam != null)
                            {
                                HandParam2 = JsonConvert.DeserializeObject<AxisParamClass>(_mParam.Value);
                            }
                            _mParam = mainDb.GlobalParams.FirstOrDefault(m => m.Name == "CameraCalib2");
                            if (_mParam != null)
                            {
                                CameraCalib2 = (_mParam.Value);
                            }
                            break;
                        default:
                            break;
                    }
                    var vision = mdb.VisionPoints.FirstOrDefault(vi => vi.Hand == point.Hand && vi.PcsOrder == point.PcsOrder);
                    if (vision != null)
                    {
                        ModelKind = vision.ModelKind;
                        FlyTrack = vision.Track;
                        ChangeImagePcsOrderList(vision.Hand, vision.Track, vision.ImageKind);
                        ImagePcsOrderSelectedIndex = vision.ImagePcsOrder;
                        IsFlyGrab = vision.ImageKind != 0;
                        LoadImage(vision.Track, vision.ImageKind, vision.ImagePcsOrder);
                        if (CameraImage0 != null)
                        {
                            HOperatorSet.GenRectangle1(out var rec, vision.Rec1Row1, vision.Rec1Column1, vision.Rec1Row2, vision.Rec1Column2);

                            Task.Run(() =>
                            {
                                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    CameraGCStyle0 = new Tuple<string, object>("Color", "magenta");
                                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                    CameraAppendHObject0 = rec;
                                }));
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                using var mdb = containerProvider.Resolve<MDbContext>();
                var _mParam = mdb.Params.FirstOrDefault(m => m.Name == "XYJogSpeed" && m.Hand == 0);
                if (_mParam != null)
                {
                    mxYJogSpeed = double.Parse(_mParam.Value);
                }

                _mParam = mdb.Params.FirstOrDefault(m => m.Name == "CameraExposureTime" && m.Hand == handIndex);
                if (_mParam != null)
                {
                    CameraExposureTime = double.Parse(_mParam.Value);
                }
                _mParam = mdb.Params.FirstOrDefault(x => x.Name == "WeldingRec" && x.Hand == handIndex);
                if (_mParam != null)
                {
                    mRec = JsonConvert.DeserializeObject<MRec>(_mParam.Value);
                }
                else
                {
                    mRec = new MRec() { Width = 100, Height = 100 };
                    mdb.Params.Add(new Param()
                    {
                        Name = "WeldingRec",
                        Type = typeof(MRec).Name,
                        Value = JsonConvert.SerializeObject(mRec),
                        Hand = handIndex
                    });
                    mdb.SaveChanges();
                    isModified = true;
                }
                int selectIndex = -1;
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

                ImageList.Clear();
                for (int i = 0; i < gTSCard.ImageList.Count; i++)
                {
                    ImageList.Add(i + 1);
                }

                var flyGrabPoints = mdb.FlyGrabPoints.Where(f => f.Hand == handIndex && f.Kind == 1);
                if (flyGrabPoints.Any())
                {
                    var maxTrack = flyGrabPoints.Max(f => f.Track);
                    for (int i = 0; i <= maxTrack; i++)
                    {
                        FlyTrackList.Add(i + 1);
                        FlyTrackList2.Add(new FlyTrackDisp
                        {
                            V1 = i + 1,
                            IsChecked = i == FlyTrack
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadFlyPoint(0); LoadFixedPoint();
            LoadScriptsFromDb();
        }
        #endregion
        #region 构造函数
        public CameraVisionDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            IsBusy = false;
            ImagePcsOrderList = new ObservableCollection<int>();
            drawROI = containerProvider.Resolve<IDrawROI>("DrawROI_Dialog");
            pLCService = containerProvider.Resolve<IPLCService>("PLC");
            leftCamera = containerProvider.Resolve<IHIKCameraService>("LeftCamera");
            rightCamera = containerProvider.Resolve<IHIKCameraService>("RightCamera");
            gTSCard = containerProvider.Resolve<IAxisCardService>("GTSCard");
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            aggregator.ResgiterMessage(arg =>
            {
                try
                {
                    string[] strs = arg.Message.Split(';');
                    switch (strs[0])
                    {
                        case "GrabActionDone":
                            isGrabActionDone = true;
                            break;
                        case "ChangePartNum":
                            OnRequestClose(new Prism.Services.Dialogs.DialogResult(ButtonResult.No));
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                }

            }, "Run");
            aggregator.ResgiterMessage(arg =>
            {
                try
                {
                    string[] strs = arg.Message.Split(';');
                    switch (strs[0])
                    {
                        case "EMGButton":
                            {
                                if (bool.Parse(strs[1]))
                                {
                                    if (source1 != null)
                                    {
                                        source1.Cancel();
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
                    logger.Error(ex);
                }

            }, "GlobalFlag");
        }
        #endregion
        #region 功能函数
        private void LoadScriptsFromDb()
        {
            try
            {
                VisionScriptList1.Clear();
                using var mdb = containerProvider.Resolve<MDbContext>();
                var visionScripts = mdb.VisionScripts.Where(script => script.PointId == pointId).OrderBy(script => script.PcsOrder);
                if (visionScripts.Any())
                {
                    var list = visionScripts.ToList();
                    int _index = 1;
                    list.ForEach(script =>
                    {
                        VisionProgramDisp disp = JsonConvert.DeserializeObject<VisionProgramDisp>(script.ScriptFileName);
                        int _selectedIndex = -1;
                        var arr = ScriptNameList.ToArray();
                        for (int i = 0; i < arr.Length; i++)
                        {
                            if (arr[i].Id == disp.Id)
                            {
                                _selectedIndex = i;
                                break;
                            }
                        }
                        VisionScriptList1.Add(new VisionScriptDisp()
                        {
                            Id = script.Id,
                            Index = _index,
                            ScriptFileName = disp,
                            Result = string.Empty,
                            SelectedIndex = _selectedIndex,
                            PcsOrder = script.PcsOrder,
                            IsUse = script.IsUse
                        });
                        _index++;
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void LoadFixedPoint()
        {
            try
            {
                PointList3.Clear();
                using var mdb = containerProvider.Resolve<MDbContext>();
                var flyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == handIndex && f.Kind == 0).OrderBy(f => f.PcsOrder);
                if (flyPoints.Any())
                {
                    flyPoints.ToList().ForEach(f =>
                    {
                        PointList3.Add(new FlyPointDisp
                        {
                            Id = f.Id,
                            PcsOrder = f.PcsOrder,
                            X = f.X,
                            Y = f.Y,
                            Z = f.Z,
                            UseLight1 = f.UseLight1,
                            UseLight2 = f.UseLight2
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void LoadFlyPoint(int track)
        {
            try
            {
                PointList1.Clear(); PointList2.Clear();
                using var mdb = containerProvider.Resolve<MDbContext>();
                var flyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == handIndex && f.Kind == 1 && f.Track == track).OrderBy(f => f.PcsOrder);
                if (flyPoints.Any())
                {
                    flyPoints.ToList().ForEach(f =>
                    {
                        PointList1.Add(new FlyPointDisp
                        {
                            Id = f.Id,
                            PcsOrder = f.PcsOrder,
                            X = f.X,
                            Y = f.Y,
                            Z = f.Z
                        });
                    });
                }
                //ImagePcsOrderList.Clear();
                //for (int i = 0; i < PointList1.Count; i++)
                //{
                //    ImagePcsOrderList.Add(i);
                //}
                var flyPoints2 = mdb.FlyGrabPoints.Where(f => f.Hand == handIndex && f.Kind == 2 && f.Track == track).OrderBy(f => f.PcsOrder);
                if (flyPoints2.Any())
                {
                    flyPoints2.ToList().ForEach(f =>
                    {
                        PointList2.Add(new FlyPointDisp
                        {
                            Id = f.Id,
                            PcsOrder = f.PcsOrder,
                            X = f.X,
                            Y = f.Y,
                            Z = f.Z,
                            UseLight1 = f.UseLight1,
                            UseLight2 = f.UseLight2
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        void ChangeImagePcsOrderList(int hand, int track, int kind)
        {
            ImagePcsOrderList.Clear();
            using var mdb = containerProvider.Resolve<MDbContext>();
            var flyPoints = mdb.FlyGrabPoints.Where(f => f.Hand == hand && f.Kind == kind && f.Track == track).OrderBy(f => f.PcsOrder);
            if (flyPoints.Any())
            {
                flyPoints.ToList().ForEach(p =>
                {
                    ImagePcsOrderList.Add(p.PcsOrder);
                });
            }
        }
        private void LoadImage(int track, int kind, int _index)
        {
            var mimage1 = gTSCard.ImageList.FirstOrDefault(img => img.Track == track && img.Kind == kind && img.CameraHand == CameraHand && img.ImagePcsOrder == _index);
            if (mimage1 != null)
            {
                CameraImage0 = new HImage(mimage1.MImage.CopyObj(1, -1));
            }
            else
            {
                CameraImage0 = null;
            }
        }
        private void ContinueGrab(CancellationToken token)
        {
            IHIKCameraService cameraService = handIndex == 0 ? leftCamera : rightCamera;
            cameraService.ImageQueue.Clear();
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
                HObject hObj;
                if (cameraService.ImageQueue.TryPeek(out hObj))
                {
                    cameraService.ImageQueue.TryDequeue(out hObj);
                    CameraImage0 = new HImage(hObj);
                }
                Thread.Sleep(1);
            }
        }
        void ScanGrabImageAction(CancellationToken token)
        {
            int stepnum = 0;

            while (true)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                try
                {
                    switch (stepnum)
                    {
                        case 0:
                            isGrabActionDone = false;
                            aggregator.SendMessage("GrabAction", "Run");
                            stepnum = 1;
                            break;
                        case 1:
                            if (isGrabActionDone)
                            {
                                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                                {
                                    ImageList.Clear();
                                    for (int i = 0; i < gTSCard.ImageList.Count; i++)
                                    {
                                        ImageList.Add(i + 1);
                                    }
                                }));

                                return;
                            }
                            break;
                        default:
                            break;
                    }
                }
                catch { }
                Thread.Sleep(100);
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
                            {
                                if (!GTSCard.GetDi(axisX.CardNo, 0) && CameraHand == 0 || !GTSCard.GetDi(axisX.CardNo, 4) && CameraHand == 1)
                                {
                                    if (CameraHand == 0)//复位气缸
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
                            }
                            break;
                        case 1:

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
                                return;
                            }
                            break;
                        default:
                            break;
                    }
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }

        #endregion
        
    }

    public class MRec
    {
        public double Row1 { get; set; }
        public double Column1 { get; set; }
        public double Row2 { get; set; }
        public double Column2 { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
