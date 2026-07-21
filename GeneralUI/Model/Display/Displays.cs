using GeneralMotionControlProject.WPF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Model.Display
{
    public class PartnumDisp
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class AxisStatusDisp : DispBase
    {
        private bool almState;

        public bool AlmState
        {
            get { return almState; }
            set
            {
                if (almState != value)
                {
                    almState = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool homeState;

        public bool HomeState
        {
            get { return homeState; }
            set
            {
                if (homeState != value)
                {
                    homeState = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool moveState;

        public bool MoveState
        {
            get { return moveState; }
            set
            {
                if (moveState != value)
                {
                    moveState = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool neglimitState;

        public bool NeglimitState
        {
            get { return neglimitState; }
            set
            {
                if (neglimitState != value)
                {
                    neglimitState = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool posLimitState;

        public bool PosLimitState
        {
            get { return posLimitState; }
            set
            {
                if (posLimitState != value)
                {
                    posLimitState = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool servoOnState;

        public bool ServoOnState
        {
            get { return servoOnState; }
            set
            {
                if (servoOnState != value)
                {
                    servoOnState = value;
                    OnPropertyChanged();
                }
            }
        }
        private double posPrf;

        public double PosPrf
        {
            get { return posPrf; }
            set
            {
                if (posPrf != value)
                {
                    posPrf = value;
                    OnPropertyChanged();
                }
            }
        }
        private double posEnc;

        public double PosEnc
        {
            get { return posEnc; }
            set
            {
                if (posEnc != value)
                {
                    posEnc = value;
                    OnPropertyChanged();
                }
            }
        }
    }
    public class AxisNormalPointDisp : DispBase
    {
        public string Name { get; set; }
        private double x;
        public double X
        {
            get { return x; }
            set
            {
                if (x != value)
                {
                    x = value;
                    OnPropertyChanged();
                }
            }
        }
        private double y;
        public double Y
        {
            get { return y; }
            set
            {
                if (y != value)
                {
                    y = value;
                    OnPropertyChanged();
                }
            }
        }
        private double z;
        public double Z
        {
            get { return z; }
            set
            {
                if (z != value)
                {
                    z = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Unit { get; set; }
    }
    public class XYPointDisp : DispBase
    {
        private double x;
        public double X
        {
            get { return x; }
            set
            {
                if (x != value)
                {
                    x = value;
                    OnPropertyChanged();
                }
            }
        }
        private double y;
        public double Y
        {
            get { return y; }
            set
            {
                if (y != value)
                {
                    y = value;
                    OnPropertyChanged();
                }
            }
        }
    }
    public class XYZPointDisp : XYPointDisp
    {
        private double z;
        public double Z
        {
            get { return z; }
            set
            {
                if (z != value)
                {
                    z = value;
                    OnPropertyChanged();
                }
            }
        }
        private double x1;
        public double X1
        {
            get { return x1; }
            set
            {
                if (x1 != value)
                {
                    x1 = value;
                    OnPropertyChanged();
                }
            }
        }
        private double y1;
        public double Y1
        {
            get { return y1; }
            set
            {
                if (y1 != value)
                {
                    y1 = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool isUse;
        public bool IsUse
        {
            get { return isUse; }
            set
            {
                if (isUse != value)
                {
                    isUse = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Alias { get; set; }
        public string Name { get; set; }
        public int Id { get; set; }
        private int productIndex;
        public int ProductIndex
        {
            get { return productIndex; }
            set
            {
                if (productIndex != value)
                {
                    if (value > 0 && value < 5)
                    {
                        productIndex = value;
                        OnPropertyChanged();
                    }
                }
            }
        }
        public int PcsOrderWork { get; set; }

        private double holdMilliseconde;
        public double HoldMilliseconde
        {
            get { return holdMilliseconde; }
            set
            {
                if (value >= 0 && value <= 1000)
                {
                    holdMilliseconde = value; OnPropertyChanged();
                }
            }
        }
        private double triggerPressure;
        public double TriggerPressure
        {
            get { return triggerPressure; }
            set
            {
                if (value >= 0 && value <= 1000)
                {
                    triggerPressure = value; OnPropertyChanged();
                }
            }
        }
        private int lazerDocumentIndex;
        public int LazerDocumentIndex
        {
            get { return lazerDocumentIndex; }
            set
            {
                if (lazerDocumentIndex != value)
                {
                    if (value > 0 && value < 8)
                    {
                        lazerDocumentIndex = value;
                    }
                    else
                    {
                        lazerDocumentIndex = 0;
                    }
                    OnPropertyChanged();
                }
            }
        }

    }
    public class LwPolylineDisp : DispBase
    {
        public int Id { get; set; }
        public int Kind { get; set; }//0:边框 1:产品 2:Pcs
        public int Hand { get; set; }//手臂
        private double left;
        public double Left
        {
            get { return left; }
            set
            {
                if (left != value)
                {
                    left = value;
                    OnPropertyChanged();
                }
            }
        }
        private double bottom;
        public double Bottom
        {
            get { return bottom; }
            set
            {
                if (bottom != value)
                {
                    bottom = value;
                    OnPropertyChanged();
                }
            }
        }
        private double width;
        public double Width
        {
            get { return width; }
            set
            {
                if (width != value)
                {
                    width = value;
                    OnPropertyChanged();
                }
            }
        }
        private double height;
        public double Height
        {
            get { return height; }
            set
            {
                if (height != value)
                {
                    height = value;
                    OnPropertyChanged();
                }
            }
        }
        private string borderColor;
        public string BorderColor
        {
            get { return borderColor; }
            set
            {
                if (borderColor != value)
                {
                    borderColor = value;
                    OnPropertyChanged();
                }
            }
        }
        private double borderThickness;
        public double BorderThickness
        {
            get { return borderThickness; }
            set
            {
                if (borderThickness != value)
                {
                    borderThickness = value;
                    OnPropertyChanged();
                }
            }
        }
    }

    public class BarcodePointDisp : DispBase
    {
        public int Id { get; set; }
        public HandEnum Hand { get; set; }
        public BarcodeEnum Kind { get; set; }
        public ProductEnum ProductIndex { get; set; }
        public BarcodeKindEnum BarcodeKind { get; set; }
        public double ExposureTime { get; set; }
        public bool UseLight1 { get; set; }
        public bool UseLight2 { get; set; }
        private double x;
        public double X
        {
            get { return x; }
            set
            {
                if (x != value)
                {
                    x = value;
                    OnPropertyChanged();
                }
            }
        }
        private double y;
        public double Y
        {
            get { return y; }
            set
            {
                if (y != value)
                {
                    y = value;
                    OnPropertyChanged();
                }
            }
        }
        private double z;
        public double Z
        {
            get { return z; }
            set
            {
                if (z != value)
                {
                    z = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
