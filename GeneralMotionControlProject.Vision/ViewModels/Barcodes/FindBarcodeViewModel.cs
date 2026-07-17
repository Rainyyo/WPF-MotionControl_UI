using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Services;
using HalconDotNet;
using Microsoft.Win32;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.Barcodes
{
    public class FindBarcodeViewModel : BindableBase
    {
        #region 变量
        private bool isClosing = false;
        public IDrawROI drawROI = new DrawROI();
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private HObject rec1 = null;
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
        private bool isBusy;
        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }
        private bool isDrawing;
        public bool IsDrawing
        {
            get { return isDrawing; }
            set { SetProperty(ref isDrawing, value); }
        }
        private SymbolTypeEnum symbolType;
        public SymbolTypeEnum SymbolType
        {
            get { return symbolType; }
            set { SetProperty(ref symbolType, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand createRec1RegionCommand;
        public DelegateCommand CreateRec1RegionCommand =>
            createRec1RegionCommand ?? (createRec1RegionCommand = new DelegateCommand(ExecuteCreateRec1RegionCommand));
        private DelegateCommand scanBarcodeCommand;
        public DelegateCommand ScanBarcodeCommand =>
            scanBarcodeCommand ?? (scanBarcodeCommand = new DelegateCommand(ExecuteScanBarcodeCommand));

        async void ExecuteScanBarcodeCommand()
        {
            if (CameraImage0 != null)
            {
                IsBusy = true;
                CameraAppendHObject0 = null;
                CameraAppendHMessage0 = null;
                await Task.Delay(100);

                CameraGCStyle0 = new Tuple<string, object>("Color", "cornflower blue");
                HObject _rec1 = rec1 == null ? null : rec1.CopyObj(1, -1);
                if (rec1 != null)
                {
                    CameraAppendHObject0 = rec1.CopyObj(1, -1);
                }
                var r = MVisionFunctions.FindBarcode(CameraImage0, _rec1, (int)SymbolType, out var DecodedDataStrings, out var symbolXLD1);

                if (!r)
                {
                    string symbolTypeStr = "QR Code";
                    switch (SymbolType)
                    {
                        case SymbolTypeEnum.QR_Code:
                            symbolTypeStr = "QR Code";
                            break;
                        case SymbolTypeEnum.Data_Matrix_ECC_200:
                            symbolTypeStr = "Data Matrix ECC 200";
                            break;
                        default:
                            break;
                    }
                    HOperatorSet.CreateDataCode2dModel(symbolTypeStr, new HTuple(), new HTuple(), out var DataCodeHandle1);
                    HObject rec2;
                    if (rec1 == null)
                    {
                        HOperatorSet.GetImageSize(CameraImage0, out var width, out var height);
                        HOperatorSet.GenRectangle1(out var rec1, 0, 0, height - 1, width - 1);
                        rec2 = rec1;
                    }
                    else
                    {
                        rec2 = rec1.CopyObj(1, -1);
                    }
                    HOperatorSet.ReduceDomain(CameraImage0, rec2, out var imageReduced);


                    HOperatorSet.FindDataCode2d(imageReduced, out symbolXLD1, DataCodeHandle1, "train", "all", out var ResultHandles, out DecodedDataStrings);
                    if (DecodedDataStrings.TupleLength() > 0)
                    {
                        var trainfile = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "barcode_trained_model.dcm");
                        HOperatorSet.WriteDataCode2dModel(DataCodeHandle1, trainfile);

                        MessageBox.Show("扫码训练成功", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    rec2.Dispose();
                    imageReduced.Dispose();
                    HOperatorSet.ClearDataCode2dModel(DataCodeHandle1);
                }
                if (DecodedDataStrings.TupleLength() > 0)
                {
                    CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                    CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);
                    CameraGCStyle0 = new Tuple<string, object>("Color", "green");
                    CameraAppendHObject0 = symbolXLD1;
                    string bar = DecodedDataStrings.TupleSelect(0).S;

                    CameraAppendHMessage0 = new HMsgEntry(bar, 10, 10, "magenta", "window", "box", "false", 24, "mono", "true", "false");
                }
                else
                {
                    CameraAppendHMessage0 = new HMsgEntry($"NG", 10, 10, "red", "window", "box", "false", 36, "mono", "true", "false");
                }

                IsBusy = false;
            }
            else
            {
                MessageBox.Show("图片不能为空", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        void ExecuteCreateRec1RegionCommand()
        {
            if (CameraImage0 != null)
            {
                if (MessageBox.Show("确认重新画范围吗？", "信息", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {

                    IsBusy = true;
                    try
                    {
                        CameraAppendHMessage0 = null;
                        CameraAppendHObject0 = null;
                        IsDrawing = true;
                        var roi = drawROI.ImageViewer1.DrawROI(ROI.ROI_TYPE_RECTANGLE1);
                        IsDrawing = false;
                        if (!isClosing)
                        {
                            var _rec1 = roi.getRegion();


                            rec1?.Dispose();
                            rec1 = _rec1.CopyObj(1, -1);


                            CameraGCStyle0 = new Tuple<string, object>("DrawMode", "margin");
                            CameraGCStyle0 = new Tuple<string, object>("Color", "yellow");
                            CameraGCStyle0 = new Tuple<string, object>("LineWidth", 5);

                            CameraAppendHObject0 = _rec1;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                    IsBusy = false;
                }
            }
            else
            {
                MessageBox.Show("图片不能为空", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        void ExecuteOpenImageCommand()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "图片文件|*.jpg;*.png;*.bmp;*.tif;*.tiff";
            if (openFileDialog.ShowDialog() == true)
            {
                CameraImage0 = new HImage(openFileDialog.FileName);
            }
        }
        #endregion
        #region 导航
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
            rec1?.Dispose();
            rec1 = null;
        }
        public void EntranceAction()
        {
            SymbolType = SymbolTypeEnum.QR_Code;
        }
        #endregion
        #region 构造函数
        public FindBarcodeViewModel(IContainerProvider _containerProvider)
        {
            
        }
        #endregion
    }
}
