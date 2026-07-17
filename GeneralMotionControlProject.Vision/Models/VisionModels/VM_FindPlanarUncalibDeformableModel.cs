using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_FindPlanarUncalibDeformableModel : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                HOperatorSet.GenEmptyObj(out ho_SelectedRegion);
                var MPlanarUncalibDeformableModelParam = JsonConvert.DeserializeObject<PlanarUncalibDeformableModelParam>(paramJson);
                HOperatorSet.ReadDeformableModel(MPlanarUncalibDeformableModelParam.FileName, out var hv_ModelID);
                HOperatorSet.GenRectangle1(out var rec1, MPlanarUncalibDeformableModelParam.Rec1Row1, MPlanarUncalibDeformableModelParam.Rec1Column1, MPlanarUncalibDeformableModelParam.Rec1Row2, MPlanarUncalibDeformableModelParam.Rec1Column2);
                HOperatorSet.ReduceDomain(ho_Image, rec1, out var imageReduced);
                HOperatorSet.FindPlanarUncalibDeformableModel(imageReduced, hv_ModelID, (new HTuple(MPlanarUncalibDeformableModelParam.AngleStart)).TupleRad()
                    , (new HTuple(MPlanarUncalibDeformableModelParam.AngleEnd - MPlanarUncalibDeformableModelParam.AngleStart)).TupleRad(), MPlanarUncalibDeformableModelParam.ScaleRMin, MPlanarUncalibDeformableModelParam.ScaleRMax, MPlanarUncalibDeformableModelParam.ScaleCMin, MPlanarUncalibDeformableModelParam.ScaleCMax,
                    MPlanarUncalibDeformableModelParam.MinScore, 1, 0.5, new HTuple(MPlanarUncalibDeformableModelParam.NumLevels), 0.75, "subpixel", "least_squares_very_high", out var hv_ResultHomMat2D, out hv_Score);
               
                imageReduced.Dispose();
                rec1.Dispose();
                if (hv_Score.Length > 0)
                {
                    HOperatorSet.GetDeformableModelContours(out var ho_ModelContours, hv_ModelID, 1);
                    HOperatorSet.ClearDeformableModel(hv_ModelID);
                    HOperatorSet.ProjectiveTransContourXld(ho_ModelContours, out var ho_TransContours, hv_ResultHomMat2D);
                   
                    HOperatorSet.GenRegionContourXld(ho_TransContours, out var ho_Region, "filled");
                    HOperatorSet.Union1(ho_Region, out ho_SelectedRegion);

                    ho_ModelContours.Dispose();
                    ho_TransContours.Dispose();
                    ho_Region.Dispose();
                    HOperatorSet.RegionFeatures(ho_SelectedRegion, "row", out hv_Row);
                    HOperatorSet.RegionFeatures(ho_SelectedRegion, "column", out hv_Column);

                    if (MPlanarUncalibDeformableModelParam.IsIgnoreAngle) 
                    {
                        hv_Angle = new HTuple(0);
                    }
                    else
                    {
                        var hv_a = hv_ResultHomMat2D.TupleSelect(0);
                        var hv_c = hv_ResultHomMat2D.TupleSelect(3);
                        hv_Angle = hv_c.TupleAtan2(hv_a);
                    }
                    return true;
                }
                else
                {
                    HOperatorSet.ClearDeformableModel(hv_ModelID);
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "FindPlanarUncalibDeformableModelFail";
                    }
                    else
                    {
                        msg += ";FindPlanarUncalibDeformableModelFail";
                    }
                    return false;
                }
             
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "FindPlanarUncalibDeformableModelError";
                }
                else
                {
                    msg += ";FindPlanarUncalibDeformableModelError";
                }
                return false;
            }

        }
    }
}
