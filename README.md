# Nguyễn Văn Coffee — WinForms (.NET Framework 4.7.2 + SQL Server ADO.NET)

Phần mềm quản lý quán cà phê **Nguyễn Văn Coffee** viết bằng **C# WinForms `.NET Framework 4.7.2`** (kéo thả chuẩn Visual Studio Designer, chỉnh thuộc tính qua Properties) kết nối **SQL Server** bằng **ADO.NET thuần** (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataTable`).

## Cấu trúc thư mục (Khớp với bản gốc `namnguyen0503/coffee`)
- `database/CoffeeShopDb_Simple.sql` — Script SQL Server tạo mới `CoffeeShopDb` gồm 11 bảng gốc và dữ liệu mẫu.
- `CoffeeShopWinForms/` — 1 Project WinForms duy nhất (0 gói NuGet ngoài):
  - `frmLogin.cs`, `frmIndex.cs` — Đăng nhập & Cổng chọn phân hệ của Admin.
  - `includes/` — `DbConnection.cs` (chuỗi kết nối + `PhienDangNhap`), `Config.cs`.
  - `core/` — `SessionManager.cs` (mở ca, chốt ca, tính doanh thu ca).
  - `pos/` — Phân hệ Nhân viên bán hàng (Staff): `frmPosDashboard`, `frmPosMenu`, `frmPosHistory`, `frmOrderDetail`, `frmShift`.
  - `warehouse/` — Phân hệ Thủ kho: `frmWarehouse`, `frmWarehouseHistory`.
  - `admin/` — Phân hệ Quản trị: `frmAdminIndex`, `frmAdminMenu`, `frmAdminOrders`, `frmAdminVouchers`, `frmAdminCashFlow`, `frmAdminSchedules`, `frmAdminUsers`, `frmAdminReports`.

## Hướng dẫn chạy
1. **Khởi tạo CSDL:** Mở `database/CoffeeShopDb_Simple.sql` trong SQL Server Management Studio (SSMS) và nhấn **Execute (`F5`)**.
2. **Cấu hình chuỗi kết nối:** Mở `CoffeeShopWinForms/App.config`, chỉnh `Data Source` cho khớp SQL Server máy bạn (mặc định đang là `Data Source=.`).
3. **Chạy ứng dụng:** Mở `CoffeeShop.sln` bằng Visual Studio 2019/2022/2026 và nhấn **`F5`**.

## Tài khoản mặc định (mật khẩu: `123456`)
| Vai trò | Tên đăng nhập | Mật khẩu | Màn hình vào thẳng |
|---|---|---|---|
| Quản trị (`admin`) | `admin` | `123456` | `frmIndex` (chọn POS / Kho / Admin) |
| Thu ngân (`staff`) | `staff` | `123456` | `pos/frmPosDashboard` |
| Thủ kho (`wh-staff`) | `thukho` | `123456` | `warehouse/frmWarehouse` |

*(Ghi chú: Bản kiến trúc 4 tầng `.NET 8` cũ vẫn được lưu nguyên vẹn tại nhánh git `backup/enterprise-net8`.)*
