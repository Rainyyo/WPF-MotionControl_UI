using GeneralMotionControlProject.Axis.googoltech.GTS;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Service
{
    interface IUltrasonicService
    {
        ScannerReceiveData<byte[], uint> RxDataInd { get; set; }
        int WeldingNumber { get; set; }
        string Time { get; set; }
        string Date { get; set; }
        double WeldingTime { get; set; }
        public double PeakPower { get; set; }
        public double ActualEnergy { get; set; }
        public double TotalAbsoluteDepth { get; set; }
        public double RelativeDepth { get; set; }
        public double TotalRelativeDepth { get; set; }
        public double TriggerPressure { get; set; }
        public double WeldingPressure { get; set; }
        public string FrequencyChange { get; set; }
        public double SetAmplitudeA { get; set; }
        public string SetAmplitudeB { get; set; }
        public double ActualSpeed { get; set; }
        void Close();
        double GetEnc();
        double GetPressure();
        bool Open(string configJson);
        void Start(double triggerPressure = 55, double _delayTime = 1);

        void Stop();
    }
    public class UltrasonicBransonN01Service : IUltrasonicService
    {
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private int StartOut = 0, RoofSensorIn = 0;
        private int WendingOn = 11;
        private string SerialPortCOM = "COM1";
        private bool runFlag = false;
        private SerialPort serialPort = new SerialPort();
        public ScannerReceiveData<byte[], uint> RxDataInd { get; set; }
        public int WeldingNumber { get; set; }
        public string Time { get; set; }
        public string Date { get; set; }
        public double WeldingTime { get; set; }
        public double PeakPower { get; set; }
        public double ActualEnergy { get; set; }
        public double TotalAbsoluteDepth { get; set; }
        public double RelativeDepth { get; set; }
        public double TotalRelativeDepth { get; set; }
        public double TriggerPressure { get; set; }
        public double WeldingPressure { get; set; }
        public string FrequencyChange { get; set; }
        public double SetAmplitudeA { get; set; }
        public string SetAmplitudeB { get; set; }
        public double ActualSpeed { get; set; }
        public bool Open(string configJson)
        {
            try
            {
               
                dynamic config = JsonConvert.DeserializeObject<dynamic>(configJson);
                StartOut = config.StartOut;//输出信号
                RoofSensorIn = config.RoofSensorIn;//上到位传感器
                SerialPortCOM = config.SerialPortCOM;//串口
                WendingOn = config.WendingOn;
                if (serialPort.IsOpen)
                {
                    logger.Info($"串口{SerialPortCOM}已打开");
                    return false;
                }
                else
                {
                    serialPort.BaudRate = 9600;
                    serialPort.Parity = Parity.None;
                    serialPort.DataBits = 8;
                    serialPort.StopBits = StopBits.One;
                    serialPort.DataReceived += serialPort_DataReceived;
                    serialPort.PortName = SerialPortCOM;
                    serialPort.Open();
                    serialPort.DiscardInBuffer();
                    serialPort.DiscardOutBuffer();
                    serialPort.WriteTimeout = 5000;
                    serialPort.ReadTimeout = 5000;
                    return true;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                return false;
            }
        }
        public void Start(double triggerPressure = 200, double _delayTime = 1)
        {
            int stepnum = 0;
            Stopwatch sw01 = Stopwatch.StartNew();
            double delayTime = _delayTime <= 0 ? 1 : _delayTime;
            runFlag = true;
            while (true)
            {
                switch (stepnum)
                {
                    case 0:
                        {
                            GTSCard.SetDo(0, (short)StartOut, 0);
                            sw01.Restart();
                            stepnum = 1;
                        }
                        break;
                    case 1:
                        if (sw01.Elapsed.TotalSeconds > 0.5)
                        {
                            GTSCard.SetDo(0, (short)StartOut, 1);
                            stepnum = 2;
                        }
                        break;
                    case 2:
                        if (!GTSCard.GetDi(0, (ushort)RoofSensorIn) && sw01.Elapsed.TotalSeconds > delayTime && !GTSCard.GetDi(0, (ushort)WendingOn))//焊接机上传感器复位
                        {
                            stepnum = 3;
                        }
                        break;
                    default:
                        break;
                }
                if (!(GTSCard.GetDi(0, (ushort)RoofSensorIn) && stepnum == 3) || !runFlag)//焊接机上传感器复位
                {
                    sw01.Stop();
                    GTSCard.SetDo(0, (short)StartOut, 1);
                    break;
                }
                System.Threading.Thread.Sleep(100);
            }
        }
        public void Stop()
        {
            runFlag = false;
        }
        public void Close()
        {
            try
            {
                serialPort.DataReceived -= serialPort_DataReceived;
                serialPort.Close();
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }
        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                System.Threading.Thread.Sleep(200);
                int bytesToRead = serialPort.BytesToRead;
                byte[] array = new byte[bytesToRead];
                serialPort.Read(array, 0, bytesToRead);

                string result = Encoding.UTF8.GetString(array);
                string[] strs = result.Replace("\n", string.Empty).Replace("\r", string.Empty).Split(',');
                for (int i = 0; i < 15 && i < strs.Length; i++)
                {
                    switch (i)
                    {
                        case 0:
                            {
                                if (int.TryParse(strs[0], out var v1))
                                {
                                    WeldingNumber = v1;
                                }
                            }
                            break;
                        case 1:
                            {
                                Time = strs[1];
                            }
                            break;
                        case 2:
                            {
                                Date = strs[2];
                            }
                            break;
                        case 3:
                            {
                                if (double.TryParse(strs[3], out var v1))
                                {
                                    WeldingTime = v1;
                                }
                            }
                            break;
                        case 4:
                            {
                                if (double.TryParse(strs[4], out var v1))
                                {
                                    PeakPower = v1;
                                }
                            }
                            break;
                        case 5:
                            {
                                if (double.TryParse(strs[5], out var v1))
                                {
                                    ActualEnergy = v1;
                                }
                            }
                            break;
                        case 6:
                            {
                                if (double.TryParse(strs[6], out var v1))
                                {
                                    TotalAbsoluteDepth = v1;
                                }
                            }
                            break;
                        case 7:
                            {
                                if (double.TryParse(strs[7], out var v1))
                                {
                                    RelativeDepth = v1;
                                }
                            }
                            break;
                        case 8:
                            {
                                if (double.TryParse(strs[8], out var v1))
                                {
                                    TotalRelativeDepth = v1;
                                }
                            }
                            break;
                        case 9:
                            {
                                if (double.TryParse(strs[9], out var v1))
                                {
                                    TriggerPressure = v1;
                                }
                            }
                            break;
                        case 10:
                            {
                                if (double.TryParse(strs[10], out var v1))
                                {
                                    WeldingPressure = v1;
                                }
                            }
                            break;
                        case 11:
                            {
                                FrequencyChange = strs[11];
                            }
                            break;
                        case 12:
                            {
                                if (double.TryParse(strs[12], out var v1))
                                {
                                    SetAmplitudeA = v1;
                                }
                            }
                            break;
                        case 13:
                            {
                                SetAmplitudeB = strs[13];
                            }
                            break;
                        case 14:
                            {
                                if (double.TryParse(strs[14], out var v1))
                                {
                                    ActualSpeed = v1;
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }


                if (RxDataInd != null)
                {
                    RxDataInd(array, (uint)array.Length);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }

        public double GetPressure()
        {
            return 0;
        }
        public double GetEnc()
        {
            return 0;
        }
    }

    public class BransonN01Config
    {
        public int StartOut { get; set; }
        public int RoofSensorIn { get; set; }
        public string SerialPortCOM { get; set; }
        public int WendingOn { get; set; }
    }
    public class BransonN02Config
    {
        public int StartOut { get; set; }
        public int RoofSensorIn { get; set; }//气缸退到位传感器
        public string SerialPortCOM { get; set; }
        public string PCBIP { get; set; }//机架板IP
        public int PCBPort { get; set; }//机架板Port
        public int WendingOn { get; set; }
    }
}
