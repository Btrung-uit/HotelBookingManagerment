# T05 — Quản lý tài khoản nhân viên

## Phạm vi

- Manager có thể xem, tìm kiếm, thêm, sửa tên đăng nhập/họ tên/vai trò, khóa/mở và đặt lại mật khẩu nhân viên. Receptionist và Manager đều có thể đổi mật khẩu của chính mình.
- Tài khoản bị khóa vẫn được lưu với `UserId` ban đầu, giữ quan hệ với các đơn đã tạo. Không thể khóa hoặc hạ quyền Manager hoạt động cuối cùng.
- Kiểm tra quyền tại `StaffAccountService`; các thao tác tài khoản kiểm tra lại actor, `AuthVersion` và vai trò trong transaction của DAL. Khóa SQL ứng dụng tuần tự hóa các thay đổi tài khoản. Thao tác khóa/mở chỉ sửa trạng thái; hộp thoại sửa đối chiếu dữ liệu đã mở với bản ghi hiện tại và từ chối ghi đè thay đổi của người khác.
- `AuthVersion` tăng khi đổi username, vai trò, trạng thái hoạt động hoặc đặt lại/đổi mật khẩu. Phiên cũ mất hiệu lực ở lần xác thực tiếp theo; đổi mật khẩu chính mình yêu cầu đăng nhập lại. Sửa họ tên đơn thuần giữ phiên.

Tên đăng nhập mới dài 1–50 ký tự, gồm chữ không dấu, số, dấu chấm, gạch dưới và gạch ngang. Tên đăng nhập legacy giữ nguyên khi sửa các thông tin khác. Mật khẩu mới dài 8–256 ký tự và không được chỉ gồm khoảng trắng. Các giới hạn này là lựa chọn triển khai T05. Mật khẩu legacy hợp lệ vẫn đăng nhập và được nâng cấp mà không buộc đáp ứng độ dài mới.

## Mật khẩu và migration

Hash mới có dạng `pbkdf2-sha256$600000$<salt-base64>$<hash-base64>` với salt ngẫu nhiên 16 byte, output 32 byte và kiểm tra hash bằng so sánh thời gian cố định. Tiền tố xác định định dạng, số vòng lặp nằm trong chuỗi hash. Coder đo sơ bộ một phép tính 600.000 vòng trên máy này khoảng 221 ms. Mật khẩu SHA-256 legacy chỉ nâng cấp sau khi xác thực thành công; thao tác cập nhật dùng compare-and-set theo hash cũ, sau đó đọc lại tài khoản và kiểm tra phiên bản/quyền trước khi tạo phiên. Không có mật khẩu thô hoặc hash trong danh sách nhân viên.

Migration `M005_001_UserSecurity` bổ sung `AuthVersion int NOT NULL DEFAULT 0` kèm ràng buộc không âm và `UpdatedAt datetime2 NULL`. Dữ liệu thời điểm cập nhật của tài khoản cũ chưa biết được giữ NULL. Không đổi khóa, kích thước cột hash hoặc dữ liệu giao dịch. Runner ghi fingerprint sau từng migration, đối chiếu fingerprint mới nhất khi chạy lại; ứng dụng T05 yêu cầu đủ ledger tương thích và hai cột bảo mật.

Để kiểm thử cài mới, tạo DB rỗng chuyên biệt và chạy migration CLI. Để nâng cấp DB cũ, tạo backup và thử trên bản sao trước. Ví dụ cho DB acceptance đã tạo riêng:

```powershell
$env:HOTELBOOKING_CONNECTION_STRING = 'Server=localhost\SQL2025DEV;Database=HotelBookingDB_T05_20270102_Acceptance;Integrated Security=True;TrustServerCertificate=True;'
dotnet run --no-build --project src/HotelBookingManagement.Migrations -- --database HotelBookingDB_T05_20270102_Acceptance --mode status
dotnet run --no-build --project src/HotelBookingManagement
```

Schema v1.0.4/T04 cần chạy `--mode upgrade` với đúng tên DB đã xác nhận trước khi khởi chạy ứng dụng T05. Khi cài mới với `--demo`, seed vẫn chứa SHA-256 legacy để kiểm thử nâng cấp lúc đăng nhập; cài mới không demo không có tài khoản đăng nhập ban đầu.

## Nghiệm thu của chủ dự án

1. Đăng nhập bằng `admin` / `Admin@123`. Mở **Tài khoản nhân viên**, tạo Receptionist mới, xác nhận tên đăng nhập trùng bị từ chối, sửa họ tên/vai trò.
2. Đăng xuất và đăng nhập tài khoản vừa tạo. Receptionist không thấy mục quản lý tài khoản và có thể dùng **Đổi mật khẩu**. Kiểm tra mật khẩu hiện tại sai bị từ chối, đổi đúng yêu cầu đăng nhập lại, mật khẩu mới đăng nhập được.
3. Đăng nhập Manager, khóa tài khoản mới, xác nhận đăng nhập bị từ chối. Mở lại và đặt lại mật khẩu, kiểm tra mật khẩu mới hoạt động; tài khoản giữ nguyên mã nhân viên.
4. Thử khóa hoặc hạ quyền Manager đang hoạt động cuối cùng, xác nhận hệ thống từ chối và tài khoản vẫn hoạt động.

T05 tiếp tục giới hạn T04 đối với thao tác nghiệp vụ khác tài khoản: kiểm tra quyền ở service trước transaction ghi. Riêng các thao tác tài khoản đã kiểm tra quyền trong cùng transaction; audit đầy đủ thuộc T06.

## Kết quả kiểm thử và bàn giao (02/01/2027)

| Kiểm tra | Kết quả |
|---|---|
| Build solution | PASS, 0 lỗi, 0 warning |
| Unit test | PASS 68/68, thêm 11 ca T05 so với 57/57 của T04; khoảng 3 giây sau khi tối ưu fixture auth riêng cho unit test |
| Migration cài mới | PASS trên `HotelBookingDB_T05_20270102_Acceptance`, ledger 3 dòng và không còn migration chờ |
| Migration từ T04 | PASS trên `HotelBookingDB_T05_20270102_Upgrade` (bản sao backup/restore), chạy lại idempotent, mọi cột cũ của Users và toàn bộ dòng Bookings khớp DB nguồn; AuthVersion=0, UpdatedAt=NULL trước đăng nhập |
| Regression T03 migration | PASS 48 xác nhận, gồm cài mới/trống, nâng v1.0.4, checksum, bảo toàn schema cũ và dữ liệu, rollback, drift, concurrent install và startup guard. Lượt cuối `20270102_204315`. |
| T05 SQL smoke | PASS trên DB Upgrade: tạo tài khoản, đăng nhập, trùng username, cấm Receptionist gọi service quản trị, đổi vai trò, reset/đổi mật khẩu, khóa/mở, nâng hash legacy và vô hiệu hóa phiên. Từ chối cập nhật snapshot cũ, Manager cuối và hai lệnh khóa Manager đồng thời chỉ cho phép một lệnh ghi, giữ một Manager hoạt động. Khóa nhân viên seed không mất liên kết đơn. |
| Hồi quy đặt phòng | PASS trên DB Upgrade: booking #8, phòng 101, thu 175.000 ₫, trả phòng với tổng 475.000 ₫, số dư 0 ₫ và dọn phòng `AVAILABLE`. |
| UI Manager | PASS mở module, thêm/sửa tài khoản thử, khóa/mở và đặt lại mật khẩu. |
| UI Receptionist | PASS mục quản trị tài khoản bị ẩn; đổi mật khẩu của chính mình, hiển thị thông báo, quay về LoginForm và đăng nhập lại bằng mật khẩu mới. |

Các lỗi gặp trong quá trình kiểm thử đã được xử lý: fake repository ghi đè hash trong unit test và assertion fingerprint T03 còn giả định schema T03 không thay đổi. Lượt kiểm tra cuối đã đạt. Review độc lập phát hiện nguy cơ hộp thoại chỉnh sửa ghi đè dữ liệu vừa thay đổi đồng thời; đã thêm đối chiếu snapshot trong transaction và kiểm thử hồi quy. Hồi quy T03 chỉ tra cứu tài khoản Manager trong mode `--connection-only` để giữ hành vi read-only khi đăng nhập T05 có rehash.

DB T04 nguồn và DB mặc định không bị nâng cấp. Backup test T04 dùng cho T05 là `T05_T04_Copy_20270102_2034.bak` trong thư mục backup SQL Server. Hai lượt fixture regression T03 được giữ lại, không xóa tự động. DB acceptance T05 còn đúng hai tài khoản seed, không chứa tài khoản UI/SQL thử nghiệm của DB Upgrade. Ứng dụng nghiệm thu đang mở ở LoginForm (PID 30072 tại thời điểm bàn giao).

Chưa kiểm thử nâng cấp DB thực tế của chủ dự án hoặc giao thức audit T06. Quyền nghiệp vụ ngoài quản lý tài khoản vẫn có giới hạn đồng thời đã mô tả ở T04.

### Phân công và usage

| Vai trò | Model | Kết quả |
|---|---|---|
| Coder | GPT-6.1 Terra | Models, DAL, Business, hash và session |
| Tester | GPT-6 Luna | Unit test, fake repository, SQL smoke |
| Reviewer | GPT-6.1 Terra | Rà soát độc lập bảo mật, migration và stale edit |
| Agent chính | GPT-6 | Migration, UI, tích hợp, sửa review/tests, xác minh SQL/UI |

Snapshot usage trước bàn giao, từ mốc tạo nhánh T05 (13:27:05 UTC, loại phần đóng T04 và các lượt trước đó). Có 234 sự kiện `token_count`, 215 bản ghi gọi tool, cached input 37.661.093, uncached input 277.468, output 83.782, tổng 38.022.343 token. Thống kê gồm agent chính và cả ba subagent, các lượt bàn giao/commit sau mốc chưa tính. Số sự kiện không đồng nhất với số model call và không dùng để suy ra chi phí. T05 sử dụng tiếp thread theo yêu cầu chuyển task của chủ dự án; cached input tích lũy cao, cần ưu tiên thread mới ở T06.

Graphify freshness checker ghi nhận `TASKS.md`, `docs/T03-Configuration-Migration.md`, `docs/T04-Authorization.md`, `docs/T05-Staff-Accounts.md` chưa đồng bộ ngữ nghĩa. Hoãn refresh tài liệu theo quy trình vì các quy tắc đã đọc từ source hiện hành; hook commit cập nhật graph code. Không đo benchmark truy xuất trong task này.

Trạng thái: **READY_FOR_TEST**, chờ chủ dự án nghiệm thu.
