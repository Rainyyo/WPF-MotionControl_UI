using GeneralMotionControlProject.WPF;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GeneralMotionControlProject.Vision.Models.Display
{
    public class VisionProgramDisp : DispBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class VisionFunctionDisp : DispBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Alias { get; set; }
        public string IconPath { get; set; }
    }
    public class VisionProjectDisp : DispBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Alias { get; set; }
        public string IconPath { get; set; }
        public int ProgramId { get; set; }
        public int FunctionId { get; set; }
        public int PcsOrder { get; set; }
        public string Parameter { get; set; }
        private DispReuslt result;

        public DispReuslt Result
        {
            get { return result; }
            set
            {
                if (result != value)
                {
                    result = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsDisplayRegion { get; set; }
    }
    public class GenShapeModelParam : DispBase
    {
        public int numLevels;
        public int NumLevels {
            get { return numLevels; }
            set 
            {
                if (value >= 0 && value <= 10)
                {
                    numLevels = value;
                    OnPropertyChanged();
                }
            } 
        }
        private string optimization;

        public string Optimization
        {
            get { return optimization; }
            set { optimization = value; OnPropertyChanged(); }
        }

        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        private double angleStep;

        public double AngleStep
        {
            get { return angleStep; }
            set { angleStep = value; OnPropertyChanged(); }
        }
        private int thresholdLower;

        public int ThresholdLower
        {
            get { return thresholdLower; }
            set { thresholdLower = value; OnPropertyChanged(); }
        }

        private int thresholdUpper;

        public int ThresholdUpper
        {
            get { return thresholdUpper; }
            set { thresholdUpper = value; OnPropertyChanged(); }
        }

        private int contrast;

        public int Contrast
        {
            get { return contrast; }
            set { contrast = value; OnPropertyChanged(); }
        }

        private int minContrast;

        public int MinContrast
        {
            get { return minContrast; }
            set { minContrast = value; OnPropertyChanged(); }
        }

    }
    public class GenNccModelParam
    {
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
    }
    public class ShapeModelParam
    {
        public int NumLevels { get; set; }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        public string FileName { get; set; }
        public double MinScore { get; set; }
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public bool IsForce { get; set; }
        public bool IsOffset { get; set; }
        public double OffsetRow { get; set; }
        public double OffsetColumn { get; set; }
        public double OffsetDeg { get; set; }
    }
    public class CattlePenParam : DispBase
    {
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public int numLevels;
        public int NumLevels
        {
            get { return numLevels; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    numLevels = value;
                }
            }
        }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        private string fileName;
        public string FileName
        {
            get { return fileName; }
            set { fileName = value; OnPropertyChanged(); }
        }
        private double minScore;
        public double MinScore
        {
            get { return minScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    minScore = value;
                }
            }
        }
        public int ST_Mode { get; set; }//0:以图像中心 1:以模板位置
        public double ST_Row { get; set; }//基准位置
        public double ST_Column { get; set; }
        public double RecRow1 { get; set; }
        public double RecColumn1 { get; set; }
        public double RecRow2 { get; set; }
        public double RecColumn2 { get; set; }
    }
    public class CheckReWeldedParam : DispBase
    {
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public bool IsUse { get; set; }
        public int numLevels;
        public int NumLevels
        {
            get { return numLevels; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    numLevels = value;
                }
            }
        }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        private string fileName;

        public string FileName
        {
            get { return fileName; }
            set
            {
                if (fileName != value)
                {
                    fileName = value;
                    OnPropertyChanged();
                }
            }
        }
        private double minScore;
        public double MinScore
        {
            get { return minScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    minScore = value;
                }
            }
        }
    }
    public class ExtractContoursParam
    {
        private double contourslengthMin;
        public double ContourslengthMin
        {
            get { return contourslengthMin; }
            set
            {
                if (value > 0 && value <= 3999)
                {
                    contourslengthMin = value;
                }
            }
        }
        private double maskSize;

        public double MaskSize//窗口宽度
        {
            get { return maskSize; }
            set
            {
                if (value > 1 && value <= 999)
                {
                    maskSize = value;
                }
            }
        }
        private double scale;

        public double Scale//K值
        {
            get { return scale; }
            set
            {
                if (value >= 0.01 && value <= 0.9)
                {
                    scale = value;
                }
            }
        }

        public LightDarkEnum LightDark { get; set; }
        public bool IsImageCenter { get; set; }
        public double ST_Row { get; set; }
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        public double RecRow1 { get; set; }
        public double RecColumn1 { get; set; }
        public double RecRow2 { get; set; }
        public double RecColumn2 { get; set; }
        public bool IsNecessary { get; set; }
    }
    public class PreProcessing02Param
    {
        private double sigma;
        public double Sigma
        {
            get { return sigma; }
            set
            {
                if (value >= 0.01 && value <= 50)
                {
                    sigma = value;
                }
            }
        }
        private int maskWidth;
        public int MaskWidth
        {
            get { return maskWidth; }
            set
            {
                if (value >= 1 && value <= 501)
                {
                    maskWidth = value;
                }
            }
        }
        private int maskHeight;
        public int MaskHeight
        {
            get { return maskHeight; }
            set
            {
                if (value >= 1 && value <= 501)
                {
                    maskHeight = value;
                }
            }
        }
    }
    public class PlanarUncalibDeformableModelParam
    {
        public int NumLevels { get; set; }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        public string FileName { get; set; }
        public double MinScore { get; set; }
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public double ScaleCMin { get; set; }
        public double ScaleCMax { get; set; }
        public double ScaleRMin { get; set; }
        public double ScaleRMax { get; set; }
        public bool IsIgnoreAngle { get; set; }
    }
    public class TwoIntersectionParam
    {
        public double ST_Row { get; set; }//基准位置
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        public ShapeModelParam shapeModelParam;
        public LineParam line1Param;
        public LineParam line2Param;
        public LineParam line3Param;
        public LineParam line4Param;
    }
    public class LineParam
    {
        public double StartRow { get; set; }
        public double StartColumn { get; set; }
        public double EndRow { get; set; }
        public double EndColumn { get; set; }
        public double MeasureLength1 { get; set; }
        public double MeasureLength2 { get; set; }
        private int measureThreshold;
        public int MeasureThreshold
        {
            get { return measureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    measureThreshold = value;
                }
            }
        }
        private double measureSigma;
        public double MeasureSigma
        {
            get { return measureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    measureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum MeasureSelect { get; set; }
        public MeasureTransitionEnum MeasureTransition { get; set; }
        private int numMeasures;
        public int NumMeasures
        {
            get { return numMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    numMeasures = value;
                }
            }
        }
        private double minScore;
        public double MinScore
        {
            get { return minScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    minScore = value;
                }
            }
        }
    }
    public class GenPlanarUncalibDeformableModelParam : DispBase
    {
        public int numLevels;
        public int NumLevels
        {
            get { return numLevels; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    numLevels = value;
                    OnPropertyChanged();
                }
            }
        }
        private string optimization;

        public string Optimization
        {
            get { return optimization; }
            set { optimization = value; OnPropertyChanged(); }
        }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        private double angleStep;

        public double AngleStep
        {
            get { return angleStep; }
            set { angleStep = value; OnPropertyChanged(); }
        }
        private int thresholdLower;

        public int ThresholdLower
        {
            get { return thresholdLower; }
            set { thresholdLower = value; OnPropertyChanged(); }
        }

        private int thresholdUpper;

        public int ThresholdUpper
        {
            get { return thresholdUpper; }
            set { thresholdUpper = value; OnPropertyChanged(); }
        }
        private int minContrast;

        public int MinContrast
        {
            get { return minContrast; }
            set { minContrast = value; OnPropertyChanged(); }
        }
    }
    public class PlanarUncalibDeformableModelParamDisp : DispBase
    {
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public int numLevels;
        public int NumLevels
        {
            get { return numLevels; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    numLevels = value;
                }
            }
        }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        private string fileName;

        public string FileName
        {
            get { return fileName; }
            set
            {
                if (fileName != value)
                {
                    fileName = value;
                    OnPropertyChanged();
                }
            }
        }
        private double minScore;
        public double MinScore
        {
            get { return minScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    minScore = value;
                }
            }
        }
        private double scaleRMin;
        public double ScaleRMin
        {
            get { return scaleRMin; }
            set
            {
                if (value > 0)
                {
                    scaleRMin = value;
                }
            }
        }
        private double scaleRMax;
        public double ScaleRMax
        {
            get { return scaleRMax; }
            set
            {
                if (value >= scaleRMin)
                {
                    scaleRMax = value;
                }
            }
        }

        private double scaleCMin;
        public double ScaleCMin
        {
            get { return scaleCMin; }
            set
            {
                if (value > 0)
                {
                    scaleCMin = value;
                }
            }
        }
        private double scaleCMax;
        public double ScaleCMax
        {
            get { return scaleCMax; }
            set
            {
                if (value >= scaleCMin)
                {
                    scaleCMax = value;
                }
            }
        }
        public bool IsIgnoreAngle { get; set; }
    }
    public class CircleMatchingParam : DispBase
    {
        public bool IsImageCenter { get; set; }
        private double sT_Row;

        public double ST_Row
        {
            get { return sT_Row; }
            set { sT_Row = value; OnPropertyChanged(); }
        }

        private double sT_Column;

        public double ST_Column
        {
            get { return sT_Column; }
            set { sT_Column = value; OnPropertyChanged(); }
        }
        public double ST_Angle { get; set; }
        public double C1_Row { get; set; }
        public double C1_Column { get; set; }
        public double C1_Radius { get; set; }
        public double C1_MeasureLength1 { get; set; }
        public double C1_MeasureLength2 { get; set; }
        private int c1_MeasureThreshold;
        public int C1_MeasureThreshold
        {
            get { return c1_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    c1_MeasureThreshold = value;
                }
            }
        }
        private double c1_MeasureSigma;
        public double C1_MeasureSigma
        {
            get { return c1_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    c1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum C1_MeasureSelect { get; set; }
        public MeasureTransitionEnum C1_MeasureTransition { get; set; }
        private int c1_NumMeasures;
        public int C1_NumMeasures
        {
            get { return c1_NumMeasures; }
            set
            {
                if (value > 0 && value <= 99)
                {
                    c1_NumMeasures = value;
                }
            }
        }
        private double c1_MinScore;
        public double C1_MinScore
        {
            get { return c1_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    c1_MinScore = value;
                }
            }
        }

    }
    public class TwoCircleParam : DispBase
    {
        private bool isImageCenter;

        public bool IsImageCenter
        {
            get { return isImageCenter; }
            set { isImageCenter = value; OnPropertyChanged(); }
        }

        private double sT_Row;

        public double ST_Row
        {
            get { return sT_Row; }
            set { sT_Row = value; OnPropertyChanged(); }
        }

        private double sT_Column;

        public double ST_Column
        {
            get { return sT_Column; }
            set { sT_Column = value; OnPropertyChanged(); }
        }
        private double sT_Angle;

        public double ST_Angle
        {
            get { return sT_Angle; }
            set { sT_Angle = value; OnPropertyChanged(); }
        }
        #region C1
        public double C1_Row { get; set; }
        public double C1_Column { get; set; }
        public double C1_Radius { get; set; }
        public double C1_MeasureLength1 { get; set; }
        public double C1_MeasureLength2 { get; set; }
        private int c1_MeasureThreshold;
        public int C1_MeasureThreshold
        {
            get { return c1_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    c1_MeasureThreshold = value;
                }
            }
        }
        private double c1_MeasureSigma;
        public double C1_MeasureSigma
        {
            get { return c1_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    c1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum C1_MeasureSelect { get; set; }
        public MeasureTransitionEnum C1_MeasureTransition { get; set; }
        private int c1_NumMeasures;
        public int C1_NumMeasures
        {
            get { return c1_NumMeasures; }
            set
            {
                if (value > 0 && value <= 99)
                {
                    c1_NumMeasures = value;
                }
            }
        }
        private double c1_MinScore;
        public double C1_MinScore
        {
            get { return c1_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    c1_MinScore = value;
                }
            }
        }
        #endregion

        #region C2
        public double C2_Row { get; set; }
        public double C2_Column { get; set; }
        public double C2_Radius { get; set; }
        public double C2_MeasureLength1 { get; set; }
        public double C2_MeasureLength2 { get; set; }
        private int c2_MeasureThreshold;
        public int C2_MeasureThreshold
        {
            get { return c2_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    c2_MeasureThreshold = value;
                }
            }
        }
        private double c2_MeasureSigma;
        public double C2_MeasureSigma
        {
            get { return c2_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    c2_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum C2_MeasureSelect { get; set; }
        public MeasureTransitionEnum C2_MeasureTransition { get; set; }
        private int c2_NumMeasures;
        public int C2_NumMeasures
        {
            get { return c2_NumMeasures; }
            set
            {
                if (value > 0 && value <= 99)
                {
                    c2_NumMeasures = value;
                }
            }
        }
        private double c2_MinScore;
        public double C2_MinScore
        {
            get { return c2_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    c2_MinScore = value;
                }
            }
        }
        #endregion

    }
    public class BarcodePositionParam : DispBase
    {
        private bool isImageCenter;

        public bool IsImageCenter
        {
            get { return isImageCenter; }
            set { isImageCenter = value; OnPropertyChanged(); }
        }

        private double sT_Row;

        public double ST_Row
        {
            get { return sT_Row; }
            set { sT_Row = value; OnPropertyChanged(); }
        }

        private double sT_Column;

        public double ST_Column
        {
            get { return sT_Column; }
            set { sT_Column = value; OnPropertyChanged(); }
        }
        private double sT_Angle;

        public double ST_Angle
        {
            get { return sT_Angle; }
            set { sT_Angle = value; OnPropertyChanged(); }
        }
        public double RecRow1 { get; set; }
        public double RecColumn1 { get; set; }
        public double RecRow2 { get; set; }
        public double RecColumn2 { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public SymbolTypeEnum SymbolType { get; set; }
    }
    public class LineIntersectionParam : DispBase
    {
        public bool IsImageCenter { get; set; }
        private double sT_Row;

        public double ST_Row
        {
            get { return sT_Row; }
            set { sT_Row = value; OnPropertyChanged(); }
        }

        private double sT_Column;

        public double ST_Column
        {
            get { return sT_Column; }
            set { sT_Column = value; OnPropertyChanged(); }
        }

        public double ST_Angle { get; set; }
        private double niDegMin;
        public double NiDegMin
        {
            get { return niDegMin; }
            set
            {
                if (value >= -30 && value <= 30)
                {
                    niDegMin = value;
                }
            }
        }
        private double niDegMax;
        public double NiDegMax
        {
            get { return niDegMax; }
            set
            {
                if (value >= -30 && value <= 30)
                {
                    niDegMax = value;
                }
            }
        }
        public double L1_StartRow { get; set; }
        public double L1_StartColumn { get; set; }
        public double L1_EndRow { get; set; }
        public double L1_EndColumn { get; set; }
        public double L1_MeasureLength1 { get; set; }
        public double L1_MeasureLength2 { get; set; }
        private int l1_MeasureThreshold;
        public int L1_MeasureThreshold
        {
            get { return l1_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l1_MeasureThreshold = value;
                }
            }
        }
        private double l1_MeasureSigma;
        public double L1_MeasureSigma
        {
            get { return l1_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L1_MeasureSelect { get; set; }
        public MeasureTransitionEnum L1_MeasureTransition { get; set; }
        private int l1_NumMeasures;
        public int L1_NumMeasures
        {
            get { return l1_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l1_NumMeasures = value;
                }
            }
        }
        private double l1_MinScore;
        public double L1_MinScore
        {
            get { return l1_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l1_MinScore = value;
                }
            }
        }
        public double L2_StartRow { get; set; }
        public double L2_StartColumn { get; set; }
        public double L2_EndRow { get; set; }
        public double L2_EndColumn { get; set; }
        public double L2_MeasureLength1 { get; set; }
        public double L2_MeasureLength2 { get; set; }
        private int l2_MeasureThreshold;
        public int L2_MeasureThreshold
        {
            get { return l2_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l2_MeasureThreshold = value;
                }
            }
        }
        private double l2_MeasureSigma;
        public double L2_MeasureSigma
        {
            get { return l2_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l2_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L2_MeasureSelect { get; set; }
        public MeasureTransitionEnum L2_MeasureTransition { get; set; }
        private int l2_NumMeasures;
        public int L2_NumMeasures
        {
            get { return l2_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l2_NumMeasures = value;
                }
            }
        }
        private double l2_MinScore;
        public double L2_MinScore
        {
            get { return l2_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l2_MinScore = value;
                }
            }
        }
    }
    public class NiTailParam
    {
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public NiDirectEnum NiDirect { get; set; }
        private int maxGray;

        public int MaxGray
        {
            get { return maxGray; }
            set
            {
                if (value > 0 && value <= 255)
                {
                    maxGray = value;
                }
            }
        }
    }
    public class NccModelParam
    {
        public int NumLevels { get; set; }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        public string FileName { get; set; }
        public double MinScore { get; set; }
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
    }
    public class ShapeModelParamDisp : DispBase
    {
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public int numLevels;
        public int NumLevels
        {
            get { return numLevels; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    numLevels = value;
                }
            }
        }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        private string fileName;

        public string FileName
        {
            get { return fileName; }
            set
            {
                if (fileName != value)
                {
                    fileName = value;
                    OnPropertyChanged();
                }
            }
        }
        private double minScore;
        public double MinScore 
        {
            get { return minScore; }
            set 
            {
                if (value >= 0 && value <= 1)
                {
                    minScore = value;
                }
            } 
        }
        public bool IsForce { get; set; }
        public bool IsOffset { get; set; }
        private double offsetRow;

        public double OffsetRow
        {
            get { return offsetRow; }
            set { offsetRow = value; OnPropertyChanged(); }
        }
        private double offsetColumn;

        public double OffsetColumn
        {
            get { return offsetColumn; }
            set { offsetColumn = value; OnPropertyChanged(); }
        }
        private double offsetDeg;

        public double OffsetDeg
        {
            get { return offsetDeg; }
            set { offsetDeg = value; OnPropertyChanged(); }
        }

    }
    public class NccModelParamDisp : DispBase
    {
        public double Rec1Row1 { get; set; }
        public double Rec1Column1 { get; set; }
        public double Rec1Row2 { get; set; }
        public double Rec1Column2 { get; set; }
        public int numLevels;
        public int NumLevels
        {
            get { return numLevels; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    numLevels = value;
                }
            }
        }
        public double AngleStart { get; set; }
        public double AngleEnd { get; set; }
        private string fileName;

        public string FileName
        {
            get { return fileName; }
            set
            {
                if (fileName != value)
                {
                    fileName = value;
                    OnPropertyChanged();
                }
            }
        }

        private double minScore;
        public double MinScore
        {
            get { return minScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    minScore = value;
                }
            }
        }
    }
    public class PreProcessingParam
    {
        public bool IsUseEmphasize { get; set; }
        private int emphasizeMaskWidth;
        public int EmphasizeMaskWidth { 
            get { return emphasizeMaskWidth; } 
            set 
            {
                if (value >= 3 && value <= 201)
                {
                    emphasizeMaskWidth = value;
                }
            } 
        }
        private int emphasizeMaskHeight;
        public int EmphasizeMaskHeight {
            get { return emphasizeMaskHeight; }
            set
            {
                if (value >= 3 && value <= 201)
                {
                    emphasizeMaskHeight = value;
                }
            }
        }
        private double emphasizeFactor;
        public double EmphasizeFactor
        {
            get { return emphasizeFactor; }
            set
            {
                if (value >= 0 && value <= 20)
                {
                    emphasizeFactor = value;
                }
            }
        }
    }
    public class BlobCircleParam
    {
        public double Row { get; set; }
        public double Column { get; set; }
        public double Radius { get; set; }
        public int MinGray { get; set; }
        public int MaxGray { get; set; }
        public double OpeningRadius { get; set; }
        public double SelectAreaMin { get; set; }
        public double SelectAreaMax { get; set; }
        public double SelectRadiusMin { get; set; }
        public double SelectRadiusMax { get; set; }
    }
    public class BlobCircleParamDisp : DispBase
    {
        private double row;

        public double Row
        {
            get { return row; }
            set
            {
                if (row != value)
                {
                    row = value;
                    OnPropertyChanged();
                }
            }
        }
        private double column;

        public double Column
        {
            get { return column; }
            set
            {
                if (column != value)
                {
                    column = value;
                    OnPropertyChanged();
                }
            }
        }
        private double radius;

        public double Radius
        {
            get { return radius; }
            set
            {
                if (radius != value)
                {
                    if (value > 0)
                    {
                        radius = value;
                        OnPropertyChanged();
                    }
                }
            }
        }
        private int minGray;
        public int MinGray 
        {
            get { return minGray; }
            set 
            {
                if (value >= 0 && value <= 255)
                {
                    minGray = value;
                }
            }
        }
        private int maxGray;
        public int MaxGray 
        {
            get { return maxGray; }
            set
            {
                if (value >= 0 && value <= 255)
                {
                    maxGray = value;
                }
            }
        }
        public double OpeningRadius { get; set; }
        public double SelectAreaMin { get; set; }
        public double SelectAreaMax { get; set; }
        public double SelectRadiusMin { get; set; }
        public double SelectRadiusMax { get; set; }
    }
    public class TwoLineIntersectionParam
    {
        public bool IsImageCenter { get; set; }
        public double ST_Row { get; set; }//基准位置
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        private double niWidthMax;
        public double NiWidthMax
        {
            get { return niWidthMax; }
            set 
            {
                if (value > 0 && value <= 3999)
                {
                    niWidthMax = value;
                }
            }
        }
        private double niWidthMin;
        public double NiWidthMin
        {
            get { return niWidthMin; }
            set
            {
                if (value > 0 && value <= 3999)
                {
                    niWidthMin = value;
                }
            }
        }
        public double L1_StartRow { get; set; }
        public double L1_StartColumn { get; set; }
        public double L1_EndRow { get; set; }
        public double L1_EndColumn { get; set; }
        public double L1_MeasureLength1 { get; set; }
        public double L1_MeasureLength2 { get; set; }
        private int l1_MeasureThreshold;
        public int L1_MeasureThreshold 
        {
            get { return l1_MeasureThreshold; }
            set 
            {
                if (value >= 1 && value <= 255)
                {
                    l1_MeasureThreshold = value;
                }
            } 
        }
        private double l1_MeasureSigma;
        public double L1_MeasureSigma 
        {
            get { return l1_MeasureSigma; }
            set 
            {
                if (value >= 0.4 && value <= 10)
                {
                    l1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L1_MeasureSelect { get; set; }
        public MeasureTransitionEnum L1_MeasureTransition { get; set; }
        private int l1_NumMeasures;
        public int L1_NumMeasures 
        {
            get { return l1_NumMeasures; }
            set 
            {
                if (value > 0 && value <= 20)
                {
                    l1_NumMeasures = value;
                }
            }
        }
        private double l1_MinScore;
        public double L1_MinScore 
        {
            get { return l1_MinScore; }
            set 
            {
                if (value >= 0 && value <= 1)
                {
                    l1_MinScore = value;
                }
            } 
        }
        public double L2_StartRow { get; set; }
        public double L2_StartColumn { get; set; }
        public double L2_EndRow { get; set; }
        public double L2_EndColumn { get; set; }
        public double L2_MeasureLength1 { get; set; }
        public double L2_MeasureLength2 { get; set; }
        private int l2_MeasureThreshold;
        public int L2_MeasureThreshold
        {
            get { return l2_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l2_MeasureThreshold = value;
                }
            }
        }
        private double l2_MeasureSigma;
        public double L2_MeasureSigma
        {
            get { return l2_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l2_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L2_MeasureSelect { get; set; }
        public MeasureTransitionEnum L2_MeasureTransition { get; set; }
        private int l2_NumMeasures;
        public int L2_NumMeasures
        {
            get { return l2_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l2_NumMeasures = value;
                }
            }
        }
        private double l2_MinScore;
        public double L2_MinScore
        {
            get { return l2_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l2_MinScore = value;
                }
            }
        }
        public double L3_StartRow { get; set; }
        public double L3_StartColumn { get; set; }
        public double L3_EndRow { get; set; }
        public double L3_EndColumn { get; set; }
        public double L3_MeasureLength1 { get; set; }
        public double L3_MeasureLength2 { get; set; }
        private int l3_MeasureThreshold;
        public int L3_MeasureThreshold
        {
            get { return l3_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l3_MeasureThreshold = value;
                }
            }
        }
        private double l3_MeasureSigma;
        public double L3_MeasureSigma
        {
            get { return l3_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l3_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L3_MeasureSelect { get; set; }
        public MeasureTransitionEnum L3_MeasureTransition { get; set; }
        private int l3_NumMeasures;
        public int L3_NumMeasures
        {
            get { return l3_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l3_NumMeasures = value;
                }
            }
        }
        private double l3_MinScore;
        public double L3_MinScore
        {
            get { return l3_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l3_MinScore = value;
                }
            }
        }
    }
    public class TwoLineDistanceParam
    {
        public bool IsImageCenter { get; set; }
        public double ST_Row { get; set; }//基准位置
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        private double niWidthMax;
        public double NiWidthMax
        {
            get { return niWidthMax; }
            set
            {
                if (value > 0 && value <= 3999)
                {
                    niWidthMax = value;
                }
            }
        }
        private double niWidthMin;
        public double NiWidthMin
        {
            get { return niWidthMin; }
            set
            {
                if (value > 0 && value <= 3999)
                {
                    niWidthMin = value;
                }
            }
        }
        public double L1_StartRow { get; set; }
        public double L1_StartColumn { get; set; }
        public double L1_EndRow { get; set; }
        public double L1_EndColumn { get; set; }
        public double L1_MeasureLength1 { get; set; }
        public double L1_MeasureLength2 { get; set; }
        private int l1_MeasureThreshold;
        public int L1_MeasureThreshold
        {
            get { return l1_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l1_MeasureThreshold = value;
                }
            }
        }
        private double l1_MeasureSigma;
        public double L1_MeasureSigma
        {
            get { return l1_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L1_MeasureSelect { get; set; }
        public MeasureTransitionEnum L1_MeasureTransition { get; set; }
        private int l1_NumMeasures;
        public int L1_NumMeasures
        {
            get { return l1_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l1_NumMeasures = value;
                }
            }
        }
        private double l1_MinScore;
        public double L1_MinScore
        {
            get { return l1_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l1_MinScore = value;
                }
            }
        }
        public double L3_StartRow { get; set; }
        public double L3_StartColumn { get; set; }
        public double L3_EndRow { get; set; }
        public double L3_EndColumn { get; set; }
        public double L3_MeasureLength1 { get; set; }
        public double L3_MeasureLength2 { get; set; }
        private int l3_MeasureThreshold;
        public int L3_MeasureThreshold
        {
            get { return l3_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l3_MeasureThreshold = value;
                }
            }
        }
        private double l3_MeasureSigma;
        public double L3_MeasureSigma
        {
            get { return l3_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l3_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L3_MeasureSelect { get; set; }
        public MeasureTransitionEnum L3_MeasureTransition { get; set; }
        private int l3_NumMeasures;
        public int L3_NumMeasures
        {
            get { return l3_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l3_NumMeasures = value;
                }
            }
        }
        private double l3_MinScore;
        public double L3_MinScore
        {
            get { return l3_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l3_MinScore = value;
                }
            }
        }
    }
    public class BoundaryDeterminationParam
    {
        public bool IsImageCenter { get; set; }
        public double ST_Row { get; set; }//基准位置
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        public bool IsNecessary { get; set; }//是否需要
        private double boundarylengthMin;
        public double BoundarylengthMin
        {
            get { return boundarylengthMin; }
            set
            {
                if (value > 0 && value <= 3999)
                {
                    boundarylengthMin = value;
                }
            }
        }
        public double L1_StartRow { get; set; }
        public double L1_StartColumn { get; set; }
        public double L1_EndRow { get; set; }
        public double L1_EndColumn { get; set; }
        public double L1_MeasureLength1 { get; set; }
        public double L1_MeasureLength2 { get; set; }
        private int l1_MeasureThreshold;
        public int L1_MeasureThreshold
        {
            get { return l1_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l1_MeasureThreshold = value;
                }
            }
        }
        private double l1_MeasureSigma;
        public double L1_MeasureSigma
        {
            get { return l1_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L1_MeasureSelect { get; set; }
        public MeasureTransitionEnum L1_MeasureTransition { get; set; }
        private int l1_NumMeasures;
        public int L1_NumMeasures
        {
            get { return l1_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l1_NumMeasures = value;
                }
            }
        }
        private double l1_MinScore;
        public double L1_MinScore
        {
            get { return l1_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l1_MinScore = value;
                }
            }
        }
       
    }
    public class BlobRectangleParam
    {
        public bool IsCheckNi { get; set; }
        private int closingWidth;
        public int ClosingWidth 
        {
            get { return closingWidth; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    closingWidth = value;
                }
            }
        }
        public double SelectRecAreaMin { get; set; }
        public double SelectRecAreaMax { get; set; }
        public bool IsCheckLasered { get; set; }
        public double SelectLaserPadAreaMin { get; set; }
        public double SelectLaserPadAreaMax { get; set; }
        public bool IsImageCenter { get; set; }
        public double ST_Row { get; set; }
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        public double RecRow1 { get; set; }
        public double RecColumn1 { get; set; }
        public double RecRow2 { get; set; }
        public double RecColumn2 { get; set; }
    }
    public class BlobAreaParam
    {
        public int CheckMode { get; set; }//0:白色 1:黑色
        private double maxPercend;
        public double MaxPercend
        {
            get { return maxPercend; }
            set {
                if (value >= 0 &&value <= 1)
                {
                    maxPercend = value;
                }
            }
        }
        private double minPercend;
        public double MinPercend
        {
            get { return minPercend; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    minPercend = value;
                }
            }
        }
        private int threshold;
        public int Threshold
        {
            get { return threshold; }
            set
            {
                if (value >= 0 && value <= 255)
                {
                    threshold = value;
                }
            }
        }
        public bool IsImageCenter { get; set; }
        public double ST_Row { get; set; }
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        public double RecRow1 { get; set; }
        public double RecColumn1 { get; set; }
        public double RecRow2 { get; set; }
        public double RecColumn2 { get; set; }
    }
    public class OffsetPointParam : DispBase
    {
        private double original_Row;

        public double Original_Row
        {
            get { return original_Row; }
            set { original_Row = value; OnPropertyChanged(); }
        }

        private double original_Column;

        public double Original_Column
        {
            get { return original_Column; }
            set { original_Column = value; OnPropertyChanged(); }
        }

        private double original_Angle;
        /// <summary>
        /// 角度单位
        /// </summary>
        public double Original_Angle
        {
            get { return original_Angle; }
            set { original_Angle = value; OnPropertyChanged(); }
        }

        private double target_Row;

        public double Target_Row
        {
            get { return target_Row; }
            set { target_Row = value; OnPropertyChanged(); }
        }

        private double target_Column;

        public double Target_Column
        {
            get { return target_Column; }
            set { target_Column = value; OnPropertyChanged(); }
        }

        private double target_Angle;
        /// <summary>
        /// 角度单位
        /// </summary>
        public double Target_Angle
        {
            get { return target_Angle; }
            set { target_Angle = value; OnPropertyChanged(); }
        }

    }
    public class Decompose3Param
    {
        public string ColorKind { get; set; }
    }
    public class Decompose3ParamDisp : DispBase
    {
        private string colorKind;

        public string ColorKind
        {
            get { return colorKind; }
            set { colorKind = value; OnPropertyChanged(); }
        }

    }
    public class SingleLineAndPointParam
    {
        public bool IsImageCenter { get; set; }
        public bool IsEnhanceImage { get; set; }
        public double PointRow { get; set; }
        public double PointColumn { get; set; }
        public double ST_Row { get; set; }//基准位置
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        public double L1_StartRow { get; set; }
        public double L1_StartColumn { get; set; }
        public double L1_EndRow { get; set; }
        public double L1_EndColumn { get; set; }
        public double L1_MeasureLength1 { get; set; }
        public double L1_MeasureLength2 { get; set; }
        private int l1_MeasureThreshold;
        public int L1_MeasureThreshold
        {
            get { return l1_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l1_MeasureThreshold = value;
                }
            }
        }
        private double l1_MeasureSigma;
        public double L1_MeasureSigma
        {
            get { return l1_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L1_MeasureSelect { get; set; }
        public MeasureTransitionEnum L1_MeasureTransition { get; set; }
        private int l1_NumMeasures;
        public int L1_NumMeasures
        {
            get { return l1_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l1_NumMeasures = value;
                }
            }
        }
        private double l1_MinScore;
        public double L1_MinScore
        {
            get { return l1_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l1_MinScore = value;
                }
            }
        }
        private double niDegMin;
        public double NiDegMin
        {
            get { return niDegMin; }
            set
            {
                if (value >= -30 && value <= 30)
                {
                    niDegMin = value;
                }
            }
        }
        private double niDegMax;

        public double NiDegMax
        {
            get { return niDegMax; }
            set
            {
                if (value >= -30 && value <= 30)
                {
                    niDegMax = value;
                }
            }
        }
    }
    public class TwoLineAndPointParam
    {
        public bool IsImageCenter { get; set; }
        public bool IsEnhanceImage { get; set; }
        public double PointRow { get; set; }
        public double PointColumn { get; set; }
        public double ST_Row { get; set; }//基准位置
        public double ST_Column { get; set; }
        public double ST_Angle { get; set; }
        private double niWidthMax;
        public double NiWidthMax
        {
            get { return niWidthMax; }
            set
            {
                if (value > 0 && value <= 3999)
                {
                    niWidthMax = value;
                }
            }
        }
        private double niWidthMin;
        public double NiWidthMin
        {
            get { return niWidthMin; }
            set
            {
                if (value > 0 && value <= 3999)
                {
                    niWidthMin = value;
                }
            }
        }
        private double niDegMin;
        public double NiDegMin
        {
            get { return niDegMin; }
            set
            {
                if (value >= -30 && value <= 30)
                {
                    niDegMin = value;
                }
            }
        }
        private double niDegMax;

        public double NiDegMax
        {
            get { return niDegMax; }
            set
            {
                if (value >= -30 && value <= 30)
                {
                    niDegMax = value;
                }
            }
        }

        public double L1_StartRow { get; set; }
        public double L1_StartColumn { get; set; }
        public double L1_EndRow { get; set; }
        public double L1_EndColumn { get; set; }
        public double L1_MeasureLength1 { get; set; }
        public double L1_MeasureLength2 { get; set; }
        private int l1_MeasureThreshold;
        public int L1_MeasureThreshold
        {
            get { return l1_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l1_MeasureThreshold = value;
                }
            }
        }
        private double l1_MeasureSigma;
        public double L1_MeasureSigma
        {
            get { return l1_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l1_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L1_MeasureSelect { get; set; }
        public MeasureTransitionEnum L1_MeasureTransition { get; set; }
        private int l1_NumMeasures;
        public int L1_NumMeasures
        {
            get { return l1_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l1_NumMeasures = value;
                }
            }
        }
        private double l1_MinScore;
        public double L1_MinScore
        {
            get { return l1_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l1_MinScore = value;
                }
            }
        }
        public double L3_StartRow { get; set; }
        public double L3_StartColumn { get; set; }
        public double L3_EndRow { get; set; }
        public double L3_EndColumn { get; set; }
        public double L3_MeasureLength1 { get; set; }
        public double L3_MeasureLength2 { get; set; }
        private int l3_MeasureThreshold;
        public int L3_MeasureThreshold
        {
            get { return l3_MeasureThreshold; }
            set
            {
                if (value >= 1 && value <= 255)
                {
                    l3_MeasureThreshold = value;
                }
            }
        }
        private double l3_MeasureSigma;
        public double L3_MeasureSigma
        {
            get { return l3_MeasureSigma; }
            set
            {
                if (value >= 0.4 && value <= 10)
                {
                    l3_MeasureSigma = value;
                }
            }
        }
        public MeasureSelecteEnum L3_MeasureSelect { get; set; }
        public MeasureTransitionEnum L3_MeasureTransition { get; set; }
        private int l3_NumMeasures;
        public int L3_NumMeasures
        {
            get { return l3_NumMeasures; }
            set
            {
                if (value > 0 && value <= 20)
                {
                    l3_NumMeasures = value;
                }
            }
        }
        private double l3_MinScore;
        public double L3_MinScore
        {
            get { return l3_MinScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    l3_MinScore = value;
                }
            }
        }
    }
}
