-- BO DU LIEU MAU BOOKSHOPMANAGEMENT | 06/12/2026
-- File tu chua nguyen schema nguoi dung cung cap + INSERT theo thu tu FK.
-- CHAY MOT LAN tren database TRONG, dung client dung khi gap loi (khong --force).
-- Khong DROP/TRUNCATE, khong tat FOREIGN_KEY_CHECKS, khong chen cot GENERATED.
-- 35 Books; 50 Order (2024:18, 2025:18, 2026:14); Employee:5; Users:10;
-- Address:20; Suppliers:5; Category:6; Payments:5; Promotions:15; GRN:10; ShippingMethod:5.
-- Bang chi tiet / bang noi / so kho co nhieu dong hon de du quan he cha-con.
-- Ten/tac gia/gia/anh: nhanam.vn. ImageURL la URL anh cong khai (khong phai URL trang sach).
-- ISBN chua xac minh = NULL; KHONG dung SKU/EAN thay ISBN.
-- PublicationYear bat buoc: nam 2023 (sach cu) / 2026 (nhom moi) la GIA LAP neu nguon khong co.
-- PublisherName thieu = 'Chua cap nhat (mau)' (gia tri thuc te ben duoi bang tieng Viet).
-- CoverType PaperBack la gia tri fixture khi chua co xac minh an ban.
-- Gia 2024-2026 la snapshot tham khao, KHONG phai lich su gia thuc te cua Nha Nam.
-- Dia chi la dia diem cong khai co that, co nguon trong address-sources.json. Nguoi nhan/giao dich gia lap.
-- District='' tu 01/07/2025 (dia chi 2 cap); truoc do dung quan/huyen lich su.
-- ShippingFee tinh theo ShippingMethod, nguong mien phi ap dung SubTotal-DiscountAmount.
-- ShippingMethod 5 da ngung ap dung: chi dung cho don truoc 01/07/2025.
-- 5 Employee duoc giu NGUYEN VAN theo yeu cau nguoi dung (ke ca Password).
-- Mat khau mau BookShop@123: bcrypt $2b$, cost=10, KHONG luu plain text.
-- Quy uoc tien: SalePrice = gia truoc KM san pham; UnitPrice = sau KM san pham.
-- SubTotal = SUM(Quantity*UnitPrice); DiscountAmount chi ap dung bill/voucher.
-- Product promo khong giam lan hai o cap hoa don; FinalAmount do DB tu sinh.
-- GRN SubTotal = SUM(Quantity*PurchaseCost); FinalAmount = SUM(tien dong sau chiet khau).
-- AverageCost binh quan gia quyen lien hoan, lam tron 2 chu so sau moi lan nhap/tra.
-- Tru kho khi xac nhan (Confirmed/Shipping/Completed); Processing khong tru kho.
-- Cancelled+Refunded: da tru kho roi hoan so luong, dung CostPrice lich su.
-- Cancelled+Unpaid: huy truoc xac nhan, khong tao but toan kho.
-- Nhap dau ky 12/2023 de co hang truoc don dau 2024; Draft khong cong kho.
-- Nhan vien/User dang Lock van co giao dich lich su; khong giao viec moi cho nhan vien Lock.
-- Nguon / quy uoc / ket qua kiem tra: README.md, nhanam-source.json, validation.json.
SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS BookShopManagement
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE BookShopManagement;

-- 1. Employees
CREATE TABLE Employee (
    EmployeeID INT AUTO_INCREMENT PRIMARY KEY,
    UserName VARCHAR(50) NOT NULL UNIQUE,
    NumberPhone VARCHAR(15) NOT NULL,
    FirstName VARCHAR(255) NOT NULL,
    LastName VARCHAR(255) NOT NULL,
    Email VARCHAR(255) NOT NULL,
    `Status` VARCHAR(10) NOT NULL DEFAULT 'Active',
    `Role` VARCHAR(20) NOT NULL DEFAULT 'Admin',
    `Password` VARCHAR(255) NOT NULL,
    CONSTRAINT CK_Employee_Status CHECK (`Status` IN ('Active','Lock')),
    CONSTRAINT CK_Employee_Role CHECK (`Role` IN ('Admin','SuperAdmin'))
) ENGINE=InnoDB;

-- 2. Customers
CREATE TABLE Users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    UserName VARCHAR(50) NOT NULL UNIQUE,
    NumberPhone VARCHAR(15) NOT NULL,
    FirstName VARCHAR(255) NOT NULL,
    LastName VARCHAR(255) NOT NULL,
    Email VARCHAR(255) NOT NULL,
    Gender VARCHAR(5) NOT NULL,
    `Status` VARCHAR(10) NOT NULL DEFAULT 'Active',
    `Password` VARCHAR(255) NOT NULL,
    CONSTRAINT CK_Users_Status CHECK (`Status` IN ('Active','Lock'))
) ENGINE=InnoDB;

-- 3. Customer delivery addresses
CREATE TABLE Address (
    AddressID INT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NOT NULL,
    ReceiverName VARCHAR(255) NOT NULL,
    ReceiverPhone VARCHAR(15) NOT NULL,
    DetailAddress VARCHAR(500) NOT NULL,
    Province VARCHAR(255) NOT NULL,
    District VARCHAR(255) NOT NULL,
    IsDefault TINYINT(1) NOT NULL DEFAULT 0,
    -- Generated column để mô phỏng filtered unique index
    DefaultUserID INT GENERATED ALWAYS AS (CASE WHEN IsDefault = 1 THEN UserID ELSE NULL END) STORED,
    CONSTRAINT FK_Address_Users FOREIGN KEY (UserID)
        REFERENCES Users(UserID) ON DELETE CASCADE,
    UNIQUE KEY UX_Address_OneDefaultPerUser (DefaultUserID)
) ENGINE=InnoDB;

-- 4. Suppliers
CREATE TABLE Suppliers (
    SupplierID INT AUTO_INCREMENT PRIMARY KEY,
    SupplierName VARCHAR(255) NOT NULL,
    NumberPhone VARCHAR(15) NOT NULL,
    Address VARCHAR(500) NOT NULL
) ENGINE=InnoDB;

-- 5. Books
CREATE TABLE Books (
    BookID INT AUTO_INCREMENT PRIMARY KEY,
    BookName VARCHAR(255) NOT NULL,
    ISBN VARCHAR(20) NULL,
    PublicationYear INT NOT NULL,
    PublisherName VARCHAR(255) NOT NULL,
    QuotedPrice DECIMAL(12,2) NOT NULL,
    AuthorName VARCHAR(255) NULL,
    ImageURL VARCHAR(500) NOT NULL,
    PageCount INT NULL,
    Description LONGTEXT NULL,
    `Status` VARCHAR(10) NOT NULL DEFAULT 'show',
    CoverType VARCHAR(20) NOT NULL,
    SalePrice DECIMAL(12,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    AverageCost DECIMAL(12,2) NOT NULL DEFAULT 0,
    MinStock INT NOT NULL DEFAULT 0,
    CONSTRAINT CK_Books_Year CHECK (PublicationYear BETWEEN 1450 AND 9999),
    CONSTRAINT CK_Books_QuotedPrice CHECK (QuotedPrice >= 0),
    CONSTRAINT CK_Books_SalePrice CHECK (SalePrice >= 0),
    CONSTRAINT CK_Books_PageCount CHECK (PageCount IS NULL OR PageCount > 0),
    CONSTRAINT CK_Books_Status CHECK (`Status` IN ('show','hide')),
    CONSTRAINT CK_Books_Cover CHECK (CoverType IN ('HardCover','PaperBack')),
    CONSTRAINT CK_Books_Stock CHECK (StockQuantity >= 0),
    CONSTRAINT CK_Books_MinStock CHECK (MinStock >= 0),
    CONSTRAINT CK_Books_AverageCost CHECK (AverageCost >= 0),
    UNIQUE KEY UX_Books_ISBN (ISBN)
) ENGINE=InnoDB;

-- 6. Categories
CREATE TABLE Category (
    CategoryID INT AUTO_INCREMENT PRIMARY KEY,
    CategoryName VARCHAR(255) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 7. Books <-> categories
CREATE TABLE Book_Category (
    BookID INT NOT NULL,
    CategoryID INT NOT NULL,
    PRIMARY KEY (BookID, CategoryID),
    CONSTRAINT FK_BookCategory_Books FOREIGN KEY (BookID)
        REFERENCES Books(BookID) ON DELETE CASCADE,
    CONSTRAINT FK_BookCategory_Category FOREIGN KEY (CategoryID)
        REFERENCES Category(CategoryID) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 8. Carts
CREATE TABLE Carts (
    CartID INT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NOT NULL UNIQUE,
    CONSTRAINT FK_Carts_Users FOREIGN KEY (UserID)
        REFERENCES Users(UserID) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 9. Cart items
CREATE TABLE CartDetail (
    CartDetailID INT AUTO_INCREMENT PRIMARY KEY,
    CartID INT NOT NULL,
    BookID INT NOT NULL,
    Quantity INT NOT NULL,
    UNIQUE KEY UQ_CartDetail_Cart_Book (CartID, BookID),
    CONSTRAINT CK_CartDetail_Quantity CHECK (Quantity > 0),
    CONSTRAINT FK_CartDetail_Carts FOREIGN KEY (CartID)
        REFERENCES Carts(CartID) ON DELETE CASCADE,
    CONSTRAINT FK_CartDetail_Books FOREIGN KEY (BookID)
        REFERENCES Books(BookID) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 10. Payment methods
CREATE TABLE Payments (
    PaymentID INT AUTO_INCREMENT PRIMARY KEY,
    PaymentName VARCHAR(255) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 11. Promotions
CREATE TABLE Promotions (
    PromotionID INT AUTO_INCREMENT PRIMARY KEY,
    PromotionName VARCHAR(50) NOT NULL,
    PromotionType VARCHAR(20) NOT NULL,
    StartDate DATETIME NOT NULL,
    FinishDate DATETIME NOT NULL,
    CONSTRAINT CK_Promotions_Type CHECK (PromotionType IN ('bill','voucher','product')),
    CONSTRAINT CK_Promotions_Dates CHECK (FinishDate > StartDate),
    UNIQUE KEY UQ_Promotions_ID_Type (PromotionID, PromotionType)
) ENGINE=InnoDB;

-- 12. Bill-based promotion
CREATE TABLE BillBasedPromotion (
    BillBasedPromotionID INT AUTO_INCREMENT PRIMARY KEY,
    PromotionID INT NOT NULL UNIQUE,
    PromotionType VARCHAR(20) NOT NULL DEFAULT 'bill',
    MinOrderAmount DECIMAL(12,2) NOT NULL,
    DiscountPercent DECIMAL(5,2) NOT NULL,
    CONSTRAINT CK_BillPromo_Type CHECK (PromotionType = 'bill'),
    CONSTRAINT CK_BillPromo_Min CHECK (MinOrderAmount >= 0),
    CONSTRAINT CK_BillPromo_Discount CHECK (DiscountPercent BETWEEN 0 AND 100),
    CONSTRAINT FK_BillPromo_Promotions FOREIGN KEY (PromotionID, PromotionType)
        REFERENCES Promotions(PromotionID, PromotionType) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 13. Voucher promotion
CREATE TABLE VoucherPromotion (
    VoucherPromotionID INT AUTO_INCREMENT PRIMARY KEY,
    PromotionID INT NOT NULL UNIQUE,
    PromotionType VARCHAR(20) NOT NULL DEFAULT 'voucher',
    VoucherName VARCHAR(255) NOT NULL,
    VoucherCode VARCHAR(20) NOT NULL UNIQUE,
    DiscountPercent DECIMAL(5,2) NOT NULL,
    CONSTRAINT CK_VoucherPromo_Type CHECK (PromotionType = 'voucher'),
    CONSTRAINT CK_VoucherPromo_Discount CHECK (DiscountPercent BETWEEN 0 AND 100),
    CONSTRAINT FK_VoucherPromo_Promotions FOREIGN KEY (PromotionID, PromotionType)
        REFERENCES Promotions(PromotionID, PromotionType) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 14. Product promotion
CREATE TABLE ProductPromotion (
    ProductPromotionID INT AUTO_INCREMENT PRIMARY KEY,
    PromotionID INT NOT NULL,
    PromotionType VARCHAR(20) NOT NULL DEFAULT 'product',
    BookID INT NOT NULL,
    DiscountPercent DECIMAL(5,2) NOT NULL,
    UNIQUE KEY UQ_ProductPromo_Promotion_Book (PromotionID, BookID),
    CONSTRAINT CK_ProductPromo_Type CHECK (PromotionType = 'product'),
    CONSTRAINT CK_ProductPromo_Discount CHECK (DiscountPercent BETWEEN 0 AND 100),
    CONSTRAINT FK_ProductPromo_Promotions FOREIGN KEY (PromotionID, PromotionType)
        REFERENCES Promotions(PromotionID, PromotionType) ON DELETE CASCADE,
    CONSTRAINT FK_ProductPromo_Books FOREIGN KEY (BookID)
        REFERENCES Books(BookID)
) ENGINE=InnoDB;

CREATE TABLE ShippingMethod (
    ShippingMethodID INT AUTO_INCREMENT PRIMARY KEY,
    MethodName VARCHAR(255) NOT NULL UNIQUE,
    Description VARCHAR(500) NOT NULL DEFAULT '',
    Fee DECIMAL(12,2) NOT NULL,
    FreeShipThreshold DECIMAL(12,2) NULL,  
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT CK_ShippingMethod_Fee CHECK (Fee >= 0),
    CONSTRAINT CK_ShippingMethod_FreeShip 
        CHECK (FreeShipThreshold IS NULL OR FreeShipThreshold >= 0),
    CONSTRAINT CK_ShippingMethod_IsActive CHECK (IsActive IN (0, 1))
) ENGINE=InnoDB;

-- 15. Orders
CREATE TABLE `Order` (
    OrderID INT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NOT NULL,
    AddressID INT NULL,
    ReceiverName VARCHAR(255) NOT NULL,
    ReceiverPhone VARCHAR(15) NOT NULL,
    ShippingAddress VARCHAR(1000) NOT NULL,
    PaymentID INT NOT NULL,
    ShippingMethodID INT NULL,
    PaymentStatus VARCHAR(20) NOT NULL DEFAULT 'Unpaid',
    EmployeeID INT NULL,
    ShippingFee DECIMAL(12,2) NOT NULL DEFAULT 0,
    CreateAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Status` VARCHAR(20) NOT NULL DEFAULT 'Processing',
    AppliedPromotionID INT NULL,
    SubTotal DECIMAL(12,2) NOT NULL,
    DiscountAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
    FinalAmount DECIMAL(12,2) GENERATED ALWAYS AS (SubTotal - DiscountAmount + ShippingFee) STORED,
    CONSTRAINT CK_Order_Status CHECK (`Status` IN ('Processing','Confirmed','Shipping','Completed','Cancelled')),
    CONSTRAINT CK_Order_PaymentStatus CHECK (PaymentStatus IN ('Unpaid','Paid','Refunded')),
    CONSTRAINT CK_Order_Amounts CHECK (SubTotal >= 0 AND ShippingFee >= 0 AND DiscountAmount >= 0 AND DiscountAmount <= SubTotal),
    CONSTRAINT FK_Order_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Order_Address FOREIGN KEY (AddressID) REFERENCES Address(AddressID) ON DELETE SET NULL,
    CONSTRAINT FK_Order_Payments FOREIGN KEY (PaymentID) REFERENCES Payments(PaymentID),
    CONSTRAINT FK_Order_Employee FOREIGN KEY (EmployeeID) REFERENCES Employee(EmployeeID),
    CONSTRAINT FK_Order_Promotions FOREIGN KEY (AppliedPromotionID) REFERENCES Promotions(PromotionID),
    CONSTRAINT FK_Order_ShippingMethod FOREIGN KEY (ShippingMethodID) REFERENCES ShippingMethod(ShippingMethodID)
) ENGINE=InnoDB;

-- 16. Order details
CREATE TABLE OrderDetail (
    OrderDetailID INT AUTO_INCREMENT PRIMARY KEY,
    OrderID INT NOT NULL,
    BookID INT NOT NULL,
    Quantity INT NOT NULL,
    SalePrice DECIMAL(12,2) NOT NULL,
    UnitPrice DECIMAL(12,2) NOT NULL,
    CostPrice DECIMAL(12,2) NOT NULL DEFAULT 0,  -- giá nhập bình quân tại thời điểm bán
    UNIQUE KEY UQ_OrderDetail_Order_Book (OrderID, BookID),
    CONSTRAINT CK_OrderDetail_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderDetail_Prices CHECK (SalePrice >= 0 AND UnitPrice >= 0),
    CONSTRAINT FK_OrderDetail_Order FOREIGN KEY (OrderID) REFERENCES `Order`(OrderID),
    CONSTRAINT FK_OrderDetail_Books FOREIGN KEY (BookID) REFERENCES Books(BookID)
) ENGINE=InnoDB;

-- 17. Goods received notes
CREATE TABLE GoodsReceivedNote (
    GRNID INT AUTO_INCREMENT PRIMARY KEY,
    SupplierID INT NOT NULL,
    EmployeeID INT NOT NULL,
    SubTotal DECIMAL(12,2) NOT NULL DEFAULT 0,
    CreateAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Status` VARCHAR(20) NOT NULL DEFAULT 'Draft',
    CompletedDate DATETIME NULL,
    FinalAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
    CONSTRAINT CK_GRN_Status CHECK (`Status` IN ('Draft','Completed')),
    CONSTRAINT CK_GRN_Amounts CHECK (SubTotal >= 0 AND FinalAmount >= 0 AND FinalAmount <= SubTotal),
    CONSTRAINT CK_GRN_CompletedDate CHECK (
        (`Status` = 'Draft' AND CompletedDate IS NULL) OR
        (`Status` = 'Completed' AND CompletedDate IS NOT NULL AND CompletedDate >= CreateAt)
    ),
    CONSTRAINT FK_GRN_Suppliers FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID),
    CONSTRAINT FK_GRN_Employee FOREIGN KEY (EmployeeID) REFERENCES Employee(EmployeeID)
) ENGINE=InnoDB;

-- 18. GRN details
CREATE TABLE GRN_Detail (
    GRNDetailID INT AUTO_INCREMENT PRIMARY KEY,
    GRNID INT NOT NULL,
    BookID INT NOT NULL,
    Quantity INT NOT NULL,
    PurchaseCost DECIMAL(12,2) NOT NULL,
    DiscountRate DECIMAL(5,2) NOT NULL DEFAULT 0,
    UNIQUE KEY UQ_GRNDetail_GRN_Book (GRNID, BookID),
    CONSTRAINT CK_GRNDetail_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_GRNDetail_Cost CHECK (PurchaseCost >= 0),
    CONSTRAINT CK_GRNDetail_Discount CHECK (DiscountRate BETWEEN 0 AND 100),
    CONSTRAINT FK_GRNDetail_GRN FOREIGN KEY (GRNID)
        REFERENCES GoodsReceivedNote(GRNID) ON DELETE CASCADE,
    CONSTRAINT FK_GRNDetail_Books FOREIGN KEY (BookID) REFERENCES Books(BookID)
) ENGINE=InnoDB;

-- 19. Inventory ledger
CREATE TABLE InventoryTransaction (
    InventoryTransactionID INT AUTO_INCREMENT PRIMARY KEY,
    BookID INT NOT NULL,
    TransactionType VARCHAR(20) NOT NULL,
    OldValue INT NOT NULL,
    Quantity INT NOT NULL,
    NewValue INT NOT NULL,
    GRNID INT NULL,
    OrderID INT NULL,
    CreateAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT CK_Inventory_Type CHECK (TransactionType IN ('import','sale','sale_return')),
    CONSTRAINT CK_Inventory_Quantities CHECK (OldValue >= 0 AND Quantity > 0 AND NewValue >= 0),
    CONSTRAINT CK_Inventory_Source CHECK (
        (TransactionType = 'import' AND GRNID IS NOT NULL AND OrderID IS NULL) OR
        (TransactionType IN ('sale','sale_return') AND OrderID IS NOT NULL AND GRNID IS NULL)
    ),
    CONSTRAINT CK_Inventory_Balance CHECK (
        (TransactionType IN ('import','sale_return') AND NewValue = OldValue + Quantity) OR
        (TransactionType = 'sale' AND NewValue = OldValue - Quantity)
    ),
    CONSTRAINT FK_Inventory_Books FOREIGN KEY (BookID) REFERENCES Books(BookID),
    CONSTRAINT FK_Inventory_GRN FOREIGN KEY (GRNID) REFERENCES GoodsReceivedNote(GRNID),
    CONSTRAINT FK_Inventory_Order FOREIGN KEY (OrderID) REFERENCES `Order`(OrderID)
) ENGINE=InnoDB;



-- Indexes
CREATE INDEX IX_Address_UserID ON Address(UserID);
CREATE INDEX IX_BookCategory_CategoryID ON Book_Category(CategoryID);
CREATE INDEX IX_CartDetail_BookID ON CartDetail(BookID);
CREATE INDEX IX_Order_UserID_CreateAt ON `Order`(UserID, CreateAt DESC);
CREATE INDEX IX_Order_Status ON `Order`(`Status`);
CREATE INDEX IX_OrderDetail_BookID ON OrderDetail(BookID);
CREATE INDEX IX_GRN_SupplierID ON GoodsReceivedNote(SupplierID);
CREATE INDEX IX_GRNDetail_BookID ON GRN_Detail(BookID);
CREATE INDEX IX_Inventory_BookID_CreateAt ON InventoryTransaction(BookID, CreateAt DESC);
CREATE INDEX IX_Inventory_OrderID ON InventoryTransaction(OrderID);
CREATE INDEX IX_Inventory_GRNID ON InventoryTransaction(GRNID);

-- Seed data
INSERT INTO ShippingMethod (MethodName, Description, Fee, FreeShipThreshold, IsActive)
VALUES 
    (N'Giao hàng tiêu chuẩn', N'Giao trong 2–4 ngày', 25000.00, 299000.00, 1),
    (N'Giao nhanh 2h', N'Giao trong ngày', 45000.00, NULL, 1);

-- THONG TIN NGUON 35 SACH
-- BookID 1 | Hảo nữ Trung Hoa | https://nhanam.vn/hao-nu-trung-hoa-tb-168-000
-- BookID 2 | Pippi tất dài | https://nhanam.vn/pippi-tat-dai-tb-158-000
-- BookID 3 | Harvard bốn rưỡi sáng | https://nhanam.vn/harvard-bon-ruoi-sang-tb-169-000
-- BookID 4 | Cây cam ngọt của tôi | https://nhanam.vn/cay-cam-ngot-cua-toi-tb-125-000
-- BookID 5 | Giáo dục giới tính nhi đồng - Con trai con gái khác nhau ạ? | https://nhanam.vn/giao-duc-gioi-tinh-nhi-dong-con-trai-con-gai-khac-nhau-a-tb-68-000
-- BookID 6 | Một thoáng ta rực rỡ ở nhân gian | https://nhanam.vn/mot-thoang-ta-ruc-ro-o-nhan-gian-tb-160-000
-- BookID 7 | Giáo dục giới tính nhi đồng - Bố mẹ ơi con từ đâu tới | https://nhanam.vn/giao-duc-gioi-tinh-nhi-dong-bo-me-oi-con-tu-dau-toi
-- BookID 8 | Giáo dục giới tính nhi đồng - Con trai con gái khác nhau ạ? | https://nhanam.vn/giao-duc-gioi-tinh-nhi-dong-con-trai-con-gai-khac-nhau-a
-- BookID 9 | Kết tinh thầm lặng | https://nhanam.vn/ket-tinh-tham-lang
-- BookID 10 | Sạch sẽ tinh tươm - Xà bông Pan sạch bong | https://nhanam.vn/sach-se-tinh-tuom-xa-bong-pan-sach-bong
-- BookID 11 | Nghỉ ngơi tử tế mới là việc chính đáng | https://nhanam.vn/nghi-ngoi-tu-te-moi-la-viec-chinh-dang-fanqiao-wang
-- BookID 12 | Biểu tượng, phù hiệu và đồ thờ của người An Nam | https://nhanam.vn/bieu-tuong-phu-hieu-va-do-tho-cua-nguoi-an-nam
-- BookID 13 | Vẻ đẹp của cuộc sống | https://nhanam.vn/sach-ve-dep-cua-cuoc-song-nhat-ky-cua-krishnamurti-j-krishnamurti
-- BookID 14 | Tay súng bắn tỉa | https://nhanam.vn/tay-sung-ban-tia-truong-quoc-lap
-- BookID 15 | Đột phá | https://nhanam.vn/dot-pha-cuoc-doi-khoa-hoc-cua-toi-katalin-kariko
-- BookID 16 | Lại là một ngày cảm thấy mình ổn áp | https://nhanam.vn/sach-lai-la-mot-ngay-cam-thay-minh-on-ap-uong-ky-nha-nam
-- BookID 17 | Cách tạo video triệu view | https://nhanam.vn/cach-tao-video-trieu-view
-- BookID 18 | Đạo mới của Warren Buffett | https://nhanam.vn/dao-moi-cua-warren-buffett
-- BookID 19 | Chuyện đi làm hết lòng - Muôn kiểu sinh tồn chốn công sở | https://nhanam.vn/chuyen-di-lam-het-long-muon-kieu-sinh-ton-chon-cong-so
-- BookID 20 | Những bậc thầy đổi mới - 76 bài học truyền cảm hứng từ các nhà đổi mới vĩ đại nhất mọi thời đại | https://nhanam.vn/nhung-bac-thay-doi-moi-76-bai-hoc-truyen-cam-hung-tu-cac-nha-doi-moi-vi-dai-nhat-moi-thoi-dai
-- BookID 21 | Nơi làm việc nhân văn - Phát triển tổ chức vì con người | https://nhanam.vn/noi-lam-viec-nhan-van-phat-trien-to-chuc-vi-con-nguoi
-- BookID 22 | DHL - Từ khởi nghiệp đến đại nghiệp toàn cầu | https://nhanam.vn/dhl-tu-khoi-nghiep-den-dai-nghiep-toan-cau
-- BookID 23 | Luật của kẻ thắng | https://nhanam.vn/luat-cua-ke-thang-31-bai-hoc-de-thanh-dat
-- BookID 24 | Tăng trưởng thông minh - Growth IQ - 10 lựa chọn khôn ngoan để doanh nghiệp phát triển đột phá | https://nhanam.vn/tang-truong-thong-minh-growth-iq-10-lua-chon-khon-ngoan-de-doanh-nghiep-phat-trien-dot-pha
-- BookID 25 | 8.760 giờ một năm - Bí quyết biến thời gian thành vàng | https://nhanam.vn/8-760-gio-mot-nam-bi-quyet-bien-thoi-gian-thanh-vang
-- BookID 26 | Sinh tồn giữa thiên nhiên - Cẩm nang toàn tập về dã ngoại | https://nhanam.vn/sinh-ton-giua-thien-nhien-cam-nang-toan-tap-ve-da-ngoai
-- BookID 27 | Những câu chuyện để trưởng thành - Sức mạnh của những tấm gương | https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-suc-manh-cua-nhung-tam-guong
-- BookID 28 | Những câu chuyện để trưởng thành - Say mê dẫn dắt mình khôn lớn | https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-say-me-dan-dat-minh-khon-lon
-- BookID 29 | Những câu chuyện để trưởng thành - Tự tin khiến mình càng xuất sắc | https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-tu-tin-khien-minh-cang-xuat-sac
-- BookID 30 | Những câu chuyện để trưởng thành - Chăm chỉ học thành tài | https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-cham-chi-hoc-thanh-tai
-- BookID 31 | Những câu chuyện để trưởng thành -  Mình tự chịu trách nhiệm | https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-minh-tu-chiu-trach-nhiem
-- BookID 32 | Đắc nhân tâm | https://nhanam.vn/dac-nhan-tam-tb-108-000
-- BookID 33 | Nhóc Nicolas và các bạn | https://nhanam.vn/nhoc-nicolas-va-cac-ban-tb-kho-vuong-105-000
-- BookID 34 | Sách đố vui lật giở song ngữ - Đoán xem ai | https://nhanam.vn/sach-do-vui-lat-gio-song-ngu-doan-xem-ai-tb-75-000
-- BookID 35 | Tớ học lập trình - Làm quen với lập trình | https://nhanam.vn/to-hoc-lap-trinh-lam-quen-voi-lap-trinh-tb-145-000

START TRANSACTION;

-- Employee
INSERT INTO `Employee` (`EmployeeID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Status`, `Role`, `Password`) VALUES
  (1, 'mi', '0900000001', 'Tiểu My', 'Diệp', 'superadmin@example.com', 'Active', 'SuperAdmin', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (2, 'anh', '0900000002', 'Trần Quỳnh Anh', 'Nguyễn', 'anh@example.com', 'Active', 'Admin', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (3, 'dan', '0900000003', 'Phương Đan', 'Nguyễn', 'dan@example.com', 'Active', 'Admin', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (4, 'trang', '0900000004', 'Ngọc Thùy Trang', 'Nguyễn', 'trang@example.com', 'Active', 'Admin', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (5, 'tung', '0900000005', 'Thanh Tùng', 'Võ', 'tung@example.com', 'Lock', 'Admin', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2');

-- Users
INSERT INTO `Users` (`UserID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Gender`, `Status`, `Password`) VALUES
  (1, 'bandoc01', '0910000001', 'Minh Châu', 'Nguyễn', 'bandoc1@example.com', 'Nữ', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (2, 'bandoc02', '0910000002', 'Anh Tuấn', 'Trần', 'bandoc2@example.com', 'Nam', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (3, 'bandoc03', '0910000003', 'Ngọc Anh', 'Lê', 'bandoc3@example.com', 'Nữ', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (4, 'bandoc04', '0910000004', 'Đức Huy', 'Phạm', 'bandoc4@example.com', 'Nam', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (5, 'bandoc05', '0910000005', 'Thảo Vy', 'Hoàng', 'bandoc5@example.com', 'Nữ', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (6, 'bandoc06', '0910000006', 'Gia Bảo', 'Võ', 'bandoc6@example.com', 'Nam', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (7, 'bandoc07', '0910000007', 'Hà My', 'Đặng', 'bandoc7@example.com', 'Nữ', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (8, 'bandoc08', '0910000008', 'Quang Minh', 'Bùi', 'bandoc8@example.com', 'Nam', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (9, 'bandoc09', '0910000009', 'Bảo Ngọc', 'Đỗ', 'bandoc9@example.com', 'Nữ', 'Active', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2'),
  (10, 'bandoc10', '0910000010', 'Nhật Minh', 'Vũ', 'bandoc10@example.com', 'Nam', 'Lock', '$2b$10$abcdefghijklmnopqrstuuvodywJTSTZm3VZ7JFq1O5qnTiDU1ao2');

-- Address
INSERT INTO `Address` (`AddressID`, `UserID`, `ReceiverName`, `ReceiverPhone`, `DetailAddress`, `Province`, `District`, `IsDefault`) VALUES
  (1, 1, 'Nguyễn Minh Châu', '0910000001', '47 Bà Triệu, Phường Cửa Nam', 'Thành phố Hà Nội', '', 1),
  (2, 2, 'Trần Anh Tuấn', '0910000002', '69 Lý Tự Trọng, Phường Bến Thành', 'Thành phố Hồ Chí Minh', '', 1),
  (3, 3, 'Lê Ngọc Anh', '0910000003', '161B Lý Chính Thắng, Phường Xuân Hòa', 'Thành phố Hồ Chí Minh', '', 1),
  (4, 4, 'Phạm Đức Huy', '0910000004', '157 Lý Chính Thắng, Phường Xuân Hòa', 'Thành phố Hồ Chí Minh', '', 1),
  (5, 5, 'Hoàng Thảo Vy', '0910000005', '47 Bà Triệu, Phường Cửa Nam', 'Thành phố Hà Nội', '', 1),
  (6, 6, 'Võ Gia Bảo', '0910000006', '69 Lý Tự Trọng, Phường Bến Thành', 'Thành phố Hồ Chí Minh', '', 1),
  (7, 7, 'Đặng Hà My', '0910000007', '161B Lý Chính Thắng, Phường Xuân Hòa', 'Thành phố Hồ Chí Minh', '', 1),
  (8, 8, 'Bùi Quang Minh', '0910000008', '157 Lý Chính Thắng, Phường Xuân Hòa', 'Thành phố Hồ Chí Minh', '', 1),
  (9, 9, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Cửa Nam', 'Thành phố Hà Nội', '', 1),
  (10, 10, 'Vũ Nhật Minh', '0910000010', '69 Lý Tự Trọng, Phường Bến Thành', 'Thành phố Hồ Chí Minh', '', 1),
  (11, 1, 'Nguyễn Minh Châu', '0910000001', '47 Bà Triệu, Phường Hàng Bài', 'Thành phố Hà Nội', 'Quận Hoàn Kiếm', 0),
  (12, 2, 'Trần Anh Tuấn', '0910000002', '69 Lý Tự Trọng, Phường Bến Thành', 'Thành phố Hồ Chí Minh', 'Quận 1', 0),
  (13, 3, 'Lê Ngọc Anh', '0910000003', '161B Lý Chính Thắng, Phường Võ Thị Sáu', 'Thành phố Hồ Chí Minh', 'Quận 3', 0),
  (14, 4, 'Phạm Đức Huy', '0910000004', '157 Lý Chính Thắng, Phường Võ Thị Sáu', 'Thành phố Hồ Chí Minh', 'Quận 3', 0),
  (15, 5, 'Hoàng Thảo Vy', '0910000005', '47 Bà Triệu, Phường Hàng Bài', 'Thành phố Hà Nội', 'Quận Hoàn Kiếm', 0),
  (16, 6, 'Võ Gia Bảo', '0910000006', '69 Lý Tự Trọng, Phường Bến Thành', 'Thành phố Hồ Chí Minh', 'Quận 1', 0),
  (17, 7, 'Đặng Hà My', '0910000007', '161B Lý Chính Thắng, Phường Võ Thị Sáu', 'Thành phố Hồ Chí Minh', 'Quận 3', 0),
  (18, 8, 'Bùi Quang Minh', '0910000008', '157 Lý Chính Thắng, Phường Võ Thị Sáu', 'Thành phố Hồ Chí Minh', 'Quận 3', 0),
  (19, 9, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Hàng Bài', 'Thành phố Hà Nội', 'Quận Hoàn Kiếm', 0),
  (20, 10, 'Vũ Nhật Minh', '0910000010', '69 Lý Tự Trọng, Phường Bến Thành', 'Thành phố Hồ Chí Minh', 'Quận 1', 0);

-- Suppliers
INSERT INTO `Suppliers` (`SupplierID`, `SupplierName`, `NumberPhone`, `Address`) VALUES
  (1, 'Nhà xuất bản Trẻ', '02839316289', '161B Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh'),
  (2, 'Nhà xuất bản Trẻ - Chi nhánh Hà Nội', '02437734544', 'Số 21, Dãy A11, Khu Đầm Trấu, Phường Hồng Hà, Thành phố Hà Nội'),
  (3, 'Nhà xuất bản Kim Đồng', '02439428633', '55 Quang Trung, Phường Hai Bà Trưng, Thành phố Hà Nội'),
  (4, 'Nhà xuất bản Kim Đồng - Chi nhánh TP. Hồ Chí Minh', '02839250987', '248 Cống Quỳnh, Phường Bến Thành, Thành phố Hồ Chí Minh'),
  (5, 'Nhà xuất bản Kim Đồng - Chi nhánh Miền Trung', '02363812335', '102 Ông Ích Khiêm, Phường Thanh Khê, Thành phố Đà Nẵng');

-- Books
INSERT INTO `Books` (`BookID`, `BookName`, `ISBN`, `PublicationYear`, `PublisherName`, `QuotedPrice`, `AuthorName`, `ImageURL`, `PageCount`, `Description`, `Status`, `CoverType`, `SalePrice`, `StockQuantity`, `AverageCost`, `MinStock`) VALUES
  (1, 'Hảo nữ Trung Hoa', NULL, 2023, 'Chưa cập nhật (mẫu)', 168000, 'Hân Nhiên', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/haonutrunghoanew01.webp?v=1791364492573', 354, 'Những lời kể mở ra đời sống, cảm xúc và trải nghiệm của phụ nữ Trung Quốc qua nhiều biến động xã hội. Hân Nhiên lắng nghe các câu chuyện thường bị giữ kín sau cánh cửa gia đình.', 'show', 'PaperBack', 134400, 16, 102833.68, 5),
  (2, 'Pippi tất dài', NULL, 2023, 'Văn học', 158000, 'Astrid Lindgren', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/pippitatdainewbia-9209be7b-d3d4-4a57-b955-5a4672665b6d.webp?v=1791653831030', 404, 'Theo chân Pippi, cô bé tóc đỏ đầy cá tính, bước vào một thế giới tuổi thơ tự do và giàu tưởng tượng. Những cuộc gặp gỡ với Thomas và Annika mang đến nhiều bất ngờ thú vị.', 'show', 'PaperBack', 126400, 17, 96956.23, 5),
  (3, 'Harvard bốn rưỡi sáng', NULL, 2023, 'Chưa cập nhật (mẫu)', 169000, 'Xiu-Ying Wei', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/harvardbonruoisang01.webp?v=1791661556060', 432, 'Lấy hình ảnh Harvard làm điểm tựa, cuốn sách chia sẻ các câu chuyện và lời gợi mở dành cho người trẻ về học tập, nỗ lực và cách sử dụng thời gian.', 'show', 'PaperBack', 135200, 18, 103488.09, 5),
  (4, 'Cây cam ngọt của tôi', NULL, 2023, 'Hội nhà văn', 125000, 'José Mauro de Vasconcelos', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/caycamngotcuatoi01-14fd3eed-6636-42a3-a857-ba39dad801c8.webp?v=1791711578237', 244, 'Câu chuyện về Zezé, cậu bé năm tuổi tinh nghịch với trí tưởng tượng phong phú, lớn lên trong một gia đình nghèo ở Brazil. Qua góc nhìn trẻ thơ, những thiếu thốn và yêu thương hiện lên đầy xúc động.', 'show', 'PaperBack', 100000, 19, 76421.05, 10),
  (5, 'Giáo dục giới tính nhi đồng - Con trai con gái khác nhau ạ?', NULL, 2023, 'Hà Nội', 68000, 'Lưu Tự Long - Tam Tam', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/giaoducgioitinhnhidongcontraic.webp?v=1791712007650', 36, 'Một cách mở đầu nhẹ nhàng để bố mẹ cùng con tìm hiểu điểm giống và khác nhau giữa con trai, con gái. Nội dung gợi ý cách trò chuyện phù hợp với sự phát triển nhận thức của trẻ.', 'show', 'PaperBack', 54400, 20, 41582.40, 10),
  (6, 'Một thoáng ta rực rỡ ở nhân gian', NULL, 2023, 'Nhà xuất bản Hội nhà văn', 160000, 'Ocean Vuong', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/motthoangtarucroonhangian01-0ebfd648-924b-4068-905c-8ad0450844f3.webp?v=1791713600457', 304, 'Được kể dưới hình thức lá thư gửi người mẹ không biết chữ, tác phẩm đan xen ký ức, những mẩu chuyện và chất thơ để khắc họa cuộc đời của nhân vật Chó Con.', 'show', 'PaperBack', 128000, 21, 97523.81, 10),
  (7, 'Giáo dục giới tính nhi đồng - Bố mẹ ơi con từ đâu tới', NULL, 2023, 'Chưa cập nhật (mẫu)', 52000, 'Đinh Bằng - Tam Tam', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/giaoducgioitinhnhidongbomeoico.jpg?v=1769396822907', 36, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/giao-duc-gioi-tinh-nhi-dong-bo-me-oi-con-tu-dau-toi', 'hide', 'PaperBack', 41600, 22, 31200.00, 10),
  (8, 'Giáo dục giới tính nhi đồng - Con trai con gái khác nhau ạ?', NULL, 2023, 'Chưa cập nhật (mẫu)', 52000, 'Lưu Tự Long - Tam Tam', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/giaoducgioitinhnhidongcontraic.jpg?v=1769396822363', 36, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/giao-duc-gioi-tinh-nhi-dong-con-trai-con-gai-khac-nhau-a', 'hide', 'PaperBack', 41600, 23, 31200.00, 10),
  (9, 'Kết tinh thầm lặng', NULL, 2026, 'Chưa cập nhật (mẫu)', 169000, 'Ogawa Yoko', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/ket-tinh-tham-lang-01.jpg?v=1769398053977', 376, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/ket-tinh-tham-lang', 'show', 'PaperBack', 169000, 24, 109850.00, 10),
  (10, 'Sạch sẽ tinh tươm - Xà bông Pan sạch bong', NULL, 2026, 'Chưa cập nhật (mẫu)', 58000, 'Elif Yonat Togay - Gozde Eyce', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/sach-se-tinh-tuom-xa-bong-pan-sach-bong-01.jpg?v=1769398053420', 32, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/sach-se-tinh-tuom-xa-bong-pan-sach-bong', 'show', 'PaperBack', 58000, 25, 37700.00, 10),
  (11, 'Nghỉ ngơi tử tế mới là việc chính đáng', NULL, 2026, 'Chưa cập nhật (mẫu)', 169000, 'Fanqiao Wang', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nghi-ngoi-tu-te-moi-la-viec-chinh-dang-01.jpg?v=1769398051047', 252, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nghi-ngoi-tu-te-moi-la-viec-chinh-dang-fanqiao-wang', 'show', 'PaperBack', 169000, 26, 109850.00, 10),
  (12, 'Biểu tượng, phù hiệu và đồ thờ của người An Nam', NULL, 2026, 'Chưa cập nhật (mẫu)', 135000, 'Gustave Dumoutier', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/bieu-tuong-phu-hieu-va-do-tho-cua-nguoi-an-nam-01.jpg?v=1769398054627', 212, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/bieu-tuong-phu-hieu-va-do-tho-cua-nguoi-an-nam', 'show', 'PaperBack', 108000, 27, 87750.00, 10),
  (13, 'Vẻ đẹp của cuộc sống', NULL, 2026, 'Chưa cập nhật (mẫu)', 139000, 'J.Krishnamurti', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/ve-dep-cua-cuoc-song-01.jpg?v=1769398057770', 264, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/sach-ve-dep-cua-cuoc-song-nhat-ky-cua-krishnamurti-j-krishnamurti', 'show', 'PaperBack', 139000, 28, 90350.00, 10),
  (14, 'Tay súng bắn tỉa', NULL, 2026, 'Chưa cập nhật (mẫu)', 169000, 'Trương Quốc Lập', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/tay-sung-ban-tia-01-88ecb8d8-1fe0-4f1d-9907-0adf8309c071.jpg?v=1769398057033', 420, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/tay-sung-ban-tia-truong-quoc-lap', 'show', 'PaperBack', 169000, 29, 109850.00, 10),
  (15, 'Đột phá', NULL, 2026, 'Chưa cập nhật (mẫu)', 230000, 'Katalin Karikó', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/dot-pha-cuoc-doi-khoa-hoc-cua-toi-01-69c4ba7f-9d17-4cac-a93b-dbc37df6142a.jpg?v=1769398056487', 326, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/dot-pha-cuoc-doi-khoa-hoc-cua-toi-katalin-kariko', 'show', 'PaperBack', 230000, 30, 149500.00, 10),
  (16, 'Lại là một ngày cảm thấy mình ổn áp', NULL, 2026, 'Chưa cập nhật (mẫu)', 160000, 'Ương Kỷ', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/lai-la-mot-ngay-cam-thay-minh-on-ap-01-1.jpg?v=1769398106577', 240, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/sach-lai-la-mot-ngay-cam-thay-minh-on-ap-uong-ky-nha-nam', 'show', 'PaperBack', 160000, 31, 104000.00, 10),
  (17, 'Cách tạo video triệu view', NULL, 2023, 'Chưa cập nhật (mẫu)', 268000, 'Bách Tùng', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/cach-tao-video-trieu-view.jpg?v=1795161434817', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/cach-tao-video-trieu-view', 'show', 'PaperBack', 214400, 32, 160842.88, 10),
  (18, 'Đạo mới của Warren Buffett', NULL, 2023, 'Chưa cập nhật (mẫu)', 190000, 'Mary Buffet & David Clark', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/anh-website-51.png?v=1793158994797', 357, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/dao-moi-cua-warren-buffett', 'show', 'PaperBack', 152000, 33, 114030.40, 10),
  (19, 'Chuyện đi làm hết lòng - Muôn kiểu sinh tồn chốn công sở', NULL, 2023, 'Chưa cập nhật (mẫu)', 136000, 'Na Lê - Nấm Lùn', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/chuyendilamhetlong01.jpg?v=1769397001463', 444, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/chuyen-di-lam-het-long-muon-kieu-sinh-ton-chon-cong-so', 'show', 'PaperBack', 136000, 34, 81621.76, 10),
  (20, 'Những bậc thầy đổi mới - 76 bài học truyền cảm hứng từ các nhà đổi mới vĩ đại nhất mọi thời đại', NULL, 2023, 'Chưa cập nhật (mẫu)', 158000, 'Paul Sloane', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nhungbacthaydoimoi01.jpg?v=1769396997767', 388, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nhung-bac-thay-doi-moi-76-bai-hoc-truyen-cam-hung-tu-cac-nha-doi-moi-vi-dai-nhat-moi-thoi-dai', 'show', 'PaperBack', 158000, 35, 94823.91, 10),
  (21, 'Nơi làm việc nhân văn - Phát triển tổ chức vì con người', NULL, 2023, 'Chưa cập nhật (mẫu)', 200000, 'Andy Swann', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/noilamviecnhanvan01.jpg?v=1769396991307', 342, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/noi-lam-viec-nhan-van-phat-trien-to-chuc-vi-con-nguoi', 'show', 'PaperBack', 200000, 36, 120028.00, 10),
  (22, 'DHL - Từ khởi nghiệp đến đại nghiệp toàn cầu', NULL, 2023, 'Chưa cập nhật (mẫu)', 169000, 'Po Chung - Roger Bowie', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/dhltukhoinghiepdendainghieptoa.jpg?v=1769396985500', 404, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/dhl-tu-khoi-nghiep-den-dai-nghiep-toan-cau', 'show', 'PaperBack', 169000, 37, 101400.00, 10),
  (23, 'Luật của kẻ thắng', NULL, 2023, 'Chưa cập nhật (mẫu)', 118000, 'Bodo Schafer', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/luatcuakethangbia.jpg?v=1769396969550', 280, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/luat-cua-ke-thang-31-bai-hoc-de-thanh-dat', 'show', 'PaperBack', 118000, 5, 70800.00, 10),
  (24, 'Tăng trưởng thông minh - Growth IQ - 10 lựa chọn khôn ngoan để doanh nghiệp phát triển đột phá', NULL, 2023, 'Chưa cập nhật (mẫu)', 199000, 'Tiffani Bova', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/tangtruongthongminh01.jpg?v=1769396946430', 536, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/tang-truong-thong-minh-growth-iq-10-lua-chon-khon-ngoan-de-doanh-nghiep-phat-trien-dot-pha', 'show', 'PaperBack', 199000, 3, 119400.00, 10),
  (25, '8.760 giờ một năm - Bí quyết biến thời gian thành vàng', NULL, 2023, 'Chưa cập nhật (mẫu)', 160000, 'Ali', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/8935235237728.webp?v=1795161807487', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/8-760-gio-mot-nam-bi-quyet-bien-thoi-gian-thanh-vang', 'hide', 'PaperBack', 160000, 0, 96000.00, 10),
  (26, 'Sinh tồn giữa thiên nhiên - Cẩm nang toàn tập về dã ngoại', NULL, 2023, 'Chưa cập nhật (mẫu)', 228000, NULL, 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/8935235237711.webp?v=1795162016150', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/sinh-ton-giua-thien-nhien-cam-nang-toan-tap-ve-da-ngoai', 'show', 'PaperBack', 228000, 41, 136800.00, 10),
  (27, 'Những câu chuyện để trưởng thành - Sức mạnh của những tấm gương', NULL, 2023, 'Chưa cập nhật (mẫu)', 65000, NULL, 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nhungcauchuyendetruongthanhsuc.jpg?v=1769397728860', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-suc-manh-cua-nhung-tam-guong', 'show', 'PaperBack', 65000, 42, 39000.00, 10),
  (28, 'Những câu chuyện để trưởng thành - Say mê dẫn dắt mình khôn lớn', NULL, 2023, 'Chưa cập nhật (mẫu)', 65000, NULL, 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nhungcauchuyendetruongthanhsay.jpg?v=1769397728537', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-say-me-dan-dat-minh-khon-lon', 'show', 'PaperBack', 65000, 43, 39000.00, 10),
  (29, 'Những câu chuyện để trưởng thành - Tự tin khiến mình càng xuất sắc', NULL, 2023, 'Chưa cập nhật (mẫu)', 65000, NULL, 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nhungcauchuyendetruongthanhtut.jpg?v=1769397728217', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-tu-tin-khien-minh-cang-xuat-sac', 'show', 'PaperBack', 65000, 44, 39000.00, 10),
  (30, 'Những câu chuyện để trưởng thành - Chăm chỉ học thành tài', NULL, 2023, 'Chưa cập nhật (mẫu)', 65000, NULL, 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nhungcauchuyendetruongthanhcha.jpg?v=1769397727887', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-cham-chi-hoc-thanh-tai', 'show', 'PaperBack', 65000, 45, 39000.00, 10),
  (31, 'Những câu chuyện để trưởng thành -  Mình tự chịu trách nhiệm', NULL, 2023, 'Chưa cập nhật (mẫu)', 65000, NULL, 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nhungcauchuyendetruongthanhmin.jpg?v=1769397727570', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nhung-cau-chuyen-de-truong-thanh-minh-tu-chiu-trach-nhiem', 'show', 'PaperBack', 65000, 46, 39000.00, 10),
  (32, 'Đắc nhân tâm', NULL, 2023, 'Chưa cập nhật (mẫu)', 108000, NULL, 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/dacnhantam03.jpg?v=1769397725010', NULL, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/dac-nhan-tam-tb-108-000', 'show', 'PaperBack', 86400, 47, 64800.00, 10),
  (33, 'Nhóc Nicolas và các bạn', NULL, 2023, 'Nhà xuất bản Hội nhà văn', 105000, 'René Goscinny - Jean-Jacques Sempé', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/nhocnicolasvacacbannew01-3d8e00ee-f840-49aa-aa83-b324d1839c89.webp?v=1791625302120', 156, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/nhoc-nicolas-va-cac-ban-tb-kho-vuong-105-000', 'show', 'PaperBack', 105000, 48, 63000.00, 10),
  (34, 'Sách đố vui lật giở song ngữ - Đoán xem ai', NULL, 2023, 'Công ty TNHH Một thành viên nhà xuất bản Dân Trí', 75000, 'Guido Van Genechten', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/sachdovuilatgiosongngudoanxema-8d21f21f-3d8d-45c0-9f3d-c6346e26d609-7b6f4e10-a4c7-469c-8b5b-73dba71e5c4f.webp?v=1791625953920', 34, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/sach-do-vui-lat-gio-song-ngu-doan-xem-ai-tb-75-000', 'show', 'PaperBack', 75000, 49, 45000.00, 10),
  (35, 'Tớ học lập trình - Làm quen với lập trình', NULL, 2023, 'Công ty TNHH một thành viên nhà xuất bản Thế Giới', 145000, 'Rosie Dickins - Louie Stowell - Jonathan Melmoth', 'https://bizweb.dktcdn.net/thumb/large/100/625/048/products/to-hoc-lap-trinh-01-82bdca1a-0d5c-4077-a382-3de297577a71.webp?v=1791652755523', 96, 'Sách tham khảo từ Nhã Nam. Xem thông tin gốc: https://nhanam.vn/to-hoc-lap-trinh-lam-quen-voi-lap-trinh-tb-145-000', 'show', 'PaperBack', 145000, 50, 87000.00, 10);

-- Category
INSERT INTO `Category` (`CategoryID`, `CategoryName`) VALUES
  (1, 'Văn học'),
  (2, 'Thiếu nhi'),
  (3, 'Kỹ năng'),
  (4, 'Kinh tế – Kinh doanh'),
  (5, 'Triết học'),
  (6, 'Khoa học – Văn hóa');

-- Book_Category
INSERT INTO `Book_Category` (`BookID`, `CategoryID`) VALUES
  (1, 1),
  (2, 2),
  (3, 3),
  (4, 2),
  (5, 2),
  (6, 1),
  (7, 2),
  (8, 2),
  (9, 1),
  (10, 2),
  (11, 3),
  (12, 6),
  (13, 5),
  (14, 1),
  (15, 6),
  (16, 1),
  (17, 3),
  (18, 4),
  (19, 3),
  (20, 4),
  (21, 4),
  (22, 4),
  (23, 3),
  (24, 4),
  (25, 3),
  (26, 3),
  (27, 3),
  (28, 3),
  (29, 3),
  (30, 3),
  (31, 3),
  (32, 3),
  (33, 2),
  (34, 2),
  (35, 2),
  (4, 1),
  (15, 3),
  (18, 3);

-- Carts
INSERT INTO `Carts` (`CartID`, `UserID`) VALUES
  (1, 1),
  (2, 2),
  (3, 3),
  (4, 4),
  (5, 5),
  (6, 6),
  (7, 7),
  (8, 8);

-- CartDetail
INSERT INTO `CartDetail` (`CartDetailID`, `CartID`, `BookID`, `Quantity`) VALUES
  (1, 1, 4, 2),
  (2, 1, 18, 1),
  (3, 2, 6, 2),
  (4, 2, 23, 1),
  (5, 3, 9, 2),
  (6, 3, 11, 1),
  (7, 4, 15, 2),
  (8, 4, 24, 1),
  (9, 5, 30, 2),
  (10, 5, 31, 1),
  (11, 6, 33, 2),
  (12, 6, 34, 1),
  (13, 7, 16, 2),
  (14, 7, 17, 1),
  (15, 8, 19, 2),
  (16, 8, 35, 1);

-- Payments
INSERT INTO `Payments` (`PaymentID`, `PaymentName`) VALUES
  (1, 'Thanh toán khi nhận hàng (COD)'),
  (2, 'Chuyển khoản ngân hàng'),
  (3, 'Ví điện tử'),
  (4, 'Thẻ ngân hàng'),
  (5, 'Thanh toán qua mã QR');

-- Promotions
INSERT INTO `Promotions` (`PromotionID`, `PromotionName`, `PromotionType`, `StartDate`, `FinishDate`) VALUES
  (1, 'Ưu đãi hóa đơn 2024 kỳ 1', 'bill', '2024-01-01 00:00:00', '2024-06-30 23:59:59'),
  (2, 'Voucher bạn đọc 2024 kỳ 1', 'voucher', '2024-01-01 00:00:00', '2024-06-30 23:59:59'),
  (3, 'Ưu đãi sách tuyển chọn 2024 kỳ 1', 'product', '2024-01-01 00:00:00', '2024-06-30 23:59:59'),
  (4, 'Ưu đãi hóa đơn 2024 kỳ 2', 'bill', '2024-07-01 00:00:00', '2024-12-31 23:59:59'),
  (5, 'Voucher bạn đọc 2024 kỳ 2', 'voucher', '2024-07-01 00:00:00', '2024-12-31 23:59:59'),
  (6, 'Ưu đãi sách tuyển chọn 2024 kỳ 2', 'product', '2024-07-01 00:00:00', '2024-12-31 23:59:59'),
  (7, 'Ưu đãi hóa đơn 2025 kỳ 3', 'bill', '2025-01-01 00:00:00', '2025-12-31 23:59:59'),
  (8, 'Voucher bạn đọc 2025 kỳ 3', 'voucher', '2025-01-01 00:00:00', '2025-12-31 23:59:59'),
  (9, 'Ưu đãi sách tuyển chọn 2025 kỳ 3', 'product', '2025-01-01 00:00:00', '2025-12-31 23:59:59'),
  (10, 'Ưu đãi hóa đơn 2026 kỳ 4', 'bill', '2026-01-01 00:00:00', '2026-06-30 23:59:59'),
  (11, 'Voucher bạn đọc 2026 kỳ 4', 'voucher', '2026-01-01 00:00:00', '2026-06-30 23:59:59'),
  (12, 'Ưu đãi sách tuyển chọn 2026 kỳ 4', 'product', '2026-01-01 00:00:00', '2026-06-30 23:59:59'),
  (13, 'Ưu đãi hóa đơn 2026 kỳ 5', 'bill', '2026-07-01 00:00:00', '2026-12-31 23:59:59'),
  (14, 'Voucher bạn đọc 2026 kỳ 5', 'voucher', '2026-07-01 00:00:00', '2026-12-31 23:59:59'),
  (15, 'Ưu đãi sách tuyển chọn 2026 kỳ 5', 'product', '2026-07-01 00:00:00', '2026-12-31 23:59:59');

-- BillBasedPromotion
INSERT INTO `BillBasedPromotion` (`BillBasedPromotionID`, `PromotionID`, `PromotionType`, `MinOrderAmount`, `DiscountPercent`) VALUES
  (1, 1, 'bill', 200000, 5),
  (2, 4, 'bill', 200000, 5),
  (3, 7, 'bill', 200000, 5),
  (4, 10, 'bill', 200000, 5),
  (5, 13, 'bill', 200000, 5);

-- VoucherPromotion
INSERT INTO `VoucherPromotion` (`VoucherPromotionID`, `PromotionID`, `PromotionType`, `VoucherName`, `VoucherCode`, `DiscountPercent`) VALUES
  (1, 2, 'voucher', 'Bạn đọc Bloom kỳ 1', 'BLOOM2024K1', 10),
  (2, 5, 'voucher', 'Bạn đọc Bloom kỳ 2', 'BLOOM2024K2', 10),
  (3, 8, 'voucher', 'Bạn đọc Bloom kỳ 3', 'BLOOM2025K3', 10),
  (4, 11, 'voucher', 'Bạn đọc Bloom kỳ 4', 'BLOOM2026K4', 10),
  (5, 14, 'voucher', 'Bạn đọc Bloom kỳ 5', 'BLOOM2026K5', 10);

-- ProductPromotion
INSERT INTO `ProductPromotion` (`ProductPromotionID`, `PromotionID`, `PromotionType`, `BookID`, `DiscountPercent`) VALUES
  (1, 3, 'product', 4, 15),
  (2, 3, 'product', 6, 15),
  (3, 6, 'product', 4, 15),
  (4, 6, 'product', 6, 15),
  (5, 9, 'product', 4, 15),
  (6, 9, 'product', 6, 15),
  (7, 12, 'product', 9, 15),
  (8, 12, 'product', 11, 15),
  (9, 15, 'product', 9, 15),
  (10, 15, 'product', 11, 15);

-- ShippingMethod
INSERT INTO `ShippingMethod` (`ShippingMethodID`, `MethodName`, `Description`, `Fee`, `FreeShipThreshold`, `IsActive`) VALUES
  (3, 'Giao tiết kiệm', 'Giao trong 4–6 ngày, chính sách mẫu', 20000, 399000, 1),
  (4, 'Giao bảo đảm', 'Giao trong 2–3 ngày, xác nhận người nhận; chính sách mẫu', 30000, 499000, 1),
  (5, 'Giao theo lịch hẹn', 'Phương thức lịch sử, ngừng nhận đơn mới từ 01/07/2025', 35000, 499000, 0);

-- Order
INSERT INTO `Order` (`OrderID`, `UserID`, `AddressID`, `ReceiverName`, `ReceiverPhone`, `ShippingAddress`, `PaymentID`, `ShippingMethodID`, `PaymentStatus`, `EmployeeID`, `ShippingFee`, `CreateAt`, `Status`, `AppliedPromotionID`, `SubTotal`, `DiscountAmount`) VALUES
  (1, 1, 11, 'Nguyễn Minh Châu', '0910000001', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 1, 1, 'Paid', 2, 0, '2024-01-12 10:15:00', 'Completed', 1, 456000, 22800.00),
  (2, 2, 12, 'Trần Anh Tuấn', '0910000002', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 2, 2, 'Paid', 3, 45000, '2024-02-12 11:15:00', 'Completed', 2, 592000, 59200.00),
  (3, 3, 13, 'Lê Ngọc Anh', '0910000003', '161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 3, 3, 'Paid', 4, 0, '2024-03-12 12:15:00', 'Completed', 3, 525000.00, 0.00),
  (4, 4, 14, 'Phạm Đức Huy', '0910000004', '157 Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 4, 4, 'Paid', 1, 30000, '2024-04-12 13:15:00', 'Completed', NULL, 333800, 0.00),
  (5, 5, 15, 'Hoàng Thảo Vy', '0910000005', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 5, 5, 'Refunded', 2, 35000, '2024-05-12 14:15:00', 'Cancelled', 1, 278000, 13900.00),
  (6, 6, 16, 'Võ Gia Bảo', '0910000006', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 1, 1, 'Paid', 3, 0, '2024-06-12 15:15:00', 'Completed', 2, 490000, 49000.00),
  (7, 7, 17, 'Đặng Hà My', '0910000007', '161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 2, 2, 'Paid', 4, 45000, '2024-07-12 16:15:00', 'Completed', 6, 369000.00, 0.00),
  (8, 8, 18, 'Bùi Quang Minh', '0910000008', '157 Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 3, 3, 'Paid', 1, 20000, '2024-08-12 09:15:00', 'Completed', NULL, 299000, 0.00),
  (9, 9, 19, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 4, 4, 'Paid', 2, 30000, '2024-09-12 10:15:00', 'Completed', 4, 475400, 23770.00),
  (10, 10, 20, 'Vũ Nhật Minh', '0910000010', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 5, 5, 'Paid', 3, 35000, '2024-10-12 11:15:00', 'Completed', 5, 286400, 28640.00),
  (11, 1, 11, 'Nguyễn Minh Châu', '0910000001', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 1, 1, 'Unpaid', 4, 0, '2024-11-12 12:15:00', 'Cancelled', 6, 384400.00, 0.00),
  (12, 2, 12, 'Trần Anh Tuấn', '0910000002', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 2, 2, 'Paid', 1, 45000, '2024-12-12 13:15:00', 'Completed', NULL, 607600, 0.00),
  (13, 3, 13, 'Lê Ngọc Anh', '0910000003', '161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 3, 3, 'Paid', 2, 20000, '2024-01-22 14:15:00', 'Completed', 1, 381000, 19050.00),
  (14, 4, 14, 'Phạm Đức Huy', '0910000004', '157 Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 4, 4, 'Paid', 3, 30000, '2024-02-22 15:15:00', 'Completed', 2, 332800, 33280.00),
  (15, 5, 15, 'Hoàng Thảo Vy', '0910000005', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 5, 5, 'Paid', 4, 0, '2024-03-22 16:15:00', 'Completed', 3, 514000.00, 0.00),
  (16, 6, 16, 'Võ Gia Bảo', '0910000006', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 1, 1, 'Paid', 1, 25000, '2024-04-22 09:15:00', 'Completed', NULL, 228200, 0.00),
  (17, 7, 17, 'Đặng Hà My', '0910000007', '161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 2, 2, 'Paid', 2, 45000, '2024-05-22 10:15:00', 'Completed', 1, 266800, 13340.00),
  (18, 8, 18, 'Bùi Quang Minh', '0910000008', '157 Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 3, 3, 'Paid', 3, 0, '2024-06-22 11:15:00', 'Completed', 2, 537000, 53700.00),
  (19, 9, 19, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 4, 4, 'Paid', 4, 30000, '2025-01-12 12:15:00', 'Completed', 9, 235000.00, 0.00),
  (20, 10, 20, 'Vũ Nhật Minh', '0910000010', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 5, 5, 'Paid', 1, 35000, '2025-02-12 13:15:00', 'Completed', NULL, 355000, 0.00),
  (21, 1, 11, 'Nguyễn Minh Châu', '0910000001', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 1, 1, 'Paid', 2, 0, '2025-03-12 14:15:00', 'Completed', 7, 693200, 34660.00),
  (22, 2, 12, 'Trần Anh Tuấn', '0910000002', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 2, 2, 'Paid', 3, 45000, '2025-04-12 15:15:00', 'Completed', 8, 439200, 43920.00),
  (23, 3, 13, 'Lê Ngọc Anh', '0910000003', '161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 3, 3, 'Unpaid', 4, 20000, '2025-05-12 16:15:00', 'Cancelled', 9, 288000.00, 0.00),
  (24, 4, 14, 'Phạm Đức Huy', '0910000004', '157 Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 4, 4, 'Paid', 1, 30000, '2025-06-12 09:15:00', 'Completed', NULL, 416400, 0.00),
  (25, 5, 5, 'Hoàng Thảo Vy', '0910000005', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 5, 1, 'Paid', 2, 0, '2025-07-12 10:15:00', 'Completed', 7, 561000, 28050.00),
  (26, 6, 6, 'Võ Gia Bảo', '0910000006', '69 Lý Tự Trọng, Phường Bến Thành, Thành phố Hồ Chí Minh', 1, 2, 'Paid', 3, 45000, '2025-08-12 11:15:00', 'Completed', 8, 335400, 33540.00),
  (27, 7, 7, 'Đặng Hà My', '0910000007', '161B Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 2, 3, 'Paid', 4, 0, '2025-09-12 12:15:00', 'Completed', 9, 527600.00, 0.00),
  (28, 8, 8, 'Bùi Quang Minh', '0910000008', '157 Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 3, 4, 'Paid', 1, 0, '2025-10-12 13:15:00', 'Completed', NULL, 528000, 0.00),
  (29, 9, 9, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 4, 1, 'Refunded', 2, 0, '2025-11-12 14:15:00', 'Cancelled', 7, 500000, 25000.00),
  (30, 10, 10, 'Vũ Nhật Minh', '0910000010', '69 Lý Tự Trọng, Phường Bến Thành, Thành phố Hồ Chí Minh', 5, 2, 'Paid', 3, 45000, '2025-12-12 15:15:00', 'Completed', 8, 474000, 47400.00),
  (31, 1, 11, 'Nguyễn Minh Châu', '0910000001', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 1, 1, 'Paid', 4, 0, '2025-01-22 16:15:00', 'Completed', 9, 304400.00, 0.00),
  (32, 2, 12, 'Trần Anh Tuấn', '0910000002', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 2, 2, 'Paid', 1, 45000, '2025-02-22 09:15:00', 'Completed', NULL, 331000, 0.00),
  (33, 3, 13, 'Lê Ngọc Anh', '0910000003', '161B Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 3, 3, 'Paid', 2, 0, '2025-03-22 10:15:00', 'Completed', 7, 572000, 28600.00),
  (34, 4, 14, 'Phạm Đức Huy', '0910000004', '157 Lý Chính Thắng, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh', 4, 4, 'Paid', 3, 0, '2025-04-22 11:15:00', 'Completed', 8, 612400, 61240.00),
  (35, 5, 15, 'Hoàng Thảo Vy', '0910000005', '47 Bà Triệu, Phường Hàng Bài, Quận Hoàn Kiếm, Thành phố Hà Nội', 5, 5, 'Paid', 4, 35000, '2025-05-22 12:15:00', 'Completed', 9, 235000.00, 0.00),
  (36, 6, 16, 'Võ Gia Bảo', '0910000006', '69 Lý Tự Trọng, Phường Bến Thành, Quận 1, Thành phố Hồ Chí Minh', 1, 1, 'Paid', 1, 0, '2025-06-22 13:15:00', 'Completed', NULL, 350200, 0.00),
  (37, 7, 7, 'Đặng Hà My', '0910000007', '161B Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 2, 1, 'Paid', 2, 0, '2026-01-12 14:15:00', 'Completed', 10, 507000, 25350.00),
  (38, 8, 8, 'Bùi Quang Minh', '0910000008', '157 Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 3, 2, 'Paid', 3, 45000, '2026-02-12 15:15:00', 'Completed', 11, 276000, 27600.00),
  (39, 9, 9, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 4, 3, 'Paid', 4, 0, '2026-03-12 16:15:00', 'Completed', 12, 603750.00, 0.00),
  (40, 9, 9, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 5, 4, 'Paid', 1, 30000, '2026-04-12 09:15:00', 'Completed', NULL, 444000, 0.00),
  (41, 1, 1, 'Nguyễn Minh Châu', '0910000001', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 1, 1, 'Paid', 2, 25000, '2026-05-12 10:15:00', 'Completed', 10, 269000, 13450.00),
  (42, 2, 2, 'Trần Anh Tuấn', '0910000002', '69 Lý Tự Trọng, Phường Bến Thành, Thành phố Hồ Chí Minh', 2, 2, 'Paid', 3, 45000, '2026-07-12 11:15:00', 'Completed', 14, 580400, 58040.00),
  (43, 3, 3, 'Lê Ngọc Anh', '0910000003', '161B Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 3, 3, 'Paid', 4, 0, '2026-09-12 12:15:00', 'Completed', 15, 517300.00, 0.00),
  (44, 4, 4, 'Phạm Đức Huy', '0910000004', '157 Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 4, 4, 'Paid', 1, 30000, '2026-10-12 13:15:00', 'Completed', NULL, 489000, 0.00),
  (45, 5, 5, 'Hoàng Thảo Vy', '0910000005', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 5, 1, 'Paid', 2, 0, '2026-11-12 14:15:00', 'Completed', 13, 568000, 28400.00),
  (46, 6, 6, 'Võ Gia Bảo', '0910000006', '69 Lý Tự Trọng, Phường Bến Thành, Thành phố Hồ Chí Minh', 1, 2, 'Unpaid', 3, 45000, '2026-12-02 15:15:00', 'Shipping', 14, 330000, 33000.00),
  (47, 7, 7, 'Đặng Hà My', '0910000007', '161B Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 2, 3, 'Paid', 4, 20000, '2026-12-04 16:15:00', 'Confirmed', 15, 392300.00, 0.00),
  (48, 8, 8, 'Bùi Quang Minh', '0910000008', '157 Lý Chính Thắng, Phường Xuân Hòa, Thành phố Hồ Chí Minh', 3, 4, 'Unpaid', 1, 30000, '2026-11-18 09:15:00', 'Cancelled', NULL, 377000, 0.00),
  (49, 9, 9, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 4, 1, 'Paid', 2, 25000, '2026-12-03 10:15:00', 'Shipping', 13, 310400, 15520.00),
  (50, 9, 9, 'Đỗ Bảo Ngọc', '0910000009', '47 Bà Triệu, Phường Cửa Nam, Thành phố Hà Nội', 5, 2, 'Unpaid', NULL, 45000, '2026-12-05 11:15:00', 'Processing', 14, 406000, 40600.00);

-- OrderDetail
INSERT INTO `OrderDetail` (`OrderDetailID`, `OrderID`, `BookID`, `Quantity`, `SalePrice`, `UnitPrice`, `CostPrice`) VALUES
  (1, 1, 6, 2, 128000, 128000, 96000.00),
  (2, 1, 21, 1, 200000, 200000, 120000.00),
  (3, 2, 19, 1, 136000, 136000, 81600.00),
  (4, 2, 26, 2, 228000, 228000, 136800.00),
  (5, 3, 4, 2, 100000, 85000.00, 75000.00),
  (6, 3, 31, 1, 65000, 65000, 39000.00),
  (7, 3, 35, 2, 145000, 145000, 87000.00),
  (8, 4, 29, 1, 65000, 65000, 39000.00),
  (9, 4, 1, 2, 134400, 134400, 100800.00),
  (10, 5, 34, 2, 75000, 75000, 45000.00),
  (11, 5, 6, 1, 128000, 128000, 96000.00),
  (12, 6, 4, 1, 100000, 100000, 75133.33),
  (13, 6, 19, 2, 136000, 136000, 81600.00),
  (14, 6, 23, 1, 118000, 118000, 70800.00),
  (15, 7, 4, 2, 100000, 85000.00, 75133.33),
  (16, 7, 24, 1, 199000, 199000, 119400.00),
  (17, 8, 22, 1, 169000, 169000, 101400.00),
  (18, 8, 29, 2, 65000, 65000, 39000.00),
  (19, 9, 27, 2, 65000, 65000, 39000.00),
  (20, 9, 34, 1, 75000, 75000, 45000.00),
  (21, 9, 3, 2, 135200, 135200, 101670.40),
  (22, 10, 32, 1, 86400, 86400, 64800.00),
  (23, 10, 4, 2, 100000, 100000, 75133.33),
  (24, 11, 4, 2, 100000, 85000.00, 75133.33),
  (25, 11, 17, 1, 214400, 214400, 160800.00),
  (26, 12, 7, 1, 41600, 41600, 31200.00),
  (27, 12, 22, 2, 169000, 169000, 101400.00),
  (28, 12, 26, 1, 228000, 228000, 136800.00),
  (29, 13, 20, 2, 158000, 158000, 94800.00),
  (30, 13, 27, 1, 65000, 65000, 39000.00),
  (31, 14, 25, 1, 160000, 160000, 96000.00),
  (32, 14, 32, 2, 86400, 86400, 64800.00),
  (33, 15, 4, 2, 100000, 85000.00, 75000.00),
  (34, 15, 2, 1, 126400, 126400, 94800.00),
  (35, 15, 6, 2, 128000, 108800.00, 96000.00),
  (36, 16, 35, 1, 145000, 145000, 87000.00),
  (37, 16, 7, 2, 41600, 41600, 31200.00),
  (38, 17, 5, 2, 54400, 54400, 40800.00),
  (39, 17, 20, 1, 158000, 158000, 94800.00),
  (40, 18, 18, 1, 152000, 152000, 114000.00),
  (41, 18, 25, 2, 160000, 160000, 96000.00),
  (42, 18, 29, 1, 65000, 65000, 39000.00),
  (43, 19, 4, 2, 100000, 85000.00, 75133.33),
  (44, 19, 30, 1, 65000, 65000, 39000.00),
  (45, 20, 28, 1, 65000, 65000, 39000.00),
  (46, 20, 35, 2, 145000, 145000, 87000.00),
  (47, 21, 33, 2, 105000, 105000, 63000.00),
  (48, 21, 5, 1, 54400, 54400, 40928.00),
  (49, 21, 17, 2, 214400, 214400, 160842.88),
  (50, 22, 3, 1, 135200, 135200, 101670.40),
  (51, 22, 18, 2, 152000, 152000, 114030.40),
  (52, 23, 4, 2, 100000, 85000.00, 75133.33),
  (53, 23, 23, 1, 118000, 118000, 70800.00),
  (54, 24, 21, 1, 200000, 200000, 120028.00),
  (55, 24, 28, 2, 65000, 65000, 39000.00),
  (56, 24, 32, 1, 86400, 86400, 64800.00),
  (57, 25, 26, 2, 228000, 228000, 136800.00),
  (58, 25, 33, 1, 105000, 105000, 63000.00),
  (59, 26, 31, 1, 65000, 65000, 39000.00),
  (60, 26, 3, 2, 135200, 135200, 101670.40),
  (61, 27, 4, 2, 100000, 85000.00, 75133.33),
  (62, 27, 8, 1, 41600, 41600, 31200.00),
  (63, 27, 20, 2, 158000, 158000, 94823.91),
  (64, 28, 6, 1, 128000, 128000, 96000.00),
  (65, 28, 21, 2, 200000, 200000, 120028.00),
  (66, 29, 19, 2, 136000, 136000, 81621.76),
  (67, 29, 26, 1, 228000, 228000, 136800.00),
  (68, 30, 24, 1, 199000, 199000, 119400.00),
  (69, 30, 31, 2, 65000, 65000, 39000.00),
  (70, 30, 35, 1, 145000, 145000, 87000.00),
  (71, 31, 4, 2, 100000, 85000.00, 75133.33),
  (72, 31, 1, 1, 134400, 134400, 101136.00),
  (73, 32, 34, 1, 75000, 75000, 45000.00),
  (74, 32, 6, 2, 128000, 128000, 96000.00),
  (75, 33, 4, 2, 100000, 100000, 75133.33),
  (76, 33, 19, 1, 136000, 136000, 81621.76),
  (77, 33, 23, 2, 118000, 118000, 70800.00),
  (78, 34, 17, 1, 214400, 214400, 160842.88),
  (79, 34, 24, 2, 199000, 199000, 119400.00),
  (80, 35, 4, 2, 100000, 85000.00, 75133.33),
  (81, 35, 29, 1, 65000, 65000, 39000.00),
  (82, 36, 27, 1, 65000, 65000, 39000.00),
  (83, 36, 34, 2, 75000, 75000, 45000.00),
  (84, 36, 3, 1, 135200, 135200, 101670.40),
  (85, 37, 11, 2, 169000, 169000, 109850.00),
  (86, 37, 9, 1, 169000, 169000, 109850.00),
  (87, 38, 16, 1, 160000, 160000, 104000.00),
  (88, 38, 10, 2, 58000, 58000, 37700.00),
  (89, 39, 9, 2, 169000, 143650.00, 109850.00),
  (90, 39, 11, 1, 169000, 143650.00, 109850.00),
  (91, 39, 32, 2, 86400, 86400, 64800.00),
  (92, 40, 26, 1, 228000, 228000, 136800.00),
  (93, 40, 12, 2, 108000, 108000, 87750.00),
  (94, 41, 31, 2, 65000, 65000, 39000.00),
  (95, 41, 13, 1, 139000, 139000, 90350.00),
  (96, 42, 1, 1, 134400, 134400, 102833.68),
  (97, 42, 14, 2, 169000, 169000, 109850.00),
  (98, 42, 12, 1, 108000, 108000, 87750.00),
  (99, 43, 9, 2, 169000, 143650.00, 109850.00),
  (100, 43, 15, 1, 230000, 230000, 149500.00),
  (101, 44, 11, 1, 169000, 169000, 109850.00),
  (102, 44, 16, 2, 160000, 160000, 104000.00),
  (103, 45, 16, 2, 160000, 160000, 104000.00),
  (104, 45, 23, 1, 118000, 118000, 70800.00),
  (105, 45, 27, 2, 65000, 65000, 39000.00),
  (106, 46, 21, 1, 200000, 200000, 120028.00),
  (107, 46, 28, 2, 65000, 65000, 39000.00),
  (108, 47, 9, 2, 169000, 143650.00, 109850.00),
  (109, 47, 33, 1, 105000, 105000, 63000.00),
  (110, 48, 31, 1, 65000, 65000, 39000.00),
  (111, 48, 3, 2, 135200, 135200, 103488.09),
  (112, 48, 7, 1, 41600, 41600, 31200.00),
  (113, 49, 1, 2, 134400, 134400, 102833.68),
  (114, 49, 8, 1, 41600, 41600, 31200.00),
  (115, 50, 6, 1, 128000, 128000, 97523.81),
  (116, 50, 13, 2, 139000, 139000, 90350.00);

-- GoodsReceivedNote
INSERT INTO `GoodsReceivedNote` (`GRNID`, `SupplierID`, `EmployeeID`, `SubTotal`, `CreateAt`, `Status`, `CompletedDate`, `FinalAmount`) VALUES
  (1, 2, 2, 11621400.00, '2023-12-21 09:00:00', 'Completed', '2023-12-21 12:00:00', 11621400.00),
  (2, 3, 3, 12094800.00, '2023-12-22 09:00:00', 'Completed', '2023-12-22 12:00:00', 12094800.00),
  (3, 4, 4, 15300000.00, '2023-12-23 09:00:00', 'Completed', '2023-12-23 12:00:00', 15300000.00),
  (4, 5, 1, 16597200.00, '2023-12-24 09:00:00', 'Completed', '2023-12-24 12:00:00', 16597200.00),
  (5, 1, 2, 10045200.00, '2023-12-25 09:00:00', 'Completed', '2023-12-25 12:00:00', 10045200.00),
  (6, 2, 2, 1761280.00, '2024-06-01 09:00:00', 'Completed', '2024-06-01 12:00:00', 1673216.00),
  (7, 3, 3, 2360960.00, '2025-03-01 09:00:00', 'Completed', '2025-03-01 12:00:00', 2290131.20),
  (8, 1, 1, 26960050.00, '2026-01-02 09:00:00', 'Completed', '2026-01-02 12:00:00', 26960050.00),
  (9, 4, 2, 4760600.00, '2026-11-20 09:00:00', 'Draft', NULL, 4760600.00),
  (10, 5, 3, 3976050.00, '2026-12-05 09:00:00', 'Draft', NULL, 3976050.00);

-- GRN_Detail
INSERT INTO `GRN_Detail` (`GRNDetailID`, `GRNID`, `BookID`, `Quantity`, `PurchaseCost`, `DiscountRate`) VALUES
  (1, 1, 1, 14, 100800.00, 0),
  (2, 1, 6, 24, 96000.00, 0),
  (3, 1, 19, 34, 81600.00, 0),
  (4, 1, 24, 7, 119400.00, 0),
  (5, 1, 29, 49, 39000.00, 0),
  (6, 1, 34, 53, 45000.00, 0),
  (7, 2, 2, 10, 94800.00, 0),
  (8, 2, 7, 25, 31200.00, 0),
  (9, 2, 20, 36, 94800.00, 0),
  (10, 2, 25, 3, 96000.00, 0),
  (11, 2, 30, 46, 39000.00, 0),
  (12, 2, 35, 56, 87000.00, 0),
  (13, 3, 3, 16, 101400.00, 0),
  (14, 3, 8, 25, 31200.00, 0),
  (15, 3, 21, 37, 120000.00, 0),
  (16, 3, 26, 47, 136800.00, 0),
  (17, 3, 31, 52, 39000.00, 0),
  (18, 4, 4, 30, 75000.00, 0),
  (19, 4, 17, 31, 160800.00, 0),
  (20, 4, 22, 40, 101400.00, 0),
  (21, 4, 27, 48, 39000.00, 0),
  (22, 4, 32, 53, 64800.00, 0),
  (23, 5, 5, 15, 40800.00, 0),
  (24, 5, 18, 32, 114000.00, 0),
  (25, 5, 23, 9, 70800.00, 0),
  (26, 5, 28, 48, 39000.00, 0),
  (27, 5, 33, 52, 63000.00, 0),
  (28, 6, 1, 4, 107520.00, 5),
  (29, 6, 2, 4, 101120.00, 5),
  (30, 6, 3, 4, 108160.00, 5),
  (31, 6, 4, 4, 80000.00, 5),
  (32, 6, 5, 4, 43520.00, 5),
  (33, 7, 17, 4, 166160.00, 3),
  (34, 7, 18, 4, 117800.00, 3),
  (35, 7, 19, 4, 84320.00, 3),
  (36, 7, 20, 4, 97960.00, 3),
  (37, 7, 21, 4, 124000.00, 3),
  (38, 8, 9, 31, 109850.00, 0),
  (39, 8, 10, 27, 37700.00, 0),
  (40, 8, 11, 30, 109850.00, 0),
  (41, 8, 12, 30, 87750.00, 0),
  (42, 8, 13, 29, 90350.00, 0),
  (43, 8, 14, 31, 109850.00, 0),
  (44, 8, 15, 31, 149500.00, 0),
  (45, 8, 16, 36, 104000.00, 0),
  (46, 8, 1, 4, 109200.00, 0),
  (47, 8, 2, 4, 102700.00, 0),
  (48, 8, 3, 4, 109850.00, 0),
  (49, 8, 4, 4, 81250.00, 0),
  (50, 8, 5, 4, 44200.00, 0),
  (51, 8, 6, 4, 104000.00, 0),
  (52, 9, 9, 16, 109850.00, 0),
  (53, 9, 18, 15, 123500.00, 0),
  (54, 9, 23, 15, 76700.00, 0),
  (55, 10, 4, 16, 81250.00, 0),
  (56, 10, 11, 13, 109850.00, 0),
  (57, 10, 25, 12, 104000.00, 0);

-- InventoryTransaction
INSERT INTO `InventoryTransaction` (`InventoryTransactionID`, `BookID`, `TransactionType`, `OldValue`, `Quantity`, `NewValue`, `GRNID`, `OrderID`, `CreateAt`) VALUES
  (1, 1, 'import', 0, 14, 14, 1, NULL, '2023-12-21 12:00:00'),
  (2, 6, 'import', 0, 24, 24, 1, NULL, '2023-12-21 12:00:00'),
  (3, 19, 'import', 0, 34, 34, 1, NULL, '2023-12-21 12:00:00'),
  (4, 24, 'import', 0, 7, 7, 1, NULL, '2023-12-21 12:00:00'),
  (5, 29, 'import', 0, 49, 49, 1, NULL, '2023-12-21 12:00:00'),
  (6, 34, 'import', 0, 53, 53, 1, NULL, '2023-12-21 12:00:00'),
  (7, 2, 'import', 0, 10, 10, 2, NULL, '2023-12-22 12:00:00'),
  (8, 7, 'import', 0, 25, 25, 2, NULL, '2023-12-22 12:00:00'),
  (9, 20, 'import', 0, 36, 36, 2, NULL, '2023-12-22 12:00:00'),
  (10, 25, 'import', 0, 3, 3, 2, NULL, '2023-12-22 12:00:00'),
  (11, 30, 'import', 0, 46, 46, 2, NULL, '2023-12-22 12:00:00'),
  (12, 35, 'import', 0, 56, 56, 2, NULL, '2023-12-22 12:00:00'),
  (13, 3, 'import', 0, 16, 16, 3, NULL, '2023-12-23 12:00:00'),
  (14, 8, 'import', 0, 25, 25, 3, NULL, '2023-12-23 12:00:00'),
  (15, 21, 'import', 0, 37, 37, 3, NULL, '2023-12-23 12:00:00'),
  (16, 26, 'import', 0, 47, 47, 3, NULL, '2023-12-23 12:00:00'),
  (17, 31, 'import', 0, 52, 52, 3, NULL, '2023-12-23 12:00:00'),
  (18, 4, 'import', 0, 30, 30, 4, NULL, '2023-12-24 12:00:00'),
  (19, 17, 'import', 0, 31, 31, 4, NULL, '2023-12-24 12:00:00'),
  (20, 22, 'import', 0, 40, 40, 4, NULL, '2023-12-24 12:00:00'),
  (21, 27, 'import', 0, 48, 48, 4, NULL, '2023-12-24 12:00:00'),
  (22, 32, 'import', 0, 53, 53, 4, NULL, '2023-12-24 12:00:00'),
  (23, 5, 'import', 0, 15, 15, 5, NULL, '2023-12-25 12:00:00'),
  (24, 18, 'import', 0, 32, 32, 5, NULL, '2023-12-25 12:00:00'),
  (25, 23, 'import', 0, 9, 9, 5, NULL, '2023-12-25 12:00:00'),
  (26, 28, 'import', 0, 48, 48, 5, NULL, '2023-12-25 12:00:00'),
  (27, 33, 'import', 0, 52, 52, 5, NULL, '2023-12-25 12:00:00'),
  (28, 6, 'sale', 24, 2, 22, NULL, 1, '2024-01-12 11:15:00'),
  (29, 21, 'sale', 37, 1, 36, NULL, 1, '2024-01-12 11:15:00'),
  (30, 20, 'sale', 36, 2, 34, NULL, 13, '2024-01-22 15:15:00'),
  (31, 27, 'sale', 48, 1, 47, NULL, 13, '2024-01-22 15:15:00'),
  (32, 19, 'sale', 34, 1, 33, NULL, 2, '2024-02-12 12:15:00'),
  (33, 26, 'sale', 47, 2, 45, NULL, 2, '2024-02-12 12:15:00'),
  (34, 25, 'sale', 3, 1, 2, NULL, 14, '2024-02-22 16:15:00'),
  (35, 32, 'sale', 53, 2, 51, NULL, 14, '2024-02-22 16:15:00'),
  (36, 4, 'sale', 30, 2, 28, NULL, 3, '2024-03-12 13:15:00'),
  (37, 31, 'sale', 52, 1, 51, NULL, 3, '2024-03-12 13:15:00'),
  (38, 35, 'sale', 56, 2, 54, NULL, 3, '2024-03-12 13:15:00'),
  (39, 2, 'sale', 10, 1, 9, NULL, 15, '2024-03-22 17:15:00'),
  (40, 4, 'sale', 28, 2, 26, NULL, 15, '2024-03-22 17:15:00'),
  (41, 6, 'sale', 22, 2, 20, NULL, 15, '2024-03-22 17:15:00'),
  (42, 1, 'sale', 14, 2, 12, NULL, 4, '2024-04-12 14:15:00'),
  (43, 29, 'sale', 49, 1, 48, NULL, 4, '2024-04-12 14:15:00'),
  (44, 7, 'sale', 25, 2, 23, NULL, 16, '2024-04-22 10:15:00'),
  (45, 35, 'sale', 54, 1, 53, NULL, 16, '2024-04-22 10:15:00'),
  (46, 6, 'sale', 20, 1, 19, NULL, 5, '2024-05-12 15:15:00'),
  (47, 34, 'sale', 53, 2, 51, NULL, 5, '2024-05-12 15:15:00'),
  (48, 6, 'sale_return', 19, 1, 20, NULL, 5, '2024-05-12 18:15:00'),
  (49, 34, 'sale_return', 51, 2, 53, NULL, 5, '2024-05-12 18:15:00'),
  (50, 5, 'sale', 15, 2, 13, NULL, 17, '2024-05-22 11:15:00'),
  (51, 20, 'sale', 34, 1, 33, NULL, 17, '2024-05-22 11:15:00'),
  (52, 1, 'import', 12, 4, 16, 6, NULL, '2024-06-01 12:00:00'),
  (53, 2, 'import', 9, 4, 13, 6, NULL, '2024-06-01 12:00:00'),
  (54, 3, 'import', 16, 4, 20, 6, NULL, '2024-06-01 12:00:00'),
  (55, 4, 'import', 26, 4, 30, 6, NULL, '2024-06-01 12:00:00'),
  (56, 5, 'import', 13, 4, 17, 6, NULL, '2024-06-01 12:00:00'),
  (57, 4, 'sale', 30, 1, 29, NULL, 6, '2024-06-12 16:15:00'),
  (58, 19, 'sale', 33, 2, 31, NULL, 6, '2024-06-12 16:15:00'),
  (59, 23, 'sale', 9, 1, 8, NULL, 6, '2024-06-12 16:15:00'),
  (60, 18, 'sale', 32, 1, 31, NULL, 18, '2024-06-22 12:15:00'),
  (61, 25, 'sale', 2, 2, 0, NULL, 18, '2024-06-22 12:15:00'),
  (62, 29, 'sale', 48, 1, 47, NULL, 18, '2024-06-22 12:15:00'),
  (63, 4, 'sale', 29, 2, 27, NULL, 7, '2024-07-12 17:15:00'),
  (64, 24, 'sale', 7, 1, 6, NULL, 7, '2024-07-12 17:15:00'),
  (65, 22, 'sale', 40, 1, 39, NULL, 8, '2024-08-12 10:15:00'),
  (66, 29, 'sale', 47, 2, 45, NULL, 8, '2024-08-12 10:15:00'),
  (67, 3, 'sale', 20, 2, 18, NULL, 9, '2024-09-12 11:15:00'),
  (68, 27, 'sale', 47, 2, 45, NULL, 9, '2024-09-12 11:15:00'),
  (69, 34, 'sale', 53, 1, 52, NULL, 9, '2024-09-12 11:15:00'),
  (70, 4, 'sale', 27, 2, 25, NULL, 10, '2024-10-12 12:15:00'),
  (71, 32, 'sale', 51, 1, 50, NULL, 10, '2024-10-12 12:15:00'),
  (72, 7, 'sale', 23, 1, 22, NULL, 12, '2024-12-12 14:15:00'),
  (73, 22, 'sale', 39, 2, 37, NULL, 12, '2024-12-12 14:15:00'),
  (74, 26, 'sale', 45, 1, 44, NULL, 12, '2024-12-12 14:15:00'),
  (75, 4, 'sale', 25, 2, 23, NULL, 19, '2025-01-12 13:15:00'),
  (76, 30, 'sale', 46, 1, 45, NULL, 19, '2025-01-12 13:15:00'),
  (77, 1, 'sale', 16, 1, 15, NULL, 31, '2025-01-22 17:15:00'),
  (78, 4, 'sale', 23, 2, 21, NULL, 31, '2025-01-22 17:15:00'),
  (79, 28, 'sale', 48, 1, 47, NULL, 20, '2025-02-12 14:15:00'),
  (80, 35, 'sale', 53, 2, 51, NULL, 20, '2025-02-12 14:15:00'),
  (81, 6, 'sale', 20, 2, 18, NULL, 32, '2025-02-22 10:15:00'),
  (82, 34, 'sale', 52, 1, 51, NULL, 32, '2025-02-22 10:15:00'),
  (83, 17, 'import', 31, 4, 35, 7, NULL, '2025-03-01 12:00:00'),
  (84, 18, 'import', 31, 4, 35, 7, NULL, '2025-03-01 12:00:00'),
  (85, 19, 'import', 31, 4, 35, 7, NULL, '2025-03-01 12:00:00'),
  (86, 20, 'import', 33, 4, 37, 7, NULL, '2025-03-01 12:00:00'),
  (87, 21, 'import', 36, 4, 40, 7, NULL, '2025-03-01 12:00:00'),
  (88, 5, 'sale', 17, 1, 16, NULL, 21, '2025-03-12 15:15:00'),
  (89, 17, 'sale', 35, 2, 33, NULL, 21, '2025-03-12 15:15:00'),
  (90, 33, 'sale', 52, 2, 50, NULL, 21, '2025-03-12 15:15:00'),
  (91, 4, 'sale', 21, 2, 19, NULL, 33, '2025-03-22 11:15:00'),
  (92, 19, 'sale', 35, 1, 34, NULL, 33, '2025-03-22 11:15:00'),
  (93, 23, 'sale', 8, 2, 6, NULL, 33, '2025-03-22 11:15:00'),
  (94, 3, 'sale', 18, 1, 17, NULL, 22, '2025-04-12 16:15:00'),
  (95, 18, 'sale', 35, 2, 33, NULL, 22, '2025-04-12 16:15:00'),
  (96, 17, 'sale', 33, 1, 32, NULL, 34, '2025-04-22 12:15:00'),
  (97, 24, 'sale', 6, 2, 4, NULL, 34, '2025-04-22 12:15:00'),
  (98, 4, 'sale', 19, 2, 17, NULL, 35, '2025-05-22 13:15:00'),
  (99, 29, 'sale', 45, 1, 44, NULL, 35, '2025-05-22 13:15:00'),
  (100, 21, 'sale', 40, 1, 39, NULL, 24, '2025-06-12 10:15:00'),
  (101, 28, 'sale', 47, 2, 45, NULL, 24, '2025-06-12 10:15:00'),
  (102, 32, 'sale', 50, 1, 49, NULL, 24, '2025-06-12 10:15:00'),
  (103, 3, 'sale', 17, 1, 16, NULL, 36, '2025-06-22 14:15:00'),
  (104, 27, 'sale', 45, 1, 44, NULL, 36, '2025-06-22 14:15:00'),
  (105, 34, 'sale', 51, 2, 49, NULL, 36, '2025-06-22 14:15:00'),
  (106, 26, 'sale', 44, 2, 42, NULL, 25, '2025-07-12 11:15:00'),
  (107, 33, 'sale', 50, 1, 49, NULL, 25, '2025-07-12 11:15:00'),
  (108, 3, 'sale', 16, 2, 14, NULL, 26, '2025-08-12 12:15:00'),
  (109, 31, 'sale', 51, 1, 50, NULL, 26, '2025-08-12 12:15:00'),
  (110, 4, 'sale', 17, 2, 15, NULL, 27, '2025-09-12 13:15:00'),
  (111, 8, 'sale', 25, 1, 24, NULL, 27, '2025-09-12 13:15:00'),
  (112, 20, 'sale', 37, 2, 35, NULL, 27, '2025-09-12 13:15:00'),
  (113, 6, 'sale', 18, 1, 17, NULL, 28, '2025-10-12 14:15:00'),
  (114, 21, 'sale', 39, 2, 37, NULL, 28, '2025-10-12 14:15:00'),
  (115, 19, 'sale', 34, 2, 32, NULL, 29, '2025-11-12 15:15:00'),
  (116, 26, 'sale', 42, 1, 41, NULL, 29, '2025-11-12 15:15:00'),
  (117, 19, 'sale_return', 32, 2, 34, NULL, 29, '2025-11-12 18:15:00'),
  (118, 26, 'sale_return', 41, 1, 42, NULL, 29, '2025-11-12 18:15:00'),
  (119, 24, 'sale', 4, 1, 3, NULL, 30, '2025-12-12 16:15:00'),
  (120, 31, 'sale', 50, 2, 48, NULL, 30, '2025-12-12 16:15:00'),
  (121, 35, 'sale', 51, 1, 50, NULL, 30, '2025-12-12 16:15:00'),
  (122, 1, 'import', 15, 4, 19, 8, NULL, '2026-01-02 12:00:00'),
  (123, 2, 'import', 13, 4, 17, 8, NULL, '2026-01-02 12:00:00'),
  (124, 3, 'import', 14, 4, 18, 8, NULL, '2026-01-02 12:00:00'),
  (125, 4, 'import', 15, 4, 19, 8, NULL, '2026-01-02 12:00:00'),
  (126, 5, 'import', 16, 4, 20, 8, NULL, '2026-01-02 12:00:00'),
  (127, 6, 'import', 17, 4, 21, 8, NULL, '2026-01-02 12:00:00'),
  (128, 9, 'import', 0, 31, 31, 8, NULL, '2026-01-02 12:00:00'),
  (129, 10, 'import', 0, 27, 27, 8, NULL, '2026-01-02 12:00:00'),
  (130, 11, 'import', 0, 30, 30, 8, NULL, '2026-01-02 12:00:00'),
  (131, 12, 'import', 0, 30, 30, 8, NULL, '2026-01-02 12:00:00'),
  (132, 13, 'import', 0, 29, 29, 8, NULL, '2026-01-02 12:00:00'),
  (133, 14, 'import', 0, 31, 31, 8, NULL, '2026-01-02 12:00:00'),
  (134, 15, 'import', 0, 31, 31, 8, NULL, '2026-01-02 12:00:00'),
  (135, 16, 'import', 0, 36, 36, 8, NULL, '2026-01-02 12:00:00'),
  (136, 9, 'sale', 31, 1, 30, NULL, 37, '2026-01-12 15:15:00'),
  (137, 11, 'sale', 30, 2, 28, NULL, 37, '2026-01-12 15:15:00'),
  (138, 10, 'sale', 27, 2, 25, NULL, 38, '2026-02-12 16:15:00'),
  (139, 16, 'sale', 36, 1, 35, NULL, 38, '2026-02-12 16:15:00'),
  (140, 9, 'sale', 30, 2, 28, NULL, 39, '2026-03-12 17:15:00'),
  (141, 11, 'sale', 28, 1, 27, NULL, 39, '2026-03-12 17:15:00'),
  (142, 32, 'sale', 49, 2, 47, NULL, 39, '2026-03-12 17:15:00'),
  (143, 12, 'sale', 30, 2, 28, NULL, 40, '2026-04-12 10:15:00'),
  (144, 26, 'sale', 42, 1, 41, NULL, 40, '2026-04-12 10:15:00'),
  (145, 13, 'sale', 29, 1, 28, NULL, 41, '2026-05-12 11:15:00'),
  (146, 31, 'sale', 48, 2, 46, NULL, 41, '2026-05-12 11:15:00'),
  (147, 1, 'sale', 19, 1, 18, NULL, 42, '2026-07-12 12:15:00'),
  (148, 12, 'sale', 28, 1, 27, NULL, 42, '2026-07-12 12:15:00'),
  (149, 14, 'sale', 31, 2, 29, NULL, 42, '2026-07-12 12:15:00'),
  (150, 9, 'sale', 28, 2, 26, NULL, 43, '2026-09-12 13:15:00'),
  (151, 15, 'sale', 31, 1, 30, NULL, 43, '2026-09-12 13:15:00'),
  (152, 11, 'sale', 27, 1, 26, NULL, 44, '2026-10-12 14:15:00'),
  (153, 16, 'sale', 35, 2, 33, NULL, 44, '2026-10-12 14:15:00'),
  (154, 16, 'sale', 33, 2, 31, NULL, 45, '2026-11-12 15:15:00'),
  (155, 23, 'sale', 6, 1, 5, NULL, 45, '2026-11-12 15:15:00'),
  (156, 27, 'sale', 44, 2, 42, NULL, 45, '2026-11-12 15:15:00'),
  (157, 21, 'sale', 37, 1, 36, NULL, 46, '2026-12-02 16:15:00'),
  (158, 28, 'sale', 45, 2, 43, NULL, 46, '2026-12-02 16:15:00'),
  (159, 1, 'sale', 18, 2, 16, NULL, 49, '2026-12-03 11:15:00'),
  (160, 8, 'sale', 24, 1, 23, NULL, 49, '2026-12-03 11:15:00'),
  (161, 9, 'sale', 26, 2, 24, NULL, 47, '2026-12-04 17:15:00'),
  (162, 33, 'sale', 49, 1, 48, NULL, 47, '2026-12-04 17:15:00');

COMMIT;

-- KIEM TRA: moi Violations phai bang 0.
SELECT 'Employee' AS TableName,COUNT(*) AS RowCount FROM `Employee`
UNION ALL
SELECT 'Users' AS TableName,COUNT(*) AS RowCount FROM `Users`
UNION ALL
SELECT 'Address' AS TableName,COUNT(*) AS RowCount FROM `Address`
UNION ALL
SELECT 'Suppliers' AS TableName,COUNT(*) AS RowCount FROM `Suppliers`
UNION ALL
SELECT 'Books' AS TableName,COUNT(*) AS RowCount FROM `Books`
UNION ALL
SELECT 'Category' AS TableName,COUNT(*) AS RowCount FROM `Category`
UNION ALL
SELECT 'Book_Category' AS TableName,COUNT(*) AS RowCount FROM `Book_Category`
UNION ALL
SELECT 'Carts' AS TableName,COUNT(*) AS RowCount FROM `Carts`
UNION ALL
SELECT 'CartDetail' AS TableName,COUNT(*) AS RowCount FROM `CartDetail`
UNION ALL
SELECT 'Payments' AS TableName,COUNT(*) AS RowCount FROM `Payments`
UNION ALL
SELECT 'Promotions' AS TableName,COUNT(*) AS RowCount FROM `Promotions`
UNION ALL
SELECT 'BillBasedPromotion' AS TableName,COUNT(*) AS RowCount FROM `BillBasedPromotion`
UNION ALL
SELECT 'VoucherPromotion' AS TableName,COUNT(*) AS RowCount FROM `VoucherPromotion`
UNION ALL
SELECT 'ProductPromotion' AS TableName,COUNT(*) AS RowCount FROM `ProductPromotion`
UNION ALL
SELECT 'ShippingMethod' AS TableName,COUNT(*) AS RowCount FROM `ShippingMethod`
UNION ALL
SELECT 'Order' AS TableName,COUNT(*) AS RowCount FROM `Order`
UNION ALL
SELECT 'OrderDetail' AS TableName,COUNT(*) AS RowCount FROM `OrderDetail`
UNION ALL
SELECT 'GoodsReceivedNote' AS TableName,COUNT(*) AS RowCount FROM `GoodsReceivedNote`
UNION ALL
SELECT 'GRN_Detail' AS TableName,COUNT(*) AS RowCount FROM `GRN_Detail`
UNION ALL
SELECT 'InventoryTransaction' AS TableName,COUNT(*) AS RowCount FROM `InventoryTransaction`;

SELECT 'Order_SubTotal' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o LEFT JOIN (SELECT OrderID,SUM(Quantity*UnitPrice) s FROM OrderDetail GROUP BY OrderID) d ON d.OrderID=o.OrderID WHERE d.s IS NULL OR ABS(o.SubTotal-d.s)>0.01) AS violations
UNION ALL
SELECT 'Order_Address_Owner' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN Address a ON a.AddressID=o.AddressID WHERE a.UserID<>o.UserID) AS violations
UNION ALL
SELECT 'Order_Promotion_Window' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN Promotions p ON p.PromotionID=o.AppliedPromotionID WHERE o.CreateAt<p.StartDate OR o.CreateAt>p.FinishDate) AS violations
UNION ALL
SELECT 'Order_Bill_Discount' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN BillBasedPromotion p ON p.PromotionID=o.AppliedPromotionID WHERE o.SubTotal<p.MinOrderAmount OR ABS(o.DiscountAmount-ROUND(o.SubTotal*p.DiscountPercent/100,2))>0.01) AS violations
UNION ALL
SELECT 'Order_Voucher_Discount' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN VoucherPromotion p ON p.PromotionID=o.AppliedPromotionID WHERE ABS(o.DiscountAmount-ROUND(o.SubTotal*p.DiscountPercent/100,2))>0.01) AS violations
UNION ALL
SELECT 'Order_Product_UnitPrice' AS CheckName,COUNT(*) AS Violations FROM (SELECT d.OrderDetailID FROM OrderDetail d JOIN `Order` o ON o.OrderID=d.OrderID LEFT JOIN ProductPromotion p ON p.PromotionID=o.AppliedPromotionID AND p.BookID=d.BookID WHERE ABS(d.UnitPrice-ROUND(d.SalePrice*(1-COALESCE(p.DiscountPercent,0)/100.0),2))>0.01) AS violations
UNION ALL
SELECT 'Order_No_Double_Discount' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o LEFT JOIN Promotions p ON p.PromotionID=o.AppliedPromotionID WHERE (p.PromotionType='product' OR p.PromotionID IS NULL) AND o.DiscountAmount<>0) AS violations
UNION ALL
SELECT 'GRN_Totals' AS CheckName,COUNT(*) AS Violations FROM (SELECT g.GRNID FROM GoodsReceivedNote g LEFT JOIN (SELECT GRNID,SUM(Quantity*PurchaseCost) s,SUM(ROUND(Quantity*PurchaseCost*(1-DiscountRate/100.0),2)) f FROM GRN_Detail GROUP BY GRNID) d ON d.GRNID=g.GRNID WHERE d.s IS NULL OR ABS(g.SubTotal-d.s)>0.01 OR ABS(g.FinalAmount-d.f)>0.01) AS violations
UNION ALL
SELECT 'Inventory_Continuity' AS CheckName,COUNT(*) AS Violations FROM (SELECT InventoryTransactionID FROM (SELECT InventoryTransactionID,OldValue,COALESCE(LAG(NewValue,1) OVER (PARTITION BY BookID ORDER BY CreateAt,InventoryTransactionID),0) previous FROM InventoryTransaction) t WHERE OldValue<>previous) AS violations
UNION ALL
SELECT 'Inventory_Stock' AS CheckName,COUNT(*) AS Violations FROM (SELECT b.BookID FROM Books b LEFT JOIN (SELECT BookID,SUM(CASE WHEN TransactionType='sale' THEN -Quantity ELSE Quantity END) s FROM InventoryTransaction GROUP BY BookID) t ON t.BookID=b.BookID WHERE b.StockQuantity<>COALESCE(t.s,0)) AS violations
UNION ALL
SELECT 'Inventory_Import_Source' AS CheckName,COUNT(*) AS Violations FROM (SELECT t.InventoryTransactionID FROM InventoryTransaction t JOIN GoodsReceivedNote g ON g.GRNID=t.GRNID LEFT JOIN GRN_Detail d ON d.GRNID=t.GRNID AND d.BookID=t.BookID WHERE t.TransactionType='import' AND (g.Status<>'Completed' OR t.CreateAt<>g.CompletedDate OR d.GRNDetailID IS NULL OR t.Quantity<>d.Quantity)) AS violations
UNION ALL
SELECT 'Inventory_Sale_Source' AS CheckName,COUNT(*) AS Violations FROM (SELECT t.InventoryTransactionID FROM InventoryTransaction t JOIN `Order` o ON o.OrderID=t.OrderID LEFT JOIN OrderDetail d ON d.OrderID=t.OrderID AND d.BookID=t.BookID WHERE t.TransactionType IN ('sale','sale_return') AND (d.OrderDetailID IS NULL OR t.Quantity<>d.Quantity OR t.CreateAt<o.CreateAt OR o.Status='Processing' OR (t.TransactionType='sale_return' AND o.Status<>'Cancelled'))) AS violations
UNION ALL
SELECT 'Promotion_Subtype' AS CheckName,COUNT(*) AS Violations FROM (SELECT p.PromotionID FROM Promotions p LEFT JOIN BillBasedPromotion b ON b.PromotionID=p.PromotionID LEFT JOIN VoucherPromotion v ON v.PromotionID=p.PromotionID LEFT JOIN ProductPromotion d ON d.PromotionID=p.PromotionID WHERE (p.PromotionType='bill' AND b.PromotionID IS NULL) OR (p.PromotionType='voucher' AND v.PromotionID IS NULL) OR (p.PromotionType='product' AND d.PromotionID IS NULL)) AS violations
UNION ALL
SELECT 'Default_Address' AS CheckName,COUNT(*) AS Violations FROM (SELECT u.UserID FROM Users u LEFT JOIN Address a ON a.UserID=u.UserID GROUP BY u.UserID HAVING SUM(CASE WHEN a.IsDefault=1 THEN 1 ELSE 0 END)<>1) AS violations
UNION ALL
SELECT 'Payment_Status' AS CheckName,COUNT(*) AS Violations FROM (SELECT OrderID FROM `Order` WHERE (Status='Completed' AND PaymentStatus<>'Paid') OR (PaymentStatus='Refunded' AND Status<>'Cancelled') OR (Status='Cancelled' AND PaymentStatus='Paid')) AS violations
UNION ALL
SELECT 'Order_Publication_Year' AS CheckName,COUNT(*) AS Violations FROM (SELECT d.OrderDetailID FROM OrderDetail d JOIN Books b ON b.BookID=d.BookID JOIN `Order` o ON o.OrderID=d.OrderID WHERE b.PublicationYear>CAST(SUBSTR(o.CreateAt,1,4) AS UNSIGNED)) AS violations
UNION ALL
SELECT 'Shipping_Fee' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN ShippingMethod m ON m.ShippingMethodID=o.ShippingMethodID WHERE ABS(o.ShippingFee-CASE WHEN m.FreeShipThreshold IS NOT NULL AND o.SubTotal-o.DiscountAmount>=m.FreeShipThreshold THEN 0 ELSE m.Fee END)>0.01) AS violations
UNION ALL
SELECT 'Shipping_Required' AS CheckName,COUNT(*) AS Violations FROM (SELECT OrderID FROM `Order` WHERE ShippingMethodID IS NULL) AS violations
UNION ALL
SELECT 'Shipping_Inactive_Current' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN ShippingMethod m ON m.ShippingMethodID=o.ShippingMethodID WHERE m.IsActive=0 AND o.CreateAt>='2025-07-01 00:00:00') AS violations
UNION ALL
SELECT 'Address_Snapshot' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN Address a ON a.AddressID=o.AddressID WHERE o.ReceiverName<>a.ReceiverName OR o.ReceiverPhone<>a.ReceiverPhone OR o.ShippingAddress<>CONCAT_WS(', ',a.DetailAddress,NULLIF(a.District,''),a.Province)) AS violations
UNION ALL
SELECT 'Address_Era' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN Address a ON a.AddressID=o.AddressID WHERE (o.CreateAt<'2025-07-01 00:00:00' AND a.District='') OR (o.CreateAt>='2025-07-01 00:00:00' AND a.District<>'')) AS violations
UNION ALL
SELECT 'Employee_Locked_Assignment' AS CheckName,COUNT(*) AS Violations FROM (SELECT o.OrderID FROM `Order` o JOIN Employee e ON e.EmployeeID=o.EmployeeID WHERE e.Status='Lock') AS violations
UNION ALL
SELECT 'Book_Category_Coverage' AS CheckName,COUNT(*) AS Violations FROM (SELECT b.BookID FROM Books b LEFT JOIN Book_Category c ON c.BookID=b.BookID WHERE c.BookID IS NULL) AS violations
UNION ALL
SELECT 'Inventory_Sale_Coverage' AS CheckName,COUNT(*) AS Violations FROM (SELECT d.OrderDetailID FROM OrderDetail d JOIN `Order` o ON o.OrderID=d.OrderID LEFT JOIN (SELECT OrderID,BookID,SUM(CASE WHEN TransactionType='sale' THEN Quantity ELSE 0 END) sold,SUM(CASE WHEN TransactionType='sale_return' THEN Quantity ELSE 0 END) returned FROM InventoryTransaction GROUP BY OrderID,BookID) t ON t.OrderID=d.OrderID AND t.BookID=d.BookID WHERE (o.Status IN ('Completed','Shipping','Confirmed') AND (COALESCE(t.sold,0)<>d.Quantity OR COALESCE(t.returned,0)<>0)) OR (o.Status='Cancelled' AND o.PaymentStatus='Refunded' AND (COALESCE(t.sold,0)<>d.Quantity OR COALESCE(t.returned,0)<>d.Quantity)) OR ((o.Status='Processing' OR (o.Status='Cancelled' AND o.PaymentStatus='Unpaid')) AND (COALESCE(t.sold,0)<>0 OR COALESCE(t.returned,0)<>0))) AS violations
UNION ALL
SELECT 'Inventory_Import_Coverage' AS CheckName,COUNT(*) AS Violations FROM (SELECT d.GRNDetailID FROM GRN_Detail d JOIN GoodsReceivedNote g ON g.GRNID=d.GRNID LEFT JOIN (SELECT GRNID,BookID,SUM(Quantity) n FROM InventoryTransaction WHERE TransactionType='import' GROUP BY GRNID,BookID) t ON t.GRNID=d.GRNID AND t.BookID=d.BookID WHERE (g.Status='Completed' AND COALESCE(t.n,0)<>d.Quantity) OR (g.Status='Draft' AND COALESCE(t.n,0)<>0)) AS violations
UNION ALL
SELECT 'Cart_Stock_Visibility' AS CheckName,COUNT(*) AS Violations FROM (SELECT c.CartDetailID FROM CartDetail c JOIN Books b ON b.BookID=c.BookID WHERE b.Status<>'show' OR c.Quantity>b.StockQuantity) AS violations;
