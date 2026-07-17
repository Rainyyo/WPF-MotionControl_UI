using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_PreProcessing02 : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                var MPreProcessing02Param = JsonConvert.DeserializeObject<PreProcessing02Param>(paramJson);
                HOperatorSet.DerivateGauss(ho_Image, out var ho_DerivGauss, MPreProcessing02Param.Sigma, "eigenvalue1");
              
                HOperatorSet.MeanImage(ho_DerivGauss, out var ho_ImageMean, MPreProcessing02Param.MaskWidth, MPreProcessing02Param.MaskHeight);

                double Mult = (255.0 - 0) / (0.2 - 0);
                double Add = Mult * -1 * 0 + 0;
                HOperatorSet.ScaleImage(ho_ImageMean, out var imageScaled, Mult, Add);
                HOperatorSet.ConvertImageType(imageScaled, out ho_Image, "byte");
                imageScaled.Dispose();
                ho_DerivGauss.Dispose();
                ho_ImageMean.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "PreProcessing02Error";
                }
                else
                {
                    msg += ";PreProcessing02Error";
                }
                return false;
            }

        }
    }
}
