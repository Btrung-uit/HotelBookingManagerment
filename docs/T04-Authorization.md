# T04 — Phân quyền tập trung và xác thực phiên

## Phạm vi và ma trận quyền

T04 triển khai phần US-02 và kiểm tra phiên của US-03 theo [quy tắc T02](T02-Business-Rules.md#2-actor-và-quyền-đã-duyệt). Các quyền hiện hành được kiểm tra tại `AuthorizationService` và các điểm gọi service.

| Nghiệp vụ hiện có | Manager | Receptionist |
|---|---|---|
| Xem dashboard, phòng, loại phòng, khách và đơn | Có | Có |
| Thêm/sửa khách, tạo/xác nhận/hủy đơn và hoàn đúng số tiền được phép, nhận/trả phòng, thu tiền | Có | Có |
| Dọn phòng, báo và hoàn tất bảo trì | Có | Có |
| Thêm/sửa/xóa phòng và loại phòng | Có | Chỉ xem |
| Xóa hồ sơ khách chưa có giao dịch | Có | Không |
| Phụ thu khi checkout | Có | Không |
| Tra cứu đơn thanh toán và chứng từ theo từng đơn | Có | Có |
| Báo cáo tài chính, xuất CSV, lịch sử giao dịch toàn hệ thống | Có | Không |

Việc giới hạn xóa khách và CRUD phòng cho Manager là quyết định triển khai đối với các thao tác quản trị, xóa dữ liệu hiện có. Các thao tác quản lý tài khoản, đổi mật khẩu, audit và chính sách cọc/hoàn/điều chỉnh hoàn chỉnh sẽ được thực hiện theo thứ tự backlog đã duyệt.

## Cơ chế thực thi

- `AuthService` xác thực thông tin đăng nhập; chỉ nội bộ tầng Business thiết lập phiên. ID phiên được giữ riêng và dùng để xác minh `CreatedBy` khi tạo booking.
- `AuthorizationService.Demand` truy vấn tài khoản theo ID trên DB mỗi lần gọi nghiệp vụ yêu cầu quyền, kiểm tra `IsActive` và vai trò hợp lệ. Thiếu phiên, tài khoản bị khóa/xóa hoặc không có quyền hiện tại sẽ bị từ chối. Khóa/xóa tài khoản làm mất phiên; quyền thay đổi cập nhật thông tin phiên ngay trong lần kiểm tra.
- API công khai khởi tạo bộ xác thực với repository thật. Constructor nhận `IUserRepository` cho test là nội bộ, chỉ assembly unit test được cấp quyền truy cập. Các kiểm tra diễn ra trước nghiệp vụ ghi và truy vấn dữ liệu; riêng checkout phụ thu kiểm tra lại quyền Manager ngay trước lời gọi transaction sau các bước tra cứu nghiệp vụ.
- MainForm xác minh khi vào màn hình, khi chuyển module và mỗi 10 giây khi form chính đang hoạt động. Khi bị hạ quyền, báo cáo đang mở bị loại bỏ và các nút được cập nhật. Khi phiên mất hiệu lực, ứng dụng quay lại màn hình đăng nhập. Giao diện phòng/loại phòng, khách, thanh toán và checkout phản ánh quyền hiện hành; mọi thao tác ghi vẫn phải qua service.

T04 không cần thay đổi schema hoặc sửa dữ liệu legacy. Việc kiểm tra quyền dùng kết nối đọc trước thao tác ghi. Nếu một tài khoản bị khóa hoặc thay đổi quyền đúng lúc giữa lần kiểm tra cuối và transaction ghi, thao tác đã bắt đầu có thể hoàn tất. Việc đồng bộ nguyên tử quyền với transaction cần mở rộng hợp đồng DAL và được lưu là giới hạn hiện tại. Việc phân quyền trực tiếp trên SQL Server ngoài ứng dụng cũng thuộc phạm vi quản trị DB của người vận hành.

## Hướng dẫn nghiệm thu

DB riêng dùng cho T04: `HotelBookingDB_T04_20270102_Acceptance` trên `localhost\SQL2025DEV`, được cài mới bằng migration runner T03 và seed demo. Khởi chạy từ thư mục gốc repository bằng PowerShell:

```powershell
$env:HOTELBOOKING_CONNECTION_STRING = 'Server=localhost\SQL2025DEV;Database=HotelBookingDB_T04_20270102_Acceptance;Integrated Security=True;TrustServerCertificate=True;'
dotnet run --no-build --project src/HotelBookingManagement
```

1. Đăng nhập `admin` (`Admin@123`). Kiểm tra mục báo cáo, danh mục loại phòng, nút thêm/sửa/xóa phòng và lịch sử giao dịch toàn hệ thống đều khả dụng.
2. Đăng xuất, đăng nhập `receptionist` (`Reception@123`). Kiểm tra ẩn báo cáo doanh thu và lịch sử giao dịch toàn hệ thống; vẫn xem được loại phòng, nhưng các nút ghi danh mục/phòng và xóa khách bị khóa. Kiểm tra tra cứu đơn thanh toán, thêm/sửa khách và thao tác trạng thái phòng còn khả dụng.
3. Khi mở checkout, kiểm tra trường phụ thu chỉ cho Manager nhập. Tài khoản Receptionist vẫn có thể checkout theo nghiệp vụ thông thường.
4. SQL smoke dưới đây mô phỏng thay đổi vai trò và khóa tài khoản trong khi phiên đang đăng nhập, sau đó phục hồi trạng thái tài khoản mẫu. Chỉ chạy với DB T04 đã cô lập.

```powershell
dotnet run --no-build --project tests/HotelBookingManagement.Smoke -- --t04-authorization --database HotelBookingDB_T04_20270102_Acceptance
```

Nghiệm thu của chủ dự án đang chờ sau khi bàn giao T04.

## Kết quả kiểm thử và bàn giao (02/01/2027)

| Kiểm tra | Kết quả |
|---|---|
| Build solution | PASS, 0 warning, 0 error |
| Unit test | PASS 57/57, gồm 11 ca mới về quyền và phiên |
| T04 SQL smoke | PASS 15 xác nhận trên DB riêng; Manager ghi danh mục, Receptionist bị từ chối CRUD loại phòng, báo cáo và phụ thu checkout; nâng/hạ quyền khi phiên đang mở; khóa tài khoản làm mất phiên. |
| T01 SQL smoke hồi quy | PASS; booking #12, phòng 101, thu 175.000 ₫, trả phòng với tổng 475.000 ₫, số dư 0 ₫, dọn xong phòng `AVAILABLE`. |
| UI Manager | PASS đăng nhập, báo cáo hiện và mở được, quản trị phòng/khách và lịch sử giao dịch toàn hệ thống khả dụng. |
| UI Receptionist | PASS đăng nhập, báo cáo và lịch sử giao dịch toàn hệ thống ẩn; không thể bấm CRUD phòng/loại phòng hoặc xóa khách; thêm/sửa khách và xem loại phòng khả dụng; mở checkout đơn #2 được, trường phụ thu bị khóa. |
| UI quyền thay đổi | PASS nâng/hạ quyền ngay trong phiên, tên vai trò và mục báo cáo cập nhật khi điều hướng; khóa tài khoản hiển thị cảnh báo và quay lại LoginForm. |

Kiểm tra SQL cuối cùng xác nhận cả hai tài khoản demo hoạt động đúng vai trò ban đầu, không còn loại phòng tạm T04. Ứng dụng nghiệm thu đang mở tại LoginForm trên DB T04 (PID 24824 tại thời điểm bàn giao). Không kiểm tra thao tác sửa quyền qua UI quản lý tài khoản vì module này thuộc T05. Trường phụ thu của Manager được xác minh qua luồng checkout service hồi quy; kiểm tra trực tiếp trường này trên UI Manager còn dành cho nghiệm thu.

Rà soát độc lập phát hiện hai đường có thể vượt quyền khi truyền repository xác thực giả vào constructor công khai hoặc hạ quyền Manager giữa các bước checkout. Đã sửa cả hai và thêm kiểm thử hồi quy. Lỗi trùng tên biến trong smoke ở build lần đầu được sửa; build cuối và toàn bộ các kiểm tra trên đều thành công.

### Phân công và usage

| Vai trò | Model | Phần việc |
|---|---|---|
| Coder | GPT-6.1 Terra | Kiểm tra quyền/phiên và tích hợp Business |
| Tester | GPT-6 Luna | Unit test, điều chỉnh test cũ, SQL smoke |
| Reviewer | GPT-6.1 Terra | Rà soát độc lập đường gọi service và checkout |
| Agent chính | GPT-6 | Tích hợp, UI, xử lý review, build/test, nghiệm thu kỹ thuật |

Snapshot usage trước khi hoàn thiện bàn giao, từ mốc tạo nhánh T04 (loại 10 sự kiện đầu của thread dùng để đóng T03). Gồm agent chính và ba subagent, có 230 sự kiện `token_count`, cached input 20.706.447, uncached input 335.640, output 66.388, tổng 21.108.475 token. Đây là mốc quan sát từ log phiên, các lượt bàn giao/commit sau mốc này chưa được tính. Không có số lượt gọi model chính xác độc lập với sự kiện usage. Không suy ra chi phí từ số token cached.

Graphify kiểm tra độ mới phát hiện `TASKS.md`, `docs/T03-Configuration-Migration.md`, `docs/T04-Authorization.md` cần refresh ngữ nghĩa. Hoãn refresh tài liệu theo quy trình T04 vì quyết định và trạng thái được đọc trực tiếp từ source; graph code do hook commit cập nhật. Không đo benchmark truy xuất trong task này.
