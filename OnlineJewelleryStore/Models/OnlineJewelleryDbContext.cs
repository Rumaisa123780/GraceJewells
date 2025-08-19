using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OnlineJewelleryStore.Models;

public partial class OnlineJewelleryDbContext : DbContext
{
    public OnlineJewelleryDbContext()
    {
    }

    public OnlineJewelleryDbContext(DbContextOptions<OnlineJewelleryDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminLoginMst> AdminLoginMsts { get; set; }

    public virtual DbSet<BrandMst> BrandMsts { get; set; }

    public virtual DbSet<CartMst> CartMsts { get; set; }

    public virtual DbSet<CatMst> CatMsts { get; set; }

    public virtual DbSet<CertifyMst> CertifyMsts { get; set; }

    public virtual DbSet<DiamondMst> DiamondMsts { get; set; }

    public virtual DbSet<GoldMst> GoldMsts { get; set; }

    public virtual DbSet<Inquiry> Inquiries { get; set; }

    public virtual DbSet<ItemMst> ItemMsts { get; set; }

    public virtual DbSet<OrderDetailsMst> OrderDetailsMsts { get; set; }

    public virtual DbSet<OrderMst> OrderMsts { get; set; }

    public virtual DbSet<ProdMst> ProdMsts { get; set; }

    public virtual DbSet<StoneMst> StoneMsts { get; set; }

    public virtual DbSet<UserRegMst> UserRegMsts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=OnlineJewelleryDB;User Id=sa;Password=server1234;TrustServerCertificate=True;Encrypt=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminLoginMst>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__AdminLog__B9BE370FE711D1E4");

            entity.ToTable("AdminLoginMst");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ProfileImage)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("profileImage");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("userName");
        });

        modelBuilder.Entity<BrandMst>(entity =>
        {
            entity.HasKey(e => e.BrandId).HasName("PK__BrandMst__AAB3216F65B0665C");

            entity.ToTable("BrandMst");

            entity.Property(e => e.BrandId).HasColumnName("Brand_ID");
            entity.Property(e => e.BrandType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Brand_Type");
        });

        modelBuilder.Entity<CartMst>(entity =>
        {
            entity.HasKey(e => e.CartId).HasName("PK__CartMst__51BCD7971A67AB57");

            entity.ToTable("CartMst");

            entity.Property(e => e.CartId).HasColumnName("CartID");
            entity.Property(e => e.DateAdded)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ProductType).HasMaxLength(50);
            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.StyleCode).HasColumnName("Style_Code");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.StyleCodeNavigation).WithMany(p => p.CartMsts)
                .HasForeignKey(d => d.StyleCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CartMst__Style_C__25518C17");

            entity.HasOne(d => d.User).WithMany(p => p.CartMsts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CartMst__UserID__245D67DE");
        });

        modelBuilder.Entity<CatMst>(entity =>
        {
            entity.HasKey(e => e.CatId).HasName("PK__CatMst__26E3512053790AB7");

            entity.ToTable("CatMst");

            entity.Property(e => e.CatId).HasColumnName("Cat_ID");
            entity.Property(e => e.CatName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cat_Name");
        });

        modelBuilder.Entity<CertifyMst>(entity =>
        {
            entity.HasKey(e => e.CertifyId).HasName("PK__CertifyM__30330B5AD8F59DEC");

            entity.ToTable("CertifyMst");

            entity.Property(e => e.CertifyId).HasColumnName("Certify_ID");
            entity.Property(e => e.CertifyType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Certify_Type");
        });

        modelBuilder.Entity<DiamondMst>(entity =>
        {
            entity.HasKey(e => e.DimId).HasName("PK__DiamondM__FE2B051E99692CC2");

            entity.ToTable("DiamondMst");

            entity.Property(e => e.DimId).HasColumnName("Dim_ID");
            entity.Property(e => e.DimAmt)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Dim_Amt");
            entity.Property(e => e.DimCrt)
                .HasMaxLength(50)
                .HasColumnName("Dim_Crt");
            entity.Property(e => e.DimDescription)
                .HasMaxLength(500)
                .HasColumnName("Dim_Description");
            entity.Property(e => e.DimImg).HasMaxLength(255);
            entity.Property(e => e.DimName)
                .HasMaxLength(100)
                .HasColumnName("Dim_Name");
            entity.Property(e => e.DimQlty).HasMaxLength(50);
            entity.Property(e => e.DimSize)
                .HasMaxLength(50)
                .HasColumnName("Dim_Size");
            entity.Property(e => e.DimSubType).HasMaxLength(50);
            entity.Property(e => e.DimType).HasMaxLength(50);
            entity.Property(e => e.DimWeight)
                .HasMaxLength(50)
                .HasColumnName("Dim_Weight");
            entity.Property(e => e.StyleCode).HasColumnName("Style_Code");

            entity.HasOne(d => d.StyleCodeNavigation).WithMany(p => p.DiamondMsts)
                .HasForeignKey(d => d.StyleCode)
                .HasConstraintName("FK__DiamondMs__Style__7C4F7684");
        });

        modelBuilder.Entity<GoldMst>(entity =>
        {
            entity.HasKey(e => e.GoldId).HasName("PK__GoldMst__09990C3336D06EC9");

            entity.ToTable("GoldMst");

            entity.Property(e => e.GoldId).HasColumnName("Gold_ID");
            entity.Property(e => e.GoldAmt)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Gold_Amt");
            entity.Property(e => e.GoldCarat)
                .HasMaxLength(20)
                .HasColumnName("Gold_Carat");
            entity.Property(e => e.GoldDescription)
                .HasMaxLength(500)
                .HasColumnName("Gold_Description");
            entity.Property(e => e.GoldImg).HasMaxLength(255);
            entity.Property(e => e.GoldName)
                .HasMaxLength(100)
                .HasColumnName("Gold_Name");
            entity.Property(e => e.GoldPurity)
                .HasMaxLength(50)
                .HasColumnName("Gold_Purity");
            entity.Property(e => e.GoldWeight)
                .HasMaxLength(50)
                .HasColumnName("Gold_Weight");
            entity.Property(e => e.StyleCode).HasColumnName("Style_Code");

            entity.HasOne(d => d.StyleCodeNavigation).WithMany(p => p.GoldMsts)
                .HasForeignKey(d => d.StyleCode)
                .HasConstraintName("FK__GoldMst__Style_C__7F2BE32F");
        });

        modelBuilder.Entity<Inquiry>(entity =>
        {
            entity.HasKey(e => e.InquiryId).HasName("PK__Inquiry__05E6E7EFF1650223");

            entity.ToTable("Inquiry");

            entity.Property(e => e.InquiryId).HasColumnName("InquiryID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Subject).HasMaxLength(200);
            entity.Property(e => e.UserId).HasColumnName("User_ID");

            entity.HasOne(d => d.User).WithMany(p => p.Inquiries)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Inquiry__User_ID__3D2915A8");
        });

        modelBuilder.Entity<ItemMst>(entity =>
        {
            entity.HasKey(e => e.StyleCode).HasName("PK__ItemMst__31491CAF03D02CC1");

            entity.ToTable("ItemMst");

            entity.Property(e => e.StyleCode).HasColumnName("Style_Code");
            entity.Property(e => e.BrandId).HasColumnName("Brand_ID");
            entity.Property(e => e.CatId).HasColumnName("Cat_ID");
            entity.Property(e => e.CertifyId).HasColumnName("Certify_ID");
            entity.Property(e => e.ProdId).HasColumnName("Prod_ID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Brand).WithMany(p => p.ItemMsts)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK__ItemMst__Brand_I__76969D2E");

            entity.HasOne(d => d.Cat).WithMany(p => p.ItemMsts)
                .HasForeignKey(d => d.CatId)
                .HasConstraintName("FK__ItemMst__Cat_ID__778AC167");

            entity.HasOne(d => d.Certify).WithMany(p => p.ItemMsts)
                .HasForeignKey(d => d.CertifyId)
                .HasConstraintName("FK__ItemMst__Certify__787EE5A0");

            entity.HasOne(d => d.Prod).WithMany(p => p.ItemMsts)
                .HasForeignKey(d => d.ProdId)
                .HasConstraintName("FK__ItemMst__Prod_ID__797309D9");
        });

        modelBuilder.Entity<OrderDetailsMst>(entity =>
        {
            entity.HasKey(e => e.OrderDetailId).HasName("PK__OrderDet__53D880E069E2F380");

            entity.ToTable("OrderDetailsMst");

            entity.Property(e => e.OrderDetailId).HasColumnName("OrderDetail_ID");
            entity.Property(e => e.OrderId).HasColumnName("Order_ID");
            entity.Property(e => e.ProductType).HasMaxLength(50);
            entity.Property(e => e.StyleCode).HasColumnName("Style_Code");
            entity.Property(e => e.SubTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Sub_Total");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Unit_Price");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetailsMsts)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderDeta__Order__2BFE89A6");

            entity.HasOne(d => d.StyleCodeNavigation).WithMany(p => p.OrderDetailsMsts)
                .HasForeignKey(d => d.StyleCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderDeta__Style__2CF2ADDF");
        });

        modelBuilder.Entity<OrderMst>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__OrderMst__F1E4639B27A3F9CE");

            entity.ToTable("OrderMst");

            entity.Property(e => e.OrderId).HasColumnName("Order_ID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Order_Date");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Amount");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.OrderMsts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__OrderMst__UserID__29221CFB");
        });

        modelBuilder.Entity<ProdMst>(entity =>
        {
            entity.HasKey(e => e.ProdId).HasName("PK__ProdMst__C55BDFF3CC5C007F");

            entity.ToTable("ProdMst");

            entity.Property(e => e.ProdId).HasColumnName("Prod_ID");
            entity.Property(e => e.ProdType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Prod_Type");
        });

        modelBuilder.Entity<StoneMst>(entity =>
        {
            entity.HasKey(e => e.StoneId).HasName("PK__StoneMst__A86C8690C0072475");

            entity.ToTable("StoneMst");

            entity.Property(e => e.StoneId).HasColumnName("Stone_ID");
            entity.Property(e => e.StoneAmt)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Stone_Amt");
            entity.Property(e => e.StoneColor)
                .HasMaxLength(50)
                .HasColumnName("Stone_Color");
            entity.Property(e => e.StoneDescription)
                .HasMaxLength(500)
                .HasColumnName("Stone_Description");
            entity.Property(e => e.StoneImg)
                .HasMaxLength(255)
                .HasColumnName("Stone_Img");
            entity.Property(e => e.StoneName)
                .HasMaxLength(100)
                .HasColumnName("Stone_Name");
            entity.Property(e => e.StoneQuality)
                .HasMaxLength(50)
                .HasColumnName("Stone_Quality");
            entity.Property(e => e.StoneSize)
                .HasMaxLength(50)
                .HasColumnName("Stone_Size");
            entity.Property(e => e.StoneWeight)
                .HasMaxLength(50)
                .HasColumnName("Stone_Weight");
            entity.Property(e => e.StyleCode).HasColumnName("Style_Code");

            entity.HasOne(d => d.StyleCodeNavigation).WithMany(p => p.StoneMsts)
                .HasForeignKey(d => d.StyleCode)
                .HasConstraintName("FK__StoneMst__Style___02084FDA");
        });

        modelBuilder.Entity<UserRegMst>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__UserRegM__1788CCAC677D5277");

            entity.ToTable("UserRegMst");

            entity.HasIndex(e => e.Email, "UQ__UserRegM__A9D10534EDF76700").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Fname).HasMaxLength(50);
            entity.Property(e => e.Lname).HasMaxLength(50);
            entity.Property(e => e.MobileNo).HasMaxLength(15);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.ProfileImage).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.State).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
