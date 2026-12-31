# T01 — Baseline và môi trường kiểm thử

## 1. Baseline

| Nội dung | Kết quả |
|---|---|
| Nhánh baseline | `develop`, commit `203fe172116826c6c3c27745ff725b517deeb5f6` |
| Tag đồ án | `v1.0.4`, commit `e60608b3842c9d64c8060c3cf156882bf44be311`. `git diff v1.0.4 HEAD` rỗng trước khi thực hiện T01. |
| Nhánh thực hiện | `feat/portfolio-t01-baseline` |
| Nền tảng | Dự án target .NET 10 Windows, máy test dùng SDK 11.0.101 và Windows Desktop Runtime 10.0.16. |
| SQL Server | `localhost\SQL2025DEV`, SQL Server 2025 Developer 17.0.1000.7. Cơ sở dữ liệu mặc định `HotelBookingDB` đang online. |
| Migration hiện có | `add_actual_checkin_checkout.sql`, `add_room_status_note.sql`. Kết quả kiểm tra metadata xác nhận cột `ActualCheckInAt`, `ActualCheckOutAt`, `StatusNote` và constraint `CK_Bookings_ActualDates` đã có trong DB mặc định. Schema tạo mới cũng đã chứa các thay đổi này. |
| Build ban đầu | `dotnet build HotelBookingManagement.slnx --nologo -v minimal` thành công, 0 warning, 0 error. |
| Unit test ban đầu | `dotnet test HotelBookingManagement.slnx --no-build --nologo -v minimal` đạt 37/37, không bỏ qua test. |

Trong quá trình rà soát, một lượt build song song của explorer gặp khóa file tạm thời (CS2012 do Defender giữ DLL). Lượt build điều phối chính chạy thành công. Các file `.resx` chưa được theo dõi Git đã tồn tại từ trước T01 được giữ nguyên.

## 2. Cơ sở dữ liệu kiểm thử

T01 bổ sung biến môi trường `HOTELBOOKING_CONNECTION_STRING` trong `DatabaseConnection` để chọn kết nối riêng theo tiến trình. Nếu không cung cấp biến, ứng dụng dùng giá trị mặc định hiện tại. Khi chạy kiểm thử, sử dụng đúng DB `HotelBookingDB_T01` đã được tạo trên máy này.

Script [T01-TestDatabase.ps1](../scripts/T01-TestDatabase.ps1) tạo riêng DB test và nạp `schema.sql`/`seed.sql`. Script loại bỏ header trỏ đến DB mặc định, kiểm tra context SQL, từ chối tạo lại khi DB test đã tồn tại và kiểm tra schema/dữ liệu mẫu trước khi sử dụng lại. T01 không chạy lại migration cũ lên DB mặc định.

Kết quả đã xác minh: DB test online, khởi tạo 7 bảng nghiệp vụ, 2 tài khoản, 20 phòng và 7 đơn mẫu. Các lượt smoke sau đó thêm đơn và khách thử nghiệm. DB mặc định chỉ được truy vấn metadata.

### Khởi tạo trên máy chưa có DB test

Trong PowerShell tại repository, với SQL Server instance và `sqlcmd` sẵn sàng:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/T01-TestDatabase.ps1
```

Script này được thiết kế cho instance `localhost\SQL2025DEV` hiện tại. Lệnh từ chối ghi đè nếu DB test đã tồn tại, kể cả sau một lần tạo chưa hoàn tất. Chức năng chọn server và migration tổng quát thuộc T03.

### Mở ứng dụng với DB test đã có

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/T01-TestDatabase.ps1 -UseExisting -Launch
```

| Tài khoản mẫu | Mật khẩu mẫu | Vai trò |
|---|---|---|
| `admin` | `Admin@123` | Manager |
| `receptionist` | `Reception@123` | Receptionist |

Đóng ứng dụng để kết thúc lệnh launch. Biến môi trường được phục hồi trong phiên script khi ứng dụng đóng.

## 3. Chạy kiểm thử tự động

```powershell
dotnet build HotelBookingManagement.slnx --nologo -v minimal
dotnet test HotelBookingManagement.slnx --no-build --nologo -v minimal
```

Smoke test dùng các service/repository thực và SQL Server với dự án console độc lập [HotelBookingManagement.Smoke](../tests/HotelBookingManagement.Smoke). Nó yêu cầu `Initial Catalog=HotelBookingDB_T01` và xác minh `DB_NAME()` trước khi ghi dữ liệu.

```powershell
$previous = $env:HOTELBOOKING_CONNECTION_STRING
try {
    $env:HOTELBOOKING_CONNECTION_STRING = 'Server=localhost\SQL2025DEV;Database=HotelBookingDB_T01;Integrated Security=True;TrustServerCertificate=True;'
    dotnet run --project tests/HotelBookingManagement.Smoke/HotelBookingManagement.Smoke.csproj
} finally {
    $env:HOTELBOOKING_CONNECTION_STRING = $previous
}
```

Mỗi lần smoke thành công tạo thêm một hồ sơ khách và một đơn hoàn tất để có thể tra cứu kết quả, sau đó đưa phòng trở lại `AVAILABLE`. Chỉ chạy với DB thử nghiệm được tạo cho task này.

### Kết quả xác minh cuối

| Kiểm tra | Kết quả |
|---|---|
| Build solution sau thay đổi | PASS — 0 warning, 0 error. |
| Unit test sau thay đổi | PASS — 37/37, 0 skipped. |
| Khởi tạo DB test từ schema/seed | PASS — tạo mới thành công, tạo lại bị từ chối. `-UseExisting` kiểm tra và sử dụng DB hiện có thành công. |
| Guard smoke | PASS — thiếu biến môi trường hoặc chọn `HotelBookingDB` mặc định đều bị từ chối trước khi ghi. |
| Smoke SQL integration | PASS — đã chạy thành công 4 lượt, lượt cuối do agent chính thực hiện đạt cả 20 assertions. |
| Ứng dụng WinForms | PASS — mở đúng binary đã build, đăng nhập Manager thành công. Dashboard hiển thị 20 phòng, 11 đơn và 14 khách, khớp với truy vấn trực tiếp vào `HotelBookingDB_T01`. |

Lượt smoke cuối tạo khách `#14`, đơn `#11`, phòng `101` và hai giao dịch `#14`/`#15`. Ngày thử nghiệm 30/12/2026, một đêm theo giá 350.000 ₫, phụ phí 125.000 ₫. Khoản thu trước khi nhận phòng là 175.000 ₫, khoản thu khi trả phòng 300.000 ₫. Tổng hóa đơn và tổng thu đều là 475.000 ₫, còn phải thu 0 ₫. Đơn hoàn tất, giờ nhận/trả được ghi vào DB, phòng chuyển `OCCUPIED` → `CLEANING` → `AVAILABLE`. Lệnh SQL kiểm tra sau test xác nhận dữ liệu.

Helper smoke ban đầu có cảnh báo NU1902/NU1903 do package bắc cầu `System.Security.Cryptography.Pkcs`. Tester đã dùng cùng package override 10.0.16 như project unit test hiện có; lượt build/run cuối không còn hai cảnh báo.

## 4. Kịch bản kiểm thử thủ công của chủ dự án

| Bước | Thao tác | Kỳ vọng |
|---|---|---|
| 1 | Mở app bằng lệnh `-UseExisting -Launch`, đăng nhập Manager. | Dashboard hiển thị dữ liệu mẫu DB T01. |
| 2 | Vào Đặt phòng, tạo khách thử mới với SĐT/CCCD chưa tồn tại; chọn ngày hôm nay đến ngày mai và một phòng Standard Single còn trống. | Tạo đơn `PENDING`, tiền dự kiến nếu phòng giá 350.000 ₫ là 350.000 ₫. |
| 3 | Vào Thanh toán, nhấp đúp đơn mới, xác nhận đặt phòng, thu 175.000 ₫ bằng tiền mặt. | Đơn `CONFIRMED`, đã thu 175.000 ₫, còn 175.000 ₫. |
| 4 | Vào Nhận và trả phòng, nhận phòng. | Đơn `CHECKED_IN`, phòng `OCCUPIED`. |
| 5 | Trả phòng, chọn thời điểm thực tế sau nhận phòng trong cùng ngày và nhập phụ phí 125.000 ₫. | Tiền phòng 350.000 ₫, tổng 475.000 ₫, còn thu 300.000 ₫. Hoàn tất thu tiền và trả phòng. |
| 6 | Xem hóa đơn và lịch sử thanh toán. | Hai giao dịch 175.000 ₫ và 300.000 ₫; tổng 475.000 ₫, số dư 0, booking `COMPLETED`. |
| 7 | Vào quản lý phòng, chọn phòng vừa trả, hoàn tất dọn dẹp. | Từ `CLEANING` chuyển về `AVAILABLE`. |

Nếu chọn phòng có giá khác, áp dụng giá phòng đang hiển thị và số tiền cọc đã nhập để tính kỳ vọng tương ứng. Đặt cọc trước nhận phòng được kiểm thử theo hành vi hiện tại của v1.0.4. Các thay đổi thiết kế như phân loại cọc, dịch vụ chi tiết, hoàn tiền một phần sẽ được thực hiện ở các task sau.

## 5. Phân công và giới hạn

- Explorer (`gpt-6-luna`) kiểm kê Git, SQL Server, migration và công cụ.
- Coder (`gpt-6.1-terra`) thêm connection override, script tạo/mở DB test và xác minh việc tạo lại bị từ chối.
- Tester (`gpt-6-luna`) xây dựng smoke helper và chạy kiểm thử trên DB test.
- Reviewer (`gpt-6.1-terra`) kiểm tra độc lập khả năng cô lập DB, giữ mặc định, các guard và assertions. Không có lỗi xác nhận được trong phạm vi review. Guard xác minh tên database, vì vậy phải dùng đúng DB riêng đã tạo và không dùng một DB chứa dữ liệu cần giữ chỉ vì tình cờ có cùng tên.

Các subagent được gọi theo model ID với hướng dẫn tương ứng trong `.codex/agents/`, vì công cụ gọi subagent của phiên hiện tại không có tham số chọn tên custom role. Agent chính tích hợp và tự xác minh trước khi bàn giao.

T01 chưa triển khai bộ migration nâng cấp mới, quy trình cọc/hoàn tiền v2 hoặc các thay đổi nghiệp vụ khác. Việc nâng cấp từ bản sao DB cũ và cơ chế cấu hình tổng quát sẽ được kiểm thử ở T03.

Luồng booking/thanh toán/nhận/trả đã kiểm tra qua service và SQL; kiểm tra UI tự động giới hạn ở mở app, đăng nhập và đọc Dashboard. Các bước nhập liệu trên UI, bản in hóa đơn và nghiệm thu thủ công thuộc danh sách kiểm thử trên của chủ dự án. Trong lúc thực hiện có thay đổi `README.md` và `.github/` xuất hiện ngoài phạm vi T01, các agent T01 chưa sửa hay tích hợp những thay đổi đó.
