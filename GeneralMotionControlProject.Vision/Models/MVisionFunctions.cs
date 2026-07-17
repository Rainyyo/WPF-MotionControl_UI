using GeneralMotionControlProject.Vision.Data;
using GeneralMotionControlProject.Vision.Models.VisionModels;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace GeneralMotionControlProject.Vision.Models
{
    public class MVisionFunctions
    {
        [DllImport("halcon.dll")]
        public static extern void HIOCancelDraw();//退出画操作时，调用此函数
        public readonly List<VisionFunction> VisionFunctions;
        public readonly IDictionary<string, FunctionBase> FunDictionary;
        public readonly IDictionary<string, string> FunResutlDictionary;
        public MVisionFunctions()
        {
            VisionFunctions = new List<VisionFunction>
            {
                new VisionFunction() { Id = 1, Name = "ShapeModel", IconPath = "http数据交互模板.png", Alias = "模板识别" },
                new VisionFunction() { Id = 2, Name = "PreProcessing", IconPath = "创建目录模板.png", Alias = "预处理" },
                new VisionFunction() { Id = 3, Name = "BlobCircle", IconPath = "error处理模板.png", Alias = "Blob圆形" },
                new VisionFunction() { Id = 4, Name = "TwoLineIntersection", IconPath = "add-line.png", Alias = "直线和交点" },
                new VisionFunction() { Id = 5, Name = "NccModel", IconPath = "大桥.png", Alias = "NCC模板" },
                new VisionFunction() { Id = 6, Name = "BlobRectangle", IconPath = "矩形.png", Alias = "Blob矩形" },
                new VisionFunction() { Id = 7, Name = "OffsetPoint", IconPath = "两点最短地表路径.png", Alias = "点位偏移" },
                new VisionFunction() { Id = 8, Name = "TwoLineDistance", IconPath = "距离.png", Alias = "两线距离" },
                new VisionFunction() { Id = 9, Name = "BoundaryDetermination", IconPath = "路障.png", Alias = "边界判定" },
                new VisionFunction() { Id = 10, Name = "BlobArea", IconPath = "堆积面积.png", Alias = "Blob面积" },
                new VisionFunction() { Id = 11, Name = "ExtractContours", IconPath = "轮廓.png", Alias = "提取轮廓" },
                new VisionFunction() { Id = 12, Name = "NiTail", IconPath = "方块.png", Alias = "镍片尾部" },
                //new VisionFunction() { Id = 13, Name = "NiReversePlugging", IconPath = "layout-sidebar-inset-reverse.png", Alias = "镍片反插" },
                new VisionFunction() { Id = 14, Name = "CheckReWelded", IconPath = "六边形.png", Alias = "重复焊接" },
                new VisionFunction() { Id = 15, Name = "CattlePen", IconPath = "CattlePen.png", Alias = "焊点范围" },
                new VisionFunction() { Id = 16, Name = "TwoLineAndPoint", IconPath = "相对坐标.png", Alias = "两线和点" },
                new VisionFunction() { Id = 17, Name = "SingleLineAndPoint", IconPath = "single.png", Alias = "单线和点" },
                new VisionFunction() { Id = 18, Name = "LineIntersection", IconPath = "插入-求交点.png", Alias = "两线交点" },
                new VisionFunction() { Id = 19, Name = "PlanarUncalibDeformableModel", IconPath = "变形工具.png", Alias = "可变形模板" },
                new VisionFunction() { Id = 20, Name = "PreProcessing02", IconPath = "预处理02.png", Alias = "预处理02" },
                new VisionFunction() { Id = 21, Name = "CircleMatching", IconPath = "CircleMatching.png", Alias = "圆拟合" },
                new VisionFunction() { Id = 22, Name = "TwoIntersection", IconPath = "双星星.png", Alias = "两交点" },
                new VisionFunction() { Id = 23, Name = "Decompose3", IconPath = "颜色板图标.png", Alias = "颜色分离" },
                new VisionFunction() { Id = 24, Name = "TwoCircle", IconPath = "双圆.png", Alias = "双圆" },
                new VisionFunction() { Id = 25, Name = "BarcodePosition", IconPath = "扫码.png", Alias = "条码位置" },
            };
            FunDictionary = new Dictionary<string, FunctionBase>() {
                    { "PreProcessing", new VM_PreProcessing()},
                    { "ShapeModel", new VM_FindShapeModel()},
                    { "BlobCircle", new VM_BlobCircle()},
                    { "BlobRectangle", new VM_BlobRectangle()},
                    { "TwoLineIntersection", new VM_TwoLineIntersection()},
                    { "NccModel", new VM_FindNccModel()},
                    { "OffsetPoint", new VM_OffsetPoint()},
                    { "TwoLineDistance", new VM_TwoLineDistance()},
                    { "BoundaryDetermination", new VM_BoundaryDetermination()},
                    { "BlobArea", new VM_BlobArea()},
                    { "ExtractContours", new VM_ExtractContours()},
                    { "NiTail", new VM_NiTail()},
                    { "CheckReWelded", new VM_CheckReWelded()},
                    { "CattlePen", new VM_CattlePen()},
                    { "LineIntersection", new VM_LineIntersection()},
                    { "TwoLineAndPoint", new VM_TwoLineAndPoint()},
                    { "SingleLineAndPoint", new VM_SingleLineAndPoint()},
                    { "PlanarUncalibDeformableModel", new VM_FindPlanarUncalibDeformableModel()},
                    { "PreProcessing02", new VM_PreProcessing02()},
                    { "CircleMatching", new VM_CircleMatching()},
                    { "TwoIntersection", new VM_TwoIntersection()},
                    { "Decompose3", new VM_Decompose3()},
                    { "TwoCircle", new VM_TwoCircle()},
                    { "BarcodePosition", new VM_BarcodePosition()},
                };
            FunResutlDictionary = new Dictionary<string, string>() {
                    { "BlobAreaFail","Blob面积失败"},{ "BlobAreaError","Blob面积错误"},
                    { "BlobCircleError","Blob圆形错误"},
                    { "BlobRectangleFail","Blob矩形失败"},{ "BlobRectangleError","Blob矩形错误"},
                    { "BoundaryDeterminationFail","边界判定失败"},{ "BoundaryDeterminationError","边界判定错误"},
                    { "FindNccModelFail","Ncc模板识别失败"},{ "FindNccModelError","Ncc模板识别错误"},
                    { "FindShapeModelFail","模板识别失败"},{ "FindShapeModelError","模板识别错误"},
                    { "OffsetPointFail","点位偏移失败"},{ "OffsetPointError","点位偏移错误"},
                    { "PreProcessingError","预处理错误"},
                    { "TwoLineDistanceFail","两条直线距离失败"},{ "TwoLineDistanceError","两条直线距离错误"},
                    { "TwoLineIntersectionFail","两条直线和交点失败"},{ "TwoLineIntersectionError","两条直线和交点错误"},
                    { "LineIntersectionFail","直线和交点失败"},{ "LineIntersectionError","直线和交点错误"},
                    { "Limit","偏差超限"},
                    { "ExtractContoursFail","提取轮廓失败"},{ "ExtractContoursError","提取轮廓错误"},
                    { "NiTailFail","镍片尾部失败"},{ "NiTailError","镍片尾部错误"},
                    { "NiReversePluggingFail","镍片反插失败"},{ "NiReversePluggingError","镍片反插错误"},
                    { "CheckReWeldedFail","重复焊接失败"},{ "CheckReWeldedError","重复焊接错误"},
                    { "CattlePenFail","焊点范围失败"},{ "CattlePenError","焊点范围错误"},
                    { "TwoLineAndPointFail","两条直线和点失败"},{ "TwoLineAndPointError","两条直线和点错误"},
                    { "SingleLineAndPointFail","单直线和点失败"},{ "SingleLineAndPointError","单直线和点错误"},
                    { "PreProcessing02Error","预处理02错误"},
                    { "FindPlanarUncalibDeformableModelFail","可变形模板识别失败"},{ "FindPlanarUncalibDeformableModelError","可变形模板识别错误"},
                    { "CircleMatchingFail","圆拟合失败"},{ "CircleMatchingError","圆拟合错误"},
                    { "TwoIntersectionFail","两交点失败"},{ "TwoIntersectionError","两交点错误"},
                    { "Decompose3Fail","颜色分离失败"},{ "Decompose3Error","颜色分离错误"},
                    { "TwoCircleFail","双圆失败"},{ "TwoCircleError","双圆错误"},
                    { "BarcodePositionFail","条码位置失败"},{ "BarcodePositionError","条码位置错误"},
                };
        }
        // 全局/单例持有这些模型句柄
        private static HTuple _defaultQRModelHandle;
        private static HTuple _defaultDMModelHandle;
        private static List<HTuple> _trainedModelHandles = new();

        public static void InitModels()
        {
            if (_defaultQRModelHandle == null)
            {
                HOperatorSet.CreateDataCode2dModel("QR Code", new HTuple(), new HTuple(), out _defaultQRModelHandle);
                HOperatorSet.SetDataCode2dParam(_defaultQRModelHandle, "polarity", "any");
                HOperatorSet.SetDataCode2dParam(_defaultQRModelHandle, "string_encoding", "locale");
                HOperatorSet.SetDataCode2dParam(_defaultQRModelHandle, "timeout", 200);
            }
            if (_defaultDMModelHandle == null)
            {
                HOperatorSet.CreateDataCode2dModel("Data Matrix ECC 200", new HTuple(), new HTuple(), out _defaultDMModelHandle);
                HOperatorSet.SetDataCode2dParam(_defaultDMModelHandle, "polarity", "any");
                HOperatorSet.SetDataCode2dParam(_defaultDMModelHandle, "string_encoding", "locale");
                HOperatorSet.SetDataCode2dParam(_defaultDMModelHandle, "timeout", 200);
            }

            if (_trainedModelHandles.Count == 0)
            {
                string[] dcmFiles = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dcm", SearchOption.AllDirectories);
                foreach (var file in dcmFiles)
                {
                    HOperatorSet.ReadDataCode2dModel(file, out HTuple modelHandle);
                    _trainedModelHandles.Add(modelHandle);
                }
            }
        }

        // 程序退出时统一释放
        public static void DisposeModels()
        {
            if (_defaultQRModelHandle != null)
            {
                HOperatorSet.ClearDataCode2dModel(_defaultQRModelHandle);
                _defaultQRModelHandle = null;
            }
            if (_defaultDMModelHandle != null)
            {
                HOperatorSet.ClearDataCode2dModel(_defaultDMModelHandle);
                _defaultDMModelHandle = null;
            }

            foreach (var h in _trainedModelHandles)
                HOperatorSet.ClearDataCode2dModel(h);
            _trainedModelHandles.Clear();
        }
        /// <summary>
        /// 查找条码
        /// </summary>
        /// <param name="image">图片。不自动注销</param>
        /// <param name="rec">识别区域。如果为空则识别整幅图片。自动注销</param>
        /// <param name="symbolType">条码类型</param>
        /// <param name="DecodedDataStrings"></param>
        /// <param name="symbolXLD1"></param>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static bool FindBarcode(HObject image, HObject rec, int symbolType,
                               out HTuple DecodedDataStrings, out HObject symbolXLD1,
                               out HTuple row, out HTuple column, out HTuple angle)
        {
            row = new HTuple();
            column = new HTuple();
            angle = new HTuple();
            DecodedDataStrings = new HTuple();
            HOperatorSet.GenEmptyObj(out symbolXLD1);
            HObject rec2 = null, imageReduced = null;

            try
            {
                bool r = false;

                // 根据 symbolType 选对应的（预先创建好的）默认模型
                HTuple model;  // 或按 symbolType 拆成多个模型
                switch (symbolType)
                {
                    case 1:
                        model = _defaultDMModelHandle;
                        break;
                    default:
                        model = _defaultQRModelHandle;
                        break;
                }

                if (rec == null)
                {
                    HOperatorSet.GetImageSize(image, out var width, out var height);
                    HOperatorSet.GenRectangle1(out rec2, 0, 0, height - 1, width - 1);
                }
                else
                {
                    rec2 = rec;
                }

                HOperatorSet.ReduceDomain(image, rec2, out imageReduced);

                HOperatorSet.FindDataCode2d(imageReduced, out symbolXLD1,
                                            model, new HTuple(), new HTuple(),
                                            out var ResultHandles, out DecodedDataStrings);
                
                if (DecodedDataStrings.TupleLength() == 0)
                {
                    // 使用预读的多个训练模型
                    foreach (var trainedModel in _trainedModelHandles)
                    {
                        HOperatorSet.FindDataCode2d(imageReduced, out symbolXLD1,
                                                    trainedModel, new HTuple(), new HTuple(),
                                                    out ResultHandles, out DecodedDataStrings);

                        if (DecodedDataStrings.TupleLength() != 0)
                        {
                            HOperatorSet.GetDataCode2dResults(trainedModel, ResultHandles, "orientation", out HTuple angle0);
                            angle = angle0.TupleRad();
                            HOperatorSet.AreaCenterXld(symbolXLD1, out HTuple _, out row, out column, out _);
                            r = true;
                            break;
                        }
                    }
                }
                else
                {
                    HOperatorSet.GetDataCode2dResults(model, ResultHandles, "orientation", out HTuple angle0);
                    angle = angle0.TupleRad();
                    HOperatorSet.AreaCenterXld(symbolXLD1, out HTuple _, out row, out column, out _);
                    r = true;
                }

                return r;
            }
            catch
            {
                return false;
            }
            finally
            {
                rec2?.Dispose();
                imageReduced?.Dispose();
                // symbolXLD1 由调用方决定何时 Dispose（你需要在 UI 那边管理它）
            }
        }
        public static bool FindBarcode(HObject image, HObject rec, int symbolType,
                               out HTuple DecodedDataStrings, out HObject symbolXLD1)
        {
            HTuple row, column, angle;   // 内部临时变量
            return FindBarcode(image, rec, symbolType,
                               out DecodedDataStrings, out symbolXLD1,
                               out row, out column, out angle);
        }
    }
}
