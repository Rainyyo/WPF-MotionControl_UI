using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    /// <summary>
    /// 模板识别
    /// </summary>
    public class VM_FindShapeModel : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                HOperatorSet.GenEmptyObj(out ho_SelectedRegion);
                var MShapeModelParam = JsonConvert.DeserializeObject<ShapeModelParam>(paramJson);
                HOperatorSet.ReadShapeModel(MShapeModelParam.FileName, out var hv_ModelID);
                HOperatorSet.GenRectangle1(out var rec1, MShapeModelParam.Rec1Row1, MShapeModelParam.Rec1Column1, MShapeModelParam.Rec1Row2, MShapeModelParam.Rec1Column2);
                HOperatorSet.ReduceDomain(ho_Image, rec1, out var imageReduced);
                HOperatorSet.FindShapeModel(imageReduced, hv_ModelID, (new HTuple(MShapeModelParam.AngleStart)).TupleRad()
                    , (new HTuple(MShapeModelParam.AngleEnd - MShapeModelParam.AngleStart)).TupleRad(), MShapeModelParam.MinScore, 1, 0.5, "least_squares", MShapeModelParam.NumLevels, 0.75, out hv_Row, out hv_Column, out hv_Angle, out hv_Score);
                
                rec1.Dispose();
                if (hv_Score.Length > 0)
                {
                    imageReduced.Dispose();
                    HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                    HOperatorSet.ClearShapeModel(hv_ModelID);
                    HTuple HomMat2D;
                    HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_Row, hv_Column, hv_Angle, out HomMat2D);
                    HOperatorSet.AffineTransContourXld(ho_ModelContours, out var contoursAffineTrans, HomMat2D);
                    HOperatorSet.GenRegionContourXld(contoursAffineTrans, out var ho_Region, "filled");
                    HOperatorSet.Union1(ho_Region, out ho_SelectedRegion);
                    ho_ModelContours.Dispose();
                    ho_Region.Dispose();
                    contoursAffineTrans.Dispose();

                    if (MShapeModelParam.IsOffset)
                    {
                        HOperatorSet.AffineTransPoint2d(HomMat2D, MShapeModelParam.OffsetRow, MShapeModelParam.OffsetColumn, out hv_Row, out hv_Column);
                        hv_Angle = new HTuple(MShapeModelParam.OffsetDeg).TupleRad() + hv_Angle;
                    }


                    return true;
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
                                var okresultsarr = okresults.OrderByDescending(x => x.score).ToArray();
                                hv_Row = new HTuple(okresultsarr[0].row);
                                hv_Column = new HTuple(okresultsarr[0].column);
                                hv_Angle = new HTuple(okresultsarr[0].angle);
                                hv_Score = new HTuple(okresultsarr[0].score);
                                imageReduced.Dispose();
                                HOperatorSet.GetShapeModelContours(out var ho_ModelContours, hv_ModelID, 1);
                                HOperatorSet.ClearShapeModel(hv_ModelID);
                                HTuple HomMat2D;
                                HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_Row, hv_Column, hv_Angle, out HomMat2D);
                                HOperatorSet.AffineTransContourXld(ho_ModelContours, out var contoursAffineTrans, HomMat2D);
                                HOperatorSet.GenRegionContourXld(contoursAffineTrans, out var ho_Region, "filled");
                                HOperatorSet.Union1(ho_Region, out ho_SelectedRegion);
                                ho_ModelContours.Dispose();
                                ho_Region.Dispose();
                                contoursAffineTrans.Dispose();

                                if (MShapeModelParam.IsOffset)
                                {
                                    HOperatorSet.AffineTransPoint2d(HomMat2D, MShapeModelParam.OffsetRow, MShapeModelParam.OffsetColumn, out hv_Row, out hv_Column);
                                    hv_Angle = new HTuple(MShapeModelParam.OffsetDeg).TupleRad() + hv_Angle;
                                }
                                return true;
                            }
                            else
                            {
                                list.Sort((x, y) => y.score.CompareTo(x.score));
                                hv_Score = new HTuple(list[0].score);
                            }
                        }
                    }
                    imageReduced.Dispose();
                    HOperatorSet.ClearShapeModel(hv_ModelID);
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "FindShapeModelFail";
                    }
                    else
                    {
                        msg += ";FindShapeModelFail";
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "FindShapeModelError";
                }
                else
                {
                    msg += ";FindShapeModelError";
                }
                return false;
            }

        }
    }
    class ShapeModeResultData
    {
        public double score;
        public double row;
        public double column;
        public double angle;
    }
}
