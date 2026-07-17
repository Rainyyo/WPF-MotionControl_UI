using CsvHelper;
using GeneralMotionControlProject.Vision.Models;
using GeneralMotionControlProject.Vision.Models.Display;
using GeneralUI.Data.MDb;
using HalconDotNet;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Model
{
    public class FlyImage
    {
        public int CameraHand { get; set; }//0:左相机 1:右相机
        public int Track { get; set; }//第几行拍照
        public HObject MImage { get; set; }
        public int ImagePcsOrder { get; set; }//照片顺序
        public int Kind { get; set; }//0:定点拍照 1:飞拍拍照

    }
    public class VisionResult
    {
        public int PcsOrder;
        public VResult result;//0:未做模板 1:没找到 2:超限 200:PASS
        public double deltaX;
        public double deltaY;
        public double deltaAngle;
        public HObject r_image;//计算图片
        public HObject r_region;
        public HObject r_recScale;
        public HTuple r_row;//焊接位置
        public HTuple r_column;
        public string r_name;
        public string r_additional_msg;
        public VisionResult()
        {
            PcsOrder = 0;
            result = VResult.Null;
            deltaX = 0;
            deltaY = 0;
            deltaAngle = 0;
            r_additional_msg = string.Empty;
        }
    }
    public enum VResult
    {
        Null,
        NG,
        Limit,
        PASS = 200
    }

    public static class MFunc
    {
        private static object csvLockObj = new object();
        private static Logger logger = LogManager.GetLogger("logmain");
        [DllImport("halcon.dll")]
        public static extern void HIOCancelDraw();//退出画操作时，调用此函数
        public static string LazerScript(string ip, string cmdstr, int port = 13000, bool isReceive = false)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {

                    var result = client.BeginConnect(ip, port, null, null);

                    var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(1));

                    if (!success)
                    {
                        throw new Exception("Failed to connect.");
                    }

                    client.EndConnect(result);

                    // Translate the passed message into ASCII and store it as a Byte array.
                    byte[] data = System.Text.Encoding.ASCII.GetBytes(cmdstr);

                    // Get a client stream for reading and writing.
                    //  Stream stream = client.GetStream();

                    NetworkStream stream = client.GetStream();

                    // Send the message to the connected TcpServer.
                    stream.Write(data, 0, data.Length);

                    stream.ReadTimeout = 3000;
                    // String to store the response ASCII representation.
                    string responseData = string.Empty;
                    if (isReceive)
                    {
                        // Buffer to store the response bytes.
                        data = new byte[256];
                        // Read the first batch of the TcpServer response bytes.
                        int bytes = stream.Read(data, 0, data.Length);
                        responseData = System.Text.Encoding.ASCII.GetString(data, 0, bytes);
                    }
                    // Close everything.
                    stream.Close();
                    client.Close();
                    return responseData;
                }
            }
            catch (Exception ex)
            {
                logger.Info($"{ip}:{cmdstr}");
                logger.Error(ex);
                return string.Empty;
            }
        }

        public static void VisionAction(MDbContext mdb, MVisionFunctions mVisionFunctions, string procedureName, HObject img, out HTuple row,
            out HTuple column, out HTuple angle, out HTuple result, out HObject r_region, out string additionalMessage)
        {
            result = new HTuple(0);
            try
            {
                VisionProgramDisp disp = JsonConvert.DeserializeObject<VisionProgramDisp>(procedureName);
                int id = disp.Id;
                HOperatorSet.GetImageSize(img, out var hv_Width, out var hv_Height);
                HTuple hv_row = new HTuple(0), hv_column = new HTuple(0), hv_angle = new HTuple(0), hv_score = new HTuple(0), v1 = new HTuple(0), v2 = new HTuple(0);
                string msg = string.Empty;
                HObject eImage = img.CopyObj(1, -1);
                HObject ngRegion, resultRegion;
                HOperatorSet.GenEmptyObj(out ngRegion);
                HOperatorSet.GenEmptyObj(out r_region);
                HOperatorSet.GenEmptyObj(out resultRegion);
                bool r1 = true;
                var projects = mdb.VisionProjects.Where(pro => pro.ProgramId == id).OrderBy(pro => pro.PcsOrder);
                if (projects.Any())
                {
                    var mprojects = projects.ToList();
                    foreach (var project in mprojects)
                    {
                        if (!r1)
                        {
                            break;
                        }
                        var _function = mVisionFunctions.VisionFunctions.FirstOrDefault(func => func.Id == project.FunctionId);
                        if (_function != null)
                        {
                            HObject SelectedRegion;
                            HOperatorSet.GenEmptyObj(out SelectedRegion);
                            r1 = mVisionFunctions.FunDictionary[_function.Name].Run(ref eImage, project.Parameter, ref hv_row, ref hv_column, ref hv_angle, ref hv_score, ref ngRegion, ref SelectedRegion, ref v1, ref v2, ref msg);
                            if (project.IsDisplayRegion)
                            {
                                HOperatorSet.Union2(resultRegion, SelectedRegion.CopyObj(1, -1), out resultRegion);
                            }
                            SelectedRegion.Dispose();
                        }
                        else
                        {
                            r1 = false;
                        }
                    }
                }
                else
                {
                    r1 = false;
                }
                if (r1)
                {
                    result = new HTuple(1);
                    row = hv_row;
                    column = hv_column;
                    angle = hv_angle;
                    r_region = resultRegion.CopyObj(1, -1);
                }
                else
                {
                    result = new HTuple(0);
                    row = new HTuple(0);
                    column = new HTuple(0);
                    angle = new HTuple(0);
                }
                additionalMessage = msg;
                eImage.Dispose();
                ngRegion.Dispose();
                resultRegion.Dispose();
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                result = new HTuple(0);
                row = new HTuple(0);
                column = new HTuple(0);
                angle = new HTuple(0);
                HOperatorSet.GenEmptyRegion(out r_region);
                additionalMessage = string.Empty;
            }

        }
        public static Tuple<bool, string, HObject> Find2DBarcode(HObject img, HObject rec1)
        {
            try
            {
                HOperatorSet.CreateDataCode2dModel("QR Code", new HTuple(), new HTuple(), out var DataCodeHandle);
                HOperatorSet.SetDataCode2dParam(DataCodeHandle, "polarity", "any");
                HOperatorSet.SetDataCode2dParam(DataCodeHandle, "timeout", 200);
                HOperatorSet.SetDataCode2dParam(DataCodeHandle, "string_encoding", "locale");
                HOperatorSet.ReduceDomain(img, rec1, out var imageReduced);
                HOperatorSet.FindDataCode2d(imageReduced, out var symbolXLD1, DataCodeHandle, new HTuple(), new HTuple(), out var ResultHandles, out var DecodedDataStrings);
                if (DecodedDataStrings.TupleLength() == 0)
                {
                    HOperatorSet.FindDataCode2d(imageReduced, out symbolXLD1, DataCodeHandle, "train", "all", out ResultHandles, out DecodedDataStrings);
                }
                imageReduced.Dispose();
                HOperatorSet.ClearDataCode2dModel(DataCodeHandle);
                if (DecodedDataStrings.TupleLength() > 0)
                {
                    string bar = DecodedDataStrings.TupleSelect(0).S;
                    return new Tuple<bool, string, HObject>(true, bar, symbolXLD1);
                }
                else
                {
                    HOperatorSet.GenEmptyObj(out var hObject);
                    return new Tuple<bool, string, HObject>(false, string.Empty, hObject);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
                HOperatorSet.GenEmptyObj(out var hObject);
                return new Tuple<bool, string, HObject>(false, string.Empty, hObject);
            }

        }
        public static void WriteCSV(string dirPath, string shortFileName, Comparison _record)
        {
            lock (csvLockObj)
            {
                try
                {
                    Directory.CreateDirectory(dirPath);
                    string filename = Path.Combine(dirPath, shortFileName);
                    if (!File.Exists(filename))
                    {
                        using (var writer = new StreamWriter(filename, false, Encoding.GetEncoding("gb2312")))
                        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                        {
                            csv.Context.RegisterClassMap<ComparisonMap>();
                            csv.WriteHeader<Comparison>();
                            csv.NextRecord();
                        }
                    }
                    using (var stream = File.Open(filename, FileMode.Append))
                    using (var writer = new StreamWriter(stream, Encoding.GetEncoding("gb2312")))
                    using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                    {
                        csv.Context.RegisterClassMap<ComparisonMap>();
                        csv.WriteRecord(_record);
                        csv.NextRecord();
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex);
                }
            }
        }
        //public static string GetFromBarService(IGetBarcodeService getBarcodeService)
        //{
        //    var fullbars = getBarcodeService.Barcodes.Where(x => !string.IsNullOrEmpty(x));
        //    if (fullbars.Any())
        //    {
        //        var bars = fullbars.ToArray();
        //        //剔除非法字符
        //        StringBuilder rBuilder = new StringBuilder(string.Join("_", bars));
        //        foreach (var rInvalidChar in Path.GetInvalidFileNameChars())
        //        {
        //            rBuilder.Replace(rInvalidChar.ToString(), string.Empty);
        //        }
        //        return rBuilder.ToString();
        //    }
        //    else
        //    {
        //        return string.Empty;
        //    }
        //}
    }
    public class MRec
    {
        public double Row1 { get; set; }
        public double Column1 { get; set; }
        public double Row2 { get; set; }
        public double Column2 { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
