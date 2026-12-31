# T02 — Thiết kế dữ liệu và lộ trình migration v2.0

Trạng thái: DONE, chủ dự án đã nghiệm thu ngày 31/12/2026 và chấp thuận D01–D12 trong [T02-Business-Rules.md](T02-Business-Rules.md). Thiết kế giữ C#/.NET 10 WinForms, BLL, DAL ADO.NET và SQL Server. Tên bảng/cột dưới đây là hợp đồng logic định hướng DDL của từng task.

Căn cứ: [schema v1.0.4](../database/schema.sql), [hai migration cũ](../database/migrations), [baseline T01](T01-Baseline-Test.md), [kế hoạch nâng cấp](Portfolio-Upgrade-Plan.md) và [backlog](../TASKS.md). T02 chỉ thiết kế; migration thực thi và kiểm thử thuộc các task tương ứng.

## 1. ERD logic

### 1.1. Khách, lịch phòng và vận hành

```mermaid
erDiagram
    Users ||--o{ Bookings : creates
    Customers ||--o{ Bookings : books
    RoomTypes ||--o{ Rooms : classifies
    Bookings ||--|{ BookingDetails : reserves
    Rooms ||--o{ BookingDetails : assigned
    BookingDetails ||--o{ RoomStays : realizes
    RoomStays ||--o{ StayGuests : hosts
    Customers ||--o{ StayGuests : occupies
    Rooms ||--o{ RoomStays : occupies
    Rooms ||--o{ RoomBlocks : blocks
    Rooms ||--o{ RoomStatusHistory : changes
    Users ||--o{ RoomStatusHistory : records
    Users ||--o{ AuditLogs : performs
    Bookings ||--o| BookingPolicies : snapshots
```

### 1.2. Tiền, dịch vụ và hóa đơn

```mermaid
erDiagram
    Bookings ||--o{ Payments : receives
    Payments ||--o{ Refunds : returns
    Bookings ||--o{ FinancialObligations : owes
    FinancialObligations o|--o{ Refunds : settles
    FinancialObligations o|--o{ Payments : collects
    Bookings ||--o{ BookingCharges : assesses
    Bookings ||--o{ ServiceUsages : consumes
    RoomStays o|--o{ ServiceUsages : locates
    Services ||--o{ ServiceUsages : snapshots
    Bookings ||--o{ Invoices : finalizes
    Invoices ||--|{ InvoiceLines : contains
    BookingCharges o|--o| InvoiceLines : snapshots
    ServiceUsages o|--o| InvoiceLines : snapshots
    RoomStays o|--o{ InvoiceLines : room_charge
    Invoices ||--o{ InvoiceTransactions : snapshots
    Payments ||--o{ InvoiceTransactions : allocates
    Refunds o|--o{ InvoiceTransactions : allocates
```

P0: một hóa đơn chốt lưu trú cho mỗi booking, nhận và trả toàn bộ phòng cùng lượt. Cardinality nhiều hóa đơn và nhiều lượt phòng cho phép mở rộng T26/T27; chưa cung cấp thao tác nhận/trả một phần hoặc chuyển phòng trong v2.0. Phí hủy/no-show được lưu thành BookingCharges và chốt chứng từ đối soát hủy riêng nếu có phí, cùng nguyên tắc bất biến; không tạo một hóa đơn lưu trú cho đơn chưa ở. Một invoice có loại STAY hoặc CANCELLATION, unique (BookingId, Kind) ở P0, không thể có đồng thời hai loại do điều kiện trạng thái. Ở P1 cần khóa/phân bổ từng phạm vi chốt.

## 2. Hợp đồng dữ liệu và ràng buộc

Tất cả PK cũ giữ nguyên; PK bảng mới là identity int/bigint theo quy mô (giao dịch, audit dùng bigint). FK bắt buộc trừ trường được ghi nullable. Giữ decimal(18,2) VND; tính và làm tròn theo chính sách nghiệp vụ tại BLL, SQL lưu cùng kết quả đã tính. Mọi thời điểm nghiệp vụ sử dụng một quy ước khách sạn UTC+07:00 (datetime2 cho giờ địa phương của baseline); không diễn giải dữ liệu cũ là UTC hoặc tự đổi ngày báo cáo. Timestamps ghi nhận mới lấy từ đồng hồ máy chủ được cấu hình đúng múi giờ; lưu nhất quán và kiểm tra ranh giới ngày. Các trường unknown đi kèm chỉ dấu nguồn/chất lượng; chỉ các hàng lịch sử được phép thiếu thông tin bắt buộc với hàng mới.

| Entity (task) | Khóa, dữ liệu và quy tắc |
|---|---|
| Users (T04–05) | UserId, Username unique, FullName, Role, IsActive, CreatedAt giữ nguyên. PasswordHash chứa định dạng version/salt/iterations của PBKDF2-HMAC-SHA256 (tham số được ghi trong hash và chọn theo benchmark T05); AuthVersion, UpdatedAt. T05 xác minh SHA-256 legacy hiện hành khi login rồi rehash mật khẩu đúng trong cùng thao tác; không cần biết mật khẩu gốc để migration. Khóa/đổi role/reset tăng AuthVersion, kiểm tra phiên và user ở BLL trong thao tác ghi. Bảo vệ Manager cuối cùng trong transaction. |
| Customers (T09, T24) | CustomerId, FullName, Phone, IdentityNumber cùng thông tin cũ. P0 giữ constraints hiện hành. T24 bổ sung DocumentType, DocumentCountry, normalized document/phone, unique document key phù hợp, bỏ unique Phone khi duyệt; không gộp hồ sơ chỉ theo SĐT. |
| RoomTypes / Rooms (T07, T29) | Giữ RoomTypeId, RoomId, RoomNumber, capacity, giá niêm yết. Rooms.Condition: CLEAN, DIRTY, UNKNOWN_LEGACY; tiếp tục hiển thị trạng thái tương thích được suy từ block/occupancy/condition. IsActive/EffectiveFrom/To cho T29 (lịch khai thác lịch sử). Không hợp nhất condition với occupancy. |
| Bookings (T07, T11–16) | BookingId, CustomerId (người đặt), CreatedBy, CreatedAt, BookingDate; Start/End kế hoạch chung là tổng min/max chi tiết; ActualCheckInAt/Out tham chiếu tổng hợp hoặc giá trị cũ có nguồn; Status, TotalAmount cũ giữ cho đường tương thích tới khi chuyển API, QuotedTotal tách khỏi final. HoldExpiresAt, ConfirmedAt, NoShowAt, ClosedAt, CloseReason, ClosedBy, RowVersion. Nguồn đặt/walk-in, yêu cầu đặc biệt nâng T25. |
| BookingPolicies (T11) | BookingId PK/FK (có thể chưa có hàng trước T11, mỗi booking mới có đúng một hàng); Version, DepositRate, DepositRequiredAmount, DepositWaivedBy/Reason, CancelDeadlineAt, LateCancelRule, NoShowRule, policy timestamp và các tham số giá/giờ; legacy marker khi chưa biết. Snapshot tại lúc đặt/xác nhận; sửa điều kiện phải audit, không áp dụng chính sách mới ngược lịch sử. |
| BookingDetails (T07–09, T14, T16) | BookingDetailId, BookingId, RoomId, PlannedStart/End, PricePerNight, NumberOfNights, Subtotal, ExpectedGuests (nullable legacy), trạng thái RESERVED/IN_STAY/RELEASED/ENDED; CapacitySnapshot, RoomNumber/Type snapshot tùy khả dụng. Start < End, giá >= 0. P0 giữ unique BookingId+RoomId; thay đổi trước check-in có audit old/new, không xóa dấu vết lưu trú. T27 mới thay thế unique nếu cần nhiều lần phân bổ cùng phòng. |
| RoomStays (T07, T15–16, T26–27) | StayId, BookingDetailId, RoomId, PlannedStart/End theo phân bổ; ActualIn/Out, Status (PLANNED, IN_HOUSE, ENDED, RELEASED), ActorIn/Out, RateSnapshot, LegacyTimeSource. P0 một lượt cho mỗi chi tiết bằng unique BookingDetailId. Detail là bản đặt, stay là thực hiện; cả hai cập nhật cùng transaction, phòng và khoảng dự kiến khớp ở P0. T27 cho phép nhiều segment không chồng nhau, liên kết PreviousStayId. |
| StayGuests (T09) | StayGuestId, StayId, CustomerId, ArrivedAt/DepartedAt (nullable khi chưa đến/chưa rời), IsPrimary, RecordedBy, unique StayId+CustomerId, kiểm tra sức chứa và trùng thời gian người lưu trú. Người đặt có thể khác khách ở. |
| RoomBlocks (T07, T29) | BlockId, RoomId, StartsAt, EndsAt nullable khi chưa xác định; Reason, State (SCHEDULED, ACTIVE, ENDED, CANCELLED), CreatedBy/At, EndedBy/At. Block mở vô hạn cho phòng đang bảo trì chưa có lịch kết thúc. Không tự động loại occupancy khi có sự cố. |
| RoomStatusHistory (T07) | HistoryId, RoomId, OldCondition, NewCondition, ChangedBy/At, Reason, BookingId/BlockId nullable; append-only. Condition không phụ thuộc việc phòng có booking tương lai. |
| Payments (T10–11) | PaymentId giữ nguyên, BookingId, Amount, Method, PaymentDate, Status PENDING/COMPLETED/FAILED, Purpose DEPOSIT/ADVANCE/SETTLEMENT/UNKNOWN_LEGACY, RecordedBy nullable legacy, OperationId unique cho hàng mới, ExternalReference nullable để đối soát. Kết quả COMPLETED không đổi khi hoàn. Dòng PENDING không tính là thu. PayerCustomerId nullable nếu biết danh tính riêng. |
| Refunds (T10–13, T19) | RefundId, PaymentId FK, ObligationId nullable, Amount > 0 cho mới, Method nullable legacy, RefundedAt nullable legacy, State PENDING/COMPLETED/FAILED, Reason, RecordedBy nullable legacy, OperationId unique, ExternalReference nullable để đối soát. Tổng hoàn thành công và khoản đang giữ chỗ xử lý không vượt gốc thành công. Hàng legacy REFUNDED có hoàn lịch sử tương ứng toàn bộ payment; Amount = 0 chỉ được phép khi LegacySource có giá trị và gắn marker legacy zero (check constraint có điều kiện). |
| FinancialObligations (T12–14, T19) | ObligationId, BookingId, Kind REFUND_DUE/COLLECT_DUE, Cause, Amount, State OPEN/SETTLED/VOID, CreatedAt/By, SourceOperationId. Refunds liên kết nghĩa vụ; tổng đã thực hiện suy từ ledger, khoản thu bổ sung có ObligationId nullable. Unique nguồn nghiệp vụ chống tạo lặp; phần dư phải giải quyết trước check-in/checkout theo chính sách. |
| BookingCharges (T12, T19–20) | ChargeId, BookingId, StayId nullable, Kind CANCELLATION/NO_SHOW/ADJUSTMENT, Label, SignedAmount, RecognizedAt, Reason, CreatedBy/At, PolicyVersion, State ACTIVE/VOID, OperationId. Dòng điều chỉnh phải có quyền và lý do; không tính lại phí đã chốt. |
| Services (T17) / ServiceUsages (T18) | ServiceId, Code unique, Name, Unit, UnitPrice >=0, IsActive; UsageId, BookingId, StayId nullable cho dịch vụ cấp đơn, ServiceId, Name/Unit/UnitPrice snapshot, Quantity >0, UsedAt, CreatedBy, State ACTIVE/VOID, RevisionOfUsageId nullable. Sửa tạo revision và void dòng cũ cùng transaction trước chốt. |
| Invoices (T20) | InvoiceId, BookingId, InvoiceNumber unique, Kind, IssuedAt/By (nullable legacy), Status FINAL/LEGACY_RECONSTRUCTED, customer/payer/room display snapshots, Currency, ChargeTotal, NetReceivedAtIssue, BalanceAtIssue, LegacyQuality. Không rebuild từ danh mục hiện tại sau lúc chốt. Chứng từ hủy phát hành sau đối soát, còn RecognizedAt của BookingCharges giữ ngày chốt phí để ghi nhận doanh thu đúng kỳ. Chứng từ lịch sử có thể chưa đủ nội dung và phải hiện nhãn tương ứng. |
| InvoiceLines (T20) | InvoiceLineId, InvoiceId, LineKind ROOM/SERVICE/CANCELLATION/ADJUSTMENT/LEGACY_TOTAL, Label, Unit, Quantity, UnitPrice, Amount, StayId/UsageId/ChargeId nullable. Tổng line = Invoice.ChargeTotal; các dòng phí/dịch vụ nguồn phải được chốt tối đa một lần. ROOM có room number/type và thời gian/đơn giá snapshot. |
| InvoiceTransactions (T20, T26) | InvoiceTransactionId, InvoiceId, PaymentId, RefundId nullable, SignedAppliedAmount, method/date snapshot; refund âm và RefundId phải thuộc PaymentId. Tổng phân bổ tuyệt đối của mỗi giao dịch không vượt giá trị thành công; trong P0 toàn bộ thu/hoàn liên quan được chốt theo booking ở đúng phạm vi hóa đơn. T26 áp dụng phân bổ có khóa và tổng hợp từng phòng. |
| AuditLogs (T06+) | AuditId, ActorUserId nullable chỉ với hệ thống/legacy, ActorKind, EventAt, Action, EntityType/EntityId, OperationId, Reason, Before/After chọn lọc. Append-only, chỉ Manager tra cứu; tránh ghi password/hash/số giấy tờ đầy đủ. |
| SchemaVersions (T03) | MigrationId unique, ScriptChecksum, AppliedAt, ApplicationVersion. Chỉ ghi khi script và kiểm chứng cùng thành công; không coi đây là audit nghiệp vụ. |

T26/T27 phải bổ sung bảng phạm vi invoice theo lượt phòng theo D09 đã duyệt, kiểm tra tổng phân bổ và aggregate status. T30 mở CashierShifts (ShiftId, UserId, OpenedAt/ClosedAt, OpeningCash, CountedCash, Difference, Reason), FK nullable trên thu/hoàn cũ; T33 mở Receivables chỉ khi chủ dự án chấp thuận phạm vi. T28 bổ sung bảng rate theo ngày và snapshot từng khoảng nếu chính sách giá phát triển. Các bảng P1/P2 này dành cho thiết kế mở rộng.

## 3. Hợp đồng ghi dữ liệu và truy vấn

- BLL cung cấp thao tác theo use case, lấy actor từ phiên đã xác thực và truyền DbConnection/DbTransaction dùng chung trong DAL khi ghi nhiều bảng. Dùng parameterized SQL, không ghép chuỗi dữ liệu người dùng. Quy tắc ở BLL và kiểm tra lại dữ liệu cạnh tranh trong transaction ở DAL.
- Lịch bán lấy các chi tiết/lượt còn hiệu lực và block giao nhau theo Start < requestedEnd AND End > requestedStart; null End của block là vô hạn. Với hai lượt đặt cùng phòng, kiểm tra thêm khoảng bàn giao 2 giờ theo D04 (giờ bắt đầu lượt sau >= giờ kết thúc lượt trước + 2 giờ); bảo trì dùng chính khoảng block đã ghi. Khi Manager điều chỉnh giờ thực tế trước nhận phải kiểm tra lại lịch và khoảng bàn giao. Booking đã hủy/hết hạn/no-show không giữ lịch; IN_HOUSE quá hạn vẫn chặn bàn giao thực tế. Chặn lịch theo deadline đã đạt bằng transition hết hạn thực sự trước khi giải phóng; tránh một màn hình xem trống trong khi ghi vẫn giữ.
- Kiểm tra xung đột và ghi cùng transaction. Đề xuất khóa dòng Rooms bằng UPDLOCK, HOLDLOCK theo RoomId tăng dần cho tất cả writers (booking, đổi, gia hạn, check-in, checkout, block); lấy thêm khóa booking, khoản thu theo thứ tự thống nhất (booking trước, phòng tăng dần, payment tăng dần). Kiểm tra lại version/status/timeline sau khóa. T08 chứng minh với hai kết nối, T10 kiểm tra hai hoàn tiền đồng thời. Deadlock xử lý rollback rồi thử lại có giới hạn cùng OperationId.
- OperationId do caller tạo một lần cho yêu cầu; unique theo operation/nguồn, kết quả cũ được trả khi retry cùng payload, payload khác bị từ chối. Quy ước này áp dụng cả tạo booking, chuyển trạng thái, thu/hoàn, nghĩa vụ và chốt invoice. Unique constraint và kiểm tra số tiền trong transaction bảo vệ cả trường hợp đồng thời từ hai cửa sổ. RowVersion kiểm soát sửa từ màn hình dữ liệu cũ.
- Hủy/expired/no-show khóa booking, xác định khoản giữ/phải hoàn, ghi phí/obligation, trạng thái terminal và giải phóng lịch trong một transaction. Hoàn thực tế có xác nhận riêng; ghi mỗi refund có giới hạn và trừ nghĩa vụ đúng một lần. Nếu hoàn ngoài hệ thống chưa xác nhận, hiển thị nghĩa vụ còn mở và yêu cầu xử lý, không ghi completed giả.
- Checkout dùng tổng phí chốt và sổ thu/hoàn thành công để kiểm tra balance = 0. Nếu còn nghĩa vụ thì lưu/hiển thị bản tính dự kiến và xử lý thu/hoàn trước; khi khóa chốt lấy lại trạng thái, version và tổng tiền. Ghi invoice, lines, transaction snapshots, trạng thái stay/booking và condition DIRTY cùng transaction; lỗi ở giữa rollback. Thao tác thu/hoàn đã xác nhận trước đó vẫn giữ lịch sử khi checkout thất bại và retry đối soát lại. Không tạo invoice lần hai.
- Index theo RoomId+PlannedStart+PlannedEnd cho lịch/blocks, BookingId cho ledger và stay, PaymentId cho refund, event time cho báo cáo/audit. FKs và unique indexes kiểm tra cả nguồn liên kết cùng booking. Không hard-delete bản ghi tài chính, lịch sử hoặc chứng từ; sửa có log/revision. T03–T22 quyết định chi tiết SQL sau khi có test fixture.

## 4. Migration dữ liệu lịch sử

### 4.1. Nguyên tắc và kiểm kê trước migration

Baseline schema có đúng 7 bảng nghiệp vụ (Users, Customers, RoomTypes, Rooms, Bookings, BookingDetails, Payments). Các migration cũ thêm ActualCheckInAt/ActualCheckOutAt và StatusNote; T01 xác minh DB mặc định có các cột đó. Phiên bản DB khác phải kiểm tra sys.tables/sys.columns/check constraints/indexes và hai migration cũ trước khi ghi nhận baseline. Lưu backup phục hồi được, schema fingerprint, row count, ID min/max, FK/orphan/duplicate, tổng tiền theo booking/status, lịch chồng và dữ liệu bất thường (booking thiếu chi tiết, thiếu actual, payment bằng 0, completed chưa đủ tiền).

Phân kỳ dữ liệu theo nguồn từng đối tượng, không theo ngày đặt giả định: LEGACY_V1_0_4, RECONSTRUCTED_LEGACY và NATIVE_V2. Hàng legacy có thể thiếu giá trị; cờ nguồn và danh sách ngoại lệ migration ghi ID, field, reason. Dữ liệu không suy ra được để null + nhãn unknown; mismatch phải đối soát, tuyệt đối không tự xóa hay sửa số tiền để qua constraint. Khi gặp sai khác làm mất tính nhất quán hoặc ảnh hưởng luồng đang diễn ra, dừng bước migration và yêu cầu xử lý có log.

### 4.2. Bản đồ chuyển đổi

| Dữ liệu hiện hữu | Backfill và kiểm chứng |
|---|---|
| Rooms.Status AVAILABLE/RESERVED/OCCUPIED/CLEANING/MAINTENANCE | AVAILABLE/RESERVED -> CLEAN nếu xác nhận ý nghĩa cũ; CLEANING -> DIRTY; OCCUPIED -> UNKNOWN_LEGACY trong khi occupancy từ booking CHECKED_IN; MAINTENANCE -> block mở (ngày bắt đầu không biết, StartsAt kỹ thuật = thời điểm cutover, cờ LegacyStartUnknown, bảo toàn StatusNote), condition UNKNOWN_LEGACY. Status mâu thuẫn booking đưa vào báo cáo đối soát. Không tạo lịch bảo trì trước cutover khi không có bằng chứng. |
| Bookings/BookingDetails | Giữ CustomerId, UserId và tất cả ID, planned dates header sao chép xuống detail, giá/nights/subtotal cũ giữ nguyên. Tạo ánh xạ một stay cho mỗi detail; CLOSED/CANCELLED không giữ lịch, trạng thái cụ thể theo status gốc. Actual header giữ nguyên; per-stay actual chỉ suy được khi nghiệp vụ cũ cập nhật tất cả phòng đồng thời và dữ liệu nhất quán, gắn nguồn LEGACY_BOOKING_WIDE; thiếu giữ null. Không biến PENDING/CONFIRMED quá hạn cũ thành no-show khi không biết chính sách; kiểm tra riêng tại cutover. |
| Sức chứa và khách | Người đặt giữ nguyên; không tự thêm StayGuests hoặc giả định số khách bằng capacity. ExpectedGuests null legacy, bổ sung khách thực tế với audit trước nhận mới. Đơn đang ở cũ có thể checkout qua chế độ legacy khi dữ liệu lịch sử thiếu, không giả tạo khách. |
| Policy | Cọc, hạn, phí chưa có lịch sử để null/LEGACY_UNKNOWN. Đơn đang hoạt động cần quản lý duyệt policy chuyển tiếp trước thao tác mới liên quan, không áp dụng phí hồi tố. |
| Payments COMPLETED | Giữ PaymentId, số tiền, phương thức, PaymentDate; mục đích/người thu unknown legacy. |
| Payments REFUNDED | Giữ bản ghi nguồn, migrate status thu thành COMPLETED và một Refund COMPLETED toàn bộ cùng PaymentId, Amount, RefundedAt null, method unknown (chỉ biết cách thu), reason LEGACY_FULL_REFUND, nguồn/ID legacy unique. Chỉ biết ngày thu gốc. Không phân loại hoàn vào một ngày tùy ý; báo cáo unknown riêng. |
| Payments PENDING | Giữ PENDING, không thu/hoàn trong tổng. |
| Hóa đơn cũ | Giữ Booking.TotalAmount cuối kỳ làm số tổng nguồn. Không có bảng invoice/line/phụ phí riêng; nếu tính lại được phòng từ dữ liệu actual/header và giá snapshot theo quy tắc v1.0.4, phần chênh TotalAmount - room charge thành LEGACY_ADJUSTMENT (có dấu, không gán nhãn dịch vụ cụ thể). Nếu thiếu/không khớp dữ liệu, một dòng LEGACY_TOTAL bằng TotalAmount và ghi thiếu breakdown. Số hóa đơn hiển thị cũ nếu có thể xác định theo thuật toán v1; không gán ngày/người lập giả. Tên/phòng hiện tại chỉ là ảnh tái dựng ở cutover, gắn nhãn; in lại từ snapshot tái dựng sau đó. |

Đối chiếu T10 cho mỗi booking: net trước = SUM(Amount WHERE legacy Status=COMPLETED); net sau = SUM(thu COMPLETED) - SUM(hoàn COMPLETED). Gross thu lịch sử sau = COMPLETED + REFUNDED gốc; gross hoàn lịch sử = REFUNDED gốc. Ví dụ 300.000 đã thu + 200.000 REFUNDED -> gross 500.000, refund 200.000 ngày chưa biết, net 300.000. Không dùng kết quả tổng bằng nhau để bỏ qua đối soát từng PaymentId và booking.

Báo cáo cũ có thể đã gán refund vào ngày thu; T21 giải thích chênh lệch kỳ, duy trì đối chiếu tổng lịch sử và khoản hoàn chưa biết ngày. Tổng thu ròng theo kỳ có ngày xác định kèm chú thích legacy; không suy doanh thu từ cọc.

## 5. Thứ tự nâng schema theo task

| Task | Đơn vị migration đề xuất và hợp đồng tương thích |
|---|---|
| T03 | Baseline fingerprint và version ledger, runner SQL, backup/restore test, cấu hình DB test và fixture legacy. Fresh install từ schema baseline rồi chạy chuỗi migration cùng phiên bản; không chạy lại script có checksum khác. |
| T04–05 | M004 thêm AuthVersion/UpdatedAt, M005 nâng định dạng PasswordHash và cơ chế rehash khi login; giữ account/ID. |
| T06 | M006 AuditLogs, index theo actor/time/object, bắt đầu ghi audit thật từ đây. |
| T07 | M007 thêm chi tiết lịch, RoomStays, điều kiện phòng, blocks/history; backfill và tương thích các cột header/status cũ. |
| T08 | M008 index lịch và ràng buộc phù hợp; sửa writers cùng sử dụng giao thức khóa trước khi mở luồng mới. |
| T09 | M009 ExpectedGuests, StayGuests và snapshot capacity; dữ liệu legacy thiếu có marker. |
| T10 | M010 ledger Refunds, fields payment, unique operation, backfill gross/refund/net và chuyển reader/writer của payment cùng migration. |
| T11 | M011 policy snapshots, mốc hạn và cọc; quy tắc trước check-in; vẫn đọc đơn legacy có policy unknown. |
| T12 | M012 obligation, BookingCharges, liên kết refund; workflow hủy nhất quán. |
| T13 | M013 mở trạng thái EXPIRED/NO_SHOW trong constraint và đóng mốc deadline; không bulk đổi đơn lịch sử một cách suy diễn. |
| T14–16 | M014–016 bổ sung RowVersion/operation tracking nếu chưa có, lịch sửa và actual/actor/giá gia hạn; kiểm chứng mọi writer tuân theo T07–08. |
| T17–18 | M017 Services; M018 ServiceUsages với snapshot, nguồn revision, liên kết booking/stay. |
| T19 | M019 chốt công thức phí, khoản điều chỉnh/đối soát, dùng lại ledger; không tự tạo thu/hoàn. |
| T20 | M020 Invoices, InvoiceLines, InvoiceTransactions, backfill legacy theo 4.2; cutover toàn bộ đường đọc/in. |
| T21 | M021 nếu cần view/index báo cáo theo ngày phát sinh, unknown và loại nguồn; đối chiếu theo invoice/ledger. |
| T22–23 | Kiểm tra upgrade toàn chuỗi, fresh install cùng schema/version, AT-01–17, rollback/retry, đóng gói; chỉ bỏ cột compatibility khi không còn reader cũ và đối chiếu đạt. |
| T24–33 | Mỗi task P1/P2 có migration riêng theo backlog khi được duyệt; giữ forward compatibility và không chạy trong v2.0. |

Mã migration là dự kiến theo task; T03 chọn quy ước ID chi tiết. Từng mốc phải chạy cùng binary tương thích với schema mới; khi thay reader/writer phải cutover đồng bộ. Không cho binary cũ ghi DB sau khi semantics Payments/Rooms đã đổi. Nếu có cột cũ phục vụ chuyển tiếp thì chỉ một nguồn authoritative, cập nhật projection trong cùng transaction và có test đối chiếu.

### Quy trình chạy từng migration (T03 triển khai)

1. Xác nhận connection string, database name và version; runner test từ chối DB mặc định. Dừng writers trong cửa sổ nâng cấp được chủ dự án duyệt; chặn chạy app schema mismatch.
2. Sao lưu/restore bản test riêng, checksum script, kiểm tra tiền đề và xuất kết quả kiểm kê trước. Không chỉnh DB gốc trong lúc thử migration.
3. Acquire application lock riêng database, chạy DDL/backfill trong transaction với XACT_ABORT ON và TRY/CATCH; kiểm tra invariant, ghi SchemaVersions cùng commit. Các thao tác ngoài transaction nếu cần có trình tự và checkpoint riêng, có kiểm thử khôi phục.
4. Lặp lại cùng version phải skip đã áp dụng đúng checksum; sai checksum/thiếu dependency/dữ liệu lỗi dừng có thông báo. Không backfill lặp hoặc nhân đôi refund/invoice.
5. Chạy fixture SQL: counts + ID/FK + money gross/net per booking + overlap + trạng thái + null legacy + snapshot. So sánh fresh install và upgrade (tables, columns, constraints, indexes, schema version); 2 lần chạy, lỗi giữa transaction, chạy song song runner; lưu evidence.
6. Nâng cấp lỗi trước commit rollback; lỗi sau commit nhưng trước mở writers khôi phục backup đã test. Nếu đã có dữ liệu v2 mới, ưu tiên fix-forward/reconcile có sao lưu; restore backup phải có quyết định chủ dự án vì có thể mất giao dịch phát sinh. Chỉ mở lại app khi schema/version và đối soát thành công.

## 6. Liên kết nghiệm thu

- Quy tắc, quyền, policy và ca kiểm thử theo mã audit nằm trong [T02-Business-Rules.md](T02-Business-Rules.md).
- Các quan hệ ERD tương ứng trực tiếp với nhóm US (Users/AuditLogs), GU (Customers/StayGuests), BK/ST/RM (Bookings/Details/Stays/RoomBlocks), FN (Policies/ledger/charges/services/invoices), RP (ledger/invoice/lịch và nguồn thời gian), QA (SchemaVersions, transaction, fixtures và tài liệu).
- T03–T22 sẽ thực hiện migration và xác minh SQL; T02 duyệt tính đầy đủ của thiết kế, logic và khả năng bảo toàn lịch sử.
