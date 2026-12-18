namespace GeneralMotionControlProject.Axis.googoltech
{
    public struct PTData
    {
        public double pos;
        public int time;
    }
    public class M1Point
    {
        public int IOIndex { get; set; }
        public bool OnOff { get; set; }
        public double Delay { get; set; }
        public double LaserPower { get; set; }
        public short LaserChannel { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double MidX { get; set; }
        public double MidY { get; set; }
        public double MidZ { get; set; }
        public double Radius { get; set; }
        public int CircleDir { get; set; }
        public double Speed { get; set; }
        public double Acc { get; set; }
        public ushort Type { get; set; }
    }
}
