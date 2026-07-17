using GeneralMotionControlProject.Common;
using GeneralMotionControlProject.Vision.Data;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using Microsoft.EntityFrameworkCore;
using NLog;
using Prism.Commands;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace GeneralMotionControlProject.Vision.Dialogs.VisionProgram
{
    public class ProgramManageDialogViewModel : DialogViewModel
    {
        #region 变量
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        #endregion
        #region 属性
        private string newProgramName;
        public string NewProgramName
        {
            get { return newProgramName; }
            set { SetProperty(ref newProgramName, value); }
        }
        private bool isCopy;
        public bool IsCopy
        {
            get { return isCopy; }
            set { SetProperty(ref isCopy, value); }
        }
        private ObservableCollection<VisionProgramDisp> programList1 = new ObservableCollection<VisionProgramDisp>();
        public ObservableCollection<VisionProgramDisp> ProgramList1
        {
            get { return programList1; }
            set { SetProperty(ref programList1, value); }
        }
        #endregion
        #region 函数
        private DelegateCommand<object> addProgramCommand;
        public DelegateCommand<object> AddProgramCommand =>
            addProgramCommand ?? (addProgramCommand = new DelegateCommand<object>(ExecuteAddProgramCommand));
        private DelegateCommand<object> deleteProgramCommand;
        public DelegateCommand<object> DeleteProgramCommand =>
            deleteProgramCommand ?? (deleteProgramCommand = new DelegateCommand<object>(ExecuteDeleteProgramCommand));

        void ExecuteDeleteProgramCommand(object obj)
        {
            if (obj is VisionProgramDisp disp)
            {
                if (MessageBox.Show($"确认删除\"{disp.Name}\"程序吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using var mdb = containerProvider.Resolve<VisionDbContext>();
                    mdb.Database.ExecuteSqlRaw($"DELETE FROM VisionPrograms WHERE Id = {disp.Id}");
                    mdb.Database.ExecuteSqlRaw($"DELETE FROM VisionProjects WHERE ProgramId = {disp.Id}");
                    mdb.SaveChanges();
                    LoadProgram();
                }
            }
            else
            {
                MessageBox.Show("未选择任何程序", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ExecuteAddProgramCommand(object obj)
        {
            if (NewProgramName != string.Empty)
            {
                try
                {
                    using var mdb = containerProvider.Resolve<VisionDbContext>();
                    mdb.VisionPrograms.Add(new Common.VisionProgram
                    {
                        Name = NewProgramName
                    });
                    if (IsCopy)
                    {
                        //复制
                        if (obj is VisionProgramDisp disp)
                        {
                            mdb.SaveChanges();
                            var projects = mdb.VisionProjects.Where(p => p.ProgramId == disp.Id).OrderBy(p => p.PcsOrder);
                            if (projects.Any())
                            {
                                var _programs = mdb.VisionPrograms.Where(p => p.Name == NewProgramName).OrderByDescending(p => p.Id);
                                if (_programs.Any())
                                {
                                    var arr = _programs.ToArray();
                                    projects.ToList().ForEach(p =>
                                    {
                                        mdb.VisionProjects.Add(new VisionProject
                                        {
                                            ProgramId = arr[0].Id,
                                            FunctionId = p.FunctionId,
                                            PcsOrder = p.PcsOrder,
                                            Parameter = p.Parameter
                                        });
                                    });
                                    mdb.SaveChanges();
                                }
                            }
                            MessageBox.Show($"程序\"{NewProgramName}\"添加完成", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadProgram();
                        }
                        else
                        {
                            MessageBox.Show("未选择任何程序", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        mdb.SaveChanges();
                        MessageBox.Show($"程序\"{NewProgramName}\"添加完成", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadProgram();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else
            {
                MessageBox.Show("程序名不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
        #region 导航
        public override void OnDialogOpened(IDialogParameters parameters)
        {
            LoadProgram();
        }
        #endregion
        #region 构造函数
        public ProgramManageDialogViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
            
            Title = "程序管理";
            NewProgramName = string.Empty;
            IsCopy = false;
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
        private void LoadProgram()
        {
            ProgramList1.Clear();
            try
            {
                using var mdb = containerProvider.Resolve<VisionDbContext>();
                var programs = mdb.VisionPrograms.Where(p => p.Id > 0);
                if (programs.Any())
                {
                    programs.ToList().ForEach(p =>
                    {
                        ProgramList1.Add(new VisionProgramDisp
                        {
                            Id = p.Id,
                            Name = p.Name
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
