using HalconDotNet;
using Newtonsoft.Json;
using System;
using GeneralMotionControlProject.Vision.Models.Display;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_BoundaryDetermination : FunctionBase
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
                var MBoundaryDeterminationParam = JsonConvert.DeserializeObject<BoundaryDeterminationParam>(paramJson);
                HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                HTuple hv_LineParameter1 = new HTuple();
                HObject ho_line1;
                HOperatorSet.GenEmptyObj(out ho_line1);
                HTuple homMad2D;
                if (MBoundaryDeterminationParam!.IsImageCenter)
                {
                    HOperatorSet.VectorAngleToRigid(MBoundaryDeterminationParam.ST_Row, MBoundaryDeterminationParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(MBoundaryDeterminationParam.ST_Row, MBoundaryDeterminationParam.ST_Column, new HTuple(MBoundaryDeterminationParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
                }
                bool r1 = true;
                try
                {
                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MBoundaryDeterminationParam.L1_StartRow, MBoundaryDeterminationParam.L1_StartColumn, out var startRow, out var startColumn);
                    HOperatorSet.AffineTransPoint2d(homMad2D, MBoundaryDeterminationParam.L1_EndRow, MBoundaryDeterminationParam.L1_EndColumn, out var endRow, out var endColumn);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, MBoundaryDeterminationParam.L1_MeasureLength1, MBoundaryDeterminationParam.L1_MeasureLength2, MBoundaryDeterminationParam.L1_MeasureSigma, MBoundaryDeterminationParam.L1_MeasureThreshold, new HTuple(),
                        new HTuple(), out var hv_Index);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                        MBoundaryDeterminationParam.L1_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                        MBoundaryDeterminationParam.L1_MeasureSelect.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                        MBoundaryDeterminationParam.L1_MinScore);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                        MBoundaryDeterminationParam.L1_NumMeasures);
                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                    //HOperatorSet.GetMetrologyObjectMeasures(out var contours, hv_MetrologyHandle, "all", "all", out var Row, out var Column);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                        "all_param", out hv_LineParameter1);
                    HOperatorSet.GenRegionLine(out ho_line1, hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3));
                    //HOperatorSet.GetMetrologyObjectResultContour(out ho_contour1, hv_MetrologyHandle, 0, "all", 1.5);

                    HOperatorSet.LinePosition(hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3), out _, out _, out v1, out _);
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                }
                catch
                {
                    r1 = false;
                }

                if (r1)
                {
                    HOperatorSet.Union1(ho_line1, out ho_SelectedRegion);

                }

                ho_line1.Dispose();

                bool r2 = false;
                if (MBoundaryDeterminationParam.IsNecessary)
                {
                    //需要这条直线
                    r2 = r1 && v1.D > MBoundaryDeterminationParam.BoundarylengthMin;
                }
                else
                {
                    r2 = !r1 || v1.D <= MBoundaryDeterminationParam.BoundarylengthMin;
                }
                if (!r2)
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "BoundaryDeterminationFail";
                    }
                    else
                    {
                        msg += ";BoundaryDeterminationFail";
                    }
                }
                return r2;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "BoundaryDeterminationError";
                }
                else
                {
                    msg += ";BoundaryDeterminationError";
                }
                return false;
            }
        }
    }
}
