using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Domain.Model;

namespace video.Infrastructure.Data
{
    public class ApplicationDBContext:DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
            
        }
        public DbSet<VideoStore> VideoStores { get; set; }
        public DbSet<SpriteFilesStore> SpriteFilesStores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<SpriteFilesStore>(e =>
            {
                e.HasOne(x => x.Video)
                .WithMany(x => x.SpriteFilesStores)
                .HasForeignKey(x => x.VideoId)
                .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
