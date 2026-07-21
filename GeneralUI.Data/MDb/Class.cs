using GeneralMotionControlProject.Common.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace GeneralUI.Data.MDb
{
    public class Param
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }//参数名
        public string Type { get; set; }//参数类型  
        public string Value { get; set; }//参数内容
        public int Hand { get; set; }//参数手别
    }
    /*
     CREATE TABLE Params(
         Id INTEGER NOT NULL
                       CONSTRAINT PK_MParams PRIMARY KEY AUTOINCREMENT,
         Name TEXT    NOT NULL,
         Value TEXT    NOT NULL,
         Hand INTEGER NOT NULL
                       DEFAULT 0,
         Type TEXT    NOT NULL
                       DEFAULT ''
     )
    */
    public class VisionScript
    {
        public int Id { get; set; }
        public bool IsUse { get; set; }
        public int PointId { get; set; }//焊点Id
        public string ScriptFileName { get; set; }//选用视觉程序的名称
        public int PcsOrder { get; set; }//执行顺序
    }
    public class VisionPoint
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Hand { get; set; }//区分左右手
        public int PcsOrder { get; set; }//穴位
        public double Rec1Row1 { get; set; }//识别区域
        public double Rec1Column1 { get; set; }//识别区域
        public double Rec1Row2 { get; set; }//识别区域
        public double Rec1Column2 { get; set; }//识别区域
        public int ModelKind { get; set; }//第几种模板
        public int Track { get; set; }//
        public int ImageKind { get; set; }//0:单拍 1：飞拍
        public int CameraHand { get; set; }//左相机或右相机
        public int ImagePcsOrder { get; set; }//图片索引号
        public double ST_X { get; set; }//基准位置X
        public double ST_Y { get; set; }//基准位置Y
        public double ST_Angle { get; set; }//基准位置角度
        public string? ScriptFileName { get; set; }//脚本名称
        public double Target_X { get; set; }//图像上的焊接位置
        public double Target_Y { get; set; }
    }
    /*
CREATE TABLE "VisionPoints" (
	"Id"	INTEGER NOT NULL,
	"Name"	NUMERIC NOT NULL,
	"Hand"	INTEGER NOT NULL,
	"PcsOrder"	INTEGER NOT NULL,
	"Rec1Row1"	REAL NOT NULL,
	"Rec1Column1"	REAL NOT NULL,
	"Rec1Row2"	REAL NOT NULL,
	"Rec1Column2"	REAL NOT NULL,
	"ModelKind"	INTEGER NOT NULL,
	"ST_X"	REAL NOT NULL,
	"ST_Y"	REAL NOT NULL,
	"Track"	INTEGER NOT NULL,
	"ImagePcsOrder"	INTEGER NOT NULL,
	"ST_Angle"	REAL NOT NULL,
	"CameraHand"	INTEGER NOT NULL DEFAULT 0,
	"ImageKind"	INTEGER NOT NULL DEFAULT 0,
	"ScriptFileName"	TEXT DEFAULT '',
	"Target_X"	REAL NOT NULL DEFAULT 0,
	"Target_Y"	REAL NOT NULL DEFAULT 0,
	CONSTRAINT "PK_VisionPoints" PRIMARY KEY("Id" AUTOINCREMENT)
)
     */
    public class ComparisonSupplement
    {
        public int Id { get; set; }
        public int LazerDocumentIndex { get; set; }//方案1或其他
        public string FieldName { get; set; }//字段名称
        public string Aliases { get; set; }
        /// <summary>
        /// 上限
        /// </summary>
        public double UppLimit { get; set; }
        /// <summary>
        /// 下限
        /// </summary>
        public double LowLimit { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string Dataunit { get; set; }
    }
}
