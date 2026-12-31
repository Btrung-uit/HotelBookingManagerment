# T03 — Cấu hình kết nối, migration và kiểm thử SQL

Phạm vi QA-01, QA-03. Tiếp nối [T02 đã nghiệm thu](T02-Handover.md) và [baseline T01](T01-Baseline-Test.md). T03 thiết lập lộ trình cài/nâng schema theo phiên bản, giữ nguyên dữ liệu nghiệp vụ v1.0.4; D01–D12 là hợp đồng cho các task sau. Đặc biệt, D12 chưa chuyển đổi các khoản REFUNDED lịch sử thành Refunds khi chưa đến T10.

## 1. Cấu hình ứng dụng

Ứng dụng WinForms đọc cấu hình một lần khi kết nối lần đầu, theo thứ tự ưu tiên:

1. Biến môi trường `HOTELBOOKING_CONNECTION_STRING`.
2. File JSON do `HOTELBOOKING_CONFIG_FILE` chỉ định hoặc file `hotelbooking.local.json` cạnh executable.
3. Chuỗi mặc định cũ `localhost\SQL2025DEV / HotelBookingDB` khi không có cấu hình.

File cấu hình có dạng:

```json
{
  "ConnectionString": "Server=localhost\\SQL2025DEV;Database=HotelBookingDB_T03_example;Integrated Security=True;TrustServerCertificate=True;"
}
```

Khi dùng server/DB cá nhân thay hai giá trị tương ứng. File local không được commit. Nếu cung cấp cấu hình lỗi, ứng dụng hiển thị lỗi thay vì chuyển sang cơ sở dữ liệu mặc định. `TestConnection` xác minh 50 cột bắt buộc của bảy bảng v1.0.4 (gồm các cột từ hai migration cũ); nếu đã có ledger thì chỉ chấp nhận đúng hai ID, checksum và nguồn đã biết của baseline và M003. Kiểm tra chi tiết kiểu cột, default, identity, khóa và chỉ mục thuộc migration runner. T03 vẫn cho phép mở DB v1.0.4 chưa có ledger để duy trì tương thích; khi áp dụng các migration tiếp theo phải đồng bộ schema và binary theo kế hoạch.

Ví dụ cấu hình theo tiến trình PowerShell (thay DB bằng tên đã tạo):

```powershell
$env:HOTELBOOKING_CONNECTION_STRING = 'Server=localhost\SQL2025DEV;Database=HotelBookingDB_T03_example;Integrated Security=True;TrustServerCertificate=True;'
dotnet run --no-build --project src/HotelBookingManagement
```

Đổi connection qua file JSON bằng cách xóa biến override trong phiên hiện tại rồi đặt `HOTELBOOKING_CONFIG_FILE` tới đường dẫn file. Chuỗi sử dụng quyền Windows hoặc SQL Authentication của người dùng (không lưu mật khẩu thực tế trong repository).

## 2. Lệnh migration

Từ thư mục gốc repo, build solution một lần. Tool CLI trong `src/HotelBookingManagement.Migrations` yêu cầu biến connection string riêng và tham số `--database` trùng tên DB. Không tự tạo/xóa database: tạo DB rỗng hoặc restore bản sao bằng SQL Server trước khi chạy. Các ví dụ bên dưới giả định database mẫu riêng đã được tạo trên server tương ứng.

```powershell
$env:HOTELBOOKING_CONNECTION_STRING = 'Server=localhost\SQL2025DEV;Database=HotelBookingDB_T03_example;Integrated Security=True;TrustServerCertificate=True;'
dotnet run --no-build --project src/HotelBookingManagement.Migrations -- --database HotelBookingDB_T03_example --mode install --demo
dotnet run --no-build --project src/HotelBookingManagement.Migrations -- --database HotelBookingDB_T03_example --mode status
dotnet run --no-build --project src/HotelBookingManagement.Migrations -- --database HotelBookingDB_T03_example --mode upgrade
```

- `install` chạy trên DB trống; `--demo` nạp seed minh họa trong lần cài mới. Bỏ `--demo` nếu không cần dữ liệu demo.
- `upgrade` dùng cho DB v1.0.4 hiện hành có hai migration cũ hoặc DB đã được đánh phiên bản. Xác minh baseline rồi ghi nhận nguồn LEGACY/FRESH. Không nạp seed lần nữa.
- `status` xem ledger và trạng thái các script. Đối với DB cũ chưa có ledger, chỉ báo trạng thái chưa đánh phiên bản.
- Tool giữ khóa SQL application lock theo DB, chạy các batch trong transaction, rollback toàn bộ nếu lỗi. Từ chối lệnh chuyển context, transaction hoặc dynamic EXEC trong script migration; phân tách GO bên ngoài literal/comment và kiểm tra @@TRANCOUNT/XACT_STATE sau mỗi batch. Runner chấp nhận script đáng tin cậy trong repo; không dùng nó làm sandbox cho SQL không rõ nguồn.
- Bảng `dbo.SchemaVersions` lưu `BASELINE_V1_0_4`, `M003_001_SchemaVersions`, checksum SHA-256 của script (UTF-8, LF, loại BOM), thời điểm áp dụng, phiên bản ứng dụng, nguồn và fingerprint metadata cột, default, identity. Baseline `database/schema.sql` và các script đã áp dụng được giữ bất biến về nội dung, thêm script mới trong `database/migrations/versioned/` theo ID tuần tự, không sửa script đã phát hành.
- Nếu trước đây DB không có các cột `ActualCheckInAt`, `ActualCheckOutAt`, `StatusNote`, runner từ chối adopt; dùng hai migration legacy sau khi xác nhận context đích, kiểm tra và backup. Hai migration cũ chứa `USE HotelBookingDB` nên chỉ thực hiện trên đúng DB được xác nhận hoặc chỉnh context thủ công trên bản sao. Không áp dụng các script đó máy móc lên database khác.

## 3. Sao lưu và khôi phục

Trước khi nâng schema thực tế, dừng ứng dụng ghi dữ liệu, xác nhận instance/DB, backup đầy đủ bằng SSMS hoặc SQL Server, kiểm tra backup và restore sang một DB mới với đường dẫn file độc lập. Sử dụng bản sao để kiểm tra migration, đối chiếu ID, FK, số lượng và tổng tiền trước/sau. Chỉ mở lại writers khi phiên bản và kết quả kiểm tra đồng nhất.

Nếu transaction migration lỗi trước commit, rollback giữ nguyên trạng thái ban đầu. Nếu đã commit nhưng chưa mở writers, khôi phục bản sao đã xác minh khi cần. Sau khi có giao dịch mới trên DB đích, cần đối soát và quyết định riêng trước khi restore do nguy cơ mất dữ liệu phát sinh.

Fixture T03 tạo các DB chuyên biệt để thử cài mới, nâng từ backup legacy và rollback/retry. Mọi thao tác ghi kiểm thử phải dùng DB do fixture tạo với tiền tố `HotelBookingDB_T03_` và context được xác minh. DB mặc định và DB T01 được giữ riêng.

## 4. Chạy lại SQL integration

PowerShell tại thư mục gốc (SQL Server và sqlcmd cần sẵn sàng, tài khoản Windows có quyền tạo DB/backup/restore test):

```powershell
dotnet build HotelBookingManagement.slnx --disable-build-servers -m:2 --nologo -v minimal
dotnet test HotelBookingManagement.slnx --no-build --disable-build-servers --nologo -v minimal
./scripts/T03-TestDatabase.ps1 -Server 'localhost\SQL2025DEV'
```

Runner tạo nhóm tên test mới theo từng lượt, từ chối ghi đè nếu trùng tên, chạy trực tiếp DLL Debug đã build. Giữ DB và backup để chủ dự án kiểm tra. `-RepositoryRoot` cho phép trỏ thư mục source; cần build tại đúng source đó trước. Nếu muốn chạy lại, dùng cùng lệnh trong phiên mới. Không dùng script này để nâng cấp database thực tế.

Ca read-only kiểm tra kết nối sử dụng BLL/DAL thực và đăng nhập demo:

```powershell
$env:HOTELBOOKING_CONNECTION_STRING = 'Server=localhost\SQL2025DEV;Database=HotelBookingDB_T03_20261231_111629_Fresh;Integrated Security=True;TrustServerCertificate=True;'
dotnet run --project tests/HotelBookingManagement.Smoke --no-build -- --connection-only --database HotelBookingDB_T03_20261231_111629_Fresh
```

Chỉ mode mới yêu cầu tên DB T03 chính xác và không ghi vào DB; mode smoke T01 truyền thống vẫn giữ guard DB T01.

## 5. Kết quả chạy thực tế

- Nhánh `feat/portfolio-t03-migrations` bắt đầu từ develop `c774f76`. Schema/seed và hai migration legacy giống tag v1.0.4.
- Build solution cuối PASS, 0 warning, 0 error. Unit tests PASS 46/46 (37 hồi quy cũ và 9 ca cấu hình).
- Preflight riêng PASS cài mới seeded và BLL login; lượt đầu của fixture phát hiện tổ hợp tham số sqlcmd không tương thích, sửa xong chạy hai lượt đầy đủ. Lượt 2 mở rộng đối soát SHA-256 cả bảy bảng và timestamp, JSON config, checksum guard startup.

| Kiểm tra | Lượt 1 (111425) | Lượt 2 (111629) |
|---|---|---|
| Cài mới có seed và rỗng, replay | PASS | PASS |
| Backup COPY_ONLY, RESTORE VERIFYONLY, restore DB độc lập | PASS | PASS |
| Upgrade v1.0.4 → ledger, schema và số tiền giữ nguyên | PASS | PASS |
| Hash dữ liệu tất cả bảy bảng và thời gian tạo trước/sau | Đối chiếu một phần | PASS |
| Fresh/upgrade business schema và dữ liệu seed | PASS | PASS |
| BLL login và kết nối ứng dụng qua env | PASS | PASS |
| Kết nối qua JSON và guard checksum app | Chưa có ca | PASS |
| Checksum script sai, rollback script THROW sau DDL, inline COMMIT bị từ chối | PASS | PASS |
| Default Payment.Status sai bị từ chối, ledger chưa tạo | PASS | PASS |
| Mismatch tên DB, fixture từ chối default trước khi mở kết nối | PASS | PASS |
| Hai tiến trình cài cùng DB | PASS, đúng 1 thành công | PASS, đúng 1 thành công |

Bản seed có 2 user, 10 khách, 4 loại phòng, 20 phòng, 7 booking, 8 chi tiết và 7 payment (6 COMPLETED tổng 9.550.000 đồng, 1 REFUNDED 350.000 đồng). Hai lượt đều giữ nguyên các tổng. Runner báo 1 booking COMPLETED thiếu actual checkout và không tự sửa thời điểm hoàn/nhận/trả lịch sử. Bảng version có đúng hai dòng, nguồn FRESH/LEGACY tương ứng; các migration còn chờ là 0.

### DB và backup nghiệm thu

Instance SQL Server: `localhost\SQL2025DEV`.

| Database | Mục đích |
|---|---|
| `HotelBookingDB_T03_20261231_111629_Fresh` | App demo để chủ dự án mở và đăng nhập bằng cấu hình T03 |
| `HotelBookingDB_T03_20261231_111629_Upgrade` | Bản sao v1.0.4 nâng cấp |
| `HotelBookingDB_T03_20261231_111629_Empty` | Cài mới không seed |
| `HotelBookingDB_T03_20261231_111629_Legacy` | Bản nguồn legacy |
| `HotelBookingDB_T03_20261231_111629_Failure` | DB rỗng sau rollback |
| `HotelBookingDB_T03_20261231_111629_Concurrent` | Hai tiến trình cài / checksum guard |
| `HotelBookingDB_T03_20261231_111629_Drift` | Baseline cố ý sửa default để kiểm tra từ chối |

Các DB của lượt 1 (`HotelBookingDB_T03_20261231_111425_*`) và preflight cũng được giữ lại. Chỉ dùng Fresh/Upgrade của lượt cuối làm DB nghiệm thu; preflight có fingerprint thử nghiệm từ trước sửa reviewer. Backup của hai lượt nằm trong thư mục backup mặc định SQL Server, tên `T03_20261231_111425.bak` và `T03_20261231_111629.bak`. Không ghi SQL vào DB mặc định hoặc DB T01; không xóa DB test tự động.

### Hướng dẫn nghiệm thu

1. Dùng kết nối env hoặc file JSON ở mục 1, trỏ tới Fresh hoặc Upgrade của lượt cuối. Mở app đã build, đăng nhập `admin / Admin@123` hoặc `receptionist / Reception@123` (tài khoản seed trên DB test).
2. Kiểm tra danh sách phòng, khách, booking và payment giống dữ liệu v1.0.4. Có thể chạy lệnh `status` để xem BASELINE_V1_0_4, M003_001_SchemaVersions và Pending migrations: 0.
3. Nếu đổi cấu hình đến instance/DB khác, xác minh đúng target; file JSON sai hoặc version ledger không tương thích phải nhận thông báo lỗi.
4. Xác nhận T03 đạt yêu cầu để chuyển DONE; T04 mới bắt đầu sau nghiệm thu.

Phạm vi chưa xác minh: thao tác UI WinForms trực tiếp ở T03 (đã kiểm tra qua connection/startup guard và AuthService thật), SQL Authentication hay server từ xa do fixture chạy Windows Authentication trên instance cục bộ. Không nâng DB thực tế; các migration nghiệp vụ D01–D12 tiếp tục theo backlog.

## 6. Phân công và rà soát

- Coder (GPT-6.1 Terra): CLI, ledger, checksum và baseline validation.
- Tester (GPT-6 Luna): fixture, backup/restore, đối chiếu và các ca lỗi/cạnh tranh.
- Reviewer (GPT-6.1 Terra): rà soát migration và configuration; phát hiện thiếu default/identity validation, lệnh transaction giữa dòng và guard schema còn hẹp. Agent chính tích hợp sửa và kiểm thử lại.
- Agent chính: cấu hình, unit tests, startup guard, tích hợp solution, điều phối build/SQL integration, tài liệu và cập nhật backlog. Phiên điều phối chưa xác nhận model chính xác là Sol. Không dùng Astra. Tối đa hai subagent đồng thời, một đầu mối chạy build/test/SQL.
- Graphify: tra caller/definition của DatabaseConnection trước khi chỉnh; xác nhận lại bằng code. Không suy luận tiết kiệm token từ kích thước graph.

## 7. Mức tiêu thụ token ghi nhận

Ảnh chụp usage T03 từ mốc chủ dự án bắt đầu task đến thời điểm hoàn thiện tài liệu (trừ lượt T02 trước mốc; chỉ gồm agent T03, trước đồng bộ Graphify cuối và commit):

| Phiên | Sự kiện usage | Cached input | Uncached input | Output | Tổng |
|---|---:|---:|---:|---:|---:|
| Agent chính | 127 | 21,719,921 | 114,436 | 33,135 | 21,867,492 |
| Coder (Terra) | 34 | 4,728,038 | 136,500 | 16,856 | 4,881,394 |
| Tester (Luna) | 46 | 7,126,698 | 191,732 | 32,297 | 7,350,727 |
| Reviewer (Terra) | 13 | 2,195,771 | 169,324 | 3,543 | 2,368,638 |
| Tổng | 220 | 35,770,428 | 611,992 | 85,831 | 36,468,251 |

Các sự kiện token_count có usage là lượt ghi nhận, chưa xác minh tương ứng 1:1 model calls. Token input có bao gồm context được cache; không quy đổi thành chi phí hoặc hạn mức.
