using HalconDotNet;
using Newtonsoft.Json;
using System;
using GeneralMotionControlProject.Vision.Models.Display;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_NiTail : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MNiTailParam = JsonConvert.DeserializeObject<NiTailParam>(paramJson);
                HTuple width1 = MNiTailParam.Rec1Column2 - MNiTailParam.Rec1Column1;
                HTuple height1 = MNiTailParam.Rec1Row2 - MNiTailParam.Rec1Row1;
                HOperatorSet.CropPart(ho_Image, out var imagePart, MNiTailParam.Rec1Row1, MNiTailParam.Rec1Column1, width1, height1);
                HOperatorSet.GetImageSize(imagePart, out var hv_Width, out var hv_Height);
                HOperatorSet.GenEmptyObj(out var ho_ROI_0);
                switch (MNiTailParam.NiDirect)
                {
                    case NiDirectEnum.镍片朝左:
                        HOperatorSet.GenRectangle1(out ho_ROI_0, 0, (hv_Width / 2), hv_Height - 1, hv_Width - 1);
                        break;
                    case NiDirectEnum.镍片朝右:
                        HOperatorSet.GenRectangle1(out ho_ROI_0, 0, 0, hv_Height - 1, (hv_Width / 2) - 1);
                        break;
                    default:
                        break;
                }
                HOperatorSet.ReduceDomain(imagePart, ho_ROI_0, out var ho_ImageReduced);
                HOperatorSet.Threshold(ho_ImageReduced, out var ho_Region, 0, MNiTailParam.MaxGray);
                //开运算剔除干扰
                HOperatorSet.OpeningRectangle1(ho_Region, out var ho_RegionOpening1, 10, 10);
                HOperatorSet.ClosingRectangle1(ho_RegionOpening1, out var ho_RegionClosing1, hv_Height / 12, hv_Height / 12);
                HOperatorSet.FillUp(ho_RegionClosing1, out var ho_RegionFillUp1);
                HOperatorSet.InnerRectangle1(ho_RegionFillUp1, out var hv_Row1, out var hv_Column1, out var hv_Row2, out var hv_Column2);
                HOperatorSet.GenEmptyObj(out var ho_Rectangle);
                switch (MNiTailParam.NiDirect)
                {
                    case NiDirectEnum.镍片朝左:
                        HOperatorSet.GenRectangle1(out ho_Rectangle, 0, hv_Column1, hv_Height - 1, hv_Width - 1);
                        break;
                    case NiDirectEnum.镍片朝右:
                        HOperatorSet.GenRectangle1(out ho_Rectangle, 0, 0, hv_Height - 1, hv_Column2);
                        break;
                    default:
                        break;
                }
                HOperatorSet.Difference(ho_ROI_0, ho_RegionFillUp1, out var ho_RegionDifference);
                HOperatorSet.OpeningRectangle1(ho_RegionDifference, out var ho_RegionOpening2, (hv_Width / 2) * 0.8, hv_Height / 60);
                HOperatorSet.Intersection(ho_Rectangle, ho_RegionOpening2, out var ho_RegionIntersection);
                HOperatorSet.SmallestRectangle1(ho_RegionIntersection, out var hv_Row11, out var hv_Column11, out var hv_Row21, out var hv_Column21);
                HOperatorSet.GenRectangle1(out ho_SelectedRegion, hv_Row11, hv_Column11, hv_Row21, hv_Column21);
                HOperatorSet.GenRectangle1(out ho_SelectedRegion, hv_Row11 + MNiTailParam.Rec1Row1, hv_Column11 + MNiTailParam.Rec1Column1, hv_Row21 + MNiTailParam.Rec1Row1, hv_Column21 + MNiTailParam.Rec1Column1);
                hv_Row = (hv_Row11 + hv_Row21) / 2 + MNiTailParam.Rec1Row1;

                switch (MNiTailParam.NiDirect)
                {
                    case NiDirectEnum.镍片朝左:
                        hv_Column = hv_Column11 + MNiTailParam.Rec1Column1;
                        break;
                    case NiDirectEnum.镍片朝右:
                        hv_Column = hv_Column21 + MNiTailParam.Rec1Column1;
                        break;
                    default:
                        break;
                }
                ho_ROI_0.Dispose();
                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionOpening1.Dispose();
                ho_RegionClosing1.Dispose();
                ho_RegionFillUp1.Dispose();
                ho_RegionOpening2.Dispose();
                ho_Rectangle.Dispose();
                ho_RegionDifference.Dispose();
                ho_RegionIntersection.Dispose();
                imagePart.Dispose();

                HOperatorSet.RegionFeatures(ho_SelectedRegion, "area", out var area);
                bool r = area.D > 10;
                if (!r)
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "NiTailFail";
                    }
                    else
                    {
                        msg += ";NiTailFail";
                    }
                }
                return r;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "NiTailError";
                }
                else
                {
                    msg += ";NiTailError";
                }
                return false;
            }

        }
    }
}
