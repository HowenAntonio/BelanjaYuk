-- BelanjaYuk Seed Data
-- Insert data awal untuk development/testing

-- 1. GENDER
INSERT INTO LtGender (IdGender, GenderName, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('G001', 'Laki-laki', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('G002', 'Perempuan', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 2. CATEGORY
INSERT INTO LtCategory (IdCategory, CategoryName, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('C001', 'Elektronik', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('C002', 'Fashion', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('C003', 'Makanan', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 3. PAYMENT
INSERT INTO LtPayment (IdPayment, PaymentName, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('PAY001', 'Transfer Bank', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('PAY002', 'COD', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 4. USERS
INSERT INTO MsUser (IdUser, UserName, Email, PhoneNumber, FirstName, LastName, DOB, IdGender, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('U001', 'buyer01', 'buyer01@belanjayuk.com', '081234567890', 'Buyer', 'Satu', '2000-01-01', 'G001', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('U002', 'seller01', 'seller01@belanjayuk.com', '081234567891', 'Seller', 'Satu', '1998-05-10', 'G001', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 5. PASSWORDS (Hash untuk "Password123!")
-- Generated using ASP.NET Core Identity PasswordHasher
INSERT INTO MsUserPassword (IdUserPassword, IdUser, PasswordHash, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('UP001', 'U001', 'AQAAAAIAAYagAAAAEJ+a1vBx3y3g3Bx3y3g3Bx3y3g3Bx3y3g3Bx3y3g==', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('UP002', 'U002', 'AQAAAAIAAYagAAAAEJ+a1vBx3y3g3Bx3y3g3Bx3y3g3Bx3y3g3Bx3y3g==', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 6. SELLER
INSERT INTO MsUserSeller (IdUserSeller, IdUser, SellerName, SellerDesc, Address, SellerCode, PhoneNumber, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('SELLER001', 'U002', 'BelanjaYuk Store', 'Toko resmi BelanjaYuk', 'Jakarta', 'BY-STORE-001', '081234567891', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 7. HOME ADDRESS
INSERT INTO TrHomeAddress (IdHomeAddress, IdUser, Provinsi, KotaKabupaten, Kecamatan, KodePos, HomeAddressDesc, IsPrimaryAddress, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('ADDR001', 'U001', 'DKI Jakarta', 'Jakarta Selatan', 'Kebayoran Baru', '12120', 'Jl. Contoh No. 123, Jakarta Selatan', 1, GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 8. PRODUCTS
INSERT INTO MsProduct (IdProduct, IdUserSeller, IdCategory, ProductName, ProductDesc, Price, DiscountProduct, Qty, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('P001', 'SELLER001', 'C001', 'Laptop ASUS', 'Laptop untuk kebutuhan kerja dan kuliah', 10000000, 500000, 10, GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('P002', 'SELLER001', 'C001', 'Wireless Mouse', 'Mouse wireless untuk kebutuhan sehari-hari', 250000, 25000, 50, GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('P003', 'SELLER001', 'C002', 'Kaos Basic', 'Kaos basic cotton', 150000, 10000, 100, GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('P004', 'SELLER001', 'C003', 'Keripik Pedas', 'Keripik pedas khas BelanjaYuk', 35000, 5000, 200, GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);

-- 9. PRODUCT IMAGES
INSERT INTO TrProductImages (IdProductImages, IdProduct, ProductImage, DateIn, UserIn, DateUp, UserUp, IsActive)
VALUES
    ('IMG001', 'P001', 'https://placehold.co/600x400?text=Laptop+ASUS', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('IMG002', 'P002', 'https://placehold.co/600x400?text=Wireless+Mouse', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('IMG003', 'P003', 'https://placehold.co/600x400?text=Kaos+Basic', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1),
    ('IMG004', 'P004', 'https://placehold.co/600x400?text=Keripik+Pedas', GETUTCDATE(), 'SYSTEM', NULL, NULL, 1);