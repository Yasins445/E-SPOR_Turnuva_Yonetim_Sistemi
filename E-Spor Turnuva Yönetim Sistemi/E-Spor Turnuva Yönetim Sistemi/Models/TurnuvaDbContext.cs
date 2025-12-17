using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace E_Spor_Turnuva_Yönetim_Sistemi.Models;

public partial class TurnuvaDbContext : DbContext
{

    public TurnuvaDbContext()
    {
    }

    public TurnuvaDbContext(DbContextOptions<TurnuvaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Maclar> Maclars { get; set; }

    public virtual DbSet<OyuncuGecmi> OyuncuGecmis { get; set; }

    public virtual DbSet<OyuncuPerforman> OyuncuPerformans { get; set; }

    public virtual DbSet<TakimTurnuvalar> TakimTurnuvalars { get; set; }

    public virtual DbSet<Takimlar> Takimlars { get; set; }

    public virtual DbSet<Turnuvalar> Turnuvalars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=TurnuvaDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Maclar>(entity =>
        {
            entity.HasKey(e => e.MacId).HasName("PK__Maclar__35483C7582853B67");

            entity.ToTable("Maclar", tb => tb.HasTrigger("trg_MacEklendi"));

            entity.Property(e => e.MacId).HasColumnName("MacID");
            entity.Property(e => e.KazananTakimId).HasColumnName("KazananTakimID");
            entity.Property(e => e.OynanmaTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Takim1Id).HasColumnName("Takim1ID");
            entity.Property(e => e.Takim2Id).HasColumnName("Takim2ID");
            entity.Property(e => e.TurnuvaId).HasColumnName("TurnuvaID");

            entity.HasOne(d => d.KazananTakim).WithMany(p => p.MaclarKazananTakims)
                .HasForeignKey(d => d.KazananTakimId)
                .HasConstraintName("FK__Maclar__KazananT__52593CB8");

            entity.HasOne(d => d.Takim1).WithMany(p => p.MaclarTakim1s)
                .HasForeignKey(d => d.Takim1Id)
                .HasConstraintName("FK__Maclar__Takim1ID__5070F446");

            entity.HasOne(d => d.Takim2).WithMany(p => p.MaclarTakim2s)
                .HasForeignKey(d => d.Takim2Id)
                .HasConstraintName("FK__Maclar__Takim2ID__5165187F");

            entity.HasOne(d => d.Turnuva).WithMany(p => p.Maclars)
                .HasForeignKey(d => d.TurnuvaId)
                .HasConstraintName("FK__Maclar__TurnuvaI__4F7CD00D");
        });

        modelBuilder.Entity<OyuncuGecmi>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.TakimId, e.BaslangicTarihi }).HasName("PK__OyuncuGe__58A4C8951A197DD7");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.TakimId).HasColumnName("TakimID");
            entity.Property(e => e.BaslangicTarihi).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Takim).WithMany(p => p.OyuncuGecmis)
                .HasForeignKey(d => d.TakimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OyuncuGec__Takim__571DF1D5");

            entity.HasOne(d => d.User).WithMany(p => p.OyuncuGecmis)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OyuncuGec__UserI__5629CD9C");
        });

        modelBuilder.Entity<OyuncuPerforman>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__OyuncuPe__1788CCACFD0B4C6B");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.KdOrani)
                .HasComputedColumnSql("(case when [ToplamDeath]=(0) then [ToplamKill] else CONVERT([float],[ToplamKill])/nullif([ToplamDeath],(0)) end)", false)
                .HasColumnName("KD_Orani");
            entity.Property(e => e.ToplamDeath).HasDefaultValue(0);
            entity.Property(e => e.ToplamKill).HasDefaultValue(0);
            entity.Property(e => e.ToplamMac).HasDefaultValue(0);

            entity.HasOne(d => d.User).WithOne(p => p.OyuncuPerforman)
                .HasForeignKey<OyuncuPerforman>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OyuncuPer__UserI__5AEE82B9");
        });

        modelBuilder.Entity<TakimTurnuvalar>(entity =>
        {
            entity.HasKey(e => new { e.TakimId, e.TurnuvaId }).HasName("PK__TakimTur__714B49D47C0F0DDB");

            entity.ToTable("TakimTurnuvalar");

            entity.Property(e => e.TakimId).HasColumnName("TakimID");
            entity.Property(e => e.TurnuvaId).HasColumnName("TurnuvaID");
            entity.Property(e => e.KatilmaTarihi).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Takim).WithMany(p => p.TakimTurnuvalars)
                .HasForeignKey(d => d.TakimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TakimTurn__Takim__4AB81AF0");

            entity.HasOne(d => d.Turnuva).WithMany(p => p.TakimTurnuvalars)
                .HasForeignKey(d => d.TurnuvaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TakimTurn__Turnu__4BAC3F29");
        });

        modelBuilder.Entity<Takimlar>(entity =>
        {
            entity.HasKey(e => e.TakimId).HasName("PK__Takimlar__8EE4A5DC39789B35");

            entity.ToTable("Takimlar");

            entity.Property(e => e.TakimId).HasColumnName("TakimID");
            entity.Property(e => e.KatildigiMacSayisi).HasDefaultValue(0);
            entity.Property(e => e.KazandigiMacSayisi).HasDefaultValue(0);
            entity.Property(e => e.KurulusTarihi).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TakimAdi).HasMaxLength(100);
            entity.Property(e => e.ToplamOdul)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");

            entity.HasMany(d => d.Users).WithMany(p => p.Takims)
                .UsingEntity<Dictionary<string, object>>(
                    "TakimOyuncular",
                    r => r.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__TakimOyun__UserI__4222D4EF"),
                    l => l.HasOne<Takimlar>().WithMany()
                        .HasForeignKey("TakimId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__TakimOyun__Takim__412EB0B6"),
                    j =>
                    {
                        j.HasKey("TakimId", "UserId").HasName("PK__TakimOyu__5F9C29167D35BB7D");
                        j.ToTable("TakimOyuncular");
                        j.IndexerProperty<int>("TakimId").HasColumnName("TakimID");
                        j.IndexerProperty<int>("UserId").HasColumnName("UserID");
                    });
        });

        modelBuilder.Entity<Turnuvalar>(entity =>
        {
            entity.HasKey(e => e.TurnuvaId).HasName("PK__Turnuval__FAFEC08E28231A7A");

            entity.ToTable("Turnuvalar", tb => tb.HasTrigger("trg_TurnuvaBitti"));

            entity.Property(e => e.TurnuvaId).HasColumnName("TurnuvaID");
            entity.Property(e => e.Aciklama).HasMaxLength(300);
            entity.Property(e => e.AdminId).HasColumnName("AdminID");
            entity.Property(e => e.AktifMi).HasDefaultValue(true);
            entity.Property(e => e.EslesmeTuru).HasMaxLength(50);
            entity.Property(e => e.KazananTakimId).HasColumnName("KazananTakimID");
            entity.Property(e => e.Odul)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TurnuvaAdi).HasMaxLength(100);

            entity.HasOne(d => d.Admin).WithMany(p => p.Turnuvalars)
                .HasForeignKey(d => d.AdminId)
                .HasConstraintName("FK__Turnuvala__Admin__47DBAE45");

            entity.HasOne(d => d.KazananTakim).WithMany(p => p.Turnuvalars)
                .HasForeignKey(d => d.KazananTakimId)
                .HasConstraintName("FK__Turnuvala__Kazan__5FB337D6");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC5E6A1928");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105344893EA36").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Rol).HasMaxLength(50);
            entity.Property(e => e.Sifre).HasMaxLength(100);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
