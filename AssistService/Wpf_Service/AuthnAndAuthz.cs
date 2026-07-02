using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssistService.Converters;

namespace AssistService.Wpf_Service
{
    public class LoginState
    {
        public Role Role { get; set; }
        public DateTime LoginMoment { get; set; }
        public bool IsAcitve { get; set; }
    }
    public class SignUpInfo
    {
        public string UserID { get; set; }
        public Role Role { get; set; }
        public string Pwd { get; set; }
    }

    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum Role
    {
        [Description("操作员")]
        Operator,
        [Description("工程师")]
        Engineer,
        [Description("管理员")]
        Admin
    }
}
