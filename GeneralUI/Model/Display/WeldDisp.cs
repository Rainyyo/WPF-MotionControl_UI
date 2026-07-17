using GeneralMotionControlProject.Vision.Models.Display;
using GeneralMotionControlProject.WPF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Model.Display
{

    public class WeldPathDisp : DispBase
    {
        public double Left { get; set; }
        public double Bottom { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public string Stroke { get; set; }
    }
    public class WeldPointDisp : DispBase
    {
        public int Id { get; set; }
        private double left;
        public double Left
        {
            get { return left; }
            set { left = value; OnPropertyChanged(); }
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
            set { width = value; OnPropertyChanged(); }
        }
        private double height;

        public double Height
        {
            get { return height; }
            set { height = value; OnPropertyChanged(); }
        }
        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; OnPropertyChanged(); }
        }
        private bool select;

        public bool Select
        {
            get { return select; }
            set { select = value; OnPropertyChanged(); }
        }
    }
    public class DataPanelStatisticsDisp : DispBase
    {
        private int curPassCounter;
        public int CurPassCounter
        {
            get { return curPassCounter; }
            set { curPassCounter = value; OnPropertyChanged(); }
        }
        private double curPassYield;
        public double CurPassYield
        {
            get { return curPassYield; }
            set { curPassYield = value; OnPropertyChanged(); }
        }
        private int curCounter;
        public int CurCounter
        {
            get { return curCounter; }
            set { curCounter = value; OnPropertyChanged(); }
        }

        private int totalPassCounter;
        public int TotalPassCounter
        {
            get { return totalPassCounter; }
            set { totalPassCounter = value; OnPropertyChanged(); }
        }
        private double totalPassYield;
        public double TotalPassYield
        {
            get { return totalPassYield; }
            set { totalPassYield = value; OnPropertyChanged(); }
        }
        private int totalCounter;
        public int TotalCounter
        {
            get { return totalCounter; }
            set { totalCounter = value; OnPropertyChanged(); }
        }
    }
    public class FlyPointDisp : DispBase
    {
        public int Id { get; set; }
        public int PcsOrder { get; set; }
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
        private bool useLight1;

        public bool UseLight1
        {
            get { return useLight1; }
            set
            {
                if (useLight1 != value)
                {
                    useLight1 = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool useLight2;

        public bool UseLight2
        {
            get { return useLight2; }
            set
            {
                if (useLight2 != value)
                {
                    useLight2 = value;
                    OnPropertyChanged();
                }
            }
        }
    }
    public class FlyTrackDisp : DispBase
    {
        public int V1 { get; set; }
        private bool isChecked;

        public bool IsChecked
        {
            get { return isChecked; }
            set
            {
                if (isChecked != value)
                {
                    isChecked = value;
                    OnPropertyChanged();
                }
            }
        }
    }
    public class VisionScriptDisp : DispBase
    {
        public int Id { get; set; }
        public int Index { get; set; }
        public VisionProgramDisp ScriptFileName { get; set; }
        public int SelectedIndex { get; set; }
        private string result;
        public string Result
        {
            get { return result; }
            set { result = value; OnPropertyChanged(); }
        }
        public bool IsUse { get; set; }
        public int PcsOrder { get; set; }
    }
}
