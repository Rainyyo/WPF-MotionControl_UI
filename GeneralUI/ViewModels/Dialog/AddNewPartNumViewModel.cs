using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssistService.Wpf_Service;

namespace GeneralUI.ViewModels.Dialog
{
    public class AddNewPartNumViewModel: DialogHostService
    {
        #region 属性绑定
        private string newPartNumName;
        public string NewPartNumName
        {
            get { return newPartNumName; }
            set { SetProperty(ref newPartNumName, value); }
        }
        #endregion
    }
}
