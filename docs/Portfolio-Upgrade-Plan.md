# Rà soát nghiệp vụ và kế hoạch nâng cấp HotelBookingManagement v2.0

## 1. Mục tiêu và phạm vi

Đưa phiên bản v1.0.4 của đồ án IT008.R12 thành một ứng dụng quản lý khách sạn độc lập (Property Management System, PMS) dành cho khách sạn nhỏ, có thể trình diễn trong portfolio ứng tuyển thực tập Software Engineer/.NET Developer.

Giả định kế hoạch do một người thực hiện bán thời gian. Giữ C#, .NET 10, WinForms, SQL Server và ADO.NET cùng kiến trúc phân tầng hiện tại. Phạm vi chính là một khách sạn, khách lẻ và khách đoàn, tính tiền theo đêm, giao dịch nội bộ tại quầy. Chức năng thanh toán trực tuyến thực tế, tích hợp OTA, đa chi nhánh, tính lương, kế toán tổng hợp và quản lý kho chi tiết thuộc giai đoạn mở rộng.

### Căn cứ rà soát

- Mã nguồn `develop` tại commit `203fe17` có nội dung tracked trùng với tag `v1.0.4` (`e60608b`).
- Đối chiếu README, [Project Blueprint v1.0](../PROJECT%20BLUEPRINT%20v1.0%20%E2%80%94%20Hotel%20%26%20Booking%20Management.md), schema, model, repository, service, form và các test hiện có.
- Ghi nhận ba nhóm nhận xét của giảng viên: quản lý nhân viên, quy trình đặt cọc/hoàn tiền và chi phí phát sinh.
- Đây là kết quả phân tích tĩnh; các tình huống được suy ra từ biểu thức điều kiện, cấu trúc dữ liệu và luồng gọi. Chưa thực hiện kiểm thử giao diện hoặc giao dịch trên dữ liệu thật, chưa có kết quả trừ điểm chi tiết của giảng viên.

## 2. Hiện trạng

Phiên bản hiện tại đã có nền tảng đăng nhập, hồ sơ khách hàng, CRUD phòng và loại phòng, đặt nhiều phòng khác loại, kiểm tra trùng lịch, nhận/trả phòng, thời gian lưu trú thực tế, thanh toán nhiều lần, hủy đơn có hoàn tiền, xem/in hóa đơn, quản lý dọn phòng và bảo trì cơ bản, báo cáo và xuất CSV. Đơn giá tại thời điểm đặt được lưu trong `BookingDetails`. Các thao tác tạo đơn, nhận/trả phòng và hủy đơn có SQL Transaction.

Các chức năng này cần được dùng lại, đồng thời thay đổi những quy tắc làm gián đoạn hoạt động thực tế.

## 3. Danh mục thiếu sót và đề xuất

Mức ưu tiên P0 là điều kiện để quy trình chính hoạt động đúng và số liệu đáng tin cậy. P1 phục vụ các tình huống thường gặp và trách nhiệm quản lý. P2 nâng giá trị trình diễn sau khi P0/P1 đạt nghiệm thu. Các mã dưới đây dùng để theo dõi issue trong kế hoạch nâng cấp.

### 3.1. Nhân viên và quản trị

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| US-01 | `Users` có vai trò và `IsActive`, repository chỉ truy vấn theo ID/username. Quản lý chưa thể tuyển, khóa hoặc chỉnh sửa tài khoản trong ứng dụng. | Manager xem, tạo, sửa, đặt lại mật khẩu, khóa/mở tài khoản. Tên đăng nhập duy nhất, giữ lịch sử đơn của người nghỉ việc và bảo vệ tài khoản Manager cuối cùng. | P0 |
| US-02 | `MainForm` ẩn báo cáo theo vai trò, kiểm tra quyền ở service còn thiếu. | Ma trận quyền Manager/Receptionist cho tài khoản, giá, báo cáo, thu/hoàn, điều chỉnh. Service từ chối thao tác trái quyền, UI phản ánh quyền tương ứng. | P0 |
| US-03 | Tài khoản kiểm tra `IsActive` lúc login, mật khẩu băm SHA-256. | Đổi mật khẩu, đặt lại mật khẩu, cơ chế băm mật khẩu có salt và hệ số công việc, lộ trình nâng cấp hash cũ, kiểm tra lại quyền/trạng thái khi thực hiện thao tác nhạy cảm. | P1 |
| US-04 | `Bookings.CreatedBy` có người tạo đơn; thiếu người thực hiện các thao tác quan trọng như hoàn tiền, nhận/trả phòng, sửa giá và trạng thái. | Lưu hoạt động, đối tượng, người thực hiện, thời gian, lý do và thay đổi cần thiết; tránh ghi mật khẩu hoặc giấy tờ đầy đủ vào log. | P0 |

Nguồn: [IUserRepository](../src/HotelBookingManagement.Data/Interfaces/IUserRepository.cs), [AuthService](../src/HotelBookingManagement.Business/Services/AuthService.cs), [UserSession](../src/HotelBookingManagement.Business/UserSession.cs), [MainForm](../src/HotelBookingManagement/Forms/MainForm.cs), [schema](../database/schema.sql).

### 3.2. Khách hàng và khách lưu trú

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| GU-01 | Một booking có `CustomerId` đại diện, dù đặt nhiều phòng. Chưa ghi người ở từng phòng và số khách. Sức chứa tồn tại trong `RoomTypes` nhưng chưa áp dụng khi đặt/nhận. | Ghi số người dự kiến và khách thực tế theo phòng; kiểm tra sức chứa; phân biệt người đặt, người lưu trú và người thanh toán. | P0 |
| GU-02 | SĐT bắt buộc, duy nhất, kiểm tra bằng regex chữ số; số giấy tờ duy nhất. Người thân dùng chung SĐT hoặc khách quốc tế có thể bị từ chối. | Cho phép liên hệ dùng chung theo chính sách, chuẩn hóa số điện thoại, xác định loại giấy tờ và nhận diện trùng hồ sơ bằng giấy tờ phù hợp. | P1 |
| GU-03 | Chưa có danh sách khách đang ở theo từng phòng và chức năng xuất danh sách lưu trú. | Lễ tân truy xuất người đang ở, phòng, giờ đến/đi, thông tin giấy tờ cần thiết; dữ liệu hiển thị theo quyền và có thể xuất theo phạm vi được phép. | P1 |

Nguồn: [Booking](../src/HotelBookingManagement.Models/Booking.cs), [RoomType](../src/HotelBookingManagement.Models/RoomType.cs), [FrmBooking](../src/HotelBookingManagement/Forms/FrmBooking.cs), [CustomerService](../src/HotelBookingManagement.Business/Services/CustomerService.cs), [schema](../database/schema.sql).

### 3.3. Đặt phòng và lịch phòng

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| BK-01 | Truy vấn phòng trống loại `OCCUPIED`, `MAINTENANCE` ngay cả khi đặt ngày tương lai. Tạo đơn ở service/repository cũng chặn theo trạng thái hiện tại. Phòng đang có khách hôm nay bị loại dù khách mới đặt tuần sau. | Phân biệt phòng sẵn sàng bàn giao hiện tại với khả năng đặt trong khoảng ngày. Kiểm tra lịch lưu trú, khoảng bảo trì và nguy cơ quá hạn bằng cùng một quy tắc ở UI, BLL và DAL. | P0 |
| BK-02 | Danh sách booking có tạo, tìm và hủy; repository có `Update` đơn giản nhưng thiếu quy trình đổi ngày/phòng và tính lại tiền. | Sửa đơn trước nhận phòng bằng transaction, kiểm tra trùng lịch trừ chính booking, tính giá chênh lệch, xử lý cọc và ghi lịch sử. Khi đổi thất bại, đơn cũ vẫn có hiệu lực. | P0 |
| BK-03 | `BookingStatusText.IsExpired` chỉ hiển thị quá hạn khi đã đến ngày trả dự kiến; trạng thái DB vẫn là `PENDING`/`CONFIRMED`. | Hạn giữ chỗ cho đơn chờ xác nhận, `NO_SHOW`/hết hạn và thao tác giải phóng lịch; áp dụng chính sách giữ/hoàn cọc và tránh xử lý lặp. | P0 |
| BK-04 | Đặt phòng có một hồ sơ chủ đơn và nhiều chi tiết phòng; thiếu màn hình lịch theo ngày/phòng và chi tiết đầy đủ của một đơn. | Màn hình lịch phòng theo tuần/tháng, mở chi tiết đơn, xem khoảng bảo trì, đến/đi hôm nay và nhận diện xung đột. | P1 |
| BK-05 | Đơn tạo tại quầy bằng cùng biểu mẫu; thiếu ghi yêu cầu đặc biệt, nguồn đặt phòng. | Hỗ trợ walk-in bằng luồng tạo đơn, xác nhận, thu cọc nếu cần và nhận phòng nhanh; ghi nguồn đặt và yêu cầu khách. | P1 |

Nguồn: [RoomRepository](../src/HotelBookingManagement.Data/Repositories/RoomRepository.cs), [BookingRepository](../src/HotelBookingManagement.Data/Repositories/BookingRepository.cs), [BookingService](../src/HotelBookingManagement.Business/Services/BookingService.cs), [BookingsControl](../src/HotelBookingManagement/Controls/BookingsControl.cs), [BookingStatusText](../src/HotelBookingManagement/UI/BookingStatusText.cs).

### 3.4. Check-in, lưu trú và check-out

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| ST-01 | `CheckInService` và DAL cho phép `PENDING` hoặc `CONFIRMED`. Check-in trước ngày đã bị chặn, nhưng chưa có một quy trình xác nhận/cọc thống nhất. | Chỉ nhận một đơn hợp lệ đã xác nhận hoặc được hoàn tất xác nhận trong luồng walk-in. Kiểm tra cọc theo chính sách, danh sách khách và trạng thái phòng. | P0 |
| ST-02 | `ActualCheckInAt` và `ActualCheckOutAt` nằm ở booking, áp dụng chung cho toàn bộ phòng; khách đoàn chưa thể nhận/trả từng phòng. | Trạng thái và giờ thực tế theo từng chi tiết phòng/lượt lưu trú. Nhận/trả từng phòng, tổng hợp trạng thái đơn và tránh thu tiền hai lần. | P1 |
| ST-03 | Thời gian trả thực tế có thể sau ngày dự kiến, nhưng thiếu gia hạn và kiểm tra đơn kế tiếp khi khách muốn ở thêm. | Gia hạn theo phòng, kiểm tra các khoảng đặt khác, cập nhật giá và ngày dự kiến; cảnh báo khách quá hạn, có phương án xử lý nếu phòng đã có người đặt. | P0 |
| ST-04 | Thiếu chuyển phòng trong khi khách đang ở, kể cả phòng hỏng. | Đổi sang phòng đủ sức chứa và trống lịch, phân bổ tiền theo thời gian/giá, cập nhật lịch hai phòng trong một transaction, bảo toàn lịch sử. | P1 |
| ST-05 | Tính số đêm bằng chênh lệch ngày, tối thiểu một đêm. Chưa có giờ chuẩn và phụ thu nhận sớm/trả muộn. | Cấu hình giờ check-in/out, chính sách nhận sớm, trả muộn, trả trước hạn; hiển thị tiền dự kiến và thực tế, kiểm tra timestamp hợp lệ và lưu lý do ngoại lệ. | P1 |

Nguồn: [CheckInService](../src/HotelBookingManagement.Business/Services/CheckInService.cs), [CheckInRepository](../src/HotelBookingManagement.Data/Repositories/CheckInRepository.cs), [Booking](../src/HotelBookingManagement.Models/Booking.cs), [FrmCheckIn](../src/HotelBookingManagement/Forms/FrmCheckIn.cs), [FrmCheckOut](../src/HotelBookingManagement/Forms/FrmCheckOut.cs).

### 3.5. Giá, dịch vụ và tài chính

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| FN-01 | Có thu tiền khi `CONFIRMED` và `CHECKED_IN`, chưa phân biệt tiền cọc giữ chỗ, trả trước và thanh toán cuối. | Thu cọc sau xác nhận và trước nhận phòng theo chính sách cấu hình; theo dõi mức yêu cầu, số thực thu, còn thiếu, chứng từ thu và ngoại lệ. | P0 |
| FN-02 | Hủy đơn cập nhật toàn bộ giao dịch `COMPLETED` thành `REFUNDED`; chưa lưu lần hoàn riêng, thời điểm, lý do, người xử lý hoặc số hoàn một phần. Báo cáo lọc theo `PaymentDate` gốc nên có thể thay đổi kỳ đã báo cáo. | Tách giao dịch thu và hoàn, liên kết hoàn với khoản thu, giữ nguyên lịch sử; hỗ trợ hoàn một phần và phí hủy, kiểm tra số tối đa được hoàn, ngăn hoàn lặp và phản ánh đúng ngày phát sinh. | P0 |
| FN-03 | Khi tổng hóa đơn nhỏ hơn số đã thu, trả phòng bị chặn và yêu cầu xử lý nhưng không có thao tác hoàn chênh lệch phù hợp tại luồng trả phòng. | Có nghiệp vụ hoàn phần thu dư và ghi nhận giao dịch; khách trả sớm/được giảm giá vẫn có thể hoàn tất checkout khi đối soát về 0. | P0 |
| FN-04 | `FrmCheckOut` chỉ nhập một số phụ phí. | Quản lý dịch vụ, ghi nhận từng dòng sử dụng theo phòng/đơn, số lượng, đơn giá đã chốt, thời điểm, người nhập. Sửa/hủy có lưu lý do; hóa đơn hiện từng dòng. | P0 |
| FN-05 | Đã chốt `PricePerNight` khi đặt; chỉ có giá cố định loại phòng và tính thực tế theo số đêm. | Giữ snapshot giá; giá theo ngày/cuối tuần nếu cần, phụ phí và giảm giá có lý do và quyền cho phép; tiền phòng từng ngày được tính nhất quán giữa báo giá, lưu trú và hóa đơn. | P1 |
| FN-06 | `FrmInvoice` dựng hóa đơn trực tiếp từ dữ liệu khách/phòng hiện tại và tổng booking; số hóa đơn suy từ booking ID. Chưa có bản chốt và dòng hóa đơn độc lập. | Chốt hóa đơn cùng chi tiết phòng, dịch vụ, điều chỉnh, số tiền đã thu/hoàn, người lập, thời điểm; xem lại/in lại cùng nội dung sau khi sửa danh mục. Hỗ trợ in PDF qua máy in PDF hoặc xuất PDF trực tiếp. | P0 |
| FN-07 | Có lịch sử giao dịch và báo cáo; thiếu bàn giao ca, tiền mặt đầu/cuối ca, đối chiếu chênh lệch. | Mở/đóng ca thu ngân, đối chiếu thu/chi theo phương thức và giải trình chênh lệch; quản lý xem lại lịch sử. | P1 |
| FN-08 | Checkout phải thanh toán hết; chưa theo dõi khách công ty hoặc khoản phải thu. | Nếu mở rộng đối tượng khách doanh nghiệp, cho phép dư nợ có phê duyệt, hạn thanh toán và báo cáo công nợ. | P2 |

Nguồn: [PaymentService](../src/HotelBookingManagement.Business/Services/PaymentService.cs), [PaymentRepository](../src/HotelBookingManagement.Data/Repositories/PaymentRepository.cs), [BookingRepository](../src/HotelBookingManagement.Data/Repositories/BookingRepository.cs), [CheckInService](../src/HotelBookingManagement.Business/Services/CheckInService.cs), [FrmInvoice](../src/HotelBookingManagement/Forms/FrmInvoice.cs), [DashboardRepository](../src/HotelBookingManagement.Data/Repositories/DashboardRepository.cs).

### 3.6. Buồng phòng và bảo trì

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| RM-01 | Có `FinishCleaning`, báo và kết thúc bảo trì; trạng thái phòng chứa cả tình trạng vật lý lẫn chiếm dụng. Chưa có nhật ký dọn dẹp/bảo trì hoặc khoảng bảo trì. | Theo dõi phòng có khách, phòng sạch/bẩn, bảo trì theo thời gian; ai xử lý, lý do, thời điểm bắt đầu/kết thúc. Đặt phòng tương lai xét lịch bảo trì đã biết. | P0 |
| RM-02 | Có thể báo bảo trì khi phòng đang có khách nhưng chưa có nghiệp vụ chuyển khách. | Cảnh báo đơn bị ảnh hưởng, hỗ trợ chuyển khách và thay đổi lịch; giữ đúng trạng thái chiếm dụng khi phòng hỏng. | P1 |
| RM-03 | CRUD phòng/loại phòng có bảo vệ dữ liệu liên quan; thiếu trạng thái ngừng kinh doanh lâu dài. | Ngừng sử dụng phòng/loại phòng, giữ dữ liệu lịch sử, không đưa vào công suất bán khi không hoạt động. | P1 |

Nguồn: [RoomService](../src/HotelBookingManagement.Business/Services/RoomService.cs), [RoomRepository](../src/HotelBookingManagement.Data/Repositories/RoomRepository.cs), [CheckInRepository](../src/HotelBookingManagement.Data/Repositories/CheckInRepository.cs).

### 3.7. Dashboard, báo cáo và đối soát

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| RP-01 | Báo cáo doanh thu chủ yếu tổng `Payments.Amount` theo trạng thái và ngày giao dịch. Chưa tách thu tiền, hoàn tiền, tiền cọc và giá trị dịch vụ đã cung cấp. | Báo cáo dòng tiền thu/hoàn ròng theo ngày phát sinh, báo cáo doanh thu phòng/dịch vụ theo chính sách ghi nhận đã chốt, số dư cọc và bảng đối soát. | P0 |
| RP-02 | `OccupancyRate = OccupiedRooms / TotalRooms` hiện tại; thiếu công suất theo kỳ và số đêm phòng. | Tính phòng-đêm bán/khả dụng theo ngày, xác định cách tính phòng bảo trì, hiển thị occupancy, ADR, RevPAR và bảng phân tích theo loại phòng. | P1 |
| RP-03 | Dashboard có danh sách trạng thái và thống kê đơn; chưa có báo cáo đầy đủ về đến/đi, no-show, quá hạn và dự báo công suất. | Chế độ giao ban lễ tân, lọc đơn đến/đi, quá hạn, no-show và phòng sắp trống, mở nhanh đơn cần xử lý. | P1 |

Nguồn: [DashboardRepository](../src/HotelBookingManagement.Data/Repositories/DashboardRepository.cs), [DashboardStats](../src/HotelBookingManagement.Models/DashboardStats.cs), [ReportsControl](../src/HotelBookingManagement/Controls/ReportsControl.cs).

### 3.8. Chất lượng phần mềm và khả năng triển khai

| ID | Hiện trạng và tác động | Yêu cầu nghiệm thu | Ưu tiên |
|---|---|---|---|
| QA-01 | Test project hiện có `CustomerServiceTests` và `RoomServiceTests`. Chưa có regression tự động cho booking, thu/hoàn tiền, nhận/trả phòng. | Unit test business rule; integration test trên SQL Server riêng cho transaction, migration, lock và rollback; kịch bản UI smoke test. | P0 |
| QA-02 | BLL có một số service khởi tạo repository trực tiếp; quy tắc kiểm tra có mặt ở nhiều tầng và dễ lệch khi sửa. | Dùng interface/constructor injection phù hợp, thống nhất quy tắc miền nghiệp vụ, DAL vẫn kiểm tra điều kiện đồng thời trong transaction. | P1 |
| QA-03 | Có hai migration SQL hiện tại; cấu hình kết nối mặc định gắn với instance `localhost\SQL2025DEV`. | Cấu hình kết nối bằng môi trường hoặc file thiết lập, migration có phiên bản, kiểm tra nâng từ schema cũ và cài mới, dữ liệu demo độc lập, hướng dẫn sao lưu/khôi phục. | P0 |
| QA-04 | README, hình ảnh, báo cáo đồ án và release đã có. | Cập nhật use case, ERD, bảng quy tắc nghiệp vụ, README tiếng Việt/Anh, data demo, kiểm thử CI nếu hạ tầng hỗ trợ và bộ cài/release có hướng dẫn. | P1 |

Nguồn: [tests](../tests/HotelBookingManagement.Tests), [DatabaseConnection](../src/HotelBookingManagement.Data/DatabaseConnection.cs), [database](../database), [README](../README.md).

## 4. Mô hình nghiệp vụ v2.0 đề xuất

### 4.1. Vòng đời đặt phòng

```mermaid
stateDiagram-v2
    [*] --> PENDING
    PENDING --> CONFIRMED: Xác nhận
    PENDING --> EXPIRED: Hết hạn giữ chỗ
    PENDING --> CANCELLED: Hủy
    CONFIRMED --> CHECKED_IN: Đủ điều kiện nhận phòng
    CONFIRMED --> NO_SHOW: Quá hạn đến
    CONFIRMED --> CANCELLED: Hủy theo chính sách
    CHECKED_IN --> COMPLETED: Hoàn tất lưu trú và đối soát
    EXPIRED --> [*]
    NO_SHOW --> [*]
    CANCELLED --> [*]
    COMPLETED --> [*]
```

Thanh toán và đặt phòng cần có trạng thái riêng. Một đơn đã xác nhận có thể chờ cọc, đã cọc hoặc được miễn cọc. Đơn có nhiều phòng tổng hợp trạng thái từ các lượt lưu trú, trong đó một số phòng có thể đến/trả khác thời điểm. Quy tắc hủy phần phòng hoặc hủy toàn bộ đơn cần được xử lý riêng.

### 4.2. Nguyên tắc tiền và phòng

- Tiền cọc được thu trước nhận phòng khi chính sách yêu cầu. Khách walk-in có thể hoàn tất xác nhận, thu tiền và nhận phòng liên tiếp. Tiền thanh toán trong lưu trú là nghiệp vụ hợp lệ.
- Tổng thu ròng = tổng giao dịch thu thành công trừ tổng giao dịch hoàn thành công. Còn phải thu = tổng chi phí đã chốt trừ tổng thu ròng. Trường hợp giá trị âm đi vào quy trình hoàn chênh lệch.
- Phí hủy phải là một dòng chi phí rõ ràng và liên quan đến quy định tại thời điểm đặt. Tính hoàn từ tổng thu ròng, khoản phải giữ và số giao dịch đã hoàn.
- Một phòng có thể đã được đặt cho nhiều khoảng thời gian không giao nhau. Phòng đang sử dụng có thể bán cho một khoảng sau giờ trả dự kiến nếu đủ thời gian bàn giao và chưa có xung đột. Khi khách chưa thực tế rời phòng, phòng chưa thể bàn giao cho khách kế tiếp.
- Kỳ bảo trì, lịch đặt và tình trạng sử dụng thực tế là ba dữ kiện cần kiểm tra. Các thao tác gia hạn/đổi phòng phải khóa và kiểm tra lịch lại khi ghi dữ liệu.
- Lưu giá đặt phòng, giá dịch vụ và thông tin hóa đơn theo bản chốt. Đơn giá danh mục thay đổi về sau không làm thay đổi giao dịch quá khứ.
- Thao tác hủy, hoàn tiền, sửa ngày/phòng, phát hành hóa đơn phải có lịch sử và được bảo vệ khi nhân viên thao tác đồng thời hoặc thử lại.

### 4.3. Đề xuất thay đổi cơ sở dữ liệu

Đây là mô hình hướng đến của v2.0, tên và cột cụ thể cần chốt ở giai đoạn thiết kế trước khi tạo migration.

| Đối tượng | Thay đổi |
|---|---|
| `Users` | Bổ sung quản trị tài khoản, thông tin xác thực và cập nhật trạng thái. |
| `Customers`, `Bookings` | Thông tin người đặt, nguồn đặt, ghi chú, điều kiện cọc/hủy tại thời điểm đặt. |
| `BookingDetails`, `RoomStays`, `StayGuests` | Chi tiết lịch từng phòng; thời gian ở thực tế, khách lưu trú theo phòng, lịch chuyển phòng. |
| `RoomBlocks`, `RoomStatusHistory` | Khoảng bảo trì/ngừng khai thác và lịch sử tình trạng buồng phòng. |
| `Services`, `ServiceUsages` | Danh mục và giao dịch sử dụng dịch vụ, đơn giá snapshot, số lượng, người ghi nhận. |
| `Payments`, `Refunds` | Mục đích khoản thu, phương thức, thời điểm, người thực hiện. Lần hoàn riêng liên kết khoản thu, số tiền và lý do. |
| `Invoices`, `InvoiceLines` | Hóa đơn đã chốt và từng dòng phòng, dịch vụ, giảm giá/phí; lưu dữ liệu cần tái tạo bản in. |
| `AuditLogs`, `CashierShifts` | Nhật ký các thao tác quan trọng và lịch sử bàn giao ca nếu triển khai. |

Migration từ v1.0.4 phải giữ ID và khóa ngoại của dữ liệu cũ, giữ các thông tin lịch sử đang có. Với `REFUNDED` cũ, ghi nhận khoản hoàn lịch sử và đánh dấu thời điểm hoàn chưa biết, vì schema cũ chỉ có ngày thu; không suy diễn ngày hoàn. Phụ phí cũ chỉ có tổng tiền thì đưa vào một dòng điều chỉnh lịch sử có nhãn rõ ràng. Kiểm tra tổng số tiền, danh sách đơn và bản in trước/sau khi nâng cấp trên bản sao DB.

## 5. Kế hoạch triển khai

Ước tính 8–10 tuần, khoảng 100–140 giờ làm việc tập trung nếu thực hiện cá nhân. P0 và một số P1 phụ thuộc trực tiếp được làm trước. Phần P1 còn lại có thể triển khai thêm nếu vượt quá thời gian dự kiến. Mỗi milestone cần có issue nhỏ, PR, kiểm thử và tài liệu nghiệm thu.

| Milestone | Thời lượng ước tính | Phạm vi | Điều kiện hoàn tất |
|---|---:|---|---|
| M0 – Thiết kế và baseline | 1 tuần | Xác định scope, actor, quy tắc cọc/hủy/giá, ERD mới, trạng thái, migration strategy, QA-01/03 nền tảng. | Có checklist nghiệp vụ, dữ liệu demo, baseline build/test và kịch bản tái hiện vấn đề. |
| M1 – Quản trị và phân quyền | 1 tuần | US-01/02/04, US-03 nếu đủ thời gian; ghi audit cho các module mới. | Thêm, khóa nhân viên, phân quyền và truy xuất lịch sử được kiểm thử ở service/UI. |
| M2 – Booking và lịch khai thác | 1–2 tuần | BK-01/02/03, GU-01, RM-01. | Đặt tương lai, đổi lịch, no-show, kiểm tra sức chứa và xung đột bảo trì hoạt động đúng trong SQL transaction. |
| M3 – Tiền cọc, hủy và hoàn | 1–2 tuần | FN-01/02, chính sách hủy, audit và nền tảng RP-01. | Demo cọc trước check-in, hủy hoàn toàn bộ/một phần và chống hoàn lặp; giao dịch báo cáo đúng ngày. |
| M4 – Vận hành lưu trú | 1–2 tuần | ST-01/03, FN-04, ST-02/04 và RM-02 theo khả năng. | Ghi nhận khách, gia hạn, sử dụng dịch vụ, các tình huống đổi phòng/nhận-trả riêng được xác nhận theo phạm vi thực tế. |
| M5 – Chốt hóa đơn và báo cáo | 1 tuần | FN-03/06, RP-01, RP-02/03 theo khả năng. | Hoàn chênh lệch, hóa đơn chốt từng dòng, kiểm tra tiền thu/hoàn và dòng tiền đúng kỳ. |
| M6 – Kiểm thử và portfolio | 1 tuần | QA-01/02/03/04, sửa regression, tài liệu, demo và release. | Bộ kịch bản P0 đạt, nâng từ DB cũ/cài mới đạt, build và test chạy thành công, có README và demo. |

Nếu thời gian hạn chế, hoàn thành và đóng băng P0 của M0–M6 trước khi mở thêm tính năng. Các mục như giá cuối tuần, cashier shift, công nợ, báo cáo nâng cao và nghiệp vụ đoàn phức tạp có thể lên v2.1. Chỉ đặt tag v2.0 khi tiêu chí P0 đã được xác minh.

## 6. Kịch bản kiểm thử chấp nhận

| Mã | Tình huống | Kết quả mong đợi |
|---|---|---|
| AT-01 | Manager tạo lễ tân mới, lễ tân đăng nhập; Manager khóa tài khoản. | Lễ tân đăng nhập được khi hoạt động, bị từ chối khi khóa, lịch sử đơn trước đó còn nguyên. |
| AT-02 | Lễ tân gọi thao tác sửa giá/quản trị tài khoản trái quyền. | Service từ chối và dữ liệu không đổi. |
| AT-03 | Phòng 101 đang có khách hôm nay, khách khác đặt tuần sau. | Đặt được nếu lịch không xung đột và phòng không bị chặn bảo trì. |
| AT-04 | Hai máy cùng đặt một phòng vào cùng khoảng thời gian. | Chỉ một giao dịch thành công; đơn thất bại không để lại chi tiết mồ côi. |
| AT-05 | Đổi ngày một đơn đã cọc sang lịch đang trống, sau đó thử lịch trùng. | Lịch và giá cập nhật ở lần thành công; lần thất bại giữ lịch, tiền, chi tiết cũ. |
| AT-06 | Một khách đặt phòng 2 người nhưng nhập 3 khách. | Hệ thống từ chối hoặc yêu cầu phương án phụ thu/sức chứa được cấu hình hợp lệ. |
| AT-07 | Đơn xác nhận yêu cầu cọc 30%, chưa đủ cọc và đến nhận. | Hiển thị tiền cần thu, áp dụng ngoại lệ có quyền nếu có. |
| AT-08 | Thu cọc 500.000 đồng ngày thứ nhất, hoàn 400.000 đồng ngày thứ hai vì phí hủy 100.000 đồng. | Lịch sử có hai giao dịch, tiền ròng 100.000 đồng, mỗi ngày báo cáo đúng số phát sinh. |
| AT-09 | Hủy đơn có cọc, sau đó thử hoàn cùng khoản thêm lần nữa. | Không tạo giao dịch hoàn vượt khoản thu được phép. |
| AT-10 | Đơn không đến sau hạn giữ phòng/no-show. | Trạng thái đúng, lịch được giải phóng và chính sách cọc thực thi một lần. |
| AT-11 | Khách xin gia hạn nhưng đêm tiếp theo phòng đã có người đặt. | Cảnh báo xung đột, không tự ghi đè lịch; cho phép chọn phương án khác. |
| AT-12 | Khách sử dụng 3 chai nước và 1 dịch vụ giặt ủi; quản lý thay đổi giá danh mục sau đó. | Hóa đơn tính theo số lượng và giá ghi nhận ban đầu. |
| AT-13 | Khách trả sớm; đã thu 1.000.000 đồng, hóa đơn 700.000 đồng. | Hoàn 300.000 đồng, hoàn tất trả phòng và không thu trùng. |
| AT-14 | Sau khi chốt hóa đơn, sửa tên khách hoặc giá loại phòng. | Hóa đơn in lại giữ nguyên nội dung đã phát hành. |
| AT-15 | Khách check-out, hoàn thành dọn phòng và đưa phòng trở lại kinh doanh. | Các trạng thái và nhật ký đúng; phòng chỉ nhận khách mới khi đủ điều kiện. |
| AT-16 | Nâng từ database v1.0.4 có các đơn đã hủy, thu tiền, hoàn tiền và nhiều phòng. | Migration bảo toàn dữ liệu, không tự đặt ngày hoàn lịch sử, đối chiếu được trước/sau. |
| AT-17 | Giả lập lỗi ở giữa tạo booking/hoàn tiền/check-out. | Transaction rollback, dữ liệu nhất quán và thao tác có thể thử lại an toàn. |

Nếu triển khai ST-02/04, bổ sung kịch bản đoàn nhận/trả lệch giờ, chuyển phòng khi đang ở và điều chỉnh giá mà không mất lịch sử.

## 7. Sản phẩm portfolio và tiêu chí release

- Ứng dụng desktop chạy được từ bản release, kèm database script và dữ liệu mẫu phục vụ demo.
- README song ngữ thể hiện vấn đề nghiệp vụ, giải pháp, ảnh giao diện mới, hướng dẫn cài đặt, phạm vi chức năng đã hoàn thành và giới hạn.
- Use case/ERD mới, sơ đồ chuyển trạng thái và sequence diagram cho đặt cọc, hủy/hoàn, gia hạn phòng và checkout.
- Bộ test tự động ở BLL và SQL integration, danh sách test chấp nhận có bằng chứng cho phiên bản release.
- Demo ngắn theo câu chuyện từ tạo tài khoản lễ tân, đặt phòng tương lai, cọc, ghi khách, dịch vụ, trả phòng, in hóa đơn đến báo cáo; thêm một nhánh hủy hoàn một phần và một nhánh đổi lịch bị trùng.
- Tài liệu migration và PR/issue theo milestone giúp thể hiện đóng góp cá nhân và quyết định kỹ thuật. Giữ release v1.0.4 làm mốc đồ án để có thể trình bày quá trình cải tiến.

Chỉ công bố các tính năng đã được kiểm thử. Nếu làm một mình, ưu tiên chiều sâu của luồng nghiệp vụ và độ tin cậy dữ liệu để có thể giải thích rõ kiến trúc, SQL transaction, phân quyền và quá trình chẩn đoán lỗi trong phỏng vấn.
