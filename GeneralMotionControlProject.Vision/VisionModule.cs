using GeneralMotionControlProject.Common.Services;
using GeneralMotionControlProject.Vision.Data;
using GeneralMotionControlProject.Vision.Dialogs;
using GeneralMotionControlProject.Vision.Dialogs.VisionProgram;
using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.ViewModels;
using GeneralMotionControlProject.Vision.ViewModels.Dialogs;
using GeneralMotionControlProject.Vision.Views;
using GeneralMotionControlProject.Vision.Views.Dialogs;
using LeaderCCSLaserUI.ViewModels.Dialogs.VisionProgram;
using LeaderCCSLaserUI.Views.Dialogs.VisionProgram;
using Microsoft.EntityFrameworkCore;
using Prism.Ioc;
using Prism.Modularity;

namespace GeneralMotionControlProject.Vision
{
    public class VisionModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            // 保存全局容器引用
            Helpers.ContainerLocator.ContainerProvider = containerProvider;
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
        
            containerRegistry.Register<DbContextOptions<VisionDbContext>>(containerProvider =>
            {
                var propertisSettingsProvider = containerProvider.Resolve<IPropertisSettingsProvider>();
                var optionsBuilder = new DbContextOptionsBuilder<VisionDbContext>();
                //optionsBuilder.UseSqlite($"Data Source={System.IO.Path.Join(System.AppDomain.CurrentDomain.BaseDirectory, propertisSettingsProvider.GetPartnumSettingValue(), "point.db")}");
                optionsBuilder.UseSqlite($"Data Source={System.IO.Path.Join(System.AppDomain.CurrentDomain.BaseDirectory, propertisSettingsProvider.GetPartnumSettingValue(), propertisSettingsProvider.GetBoardIndexSettingValue().ToString() ,"point.db")}");
                return optionsBuilder.Options;
            });
            containerRegistry.Register<VisionDbContext>();
            containerRegistry.RegisterSingleton<MVisionFunctions>();

            containerRegistry.RegisterForNavigation<VisionProgramPage, VisionProgramPageViewModel>();

            containerRegistry.RegisterDialog<VisionProgramDialog, VisionProgramDialogViewModel>();
            containerRegistry.RegisterDialog<AddVisionFunctionDialog, AddVisionFunctionDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionShapeModelDialog, FunctionShapeModelDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionPreProcessingDialog, FunctionPreProcessingDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionBlobCircleDialog, FunctionBlobCircleDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionTwoLineIntersectionDialog, FunctionTwoLineIntersectionDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionTwoLineDistanceDialog, FunctionTwoLineDistanceDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionNccModelDialog, FunctionNccModelDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionBlobRectangleDialog, FunctionBlobRectangleDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionOffsetPointDialog, FunctionOffsetPointDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionBoundaryDeterminationDialog, FunctionBoundaryDeterminationDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionBlobAreaDialog, FunctionBlobAreaDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionExtractContoursDialog, FunctionExtractContoursDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionCattlePenDialog, FunctionCattlePenDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionCheckReWeldedDialog, FunctionCheckReWeldedDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionLineIntersectionDialog, FunctionLineIntersectionDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionCircleMatchingDialog, FunctionCircleMatchingDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionNiTailDialog, FunctionNiTailDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionTwoLineAndPointDialog, FunctionTwoLineAndPointDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionTwoIntersectionDialog, FunctionTwoIntersectionDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionSingleLineAndPointDialog, FunctionSingleLineAndPointDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionPlanarUncalibDeformableModelDialog, FunctionPlanarUncalibDeformableModelDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionPreProcessing02Dialog, FunctionPreProcessing02DialogViewModel>();
            containerRegistry.RegisterDialog<FunctionDecompose3Dialog, FunctionDecompose3DialogViewModel>();
            containerRegistry.RegisterDialog<FunctionTwoCircleDialog, FunctionTwoCircleDialogViewModel>();
            containerRegistry.RegisterDialog<FunctionBarcodePositionDialog, FunctionBarcodePositionDialogViewModel>();
            containerRegistry.RegisterDialog<ProgramManageDialog, ProgramManageDialogViewModel>();
            
            containerRegistry.RegisterDialog<TopMoveCameraNinePointsCalibDialog, TopMoveCameraNinePointsCalibDialogViewModel>();
            containerRegistry.RegisterForNavigation<TopMoveCameraNinePointsCalibPage, TopMoveCameraNinePointsCalibPageViewModel>();

            containerRegistry.RegisterDialog<FindBarcodeDialog, FindBarcodeDialogViewModel>();
            containerRegistry.RegisterForNavigation<FindBarcodePage, FindBarcodePageViewModel>();

            containerRegistry.RegisterDialog<CameraParamCalibDialog, CameraParamCalibDialogViewModel>();
            containerRegistry.RegisterForNavigation<CameraParamCalibPage, CameraParamCalibPageViewModel>();

            containerRegistry.RegisterDialog<TopMoveCamera3DCalibDialog, TopMoveCamera3DCalibDialogViewModel>();
            containerRegistry.RegisterForNavigation<TopMoveCamera3DCalibPage, TopMoveCamera3DCalibPageViewModel>();

            containerRegistry.RegisterDialog<BottomCameraTwelvePointsCalibDialog, BottomCameraTwelvePointsCalibDialogViewModel>();
            containerRegistry.RegisterForNavigation<BottomCameraTwelvePointsCalibPage, BottomCameraTwelvePointsCalibPageViewModel>();

            containerRegistry.RegisterDialog<TopMoveCameraNinePointsCalibSingleImageDialog, TopMoveCameraNinePointsCalibSingleImageDialogViewModel>();
            containerRegistry.RegisterForNavigation<TopMoveCameraNinePointsCalibSingleImagePage, TopMoveCameraNinePointsCalibSingleImagePageViewModel>();

        }
    }
}