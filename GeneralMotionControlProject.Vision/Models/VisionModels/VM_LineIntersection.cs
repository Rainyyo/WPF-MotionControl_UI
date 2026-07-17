using HalconDotNet;
using Newtonsoft.Json;
using System;
using GeneralMotionControlProject.Vision.Models.Display;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_LineIntersection : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MLineIntersectionParam = JsonConvert.DeserializeObject<LineIntersectionParam>(paramJson);
                HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                HTuple hv_LineParameter1 = new HTuple(), hv_LineParameter2 = new HTuple();
                HObject ho_line1, ho_line2;
                HOperatorSet.GenEmptyObj(out ho_line1);
                HOperatorSet.GenEmptyObj(out ho_line2);
                HObject _ho_line1, _ho_line2;
                HOperatorSet.GenEmptyObj(out _ho_line1);
                HOperatorSet.GenEmptyObj(out _ho_line2);
                HTuple homMad2D;
                if (MLineIntersectionParam!.IsImageCenter)
                {
                    HOperatorSet.VectorAngleToRigid(MLineIntersectionParam.ST_Row, MLineIntersectionParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(MLineIntersectionParam.ST_Row, MLineIntersectionParam.ST_Column, new HTuple(MLineIntersectionParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
                }
                bool r1 = true;
                try
                {
                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MLineIntersectionParam.L1_StartRow, MLineIntersectionParam.L1_StartColumn, out var startRow, out var startColumn);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MLineIntersectionParam.L1_EndRow, MLineIntersectionParam.L1_EndColumn, out var endRow, out var endColumn);
                    HOperatorSet.GenRegionLine(out _ho_line1, startRow, startColumn, endRow, endColumn);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, MLineIntersectionParam.L1_MeasureLength1, MLineIntersectionParam.L1_MeasureLength2, MLineIntersectionParam.L1_MeasureSigma, MLineIntersectionParam.L1_MeasureThreshold, new HTuple(),
                        new HTuple(), out var hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                        MLineIntersectionParam.L1_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                        MLineIntersectionParam.L1_MeasureSelect.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                        MLineIntersectionParam.L1_MinScore);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                        MLineIntersectionParam.L1_NumMeasures);
                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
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
                    HOperatorSet.AffineTransPoint2d(homMad2D, MLineIntersectionParam.L2_StartRow, MLineIntersectionParam.L2_StartColumn, out var startRow, out var startColumn);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MLineIntersectionParam.L2_EndRow, MLineIntersectionParam.L2_EndColumn, out var endRow, out var endColumn);
                    HOperatorSet.GenRegionLine(out _ho_line2, startRow, startColumn, endRow, endColumn);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, MLineIntersectionParam.L2_MeasureLength1, MLineIntersectionParam.L2_MeasureLength2, MLineIntersectionParam.L2_MeasureSigma, MLineIntersectionParam.L2_MeasureThreshold, new HTuple(),
                        new HTuple(), out var hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                        MLineIntersectionParam.L2_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                        MLineIntersectionParam.L2_MeasureSelect.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                        MLineIntersectionParam.L2_MinScore);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                        MLineIntersectionParam.L2_NumMeasures);
                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                    //HOperatorSet.GetMetrologyObjectMeasures(out var contours, hv_MetrologyHandle, "all", "all", out var Row, out var Column);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                        "all_param", out hv_LineParameter2);
                    HOperatorSet.GenRegionLine(out ho_line2, hv_LineParameter2.TupleSelect(0), hv_LineParameter2.TupleSelect(1), hv_LineParameter2.TupleSelect(2), hv_LineParameter2.TupleSelect(3));
                    //HOperatorSet.GetMetrologyObjectResultContour(out ho_contour2, hv_MetrologyHandle, 0, "all", 1.5);
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                }
                catch
                {
                    r1 = false;
                }
                HOperatorSet.Union2(ho_line1, ho_SelectedRegion, out ho_SelectedRegion);
                HOperatorSet.Union2(ho_line2, ho_SelectedRegion, out ho_SelectedRegion);
                ho_line1.Dispose();
                ho_line2.Dispose();
                HOperatorSet.Union2(_ho_line1, maxRegion, out maxRegion);
                HOperatorSet.Union2(_ho_line2, maxRegion, out maxRegion);
                _ho_line1.Dispose();
                _ho_line2.Dispose();
                HOperatorSet.IntersectionLines(hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3),
                    hv_LineParameter2.TupleSelect(0), hv_LineParameter2.TupleSelect(1), hv_LineParameter2.TupleSelect(2), hv_LineParameter2.TupleSelect(3), out var hv_Row1, out var hv_Column1, out var isOverlapping1);

                hv_Row = hv_Row1;
                hv_Column = hv_Column1;
                HOperatorSet.AffineTransPoint2d(homMad2D, MLineIntersectionParam.L1_StartRow, MLineIntersectionParam.L1_StartColumn, out var startRow9, out var startColumn9);
                HOperatorSet.AffineTransPoint2d(homMad2D, MLineIntersectionParam.L1_EndRow, MLineIntersectionParam.L1_EndColumn, out var endRow9, out var endColumn9);
                HOperatorSet.AngleLx(startRow9, startColumn9, endRow9, endColumn9, out var hv_Angle0);
                HOperatorSet.AngleLx(hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3), out hv_Angle);
                var g1 = (hv_Angle - hv_Angle0).TupleDeg().D;
                if (g1 > 180)
                {
                    g1 -= 360;
                }
                if (g1 < -180)
                {
                    g1 += 360;
                }
                v1 = new HTuple(g1).TupleRad();
                if (g1 < MLineIntersectionParam.NiDegMin || g1 > MLineIntersectionParam.NiDegMax)
                {
                    r1 = false;
                }
                if (!r1)
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "LineIntersectionFail";
                    }
                    else
                    {
                        msg += ";LineIntersectionFail";
                    }
                }
                return r1;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "LineIntersectionError";
                }
                else
                {
                    msg += ";LineIntersectionError";
                }
                return false;
            }
        }
    }
}
