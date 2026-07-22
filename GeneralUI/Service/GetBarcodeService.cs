using GeneralUI.Model;
using NLog;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GeneralUI.Service
{
    public interface IGetBarcodeService
    {
        string BoardBarcode { get; set; }
        string[] Barcodes { get; set; }
        SampleFlagInfo[] SampleFlagArr { get; set; }

        bool GetBarcode(int station);
        bool GetBarcode2(int station);
        RemoteBarcodeInfo? GetBarcode3(int station);
        RemoteBarcodeInfo? GetBarcode(string boardBar);
        void SetBarcode(string barcode, int product);
        void SendSampleResult(string barcode, int result);
    }
    public class GetBarcodeHttpService : IGetBarcodeService
    {
        #region 变量
        private HttpRestClient httpRestClient;
        private static Logger logger = LogManager.GetCurrentClassLogger();
        #endregion
        public string[] Barcodes { get; set; }
        public SampleFlagInfo[] SampleFlagArr { get; set; }

        public string BoardBarcode { get; set; }
        #region 功能函数
        public bool GetBarcode(int station)
        {
            try
            {
                BoardBarcode = string.Empty;
                var str = httpRestClient.Execute(new BaseRequest { Method = Method.Get, Route = $"find?position={station}" });
                str = str.Replace("\"", "");
                if (str != "Error" && str != "Not Found")
                {
                    var bars = str.Split(new char[] { '|' });
                    if (bars.Length > 0)
                    {
                        Barcodes = new string[bars.Length];
                        SampleFlagArr = new SampleFlagInfo[bars.Length];
                        for (int i = 0; i < Barcodes.Length; i++)
                        {
                            var strs = bars[i].Split(new char[] { ';' });
                            Barcodes[i] = strs[0];
                            SampleFlagArr[i] = new SampleFlagInfo() { Barcode = strs[0] };
                        }
                        return true;
                    }
                    else
                    {
                        Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                        SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                        return false;
                    }
                }
                else
                {
                    Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                    SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                    return false;
                }
            }
            catch (Exception ex)
            {
                Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                Debug.WriteLine(ex);
                return false;
            }

        }
        public bool GetBarcode2(int station)
        {
            try
            {
                RemoteBarcodeInfo _remoteBarcodeInfo = httpRestClient.Execute<RemoteBarcodeInfo>(new BaseRequest { Method = Method.Get, Route = $"find2?position={station}" });
                if (_remoteBarcodeInfo != null)
                    if (_remoteBarcodeInfo.ProductList.Count > 0)
                    {
                        BoardBarcode = _remoteBarcodeInfo.BoardBarcode;
                        Barcodes = new string[_remoteBarcodeInfo.ProductList.Count];
                        SampleFlagArr = new SampleFlagInfo[_remoteBarcodeInfo.ProductList.Count];
                        for (int i = 0; i < Barcodes.Length; i++)
                        {
                            Barcodes[i] = _remoteBarcodeInfo.ProductList[i].IsUse && (!_remoteBarcodeInfo.ProductList[i].IsSampleBarcode || (_remoteBarcodeInfo.ProductList[i].IsSampleBarcode && _remoteBarcodeInfo.ProductList[i].SampleStation == Settings.Default.StationIndex - 1)) ? _remoteBarcodeInfo.ProductList[i].ProductBarcode : string.Empty;
                            SampleFlagArr[i] = new SampleFlagInfo() { Barcode = _remoteBarcodeInfo.ProductList[i].ProductBarcode, IsSampleBarcode = _remoteBarcodeInfo.ProductList[i].IsSampleBarcode, SampleKind = _remoteBarcodeInfo.ProductList[i].SampleKind };

                        }
                        return true;
                    }
                    else
                    {
                        BoardBarcode = string.Empty;
                        Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                        SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                        return false;
                    }
                else
                {
                    BoardBarcode = string.Empty;
                    Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                    SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                    return false;
                }
            }
            catch (Exception ex)
            {
                BoardBarcode = string.Empty;
                Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                Debug.WriteLine(ex);
                return false;
            }
        }
        public RemoteBarcodeInfo? GetBarcode3(int station)
        {
            try
            {
                RemoteBarcodeInfo _remoteBarcodeInfo;
                int requstCount = 0;
                do
                {
                    _remoteBarcodeInfo = httpRestClient.Execute<RemoteBarcodeInfo>(new BaseRequest { Method = Method.Get, Route = $"find2?position={station}" });
                    if (_remoteBarcodeInfo != null)
                    {
                        if (_remoteBarcodeInfo.ProductList.Count > 0)
                        {
                            BoardBarcode = _remoteBarcodeInfo.BoardBarcode;
                            Barcodes = new string[_remoteBarcodeInfo.ProductList.Count];
                            SampleFlagArr = new SampleFlagInfo[_remoteBarcodeInfo.ProductList.Count];
                            for (int i = 0; i < Barcodes.Length; i++)
                            {
                                Barcodes[i] = _remoteBarcodeInfo.ProductList[i].IsUse && (!_remoteBarcodeInfo.ProductList[i].IsSampleBarcode || (_remoteBarcodeInfo.ProductList[i].IsSampleBarcode && _remoteBarcodeInfo.ProductList[i].SampleStation == Settings.Default.StationIndex - 1)) ? _remoteBarcodeInfo.ProductList[i].ProductBarcode : string.Empty;
                                SampleFlagArr[i] = new SampleFlagInfo() { Barcode = _remoteBarcodeInfo.ProductList[i].ProductBarcode, IsSampleBarcode = _remoteBarcodeInfo.ProductList[i].IsSampleBarcode, SampleKind = _remoteBarcodeInfo.ProductList[i].SampleKind };
                            }
                        }
                        else
                        {
                            BoardBarcode = string.Empty;
                            Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                            SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                        }
                    }
                    else
                    {
                        Thread.Sleep(500);
                    }
                    requstCount++;
                } while (_remoteBarcodeInfo == null && requstCount < 3);
                return _remoteBarcodeInfo;
            }
            catch (Exception ex)
            {
                BoardBarcode = string.Empty;
                Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                Debug.WriteLine(ex);
                return default;
            }

        }
        public RemoteBarcodeInfo? GetBarcode(string boardBar)
        {
            try
            {
                RemoteBarcodeInfo _remoteBarcodeInfo;
                int requstCount = 0;
                do
                {
                    _remoteBarcodeInfo = httpRestClient.Execute<RemoteBarcodeInfo>(new BaseRequest { Method = Method.Get, Route = $"findfrombarcode?barcode={boardBar}" });
                    if (_remoteBarcodeInfo != null)
                    {
                        if (_remoteBarcodeInfo.ProductList.Count > 0)
                        {
                            BoardBarcode = _remoteBarcodeInfo.BoardBarcode;
                            Barcodes = new string[_remoteBarcodeInfo.ProductList.Count];
                            SampleFlagArr = new SampleFlagInfo[_remoteBarcodeInfo.ProductList.Count];
                            for (int i = 0; i < Barcodes.Length; i++)
                            {
                                Barcodes[i] = _remoteBarcodeInfo.ProductList[i].IsUse && (!_remoteBarcodeInfo.ProductList[i].IsSampleBarcode || (_remoteBarcodeInfo.ProductList[i].IsSampleBarcode && _remoteBarcodeInfo.ProductList[i].SampleStation == Settings.Default.StationIndex)) ? _remoteBarcodeInfo.ProductList[i].ProductBarcode : string.Empty;
                                SampleFlagArr[i] = new SampleFlagInfo() { Barcode = _remoteBarcodeInfo.ProductList[i].ProductBarcode, IsSampleBarcode = _remoteBarcodeInfo.ProductList[i].IsSampleBarcode, SampleKind = _remoteBarcodeInfo.ProductList[i].SampleKind };
                            }
                        }
                        else
                        {
                            BoardBarcode = string.Empty;
                            Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                            SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                        }
                    }
                    else
                    {
                        Thread.Sleep(500);
                    }
                    requstCount++;
                } while (_remoteBarcodeInfo == null && requstCount < 3);
                return _remoteBarcodeInfo;
            }
            catch (Exception ex)
            {
                BoardBarcode = string.Empty;
                Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
                SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
                logger.Error(ex);
                return default;
            }
        }
        public void SendSampleResult(string barcode, int result)
        {
            try
            {
                logger.Info($"传送样本结果:Barcode:{barcode},Result:{result}");
                var str = httpRestClient.Execute(new BaseRequest { Method = Method.Post, Route = "SampleResult", Parameter = new SampleResultInfo() { Barcode = barcode, Result = result } });
                logger.Info($"传送样本:{str}");
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }
        public void SetBarcode(string barcode, int product)
        {
            try
            {
                Barcodes[product] = barcode;
                SampleFlagArr[product] = new SampleFlagInfo();
            }
            catch { }
        }
        #endregion
        #region 构造函数
        public GetBarcodeHttpService()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["GeneralUI.Settings.BarcodeApiUrl"].ConnectionString;
            Barcodes = new string[4] { string.Empty, string.Empty, string.Empty, string.Empty };
            SampleFlagArr = new SampleFlagInfo[4] { new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo(), new SampleFlagInfo() };
            httpRestClient = new HttpRestClient(connectionString);
        }
        #endregion
    }
    public class SampleResultInfo
    {
        public string Barcode { get; set; }
        public int Result { get; set; }//测试结果:0:OK,1:NG
    }
}
