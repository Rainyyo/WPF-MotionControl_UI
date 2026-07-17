using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_Decompose3 : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                HOperatorSet.CountChannels(ho_Image, out HTuple channels);
                if (channels.I == 3)
                {

                    var MDecompose3Param = JsonConvert.DeserializeObject<Decompose3Param>(paramJson);

                    HOperatorSet.Decompose3(ho_Image, out var imgR, out var imgG, out var imgB);
                    HOperatorSet.TransFromRgb(imgR, imgG, imgB, out var imgH, out var imgS, out var imgV, "hsv");
                    ho_Image.Dispose();

                    switch (MDecompose3Param.ColorKind)
                    {
                        case "G":
                            ho_Image = imgG.CopyObj(1, -1);
                            break;
                        case "B":
                            ho_Image = imgB.CopyObj(1, -1);
                            break;
                        case "H":
                            ho_Image = imgH.CopyObj(1, -1);
                            break;
                        case "S":
                            ho_Image = imgS.CopyObj(1, -1);
                            break;
                        case "V":
                            ho_Image = imgV.CopyObj(1, -1);
                            break;
                        case "R":
                        default:
                            ho_Image = imgR.CopyObj(1, -1);
                            break;
                    }
                    
                    imgR.Dispose();
                    imgG.Dispose();
                    imgB.Dispose();
                    imgH.Dispose();
                    imgS.Dispose();
                    imgV.Dispose();
                }
                return true;
			}
			catch (Exception ex)
			{
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "Decompose3Error";
                }
                else
                {
                    msg += ";Decompose3Error";
                }
                return false;
            }
        }
    }
}
