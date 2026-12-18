-- ============================================================================
-- CoffeeShopDb - SQL Server Script (Port tu coffee (pc).sql ban goc)
-- Chay F5 trong SQL Server Management Studio (SSMS)
-- ============================================================================

USE master;
GO

IF DB_ID(N'CoffeeShopDb') IS NOT NULL
BEGIN
    ALTER DATABASE [CoffeeShopDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [CoffeeShopDb];
END
GO

CREATE DATABASE [CoffeeShopDb];
GO

USE [CoffeeShopDb];
GO

-- 1. categories (Danh muc san pham)
CREATE TABLE dbo.categories (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL
);
GO

-- 2. products (San pham / Thuc don)
CREATE TABLE dbo.products (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NOT NULL,
    price DECIMAL(18,0) NOT NULL DEFAULT 0,
    category_id INT NOT NULL,
    image_url NVARCHAR(255) NULL DEFAULT N'',
    is_active BIT NOT NULL DEFAULT 1,
    status BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_products_categories FOREIGN KEY (category_id) REFERENCES dbo.categories(id)
);
GO

-- 3. ingredients (Kho nguyen lieu)
CREATE TABLE dbo.ingredients (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL,
    unit NVARCHAR(20) NOT NULL,
    quantity DECIMAL(18,2) NOT NULL DEFAULT 0,
    min_quantity DECIMAL(18,2) NOT NULL DEFAULT 10,
    last_updated DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 4. recipes (Cong thuc mon an / do uong)
CREATE TABLE dbo.recipes (
    id INT IDENTITY(1,1) PRIMARY KEY,
    product_id INT NOT NULL,
    ingredient_id INT NOT NULL,
    quantity_required DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_recipes_products FOREIGN KEY (product_id) REFERENCES dbo.products(id) ON DELETE CASCADE,
    CONSTRAINT FK_recipes_ingredients FOREIGN KEY (ingredient_id) REFERENCES dbo.ingredients(id)
);
GO

-- 5. users (Tai khoan he thong - mat khau ro cho do an sinh vien)
CREATE TABLE dbo.users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    fullname NVARCHAR(100) NOT NULL,
    username NVARCHAR(50) NOT NULL UNIQUE,
    password NVARCHAR(100) NOT NULL,
    role NVARCHAR(20) NOT NULL DEFAULT N'staff', -- 'admin', 'staff', 'wh-staff'
    status BIT NOT NULL DEFAULT 1,
    status_work BIT NOT NULL DEFAULT 0,
    created_at DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 6. inventory_log (Nhat ky nhap / xuat kho)
CREATE TABLE dbo.inventory_log (
    id INT IDENTITY(1,1) PRIMARY KEY,
    ingredient_id INT NOT NULL,
    type NVARCHAR(20) NOT NULL, -- 'import' hoac 'export'
    quantity DECIMAL(18,2) NOT NULL,
    cost DECIMAL(18,0) NOT NULL DEFAULT 0,
    note NVARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    user_id INT NULL,
    CONSTRAINT FK_inventory_log_ingredients FOREIGN KEY (ingredient_id) REFERENCES dbo.ingredients(id),
    CONSTRAINT FK_inventory_log_users FOREIGN KEY (user_id) REFERENCES dbo.users(id)
);
GO

-- 7. vouchers (Ma giam gia)
CREATE TABLE dbo.vouchers (
    id INT IDENTITY(1,1) PRIMARY KEY,
    code NVARCHAR(50) NOT NULL UNIQUE,
    discount_percent INT NOT NULL DEFAULT 0,
    description NVARCHAR(255) NULL,
    created_at DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 8. work_schedules (Lich phan ca lam viec)
CREATE TABLE dbo.work_schedules (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    shift_date DATE NOT NULL,
    shift_type NVARCHAR(20) NOT NULL, -- 'morning', 'afternoon', 'evening'
    created_at DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_work_schedules_users FOREIGN KEY (user_id) REFERENCES dbo.users(id)
);
GO

-- 9. work_sessions (Ca lam viec / Mo ca - Chot ca)
CREATE TABLE dbo.work_sessions (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    start_time DATETIME NOT NULL DEFAULT GETDATE(),
    end_time DATETIME NULL,
    start_cash DECIMAL(18,0) NOT NULL DEFAULT 0,
    end_cash DECIMAL(18,0) NOT NULL DEFAULT 0,
    total_sales DECIMAL(18,0) NOT NULL DEFAULT 0,
    note NVARCHAR(500) NULL,
    status NVARCHAR(20) NOT NULL DEFAULT N'open', -- 'open' hoac 'closed'
    CONSTRAINT FK_work_sessions_users FOREIGN KEY (user_id) REFERENCES dbo.users(id)
);
GO

-- 10. orders (Hoa don)
CREATE TABLE dbo.orders (
    id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    order_date DATETIME NOT NULL DEFAULT GETDATE(),
    total_price DECIMAL(18,0) NOT NULL DEFAULT 0,
    payment_method NVARCHAR(50) NOT NULL DEFAULT N'cash', -- 'cash' hoac 'transfer'
    status NVARCHAR(50) NOT NULL DEFAULT N'paid', -- 'paid' hoac 'cancelled'
    session_id INT NULL,
    voucher_code NVARCHAR(50) NULL,
    discount_percent DECIMAL(5,2) NOT NULL DEFAULT 0,
    final_amount DECIMAL(18,0) NOT NULL DEFAULT 0,
    CONSTRAINT FK_orders_users FOREIGN KEY (user_id) REFERENCES dbo.users(id),
    CONSTRAINT FK_orders_sessions FOREIGN KEY (session_id) REFERENCES dbo.work_sessions(id)
);
GO

-- 11. order_items (Chi tiet hoa don)
CREATE TABLE dbo.order_items (
    id INT IDENTITY(1,1) PRIMARY KEY,
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    note NVARCHAR(255) NULL,
    CONSTRAINT FK_order_items_orders FOREIGN KEY (order_id) REFERENCES dbo.orders(id) ON DELETE CASCADE,
    CONSTRAINT FK_order_items_products FOREIGN KEY (product_id) REFERENCES dbo.products(id)
);
GO

-- ============================================================================
-- DU LIEU MAU (SEED DATA)
-- ============================================================================

INSERT INTO dbo.users (fullname, username, password, role, status, status_work) VALUES
(N'Quản trị viên', N'admin', N'123456', N'admin', 1, 1),
(N'Nhân viên Thu ngân', N'staff', N'123456', N'staff', 1, 1),
(N'Nhân viên Thủ kho', N'thukho', N'123456', N'wh-staff', 1, 1);
GO

INSERT INTO dbo.categories (name) VALUES
(N'Đồ uống'),
(N'Đồ ăn');
GO

INSERT INTO dbo.products (name, price, category_id, image_url, is_active, status) VALUES
(N'Cà phê Đen', 25000, 1, N'', 1, 1),
(N'Cà phê Sữa', 29000, 1, N'', 1, 1),
(N'Cà phê Muối', 35000, 1, N'', 1, 1),
(N'Latte Đá', 42000, 1, N'', 1, 1),
(N'Trà Đào Cam Sả', 45000, 1, N'', 1, 1),
(N'Nước Ép Cam', 38000, 1, N'', 1, 1),
(N'Sinh Tố Bơ', 48000, 1, N'', 1, 1),
(N'Bánh Mousse Chanh Leo', 35000, 2, N'', 1, 1),
(N'Bánh Mì Bơ Tỏi', 32000, 2, N'', 1, 1),
(N'Bánh Muffin Chocolate', 30000, 2, N'', 1, 1),
(N'Khoai Tây Chiên', 45000, 2, N'', 1, 1),
(N'Bánh Tiramisu', 38000, 2, N'', 1, 1);
GO

INSERT INTO dbo.ingredients (name, unit, quantity, min_quantity) VALUES
(N'Hạt Cà phê', N'g', 5000, 500),
(N'Sữa tươi', N'ml', 10000, 1000),
(N'Sữa đặc', N'ml', 3000, 300),
(N'Trà túi lọc (Đào)', N'túi', 200, 30),
(N'Cam tươi', N'quả', 100, 15),
(N'Bơ sáp', N'g', 3000, 400),
(N'Bột mì', N'g', 5000, 500),
(N'Bánh mì ổ', N'ổ', 50, 10),
(N'Chocolate', N'g', 2000, 200),
(N'Khoai tây đông lạnh', N'g', 5000, 500);
GO

-- Cong thuc tru kho co ban
INSERT INTO dbo.recipes (product_id, ingredient_id, quantity_required) VALUES
(1, 1, 20),   -- Ca phe Den: 20g Hat Ca phe
(2, 1, 20),   -- Ca phe Sua: 20g Hat Ca phe
(2, 3, 30),   -- Ca phe Sua: 30ml Sua dac
(3, 1, 20),   -- Ca phe Muoi: 20g Hat Ca phe
(3, 2, 50),   -- Ca phe Muoi: 50ml Sua tuoi
(4, 1, 20),   -- Latte Da: 20g Hat Ca phe
(4, 2, 150),  -- Latte Da: 150ml Sua tuoi
(5, 4, 1),    -- Tra Dao Cam Sa: 1 tui tra
(5, 5, 0.5),  -- Tra Dao Cam Sa: 0.5 qua cam
(6, 5, 2),    -- Nuoc Ep Cam: 2 qua cam
(7, 6, 150),  -- Sinh To Bo: 150g Bo sap
(7, 3, 30),   -- Sinh To Bo: 30ml Sua dac
(8, 7, 50),   -- Banh Mousse: 50g Bot mi
(8, 2, 100),  -- Banh Mousse: 100ml Sua tuoi
(9, 8, 1),    -- Banh Mi Bo Toi: 1 o banh mi
(10, 7, 100), -- Banh Muffin: 100g Bot mi
(10, 9, 30),  -- Banh Muffin: 30g Chocolate
(11, 10, 200),-- Khoai Tay Chien: 200g Khoai tay
(12, 7, 50),  -- Banh Tiramisu: 50g Bot mi
(12, 1, 20);  -- Banh Tiramisu: 20g Hat Ca phe
GO

INSERT INTO dbo.vouchers (code, discount_percent, description) VALUES
(N'WELCOME', 10, N'Giảm 10% cho khách hàng mới'),
(N'VIP20', 20, N'Giảm 20% cho khách hàng thân thiết');
GO

-- Lich phan ca mau hom nay cho staff
INSERT INTO dbo.work_schedules (user_id, shift_date, shift_type) VALUES
(2, CAST(GETDATE() AS DATE), N'morning'),
(2, CAST(GETDATE() AS DATE), N'afternoon'),
(2, CAST(GETDATE() AS DATE), N'evening');
GO

PRINT N'Khoi tao thanh cong co so du lieu CoffeeShopDb!';
GO
