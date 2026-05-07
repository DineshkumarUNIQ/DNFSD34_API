using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DNFSD34_API.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Information> Information { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=ITSDK\\SQLEXPRESS;initial catalog=DB_First;integrated security=true;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Information>(entity =>
        {
            entity.HasKey(e => e.ApplicationNumber).HasName("Pk_info");

            entity.HasIndex(e => e.ApplicantEmail, "uk_email").IsUnique();

            entity.HasIndex(e => e.ApplicantMobile, "uk_mobile").IsUnique();

            entity.Property(e => e.ApplicationNumber).HasColumnName("Application_Number");
            entity.Property(e => e.ApplicantDob).HasColumnName("Applicant_DOB");
            entity.Property(e => e.ApplicantEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Applicant_Email");
            entity.Property(e => e.ApplicantGender)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Applicant_gender");
            entity.Property(e => e.ApplicantMobile).HasColumnName("Applicant_Mobile");
            entity.Property(e => e.ApplicantName)
                .IsUnicode(false)
                .HasColumnName("Applicant_Name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
