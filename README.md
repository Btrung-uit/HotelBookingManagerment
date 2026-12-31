# Hotel & Booking Management System

> **Đồ án cuối kỳ môn học: IT008.R12 - Lập trình trực quan**  
> **Trường Đại học Công nghệ Thông tin, ĐHQG-TP.HCM (UIT - VNU-HCM)**  
> **Giảng viên hướng dẫn: ThS. Nguyễn Tấn Toàn**

[![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![IDE](https://img.shields.io/badge/IDE-Visual%20Studio%202026-C154C1?logo=visualstudio)](https://visualstudio.microsoft.com/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server%202022-CC292B?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![GUI](https://img.shields.io/badge/GUI-WinForms%20Standard-0078D6)](https://docs.microsoft.com/dotnet/desktop/winforms/)
[![Architecture](https://img.shields.io/badge/Architecture-3--Tier%20Layered-brightgreen)](#architecture)

---

## 🌐 Language / Ngôn ngữ
- [Tiếng Việt](#-tiếng-việt)
- [English](#-english)

---

# 🇻🇳 Tiếng Việt

## Overview (Tổng quan)
**Hotel & Booking Management System** là phần mềm quản lý khách sạn và nghiệp vụ đặt phòng dạng ứng dụng máy tính (Desktop Application), được phát triển trên nền tảng **C# Windows Forms** và **Microsoft SQL Server 2022**.

Hệ thống được thiết kế nhằm chuẩn hóa quy trình tiếp đón và quản lý khách sạn, hạn chế các sai sót thường gặp trong quản lý thủ công như trùng lặp lịch phòng, nhầm lẫn trạng thái buồng phòng, sai sót tính toán chi phí hoặc thất thoát doanh thu.

> **Trạng thái hiện tại:** Phiên bản v1.0.4 đã triển khai các nghiệp vụ chính và cập nhật tài liệu nộp đồ án. Các sơ đồ phản ánh thiết kế hệ thống, ảnh giao diện sử dụng dữ liệu mẫu. [Tải bản v1.0.4](https://github.com/Btrung-uit/HotelBookingManagerment/releases/tag/v1.0.4).

### Chu trình nghiệp vụ chính (Core Operational Flow)
```text
Khách hàng (Customer)
       ↓
Đặt phòng (Booking)
       ↓
Nhận phòng (Check-in)
       ↓
Lưu trú (Stay)
       ↓
Trả phòng (Check-out)
       ↓
Thanh toán & Hóa đơn (Payment / Invoice)
       ↓
Dọn dẹp phòng (Room Cleaning)
       ↓
Phòng sẵn sàng (Available)
```

Tiền cọc và các khoản thanh toán có thể được ghi nhận trước khi trả phòng. Khi trả phòng, hệ thống chốt tiền phòng, phụ phí và số tiền còn thiếu.

---

## Features (Tính năng nổi bật)

| Nhóm chức năng | Chi tiết tính năng |
| :--- | :--- |
| **Xác thực & Phân quyền** | Đăng nhập hệ thống, băm mật khẩu SHA-256, kiểm tra tài khoản đang hoạt động và phân quyền xem báo cáo doanh thu (Manager / Receptionist). |
| **Quản lý khách hàng** | Thêm mới, chỉnh sửa thông tin khách hàng, tìm kiếm nhanh theo CCCD/Hộ chiếu, Số điện thoại hoặc Họ tên; lưu trữ lịch sử đặt phòng. |
| **Quản lý buồng phòng** | Quản lý danh mục loại phòng (Room Types) và phòng (Rooms); theo dõi trạng thái thời gian thực (`Available`, `Reserved`, `Occupied`, `Cleaning`, `Maintenance`). |
| **Nghiệp vụ Đặt phòng (Booking)** | Tạo đơn đặt phòng mới, chọn phòng trực quan, kiểm tra tự động trùng lịch (overlapping check), quản lý danh sách chi tiết phòng đặt. |
| **Check-in & Check-out** | Tiếp nhận khách nhận phòng, cập nhật trạng thái tức thời, hỗ trợ làm thủ tục trả phòng, ghi nhận thời gian thực tế, tính tiền theo số đêm lưu trú và phụ phí do nhân viên nhập. |
| **Thanh toán & Hóa đơn** | Ghi nhận tiền cọc, thanh toán nhiều lần và hoàn tiền khi hủy đơn có giao dịch; hỗ trợ tiền mặt, chuyển khoản, thẻ và xem/in hóa đơn sau trả phòng. |
| **Báo cáo & Thống kê** | Bảng điều khiển (Dashboard) trực quan cho Quản lý: Thống kê tỷ lệ lấp đầy phòng, doanh thu theo mốc thời gian, lượt khách lưu trú. |

---

## Technology Stack (Công nghệ sử dụng)

* **Ngôn ngữ lập trình:** C#
* **Nền tảng thực thi:** .NET 10.0
* **Giao diện người dùng (GUI):** Windows Forms (WinForms) chuẩn
* **Tầng truy cập dữ liệu (Data Access Layer):** ADO.NET thuần (`Microsoft.Data.SqlClient`)
* **Hệ quản trị cơ sở dữ liệu:** Microsoft SQL Server 2022
* **Môi trường phát triển tích hợp (IDE):** Microsoft Visual Studio 2026

---

## Architecture (Kiến trúc hệ thống)

Dự án tổ chức mã nguồn theo mô hình **Kiến trúc phân tầng (Layered Architecture - 3-Tier/N-Tier)** giúp phân chia trách nhiệm và thuận tiện bảo trì mã nguồn:

```text
┌────────────────────────────────────────────────────────┐
│               PRESENTATION LAYER                       │
│  HotelBookingManagement (WinForms UI, Forms, Controls) │
└───────────────────────────┬────────────────────────────┘
                            │
┌───────────────────────────▼────────────────────────────┐
│                BUSINESS LOGIC LAYER                    │
│  HotelBookingManagement.Business                       │
│  (Services, Validation Rules, Interfaces)              │
└───────────────────────────┬────────────────────────────┘
                            │
┌───────────────────────────▼────────────────────────────┐
│                DATA ACCESS LAYER                       │
│  HotelBookingManagement.Data                           │
│  (ADO.NET Repositories, Database Helper, Interfaces)   │
└───────────────────────────┬────────────────────────────┘
                            │
┌───────────────────────────▼────────────────────────────┐
│                   DATABASE ENGINE                      │
│             Microsoft SQL Server 2022                  │
└────────────────────────────────────────────────────────┘
```

> Các Form đăng nhập, Dashboard và ReportsControl khởi tạo repository rồi truyền vào service tương ứng.

> **Shared Domain Layer:** `HotelBookingManagement.Models` chứa các Entity/POCO data model dùng xuyên suốt giữa các tầng (`Customer`, `Room`, `RoomType`, `Booking`, `BookingDetail`, `Payment`, `User`).

---

## Database (Cơ sở dữ liệu)

Cơ sở dữ liệu gồm 7 bảng quan hệ chính được chuẩn hóa:
1. `Users`: Thông tin tài khoản nhân viên, mật khẩu được băm, vai trò và trạng thái kích hoạt.
2. `Customers`: Hồ sơ khách hàng lưu trú (Họ tên, SĐT, CCCD/Passport, địa chỉ).
3. `RoomTypes`: Danh mục loại phòng (Standard, Superior, Deluxe, Suite...), sức chứa, đơn giá.
4. `Rooms`: Thông tin từng phòng, số phòng, trạng thái hiện tại và ghi chú trạng thái.
5. `Bookings`: Đơn đặt phòng tổng thể, ngày đặt, ngày nhận/trả dự kiến và thực tế, trạng thái đơn.
6. `BookingDetails`: Chi tiết các phòng được gán trong một đơn đặt phòng.
7. `Payments`: Giao dịch thanh toán theo đơn, số tiền, ngày, phương thức và trạng thái. Một đơn có thể có nhiều giao dịch.

---

## Project Structure (Cấu trúc thư mục dự án)

```text
HotelBookingManagement/
│
├── HotelBookingManagement.slnx               # Solution chính mở bằng Visual Studio
│
├── src/                                     # Mã nguồn dự án
│   │
│   ├── HotelBookingManagement/              # Tầng giao diện người dùng (Presentation)
│   │   ├── Forms/                           # Các màn hình WinForms (Login, Dashboard, ...)
│   │   ├── Controls/                        # User Controls tái sử dụng
│   │   ├── Program.cs                       # Entry point khởi chạy ứng dụng
│   │   └── UI/                              # Tài nguyên, Palette màu, Theme giao diện
│   │
│   ├── HotelBookingManagement.Business/     # Tầng xử lý nghiệp vụ (BLL)
│   │   ├── Services/                        # BookingService, RoomService, CustomerService, ...
│   │   ├── UserSession.cs                   # Phiên đăng nhập
│   │   └── Interfaces/                      # Contracts cho tầng Business
│   │
│   ├── HotelBookingManagement.Data/         # Tầng truy xuất dữ liệu (DAL)
│   │   ├── Repositories/                    # CustomerRepository, BookingRepository, ... (ADO.NET)
│   │   ├── DatabaseConnection.cs             # Chuỗi kết nối và SqlConnection
│   │   └── Interfaces/                      # Contracts cho Repositories
│   │
│   └── HotelBookingManagement.Models/       # Domain Entities / Data Transfer Models
│       ├── Customer.cs
│       ├── Room.cs
│       ├── RoomType.cs
│       ├── Booking.cs
│       ├── BookingDetail.cs
│       ├── Payment.cs
│       └── User.cs
│
├── database/                                # Script cơ sở dữ liệu SQL Server
│   ├── schema.sql                           # Script DDL khởi tạo bảng, khóa chính, khóa ngoại
│   ├── seed.sql                             # Dữ liệu mẫu phục vụ kiểm thử
│   └── migrations/                          # Script nâng cấp cơ sở dữ liệu cũ
│
├── docs/                                    # Tài liệu thiết kế & minh họa
│   ├── Architecture.png                     # Sơ đồ kiến trúc phân tầng
│   ├── ERD.png                              # Sơ đồ thực thể kết hợp cơ sở dữ liệu
│   ├── *.svg                                # Editable diagram sources
│   ├── UseCase.png                          # Sơ đồ ca sử dụng
│   ├── UI/                                  # Ảnh chụp màn hình các chức năng
│   └── Report/                              # Báo cáo đồ án & Slide thuyết trình
│
├── README.md                                # Tài liệu hướng dẫn dự án
├── .gitignore                               # File loại trừ git (bin, obj, cache)
└── LICENSE                                  # Giấy phép mã nguồn mở
```

---

## Requirements (Yêu cầu hệ thống)

Để biên dịch và chạy phần mềm một cách mượt mà nhất, máy tính cần đáp ứng:
* **Hệ điều hành:** Windows 10 (64-bit) / Windows 11.
* **Bộ công cụ phát triển:** Visual Studio 2026 (cài đặt workload *.NET Desktop Development*).
* **Môi trường thực thi (.NET SDK):** .NET 10.0 SDK trở lên.
* **Hệ quản trị CSDL:** Microsoft SQL Server 2022 (bản Developer, Enterprise hoặc Express) kèm SQL Server Management Studio (SSMS) hoặc Azure Data Studio.

---

## Installation (Hướng dẫn cài đặt)

1. **Clone repository về máy cục bộ:**
   ```bash
   git clone https://github.com/Btrung-uit/HotelBookingManagerment.git
   cd HotelBookingManagerment
   ```

2. **Cài đặt Cơ sở dữ liệu:** Làm theo hướng dẫn ở mục [Database Setup](#database-setup-cài-đặt-cơ-sở-dữ-liệu).

3. **Cấu hình chuỗi kết nối:** Chỉnh chuỗi kết nối theo mục [Configuration](#configuration-cấu-hình).

4. **Mở dự án:**
   * Mở tệp `HotelBookingManagement.slnx` bằng Visual Studio 2026.
   * Chọn cấu hình `Debug` hoặc `Release` với nền tảng `Any CPU`.
   * Nhấn `Build Solution` (phím tắt `Ctrl + Shift + B`) để khôi phục packages và biên dịch.
   * Nhấn `F5` hoặc nút `Start` để khởi chạy phần mềm.

---

## Database Setup (Cài đặt Cơ sở dữ liệu)

1. Khởi động **SQL Server Management Studio (SSMS)** và kết nối tới SQL Server 2022 của bạn.
2. Mở và thực thi tệp script tạo cấu trúc bảng:
   ```sql
   -- Mở và chạy file: database/schema.sql
   ```
   *Script sẽ tự động tạo cơ sở dữ liệu `HotelBookingDB` cùng hệ thống bảng, khóa chính, khóa ngoại và ràng buộc dữ liệu.*
3. Mở và thực thi tệp nạp dữ liệu mẫu ban đầu:
   ```sql
   -- Mở và chạy file: database/seed.sql
   ```
   *Script sẽ nạp danh mục loại phòng, các phòng mẫu, tài khoản quản trị và dữ liệu khách hàng thử nghiệm.*

Nếu dùng cơ sở dữ liệu đã tạo từ phiên bản cũ, lần lượt chạy [migration thời gian nhận/trả phòng thực tế](database/migrations/add_actual_checkin_checkout.sql) và [migration ghi chú trạng thái phòng](database/migrations/add_room_status_note.sql) trước khi mở ứng dụng. Chỉ chạy schema và seed khi tạo dữ liệu mẫu mới.

---

## Configuration (Cấu hình)

Mở [DatabaseConnection.cs](src/HotelBookingManagement.Data/DatabaseConnection.cs) ở tầng Data và chỉnh thuộc tính `ConnectionString` phù hợp SQL Server trên máy. Ví dụ với Windows Authentication:

```csharp
public static string ConnectionString { get; set; } =
    @"Server=localhost;Database=HotelBookingDB;Integrated Security=True;TrustServerCertificate=True;";
```

Nếu dùng instance có tên riêng, thay `localhost` bằng `localhost\SQLEXPRESS` hoặc tên instance tương ứng. Mã nguồn hiện tại mặc định dùng `localhost\SQL2025DEV`.

---

## Demo Account (Tài khoản Demo)

Hệ thống được nạp sẵn 2 tài khoản mẫu trong tệp `seed.sql` với các quyền hạn tương ứng:

| Tài khoản | Tên đăng nhập | Mật khẩu | Quyền hạn (Role) | Mô tả phạm vi quyền |
| :--- | :--- | :--- | :--- | :--- |
| **Quản lý (Manager)** | `admin` | `Admin@123` | `Manager` | Các nghiệp vụ chung và quyền xem báo cáo doanh thu. |
| **Tiếp tân (Receptionist)** | `receptionist` | `Reception@123` | `Receptionist` | Dashboard, khách hàng, phòng, đặt phòng, nhận/trả phòng, thanh toán và hóa đơn. |

---

## Screenshots (Ảnh chụp giao diện & Sơ đồ)

### Sơ đồ kiến trúc và thiết kế

**Architecture** ([SVG](docs/Architecture.svg))

![Architecture](docs/Architecture.png)

**ERD** ([SVG](docs/ERD.svg))

![ERD](docs/ERD.png)

**Use Case** ([SVG](docs/UseCase.svg))

![UseCase](docs/UseCase.png)

### Giao diện người dùng

Ảnh chụp từ WinForms chạy với dữ liệu mẫu trong SQL Server.

| Đăng nhập hệ thống (Login) | Bảng điều khiển (Dashboard) |
| :---: | :---: |
| ![Login Form](docs/UI/login.png) | ![Dashboard](docs/UI/dashboard.png) |

| Quản lý buồng phòng (Rooms) | Quy trình Đặt phòng (Booking Workflow) |
| :---: | :---: |
| ![Room Management](docs/UI/room_management.png) | ![Booking](docs/UI/booking_workflow.png) |

| Quản lý khách hàng (Customers) | Thanh toán & Hóa đơn (Payment) |
| :---: | :---: |
| ![Customer Management](docs/UI/customer_management.png) | ![Payment](docs/UI/payment_invoice.png) |

| Nhận và trả phòng | Báo cáo doanh thu |
| :---: | :---: |
| ![Check-in/out](docs/UI/check_in_out.png) | ![Revenue report](docs/UI/revenue_report.png) |

| Tạo đơn đặt nhiều phòng | Quản lý loại phòng |
| :---: | :---: |
| ![Create booking](docs/UI/create_booking.png) | ![Room types](docs/UI/room_types.png) |

| Chi tiết nhận phòng | Chi tiết trả phòng |
| :---: | :---: |
| ![Check-in](docs/UI/check_in.png) | ![Check-out](docs/UI/check_out.png) |

| Hóa đơn sau trả phòng |
| :---: |
| ![Invoice](docs/UI/invoice.png) |


---

## Team Members (Thành viên nhóm)

Dự án được thực hiện bởi nhóm sinh viên **IT008.R12 - Lập trình trực quan**:

Phân công cuối kỳ gồm **86 task**, cập nhật ngày 24/12/2026. Chi tiết từng task được liệt kê tại mục 23 trong [Project Blueprint](PROJECT%20BLUEPRINT%20v1.0%20%E2%80%94%20Hotel%20%26%20Booking%20Management.md#23-backlog-v10).

| STT | Họ và tên | MSSV | Vai trò | Trách nhiệm chính | Số task |
| :---: | :--- | :---: | :---: | :--- | :---: |
| 1 | **Nguyễn Đức Bảo Trung** | **25521963** | **TV01 — Leader** | Xác định bài toán, phạm vi và duyệt kế hoạch (P01, P03, P08), solution, layers và dependency flow (A01, A02, A06), cơ sở dữ liệu (DB01–DB07), xác thực (AUTH01–AUTH04), điều hướng (UI02), thanh toán và hóa đơn (PAY01–PAY05), kiểm thử Payment, tích hợp, sửa lỗi và hồi quy (TEST05–TEST08), ảnh UI, README, sơ đồ, báo cáo (DOC01–DOC03), slide, kịch bản và tập demo (PRES01–PRES04), chốt bản nộp (REL01). | **35** |
| 2 | **Lê Gia Bảo** | **25520132** | **TV02** | Use Case (P06), shared Models và repository interfaces (A03–A04), quản lý khách hàng (CUS01–CUS05), phòng và loại phòng (ROOM01–ROOM06), thống kê phòng (DASH02), chuẩn hóa giao diện (UI03–UI06), kiểm thử Customer/Room (TEST01–TEST02), tập demo và thuyết trình (PRES05). | **22** |
| 3 | **Nguyễn Thành Phát** | **25521372** | **TV03** | Yêu cầu chức năng và user flow (P04, P07), service interfaces (A05), đặt phòng (BOOK01–BOOK08), nhận/trả phòng (CI01–CI04, CO01–CO03), thống kê đơn, doanh thu và màn hình báo cáo (DASH03–DASH05), kiểm thử Booking/Check-in/out (TEST03–TEST04), tập demo và thuyết trình (PRES06). | **24** |
| 4 | **Lê Anh Duy** | **23520365** | **TV04** | Xác định người dùng mục tiêu (P02), yêu cầu phi chức năng (P05), sơ đồ kiến trúc (A07), design system chung (UI01) và bố cục Dashboard (DASH01). | **5** |

---

## Git Workflow (Quy trình phát triển dự án cá nhân)

### Mô hình nhánh (Branching Strategy)
* `main`: Nhánh ổn định để phát hành các phiên bản đã được kiểm thử.
* `develop`: Nhánh tích hợp cho các thay đổi đã được kiểm tra.
* Branch hiện có: `feature/foundation`, `feature/auth`, `feature/customer`, `feature/room`, `feature/booking`, `feature/checkin`, `feature/payment`, `feature/dashboard`, `feature/ui-system`.
* `feature/<task-name>`: Dùng nhánh ngắn theo task khi cần cô lập thay đổi.
* `docs/<topic>`: Tài liệu, README, report hoặc slide; chỉ tạo khi cần.
* `bugfix/<issue-name>`: Sửa lỗi phát sinh.

Dự án hiện được phát triển như một portfolio cá nhân. Có thể commit và push trực tiếp lên nhánh phù hợp, hoặc merge trực tiếp nhánh task vào `develop` sau khi nghiệm thu. Khi `develop` ổn định và qua kiểm thử tích hợp, merge trực tiếp vào `main` để chuẩn bị phát hành. Pull Request là tùy chọn và chỉ được tạo khi chủ dự án yêu cầu.

### CI/CD (GitHub Actions)

- CI chạy trên Windows với .NET 10 khi push trực tiếp hoặc merge vào `develop` hay `main`, khi có Pull Request tùy chọn vào hai nhánh này, hoặc khi chạy thủ công từ tab Actions. Pipeline restore, build Release, chạy test trong solution và lưu kết quả `.trx` trong 14 ngày.
- CD chạy khi push tag phiên bản dạng `vMAJOR.MINOR.PATCH`, ví dụ `v2.0.0`. Tag phải trỏ tới commit đã có trên `main` và khớp với thuộc tính `Version` trong `src/HotelBookingManagement/HotelBookingManagement.csproj`.
- Sau khi CI thành công, pipeline đóng gói ứng dụng WinForms self-contained cho Windows x64 kèm script SQL, README, gói mã nguồn và tệp kiểm tra SHA-256. GitHub Release được tạo ở trạng thái nháp để chủ dự án kiểm tra và công bố sau nghiệm thu.
- CI chạy các test tự động hiện có trong solution. Kiểm thử tích hợp SQL Server và smoke test giao diện vẫn cần môi trường kiểm thử riêng. Máy sử dụng ứng dụng cần SQL Server và cấu hình kết nối phù hợp.

### Quy chuẩn đặt tên Commit (Commit Convention)
Tuân theo chuẩn **Conventional Commits**:
* `feat:` Bổ sung tính năng mới (ví dụ: `feat: implement booking overlap validation`)
* `fix:` Sửa lỗi (ví dụ: `fix: correct room price calculation on late checkout`)
* `refactor:` Tái cấu trúc mã nguồn nhưng không đổi tính năng (ví dụ: `refactor: extract db connection to helper`)
* `docs:` Cập nhật tài liệu (ví dụ: `docs: update setup instructions in readme`)
* `chore:` Công việc linh tinh, cập nhật config, gitignore...

---
---

# 🇬🇧 English

## Overview
**Hotel & Booking Management System** is a robust desktop application built on **C# Windows Forms** and **Microsoft SQL Server 2022**.

The application is engineered to streamline front desk operations, room inventory tracking, and payment processing, mitigating recurring issues in traditional management such as double-booking, status desynchronization, invoicing discrepancies, and revenue leakage.

> **Current status:** Version v1.0.4 implements the core hotel operations and updates submission documentation. The diagrams reflect the system design, and screenshots use sample data. [Download v1.0.4](https://github.com/Btrung-uit/HotelBookingManagerment/releases/tag/v1.0.4).

### Core Operational Lifecycle
```text
Customer
   ↓
Booking
   ↓
Check-in
   ↓
Stay
   ↓
Check-out
   ↓
Payment / Invoice
   ↓
Room Cleaning
   ↓
Available
```

Deposits and payments may be recorded before checkout. Checkout finalizes the room charge, surcharge and remaining balance.

---

## Features

| Feature Module | Description |
| :--- | :--- |
| **Authentication & RBAC** | Login with SHA-256 password hashing, active-account validation and manager-only revenue reports (`Manager` / `Receptionist`). |
| **Customer Management** | Create and maintain guest profiles, fast lookup via National ID / Passport, Phone, or Name; historical booking logs. |
| **Room & Inventory Control** | Categorize room types, maintain room directories, and track real-time statuses (`Available`, `Reserved`, `Occupied`, `Cleaning`, `Maintenance`). |
| **Booking Engine** | Interactive reservation flow, room picker, automatic overlap prevention algorithms, multi-room booking capability. |
| **Check-in & Check-out** | Guest arrival and departure processing, actual check-in/out timestamps, nightly room charges and staff-entered surcharges. |
| **Billing & Invoicing** | Deposits, multiple recorded payments, refunds for paid cancellations, cash/bank transfer/card methods, and printable invoices after checkout. |
| **Analytics & Reporting** | Executive dashboard displaying occupancy metrics, real-time status breakdowns, and periodic revenue reports. |

---

## Technology Stack

* **Programming Language:** C#
* **Framework Runtime:** .NET 10.0
* **Graphical Interface:** Standard Windows Forms (WinForms)
* **Data Access Layer:** Pure ADO.NET (`Microsoft.Data.SqlClient`)
* **Relational Database:** Microsoft SQL Server 2022
* **IDE:** Microsoft Visual Studio 2026

---

## Architecture

The project follows a **3-Tier / Layered Architecture** to separate responsibilities and simplify maintenance:

```text
┌────────────────────────────────────────────────────────┐
│               PRESENTATION LAYER                       │
│  HotelBookingManagement (WinForms UI, Forms, Controls) │
└───────────────────────────┬────────────────────────────┘
                            │
┌───────────────────────────▼────────────────────────────┐
│                BUSINESS LOGIC LAYER                    │
│  HotelBookingManagement.Business                       │
│  (Services, Validation Rules, Interfaces)              │
└───────────────────────────┬────────────────────────────┘
                            │
┌───────────────────────────▼────────────────────────────┐
│                DATA ACCESS LAYER                       │
│  HotelBookingManagement.Data                           │
│  (ADO.NET Repositories, Database Helper, Interfaces)   │
└───────────────────────────┬────────────────────────────┘
                            │
┌───────────────────────────▼────────────────────────────┐
│                   DATABASE ENGINE                      │
│             Microsoft SQL Server 2022                  │
└────────────────────────────────────────────────────────┘
```

> LoginForm, MainForm and ReportsControl instantiate repositories and inject them into the corresponding services.

> **Shared Domain Layer:** `HotelBookingManagement.Models` houses POCO domain entities shared across all layers (`Customer`, `Room`, `RoomType`, `Booking`, `BookingDetail`, `Payment`, `User`).

---

## Database

The database consists of 7 normalized relational tables:
1. `Users`: System operator accounts, hashed credentials, roles, and status flags.
2. `Customers`: Guest identification, contact info, and registration logs.
3. `RoomTypes`: Room classes (Standard, Superior, Deluxe, Suite), standard capacities, base nightly rates.
4. `Rooms`: Physical room numbers, assigned types, current state and status notes.
5. `Bookings`: Master booking records with planned and actual stay timestamps and progress status.
6. `BookingDetails`: Association mappings linking rooms to a specific reservation.
7. `Payments`: Payment transactions, timestamps, amounts, methods and statuses. A booking can have multiple transactions.

---

## Project Structure

```text
HotelBookingManagement/
│
├── HotelBookingManagement.slnx               # Primary solution file for Visual Studio
│
├── src/                                     # Source code root
│   │
│   ├── HotelBookingManagement/              # Presentation layer (WinForms)
│   │   ├── Forms/                           # Windows Forms UI views
│   │   ├── Controls/                        # Reusable custom controls
│   │   ├── Program.cs                       # Application entry point
│   │   └── UI/                              # Theme palettes and UI helpers
│   │
│   ├── HotelBookingManagement.Business/     # Business logic layer (BLL)
│   │   ├── Services/                        # Business workflows & orchestrators
│   │   ├── UserSession.cs                   # Current login session
│   │   └── Interfaces/                      # BLL abstraction contracts
│   │
│   ├── HotelBookingManagement.Data/         # Data access layer (DAL)
│   │   ├── Repositories/                    # Pure ADO.NET CRUD repositories
│   │   ├── DatabaseConnection.cs             # Connection string and SqlConnection
│   │   └── Interfaces/                      # DAL abstraction contracts
│   │
│   └── HotelBookingManagement.Models/       # Domain POCO Models
│       ├── Customer.cs
│       ├── Room.cs
│       ├── RoomType.cs
│       ├── Booking.cs
│       ├── BookingDetail.cs
│       ├── Payment.cs
│       └── User.cs
│
├── database/                                # Database scripts
│   ├── schema.sql                           # DDL schema definition script
│   ├── seed.sql                             # DML test fixture and seed dataset
│   └── migrations/                          # Existing database upgrades
│
├── docs/                                    # Documentation and diagrams
│   ├── Architecture.png                     # System architecture diagram
│   ├── ERD.png                              # Entity-Relationship diagram
│   ├── *.svg                                # Editable diagram sources
│   ├── UseCase.png                          # Use case overview diagram
│   ├── UI/                                  # UI screenshot captures
│   └── Report/                              # Course reports and presentation slides
│
├── README.md                                # Project documentation guide
├── .gitignore                               # Git ignore definitions
└── LICENSE                                  # Open-source license
```

---

## Requirements

Ensure your workstation meets the following prerequisites before building:
* **Operating System:** Windows 10 (64-bit) / Windows 11.
* **IDE:** Microsoft Visual Studio 2026 with *.NET Desktop Development* workload.
* **SDK:** .NET 10.0 SDK or newer.
* **Database Server:** Microsoft SQL Server 2022 (Developer / Express / Enterprise) with SSMS.

---

## Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Btrung-uit/HotelBookingManagerment.git
   cd HotelBookingManagerment
   ```

2. **Execute Database Scripts:** Refer to [Database Setup](#database-setup).

3. **Configure Connection String:** Update the connection string as outlined in [Configuration](#configuration).

4. **Build and Run:**
   * Open `HotelBookingManagement.slnx` in Visual Studio 2026.
   * Restore NuGet packages and select `Debug | Any CPU`.
   * Press `Ctrl + Shift + B` to build the solution.
   * Press `F5` to execute the application.

---

## Database Setup

1. Launch **SQL Server Management Studio (SSMS)** and connect to your SQL Server 2022 instance.
2. Open and execute the table schema creation script:
   ```sql
   -- Execute file: database/schema.sql
   ```
   *This script provisions the `HotelBookingDB` database, tables, primary/foreign keys, and constraint checks.*
3. Open and execute the mock data script:
   ```sql
   -- Execute file: database/seed.sql
   ```
   *This populates initial room classifications, demo rooms, operator accounts, and sample guests.*

For an existing database, run the [actual check-in/out migration](database/migrations/add_actual_checkin_checkout.sql) and [room status note migration](database/migrations/add_room_status_note.sql) before opening the application. Run schema and seed only when provisioning a new sample database.

---

## Configuration

Open [DatabaseConnection.cs](src/HotelBookingManagement.Data/DatabaseConnection.cs) in the Data project and update the `ConnectionString` property for your local SQL Server. Example using Windows Authentication:

```csharp
public static string ConnectionString { get; set; } =
    @"Server=localhost;Database=HotelBookingDB;Integrated Security=True;TrustServerCertificate=True;";
```

For a named instance, replace `localhost` with `localhost\SQLEXPRESS` or your instance name. The current source defaults to `localhost\SQL2025DEV`.

---

## Demo Account

The seed data provisions two default testing accounts:

| Account Type | Username | Password | Role | Privileges |
| :--- | :--- | :--- | :--- | :--- |
| **Manager (Admin)** | `admin` | `Admin@123` | `Manager` | Shared hotel operations plus revenue reporting. |
| **Receptionist** | `receptionist` | `Reception@123` | `Receptionist` | Dashboard, customers, rooms, bookings, check-in/out, payments and invoices. |

---

## Screenshots

### Technical Diagrams

**Architecture** ([SVG](docs/Architecture.svg))

![Architecture](docs/Architecture.png)

**ERD** ([SVG](docs/ERD.svg))

![ERD](docs/ERD.png)

**Use Case** ([SVG](docs/UseCase.svg))

![UseCase](docs/UseCase.png)

### User Interface Views

Actual WinForms screenshots using sample SQL Server data.

| Authentication (Login) | Management Dashboard |
| :---: | :---: |
| ![Login Form](docs/UI/login.png) | ![Dashboard](docs/UI/dashboard.png) |

| Room Inventory Control | Booking Workflow |
| :---: | :---: |
| ![Room Management](docs/UI/room_management.png) | ![Booking](docs/UI/booking_workflow.png) |

| Guest Directory | Invoicing & Checkout |
| :---: | :---: |
| ![Customer Management](docs/UI/customer_management.png) | ![Payment](docs/UI/payment_invoice.png) |

| Check-in/out | Revenue reporting |
| :---: | :---: |
| ![Check-in/out](docs/UI/check_in_out.png) | ![Revenue report](docs/UI/revenue_report.png) |

| Create multi-room booking | Room types |
| :---: | :---: |
| ![Create booking](docs/UI/create_booking.png) | ![Room types](docs/UI/room_types.png) |

| Check-in details | Check-out details |
| :---: | :---: |
| ![Check-in](docs/UI/check_in.png) | ![Check-out](docs/UI/check_out.png) |

| Invoice after checkout |
| :---: |
| ![Invoice](docs/UI/invoice.png) |


---

## Team Members

Developed by students of course **IT008.R12 - Visual Programming (Lập trình trực quan)**:

The final allocation covers **86 tasks**, updated on December 24, 2026. Individual task ownership is listed in section 23 of the [Project Blueprint](PROJECT%20BLUEPRINT%20v1.0%20%E2%80%94%20Hotel%20%26%20Booking%20Management.md#23-backlog-v10).

| # | Full Name | Student ID (MSSV) | Role | Primary Responsibilities | Tasks |
| :---: | :--- | :---: | :---: | :--- | :---: |
| 1 | **Nguyễn Đức Bảo Trung** | **25521963** | **TV01 — Leader** | Problem, scope and blueprint approval (P01, P03, P08), solution, layers and dependency flow (A01, A02, A06), database (DB01–DB07), authentication (AUTH01–AUTH04), navigation (UI02), payment and invoice (PAY01–PAY05), payment, integration, bug fixing and regression testing (TEST05–TEST08), UI screenshots, README, diagrams and report (DOC01–DOC03), slides, presentation script and rehearsal (PRES01–PRES04), submission finalization (REL01). | **35** |
| 2 | **Lê Gia Bảo** | **25520132** | **TV02** | Use case (P06), shared models and repository interfaces (A03–A04), customer management (CUS01–CUS05), room and room-type management (ROOM01–ROOM06), room statistics (DASH02), UI standardization (UI03–UI06), customer/room tests (TEST01–TEST02), demo and presentation rehearsal (PRES05). | **22** |
| 3 | **Nguyễn Thành Phát** | **25521372** | **TV03** | Functional requirements and user flow (P04, P07), service interfaces (A05), booking (BOOK01–BOOK08), check-in/out (CI01–CI04, CO01–CO03), booking and revenue statistics and report screen (DASH03–DASH05), booking and check-in/out tests (TEST03–TEST04), demo and presentation rehearsal (PRES06). | **24** |
| 4 | **Lê Anh Duy** | **23520365** | **TV04** | Target users (P02), non-functional requirements (P05), architecture diagram (A07), shared design system (UI01), dashboard layout (DASH01). | **5** |

---

## Git Workflow (Personal Portfolio Development)

### Branching Model
* `main`: Stable branch for tested releases.
* `develop`: Integration branch for verified changes.
* Existing branches: `feature/foundation`, `feature/auth`, `feature/customer`, `feature/room`, `feature/booking`, `feature/checkin`, `feature/payment`, `feature/dashboard`, and `feature/ui-system`.
* `feature/<task-name>`: Use short-lived task branches when changes need isolation.
* `docs/<topic>`: Documentation, report, or slide work when needed.
* `bugfix/<name>`: Isolated bug fixes.

The project is now developed as a personal portfolio. Commit and push directly to the appropriate branch, or merge task branches directly into `develop` after acceptance. Once `develop` is stable and integration tests pass, merge it directly into `main` for release preparation. Pull requests are optional and created only at the project owner's request.

### CI/CD (GitHub Actions)

- CI runs on Windows with .NET 10 for direct pushes or merges into `develop` or `main`, optional pull requests targeting those branches, and manual runs from the Actions tab. The pipeline restores dependencies, builds Release, runs solution tests, and retains `.trx` results for 14 days.
- CD runs when pushing a version tag in the format `vMAJOR.MINOR.PATCH`, such as `v2.0.0`. The tag must point to a commit on `main` and match the application project file's `Version` property.
- After CI passes, the pipeline packages a self-contained Windows x64 application with SQL scripts, README, source archive and SHA-256 checksums. It creates a draft GitHub Release for the project owner's acceptance and publication.
- CI runs the automated tests in the solution. SQL Server integration and UI smoke tests require a separate test environment. The application still requires SQL Server and a suitable connection configuration.

### Commit Conventions
Following the standard **Conventional Commits**:
* `feat:` Introducing new functionality
* `fix:` Resolving a defect or unexpected behavior
* `refactor:` Code refactoring without altering behavioral outcome
* `docs:` Modifying documentation
* `chore:` Build tooling, configuration, or housekeeping adjustments
