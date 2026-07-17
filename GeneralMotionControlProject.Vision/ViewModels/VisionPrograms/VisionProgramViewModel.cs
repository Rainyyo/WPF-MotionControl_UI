using GeneralMotionControlProject.Common;
using GeneralMotionControlProject.Vision.Data;
using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GongSolutions.Wpf.DragDrop;
using HalconDotNet;
using Microsoft.Win32;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.VisionPrograms
{
    public class VisionProgramViewModel : BindableBase, IDropTarget
    {
        #region 变量
        private HObject mImage;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly MVisionFunctions mVisionFunctions;
        private Dictionary<int, HObject> imageDic = new Dictionary<int, HObject>();
        public readonly IContainerProvider containerProvider;
        public readonly IDialogService dialogService;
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
        private ObservableCollection<VisionProgramDisp> programList = new ObservableCollection<VisionProgramDisp>();
        public ObservableCollection<VisionProgramDisp> ProgramList
        {
            get { return programList; }
            set { SetProperty(ref programList, value); }
        }
        private bool isReady;
        public bool IsReady
        {
            get { return isReady; }
            set { SetProperty(ref isReady, value); }
        }
        private VisionProgramDisp curProgram;
        public VisionProgramDisp CurProgram
        {
            get { return curProgram; }
            set { SetProperty(ref curProgram, value); }
        }
        private ObservableCollection<VisionProjectDisp> projectList = new ObservableCollection<VisionProjectDisp>();
        public ObservableCollection<VisionProjectDisp> ProjectList
        {
            get { return projectList; }
            set { SetProperty(ref projectList, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> programListSelectCommand;
        public DelegateCommand<object> ProgramListSelectCommand =>
            programListSelectCommand ?? (programListSelectCommand = new DelegateCommand<object>(ExecuteProgramListSelectCommand));
        private DelegateCommand<object> addFunctionCommand;
        public DelegateCommand<object> AddFunctionCommand =>
            addFunctionCommand ?? (addFunctionCommand = new DelegateCommand<object>(ExecuteAddFunctionCommand));
        private DelegateCommand<object> projectPreviewMouseDoubleClickCommand;
        public DelegateCommand<object> ProjectPreviewMouseDoubleClickCommand =>
            projectPreviewMouseDoubleClickCommand ?? (projectPreviewMouseDoubleClickCommand = new DelegateCommand<object>(ExecuteProjectPreviewMouseDoubleClickCommand));
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand executeOperateCommand;
        public DelegateCommand ExecuteOperateCommand =>
            executeOperateCommand ?? (executeOperateCommand = new DelegateCommand(ExecuteExecuteOperateCommand));
        private DelegateCommand programManageCommand;
        public DelegateCommand ProgramManageCommand =>
            programManageCommand ?? (programManageCommand = new DelegateCommand(ExecuteProgramManageCommand));
        private DelegateCommand<object> deleteFunctionCommand;
        public DelegateCommand<object> DeleteFunctionCommand =>
            deleteFunctionCommand ?? (deleteFunctionCommand = new DelegateCommand<object>(ExecuteDeleteFunctionCommand));
        private DelegateCommand<object> displayRegionSwCommand;
        public DelegateCommand<object> DisplayRegionSwCommand =>
            displayRegionSwCommand ?? (displayRegionSwCommand = new DelegateCommand<object>(ExecuteDisplayRegionSwCommand));
        private DelegateCommand<object> selectionChangedCommand;
        public DelegateCommand<object> SelectionChangedCommand =>
            selectionChangedCommand ?? (selectionChangedCommand = new DelegateCommand<object>(ExecuteSelectionChangedCommandCommand));

        void ExecuteSelectionChangedCommandCommand(object obj)
        {
            if (obj is VisionProjectDisp project)
            {
                if (imageDic.ContainsKey(project.Id))
                {
                    CameraImage0 = new HImage(imageDic[project.Id].CopyObj(1, -1));
                }
            }
        }
        void ExecuteDisplayRegionSwCommand(object obj)
        {
            if (obj is VisionProjectDisp disp)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<VisionDbContext>();
                    var _visionProject = mdb.VisionProjects.FirstOrDefault(project => project.Id == disp.Id);
                    if (_visionProject != null)
                    {
                        _visionProject.IsDisplayRegion = disp.IsDisplayRegion;
                        mdb.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        void ExecuteDeleteFunctionCommand(object obj)
        {
            if (obj != null)
            {
                if (obj is VisionProjectDisp selectProject)
                {
                    try
                    {
                        if (MessageBox.Show($"确认删除\"{selectProject.Name}\"功能吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                            using var mdb = containerProvider.Resolve<VisionDbContext>();
                            var projects = mdb.VisionProjects.Where(project => project.ProgramId == CurProgram.Id && project.PcsOrder > selectProject.PcsOrder);
                            {
                                projects.ToList().ForEach(project =>
                                {
                                    project.PcsOrder -= 1;
                                });
                            }
                            mdb.VisionProjects.RemoveRange(mdb.VisionProjects.Where(x => x.Id == selectProject.Id));
                            mdb.SaveChanges();
                            if (imageDic.ContainsKey(selectProject.Id))
                            {
                                imageDic[selectProject.Id]?.Dispose();
                                imageDic.Remove(selectProject.Id);
                            }
                            LoadProject(CurProgram.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择任何项目", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteProgramManageCommand()
        {
            DialogParameters param = new DialogParameters();
            dialogService.ShowDialog("ProgramManageDialog", param, arg =>
            {
                CameraAppendHObject0 = null;
                CameraImage0 = null;
                CameraAppendHMessage0 = null;
                mImage = null;
                ProjectList.Clear();
                LoadProgram();
                IsReady = false;
            });
        }
        void ExecuteExecuteOperateCommand()
        {
            if (CameraImage0 != null)
            {
                try
                {
                    CameraAppendHMessage0 = null;
                    CameraAppendHObject0 = null;
                    HObject eImage = mImage.CopyObj(1, -1);
                    HTuple row = new HTuple(0), column = new HTuple(0), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                    string msg = string.Empty;
                    bool tr = true;

                    foreach (var item in ProjectList)
                    {
                        var _function = mVisionFunctions.VisionFunctions.FirstOrDefault(func => func.Id == item.FunctionId);
                        if (_function != null)
                        {
                            HObject ngRegion, SelectedRegion;
                            HOperatorSet.GenEmptyObj(out ngRegion);
                            HOperatorSet.GenEmptyObj(out SelectedRegion);
                            if (!imageDic.ContainsKey(item.Id))
                            {
                                imageDic.Add(item.Id, eImage.CopyObj(1, -1));
                            }
                            else
                            {
                                imageDic[item.Id]?.Dispose();
                                imageDic[item.Id] = eImage.CopyObj(1, -1);
                            }
                            var r = mVisionFunctions.FunDictionary[_function.Name].Run(ref eImage, item.Parameter, ref row, ref column, ref angle, ref score, ref ngRegion, ref SelectedRegion, ref v1, ref v2, ref msg);
                            if (r)
                            {
                                CameraGCStyle0 = new Tuple<string, object>("Color", "spring green");
                                CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                if (item.IsDisplayRegion)
                                {
                                    CameraAppendHObject0 = SelectedRegion.CopyObj(1, -1);
                                }
                                item.Result = DispReuslt.Pass;
                            }
                            else
                            {
                                tr = false;
                                CameraGCStyle0 = new Tuple<string, object>("Color", "red");
                                CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                                if (item.IsDisplayRegion)
                                {
                                    CameraAppendHObject0 = ngRegion.CopyObj(1, -1);
                                }
                                item.Result = DispReuslt.Ng;
                            }
                            SelectedRegion.Dispose();
                            ngRegion.Dispose();
                        }
                        else
                        {
                            MessageBox.Show($"未知方法:{item.FunctionId}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            break;
                        }

                    }
                    if (tr)
                    {
                        CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                        CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                        HOperatorSet.GenCrossContourXld(out var cross, row, column, 24, 0);
                        CameraAppendHObject0 = cross;
                        CameraAppendHMessage0 = new HMsgEntry($"Row:{row.D:f1}\nColumn:{column.D:f1}\nAngle:{angle.TupleDeg().D:f1}", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(msg))
                        {
                            var strs = msg.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            string[] str1 = new string[strs.Length];
                            for (int i = 0; i < strs.Length; i++)
                            {
                                str1[i] = mVisionFunctions.FunResutlDictionary.ContainsKey(strs[i]) ? mVisionFunctions.FunResutlDictionary[strs[i]] : "未知错误";
                            }
                            CameraAppendHMessage0 = new HMsgEntry($"{string.Join('\n', str1)}", 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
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
        void ExecuteProjectPreviewMouseDoubleClickCommand(object obj)
        {
            if (obj is VisionProjectDisp project)
            {
                switch (project.Name)
                {
                    case "TwoIntersection":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionTwoIntersectionDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var mdb = containerProvider.Resolve<VisionDbContext>();
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "TwoLineAndPoint":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionTwoLineAndPointDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var mdb = containerProvider.Resolve<VisionDbContext>();
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "SingleLineAndPoint":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionSingleLineAndPointDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var mdb = containerProvider.Resolve<VisionDbContext>();
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "BlobCircle":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionBlobCircleDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "PreProcessing":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionPreProcessingDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "PreProcessing02":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionPreProcessing02Dialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "Decompose3":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionDecompose3Dialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "PlanarUncalibDeformableModel":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionPlanarUncalibDeformableModelDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "ShapeModel":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionShapeModelDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "CheckReWelded":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionCheckReWeldedDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                            });
                        }
                        break;
                    case "TwoLineIntersection":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionTwoLineIntersectionDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "LineIntersection":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionLineIntersectionDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "CircleMatching":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionCircleMatchingDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "TwoCircle":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionTwoCircleDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "BarcodePosition":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionBarcodePositionDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "ExtractContours":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionExtractContoursDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "NiTail":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionNiTailDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                            });
                        }
                        break;
                    case "CattlePen":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionCattlePenDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                            });
                        }
                        break;
                    case "NiReversePlugging":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionNiReversePluggingDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "TwoLineDistance":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionTwoLineDistanceDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "BoundaryDetermination":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionBoundaryDeterminationDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "NccModel":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionNccModelDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "BlobRectangle":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionBlobRectangleDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "BlobArea":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionBlobAreaDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    case "OffsetPoint":
                        {
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", project.Parameter);
                            param.Add("Image", CameraImage0);
                            dialogService.ShowDialog("FunctionOffsetPointDialog", param, arg => {
                                if (arg.Result == ButtonResult.Yes)
                                {
                                    try
                                    {
                                        using var mdb = containerProvider.Resolve<VisionDbContext>();
                                        string paramer = arg.Parameters.GetValue<string>("Parameter");
                                        project.Parameter = paramer;
                                        var _mParam = mdb.VisionProjects.FirstOrDefault(m => m.Id == project.Id);
                                        if (_mParam != null)
                                        {
                                            _mParam.Parameter = paramer;
                                            mdb.SaveChanges();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.Error(ex);
                                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }

                                }
                            });
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        void ExecuteAddFunctionCommand(object obj)
        {
            DialogParameters param = new DialogParameters();
            dialogService.ShowDialog("AddVisionFunctionDialog", param, arg =>
            {
                if (arg.Result == ButtonResult.Yes)
                {
                    var id = arg.Parameters.GetValue<int>("FuntionId");
                    try
                    {
                        if (CurProgram != null)
                        {
                            int _pcsOrder = 0;
                            using var mdb = containerProvider.Resolve<VisionDbContext>();
                            if (obj == null)
                            {
                                //没选，就放在最后
                                var projects = mdb.VisionProjects.Where(project => project.ProgramId == CurProgram.Id);

                                if (projects.Any())
                                {
                                    _pcsOrder = projects.Count();
                                }

                            }
                            else
                            {
                                if (obj is VisionProjectDisp selectProject)
                                {
                                    //选了,放在后面一个
                                    var projects = mdb.VisionProjects.Where(project => project.ProgramId == CurProgram.Id && project.PcsOrder > selectProject.PcsOrder);
                                    if (projects.Any())
                                    {
                                        projects.ToList().ForEach(p => {
                                            p.PcsOrder += 1;
                                        });
                                    }
                                    mdb.SaveChanges();
                                    _pcsOrder = selectProject.PcsOrder + 1;
                                }
                            }
                            string _parameter = string.Empty;
                            var fun1 = mVisionFunctions.VisionFunctions.FirstOrDefault(f => f.Id == id);
                            if (fun1 != null)
                            {
                                switch (fun1.Name)
                                {
                                    case "TwoIntersection":
                                        {

                                            var MNickelSheetAtTheBottom = new TwoIntersectionParam();

                                            MNickelSheetAtTheBottom.shapeModelParam = new ShapeModelParam()
                                            {
                                                NumLevels = 0,
                                                AngleStart = -10,
                                                AngleEnd = 10,
                                                FileName = "",
                                                MinScore = 0.7,
                                                IsForce = true,
                                            };
                                            MNickelSheetAtTheBottom.line1Param = new LineParam()
                                            {
                                                StartRow = 0,
                                                StartColumn = 0,
                                                EndRow = 10,
                                                EndColumn = 10,
                                                MeasureLength1 = 20,
                                                MeasureLength2 = 5,
                                                MeasureThreshold = 60,
                                                MeasureSigma = 1,
                                                MeasureSelect = MeasureSelecteEnum.first,
                                                MeasureTransition = MeasureTransitionEnum.positive,
                                                NumMeasures = 10,
                                                MinScore = 0.4,
                                            };
                                            MNickelSheetAtTheBottom.line2Param = new LineParam()
                                            {
                                                StartRow = 0,
                                                StartColumn = 0,
                                                EndRow = 10,
                                                EndColumn = 10,
                                                MeasureLength1 = 20,
                                                MeasureLength2 = 5,
                                                MeasureThreshold = 60,
                                                MeasureSigma = 1,
                                                MeasureSelect = MeasureSelecteEnum.first,
                                                MeasureTransition = MeasureTransitionEnum.positive,
                                                NumMeasures = 10,
                                                MinScore = 0.4,
                                            };
                                            MNickelSheetAtTheBottom.line3Param = new LineParam()
                                            {
                                                StartRow = 0,
                                                StartColumn = 0,
                                                EndRow = 10,
                                                EndColumn = 10,
                                                MeasureLength1 = 20,
                                                MeasureLength2 = 5,
                                                MeasureThreshold = 60,
                                                MeasureSigma = 1,
                                                MeasureSelect = MeasureSelecteEnum.first,
                                                MeasureTransition = MeasureTransitionEnum.positive,
                                                NumMeasures = 10,
                                                MinScore = 0.4,
                                            };
                                            MNickelSheetAtTheBottom.line4Param = new LineParam()
                                            {
                                                StartRow = 0,
                                                StartColumn = 0,
                                                EndRow = 10,
                                                EndColumn = 10,
                                                MeasureLength1 = 20,
                                                MeasureLength2 = 5,
                                                MeasureThreshold = 60,
                                                MeasureSigma = 1,
                                                MeasureSelect = MeasureSelecteEnum.first,
                                                MeasureTransition = MeasureTransitionEnum.positive,
                                                NumMeasures = 10,
                                                MinScore = 0.4,
                                            };
                                            _parameter = JsonConvert.SerializeObject(MNickelSheetAtTheBottom, Formatting.Indented);
                                        }
                                        break;
                                    case "TwoLineAndPoint":
                                        {
                                            var MTwoLineAndPointParamDisp = new TwoLineAndPointParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                PointRow = 0,
                                                PointColumn = 0,
                                                L1_StartRow = 0,
                                                L1_StartColumn = 0,
                                                L1_EndRow = 10,
                                                L1_EndColumn = 10,
                                                L1_MeasureLength1 = 20,
                                                L1_MeasureLength2 = 5,
                                                L1_MeasureThreshold = 60,
                                                L1_MeasureSigma = 1,
                                                L1_MeasureSelect = MeasureSelecteEnum.first,
                                                L1_MeasureTransition = MeasureTransitionEnum.positive,
                                                L1_NumMeasures = 10,
                                                L1_MinScore = 0.4,
                                                L3_StartRow = 0,
                                                L3_StartColumn = 0,
                                                L3_EndRow = 10,
                                                L3_EndColumn = 10,
                                                L3_MeasureLength1 = 20,
                                                L3_MeasureLength2 = 5,
                                                L3_MeasureThreshold = 60,
                                                L3_MeasureSigma = 1,
                                                L3_MeasureSelect = MeasureSelecteEnum.first,
                                                L3_MeasureTransition = MeasureTransitionEnum.positive,
                                                L3_NumMeasures = 10,
                                                L3_MinScore = 0.4,
                                                NiWidthMax = 150,
                                                NiWidthMin = 100,
                                                NiDegMax = 30,
                                                NiDegMin = -30
                                            };
                                            _parameter = JsonConvert.SerializeObject(MTwoLineAndPointParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "SingleLineAndPoint":
                                        {
                                            var MSingleLineAndPointParamDisp = new SingleLineAndPointParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                PointRow = 0,
                                                PointColumn = 0,
                                                L1_StartRow = 0,
                                                L1_StartColumn = 0,
                                                L1_EndRow = 10,
                                                L1_EndColumn = 10,
                                                L1_MeasureLength1 = 20,
                                                L1_MeasureLength2 = 5,
                                                L1_MeasureThreshold = 60,
                                                L1_MeasureSigma = 1,
                                                L1_MeasureSelect = MeasureSelecteEnum.first,
                                                L1_MeasureTransition = MeasureTransitionEnum.positive,
                                                L1_NumMeasures = 10,
                                                L1_MinScore = 0.4,
                                                NiDegMin = -30,
                                                NiDegMax = 30
                                            };
                                            _parameter = JsonConvert.SerializeObject(MSingleLineAndPointParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "PreProcessing02":
                                        {
                                            var MPreProcessing02Param = new PreProcessing02Param
                                            {
                                                MaskWidth = 3,
                                                MaskHeight = 3,
                                                Sigma = 12.0
                                            };
                                            _parameter = JsonConvert.SerializeObject(MPreProcessing02Param, Formatting.Indented);
                                        }
                                        break;
                                    case "Decompose3":
                                        {
                                            var MDecompose3Param = new Decompose3Param
                                            {
                                                ColorKind = "R"
                                            };
                                            _parameter = JsonConvert.SerializeObject(MDecompose3Param, Formatting.Indented);
                                        }
                                        break;
                                    case "PlanarUncalibDeformableModel":
                                        {
                                            var MPlanarUncalibDeformableModelParam = new PlanarUncalibDeformableModelParam();
                                            MPlanarUncalibDeformableModelParam.NumLevels = 0;
                                            MPlanarUncalibDeformableModelParam.AngleStart = -10;
                                            MPlanarUncalibDeformableModelParam.AngleEnd = 10;
                                            MPlanarUncalibDeformableModelParam.FileName = "";
                                            MPlanarUncalibDeformableModelParam.MinScore = 0.7;
                                            MPlanarUncalibDeformableModelParam.ScaleCMax = 1;
                                            MPlanarUncalibDeformableModelParam.ScaleCMin = 1;
                                            MPlanarUncalibDeformableModelParam.ScaleRMax = 1;
                                            MPlanarUncalibDeformableModelParam.ScaleRMin = 1;
                                            _parameter = JsonConvert.SerializeObject(MPlanarUncalibDeformableModelParam, Formatting.Indented);
                                        }
                                        break;
                                    case "ShapeModel":
                                        {
                                            var MShapeModelParam = new ShapeModelParam();
                                            MShapeModelParam.NumLevels = 0;
                                            MShapeModelParam.AngleStart = -10;
                                            MShapeModelParam.AngleEnd = 10;
                                            MShapeModelParam.FileName = "";
                                            MShapeModelParam.MinScore = 0.7;
                                            _parameter = JsonConvert.SerializeObject(MShapeModelParam, Formatting.Indented);
                                        }
                                        break;
                                    case "CheckReWelded":
                                        {
                                            var MCheckReWeldedParam = new CheckReWeldedParam()
                                            {
                                                IsUse = false,
                                                NumLevels = 0,
                                                AngleStart = -10,
                                                AngleEnd = 10,
                                                FileName = string.Empty,
                                                MinScore = 0.7
                                            };
                                            _parameter = JsonConvert.SerializeObject(MCheckReWeldedParam, Formatting.Indented);
                                        }
                                        break;
                                    case "PreProcessing":
                                        {
                                            var MPreProcessingParam = new PreProcessingParam
                                            {
                                                IsUseEmphasize = false,
                                                EmphasizeMaskWidth = 7,
                                                EmphasizeMaskHeight = 7,
                                                EmphasizeFactor = 2.0
                                            };
                                            _parameter = JsonConvert.SerializeObject(MPreProcessingParam, Formatting.Indented);
                                        }
                                        break;
                                    case "BlobCircle":
                                        {
                                            var MBlobCircleParam = new BlobCircleParam();
                                            MBlobCircleParam.Row = 100;
                                            MBlobCircleParam.Column = 100;
                                            MBlobCircleParam.Radius = 80;
                                            MBlobCircleParam.MinGray = 128;
                                            MBlobCircleParam.MaxGray = 255;
                                            MBlobCircleParam.OpeningRadius = 40;
                                            MBlobCircleParam.SelectAreaMin = 10000;
                                            MBlobCircleParam.SelectAreaMax = 20000;
                                            MBlobCircleParam.SelectRadiusMin = 50;
                                            MBlobCircleParam.SelectRadiusMax = 80;
                                            _parameter = JsonConvert.SerializeObject(MBlobCircleParam, Formatting.Indented);
                                        }
                                        break;
                                    case "TwoLineIntersection":
                                        {
                                            var MTwoLineIntersectionParamDisp = new TwoLineIntersectionParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                L1_StartRow = 0,
                                                L1_StartColumn = 0,
                                                L1_EndRow = 10,
                                                L1_EndColumn = 10,
                                                L1_MeasureLength1 = 20,
                                                L1_MeasureLength2 = 5,
                                                L1_MeasureThreshold = 60,
                                                L1_MeasureSigma = 1,
                                                L1_MeasureSelect = MeasureSelecteEnum.first,
                                                L1_MeasureTransition = MeasureTransitionEnum.positive,
                                                L1_NumMeasures = 10,
                                                L1_MinScore = 0.4,
                                                L2_StartRow = 0,
                                                L2_StartColumn = 0,
                                                L2_EndRow = 10,
                                                L2_EndColumn = 10,
                                                L2_MeasureLength1 = 20,
                                                L2_MeasureLength2 = 5,
                                                L2_MeasureThreshold = 60,
                                                L2_MeasureSigma = 1,
                                                L2_MeasureSelect = MeasureSelecteEnum.first,
                                                L2_MeasureTransition = MeasureTransitionEnum.positive,
                                                L2_NumMeasures = 10,
                                                L2_MinScore = 0.4,
                                                L3_StartRow = 0,
                                                L3_StartColumn = 0,
                                                L3_EndRow = 10,
                                                L3_EndColumn = 10,
                                                L3_MeasureLength1 = 20,
                                                L3_MeasureLength2 = 5,
                                                L3_MeasureThreshold = 60,
                                                L3_MeasureSigma = 1,
                                                L3_MeasureSelect = MeasureSelecteEnum.first,
                                                L3_MeasureTransition = MeasureTransitionEnum.positive,
                                                L3_NumMeasures = 10,
                                                L3_MinScore = 0.4,
                                                NiWidthMax = 150,
                                                NiWidthMin = 100
                                            };
                                            _parameter = JsonConvert.SerializeObject(MTwoLineIntersectionParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "LineIntersection":
                                        {
                                            var MLineIntersectionParamDisp = new LineIntersectionParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                L1_StartRow = 0,
                                                L1_StartColumn = 0,
                                                L1_EndRow = 10,
                                                L1_EndColumn = 10,
                                                L1_MeasureLength1 = 20,
                                                L1_MeasureLength2 = 5,
                                                L1_MeasureThreshold = 60,
                                                L1_MeasureSigma = 1,
                                                L1_MeasureSelect = MeasureSelecteEnum.first,
                                                L1_MeasureTransition = MeasureTransitionEnum.positive,
                                                L1_NumMeasures = 10,
                                                L1_MinScore = 0.4,
                                                L2_StartRow = 0,
                                                L2_StartColumn = 0,
                                                L2_EndRow = 10,
                                                L2_EndColumn = 10,
                                                L2_MeasureLength1 = 20,
                                                L2_MeasureLength2 = 5,
                                                L2_MeasureThreshold = 60,
                                                L2_MeasureSigma = 1,
                                                L2_MeasureSelect = MeasureSelecteEnum.first,
                                                L2_MeasureTransition = MeasureTransitionEnum.positive,
                                                L2_NumMeasures = 10,
                                                L2_MinScore = 0.4,
                                                NiDegMax = 10,
                                                NiDegMin = -10
                                            };
                                            _parameter = JsonConvert.SerializeObject(MLineIntersectionParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "CircleMatching":
                                        {
                                            var MCircleMatchingParamDisp = new CircleMatchingParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                C1_Row = 100,
                                                C1_Column = 100,
                                                C1_Radius = 50,
                                                C1_MeasureLength1 = 20,
                                                C1_MeasureLength2 = 5,
                                                C1_MeasureThreshold = 30,
                                                C1_MeasureSigma = 1,
                                                C1_MeasureSelect = MeasureSelecteEnum.all,
                                                C1_MeasureTransition = MeasureTransitionEnum.all,
                                                C1_NumMeasures = 10,
                                                C1_MinScore = 0.4,
                                            };
                                            _parameter = JsonConvert.SerializeObject(MCircleMatchingParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "TwoCircle":
                                        {
                                            var TwoCircleDisp = new TwoCircleParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                C1_Row = 100,
                                                C1_Column = 100,
                                                C1_Radius = 50,
                                                C1_MeasureLength1 = 20,
                                                C1_MeasureLength2 = 5,
                                                C1_MeasureThreshold = 30,
                                                C1_MeasureSigma = 1,
                                                C1_MeasureSelect = MeasureSelecteEnum.all,
                                                C1_MeasureTransition = MeasureTransitionEnum.all,
                                                C1_NumMeasures = 10,
                                                C1_MinScore = 0.4,
                                                C2_Row = 100,
                                                C2_Column = 100,
                                                C2_Radius = 50,
                                                C2_MeasureLength1 = 20,
                                                C2_MeasureLength2 = 5,
                                                C2_MeasureThreshold = 30,
                                                C2_MeasureSigma = 1,
                                                C2_MeasureSelect = MeasureSelecteEnum.all,
                                                C2_MeasureTransition = MeasureTransitionEnum.all,
                                                C2_NumMeasures = 10,
                                                C2_MinScore = 0.4,
                                            };
                                            _parameter = JsonConvert.SerializeObject(TwoCircleDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "BarcodePosition":
                                        {
                                            var BarcodePositionParamDisp = new BarcodePositionParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                SymbolType = SymbolTypeEnum.QR_Code,
                                                RecRow1 = 1,
                                                RecColumn1 = 1,
                                                RecRow2 = 100,
                                                RecColumn2 = 100,
                                            };
                                            _parameter = JsonConvert.SerializeObject(BarcodePositionParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "TwoLineDistance":
                                        {
                                            var MTwoLineDistanceParamDisp = new TwoLineDistanceParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                L1_StartRow = 0,
                                                L1_StartColumn = 0,
                                                L1_EndRow = 10,
                                                L1_EndColumn = 10,
                                                L1_MeasureLength1 = 20,
                                                L1_MeasureLength2 = 5,
                                                L1_MeasureThreshold = 60,
                                                L1_MeasureSigma = 1,
                                                L1_MeasureSelect = MeasureSelecteEnum.first,
                                                L1_MeasureTransition = MeasureTransitionEnum.positive,
                                                L1_NumMeasures = 10,
                                                L1_MinScore = 0.4,
                                                L3_StartRow = 0,
                                                L3_StartColumn = 0,
                                                L3_EndRow = 10,
                                                L3_EndColumn = 10,
                                                L3_MeasureLength1 = 20,
                                                L3_MeasureLength2 = 5,
                                                L3_MeasureThreshold = 60,
                                                L3_MeasureSigma = 1,
                                                L3_MeasureSelect = MeasureSelecteEnum.first,
                                                L3_MeasureTransition = MeasureTransitionEnum.positive,
                                                L3_NumMeasures = 10,
                                                L3_MinScore = 0.4,
                                                NiWidthMax = 150,
                                                NiWidthMin = 100
                                            };
                                            _parameter = JsonConvert.SerializeObject(MTwoLineDistanceParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "BoundaryDetermination":
                                        {
                                            var MBoundaryDeterminationParamDisp = new BoundaryDeterminationParam
                                            {
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                L1_StartRow = 0,
                                                L1_StartColumn = 0,
                                                L1_EndRow = 10,
                                                L1_EndColumn = 10,
                                                L1_MeasureLength1 = 20,
                                                L1_MeasureLength2 = 5,
                                                L1_MeasureThreshold = 60,
                                                L1_MeasureSigma = 1,
                                                L1_MeasureSelect = MeasureSelecteEnum.first,
                                                L1_MeasureTransition = MeasureTransitionEnum.positive,
                                                L1_NumMeasures = 10,
                                                L1_MinScore = 0.4,
                                                IsNecessary = false,
                                                BoundarylengthMin = 5
                                            };
                                            _parameter = JsonConvert.SerializeObject(MBoundaryDeterminationParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "ExtractContours":
                                        {
                                            var MExtractContoursParamDisp = new ExtractContoursParam
                                            {
                                                IsNecessary = false,
                                                ContourslengthMin = 50,
                                                MaskSize = 30,
                                                Scale = 0.2,
                                                LightDark = LightDarkEnum.dark,
                                                ST_Angle = 0,
                                                IsImageCenter = true,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                RecRow1 = 0,
                                                RecColumn1 = 0,
                                                RecRow2 = 100,
                                                RecColumn2 = 100
                                            };
                                            _parameter = JsonConvert.SerializeObject(MExtractContoursParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "NiTail":
                                        {
                                            var MNiTailParamDisp = new NiTailParam
                                            {
                                                NiDirect = NiDirectEnum.镍片朝右,
                                                MaxGray = 128,
                                            };
                                            _parameter = JsonConvert.SerializeObject(MNiTailParamDisp, Formatting.Indented);
                                        }
                                        break;
                                    case "CattlePen":
                                        {
                                            var MCattlePenParamDisp = new CattlePenParam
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
                                                ST_Mode = 0
                                            };
                                            _parameter = JsonConvert.SerializeObject(MCattlePenParamDisp, Formatting.Indented);
                                        }
                                        break;

                                    case "NccModel":
                                        {
                                            var MNccModelParam = new NccModelParam();
                                            MNccModelParam.NumLevels = 0;
                                            MNccModelParam.AngleStart = -10;
                                            MNccModelParam.AngleEnd = 10;
                                            MNccModelParam.FileName = "";
                                            MNccModelParam.MinScore = 0.5;
                                            _parameter = JsonConvert.SerializeObject(MNccModelParam, Formatting.Indented);
                                        }
                                        break;
                                    case "BlobRectangle":
                                        {
                                            var MBlobRectangleParam = new BlobRectangleParam
                                            {
                                                IsCheckNi = true,
                                                ClosingWidth = 3,
                                                SelectRecAreaMin = 1000,
                                                SelectRecAreaMax = 2000,
                                                IsCheckLasered = true,
                                                SelectLaserPadAreaMin = 500,
                                                SelectLaserPadAreaMax = 1000,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                RecRow1 = 0,
                                                RecColumn1 = 0,
                                                RecRow2 = 100,
                                                RecColumn2 = 100
                                            };
                                            _parameter = JsonConvert.SerializeObject(MBlobRectangleParam, Formatting.Indented);
                                        }
                                        break;
                                    case "BlobArea":
                                        {
                                            var MBlobAreaParam = new BlobAreaParam
                                            {
                                                CheckMode = 1,
                                                MaxPercend = 0.9,
                                                MinPercend = 0.1,
                                                Threshold = 128,
                                                IsImageCenter = false,
                                                ST_Row = 0,
                                                ST_Column = 0,
                                                RecRow1 = 0,
                                                RecColumn1 = 0,
                                                RecRow2 = 100,
                                                RecColumn2 = 100
                                            };
                                            _parameter = JsonConvert.SerializeObject(MBlobAreaParam, Formatting.Indented);
                                        }
                                        break;
                                    case "OffsetPoint":
                                        {
                                            var MOffsetPointParam = new OffsetPointParam
                                            {
                                                Original_Row = 1,
                                                Original_Column = 1,
                                                Original_Angle = 0,
                                                Target_Row = 1,
                                                Target_Column = 1
                                            };
                                            _parameter = JsonConvert.SerializeObject(MOffsetPointParam, Formatting.Indented);
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                            mdb.VisionProjects.Add(new VisionProject
                            {
                                ProgramId = CurProgram.Id,
                                FunctionId = id,
                                PcsOrder = _pcsOrder,
                                Parameter = _parameter
                            });
                            mdb.SaveChanges();
                            LoadProject(CurProgram.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex);
                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
            });
        }
        void ExecuteProgramListSelectCommand(object obj)
        {
            if (obj is VisionProgramDisp prog)
            {
                CameraAppendHObject0 = null;
                CameraImage0 = null;
                CameraAppendHMessage0 = null;
                mImage = null;
                IsReady = true;
                LoadProject(prog.Id);
            }
        }
        #endregion
        #region 导航
        public void ExitAciton()
        {
            foreach (var img in imageDic)
            {
                img.Value?.Dispose();
            }
            imageDic.Clear();
            mImage?.Dispose();
            mImage = null;
            CameraImage0 = null;
            CameraAppendHObject0 = null;
            CameraAppendHMessage0 = null;
        }

        public void EntranceAction()
        {
            //进入
            LoadProgram();
            ProjectList.Clear();
        }
        #endregion
        #region 构造函数
        public VisionProgramViewModel(IContainerProvider _containerProvider)
        {
            IsReady = false;
            containerProvider = _containerProvider;
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            dialogService = containerProvider.Resolve<IDialogService>();
        }
        #endregion
        #region 功能函数
        private void LoadProgram()
        {
            ProgramList.Clear();
            IsReady = false;
            try
            {
                using var mdb = containerProvider.Resolve<VisionDbContext>();
                var programs = mdb.VisionPrograms.Where(p => p.Id > 0);
                if (programs.Any())
                {
                    programs.ToList().ForEach(p =>
                    {
                        ProgramList.Add(new VisionProgramDisp
                        {
                            Id = p.Id,
                            Name = p.Name
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadProject(int programId)
        {
            ProjectList.Clear();
            try
            {
                using var mdb = containerProvider.Resolve<VisionDbContext>();
                var projects = mdb.VisionProjects.Where(project => project.ProgramId == programId).OrderBy(p => p.PcsOrder);
                if (projects.Any())
                {
                    projects.ToList().ForEach(project =>
                    {
                        var _function = mVisionFunctions.VisionFunctions.FirstOrDefault(f => f.Id == project.FunctionId);
                        ProjectList.Add(new VisionProjectDisp
                        {
                            Id = project.Id,
                            Name = _function.Name,
                            Alias = _function.Alias,
                            IconPath = Path.Join("/GeneralMotionControlProject.Vision;component/Assets/Vision", _function.IconPath),
                            ProgramId = project.ProgramId,
                            FunctionId = project.FunctionId,
                            PcsOrder = project.PcsOrder,
                            Parameter = project.Parameter,
                            Result = DispReuslt.Unkown,
                            IsDisplayRegion = project.IsDisplayRegion
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void DragOver(IDropInfo dropInfo)
        {
            dropInfo.DropTargetAdorner = typeof(DropTargetHighlightAdorner);
            dropInfo.Effects = System.Windows.DragDropEffects.Move;
        }

        public void Drop(IDropInfo dropInfo)
        {
            var sourceItem = (VisionProjectDisp)dropInfo.Data;
            var targetItem = (VisionProjectDisp)dropInfo.TargetItem;
            if (targetItem != null && sourceItem.PcsOrder != targetItem.PcsOrder)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<VisionDbContext>();
                    if (targetItem.PcsOrder < sourceItem.PcsOrder)
                    {
                        //向上冒泡排序                        
                        var projects = mdb.VisionProjects.Where(p => p.ProgramId == CurProgram.Id && p.PcsOrder <= sourceItem.PcsOrder && p.PcsOrder > targetItem.PcsOrder).OrderBy(p => p.PcsOrder);
                        if (projects.Any())
                        {
                            var arr = projects.ToArray();
                            int _arrLength = arr.Length;
                            if (_arrLength >= 2)
                            {
                                int box0 = arr[_arrLength - 1 - 0].PcsOrder;
                                for (int i = 0; i < _arrLength - 1; i++)
                                {
                                    int box1 = arr[_arrLength - 1 - i - 1].PcsOrder;
                                    arr[_arrLength - 1 - 0].PcsOrder = box1;
                                    arr[_arrLength - 1 - i - 1].PcsOrder = box0;
                                    box0 = box1;
                                }
                                mdb.SaveChanges();
                                LoadProject(CurProgram.Id);
                            }
                        }
                    }
                    else
                    {
                        //向下冒泡排序
                        var projects = mdb.VisionProjects.Where(p => p.ProgramId == CurProgram.Id && p.PcsOrder >= sourceItem.PcsOrder && p.PcsOrder <= targetItem.PcsOrder).OrderBy(p => p.PcsOrder);
                        if (projects.Any())
                        {
                            var arr = projects.ToArray();
                            int _arrLength = arr.Length;
                            if (_arrLength >= 2)
                            {
                                int box0 = arr[0].PcsOrder;
                                for (int i = 0; i < _arrLength - 1; i++)
                                {
                                    int box1 = arr[i + 1].PcsOrder;
                                    arr[0].PcsOrder = box1;
                                    arr[i + 1].PcsOrder = box0;
                                    box0 = box1;
                                }
                                mdb.SaveChanges();
                                LoadProject(CurProgram.Id);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                }
            }
        }
        #endregion
    }
}
