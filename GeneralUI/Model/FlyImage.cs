using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Model
{
    public class FlyImage
    {
        public int CameraHand { get; set; }//0:左相机 1:右相机
        public int Track { get; set; }//第几行拍照
        public HObject MImage { get; set; }
        public int ImagePcsOrder { get; set; }//照片顺序
        public int Kind { get; set; }//0:定点拍照 1:飞拍拍照

    }
}
