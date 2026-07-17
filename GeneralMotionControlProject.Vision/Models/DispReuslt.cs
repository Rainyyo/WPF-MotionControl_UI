using GeneralMotionControlProject.WPF.Converters;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GeneralMotionControlProject.Vision.Models
{
    public enum DispReuslt
    {
        Unkown,
        Pass,
        Ng
    }
    public enum LightDarkEnum
    {
        dark,
        light
    }
    public enum NiDirectEnum
    {
        镍片朝左,
        镍片朝右
    }
    public enum MeasureSelecteEnum
    {
        last,
        first,
        all
    }
    public enum MeasureTransitionEnum
    {
        all,
        negative,
        positive,
        uniform
    }
    [TypeConverter(typeof(EnumDisplayTypeConverter))]
    public enum SymbolTypeEnum
    {
        [Display(Name = "QR Code")]
        QR_Code,
        [Display(Name = "Data Matrix ECC 200")]
        Data_Matrix_ECC_200,
    }
}
