using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_SingleLineAndPoint : FunctionBase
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
                var MSingleLineDistanceParam = JsonConvert.DeserializeObject<SingleLineAndPointParam>(paramJson);
                HObject imageMedian, imageEmphasize;
                HOperatorSet.GenEmptyObj(out imageMedian);
                HOperatorSet.GenEmptyObj(out imageEmphasize);
                if (MSingleLineDistanceParam.IsEnhanceImage)
                {
                    HOperatorSet.MedianRect(ho_Image, out imageMedian, 5, 115);
                    HOperatorSet.Emphasize(imageMedian, out imageEmphasize, 167, 3, 5);
                }
                else
                {
                    HOperatorSet.CopyObj(ho_Image, out imageEmphasize, 1, -1);
                }
                HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                HTuple hv_LineParameter1 = new HTuple();
                HObject ho_line1;
                HOperatorSet.GenEmptyObj(out ho_line1);
                HTuple homMad2D;
                if (MSingleLineDistanceParam!.IsImageCenter)
                {
                    HOperatorSet.VectorAngleToRigid(MSingleLineDistanceParam.ST_Row, MSingleLineDistanceParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(MSingleLineDistanceParam.ST_Row, MSingleLineDistanceParam.ST_Column, new HTuple(MSingleLineDistanceParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
                }
                bool r1 = true;
                try
                {
                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MSingleLineDistanceParam.L1_StartRow, MSingleLineDistanceParam.L1_StartColumn, out var startRow, out var startColumn);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MSingleLineDistanceParam.L1_EndRow, MSingleLineDistanceParam.L1_EndColumn, out var endRow, out var endColumn);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, MSingleLineDistanceParam.L1_MeasureLength1, MSingleLineDistanceParam.L1_MeasureLength2, MSingleLineDistanceParam.L1_MeasureSigma, MSingleLineDistanceParam.L1_MeasureThreshold, new HTuple(),
                        new HTuple(), out var hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                        MSingleLineDistanceParam.L1_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                        MSingleLineDistanceParam.L1_MeasureSelect.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                        MSingleLineDistanceParam.L1_MinScore);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                        MSingleLineDistanceParam.L1_NumMeasures);
                    HOperatorSet.ApplyMetrologyModel(imageEmphasize, hv_MetrologyHandle);
                    //HOperatorSet.GetMetrologyObjectMeasures(out var contours, hv_MetrologyHandle, "all", "all", out var Row, out var Column);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                        "all_param", out hv_LineParameter1);
                    HOperatorSet.GenRegionLine(out ho_line1, hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3));
                    //HOperatorSet.GetMetrologyObjectResultContour(out ho_contour1, hv_MetrologyHandle, 0, "all", 1.5);
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                }
                catch
                {
                    r1 = false;
                }

                HOperatorSet.Union2(ho_line1, ho_SelectedRegion, out ho_SelectedRegion);
                ho_line1.Dispose();

                imageMedian.Dispose();
                imageEmphasize.Dispose();

                HOperatorSet.AngleLx(MSingleLineDistanceParam.L1_StartRow, MSingleLineDistanceParam.L1_StartColumn, MSingleLineDistanceParam.L1_EndRow, MSingleLineDistanceParam.L1_EndColumn, out var hv_Angle0);
                HOperatorSet.AngleLx(hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3), out hv_Angle);
                var deltaAngle = (hv_Angle - hv_Angle0).TupleDeg().D;
                if (deltaAngle > 360)
                {
                    deltaAngle -= 360;
                }
                if (deltaAngle < -360)
                {
                    deltaAngle += 360;
                }
                if (deltaAngle < MSingleLineDistanceParam.NiDegMin || deltaAngle > MSingleLineDistanceParam.NiDegMax)
                {
                    r1 = false;
                }

                if (r1)
                {
                    HOperatorSet.ProjectionPl(MSingleLineDistanceParam.PointRow, MSingleLineDistanceParam.PointColumn, hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3), out hv_Row, out hv_Column);
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "SingleLineAndPointFail";
                    }
                    else
                    {
                        msg += ";SingleLineAndPointFail";
                    }
                }
                return r1;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "SingleLineAndPointError";
                }
                else
                {
                    msg += ";SingleLineAndPointError";
                }
                return false;
            }
        }
    }
}
