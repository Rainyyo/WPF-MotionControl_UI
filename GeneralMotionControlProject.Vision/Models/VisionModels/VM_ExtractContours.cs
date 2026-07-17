using HalconDotNet;
using Newtonsoft.Json;
using System;
using GeneralMotionControlProject.Vision.Models.Display;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_ExtractContours : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MExtractContoursParam = JsonConvert.DeserializeObject<ExtractContoursParam>(paramJson);
                HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                HTuple homMad2D;
                if (MExtractContoursParam!.IsImageCenter)
                {
                    HOperatorSet.VectorAngleToRigid(MExtractContoursParam.ST_Row, MExtractContoursParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(MExtractContoursParam.ST_Row, MExtractContoursParam.ST_Column, new HTuple(MExtractContoursParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
                }
                HOperatorSet.GenRectangle1(out var ho_Rectangle0, MExtractContoursParam.RecRow1, MExtractContoursParam.RecColumn1, MExtractContoursParam.RecRow2, MExtractContoursParam.RecColumn2);
                HOperatorSet.AffineTransRegion(ho_Rectangle0, out var ho_Rectangle, homMad2D, "nearest_neighbor");
                HOperatorSet.ReduceDomain(ho_Image, ho_Rectangle, out var ho_ImageReduced);
                string _dark = string.Empty;
                switch (MExtractContoursParam.LightDark)
                {
                    case LightDarkEnum.dark:
                        _dark = "dark";
                        break;
                    case LightDarkEnum.light:
                        _dark = "light";
                        break;
                    default:
                        break;
                }
                HOperatorSet.LocalThreshold(ho_ImageReduced, out var ho_Region, "adapted_std_deviation",
                    _dark, ((new HTuple("mask_size")).TupleConcat("scale")).TupleConcat("range"),
                    ((new HTuple(MExtractContoursParam.MaskSize)).TupleConcat(MExtractContoursParam.Scale)).TupleConcat(128));
                HOperatorSet.Connection(ho_Region, out var ho_ConnectedRegions);
                HOperatorSet.SelectShape(ho_ConnectedRegions, out var ho_SelectedRegions, (new HTuple("height")).TupleConcat(
                    "width"), "or", (new HTuple(MExtractContoursParam.ContourslengthMin)).TupleConcat(MExtractContoursParam.ContourslengthMin), (new HTuple(99999)).TupleConcat(99999));
                HOperatorSet.CountObj(ho_SelectedRegions, out var number);
                if (number.I > 0)
                {
                    //找到边了
                    HOperatorSet.RegionFeatures(ho_SelectedRegions, "area", out var area0);
                    HOperatorSet.SelectShape(ho_SelectedRegions, out ho_SelectedRegion, "area", "and", area0.TupleMax(), area0.TupleMax());
                    HOperatorSet.RegionFeatures(ho_SelectedRegion, "height", out var height0);
                    HOperatorSet.RegionFeatures(ho_SelectedRegion, "width", out var width0);
                    v1 = new HTuple(Math.Sqrt(Math.Pow(height0.D, 2) + Math.Pow(width0.D, 2)));
                }
                else
                {
                    //没找到边
                    v1 = new HTuple(0);
                }

                ho_ConnectedRegions.Dispose();
                ho_SelectedRegions.Dispose();
                ho_ImageReduced.Dispose();
                ho_Rectangle0.Dispose();
                ho_Rectangle.Dispose();

                bool r;
                r = v1.D >= MExtractContoursParam.ContourslengthMin && MExtractContoursParam.IsNecessary
                    || v1.D <= MExtractContoursParam.ContourslengthMin && !MExtractContoursParam.IsNecessary;
                if (!r)
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "ExtractContoursFail";
                    }
                    else
                    {
                        msg += ";ExtractContoursFail";
                    }
                }
                return r;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "ExtractContoursError";
                }
                else
                {
                    msg += ";ExtractContoursError";
                }
                return false;
            }
        }
    }
}
