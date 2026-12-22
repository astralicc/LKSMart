using System;
using System.Collections.Generic;
using LKSMart.Models;
using Microsoft.EntityFrameworkCore;

namespace LKSMart.Data;

public partial class LKSMartDBContext : DbContext
{
    public LKSMartDBContext()
    {
    }

    public LKSMartDBContext(DbContextOptions<LKSMartDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblBarang> TblBarangs { get; set; }

    public virtual DbSet<TblLog> TblLogs { get; set; }

    public virtual DbSet<TblPelanggan> TblPelanggans { get; set; }

    public virtual DbSet<TblTransaksi> TblTransaksis { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=LKSMartDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblBarang>(entity =>
        {
            entity.HasKey(e => e.IdBarang).HasName("PK__tbl_bara__13792DC6685784F3");

            entity.ToTable("tbl_barang");

            entity.Property(e => e.IdBarang).HasColumnName("id_barang");
            entity.Property(e => e.ExpiredDate).HasColumnName("expired_date");
            entity.Property(e => e.HargaSatuan).HasColumnName("harga_satuan");
            entity.Property(e => e.JumlahBarang).HasColumnName("jumlah_barang");
            entity.Property(e => e.KodeBarang)
                .HasMaxLength(50)
                .HasColumnName("kode_barang");
            entity.Property(e => e.NamaBarang)
                .HasMaxLength(50)
                .HasColumnName("nama_barang");
            entity.Property(e => e.Satuan)
                .HasMaxLength(50)
                .HasColumnName("satuan");
        });

        modelBuilder.Entity<TblLog>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("PK__tbl_log__6CC851FE2A41BC1E");

            entity.ToTable("tbl_log");

            entity.Property(e => e.IdLog).HasColumnName("id_log");
            entity.Property(e => e.Aktivitas)
                .HasMaxLength(50)
                .HasColumnName("aktivitas");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Waktu)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("waktu");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.TblLogs)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_log_user");
        });

        modelBuilder.Entity<TblPelanggan>(entity =>
        {
            entity.HasKey(e => e.IdPelanggan).HasName("PK__tbl_pela__992956B9BD6436AD");

            entity.ToTable("tbl_pelanggan");

            entity.Property(e => e.IdPelanggan).HasColumnName("id_pelanggan");
            entity.Property(e => e.Nama)
                .HasMaxLength(50)
                .HasColumnName("nama");
            entity.Property(e => e.Telepon)
                .HasMaxLength(50)
                .HasColumnName("telepon");
        });

        modelBuilder.Entity<TblTransaksi>(entity =>
        {
            entity.HasKey(e => e.IdTransaksi).HasName("PK__tbl_tran__205B81D0752FB796");

            entity.ToTable("tbl_transaksi");

            entity.Property(e => e.IdTransaksi).HasColumnName("id_transaksi");
            entity.Property(e => e.IdBarang).HasColumnName("id_barang");
            entity.Property(e => e.IdPelanggan).HasColumnName("Id_pelanggan");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.NamaKasir)
                .HasMaxLength(50)
                .HasColumnName("Nama_kasir");
            entity.Property(e => e.NoTransaksi)
                .HasMaxLength(50)
                .HasColumnName("no_transaksi");
            entity.Property(e => e.TglTransaksi).HasColumnName("tgl_transaksi");
            entity.Property(e => e.TotalBayar).HasColumnName("total_bayar");

            entity.HasOne(d => d.IdBarangNavigation).WithMany(p => p.TblTransaksis)
                .HasForeignKey(d => d.IdBarang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transaksi_barang");

            entity.HasOne(d => d.IdPelangganNavigation).WithMany(p => p.TblTransaksis)
                .HasForeignKey(d => d.IdPelanggan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transaksi_pelanggan");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.TblTransaksis)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transaksi_user");
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PK__tbl_user__D2D14637EFCEC95E");

            entity.ToTable("tbl_user");

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Alamat)
                .HasMaxLength(150)
                .HasColumnName("alamat");
            entity.Property(e => e.Nama)
                .HasMaxLength(50)
                .HasColumnName("nama");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password");
            entity.Property(e => e.Telepon)
                .HasMaxLength(50)
                .HasColumnName("telepon");
            entity.Property(e => e.TipeUser)
                .HasMaxLength(50)
                .HasColumnName("tipe_user");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
