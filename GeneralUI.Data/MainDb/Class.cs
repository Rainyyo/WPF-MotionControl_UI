using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Data.MainDb
{
    public class MaintainanceManage
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int CountLimit { get; set; } //次数限制
        public int HourLimit { get; set; } //时间限制(小时)
        public int CurCount { get; set; } //当前次数
        public int Hand { get; set; } //左右手
        public DateTime LastMtTime { get; set; } //上次保养时间
    }
    public class MaintainanceRecord
    {
        [Key]
        public int Id { get; set; }
        public int MaintainanceManageId { get; set; } //保养项目
        public string Content { get; set; }
        public int Hand { get; set; } //左右手
        public DateTime OperateTime { get; set; } //保养时间
    }

    public class GlobalParams
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Value { get; set; }

        public string Type { get; set; }

        public string Remark { get; set; }
    }

    public class UserInfo
    {
        [Key]
        public int Id { get; set; }

        public string UserID { get; set; }

        public string Role { get; set; }

        public string Pwd { get; set; }
    }
}
