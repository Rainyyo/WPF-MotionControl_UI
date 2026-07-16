using GeneralMotionControlProject.WPF;
using GeneralMotionControlProject.WPF.Extensions;
using GeneralMotionControlProject.WPF.Helpers;
using GeneralMotionControlProject.WPF.Services;
using GeneralUI.Data.MainDb;
using GeneralUI.Data.MDb;
using GeneralUI.Model.Display;
using GeneralUI.Service;
using HandyControl.Tools.Extension;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NLog;
using Ookii.Dialogs.Wpf;
using Prism.Commands;
using Prism.Ioc;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = HandyControl.Controls.MessageBox;

namespace GeneralUI.ViewModels.Page
{
    public class PartNumPageViewModel : NavigationViewModel
    {
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private readonly IAuthnAndAuthzService _authnAndAuthzService;
        #region 属性
        private string currentPartNum;
        public string CurrentPartNum
        {
            get { return currentPartNum; }
            set { SetProperty(ref currentPartNum, value); }
        }
        private ObservableCollection<PartnumDisp> partNumbList;
        public ObservableCollection<PartnumDisp> PartNumbList
        {
            get { return partNumbList; }
            set { SetProperty(ref partNumbList, value); }
        }
        private Role curRole;
        public Role CurRole
        {
            get { return curRole; }
            set { SetProperty(ref curRole, value); }
        }
        #endregion

        #region 方法绑定
        private DelegateCommand _addCommand;
        public DelegateCommand AddCommand => _addCommand ??= new DelegateCommand(() =>
        {
            // TODO: 实现命令逻辑
            IDialogParameters param = new DialogParameters();
            dialogService.ShowDialog("AddNewPartNumView", param, arg =>
            {
                if (arg.Result == ButtonResult.OK)
                {
                    var newpartName = arg.Parameters.GetValue<string>("NewPartNumName");
                    if (!string.IsNullOrEmpty(newpartName))
                    {
                        var _part = PartNumbList.FirstOrDefault(p => p.Name == newpartName);
                        if (_part == null)
                        {
                            try
                            {
                                // 创建新料号文件夹（从当前料号复制模板数据）
                                string srcFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CurrentPartNum);
                                string dstFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, newpartName);
                                Directory.CreateDirectory(dstFolder);

                                if (Directory.Exists(srcFolder))
                                {
                                    FileHelper.DirectoryCopy(srcFolder, dstFolder, true);
                                }

                                // 添加到 JSON
                                UpdatePartNumbList("add", newpartName);
                            }
                            catch (Exception ex)
                            {
                                logger.Error(ex);
                                MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show($"料号\"{newpartName}\"已存在", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("料号名不能为空", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            });
        });
        private DelegateCommand<object> _selectCommand;
        public DelegateCommand<object> SelectCommand => _selectCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param is PartnumDisp disp)
            {
                if (disp.Name != CurrentPartNum)
                {
                    if (MessageBox.Show($"确认切换为\"{disp.Name}\"料号吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        UpdateCurPartNum(disp.Name);
                        aggregator.SendMessage($"ChangePartNum;{disp.Name}", "load");
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择任何料号", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        });
        private DelegateCommand<object> _deleteCommand;
        public DelegateCommand<object> DeleteCommand => _deleteCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param is PartnumDisp disp)
            {
                if (disp.Name != CurrentPartNum)
                {
                    if (MessageBox.Show($"确定删除料号\"{disp.Name}\"吗?", "确认", MessageBoxButton.YesNo,
                            MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        try
                        {
                            // 删除料号对应的文件夹
                            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, disp.Name);
                            if (Directory.Exists(folderPath))
                            {
                                DirectoryInfo di = new DirectoryInfo(folderPath);
                                di.Delete(true);
                            }
                            UpdatePartNumbList("del", disp.Name);
                        }
                        catch (Exception ex)
                        {
                            logger.Error(ex);
                            MessageBox.Show(ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        LoadPartNumb();
                    }
                }
                else
                {
                    MessageBox.Show("不能删除当前料号", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        });
        private DelegateCommand<object> _backupCommand;
        public DelegateCommand<object> BackupCommand => _backupCommand ??= new DelegateCommand<object>((param) =>
        {
            if (param != null)
            {
                if (param is PartnumDisp partNum)
                {
                    try
                    {
                        string selectedPath = ShowFolderBrowserDialog();

                        if (string.IsNullOrEmpty(selectedPath))
                            return;

                        string sourceFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, partNum.Name);
                        string targetFolder = Path.Combine(selectedPath, partNum.Name);

                        if (!Directory.Exists(sourceFolder))
                        {
                            MessageBox.Show($"料号\"{partNum.Name}\"的源文件夹不存在:\n{sourceFolder}", "错误",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        Directory.CreateDirectory(targetFolder);


                        MessageBox.Show($"料号\"{partNum.Name}\"已成功备份到\n\"{targetFolder}\"", "信息", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        logger?.Error(ex);
                        MessageBox.Show($"发生错误:\n{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择任何料号", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        });
        private DelegateCommand<object> _restoreCommand;
        public DelegateCommand<object> RestoreCommand => _restoreCommand ??= new DelegateCommand<object>((param) =>
        {
            Task.Run(() =>
            {
                // 使用Ookii的文件夹选择对话框
                var dialog = new VistaFolderBrowserDialog();
                dialog.Description = "请选择要恢复的源文件夹";
                dialog.ShowNewFolderButton = false;
                dialog.UseDescriptionForTitle = true;
                if (dialog.ShowDialog() == true)
                {

                    try
                    {
                        string sourceFolderPath = dialog.SelectedPath;
                        // 显示对话框必须在UI线程
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            IDialogParameters _param = new DialogParameters();
                            dialogService.ShowDialog("AddNewPartNumView", _param, arg =>
                            {
                                var newpartName = arg.Parameters.GetValue<string>("NewPartNumName");
                                // 检查源文件夹是否存在
                                if (!Directory.Exists(sourceFolderPath))
                                {
                                    MessageBox.Show("源文件夹不存在，请重新选择", "错误",
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                                    return;
                                }
                                var newFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, newpartName);
                                // 复制文件夹内容
                                CopyDirectory(sourceFolderPath, newFolderPath);
                                UpdatePartNumbList("add", newpartName);

                                MessageBox.Show($"文件恢复成功！\n目标路径：{newFolderPath}", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                            });
                        });

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("料号恢复失败！\n" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            });
        });

        #endregion

        #region 导航
        public override void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public override void OnNavigatedTo(NavigationContext navigationContext)
        {
            LoadPartNumb();
        }
        #endregion
        public PartNumPageViewModel(IContainerProvider containerProvider) : base(containerProvider)
        {
           
            PartNumbList = new ObservableCollection<PartnumDisp>();
            _authnAndAuthzService= containerProvider.Resolve<IAuthnAndAuthzService>();
            aggregator.ResgiterMessageUI(arg =>
            {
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
                    logger.Error(ex);
                }
            }, "Auth");
        }
        #region 方法
        void LoadPartNumb()
        {
            using var mdb = containerProvider.Resolve<MainDbContext>();
            var _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "CurPartNum");
            if (_param != null)
            {
                CurrentPartNum = _param.Value;
            }
            _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "PartList");
            if (_param != null)
            {
                PartNumbList.Clear();
                var _partNumList = JsonConvert.DeserializeObject<List<string>>(_param.Value);
                for (int i = 0; i < _partNumList.Count; i++)
                {
                    PartNumbList.Add(new PartnumDisp
                    {
                        Id = i + 1,
                        Name = _partNumList[i]
                    });
                }
            }
        }
        void UpdatePartNumbList(string Kind, string newPartNum)
        {
            using var mdb = containerProvider.Resolve<MainDbContext>();
            var _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "PartList");
            if (_param != null)
            {
                var _partNumList = JsonConvert.DeserializeObject<List<string>>(_param.Value);
                if (Kind == "add")
                {
                    _partNumList.Add(newPartNum);
                    _param.Value = JsonConvert.SerializeObject(_partNumList);
                }
                if (Kind == "del")
                {
                    _partNumList.Remove(newPartNum);
                    _param.Value = JsonConvert.SerializeObject(_partNumList);
                }
            }
            if (mdb.ChangeTracker.HasChanges())
            {
                mdb.SaveChanges();
                LoadPartNumb();
            }
        }
        void UpdateCurPartNum(string curPartNum)
        {
            using var mdb = containerProvider.Resolve<MainDbContext>();
            var _param = mdb.GlobalParams.FirstOrDefault(p => p.Name == "CurPartNum");
            if (_param != null)
            {
                CurrentPartNum = _param.Value = curPartNum;
            }
            if (mdb.ChangeTracker.HasChanges())
            {
                mdb.SaveChanges();
                LoadPartNumb();
            }
        }
        private string ShowFolderBrowserDialog()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "选择输出目录",
                ValidateNames = false,
                CheckFileExists = false,
                CheckPathExists = true,
                FileName = "文件夹选择"
            };

            if (dialog.ShowDialog() == true)
            {
                return Path.GetDirectoryName(dialog.FileName);
            }

            return null;
        }
        // 复制目录的核心方法
        private void CopyDirectory(string sourceDir, string destDir, bool overwrite = true)
        {
            // 确保源目录存在
            if (!Directory.Exists(sourceDir))
                throw new DirectoryNotFoundException($"源文件夹不存在：{sourceDir}");

            // 创建目标目录（如果不存在）
            Directory.CreateDirectory(destDir);

            // 复制所有文件
            foreach (string filePath in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(filePath);
                string destFilePath = Path.Combine(destDir, fileName);
                File.Copy(filePath, destFilePath, overwrite);
            }

            // 递归复制所有子目录
            foreach (string subDirPath in Directory.GetDirectories(sourceDir))
            {
                string subDirName = Path.GetFileName(subDirPath);
                string destSubDirPath = Path.Combine(destDir, subDirName);
                CopyDirectory(subDirPath, destSubDirPath, overwrite);
            }
        }

        private void UpdateAuthState()
        {
            var loginstate = _authnAndAuthzService.GetLoginState();
            CurRole = loginstate.Role;
        }
        #endregion
    }

}
