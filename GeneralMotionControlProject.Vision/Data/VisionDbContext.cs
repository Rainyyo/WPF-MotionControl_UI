using GeneralMotionControlProject.Common;
using Microsoft.EntityFrameworkCore;

namespace GeneralMotionControlProject.Vision.Data
{
    public class VisionDbContext : DbContext
    {
        public DbSet<VisionProgram> VisionPrograms { get; set; }
        public DbSet<VisionProject> VisionProjects { get; set; }
        public VisionDbContext(DbContextOptions<VisionDbContext> options)
       : base(options)
        {
            //这个构造必须要有，它执行DbContext的注入
        }
    }
}
