using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MMDocumentTracking.Models;

public partial class MmDocumentTrackingContext : DbContext
{
    public MmDocumentTrackingContext()
    {
    }

    public MmDocumentTrackingContext(DbContextOptions<MmDocumentTrackingContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<Ministry> Ministries { get; set; }

    public virtual DbSet<Person> People { get; set; }

   

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=IT92696;Database=mmDocumentTracking;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.Property(e => e.Classification)
                .HasMaxLength(20)
                .HasDefaultValue("وارد");
            entity.Property(e => e.DocumentTopic).HasDefaultValue("");
        });

        modelBuilder.Entity<Ministry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ministri__3214EC0764D7C215");

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__People__3214EC07D954646F");

            entity.Property(e => e.FullName).HasMaxLength(255);

            entity.HasOne(d => d.Ministry).WithMany(p => p.People)
                .HasForeignKey(d => d.MinistryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__People__Ministry__5EBF139D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
