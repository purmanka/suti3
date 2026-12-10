using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SutiForms.Models;

public partial class ReceptContext : DbContext
{
    public ReceptContext()
    {
    }

    public ReceptContext(DbContextOptions<ReceptContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Fogasok> Fogasok { get; set; }

    public virtual DbSet<MennyisegiEgysegek> MennyisegiEgysegek { get; set; }

    public virtual DbSet<Nyersanyagok> Nyersanyagok { get; set; }

    public virtual DbSet<Receptek> Receptek { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=bit.uni-corvinus.hu;Initial Catalog=Etkeztetes;User ID=hallgato;Password=Password123;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fogasok>(entity =>
        {
            entity.HasKey(e => e.FogasId);

            entity.ToTable("Fogasok", "dbo");

            entity.Property(e => e.FogasId).HasColumnName("FogasID");
            entity.Property(e => e.FogasNev).HasMaxLength(50);
            entity.Property(e => e.Kep).HasColumnType("image");
        });

        modelBuilder.Entity<MennyisegiEgysegek>(entity =>
        {
            entity.HasKey(e => e.MennyisegiEgysegId);

            entity.ToTable("MennyisegiEgysegek", "dbo");

            entity.Property(e => e.MennyisegiEgysegId)
                .ValueGeneratedNever()
                .HasColumnName("MennyisegiEgysegID");
            entity.Property(e => e.EgysegNev).HasMaxLength(50);
        });

        modelBuilder.Entity<Nyersanyagok>(entity =>
        {
            entity.HasKey(e => e.NyersanyagId);

            entity.ToTable("Nyersanyagok", "dbo");

            entity.Property(e => e.NyersanyagId).HasColumnName("NyersanyagID");
            entity.Property(e => e.Egysegar).HasColumnType("money");
            entity.Property(e => e.MennyisegiEgysegId).HasColumnName("MennyisegiEgysegID");
            entity.Property(e => e.NyersanyagNev).HasMaxLength(50);

            entity.HasOne(d => d.MennyisegiEgyseg).WithMany(p => p.Nyersanyagok)
                .HasForeignKey(d => d.MennyisegiEgysegId)
                .HasConstraintName("FK_Nyersanyagok_MennyisegiEgysegek");
        });

        modelBuilder.Entity<Receptek>(entity =>
        {
            entity.HasKey(e => e.ReceptId);

            entity.ToTable("Receptek", "dbo");

            entity.Property(e => e.ReceptId).HasColumnName("ReceptID");
            entity.Property(e => e.FogasId).HasColumnName("FogasID");
            entity.Property(e => e.Mennyiseg4fo).HasColumnName("Mennyiseg_4fo");
            entity.Property(e => e.NyersanyagId).HasColumnName("NyersanyagID");

            entity.HasOne(d => d.Fogas).WithMany(p => p.Receptek)
                .HasForeignKey(d => d.FogasId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Receptek_Fogasok");

            entity.HasOne(d => d.Nyersanyag).WithMany(p => p.Receptek)
                .HasForeignKey(d => d.NyersanyagId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Receptek_Nyersanyagok");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
