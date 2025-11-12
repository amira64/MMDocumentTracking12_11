using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using MMDocumentTracking.Models;

namespace MMDocumentTracking.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets مثل:
        
        public DbSet<Document> Documents { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<DocumentMinistry> DocumentMinistries { get; set; }
        public DbSet<Ministry> Ministries { get; set; }
        public DbSet<Comments> Comments { get; set; }
        public DbSet<Classification> Classification { get; set; }

        public DbSet<ImportanceClassification> ImportanceClassification { get; set; } // <-- ADD THIS
        public DbSet<Instractions> Instractions { get; set; }
       
        public DbSet<Direction> Directions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Comments>()
       .HasOne(c => c.Document)
       .WithMany(d => d.Comments)
       .HasForeignKey(c => c.DocumentId)
       .OnDelete(DeleteBehavior.Restrict);

            // Document -> DocumentMinistries
            modelBuilder.Entity<DocumentMinistry>()
                .HasOne(dm => dm.Document)
                .WithMany(d => d.DocumentMinistries)
                .HasForeignKey(dm => dm.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // DocumentMinistry -> Comments
            modelBuilder.Entity<Comments>()
                .HasOne(c => c.DocumentMinistry)
                .WithMany(dm => dm.Comments)
                .HasForeignKey(c => c.DocumentMinistryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>().ToTable("Users");
        }


    }


}
