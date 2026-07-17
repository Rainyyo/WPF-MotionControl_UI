using HalconDotNet;
using Newtonsoft.Json;
using System;
using GeneralMotionControlProject.Vision.Models.Display;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_CheckReWelded : FunctionBase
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
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion,
            ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                HOperatorSet.GenEmptyObj(out ho_SelectedRegion);
                var MShapeModelParam = JsonConvert.DeserializeObject<CheckReWeldedParam>(paramJson);
                if (!MShapeModelParam.IsUse)
                {
                    return true;
                }
                HOperatorSet.ReadShapeModel(MShapeModelParam.FileName, out var hv_ModelID);
                HOperatorSet.GenRectangle1(out var rec1, MShapeModelParam.Rec1Row1, MShapeModelParam.Rec1Column1, MShapeModelParam.Rec1Row2, MShapeModelParam.Rec1Column2);
                HOperatorSet.ReduceDomain(ho_Image, rec1, out var imageReduced);
                HOperatorSet.FindShapeModel(imageReduced, hv_ModelID, (new HTuple(MShapeModelParam.AngleStart)).TupleRad()
                    , (new HTuple(MShapeModelParam.AngleEnd - MShapeModelParam.AngleStart)).TupleRad(), MShapeModelParam.MinScore, 1, 0.5, "least_squares", (new HTuple(MShapeModelParam.NumLevels)).TupleConcat(
                    1), 0.75, out var hv_Row1, out var hv_Column1, out var hv_Angle1, out var hv_Score1);
                HOperatorSet.ClearShapeModel(hv_ModelID);
                imageReduced.Dispose();
                rec1.Dispose();
                if (hv_Score1.Length > 0)
                {
                    v1 = hv_Score1;
                    HOperatorSet.ReadContourXldDxf(out var ModelContours, MShapeModelParam.FileName.Replace(".shm", ".dxf"), new HTuple(), new HTuple(), out var hv_DxfStatus);
                    HTuple HomMat2D;
                    HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_Row1, hv_Column1, hv_Angle1, out HomMat2D);
                    HObject TransContours;
                    HOperatorSet.AffineTransContourXld(ModelContours, out var contoursAffineTrans, HomMat2D);
                    HOperatorSet.GenRegionContourXld(contoursAffineTrans, out ho_SelectedRegion, "filled");
                    ModelContours.Dispose();
                    contoursAffineTrans.Dispose();
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "CheckReWeldedFail";
                    }
                    else
                    {
                        msg += ";CheckReWeldedFail";
                    }
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "CheckReWeldedError";
                }
                else
                {
                    msg += ";CheckReWeldedError";
                }
                return false;
            }
        }
    }
}
