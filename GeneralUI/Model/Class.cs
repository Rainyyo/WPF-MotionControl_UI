using GeneralMotionControlProject.WPF.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Model
{
    public class Class
    {
        public class Material
        {
            public int Kind { get; set; }
            public string MaterialBarcode { get; set; }
        }

        public class Product
        {
            public bool IsUse { get; set; }
            public string ProductName { get; set; }
            public string ProductBarcode { get; set; }
            public string FixtureBarcode { get; set; }
            public bool IsSampleBarcode { get; set; }
            public int SampleStation { get; set; }
            public string SampleKind { get; set; }
            public List<Material> MaterialList { get; set; }
        }

        public class RemoteBarcodeInfo
        {
            public string BoardBarcode { get; set; }
            public List<Product> ProductList { get; set; }
        }
        public class SampleFlagInfo
        {
            public string Barcode { get; set; }
            public bool IsSampleBarcode { get; set; }
            public string SampleKind { get; set; }
        }
        [TypeConverter(typeof(EnumDescriptionTypeConverter))]
        public enum BarcodeKindEnum
        {
            QR,
            DM
        }
        [TypeConverter(typeof(EnumDescriptionTypeConverter))]
        public enum BarcodeEnum
        {
            产品码,
            大板码,
            其他
        }
        [TypeConverter(typeof(EnumDescriptionTypeConverter))]
        public enum ProductEnum
        {
            产品1,
            产品2,
            产品3,
            产品4
        }
        public class MonitorAlarm
        {
            public RunStepEnum Step { get; set; }          // 监控哪个状态
            public string AlarmMessage { get; set; }       // 报警消息
        }
        public enum RunStepEnum
        {
            emg,
            rest,
            start,
            pause,
            one,
            one01,
            one02,
            one03,
            one04,
            one05,
            one06, one06_1,
            one07,
            one08,
            one09,
            one10,
            one12,

            one20,
            one21,
            one22,
            one23,
            one24,
            one25,

            two,
            two01,
            two02, two02_1, two02_2, two02_3,
            two03,
            two05,
            two04, two04_1,
            two06,
            two07,
            two08,
            two09,
            two10,
            two11,
            two12,
            two13,
            two14,
            two15,
            two16,
            two17,
            two18,
            two19,
            two20,
            three,
            three01, three01_01,
            three02,
            three03,
            three04,
            three05,
            three06,
            three07,
            three08,
            two0401,
            one11,
            twenty,//扫码
            twenty01,
            twenty02,
            twenty03,
            thirty,//飞拍
            thirty01,
            thirty02,
            thirty03,
            thirty04,
            thirty05,
            thirty06,
            thirty07,
            thirty08,
            thirty09,
            forty//作业
        }
    }
}
