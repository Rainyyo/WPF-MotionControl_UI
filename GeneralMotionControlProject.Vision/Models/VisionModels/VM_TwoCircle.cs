using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_TwoCircle : FunctionBase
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
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var TwoCircleParamParam = JsonConvert.DeserializeObject<TwoCircleParam>(paramJson);
                HTuple homMad2D;
                HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                if (TwoCircleParamParam!.IsImageCenter)
                {
                    HOperatorSet.VectorAngleToRigid(TwoCircleParamParam.ST_Row, TwoCircleParamParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(TwoCircleParamParam.ST_Row, TwoCircleParamParam.ST_Column, new HTuple(TwoCircleParamParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
                }
                bool totalr = false;
                bool r111 = false;
                {
                    HOperatorSet.AffineTransPoint2d(homMad2D, TwoCircleParamParam.C1_Row, TwoCircleParamParam.C1_Column, out var startRow, out var startColumn);

                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);

                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, startRow, startColumn, TwoCircleParamParam.C1_Radius,
                        TwoCircleParamParam.C1_MeasureLength1, TwoCircleParamParam.C1_MeasureLength2, TwoCircleParamParam.C1_MeasureSigma, TwoCircleParamParam.C1_MeasureThreshold, new HTuple(), new HTuple(), out var hv_Index1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "measure_transition", TwoCircleParamParam.C1_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "measure_select",
                        TwoCircleParamParam.C1_MeasureSelect.ToString());

                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "num_measures",
                        TwoCircleParamParam.C1_NumMeasures);//小卡尺个数
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "min_score",
                        TwoCircleParamParam.C1_MinScore);
                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", 0, "result_type", "all_param", out var hv_Parameter);
                    if (hv_Parameter.TupleLength() > 0)
                    {
                        HOperatorSet.GetMetrologyObjectResultContour(out var ho_Contour, hv_MetrologyHandle, 0, "all", 1.5);
                        HOperatorSet.GenRegionContourXld(ho_Contour, out ho_SelectedRegion, "filled");
                        
                        hv_Row = hv_Parameter.TupleSelect(0);
                        hv_Column = hv_Parameter.TupleSelect(1);
                        v1 = hv_Parameter.TupleSelect(2);//Radius
                        r111 = true;
                    }
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                }
                if(r111)
                {
                    HOperatorSet.AffineTransPoint2d(homMad2D, TwoCircleParamParam.C2_Row, TwoCircleParamParam.C2_Column, out var startRow, out var startColumn);

                    HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);

                    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                    HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, startRow, startColumn, TwoCircleParamParam.C2_Radius,
                        TwoCircleParamParam.C2_MeasureLength1, TwoCircleParamParam.C2_MeasureLength2, TwoCircleParamParam.C2_MeasureSigma, TwoCircleParamParam.C2_MeasureThreshold, new HTuple(), new HTuple(), out var hv_Index1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "measure_transition", TwoCircleParamParam.C2_MeasureTransition.ToString());
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "measure_select",
                        TwoCircleParamParam.C2_MeasureSelect.ToString());

                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "num_measures",
                        TwoCircleParamParam.C2_NumMeasures);//小卡尺个数
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "num_instances",
                        1);
                    HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index1, "min_score",
                        TwoCircleParamParam.C2_MinScore);
                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", 0, "result_type", "all_param", out var hv_Parameter);
                    if (hv_Parameter.TupleLength() > 0)
                    {
                        HOperatorSet.GetMetrologyObjectResultContour(out var ho_Contour, hv_MetrologyHandle, 0, "all", 1.5);
                        HOperatorSet.GenRegionContourXld(ho_Contour, out HObject ho_SelectedRegion2, "filled");
                        HOperatorSet.Union2(ho_SelectedRegion, ho_SelectedRegion2, out ho_SelectedRegion);

                        HTuple hv_Row2 = hv_Parameter.TupleSelect(0);
                        HTuple hv_Column2 = hv_Parameter.TupleSelect(1);
                        v2 = hv_Parameter.TupleSelect(2);//Radius
                        HOperatorSet.AngleLx(hv_Row, hv_Column, hv_Row2, hv_Column2, out hv_Angle);
                        ho_SelectedRegion2.Dispose();
                        totalr = true;
                    }
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                }
                

                if (totalr)
                {
                    return true;
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "TwoCircleFail";
                    }
                    else
                    {
                        msg += ";TwoCircleFail";
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "TwoCircleError";
                }
                else
                {
                    msg += ";TwoCircleError";
                }
                return false;
            }
        }
    }
}
