using BelanjaYuk.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        const string systemUser = "SYSTEM";
        var now = DateTime.UtcNow;


        // 1. GENDER
        if (!await context.LtGenders.AnyAsync())
        {
            context.LtGenders.AddRange(
                new LtGender
                {
                    IdGender = "G001",
                    GenderName = "Laki-laki",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new LtGender
                {
                    IdGender = "G002",
                    GenderName = "Perempuan",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 2. CATEGORY
        if (!await context.LtCategories.AnyAsync())
        {
            context.LtCategories.AddRange(
                new LtCategory
                {
                    IdCategory = "C001",
                    CategoryName = "Elektronik",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new LtCategory
                {
                    IdCategory = "C002",
                    CategoryName = "Fashion",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new LtCategory
                {
                    IdCategory = "C003",
                    CategoryName = "Makanan",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 3. PAYMENT
        if (!await context.LtPayments.AnyAsync())
        {
            context.LtPayments.AddRange(
                new LtPayment
                {
                    IdPayment = "PAY001",
                    PaymentName = "Transfer Bank",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new LtPayment
                {
                    IdPayment = "PAY002",
                    PaymentName = "COD",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 4. USERS
        if (!await context.MsUsers.AnyAsync())
        {
            context.MsUsers.AddRange(
                new MsUser
                {
                    IdUser = "U001",
                    UserName = "buyer01",
                    Email = "buyer01@belanjayuk.com",
                    PhoneNumber = "081234567890",
                    FirstName = "Buyer",
                    LastName = "Satu",
                    DOB = new DateTime(2000, 1, 1),
                    IdGender = "G001",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new MsUser
                {
                    IdUser = "U002",
                    UserName = "seller01",
                    Email = "seller01@belanjayuk.com",
                    PhoneNumber = "081234567891",
                    FirstName = "Seller",
                    LastName = "Satu",
                    DOB = new DateTime(1998, 5, 10),
                    IdGender = "G001",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 5. PASSWORD
        if (!await context.MsUserPasswords.AnyAsync())
        {
            var passwordHasher = new PasswordHasher<MsUser>();

            var buyer = await context.MsUsers
                .FirstAsync(x => x.IdUser == "U001");

            var seller = await context.MsUsers
                .FirstAsync(x => x.IdUser == "U002");

            context.MsUserPasswords.AddRange(
                new MsUserPassword
                {
                    IdUserPassword = "UP001",
                    IdUser = buyer.IdUser,
                    PasswordHash = passwordHasher.HashPassword(
                        buyer,
                        "Password123!"
                    ),
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new MsUserPassword
                {
                    IdUserPassword = "UP002",
                    IdUser = seller.IdUser,
                    PasswordHash = passwordHasher.HashPassword(
                        seller,
                        "Password123!"
                    ),
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 6. SELLER
        if (!await context.MsUserSellers.AnyAsync())
        {
            context.MsUserSellers.Add(
                new MsUserSeller
                {
                    IdUserSeller = "SELLER001",
                    IdUser = "U002",
                    SellerName = "BelanjaYuk Store",
                    SellerDesc = "Toko resmi BelanjaYuk",
                    Address = "Jakarta",
                    SellerCode = "BY-STORE-001",
                    PhoneNumber = "081234567891",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 7. HOME ADDRESS
        if (!await context.TrHomeAddresses.AnyAsync())
        {
            context.TrHomeAddresses.Add(
                new TrHomeAddress
                {
                    IdHomeAddress = "ADDR001",
                    IdUser = "U001",
                    Provinsi = "DKI Jakarta",
                    KotaKabupaten = "Jakarta Selatan",
                    Kecamatan = "Kebayoran Baru",
                    KodePos = "12120",
                    HomeAddressDesc =
                        "Jl. Contoh No. 123, Jakarta Selatan",
                    IsPrimaryAddress = true,
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 8. PRODUCTS
        if (!await context.MsProducts.AnyAsync())
        {
            context.MsProducts.AddRange(
                new MsProduct
                {
                    IdProduct = "P001",
                    IdUserSeller = "SELLER001",
                    IdCategory = "C001",
                    ProductName = "Laptop ASUS",
                    ProductDesc = "Laptop untuk kebutuhan kerja dan kuliah",
                    Price = 10000000m,
                    DiscountProduct = 500000m,
                    Qty = 10,
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new MsProduct
                {
                    IdProduct = "P002",
                    IdUserSeller = "SELLER001",
                    IdCategory = "C001",
                    ProductName = "Wireless Mouse",
                    ProductDesc = "Mouse wireless untuk kebutuhan sehari-hari",
                    Price = 250000m,
                    DiscountProduct = 25000m,
                    Qty = 50,
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new MsProduct
                {
                    IdProduct = "P003",
                    IdUserSeller = "SELLER001",
                    IdCategory = "C002",
                    ProductName = "Kaos Basic",
                    ProductDesc = "Kaos basic cotton",
                    Price = 150000m,
                    DiscountProduct = 10000m,
                    Qty = 100,
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new MsProduct
                {
                    IdProduct = "P004",
                    IdUserSeller = "SELLER001",
                    IdCategory = "C003",
                    ProductName = "Keripik Pedas",
                    ProductDesc = "Keripik pedas khas BelanjaYuk",
                    Price = 35000m,
                    DiscountProduct = 5000m,
                    Qty = 200,
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }


        // 9. PRODUCT IMAGES
        if (!await context.TrProductImages.AnyAsync())
        {
            context.TrProductImages.AddRange(
                new TrProductImages
                {
                    IdProductImages = "IMG001",
                    IdProduct = "P001",
                    ProductImage =
                        "https://placehold.co/600x400?text=Laptop+ASUS",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new TrProductImages
                {
                    IdProductImages = "IMG002",
                    IdProduct = "P002",
                    ProductImage =
                        "https://placehold.co/600x400?text=Wireless+Mouse",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new TrProductImages
                {
                    IdProductImages = "IMG003",
                    IdProduct = "P003",
                    ProductImage =
                        "https://placehold.co/600x400?text=Kaos+Basic",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                },

                new TrProductImages
                {
                    IdProductImages = "IMG004",
                    IdProduct = "P004",
                    ProductImage =
                        "https://placehold.co/600x400?text=Keripik+Pedas",
                    DateIn = now,
                    UserIn = systemUser,
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }
    }
}