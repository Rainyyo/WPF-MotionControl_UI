using GeneralMotionControlProject.WPF.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Model
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum HandEnum
    {
        [Description("机械手1")]
        Hand1,
        [Description("机械手2")]
        Hand2,
    }
    public class AxisParamClass
    {
        /// <summary>
        /// 机械手
        /// </summary>
        public HandEnum Hand { get; set; }
        /// <summary>
        /// 站号
        /// </summary>
        public double Station { get; set; }
        /// <summary>
        /// Y轴绝对值
        /// </summary>
        public double AbsY { get; set; }
        /// <summary>
        /// 相机IP
        /// </summary>
        public string CameraIP { get; set; }
        /// <summary>
        /// 超声波通讯端口
        /// </summary>
        public string UltrasonicSerialPortCOM { get; set; }        
        /// <summary>
        /// 扫码枪IP
        /// </summary>
        public string ScannerIP { get; set; }
        /// <summary>
        /// 扫码枪端口
        /// </summary>
        public int ScannerPort { get; set; }
    }  
}
