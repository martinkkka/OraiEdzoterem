using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem.Models;

public partial class GymdbContext : DbContext
{
    public GymdbContext()
    {
    }

    public GymdbContext(DbContextOptions<GymdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("lessons");

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Trainer).HasMaxLength(50);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("members");

            entity.Property(e => e.City).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasMany(d => d.Lessons).WithMany(p => p.Members)
                .UsingEntity<Dictionary<string, object>>(
                    "Memberlesson",
                    r => r.HasOne<Lesson>().WithMany()
                        .HasForeignKey("LessonId")
                        .HasConstraintName("fk_lesson"),
                    l => l.HasOne<Member>().WithMany()
                        .HasForeignKey("MemberId")
                        .HasConstraintName("fk_member"),
                    j =>
                    {
                        j.HasKey("MemberId", "LessonId").HasName("PRIMARY");
                        j.ToTable("memberlesson");
                        j.HasIndex(new[] { "LessonId" }, "fk_lesson");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
