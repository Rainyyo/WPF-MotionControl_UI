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
}
