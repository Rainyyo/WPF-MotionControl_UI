using GeneralMotionControlProject.Common;
using GeneralMotionControlProject.Common.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Data.MDb
{
    public class MDbContext : DbContext
    {
        private readonly IPropertisSettingsProvider propertisSettingsProvider;
        public MDbContext(IPropertisSettingsProvider _propertisSettingsProvider)
        {
            propertisSettingsProvider = _propertisSettingsProvider;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           var _path= Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, propertisSettingsProvider.GetPartnumSettingValue(), propertisSettingsProvider.GetBoardIndexSettingValue().ToString(), "point.db");
            //optionsBuilder.UseSqlite($"Data Source={System.IO.Path.Join(System.AppDomain.CurrentDomain.BaseDirectory, propertisSettingsProvider.GetPartnumSettingValue(), propertisSettingsProvider.GetBoardIndexSettingValue().ToString(), "point.db")}");
            optionsBuilder.UseSqlite($"Data Source={_path}");
        }
        public DbSet<Param> Params { get; set; }
        public DbSet<XYZPoint> XYZPoints { get; set; }
        public DbSet<VisionScript> VisionScripts { get; set; }
        public DbSet<BarcodePoint> BarcodePoints { get; set; }
        public DbSet<FlyGrabPoint> FlyGrabPoints { get; set; }
        public DbSet<VisionPoint> VisionPoints { get; set; }
        public DbSet<VisionProgram> VisionPrograms { get; set; }
        public DbSet<VisionProject> VisionProjects { get; set; }
        /*
          CREATE TABLE "VisionScripts" (
	"Id"	INTEGER NOT NULL,
	"PointId"	INTEGER NOT NULL,
	"ScriptFileName"	TEXT NOT NULL,
	"PcsOrder"	INTEGER NOT NULL, IsUse INTEGER NOT NULL DEFAULT 0,
	CONSTRAINT "PK_VisionScripts" PRIMARY KEY("Id" AUTOINCREMENT)
)
         */
        public DbSet<ComparisonSupplement> ComparisonSupplements { get; set; }
    }
}
