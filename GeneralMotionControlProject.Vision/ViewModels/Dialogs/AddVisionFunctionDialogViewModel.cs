using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using DialogResult = Prism.Services.Dialogs.DialogResult;

namespace GeneralMotionControlProject.Vision.Dialogs.VisionProgram
{
    public class AddVisionFunctionDialogViewModel : DialogViewModel
    {
        #region 变量
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly MVisionFunctions mVisionFunctions;
        #endregion
        #region 属性
        private ObservableCollection<VisionFunctionDisp> functionList = new ObservableCollection<VisionFunctionDisp>();
        public ObservableCollection<VisionFunctionDisp> FunctionList
        {
            get { return functionList; }
            set { SetProperty(ref functionList, value); }
        }
        #endregion
        #region 方法绑定
        private DelegateCommand<object> selectButtonCommand;
        public DelegateCommand<object> SelectButtonCommand =>
            selectButtonCommand ?? (selectButtonCommand = new DelegateCommand<object>(ExecuteSelectButtonCommand));

        void ExecuteSelectButtonCommand(object obj)
        {
            if (int.TryParse(obj.ToString(),out var id))
            {
                DialogParameters param = new DialogParameters();
                param.Add("FuntionId", id);
                OnRequestClose(new DialogResult(ButtonResult.Yes, param));
            }
        }
        #endregion
        #region 导航
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            LoadFunction();
        }
        #endregion
        #region 构造函数
        public AddVisionFunctionDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            Title = "选择方法";
            mVisionFunctions = containerProvider.Resolve<MVisionFunctions>();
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
        #region 功能函数
        private void LoadFunction()
        {
            FunctionList.Clear();
            try
            {
                
                var programs = mVisionFunctions.VisionFunctions.Where(p => p.Id > 0);
                if (programs.Any())
                {
                    programs.ToList().ForEach(p =>
                    {
                        FunctionList.Add(new VisionFunctionDisp
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Alias = p.Alias,
                            IconPath = Path.Join("/GeneralMotionControlProject.Vision;component/Assets/Vision", p.IconPath) 
                        });
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
    }
}
