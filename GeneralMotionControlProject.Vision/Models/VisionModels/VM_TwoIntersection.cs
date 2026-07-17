using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_TwoIntersection:  FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                v2 = new HTuple();
                var twoIntersectionParam = JsonConvert.DeserializeObject<TwoIntersectionParam>(paramJson);
                #region 找模板
                bool isFindShapeModel = false;
                HTuple row1, column1, angle1, score1;
                {
                    ShapeModelParam MShapeModelParam = twoIntersectionParam.shapeModelParam;
                    HOperatorSet.ReadShapeModel(MShapeModelParam.FileName, out var hv_ModelID);
                    HOperatorSet.GenRectangle1(out var rec1, MShapeModelParam.Rec1Row1, MShapeModelParam.Rec1Column1, MShapeModelParam.Rec1Row2, MShapeModelParam.Rec1Column2);
                    HOperatorSet.ReduceDomain(ho_Image, rec1, out var imageReduced);
                    HOperatorSet.FindShapeModel(imageReduced, hv_ModelID, (new HTuple(MShapeModelParam.AngleStart)).TupleRad()
                       , (new HTuple(MShapeModelParam.AngleEnd - MShapeModelParam.AngleStart)).TupleRad(), MShapeModelParam.MinScore, 1, 0.5, "least_squares", MShapeModelParam.NumLevels, 0.75, out row1, out column1, out angle1, out score1);
                    rec1.Dispose();
                    if (score1.Length > 0)
                    {
                        isFindShapeModel = true;
                    }
                    else
                    {
                        if (MShapeModelParam.IsForce)
                        {
                            HOperatorSet.FindShapeModel(imageReduced, hv_ModelID, (new HTuple(MShapeModelParam.AngleStart)).TupleRad()
                            , (new HTuple(MShapeModelParam.AngleEnd - MShapeModelParam.AngleStart)).TupleRad(), 0.3, 0, 0.5, "least_squares", MShapeModelParam.NumLevels, 0.75, out var hv_Row2, out var hv_Column2, out var hv_Angle2, out var hv_Score2);
                            if (hv_Score2.Length > 0)
                            {
                                List<ShapeModeResultData> list = new List<ShapeModeResultData>();
                                for (int i = 0; i < hv_Score2.Length; i++)
                                {
                                    list.Add(new()
                                    {
                                        score = hv_Score2.DArr[i],
                                        row = hv_Row2.DArr[i],
                                        column = hv_Column2.DArr[i],
                                        angle = hv_Angle2.DArr[i],
                                    });
                                }
                                var okresults = list.Where(x => x.score >= MShapeModelParam.MinScore);
                                if (okresults.Any())
                                {
                                    isFindShapeModel = true;
                                    var okresultsarr = okresults.OrderByDescending(x => x.score).ToArray();
                                    row1 = new HTuple(okresultsarr[0].row);
                                    column1 = new HTuple(okresultsarr[0].column);
                                    angle1 = new HTuple(okresultsarr[0].angle);
                                    score1 = new HTuple(okresultsarr[0].score);
                                }
                            }
                        }
                    }
                    imageReduced.Dispose();
                    //if (isFindShapeModel)
                    //{
                    //    HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                    //    HTuple HomMat2D;
                    //    HOperatorSet.VectorAngleToRigid(0, 0, 0, row1, column1, angle1, out HomMat2D);
                    //    HOperatorSet.AffineTransContourXld(ho_ModelContours, out var contoursAffineTrans, HomMat2D);
                    //    HOperatorSet.GenRegionContourXld(contoursAffineTrans, out var ho_Region, "filled");
                    //    HOperatorSet.Union1(ho_Region, out ho_SelectedRegion);
                    //    ho_ModelContours.Dispose();
                    //    ho_Region.Dispose();
                    //    contoursAffineTrans.Dispose();
                    //}

                    HOperatorSet.ClearShapeModel(hv_ModelID);
                }
                #endregion
                if (isFindShapeModel)
                {
                    v2 = v2.TupleConcat($"1:查找模板成功。分数:{score1.D:f2}");
                    HTuple HomMat2D;
                    HOperatorSet.VectorAngleToRigid(twoIntersectionParam.ST_Row, twoIntersectionParam.ST_Column, twoIntersectionParam.ST_Angle, row1, column1, angle1, out HomMat2D);
                    HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                    HTuple hv_LineParameter1 = new HTuple();
                    HTuple hv_LineParameter2 = new HTuple();
                    HTuple hv_LineParameter3 = new HTuple();
                    HTuple hv_LineParameter4 = new HTuple();
                    {
                        LineParam Line1 = twoIntersectionParam.line1Param;
                        try
                        {
                            HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                            HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.StartRow, Line1.StartColumn, out var startRow, out var startColumn);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.EndRow, Line1.EndColumn, out var endRow, out var endColumn);
                            HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, Line1.MeasureLength1, Line1.MeasureLength2, Line1.MeasureSigma, Line1.MeasureThreshold, new HTuple(),
                                new HTuple(), out var hv_Index);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                                1);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                                Line1.MeasureTransition.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                                Line1.MeasureSelect.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                                Line1.MinScore);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                                Line1.NumMeasures);
                            HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                            HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                                "all_param", out hv_LineParameter1);
                            if (hv_LineParameter1.TupleLength() > 0)
                            {
                                HOperatorSet.GenRegionLine(out var ho_line1, hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3));
                                HOperatorSet.Union2(ho_line1, ho_SelectedRegion, out ho_SelectedRegion);
                                ho_line1.Dispose();
                                v2 = v2.TupleConcat($"2:查找直线1成功。");
                            }
                            else
                            {
                                v2 = v2.TupleConcat($"2:查找直线1失败。");
                            }

                            HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                        }
                        catch { }
                    }
                    {
                        LineParam Line1 = twoIntersectionParam.line2Param;
                        try
                        {
                            HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                            HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.StartRow, Line1.StartColumn, out var startRow, out var startColumn);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.EndRow, Line1.EndColumn, out var endRow, out var endColumn);
                            HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, Line1.MeasureLength1, Line1.MeasureLength2, Line1.MeasureSigma, Line1.MeasureThreshold, new HTuple(),
                                new HTuple(), out var hv_Index);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                                1);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                                Line1.MeasureTransition.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                                Line1.MeasureSelect.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                                Line1.MinScore);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                                Line1.NumMeasures);
                            HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                            HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                                "all_param", out hv_LineParameter2);
                            if (hv_LineParameter2.TupleLength() > 0)
                            {
                                HOperatorSet.GenRegionLine(out var ho_line1, hv_LineParameter2.TupleSelect(0), hv_LineParameter2.TupleSelect(1), hv_LineParameter2.TupleSelect(2), hv_LineParameter2.TupleSelect(3));
                                HOperatorSet.Union2(ho_line1, ho_SelectedRegion, out ho_SelectedRegion);
                                v2 = v2.TupleConcat($"3:查找直线2成功。");
                            }
                            else
                            {
                                v2 = v2.TupleConcat($"3:查找直线2失败。");
                            }
                            HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                        }
                        catch { }
                    }
                    {
                        LineParam Line1 = twoIntersectionParam.line3Param;
                        try
                        {
                            HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                            HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.StartRow, Line1.StartColumn, out var startRow, out var startColumn);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.EndRow, Line1.EndColumn, out var endRow, out var endColumn);
                            HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, Line1.MeasureLength1, Line1.MeasureLength2, Line1.MeasureSigma, Line1.MeasureThreshold, new HTuple(),
                                new HTuple(), out var hv_Index);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                                1);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                                Line1.MeasureTransition.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                                Line1.MeasureSelect.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                                Line1.MinScore);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                                Line1.NumMeasures);
                            HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                            HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                                "all_param", out hv_LineParameter3);
                            if (hv_LineParameter3.TupleLength() > 0)
                            {
                                HOperatorSet.GenRegionLine(out var ho_line1, hv_LineParameter3.TupleSelect(0), hv_LineParameter3.TupleSelect(1), hv_LineParameter3.TupleSelect(2), hv_LineParameter3.TupleSelect(3));
                                HOperatorSet.Union2(ho_line1, ho_SelectedRegion, out ho_SelectedRegion);
                                ho_line1.Dispose();
                                v2 = v2.TupleConcat($"4:查找直线3成功。");
                            }
                            else
                            {
                                v2 = v2.TupleConcat($"4:查找直线3失败。");
                            }
                            HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                        }
                        catch { }
                    }
                    {
                        LineParam Line1 = twoIntersectionParam.line4Param;
                        try
                        {
                            HOperatorSet.CreateMetrologyModel(out var hv_MetrologyHandle);
                            HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_Width, hv_Height);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.StartRow, Line1.StartColumn, out var startRow, out var startColumn);
                            HOperatorSet.AffineTransPoint2d(HomMat2D, Line1.EndRow, Line1.EndColumn, out var endRow, out var endColumn);
                            HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, startRow, startColumn, endRow, endColumn, Line1.MeasureLength1, Line1.MeasureLength2, Line1.MeasureSigma, Line1.MeasureThreshold, new HTuple(),
                                new HTuple(), out var hv_Index);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_instances",
                                1);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition",
                                Line1.MeasureTransition.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select",
                                Line1.MeasureSelect.ToString());
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score",
                                Line1.MinScore);
                            HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures",
                                Line1.NumMeasures);
                            HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                            HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                                "all_param", out hv_LineParameter4);
                            if (hv_LineParameter4.TupleLength() > 0)
                            {
                                HOperatorSet.GenRegionLine(out var ho_line1, hv_LineParameter4.TupleSelect(0), hv_LineParameter4.TupleSelect(1), hv_LineParameter4.TupleSelect(2), hv_LineParameter4.TupleSelect(3));
                                HOperatorSet.Union2(ho_line1, ho_SelectedRegion, out ho_SelectedRegion);
                                ho_line1.Dispose();
                                v2 = v2.TupleConcat($"5:查找直线4成功。");
                            }
                            else
                            {
                                v2 = v2.TupleConcat($"5:查找直线4失败。");
                            }
                            HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                        }
                        catch { }
                    }
                    if (hv_LineParameter1.TupleLength() > 0 && hv_LineParameter2.TupleLength() > 0 && hv_LineParameter3.TupleLength() > 0 && hv_LineParameter4.TupleLength() > 0)
                    {
                        HOperatorSet.IntersectionLines(hv_LineParameter1.TupleSelect(0), hv_LineParameter1.TupleSelect(1), hv_LineParameter1.TupleSelect(2), hv_LineParameter1.TupleSelect(3),
                            hv_LineParameter2.TupleSelect(0), hv_LineParameter2.TupleSelect(1), hv_LineParameter2.TupleSelect(2), hv_LineParameter2.TupleSelect(3), out var hv_Row1, out var hv_Column1, out var isOverlapping1);
                        HOperatorSet.IntersectionLines(hv_LineParameter3.TupleSelect(0), hv_LineParameter3.TupleSelect(1), hv_LineParameter3.TupleSelect(2), hv_LineParameter3.TupleSelect(3),
                            hv_LineParameter4.TupleSelect(0), hv_LineParameter4.TupleSelect(1), hv_LineParameter4.TupleSelect(2), hv_LineParameter4.TupleSelect(3), out var hv_Row2, out var hv_Column2, out var isOverlapping2);
                        hv_Row = new HTuple(hv_Row1.D).TupleConcat(hv_Row2.D);
                        hv_Column = new HTuple(hv_Column1.D).TupleConcat(hv_Column2.D);
                        return true;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(msg))
                        {
                            msg = "TwoIntersectionFail";
                        }
                        else
                        {
                            msg += ";TwoIntersectionFail";
                        }
                        return false;
                    }
                }
                else 
                {
                    v2 = v2.TupleConcat($"1:查找模板失败。");
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "TwoIntersectionFail";
                    }
                    else
                    {
                        msg += ";TwoIntersectionFail";
                    }
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "TwoIntersectionError";
                }
                else
                {
                    msg += ";TwoIntersectionError";
                }
                return false;
            }
            
        }
    }
}
