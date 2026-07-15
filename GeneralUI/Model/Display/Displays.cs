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
}
