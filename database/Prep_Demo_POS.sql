-- ============================================================================
-- Prep_Demo_POS.sql
-- Chay SAU KHI da chay F5 file database/CoffeeShopDb_Simple.sql
-- Muc dich: Tao san tinh huong "ca cu bi quen chot" + 1 nguyen lieu sap het
-- de quay video doc lap cho phan includes / frmLogin / core / pos
-- ============================================================================

USE [CoffeeShopDb];
GO

-- 1. Tao 1 ca lam viec (work_sessions) cua Admin (user_id = 1) mo tu 2 tieng truoc nhung QUEN CHOT
-- Khi 'staff' vao Mo ca, he thong se tu phat hien ca #1 nay va hien canh bao tu dong chot ca cu
INSERT INTO dbo.work_sessions (user_id, start_time, start_cash, end_cash, total_sales, status)
VALUES (1, DATEADD(HOUR, -2, GETDATE()), 500000, 0, 0, N'open');
GO

-- 2. Ha ton kho "Banh mi o" (id = 8) xuong 8 (min_quantity = 10)
-- De bang "Canh bao nguyen lieu sap het" tren frmPosDashboard co san 1 dong minh hoa thuc te
UPDATE dbo.ingredients
SET quantity = 8, last_updated = GETDATE()
WHERE id = 8;
GO

PRINT N'Da chuan bi xong du lieu demo cho phan POS & Dong/Mo ca tu dong!';
GO

-- ============================================================================
-- CAU TRUY VAN KIEM CHUNG NHANH (Copy sang 1 tab rieng trong SSMS khi quay video)
-- ============================================================================
/*
-- Kiem tra trang thai ca lam viec (chay sau Canh 3 Mo ca & Canh 7 Chot ca)
SELECT id, user_id, start_time, end_time, start_cash, end_cash, total_sales, status, note
FROM dbo.work_sessions
ORDER BY id DESC;

-- Kiem tra ton kho nguyen lieu bi tru tu dong theo cong thuc (chay sau Canh 5 Thanh toan)
SELECT id, name, quantity, min_quantity, unit, last_updated
FROM dbo.ingredients
WHERE id IN (1, 2, 3, 4, 5, 7, 8)
ORDER BY id;
*/
