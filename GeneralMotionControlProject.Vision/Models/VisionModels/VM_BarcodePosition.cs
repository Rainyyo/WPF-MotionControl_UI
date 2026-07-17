using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_BarcodePosition : FunctionBase
    {
        /// <summary>
        /// 执行函数
        /// </summary>
        /// <param name="ho_Image">图像</param>
        /// <param name="paramJson">JSON格式的传入参数</param>
        /// <param name="hv_Row">识别位置Row</param>
        /// <param name="hv_Column">识别位置Column</param>
        /// <param name="hv_Angle">识别位置Angle</param>
        /// <param name="hv_Score">识别位置Score</param>
        /// <param name="maxRegion">NG的区域</param>
        /// <param name="ho_SelectedRegion">识别的region</param>
        /// <returns></returns>
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            var MBarcodePositionParam = JsonConvert.DeserializeObject<BarcodePositionParam>(paramJson);
            HTuple homMad2D;
            HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
            if (MBarcodePositionParam.IsImageCenter)
            {
                HOperatorSet.VectorAngleToRigid(MBarcodePositionParam.ST_Row, MBarcodePositionParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
            }
            else
            {
                HOperatorSet.VectorAngleToRigid(MBarcodePositionParam.ST_Row, MBarcodePositionParam.ST_Column, new HTuple(MBarcodePositionParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
            }
            HOperatorSet.AffineTransPoint2d(homMad2D, MBarcodePositionParam.RecRow1, MBarcodePositionParam.RecColumn1, out var recRow1, out var recColumn1);
            HOperatorSet.AffineTransPoint2d(homMad2D, MBarcodePositionParam.RecRow2, MBarcodePositionParam.RecColumn2, out var recRow2, out var recColumn2);

            HOperatorSet.GenRectangle1(out HObject rec1, recRow1, recColumn1, recRow2, recColumn2);
            bool r = MVisionFunctions.FindBarcode(ho_Image, rec1,(int)MBarcodePositionParam.SymbolType, out v1, out HObject xld1,
                               out hv_Row, out hv_Column, out hv_Angle);
            rec1.Dispose();
            if (!r) 
            {
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "BarcodePositionFail";
                }
                else
                {
                    msg += ";BarcodePositionFail";
                }
            }
            else
            {
                HOperatorSet.GenRegionContourXld(xld1, out ho_SelectedRegion, "margin");
                xld1.Dispose();
            }
            return r;
        }
    }
}
