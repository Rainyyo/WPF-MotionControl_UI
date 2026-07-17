using GeneralMotionControlProject.Vision.Models.Display;
using HalconDotNet;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace GeneralMotionControlProject.Vision.Models.VisionModels
{
    public class VM_BlobArea : FunctionBase
    {
        public override bool Run(ref HObject ho_Image, string paramJson, ref HTuple hv_Row, ref HTuple hv_Column, ref HTuple hv_Angle, ref HTuple hv_Score, ref HObject maxRegion, ref HObject ho_SelectedRegion, ref HTuple v1, ref HTuple v2, ref string msg)
        {
            try
            {
                bool r1 = true, r2 = true;
                var MBlobAreaParam = JsonConvert.DeserializeObject<BlobAreaParam>(paramJson);
                HOperatorSet.GetImageSize(ho_Image, out var hv_Width, out var hv_Height);
                HTuple homMad2D;
                if (MBlobAreaParam!.IsImageCenter)
                {
                    HOperatorSet.VectorAngleToRigid(MBlobAreaParam.ST_Row, MBlobAreaParam.ST_Column, 0, hv_Height / 2, hv_Width / 2, 0, out homMad2D);
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(MBlobAreaParam.ST_Row, MBlobAreaParam.ST_Column, new HTuple(MBlobAreaParam.ST_Angle).TupleRad(), hv_Row, hv_Column, hv_Angle, out homMad2D);
                }

                HOperatorSet.GenRectangle1(out var ho_Rectangle0, MBlobAreaParam.RecRow1, MBlobAreaParam.RecColumn1, MBlobAreaParam.RecRow2, MBlobAreaParam.RecColumn2);
                HOperatorSet.AffineTransRegion(ho_Rectangle0, out var ho_Rectangle, homMad2D, "nearest_neighbor");

                HOperatorSet.ReduceDomain(ho_Image, ho_Rectangle, out var ho_ImageReduced);
                HObject ho_Region;
                HOperatorSet.GenEmptyObj(out ho_Region);
                switch (MBlobAreaParam.CheckMode)
                {
                    case 0:
                        HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, MBlobAreaParam.Threshold, 255);
                        break;
                    case 1:
                    default:
                        HOperatorSet.Threshold(ho_ImageReduced, out ho_Region, 0, MBlobAreaParam.Threshold);
                        break;
                }
                HOperatorSet.RegionFeatures(ho_Region, "height", out var hv_RoiHeight);
                HOperatorSet.FillUp(ho_Region, out var ho_RegionFillUp);
                HOperatorSet.RegionFeatures(ho_RegionFillUp, "area", out var hv_area1);
                HOperatorSet.RegionFeatures(ho_Rectangle, "area", out var hv_area0);
                v1 = hv_area1 / hv_area0;

                HOperatorSet.Connection(ho_RegionFillUp,out var connectedRegions);
                HOperatorSet.RegionFeatures(connectedRegions, "area", out var hv_connectedRegions_area1);
                int _largestAreaIndex = 0;
                double maxAreaValue = hv_connectedRegions_area1.DArr.Max();
                for (int i = 0; i < hv_connectedRegions_area1.DArr.Length; i++)
                {
                    if (hv_connectedRegions_area1.DArr[i] == maxAreaValue)
                    {
                        _largestAreaIndex = i;
                        break;
                    }
                }
                HObject maxAreaRegion = connectedRegions.SelectObj(_largestAreaIndex + 1);
                HOperatorSet.RegionFeatures(maxAreaRegion, "row", out hv_Row);
                HOperatorSet.RegionFeatures(maxAreaRegion, "column", out hv_Column);
                hv_Angle = new HTuple(0.0);
                ho_SelectedRegion?.Dispose();
                ho_SelectedRegion = maxAreaRegion.CopyObj(1, -1);

                maxAreaRegion.Dispose();
                connectedRegions.Dispose();
                ho_Rectangle0.Dispose();
                ho_Rectangle.Dispose();

                ho_ImageReduced.Dispose();
                ho_Region.Dispose();
                ho_RegionFillUp.Dispose();

                hv_RoiHeight.Dispose();
                hv_area1.Dispose();
                hv_area0.Dispose();

                bool r = v1.D >= MBlobAreaParam.MinPercend && v1.D <= MBlobAreaParam.MaxPercend;
                if (!r)
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        msg = "BlobAreaFail";
                    }
                    else
                    {
                        msg += ";BlobAreaFail";
                    }
                }
                return r;
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                if (string.IsNullOrEmpty(msg))
                {
                    msg = "BlobAreaError";
                }
                else
                {
                    msg += ";BlobAreaError";
                }
                return false;
            }

        }
    }
}
