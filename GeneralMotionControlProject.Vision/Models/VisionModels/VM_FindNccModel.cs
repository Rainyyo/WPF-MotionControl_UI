using HalconDotNet;
using Newtonsoft.Json;
using System;
using GeneralMotionControlProject.Vision.Models.Display;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_FindNccModel : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MShapeModelParam = JsonConvert.DeserializeObject<NccModelParam>(paramJson);
                HOperatorSet.ReadNccModel(MShapeModelParam.FileName, out var hv_ModelID);
                HOperatorSet.SetNccModelParam(hv_ModelID, "timeout", 300);
                HOperatorSet.GenRectangle1(out var rec1, MShapeModelParam.Rec1Row1, MShapeModelParam.Rec1Column1, MShapeModelParam.Rec1Row2, MShapeModelParam.Rec1Column2);
                HOperatorSet.ReduceDomain(ho_Image, rec1, out var imageReduced);
                HOperatorSet.FindNccModel(imageReduced, hv_ModelID, (new HTuple(MShapeModelParam.AngleStart)).TupleRad(),
                    (new HTuple(MShapeModelParam.AngleEnd - MShapeModelParam.AngleStart)).TupleRad(), MShapeModelParam.MinScore, 1, 0.5, "true", MShapeModelParam.NumLevels, out hv_Row, out hv_Column,
                    out hv_Angle, out hv_Score);
                HOperatorSet.ClearNccModel(hv_ModelID);
                imageReduced.Dispose();
                rec1.Dispose();
                if (hv_Score.Length > 0)
                {
                    return true;
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "FindNccModelFail";
                    }
                    else
                    {
                        msg += ";FindNccModelFail";
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "FindNccModelError";
                }
                else
                {
                    msg += ";FindNccModelError";
                }
                return false;
            }

        }
    }
}
