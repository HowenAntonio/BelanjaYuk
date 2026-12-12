-- BelanjaYuk Database Schema
-- Generated from EF Core Migration

CREATE TABLE LtGender (
    IdGender NVARCHAR(36) NOT NULL PRIMARY KEY,
    GenderName NVARCHAR(50) NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL
);

CREATE TABLE LtCategory (
    IdCategory NVARCHAR(36) NOT NULL PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL
);

CREATE TABLE LtPayment (
    IdPayment NVARCHAR(36) NOT NULL PRIMARY KEY,
    PaymentName NVARCHAR(100) NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL
);

CREATE TABLE MsUser (
    IdUser NVARCHAR(36) NOT NULL PRIMARY KEY,
    UserName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(50) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(200) NOT NULL,
    DOB DATETIME2 NULL,
    IdGender NVARCHAR(36) NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_MsUser_LtGender_IdGender FOREIGN KEY (IdGender)
        REFERENCES LtGender (IdGender) ON DELETE NO ACTION
);

CREATE TABLE MsUserPassword (
    IdUserPassword NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdUser NVARCHAR(36) NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_MsUserPassword_MsUser_IdUser FOREIGN KEY (IdUser)
        REFERENCES MsUser (IdUser) ON DELETE CASCADE,
    CONSTRAINT UQ_MsUserPassword_IdUser UNIQUE (IdUser)
);

CREATE TABLE MsUserSeller (
    IdUserSeller NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdUser NVARCHAR(36) NOT NULL,
    SellerName NVARCHAR(100) NOT NULL,
    SellerDesc NVARCHAR(1000) NOT NULL,
    Address NVARCHAR(500) NOT NULL,
    SellerCode NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(50) NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_MsUserSeller_MsUser_IdUser FOREIGN KEY (IdUser)
        REFERENCES MsUser (IdUser) ON DELETE NO ACTION
);

CREATE TABLE TrHomeAddress (
    IdHomeAddress NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdUser NVARCHAR(36) NOT NULL,
    Provinsi NVARCHAR(100) NOT NULL,
    KotaKabupaten NVARCHAR(100) NOT NULL,
    Kecamatan NVARCHAR(100) NOT NULL,
    KodePos NVARCHAR(20) NOT NULL,
    HomeAddressDesc NVARCHAR(2000) NOT NULL,
    IsPrimaryAddress BIT NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_TrHomeAddress_MsUser_IdUser FOREIGN KEY (IdUser)
        REFERENCES MsUser (IdUser) ON DELETE CASCADE
);

CREATE TABLE MsProduct (
    IdProduct NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdUserSeller NVARCHAR(36) NOT NULL,
    IdCategory NVARCHAR(36) NOT NULL,
    ProductName NVARCHAR(200) NOT NULL,
    ProductDesc NVARCHAR(2000) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    DiscountProduct DECIMAL(18,2) NOT NULL,
    Qty INT NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_MsProduct_MsUserSeller_IdUserSeller FOREIGN KEY (IdUserSeller)
        REFERENCES MsUserSeller (IdUserSeller) ON DELETE NO ACTION,
    CONSTRAINT FK_MsProduct_LtCategory_IdCategory FOREIGN KEY (IdCategory)
        REFERENCES LtCategory (IdCategory) ON DELETE NO ACTION
);

CREATE TABLE TrProductImages (
    IdProductImages NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdProduct NVARCHAR(36) NOT NULL,
    ProductImage NVARCHAR(MAX) NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_TrProductImages_MsProduct_IdProduct FOREIGN KEY (IdProduct)
        REFERENCES MsProduct (IdProduct) ON DELETE CASCADE
);

CREATE TABLE TrBuyerTransaction (
    IdBuyerTransaction NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdUser NVARCHAR(36) NOT NULL,
    IdPayment NVARCHAR(36) NOT NULL,
    FinalPrice DECIMAL(18,2) NOT NULL,
    Rating INT NULL,
    RatingComment NVARCHAR(1000) NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_TrBuyerTransaction_MsUser_IdUser FOREIGN KEY (IdUser)
        REFERENCES MsUser (IdUser) ON DELETE NO ACTION,
    CONSTRAINT FK_TrBuyerTransaction_LtPayment_IdPayment FOREIGN KEY (IdPayment)
        REFERENCES LtPayment (IdPayment) ON DELETE NO ACTION
);

CREATE TABLE TrBuyerCart (
    IdBuyerCart NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdProduct NVARCHAR(36) NOT NULL,
    IdUser NVARCHAR(36) NOT NULL,
    Qty INT NOT NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_TrBuyerCart_MsProduct_IdProduct FOREIGN KEY (IdProduct)
        REFERENCES MsProduct (IdProduct) ON DELETE NO ACTION,
    CONSTRAINT FK_TrBuyerCart_MsUser_IdUser FOREIGN KEY (IdUser)
        REFERENCES MsUser (IdUser) ON DELETE CASCADE,
    CONSTRAINT UQ_TrBuyerCart_IdUser_IdProduct UNIQUE (IdUser, IdProduct)
);

CREATE TABLE TrBuyerTransactionDetail (
    IdBuyerTransactionDetail NVARCHAR(36) NOT NULL PRIMARY KEY,
    IdBuyerTransaction NVARCHAR(36) NOT NULL,
    IdProduct NVARCHAR(36) NOT NULL,
    Qty INT NOT NULL,
    PriceProduct DECIMAL(18,2) NOT NULL,
    DiscountProduct DECIMAL(18,2) NOT NULL,
    Rating INT NULL,
    RatingComment NVARCHAR(1000) NULL,
    DateIn DATETIME2 NOT NULL,
    UserIn NVARCHAR(MAX) NOT NULL,
    DateUp DATETIME2 NULL,
    UserUp NVARCHAR(MAX) NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_TrBuyerTransactionDetail_TrBuyerTransaction_IdBuyerTransaction FOREIGN KEY (IdBuyerTransaction)
        REFERENCES TrBuyerTransaction (IdBuyerTransaction) ON DELETE CASCADE,
    CONSTRAINT FK_TrBuyerTransactionDetail_MsProduct_IdProduct FOREIGN KEY (IdProduct)
        REFERENCES MsProduct (IdProduct) ON DELETE NO ACTION
);

-- Indexes
CREATE INDEX IX_MsUser_IdGender ON MsUser (IdGender);
CREATE INDEX IX_MsUserPassword_IdUser ON MsUserPassword (IdUser);
CREATE INDEX IX_MsUserSeller_IdUser ON MsUserSeller (IdUser);
CREATE INDEX IX_MsProduct_IdCategory ON MsProduct (IdCategory);
CREATE INDEX IX_MsProduct_IdUserSeller ON MsProduct (IdUserSeller);
CREATE INDEX IX_TrBuyerCart_IdProduct ON TrBuyerCart (IdProduct);
CREATE INDEX IX_TrBuyerCart_IdUser_IdProduct ON TrBuyerCart (IdUser, IdProduct);
CREATE INDEX IX_TrBuyerTransaction_IdPayment ON TrBuyerTransaction (IdPayment);
CREATE INDEX IX_TrBuyerTransaction_IdUser ON TrBuyerTransaction (IdUser);
CREATE INDEX IX_TrBuyerTransactionDetail_IdBuyerTransaction ON TrBuyerTransactionDetail (IdBuyerTransaction);
CREATE INDEX IX_TrBuyerTransactionDetail_IdProduct ON TrBuyerTransactionDetail (IdProduct);
CREATE INDEX IX_TrHomeAddress_IdUser ON TrHomeAddress (IdUser);
CREATE INDEX IX_TrProductImages_IdProduct ON TrProductImages (IdProduct);