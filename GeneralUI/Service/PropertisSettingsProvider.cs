using GeneralMotionControlProject.Common.Services;
using GeneralUI.Data.MainDb;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Service
{
    public class PropertisSettingsProvider : IPropertisSettingsProvider
    {
        private MainDbContext maindb;
        public int GetBoardIndexSettingValue()
        {
            return 0;
        }

        public string GetPartnumSettingValue()
        {
            var _mParam = maindb.GlobalParams.FirstOrDefault(m => m.Name == "CurPartNum");
            return _mParam.Value;
        }

        public PropertisSettingsProvider(IContainerProvider containerProvider)
        {
            maindb = containerProvider.Resolve<MainDbContext>();
        }
    }
}
