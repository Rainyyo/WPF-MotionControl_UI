using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Model
{
    public class Comparison
    {
        /// <summary>
        /// 焊接次数
        /// </summary>
        public int WeldingNumber { get; set; }//√
        /// <summary>
        /// 时间
        /// </summary>
        public string Time { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; }
        /// <summary>
        /// 焊接时间S
        /// </summary>
        public double WeldingTime { get; set; }//√
        /// <summary>
        /// 峰值功率%
        /// </summary>
        public double PeakPower { get; set; }//√
        /// <summary>
        /// 设定能量J
        /// </summary>
        public double SetActualEnergy { get; set; }//√
        /// <summary>
        /// 实际能量J
        /// </summary>
        public double ActualEnergy { get; set; }//√
        /// <summary>
        /// 绝对深度总值
        /// </summary>
        public double TotalAbsoluteDepth { get; set; }
        /// <summary>
        /// 相对深度
        /// </summary>
        public double RelativeDepth { get; set; }//√
        /// <summary>
        /// 相对深度总值
        /// </summary>
        public double TotalRelativeDepth { get; set; }
        /// <summary>
        /// 触发压力
        /// </summary>
        public double TriggerPressure { get; set; }//√
        /// <summary>
        /// 焊接压力
        /// </summary>
        public double WeldingPressure { get; set; }
        /// <summary>
        /// 频率变化
        /// </summary>
        public string FrequencyChange { get; set; }
        /// <summary>
        /// 设定振幅A%
        /// </summary>
        public double SetAmplitudeA { get; set; }//√
        /// <summary>
        /// 设定振幅B
        /// </summary>
        public string SetAmplitudeB { get; set; }
        /// <summary>
        /// 实际速率
        /// </summary>
        public double ActualSpeed { get; set; }
        /// <summary>
        /// 大板码
        /// </summary>
        public string BoardBarcode { get; set; }
        /// <summary>
        /// 产品码
        /// </summary>
        public string Barcode { get; set; }
        /// <summary>
        /// 焊点名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateMoment { get; set; }
        /// <summary>
        /// 手系
        /// </summary>
        public int Hand { get; set; }
        /// <summary>
        /// 方案
        /// </summary>
        public int LazerDocumentIndex { get; set; }
        /// <summary>
        /// PLC压力
        /// </summary>
        public double Pressure { get; set; }
        /// <summary>
        /// OK/NG
        /// </summary>
        public string Result { get; set; }
    }
    public class ComparisonMap : ClassMap<Comparison>
    {
        public ComparisonMap()
        {
            Map(m => m.Name).Name("焊点名称");
            Map(m => m.Hand).Name("手系");
            Map(m => m.LazerDocumentIndex).Name("方案");
            Map(m => m.OperateMoment).Name("操作时间");
            Map(m => m.Barcode).Name("产品码");
            Map(m => m.BoardBarcode).Name("大板码");
            Map(m => m.WeldingNumber).Name("焊接次数");
            Map(m => m.Time).Name("时间");
            Map(m => m.Date).Name("日期");
            Map(m => m.WeldingTime).Name("焊接时间S");
            Map(m => m.PeakPower).Name("峰值功率%");
            Map(m => m.ActualEnergy).Name("实际能量J");
            Map(m => m.TotalAbsoluteDepth).Name("绝对深度总值");
            Map(m => m.RelativeDepth).Name("相对深度");
            Map(m => m.TotalRelativeDepth).Name("相对深度总值");
            Map(m => m.TriggerPressure).Name("触发压力");
            Map(m => m.WeldingPressure).Name("焊接压力");
            Map(m => m.FrequencyChange).Name("频率变化");
            Map(m => m.SetAmplitudeA).Name("设定振幅A%");
            Map(m => m.SetAmplitudeB).Name("设定振幅B");
            Map(m => m.ActualSpeed).Name("实际速率");
            Map(m => m.Pressure).Name("PLC压力");
            Map(m => m.Result).Name("OK/NG结果");
        }
    }
}
