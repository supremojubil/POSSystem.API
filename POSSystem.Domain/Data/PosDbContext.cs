using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using POSSystem.Domain.Entities;

namespace POSSystem.Domain.Data;

public partial class PosDbContext : DbContext
{
    public PosDbContext(DbContextOptions<PosDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tblcustomer> Tblcustomer { get; set; }

    public virtual DbSet<Tblcustomerledger> Tblcustomerledger { get; set; }

    public virtual DbSet<Tblcustomerpayment> Tblcustomerpayment { get; set; }

    public virtual DbSet<Tblcustomerpaymentdetail> Tblcustomerpaymentdetail { get; set; }

    public virtual DbSet<Tblitemledger> Tblitemledger { get; set; }

    public virtual DbSet<Tblproductcategory> Tblproductcategory { get; set; }

    public virtual DbSet<Tblproductlist> Tblproductlist { get; set; }

    public virtual DbSet<Tblreceive> Tblreceive { get; set; }

    public virtual DbSet<Tblreceiveitemdetail> Tblreceiveitemdetail { get; set; }

    public virtual DbSet<Tblsale> Tblsale { get; set; }

    public virtual DbSet<Tblsaledetail> Tblsaledetail { get; set; }

    public virtual DbSet<Tblsupplierledger> Tblsupplierledger { get; set; }

    public virtual DbSet<Tblsupplierlist> Tblsupplierlist { get; set; }

    public virtual DbSet<Tblsupplierpayment> Tblsupplierpayment { get; set; }

    public virtual DbSet<Tblsupplierpaymentdetail> Tblsupplierpaymentdetail { get; set; }

    public virtual DbSet<Tblsystemsetting> Tblsystemsetting { get; set; }

    public virtual DbSet<Tblunitofmeasure> Tblunitofmeasure { get; set; }

    public virtual DbSet<Tbluser> Tbluser { get; set; }

    public virtual DbSet<Tblwarehouseitemdetail> Tblwarehouseitemdetail { get; set; }

    public virtual DbSet<Tblwarehouselist> Tblwarehouselist { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_520_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Tblcustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerCode).HasName("PRIMARY");

            entity
                .ToTable("tblcustomer")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.CancelRemarks).HasMaxLength(255);
            entity.Property(e => e.CancelledBy).HasMaxLength(50);
            entity.Property(e => e.ContactNo).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.CustomerAddress).HasMaxLength(255);
            entity.Property(e => e.CustomerName).HasMaxLength(255);
            entity.Property(e => e.DateCancelled).HasColumnType("datetime");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.EmailAddress).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblcustomerledger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblcustomerledger")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.TransNo, "tblcustomerledger_TransNo");

            entity.Property(e => e.Balance).HasPrecision(10, 2);
            entity.Property(e => e.Credit).HasPrecision(10, 2);
            entity.Property(e => e.CustomerName).HasMaxLength(255);
            entity.Property(e => e.DateReference).HasColumnType("datetime");
            entity.Property(e => e.Debit).HasPrecision(10, 2);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.TransType).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblcustomerpayment>(entity =>
        {
            entity.HasKey(e => e.TransNo).HasName("PRIMARY");

            entity
                .ToTable("tblcustomerpayment")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.CustomerCode, "tblcustomerpayment_CustomerCode");

            entity.HasIndex(e => e.TransNo, "tblcustomerpayment_TransNo");

            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.CancelRemarks).HasMaxLength(255);
            entity.Property(e => e.CancelledBy).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.CustomerName).HasMaxLength(255);
            entity.Property(e => e.DateCancelled).HasColumnType("datetime");
            entity.Property(e => e.DateReference).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.InvDate).HasColumnType("datetime");
            entity.Property(e => e.InvNo).HasMaxLength(50);
            entity.Property(e => e.PayAmount).HasPrecision(10, 2);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblcustomerpaymentdetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblcustomerpaymentdetail")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.InvTransNo, "tblcustomerpaymentdetails_InvTransNo");

            entity.HasIndex(e => e.TransNo, "tblcustomerpaymentdetails_TransNo");

            entity.Property(e => e.InvTransNo).HasMaxLength(50);
            entity.Property(e => e.PayAmount).HasPrecision(10, 2);
            entity.Property(e => e.TransNo).HasMaxLength(50);

            entity.HasOne(d => d.TransNoNavigation).WithMany(p => p.Tblcustomerpaymentdetail)
                .HasForeignKey(d => d.TransNo)
                .HasConstraintName("tblcustomerpaymentdetails_TransNo");
        });

        modelBuilder.Entity<Tblitemledger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblitemledger")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.TransNo, "tblitemledger_TransNo");

            entity.HasIndex(e => e.WarehouseCode, "tblitemledger_WarehouseCode");

            entity.Property(e => e.AveCost).HasPrecision(10, 2);
            entity.Property(e => e.BalanceQty).HasPrecision(10, 2);
            entity.Property(e => e.DateReference).HasColumnType("datetime");
            entity.Property(e => e.QtyIn).HasPrecision(10, 2);
            entity.Property(e => e.QtyOut).HasPrecision(10, 2);
            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.TransType).HasMaxLength(50);
            entity.Property(e => e.UnitCost).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Tblproductcategory>(entity =>
        {
            entity.HasKey(e => e.ProductCategory).HasName("PRIMARY");

            entity
                .ToTable("tblproductcategory")
                .UseCollation("utf8mb4_0900_ai_ci");
        });

        modelBuilder.Entity<Tblproductlist>(entity =>
        {
            entity.HasKey(e => e.ProductCode).HasName("PRIMARY");

            entity
                .ToTable("tblproductlist")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.AveCost).HasPrecision(10, 2);
            entity.Property(e => e.CancelRemarks).HasMaxLength(255);
            entity.Property(e => e.CancelledBy).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.DateCancelled).HasColumnType("datetime");
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.ProductCategory).HasMaxLength(255);
            entity.Property(e => e.RetailPrice).HasPrecision(10, 2);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblreceive>(entity =>
        {
            entity.HasKey(e => e.TransNo).HasName("PRIMARY");

            entity
                .ToTable("tblreceive")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.SupplierCode, "tblreceive_SupplierCode");

            entity.HasIndex(e => e.TransNo, "tblreceive_TransNo");

            entity.HasIndex(e => e.WarehouseCode, "tblreceive_WarehouseCode");

            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.CancelRemarks).HasMaxLength(255);
            entity.Property(e => e.Cancelledby).HasMaxLength(50);
            entity.Property(e => e.Createdby).HasMaxLength(50);
            entity.Property(e => e.DateCancelled).HasColumnType("datetime");
            entity.Property(e => e.DateReference).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.DiscAmount).HasPrecision(10, 2);
            entity.Property(e => e.GrossTotal).HasPrecision(10, 2);
            entity.Property(e => e.InvDate).HasColumnType("datetime");
            entity.Property(e => e.InvNo).HasMaxLength(50);
            entity.Property(e => e.NetTotal).HasPrecision(10, 2);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.SupplierName).HasMaxLength(255);
            entity.Property(e => e.TransType).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblreceiveitemdetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblreceiveitemdetail")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.ProductCode, "tblreceiveitemdetails_ProductCode");

            entity.HasIndex(e => e.TransNo, "tblreceiveitemdetails_TransNo_idx");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.DiscAmount).HasPrecision(10, 2);
            entity.Property(e => e.Qty).HasPrecision(10, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(10, 2);
            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.UnitCost).HasPrecision(10, 2);
            entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);

            entity.HasOne(d => d.TransNoNavigation).WithMany(p => p.Tblreceiveitemdetail)
                .HasForeignKey(d => d.TransNo)
                .HasConstraintName("tblreceiveitemdetails_TransNo");
        });

        modelBuilder.Entity<Tblsale>(entity =>
        {
            entity.HasKey(e => e.TransNo).HasName("PRIMARY");

            entity
                .ToTable("tblsale")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.CustomerCode, "tblsales_CustomerCode");

            entity.HasIndex(e => e.TransNo, "tblsales_TransNo");

            entity.HasIndex(e => e.WarehouseCode, "tblsales_WarehouseCode");

            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.CancelRemarks).HasMaxLength(255);
            entity.Property(e => e.CancelledBy).HasMaxLength(255);
            entity.Property(e => e.CreatedBy).HasMaxLength(255);
            entity.Property(e => e.CustomerName).HasMaxLength(255);
            entity.Property(e => e.DateCancelled).HasColumnType("datetime");
            entity.Property(e => e.DateReference).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.DiscAmount).HasPrecision(10, 2);
            entity.Property(e => e.GrossTotal).HasPrecision(10, 2);
            entity.Property(e => e.InvDate).HasColumnType("datetime");
            entity.Property(e => e.InvNo).HasMaxLength(50);
            entity.Property(e => e.NetTotal).HasPrecision(10, 2);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedBy).HasMaxLength(255);
        });

        modelBuilder.Entity<Tblsaledetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblsaledetail")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.ProductCode, "tblsaledetail_ProductCode");

            entity.HasIndex(e => e.TransNo, "tblsaledetail_TransNo");

            entity.Property(e => e.AveCost).HasPrecision(10, 2);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.DiscAmount).HasPrecision(10, 2);
            entity.Property(e => e.Qty).HasPrecision(10, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(10, 2);
            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasPrecision(10, 2);

            entity.HasOne(d => d.TransNoNavigation).WithMany(p => p.Tblsaledetail)
                .HasForeignKey(d => d.TransNo)
                .HasConstraintName("tblsaledetails_TransNo");
        });

        modelBuilder.Entity<Tblsupplierledger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblsupplierledger")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.SupplierCode, "tblsupplierledger_SupplierCode");

            entity.HasIndex(e => e.TransNo, "tblsupplierledger_TransNo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Balance).HasPrecision(10, 2);
            entity.Property(e => e.Credit).HasPrecision(10, 2);
            entity.Property(e => e.Datereference).HasColumnType("datetime");
            entity.Property(e => e.Debit).HasPrecision(10, 2);
            entity.Property(e => e.SupplierName).HasMaxLength(255);
            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.TransType).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblsupplierlist>(entity =>
        {
            entity.HasKey(e => e.SupplierCode).HasName("PRIMARY");

            entity
                .ToTable("tblsupplierlist")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.CancelRemarks).HasMaxLength(255);
            entity.Property(e => e.CancelledBy).HasMaxLength(50);
            entity.Property(e => e.ContactNo).HasMaxLength(50);
            entity.Property(e => e.ContactPerson).HasMaxLength(255);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.DateCancelled).HasColumnType("datetime");
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.EmailAddress).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.SupplierName).HasMaxLength(255);
            entity.Property(e => e.Tin)
                .HasMaxLength(50)
                .HasColumnName("TIN");
            entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblsupplierpayment>(entity =>
        {
            entity.HasKey(e => e.TransNo).HasName("PRIMARY");

            entity
                .ToTable("tblsupplierpayment")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.SupplierCode, "tblsupplierpayment_SupplierCode");

            entity.HasIndex(e => e.TransNo, "tblsupplierpayment_TransNo");

            entity.Property(e => e.TransNo).HasMaxLength(50);
            entity.Property(e => e.CancelRemarks).HasMaxLength(255);
            entity.Property(e => e.CancelledBy).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.DateCancelled).HasColumnType("datetime");
            entity.Property(e => e.DateReference).HasColumnType("datetime");
            entity.Property(e => e.DateUpdated).HasColumnType("datetime");
            entity.Property(e => e.InvDate).HasColumnType("datetime");
            entity.Property(e => e.InvNo).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.SupplierName).HasMaxLength(255);
            entity.Property(e => e.UpdatedBy).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblsupplierpaymentdetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblsupplierpaymentdetail")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => e.InvTransNo, "tblsupplierpaymentdetails_InvTransNo");

            entity.HasIndex(e => e.TransNo, "tblsupplierpaymentdetails_TransNo_idx");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.InvTransNo).HasMaxLength(50);
            entity.Property(e => e.PayAmount).HasPrecision(10, 2);
            entity.Property(e => e.TransNo).HasMaxLength(50);

            entity.HasOne(d => d.TransNoNavigation).WithMany(p => p.Tblsupplierpaymentdetail)
                .HasForeignKey(d => d.TransNo)
                .HasConstraintName("tblsupplierpaymentdetails_TransNo");
        });

        modelBuilder.Entity<Tblsystemsetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblsystemsetting")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.CompanyAddress).HasMaxLength(255);
            entity.Property(e => e.CompanyName).HasMaxLength(255);
            entity.Property(e => e.ContactNo).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.ReceiptFooter).HasMaxLength(255);
            entity.Property(e => e.Tin)
                .HasMaxLength(50)
                .HasColumnName("TIN");
            entity.Property(e => e.Vatrate)
                .HasPrecision(5, 2)
                .HasColumnName("VATRate");
            entity.Property(e => e.Vattype)
                .HasMaxLength(45)
                .HasColumnName("VATType");
        });

        modelBuilder.Entity<Tblunitofmeasure>(entity =>
        {
            entity.HasKey(e => e.UnitOfMeasure).HasName("PRIMARY");

            entity
                .ToTable("tblunitofmeasure")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);
        });

        modelBuilder.Entity<Tbluser>(entity =>
        {
            entity.HasKey(e => e.Username).HasName("PRIMARY");

            entity
                .ToTable("tbluser")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.Username).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UserLevel).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblwarehouseitemdetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tblwarehouseitemdetail")
                .UseCollation("utf8mb4_0900_ai_ci");

            entity.HasIndex(e => new { e.WarehouseCode, e.ProductCode }, "UK_tblwarehouseitemdetail").IsUnique();

            entity.Property(e => e.AveCost).HasPrecision(10, 2);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.RetailPrice).HasPrecision(10, 2);
            entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);
        });

        modelBuilder.Entity<Tblwarehouselist>(entity =>
        {
            entity.HasKey(e => e.WarehouseCode).HasName("PRIMARY");

            entity
                .ToTable("tblwarehouselist")
                .UseCollation("utf8mb4_0900_ai_ci");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
