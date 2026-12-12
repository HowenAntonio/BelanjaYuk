using BelanjaYuk.Entities;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<LtGender> LtGenders => Set<LtGender>();

    public DbSet<MsUser> MsUsers => Set<MsUser>();

    public DbSet<MsUserPassword> MsUserPasswords => Set<MsUserPassword>();

    public DbSet<TrHomeAddress> TrHomeAddresses => Set<TrHomeAddress>();

    public DbSet<MsUserSeller> MsUserSellers => Set<MsUserSeller>();

    public DbSet<LtCategory> LtCategories => Set<LtCategory>();

    public DbSet<MsProduct> MsProducts => Set<MsProduct>();

    public DbSet<TrProductImages> TrProductImages => Set<TrProductImages>();

    public DbSet<TrBuyerCart> TrBuyerCarts => Set<TrBuyerCart>();

    public DbSet<LtPayment> LtPayments => Set<LtPayment>();

    public DbSet<TrBuyerTransaction> TrBuyerTransactions => Set<TrBuyerTransaction>();

    public DbSet<TrBuyerTransactionDetail> TrBuyerTransactionDetails => Set<TrBuyerTransactionDetail>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        // LtGender
        modelBuilder.Entity<LtGender>(entity =>
        {
            entity.ToTable("LtGender");

            entity.HasKey(x => x.IdGender);

            entity.Property(x => x.IdGender)
                .HasMaxLength(36)
                .IsUnicode()
                .IsRequired();

            entity.Property(x => x.GenderName)
                .HasMaxLength(50)
                .IsRequired();
        });


        // MsUser
        modelBuilder.Entity<MsUser>(entity =>
        {
            entity.ToTable("MsUser");

            entity.HasKey(x => x.IdUser);

            entity.Property(x => x.IdUser)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.UserName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.LastName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.IdGender)
                .HasMaxLength(36)
                .IsRequired();


            // LtGender 1 -> * MsUser

            entity.HasOne(x => x.Gender)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.IdGender)
                .OnDelete(DeleteBehavior.Restrict);
        });


        // MsUserPassword
        modelBuilder.Entity<MsUserPassword>(entity =>
        {
            entity.ToTable("MsUserPassword");

            entity.HasKey(x => x.IdUserPassword);

            entity.Property(x => x.IdUserPassword)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdUser)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.PasswordHash)
                .HasMaxLength(200)
                .IsRequired();


            // User 1 <-> 1 Password
            entity.HasOne(x => x.User)
                .WithOne(x => x.Password)
                .HasForeignKey<MsUserPassword>(
                    x => x.IdUser)
                .OnDelete(DeleteBehavior.Cascade);
        });


        // TrHomeAddress
        modelBuilder.Entity<TrHomeAddress>(entity =>
        {
            entity.ToTable("TrHomeAddress");

            entity.HasKey(x => x.IdHomeAddress);

            entity.Property(x => x.IdHomeAddress)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdUser)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.Provinsi)
                .HasMaxLength(100);

            entity.Property(x => x.KotaKabupaten)
                .HasMaxLength(100);

            entity.Property(x => x.Kecamatan)
                .HasMaxLength(100);

            entity.Property(x => x.KodePos)
                .HasMaxLength(20);

            entity.Property(x => x.HomeAddressDesc)
                .HasMaxLength(2000);

            entity.HasOne(x => x.User)
                .WithMany(x => x.HomeAddresses)
                .HasForeignKey(x => x.IdUser)
                .OnDelete(DeleteBehavior.Cascade);
        });


        // MsUserSeller
        modelBuilder.Entity<MsUserSeller>(entity =>
        {
            entity.ToTable("MsUserSeller");

            entity.HasKey(x => x.IdUserSeller);

            entity.Property(x => x.IdUserSeller)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdUser)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.SellerName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.SellerDesc)
                .HasMaxLength(1000);

            entity.Property(x => x.Address)
                .HasMaxLength(500);

            entity.Property(x => x.SellerCode)
                .HasMaxLength(100);

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(50);


            entity.HasOne(x => x.User)
                .WithMany(x => x.Sellers)
                .HasForeignKey(x => x.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
        });


        // LtCategory
        modelBuilder.Entity<LtCategory>(entity =>
        {
            entity.ToTable("LtCategory");

            entity.HasKey(x => x.IdCategory);

            entity.Property(x => x.IdCategory)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.CategoryName)
                .HasMaxLength(100)
                .IsRequired();
        });


        // MsProduct
        modelBuilder.Entity<MsProduct>(entity =>
        {
            entity.ToTable("MsProduct");

            entity.HasKey(x => x.IdProduct);

            entity.Property(x => x.IdProduct)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdUserSeller)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdCategory)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.ProductName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.ProductDesc)
                .HasMaxLength(2000);

            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.Property(x => x.DiscountProduct)
                .HasPrecision(18, 2);


            // Seller 1 -> * Product

            entity.HasOne(x => x.Seller)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.IdUserSeller)
                .OnDelete(DeleteBehavior.Restrict);


            // Category 1 -> * Product

            entity.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.IdCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });


        // TrProductImages
        modelBuilder.Entity<TrProductImages>(entity =>
        {
            entity.ToTable("TrProductImages");

            entity.HasKey(x => x.IdProductImages);

            entity.Property(x => x.IdProductImages)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdProduct)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.ProductImage)
                .HasColumnType("nvarchar(max)");

            entity.HasOne(x => x.Product)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.IdProduct)
                .OnDelete(DeleteBehavior.Cascade);
        });


        // TrBuyerCart
        modelBuilder.Entity<TrBuyerCart>(entity =>
        {
            entity.ToTable("TrBuyerCart");

            entity.HasKey(x => x.IdBuyerCart);

            entity.Property(x => x.IdBuyerCart)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdProduct)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdUser)
                .HasMaxLength(36)
                .IsRequired();


            // User 1 -> * Cart

            entity.HasOne(x => x.User)
                .WithMany(x => x.BuyerCarts)
                .HasForeignKey(x => x.IdUser)
                .OnDelete(DeleteBehavior.Cascade);


            // Product 1 -> * Cart

            entity.HasOne(x => x.Product)
                .WithMany(x => x.BuyerCarts)
                .HasForeignKey(x => x.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);


            // Prevent duplicate product in one user's cart

            entity.HasIndex(x =>
                new
                {
                    x.IdUser,
                    x.IdProduct
                })
                .IsUnique();
        });


        // LtPayment
        modelBuilder.Entity<LtPayment>(entity =>
        {
            entity.ToTable("LtPayment");

            entity.HasKey(x => x.IdPayment);

            entity.Property(x => x.IdPayment)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.PaymentName)
                .HasMaxLength(100)
                .IsRequired();
        });


        // TrBuyerTransaction
        modelBuilder.Entity<TrBuyerTransaction>(entity =>
        {
            entity.ToTable("TrBuyerTransaction");

            entity.HasKey(x => x.IdBuyerTransaction);

            entity.Property(x => x.IdBuyerTransaction)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdUser)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.IdPayment)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x => x.FinalPrice)
                .HasPrecision(18, 2);

            entity.Property(x => x.RatingComment)
                .HasMaxLength(1000);


            // User 1 -> * Transaction

            entity.HasOne(x => x.User)
                .WithMany(x => x.Transactions)
                .HasForeignKey(x => x.IdUser)
                .OnDelete(DeleteBehavior.Restrict);


            // Payment 1 -> * Transaction

            entity.HasOne(x => x.Payment)
                .WithMany(x => x.Transactions)
                .HasForeignKey(x => x.IdPayment)
                .OnDelete(DeleteBehavior.Restrict);
        });


        // TrBuyerTransactionDetail
        modelBuilder.Entity<TrBuyerTransactionDetail>(entity =>
        {
            entity.ToTable("TrBuyerTransactionDetail");

            entity.HasKey(x =>
                x.IdBuyerTransactionDetail);

            entity.Property(x =>
                x.IdBuyerTransactionDetail)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x =>
                x.IdBuyerTransaction)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x =>
                x.IdProduct)
                .HasMaxLength(36)
                .IsRequired();

            entity.Property(x =>
                x.PriceProduct)
                .HasPrecision(18, 2);

            entity.Property(x =>
                x.DiscountProduct)
                .HasPrecision(18, 2);

            entity.Property(x =>
                x.RatingComment)
                .HasMaxLength(1000);


            // Transaction 1 -> * Detail

            entity.HasOne(x => x.Transaction)
                .WithMany(x => x.Details)
                .HasForeignKey(x => x.IdBuyerTransaction)
                .OnDelete(DeleteBehavior.Cascade);


            // Product 1 -> * Detail

            entity.HasOne(x => x.Product)
                .WithMany(x => x.TransactionDetails)
                .HasForeignKey(x => x.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}