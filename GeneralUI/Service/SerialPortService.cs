using NLog;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Service
{
    public delegate void ScannerReceiveData<T1, T2>(T1 arg1, T2 arg2);
    interface ISerialPortService
    {
        ScannerReceiveData<byte[], uint> RxDataInd { get; set; }
        bool OpenPort(string _portName);
        void Close();
    }
    public class SerialPortService : ISerialPortService
    {
        private static readonly Logger logger = LogManager.GetLogger("logmain");
        private SerialPort serialPort = new SerialPort();
        public ScannerReceiveData<byte[], uint> RxDataInd { get; set; }
        public void Close()
        {
            try
            {
                serialPort.Close();
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }
        public bool OpenPort(string _portName)
        {
            try
            {
                if (serialPort.IsOpen)
                {
                    logger.Info($"串口{_portName}已打开");
                    return false;
                }
                else
                {

                    serialPort.PortName = _portName;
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
            }
            return false;
        }
        public SerialPortService()
        {
            serialPort.BaudRate = 9600;
            serialPort.Parity = Parity.None;
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.DataReceived += serialPort_DataReceived;
        }

        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                System.Threading.Thread.Sleep(200);
                int bytesToRead = serialPort.BytesToRead;
                byte[] array = new byte[bytesToRead];
                serialPort.Read(array, 0, bytesToRead);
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
    }
}
