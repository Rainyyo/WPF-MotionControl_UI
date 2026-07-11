using System.ComponentModel.DataAnnotations;

namespace GeneralUI.Data.MDb
{

    public class MPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }
    public class XYZPoint : MPoint
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Alias { get; set; }
        public int Hand { get; set; }
        public int PcsOrder { get; set; }
        public int PcsOrderWork { get; set; }//工作顺序点
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public bool IsUse { get; set; }
        public int ProductIndex { get; set; }
        public int LazerDocumentIndex { get; set; }//方案1或其他
        public double HoldMilliseconde { get; set; }
        public double TriggerPressure { get; set; }
    }
    public class MInitPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public int IO { get; set; }
    }
    public class BarcodePoint : MPoint
    {
        [Key]
        public int Id { get; set; }
        public int ProductIndex { get; set; }//产品次序
        public int Kind { get; set; }//0：产品码 1：大板码 2:其他
        public double ExposureTime { get; set; }//曝光时间
        public bool UseLight1 { get; set; }//使用光源1
        public bool UseLight2 { get; set; }//使用光源2
        public int Hand { get; set; }//0：左手扫码 1：右手扫码
        public double Rec1Row1 { get; set; }//识别区域
        public double Rec1Column1 { get; set; }//识别区域
        public double Rec1Row2 { get; set; }//识别区域
        public double Rec1Column2 { get; set; }//识别区域
    }
    public class FlyGrabPoint : MPoint
    {
        [Key]
        public int Id { get; set; }
        public int PcsOrder { get; set; }
        public int Hand { get; set; }
        public int Track { get; set; }//飞拍次序
        public int Kind { get; set; }//0:定点拍照 1:飞拍 2:飞拍路径
        public bool UseLight1 { get; set; }//使用光源1
        public bool UseLight2 { get; set; }//使用光源2
    }
}
