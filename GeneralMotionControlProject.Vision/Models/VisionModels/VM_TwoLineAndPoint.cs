using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_TwoLineAndPoint : FunctionBase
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
                var MTwoLineDistanceParam = JsonConvert.DeserializeObject<TwoLineAndPointParam>(paramJson);
                HObject imageMedian, imageEmphasize;
                HOperatorSet.GenEmptyObj(out imageMedian);
                HOperatorSet.GenEmptyObj(out imageEmphasize);
                if (MTwoLineDistanceParam.IsEnhanceImage)
                {
                    HOperatorSet.MedianRect(ho_Image, out imageMedian, 5, 115);
                    HOperatorSet.Emphasize(imageMedian, out imageEmphasize, 167, 3, 5);
                }
                else
                {
                    HOperatorSet.CopyObj(ho_Image, out imageEmphasize, 1, -1);
                }
                HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                HTuple hv_LineParameter1 = new HTuple(), hv_LineParameter3 = new HTuple();
                HObject ho_line1, ho_line3;
                HOperatorSet.GenEmptyObj(out ho_line1);
                HOperatorSet.GenEmptyObj(out ho_line3);
                HTuple homMad2D;
                if (MTwoLineDistanceParam!.IsImageCenter)
                {
                    HOperatorSet.VectorAngleToRigid(MTwoLineDistanceParam.ST_Row, MTwoLineDistanceParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(MTwoLineDistanceParam.ST_Row, MTwoLineDistanceParam.ST_Column, new HTuple(MTwoLineDistanceParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
                }
                bool r1 = true;
                try
                {
                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MTwoLineDistanceParam.L1_StartRow, MTwoLineDistanceParam.L1_StartColumn, out var startRow, out var startColumn);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MTwoLineDistanceParam.L1_EndRow, MTwoLineDistanceParam.L1_EndColumn, out var endRow, out var endColumn);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, MTwoLineDistanceParam.L1_MeasureLength1, MTwoLineDistanceParam.L1_MeasureLength2, MTwoLineDistanceParam.L1_MeasureSigma, MTwoLineDistanceParam.L1_MeasureThreshold, new HTuple(),
                        new HTuple(), out var hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                        MTwoLineDistanceParam.L1_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                        MTwoLineDistanceParam.L1_MeasureSelect.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                        MTwoLineDistanceParam.L1_MinScore);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                        MTwoLineDistanceParam.L1_NumMeasures);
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

                try
                {
                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MTwoLineDistanceParam.L3_StartRow, MTwoLineDistanceParam.L3_StartColumn, out var startRow, out var startColumn);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MTwoLineDistanceParam.L3_EndRow, MTwoLineDistanceParam.L3_EndColumn, out var endRow, out var endColumn);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, MTwoLineDistanceParam.L3_MeasureLength1, MTwoLineDistanceParam.L3_MeasureLength2, MTwoLineDistanceParam.L3_MeasureSigma, MTwoLineDistanceParam.L3_MeasureThreshold, new HTuple(),
                        new HTuple(), out var hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                        MTwoLineDistanceParam.L3_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                        MTwoLineDistanceParam.L3_MeasureSelect.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                        MTwoLineDistanceParam.L3_MinScore);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                        MTwoLineDistanceParam.L3_NumMeasures);
                    HOperatorSet.ApplyMetrologyModel(imageEmphasize, hv_MetrologyHandle);
                    //HOperatorSet.GetMetrologyObjectMeasures(out var contours, hv_MetrologyHandle, "all", "all", out var Row, out var Column);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                        "all_param", out hv_LineParameter3);
                    HOperatorSet.GenRegionLine(out ho_line3, hv_LineParameter3.TupleSelect(0), hv_LineParameter3.TupleSelect(1), hv_LineParameter3.TupleSelect(2), hv_LineParameter3.TupleSelect(3));
                    //HOperatorSet.GetMetrologyObjectResultContour(out ho_contour2, hv_MetrologyHandle, 0, "all", 1.5);
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                }
                catch
                {
                    r1 = false;
                }
                HOperatorSet.Union2(ho_line1, ho_line3, out ho_SelectedRegion);
                ho_line1.Dispose();
                ho_line3.Dispose();

                imageMedian.Dispose();
                imageEmphasize.Dispose();

                HOperatorSet.AngleLx(MTwoLineDistanceParam.L1_StartRow, MTwoLineDistanceParam.L1_StartColumn, MTwoLineDistanceParam.L1_EndRow, MTwoLineDistanceParam.L1_EndColumn, out var hv_Angle0);
                HOperatorSet.AngleLx(hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3), out hv_Angle);
                var deltaAngle = (hv_Angle - hv_Angle0).TupleDeg().D;
                if (deltaAngle > 180)
                {
                    deltaAngle -= 360;
                }
                if (deltaAngle < -180)
                {
                    deltaAngle += 360;
                }

                HOperatorSet.DistanceSs(hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3),
                    hv_LineParameter3.TupleSelect(0), hv_LineParameter3.TupleSelect(1), hv_LineParameter3.TupleSelect(2), hv_LineParameter3.TupleSelect(3), out var distmin, out var distmax);
                v1 = distmin;
                if (v1.D < MTwoLineDistanceParam.NiWidthMin || v1.D > MTwoLineDistanceParam.NiWidthMax || deltaAngle < MTwoLineDistanceParam.NiDegMin || deltaAngle > MTwoLineDistanceParam.NiDegMax)
                {
                    r1 = false;
                }
                if (r1)
                {
                    HOperatorSet.ProjectionPl(MTwoLineDistanceParam.PointRow, MTwoLineDistanceParam.PointColumn, hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3), out var RowProj1, out var ColProj1);
                    HOperatorSet.ProjectionPl(MTwoLineDistanceParam.PointRow, MTwoLineDistanceParam.PointColumn, hv_LineParameter3.TupleSelect(0), hv_LineParameter3.TupleSelect(1), hv_LineParameter3.TupleSelect(2), hv_LineParameter3.TupleSelect(3), out var RowProj2, out var ColProj2);

                    hv_Row = (RowProj1 + RowProj2) / 2;
                    hv_Column = (ColProj1 + ColProj2) / 2;

                    
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "TwoLineAndPointFail";
                    }
                    else
                    {
                        msg += ";TwoLineAndPointFail";
                    }
                }
                return r1;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "TwoLineAndPointError";
                }
                else
                {
                    msg += ";TwoLineAndPointError";
                }
                return false;
            }
        }
    }
}
