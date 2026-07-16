using GeneralMotionControlProject.Common.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralUI.Data.MainDb
{
    public class MainDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={System.IO.Path.Join(System.AppDomain.CurrentDomain.BaseDirectory, "MainData.db")}");
        }
        public DbSet<MaintainanceManage> MaintainanceManages { get; set; }
        public DbSet<MaintainanceRecord> MaintainanceRecords { get; set; }
        public DbSet<GlobalParams> GlobalParams { get; set; }
        public DbSet<UserInfo> UserInfo { get; set; }
        
    }
}
