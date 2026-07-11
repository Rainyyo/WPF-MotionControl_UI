using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Service
{
    interface IServoModbusService
    {
        bool Connected { get; set; }
        bool Connect(string _portName);
        int ReadInovance(byte station);
        void Close();
    }
}
