using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using HalconDotNet;
using Microsoft.Win32;
using Newtonsoft.Json;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using ViewROI;

namespace GeneralMotionControlProject.Vision.ViewModels.Dialogs
{
    public class FunctionDecompose3DialogViewModel : DialogViewModel
    {
        #region 变量
        private HObject mImage;
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly MVisionFunctions mVisionFunctions;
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
        private Decompose3ParamDisp mDecompose3ParamDisp;
        public Decompose3ParamDisp MDecompose3ParamDisp
        {
            get { return mDecompose3ParamDisp; }
            set { SetProperty(ref mDecompose3ParamDisp, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand openImageCommand;
        public DelegateCommand OpenImageCommand =>
            openImageCommand ?? (openImageCommand = new DelegateCommand(ExecuteOpenImageCommand));
        private DelegateCommand<object> operateCommandCommand;
        public DelegateCommand<object> OperateCommandCommand =>
            operateCommandCommand ?? (operateCommandCommand = new DelegateCommand<object>(ExecuteOperateCommandCommand));
        private DelegateCommand<object> setColorKindCommand;
        public DelegateCommand<object> SetColorKindCommand =>
            setColorKindCommand ?? (setColorKindCommand = new DelegateCommand<object>(ExecuteSetColorKindCommand));
        private DelegateCommand actionCommand;
        public DelegateCommand ActionCommand =>
            actionCommand ?? (actionCommand = new DelegateCommand(ExecuteActionCommand));

        void ExecuteActionCommand()
        {
            if (mImage != null)
            {
                var _img = mImage.CopyObj(1, -1);
                HTuple row = new HTuple(0), column = new HTuple(0), angle = new HTuple(0), score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                string msg = string.Empty;
                HObject region, maxRegion;
                HOperatorSet.GenEmptyObj(out region);
                HOperatorSet.GenEmptyObj(out maxRegion);
                Decompose3Param decompose3Param = new Decompose3Param() { ColorKind = MDecompose3ParamDisp.ColorKind };
                var r = mVisionFunctions.FunDictionary["Decompose3"].Run(ref _img, JsonConvert.SerializeObject(decompose3Param, Formatting.Indented), ref row, ref column, ref angle, ref score, ref maxRegion, ref region, ref v1, ref v2, ref msg);
                region.Dispose();
                maxRegion.Dispose();
                CameraImage0 = new HImage(_img);
            }
            else
            {
                MessageBox.Show("图像不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteSetColorKindCommand(object obj)
        {
            MDecompose3ParamDisp.ColorKind = obj.ToString();
        }
        void ExecuteOperateCommandCommand(object obj)
        {
            switch (obj.ToString())
            {
                case "确认":
                    {
                        try
                        {
                            var MDecompose3Param = new Decompose3Param() { ColorKind = MDecompose3ParamDisp.ColorKind};
                            string jsonString = JsonConvert.SerializeObject(MDecompose3Param, Formatting.Indented);
                            DialogParameters param = new DialogParameters();
                            param.Add("Parameter", jsonString);
                            OnRequestClose(new Prism.Services.Dialogs.DialogResult(ButtonResult.Yes, param));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    break;
                case "取消":
                    OnRequestClose(new Prism.Services.Dialogs.DialogResult(ButtonResult.Cancel));
                    break;
                default:
                    break;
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
        #endregion
        #region 导航
        public override void OnDialogClosed()
        {
            CameraImage0 = null;
            mImage?.Dispose();
        }
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            try
            {
                var jsonString = parameters.GetValue<string>("Parameter");
                var _image = parameters.GetValue<HObject>("Image");
                if (_image != null)
                {
                    mImage = _image.CopyObj(1, -1);
                    CameraImage0 = new HImage(mImage.CopyObj(1, -1));
                }
                var MDecompose3Param = JsonConvert.DeserializeObject<Decompose3Param>(jsonString);
                if (MDecompose3Param != null)
                {
                    MDecompose3ParamDisp.ColorKind = MDecompose3Param.ColorKind;
                }    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
        #region 构造函数
        public FunctionDecompose3DialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "颜色分离功能";
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
            MDecompose3ParamDisp = new Decompose3ParamDisp
            {
                ColorKind = "R"
            };
            HOperatorSet.GenEmptyObj(out mImage);
            aggregator.ResgiterMessage(arg =>
            {
                switch (arg.Message)
                {
                    case "ChangePartNum":
                        OnRequestClose(new Prism.Services.Dialogs.DialogResult(ButtonResult.No));
                        break;
                    default:
                        break;
                }
            }, "Run");
        }
        #endregion
    }
}
