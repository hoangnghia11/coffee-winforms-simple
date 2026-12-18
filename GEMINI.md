# GEMINI.md — Quy chuẩn dự án Nguyễn Văn Coffee (WinForms .NET Framework 4.7.2)

Tài liệu này là **luật bắt buộc** cho mọi agent / subagent làm việc trên repository này.

---

## 1. Mục tiêu & Kiến trúc tổng thể

- **Tên dự án:** Quản lý Quán Cà Phê **Nguyễn Văn Coffee**
- **Nền tảng:** **1 Project WinForms `.NET Framework 4.7.2` duy nhất** (`CoffeeShopWinForms.csproj` định dạng MSBuild `ToolsVersion="15.0"` cổ điển, **0 gói NuGet ngoài**, chỉ dùng thư viện có sẵn của .NET Framework: `System`, `System.Configuration`, `System.Data`, `System.Drawing`, `System.Windows.Forms`).
- **CSDL:** Microsoft SQL Server, truy vấn bằng **ADO.NET thuần** (`System.Data.SqlClient`: `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataTable`, `SqlTransaction`).
- **Phong cách tham chiếu:** Giống hệt 2 bài mẫu `baiontap1` và `QLBN_MaSV_02` — tối giản, dễ đọc, dễ sửa trực tiếp khi giảng viên hỏi bảo vệ.
- **Namespace dùng chung toàn project:** `CoffeeShopWinForms` (mọi Form ở mọi thư mục con đều khai báo `namespace CoffeeShopWinForms` để gọi nhau trực tiếp mà không cần thêm `using`).

---

## 2. Cây thư mục chuẩn (Khớp 1-1 với bản PHP gốc `namnguyen0503/coffee`)

```text
coffee-winforms/
├── CoffeeShop.sln
├── GEMINI.md
├── README.md
├── database/
│   └── CoffeeShopDb_Simple.sql         # 11 bảng gốc + dữ liệu mẫu (mật khẩu rõ '123456')
├── docs/                               # Báo cáo & slide — KHÔNG ĐỤNG TỚI nếu không được yêu cầu
└── CoffeeShopWinForms/
    ├── CoffeeShopWinForms.csproj
    ├── App.config                      # <connectionStrings> cấu hình SQL Server duy nhất
    ├── Program.cs
    ├── frmLogin.cs (.Designer.cs, .resx)
    ├── frmIndex.cs (.Designer.cs, .resx)
    ├── includes/
    │   ├── DbConnection.cs             # ConnStr + lớp tĩnh PhienDangNhap
    │   └── Config.cs                   # Tên quán, địa chỉ
    ├── core/
    │   └── SessionManager.cs           # Lấy ca đang mở, Mở ca, Chốt ca
    ├── pos/                            # === PHẦN STAFF ===
    │   ├── frmPosDashboard.cs (.Designer.cs, .resx)
    │   ├── frmPosMenu.cs (.Designer.cs, .resx)
    │   ├── frmPosHistory.cs (.Designer.cs, .resx)
    │   ├── frmOrderDetail.cs (.Designer.cs, .resx)
    │   └── frmShift.cs (.Designer.cs, .resx)
    ├── warehouse/                      # === PHẦN THỦ KHO ===
    │   ├── frmWarehouse.cs (.Designer.cs, .resx)
    │   └── frmWarehouseHistory.cs (.Designer.cs, .resx)
    ├── admin/                          # === PHẦN ADMIN ===
    │   ├── frmAdminIndex.cs (.Designer.cs, .resx)
    │   ├── frmAdminMenu.cs (.Designer.cs, .resx)
    │   ├── frmAdminOrders.cs (.Designer.cs, .resx)
    │   ├── frmAdminVouchers.cs (.Designer.cs, .resx)
    │   ├── frmAdminCashFlow.cs (.Designer.cs, .resx)
    │   ├── frmAdminSchedules.cs (.Designer.cs, .resx)
    │   ├── frmAdminUsers.cs (.Designer.cs, .resx)
    │   └── frmAdminReports.cs (.Designer.cs, .resx)
    ├── assets/
    └── Properties/
        ├── AssemblyInfo.cs
        ├── Resources.resx / Resources.Designer.cs
        └── Settings.settings / Settings.Designer.cs
```

---

## 3. Quy tắc BẮT BUỘC về Giao diện, Designer & Properties

1. **Mỗi màn hình là 1 Form phẳng độc lập** (`*.cs` + `*.Designer.cs` + `*.resx`), khai báo đủ `<SubType>Form</SubType>` và `<DependentUpon>` trong `CoffeeShopWinForms.csproj`.
2. **TUYỆT ĐỐI KHÔNG chồng lấn control:**
   - Cấm dùng `UserControl`, cấm tạo `Panel` ẩn/hiện chồng nhau, cấm tạo control động bằng code trong `*.cs`.
   - Mọi control cùng cấp (trong Form hoặc cùng `GroupBox`) phải có tọa độ `Location` và `Size` tách biệt rõ ràng, cách nhau tối thiểu 6–10px.
3. **100% thuộc tính giao diện & sự kiện đặt trong `*.Designer.cs` (chỉnh qua cửa sổ Properties của Visual Studio):**
   - Trong `*.Designer.cs` phải khai báo đầy đủ: `Location`, `Size`, `Text`, `TabIndex`, `FormBorderStyle = FixedSingle`, `MaximizeBox = false`, `StartPosition = CenterScreen`, `AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F)`, `AutoScaleMode = Font`, `UseVisualStyleBackColor = true`, `ReadOnly`, `UseSystemPasswordChar`, `DropDownStyle = DropDownList`, `Items` cố định (như `"Tiền mặt"`, `"Chuyển khoản"`), `DateTimePicker.Format = Custom` + `CustomFormat = "dd/MM/yyyy"`, `AllowUserToAddRows = false`, `SelectionMode = FullRowSelect`, `AutoSizeColumnsMode = Fill`, `Minimum`/`Maximum`/`Value` của `NumericUpDown`, và **toàn bộ `+= new System.EventHandler(...)` / `+= new System.Windows.Forms.DataGridViewCellEventHandler(...)`**.
   - **TRONG `*.cs` CẤM HARDCODE THUỘC TÍNH GIAO DIỆN:** Không viết `Location`, `Size`, `Font`, `BackColor`, `ForeColor`, `Dock`, `Anchor`, `Format`, `CustomFormat`, `ReadOnly`, `DropDownStyle`, `Controls.Add(...)`, `btn.Click += ...`, hay custom `Paint` trong file `*.cs`.
   - Giao diện WinForms mặc định tối giản, KHÔNG tô màu lòe loẹt, KHÔNG custom theme.
4. **Đặt tên control tiếng Việt nhất quán:**
   - `txt...` (`TextBox`), `cbo...` (`ComboBox`), `dtp...` (`DateTimePicker`), `num...` (`NumericUpDown`), `chk...` (`CheckBox`), `rb...` (`RadioButton`), `btn...` (`Button`), `lbl...` (`Label`), `dgv...` (`DataGridView`), `grp...` (`GroupBox`), `statusStrip1`/`lblTrangThai` (`StatusStrip`).

---

## 4. Quy tắc BẮT BUỘC về Cú pháp C# & ADO.NET (Cực đơn giản, cấm cao siêu)

1. **Chỉ dùng thư viện cơ bản:**
   ```csharp
   using System;
   using System.Data;
   using System.Data.SqlClient;
   using System.Windows.Forms;
   ```
2. **Chỉ dùng cú pháp C# nền tảng (giống `QLBN_MaSV_02` & `baiontap1`):**
   - Khai báo biến ghi rõ kiểu: `string`, `int`, `decimal`, `double`, `bool`, `DateTime`, `DataTable`, `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction`.
   - Cấu trúc điều khiển đơn giản: `if / else`, `for`, `foreach`, `try / catch (Exception ex)`, `MessageBox.Show(...)`, `int.TryParse`, `decimal.TryParse`.
   - Truy vấn SQL tham số hóa bằng `@param`:
     ```csharp
     using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
     {
         using (SqlCommand cmd = new SqlCommand(sql, conn))
         {
             cmd.Parameters.AddWithValue("@Ten", "%" + txtTim.Text.Trim() + "%");
             using (SqlDataAdapter da = new SqlDataAdapter(cmd))
             {
                 DataTable dt = new DataTable();
                 da.Fill(dt);
                 dgvDanhSach.DataSource = dt;
             }
         }
     }
     ```
3. **CẤM TUYỆT ĐỐI (nếu xuất hiện là vi phạm quy chuẩn):**
   - `async`, `await`, `Task`
   - Entity Framework Core (`DbContext`), Dependency Injection (`IServiceProvider`), Repository/Service/DTO/Interface
   - `BCrypt`, `sp_getapplock`, `RegisterId` đa két, đổi đa hồ sơ
   - Lambda `=>` (kể cả expression-bodied methods hay event lambda `(_, _) =>`)
   - LINQ mở rộng (`.Select()`, `.Where()`, `.FirstOrDefault()`, `.ToList()`, `.Sum()`, `.Any()`)
   - `record`, pattern matching `is { }`, `switch` expression, `nullable` annotation (`string?`, `null!`)
   - `var` lạm dụng (luôn ghi rõ kiểu biến)

---

## 5. Lược đồ 11 bảng SQL (`database/CoffeeShopDb_Simple.sql`)

Mọi câu SQL trong C# PHẢI khớp chính xác tên bảng và tên cột dưới đây:

1. **`categories`**: `id` (INT PK IDENTITY), `name` (NVARCHAR(255))
2. **`products`**: `id` (INT PK IDENTITY), `name` (NVARCHAR(255)), `price` (DECIMAL(18,0)), `category_id` (INT FK), `image_url` (NVARCHAR(255)), `is_active` (BIT), `status` (BIT)
3. **`ingredients`**: `id` (INT PK IDENTITY), `name` (NVARCHAR(100)), `unit` (NVARCHAR(20)), `quantity` (DECIMAL(18,2)), `min_quantity` (DECIMAL(18,2)), `last_updated` (DATETIME)
4. **`recipes`**: `id` (INT PK IDENTITY), `product_id` (INT FK), `ingredient_id` (INT FK), `quantity_required` (DECIMAL(18,2))
5. **`inventory_log`**: `id` (INT PK IDENTITY), `ingredient_id` (INT FK), `type` (NVARCHAR(20) — `'import'` / `'export'`), `quantity` (DECIMAL(18,2)), `cost` (DECIMAL(18,0)), `note` (NVARCHAR(500)), `created_at` (DATETIME), `user_id` (INT FK)
6. **`users`**: `id` (INT PK IDENTITY), `fullname` (NVARCHAR(100)), `username` (NVARCHAR(50) UNIQUE), `password` (NVARCHAR(100) — mật khẩu rõ `'123456'`), `role` (NVARCHAR(20) — `'admin'` / `'staff'` / `'wh-staff'`), `status` (BIT), `status_work` (BIT), `created_at` (DATETIME)
7. **`vouchers`**: `id` (INT PK IDENTITY), `code` (NVARCHAR(50) UNIQUE), `discount_percent` (INT), `description` (NVARCHAR(255)), `created_at` (DATETIME)
8. **`work_schedules`**: `id` (INT PK IDENTITY), `user_id` (INT FK), `shift_date` (DATE), `shift_type` (NVARCHAR(20) — `'morning'` / `'afternoon'` / `'evening'`), `created_at` (DATETIME)
9. **`work_sessions`**: `id` (INT PK IDENTITY), `user_id` (INT FK), `start_time` (DATETIME), `end_time` (DATETIME NULL), `start_cash` (DECIMAL(18,0)), `end_cash` (DECIMAL(18,0)), `total_sales` (DECIMAL(18,0)), `note` (NVARCHAR(500)), `status` (NVARCHAR(20) — `'open'` / `'closed'`)
10. **`orders`**: `id` (INT PK IDENTITY), `user_id` (INT FK), `order_date` (DATETIME), `total_price` (DECIMAL(18,0)), `payment_method` (NVARCHAR(50) — `'cash'` / `'transfer'`), `status` (NVARCHAR(50) — `'paid'` / `'cancelled'`), `session_id` (INT NULL FK), `voucher_code` (NVARCHAR(50) NULL), `discount_percent` (DECIMAL(5,2)), `final_amount` (DECIMAL(18,0))
11. **`order_items`**: `id` (INT PK IDENTITY), `order_id` (INT FK), `product_id` (INT FK), `quantity` (INT), `note` (NVARCHAR(255))

---

## 6. Kiểm chứng bắt buộc trước khi kết thúc công việc

1. Biên dịch kiểm tra toàn bộ `.cs` + `.Designer.cs` theo chuẩn `.NET Framework 4.7.2` bằng gói `Microsoft.NETFramework.ReferenceAssemblies.net472` -> **0 lỗi biên dịch**.
2. Kiểm tra hình học tọa độ mọi `*.Designer.cs` -> **0 cặp control cùng cấp chồng lấn**.
3. Quét tất cả `*.cs` (trừ `*.Designer.cs`) -> **0 dòng hardcode thuộc tính giao diện**, **0 cú pháp bị cấm** (`async`, `await`, `=>`, `DbContext`, `BCrypt`).
4. Kiểm tra `CoffeeShopWinForms.csproj` -> mọi Form có đủ 3 file `.cs` (`<SubType>Form</SubType>`), `.Designer.cs` (`<DependentUpon>`), `.resx` (`<DependentUpon>`).
