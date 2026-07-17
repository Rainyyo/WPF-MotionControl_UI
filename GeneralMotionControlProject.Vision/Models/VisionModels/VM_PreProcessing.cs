using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_PreProcessing : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MPreProcessingParam = JsonConvert.DeserializeObject<PreProcessingParam>(paramJson);
                if (MPreProcessingParam.IsUseEmphasize)
                {
                    HOperatorSet.MedianImage(ho_Image, out var ho_ImageMedian, "circle", 3, "mirrored");
                    HOperatorSet.MeanImage(ho_ImageMedian, out var ho_ImageMean, 7, 7);
                    HOperatorSet.Emphasize(ho_ImageMean, out var ho_ImageEmphasize, MPreProcessingParam.EmphasizeMaskWidth, MPreProcessingParam.EmphasizeMaskHeight, MPreProcessingParam.EmphasizeFactor);
                    HOperatorSet.AddImage(ho_ImageEmphasize, ho_ImageEmphasize, out var ho_ImageResult, 0.5, -30);
                
                    HOperatorSet.ScaleImage(ho_ImageResult, out ho_Image, 5, -20);

                    ho_ImageMedian.Dispose();
                    ho_ImageMean.Dispose();
                    ho_ImageEmphasize.Dispose();
                    ho_ImageResult.Dispose();
                }
                return true;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "PreProcessingError";
                }
                else
                {
                    msg += ";PreProcessingError";
                }
                return false;
            }

        }
    }
}
