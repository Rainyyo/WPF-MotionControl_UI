using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_OffsetPoint : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MOffsetPointParam = JsonConvert.DeserializeObject<OffsetPointParam>(paramJson);
                if (MOffsetPointParam != null)
                {
                    HOperatorSet.VectorAngleToRigid(MOffsetPointParam.Original_Row, MOffsetPointParam.Original_Column, new HTuple(MOffsetPointParam.Original_Angle).TupleRad(),
                    hv_Row, hv_Column, hv_Angle, out var homMat2D);
                    HOperatorSet.AffineTransPoint2d(homMat2D, MOffsetPointParam.Target_Row, MOffsetPointParam.Target_Column, out hv_Row, out hv_Column);
                    hv_Angle = hv_Angle - new HTuple(MOffsetPointParam.Original_Angle).TupleRad() + new HTuple(MOffsetPointParam.Target_Angle).TupleRad();
                    return true;
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "OffsetPointFail";
                    }
                    else
                    {
                        msg += ";OffsetPointFail";
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "OffsetPointError";
                }
                else
                {
                    msg += ";OffsetPointError";
                }
                return false;
            }


        }
    }
}
