using HalconDotNet;
using Newtonsoft.Json;
using System;
using GeneralMotionControlProject.Vision.Models.Display;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_CattlePen : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MCattlePenParam = JsonConvert.DeserializeObject<CattlePenParam>(paramJson);
                HTuple _row1, _column1;
                if (MCattlePenParam.ST_Mode != 0)
                {
                    HOperatorSet.ReadShapeModel(MCattlePenParam.FileName, out var hv_ModelID);
                    HOperatorSet.GenRectangle1(out var re2, MCattlePenParam.Rec1Row1, MCattlePenParam.Rec1Column1, MCattlePenParam.Rec1Row2, MCattlePenParam.Rec1Column2);
                    HOperatorSet.ReduceDomain(ho_Image, re2, out var imageReduced);
                    HOperatorSet.FindShapeModel(imageReduced, hv_ModelID, (new HTuple(MCattlePenParam.AngleStart)).TupleRad()
                        , (new HTuple(MCattlePenParam.AngleEnd - MCattlePenParam.AngleStart)).TupleRad(), MCattlePenParam.MinScore, 1, 0.5, "least_squares", (new HTuple(MCattlePenParam.NumLevels)).TupleConcat(
                        1), 0.75, out _row1, out _column1, out var _angle1, out var _score1);
                    HOperatorSet.ClearShapeModel(hv_ModelID);
                    imageReduced.Dispose();
                    re2.Dispose();
                }
                else
                {
                    HOperatorSet.GetImageSize(ho_Image, out var iamgewidth, out var imageheight);
                    _row1 = imageheight / 2;
                    _column1 = iamgewidth / 2;
                }

                HOperatorSet.VectorAngleToRigid(MCattlePenParam.ST_Row, MCattlePenParam.ST_Column, 0, _row1, _column1, 0, out var homMad2D);
                HOperatorSet.GenRectangle1(out var rec1, MCattlePenParam.RecRow1, MCattlePenParam.RecColumn1, MCattlePenParam.RecRow2, MCattlePenParam.RecColumn2);
                HOperatorSet.AffineTransRegion(rec1, out var affinerec1, homMad2D, "nearest_neighbor");
                HOperatorSet.TestRegionPoint(affinerec1, hv_Row, hv_Column, out HTuple isInside);
                ho_SelectedRegion = affinerec1.CopyObj(1, -1);
                rec1.Dispose();
                affinerec1.Dispose();
                if (isInside.I == 1)
                {
                    return true;
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "CattlePenFail";
                    }
                    else
                    {
                        msg += ";CattlePenFail";
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "CattlePenError";
                }
                else
                {
                    msg += ";CattlePenError";
                }
                return false;
            }

        }
    }
}
