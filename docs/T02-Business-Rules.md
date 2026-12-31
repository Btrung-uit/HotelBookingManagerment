# T02 — Quy tắc nghiệp vụ và các quyết định đã chốt

Chủ dự án đã chấp thuận toàn bộ chính sách **D01–D12** ngày 31/12/2026. Đây là baseline nghiệp vụ đã nghiệm thu cho các task tiếp theo; các phương án khác chỉ được lưu để tham khảo khi có quyết định thay đổi phạm vi/chính sách. Tên trạng thái là hợp đồng thiết kế, chưa khẳng định ứng dụng hiện tại đã hỗ trợ. Phạm vi và thứ tự thực hiện theo [TASKS.md](../TASKS.md), các vấn đề hiện trạng theo [kế hoạch nâng cấp](Portfolio-Upgrade-Plan.md). Xem [thiết kế dữ liệu và migration](T02-Data-Design.md).

## 1. Các quyết định chủ dự án đã chốt

| Mã | Chính sách | Quyết định đã duyệt | Lý do và phương án khác đã cân nhắc |
|---|---|---|---|
| D01 | Cọc | Cọc yêu cầu 30% tổng tiền phòng dự kiến, làm tròn lên đến đồng. Xác nhận đơn và thu cọc là hai thao tác, Manager có thể miễn hoặc điều chỉnh mức cọc với lý do. Snapshot phiên bản chính sách lúc đặt; ghi mức cọc và mốc xác nhận lúc xác nhận. | Dễ minh họa cọc và cho phép khách trả nhiều lần. Có thể chọn tỷ lệ khác hoặc không bắt buộc cọc. |
| D02 | Giữ chỗ và no-show | Giữ đơn `PENDING` tối đa 24 giờ kể từ tạo hoặc đến 18:00 ngày đến, lấy mốc sớm hơn. Nếu đặt sau mốc 18:00 ngày đến thì xác nhận ngay, không tạo đơn chờ đã hết hạn. `CONFIRMED` chưa nhận phòng đủ điều kiện xử lý no-show từ mốc muộn hơn giữa 18:00 ngày đến và hai giờ sau xác nhận. Lễ tân thực hiện xử lý, không tự chuyển chỉ do đồng hồ. | Có thời hạn rõ, đơn xác nhận sát giờ vẫn có thời gian đến và người vận hành kiểm tra khách. Có thể chọn khoảng giờ khác hoặc tự động xử lý sau khi xây job đáng tin cậy. |
| D03 | Hủy và no-show | Hủy trước 24 giờ so với giờ nhận dự kiến hoàn toàn bộ thu ròng. Hủy trong 24 giờ hoặc no-show giữ tối đa mức cọc yêu cầu và không vượt thu ròng, phần còn lại cần hoàn. Manager được giảm phí kèm lý do. | Quy tắc có thể giải thích và bảo vệ giới hạn số tiền. Có thể áp dụng biểu phí khác, gồm miễn phí hoặc cố định. |
| D04 | Giờ và tiền phòng | Giờ chuẩn nhận 14:00, trả 12:00 theo giờ Việt Nam. Giá mỗi đêm snapshot khi đặt; tính chênh lệch ngày lưu trú thực tế, tối thiểu một đêm. Đến sớm/trả muộn được Manager xử lý bằng điều chỉnh có lý do trong P0, biểu phí tự động thuộc T28. Trả sớm tính lại theo số đêm thực tế, tối thiểu một đêm. Dành 2 giờ giữa giờ trả và giờ nhận lượt kế tiếp. | Dễ đối chiếu AT-13. Có thể giữ phí toàn kỳ hoặc dùng biểu phí giờ chi tiết nếu chủ dự án chọn. |
| D05 | Ngoại lệ và sức chứa | Không nhận vượt sức chứa. Thiếu cọc chỉ Manager cho phép nhận với lý do; lưu mức thiếu và người duyệt. Không nhận phòng chưa sạch, đang bảo trì hoặc còn khách; khách đến ngoài mốc giờ quy định cần Manager duyệt và kiểm tra lại lịch. | Chặn ghi sai trạng thái vật lý và giao dịch. Có thể bổ sung giường phụ hoặc vai trò duyệt khác thành chính sách riêng. |
| D06 | Hoàn tiền và hủy | Hủy, tính phí và ghi khoản phải hoàn cùng transaction, giải phóng lịch ngay. Hoàn tiền là giao dịch riêng, chỉ ghi thành công sau khi đã thực hiện, còn lại hiển thị chờ hoàn. Receptionist được thực hiện đúng số tiền được phép, Manager duyệt giảm phí hoặc điều chỉnh. | Không giữ lịch vô thời hạn vì chờ thao tác trả tiền, vẫn nhìn thấy nghĩa vụ hoàn. Có thể yêu cầu hoàn trước hủy nếu chủ dự án muốn. |
| D07 | Doanh thu | Ghi nhận doanh thu phòng, dịch vụ và điều chỉnh theo ngày phát hành hóa đơn. Phí hủy/no-show ghi nhận riêng theo ngày chốt phí hủy. Cọc chưa quyết toán là số dư khách trả trước, không cộng doanh thu. Báo cáo dòng tiền theo ngày thu/hoàn thực tế. P1 công suất tính theo phòng-đêm, loại phòng bị khóa khai thác khỏi mẫu số theo khoảng hiệu lực. | Tách thời điểm nhận tiền và cung cấp dịch vụ, tránh đếm cọc hai lần. Có thể chọn kỳ ghi nhận khác trước khi thực hiện T21. |
| D08 | Đổi đơn đã cọc | Tính lại giá và mức cọc. Nếu thiếu thì hiển thị và yêu cầu thu thêm hoặc Manager phê duyệt ngoại lệ trước nhận phòng. Nếu cọc vượt mức yêu cầu nhưng thu ròng chưa vượt tổng giá trị mới, giữ phần dư như tiền trả trước để khấu trừ lúc chốt; nếu thu ròng vượt tổng giá trị mới dự kiến, ghi nghĩa vụ hoàn phần vượt, chặn nhận phòng/tiếp tục quyết toán đến khi xử lý. | Giữ dấu vết tiền, tránh mất cọc khi đổi lịch. Có thể cho phép giữ khoản dư theo thỏa thuận nếu chủ dự án chọn. |
| D09 | Nhóm nhiều phòng | P0 nhận/trả toàn bộ đơn cùng lúc, ghi từng phòng và khách riêng. P1 T26 nhận/trả từng phòng, mỗi phòng hoặc nhóm phòng được chốt một hóa đơn con; tiền thu/hoàn được phân bổ có kiểm soát, tổng phân bổ không vượt số dư giao dịch gốc. Booking hoàn tất khi mọi phòng đã trả hoặc đã hủy và mọi nghĩa vụ được xử lý. | Đáp ứng P0 và mở đường cho đoàn, tránh sử dụng cùng tiền cọc hai lần. Có thể chọn một hóa đơn toàn đoàn ở T26. |
| D10 | Người thanh toán | Mặc định người đặt là người thanh toán, có thể chọn một hồ sơ khách khác khi thu/chốt, lưu snapshot tên trên chứng từ. Một hóa đơn có một người thanh toán. | Dễ đối chiếu chứng từ. Có thể mở rộng nhiều người thanh toán và chia hóa đơn ở giai đoạn sau. |
| D11 | Dịch vụ và điều chỉnh | Lễ tân ghi dịch vụ, sửa/hủy dòng chưa chốt với lý do. Manager quản lý giá danh mục và điều chỉnh tiền. Dòng đã chốt chỉ xử lý bằng chứng từ điều chỉnh có kiểm soát, không sửa snapshot hóa đơn. | Giữ lịch sử giá và khả năng đối soát. Có thể cho lễ tân quyền điều chỉnh trong hạn mức được định nghĩa. |
| D12 | Báo cáo lịch sử thiếu thông tin | Giao dịch hoàn cũ không biết ngày được tách mục “chưa rõ ngày hoàn”, không đưa vào kỳ theo ngày. Hóa đơn lịch sử tái dựng được gắn nhãn và thể hiện dữ liệu thực sự còn lưu. | Tránh đưa số liệu vào kỳ sai hoặc khẳng định nội dung cũ không có. Có thể bổ sung dữ liệu từ chứng từ sau đối soát. |

Ví dụ D01–D03: giá dự kiến 1.666.666 đồng, cọc yêu cầu 500.000 đồng. Thu ngày 01/05 lúc 10:00, khách hủy muộn ngày 02/05, phí được Manager giảm còn 100.000 đồng. Hệ thống ghi phải hoàn 400.000 đồng. Đến khi hoàn thành ngày 03/05 mới ghi giao dịch hoàn 400.000 đồng ngày đó. Thu ròng là 100.000 đồng. Nếu chưa hoàn, số phải hoàn còn 400.000 đồng. Mức phí ví dụ được Manager giảm theo D03, không phải phí mặc định.

Ví dụ D02–D04: đơn tạo 01/05 lúc 10:00, đến 03/05 lúc 14:00 thì hạn chờ xác nhận là 02/05 lúc 10:00. Đơn đã xác nhận chưa nhận phòng sau 03/05 18:00 có thể được đánh dấu no-show sau khi lễ tân xác minh. Khoảng thuê 03/05 14:00 đến 05/05 12:00, trả thực tế 04/05, giá 700.000 đồng/đêm thì tiền phòng một đêm là 700.000 đồng. Nếu đã thu 1.000.000 đồng và không có dịch vụ/điều chỉnh khác, phải hoàn 300.000 đồng trước checkout.

## 2. Actor và quyền đã duyệt

Mỗi thao tác ghi kiểm tra phiên, tài khoản còn hoạt động và quyền hiện tại ở service. Giao diện thể hiện quyền nhưng không thay thế kiểm tra tại service. Manager và Receptionist là nhân viên đăng nhập, khách đặt, khách lưu trú và người thanh toán là các vai trò dữ liệu có thể trùng hoặc khác nhau.

| Thao tác | Manager | Receptionist |
|---|---|---|
| Quản lý tài khoản, vai trò, khóa/mở, đặt lại mật khẩu | Có | Không |
| Đổi mật khẩu của chính mình, đăng xuất | Có | Có |
| Xem/tạo/sửa đơn, xác nhận, nhận/trả, gia hạn, walk-in | Có | Có, theo điều kiện nghiệp vụ |
| Hủy, xử lý hết hạn/no-show theo chính sách, thu/hoàn trong số được phép | Có | Có |
| Miễn/giảm cọc, duyệt nhận thiếu cọc, giảm phí hủy, điều chỉnh tiền | Có, cần lý do | Không |
| Thêm khách, ghi/sửa/hủy dịch vụ chưa chốt, hoàn tất dọn phòng, ghi bảo trì | Có | Có, cần lý do khi sửa/hủy hoặc bảo trì |
| Quản lý giá và trạng thái dịch vụ/loại phòng | Có | Xem |
| Báo cáo tài chính, tra cứu audit | Có | Xem chứng từ và đơn liên quan để tác nghiệp |

Không cho khóa, hạ quyền hoặc xóa Manager hoạt động cuối cùng. Lịch sử giữ khóa ngoại người thực hiện. Ghi audit đối tượng, hành động, actor, thời điểm, lý do và giá trị cần thiết trong transaction nghiệp vụ, không ghi mật khẩu, hash hoặc số giấy tờ đầy đủ.

## 3. Use case và trạng thái

### 3.1. Booking và từng phòng

| Từ | Sang | Điều kiện và tác động |
|---|---|---|
| mới | `PENDING` | Có khách đặt, phòng và khoảng hợp lệ, khóa/kiểm tra lịch cùng transaction tạo đơn. Ghi hạn giữ và chính sách snapshot. |
| `PENDING` | `CONFIRMED` | Đơn còn hạn và người dùng xác nhận. Có thể thu cọc sau xác nhận. |
| `PENDING` | `EXPIRED` | Đến hạn giữ và người dùng xử lý. Giải phóng lịch, xử lý thu/hoàn theo chính sách đã lưu nếu có thu. |
| `PENDING`, `CONFIRMED` | `CANCELLED` | Trước nhận phòng, ghi lý do, phí và nghĩa vụ hoàn cùng giải phóng lịch. P0 hủy toàn đơn. |
| `CONFIRMED` | `NO_SHOW` | Đến hạn D02, chưa nhận phòng, người thực hiện xác minh và lưu lý do. Quyết toán theo D03, giải phóng lịch. |
| `CONFIRMED` | `CHECKED_IN` | Đủ cọc hoặc ngoại lệ D05, tất cả phòng sạch, không bảo trì/chiếm dụng thực tế, đủ dữ liệu khách và sức chứa. Walk-in hoàn tất các bước tạo/xác nhận/thu cần thiết trước nhận. |
| `CHECKED_IN` | `COMPLETED` | Đã chốt phí, thu/hoàn đủ để số dư bằng 0, phát hành hóa đơn, ghi giờ trả và chuyển phòng sang cần dọn trong transaction. |

`EXPIRED`, `CANCELLED`, `NO_SHOW`, `COMPLETED` là trạng thái kết thúc. Hoàn tiền sau hủy cập nhật nghĩa vụ tài chính, không mở lại trạng thái booking. Không chuyển trực tiếp `PENDING` sang `CHECKED_IN`. Việc xác nhận/hủy/no-show/check-in cạnh tranh phải kiểm tra trạng thái mới nhất trong transaction.

Sơ đồ trạng thái booking P0:

```mermaid
stateDiagram-v2
    [*] --> PENDING
    PENDING --> CONFIRMED
    PENDING --> EXPIRED
    PENDING --> CANCELLED
    CONFIRMED --> CANCELLED
    CONFIRMED --> NO_SHOW
    CONFIRMED --> CHECKED_IN
    CHECKED_IN --> COMPLETED
    EXPIRED --> [*]
    CANCELLED --> [*]
    NO_SHOW --> [*]
    COMPLETED --> [*]
```

P0 đặt nhiều phòng có chi tiết riêng và check-in/check-out cùng một thao tác đơn. Trạng thái chi tiết đặt phòng: `RESERVED → IN_STAY → ENDED` hoặc `RESERVED → RELEASED` khi hủy/hết hạn/no-show. Lượt phòng tương ứng: `PLANNED → IN_HOUSE → ENDED` hoặc `PLANNED → RELEASED`. Tại P0 mỗi chi tiết có một lượt, cập nhật cả hai trong transaction. P1 T26 cho phép nhiều trạng thái cùng tồn tại, tổng hợp `CONFIRMED` khi chưa phòng nào nhận và còn phòng giữ, `CHECKED_IN` khi có phòng đang ở hoặc đã trả nhưng vẫn còn phòng chưa kết thúc, `COMPLETED` khi mọi phòng đã trả/hủy và tài chính hoàn tất. Nếu toàn bộ bị hủy trước khi có lượt ở thì booking `CANCELLED`. T27 chuyển phòng bằng kết thúc lượt phòng cũ và tạo lượt mới cùng transaction, giữ lịch sử và giá áp dụng, không làm tăng số khách hoặc thu hai lần.

### 3.2. Lịch và tình trạng phòng

Khoảng chiếm lịch và bảo trì dùng quy ước `[bắt đầu, kết thúc)`. Hai khoảng giao nhau khi `bắt đầu A < kết thúc B` và `bắt đầu B < kết thúc A`. Thời điểm hiển thị theo múi giờ khách sạn Asia/Ho_Chi_Minh. Phòng đang có khách hoặc đang cần dọn vẫn có thể đặt cho tương lai nếu khoảng yêu cầu trống, nhưng chỉ được bàn giao khi khách cũ đã trả, phòng sạch và không bảo trì. Khách quá hạn tiếp tục chiếm dụng thực tế, cảnh báo đơn kế tiếp và chặn bàn giao dù lịch dự kiến đã kết thúc. Gia hạn kiểm tra lịch mở rộng, bảo trì và khóa phòng trong cùng transaction trước khi cập nhật, thất bại giữ lịch và giá cũ.

Tình trạng vật lý và chiếm dụng là hai trục độc lập. `UNKNOWN_LEGACY` cần xác minh/dọn trước khi bán giao phòng mới. Vật lý `CLEAN → DIRTY` khi trả phòng, `DIRTY → CLEAN` sau hoàn tất dọn có người và giờ. Bảo trì mở/kết thúc bằng khoảng chặn và nhật ký có người, lý do, thời điểm, có thể tồn tại khi đang có khách. Kết thúc bảo trì không tự xác nhận phòng sạch. Chiếm dụng `VACANT → OCCUPIED` khi nhận và `OCCUPIED → VACANT` khi trả thực tế. Các khoảng bảo trì đã biết phải được xét cùng lịch booking. Giờ chuẩn trả 12:00 và nhận 14:00 tạo khoảng 2 giờ để dọn; với đặt trước/ngoài giờ, áp dụng thời gian bàn giao tối thiểu 2 giờ giữa hai lượt kế tiếp (D04), kiểm tra xung đột cả khoảng bàn giao. Walk-in chỉ nhận sau khi phòng sạch và đủ thời gian trước đơn kế tiếp. Thao tác tạo bảo trì giao lịch hiện hữu phải cảnh báo và yêu cầu xử lý xung đột, không âm thầm thay đổi booking.

### 3.3. Tiền và hóa đơn

Khoản thu và từng lần hoàn là các giao dịch riêng, số tiền dương, phương thức, người thực hiện, thời điểm và mục đích được lưu. `PENDING → COMPLETED` hoặc `PENDING → FAILED` đối với thao tác cần xác nhận, giao dịch thành công không chỉnh sửa/xóa để thay lịch sử. Trạng thái tiền hiển thị được suy ra từ thu thành công, hoàn thành công, mức cọc và nghĩa vụ hoàn đang mở, không thay thế trạng thái booking. Các trạng thái có thể hiển thị gồm chưa thu, thiếu cọc, đủ cọc/miễn, còn phải thu, chờ hoàn và đã đối soát.

`Thu ròng = tổng thu thành công − tổng hoàn thành công`. `Phải thu = max(0, tổng phí − thu ròng)` và `phải hoàn = max(0, thu ròng − tổng phí)` khi chốt. Tổng hoàn thành công cùng khoản hoàn đang giữ chỗ cho một khoản thu không được vượt khoản thu đó. Hoàn đang xử lý giữ hạn mức nhưng chưa trừ thu ròng; chỉ giao dịch hoàn thành công mới làm giảm tiền thu ròng. Phí hủy là dòng chi phí riêng. Với hoàn từ nhiều khoản thu, phân bổ rõ từng nguồn; không đánh dấu cả khoản thu thành hoàn khi hoàn một phần. Cơ chế retry dùng khóa thao tác duy nhất và kiểm tra payload, transaction khóa nguồn tiền cùng nghĩa vụ hoàn, trả kết quả cũ khi yêu cầu hợp lệ lặp lại. Nếu chuyển tiền ngoài hệ thống, trạng thái phải phản ánh kết quả xác nhận thực tế và lưu mã tham chiếu để đối soát trước thử lại.

Hóa đơn phát hành một lần cho phạm vi thanh toán đã chốt, số duy nhất, snapshot khách, phòng, thời gian, giá, số lượng, dịch vụ, điều chỉnh và các khoản thu/hoàn. Dữ liệu nguồn thay đổi không làm đổi bản in. Checkout P0 chỉ hoàn tất khi không còn phải thu hoặc phải hoàn. Với hủy/no-show có phí, chốt phí tại lúc kết thúc booking và phát hành chứng từ hủy bất biến khi khoản hoàn đã đối soát; ngày chốt phí được lưu riêng để tính doanh thu. Khi lỗi trước commit, hóa đơn, booking, giờ trả, trạng thái phòng và các giao dịch cùng phạm vi rollback; với thao tác tiền bên ngoài, ghi trạng thái chờ và đối soát trước retry, không coi rollback SQL là hoàn tác chuyển tiền thực tế.

## 4. Hợp đồng báo cáo theo kỳ

Kỳ từ ngày A đến ngày B (bao gồm B) được truy vấn từ 00:00 ngày A đến trước 00:00 ngày B+1 giờ khách sạn. Cùng phạm vi lọc thì báo cáo và export dùng chung dữ liệu/công thức.

| Chỉ số | Quy tắc đã duyệt D07 |
|---|---|
| Gross thu, gross hoàn, thu ròng | Tổng khoản thu COMPLETED theo PaymentDate, tổng Refund COMPLETED theo RefundedAt xác định; chênh gross thu - gross hoàn. Hoàn thiếu ngày trình bày ở mục riêng. |
| Tiền cọc/trả trước chưa quyết toán | Net thu của booking chưa chốt lưu trú/phí hủy tại mốc báo cáo, tách khoản phải hoàn đang mở; không cộng doanh thu. Tính số dư lũy kế trước mốc thời gian, phần lịch sử thiếu ngày phải có chú thích. |
| Doanh thu phòng, dịch vụ, điều chỉnh | Nhóm theo InvoiceLines của invoice FINAL, ngày IssuedAt (tách invoice legacy không rõ ngày); phí hủy/no-show từ BookingCharges theo ngày RecognizedAt, tránh đếm lại chứng từ hủy. |
| Đối soát | Tổng phí, gross thu/hoàn, net, phải thu/phải hoàn theo booking; booking lưu trú đã chốt P0 có balance 0. |
| Công suất P1 (T31) | Phòng-đêm đã sử dụng thực tế / phòng-đêm có thể khai thác × 100%; một phòng-đêm theo ngày bắt đầu đêm, loại phần bảo trì/ngừng khai thác trong khoảng chuẩn của đêm. Phòng còn khách quá hạn vẫn tính ở thực tế. |
| ADR / RevPAR P1 (T31) | ADR = doanh thu phòng của các phòng-đêm lưu trú kỳ / số phòng-đêm đã sử dụng; RevPAR = cùng doanh thu phòng / số phòng-đêm khả dụng. Phân bổ giá phòng snapshot theo đêm sử dụng để cùng mẫu kỳ, có thể khác kỳ ghi nhận hóa đơn; mẫu số 0 hiển thị không xác định. |

Ví dụ P1: 10 phòng × 2 đêm = 20 phòng-đêm, có 2 phòng-đêm bảo trì, bán và thực tế sử dụng 9 phòng-đêm với doanh thu phòng phân bổ 4.500.000 đồng. Công suất 50%, ADR 500.000 đồng, RevPAR 250.000 đồng. Đây là quy tắc T31 đã duyệt, không thuộc triển khai T02 hay v2.0.

## 5. Kịch bản kiểm chứng thiết kế

| Use case | Kiểm tra và ví dụ liên quan |
|---|---|
| UC01 Quản lý người dùng và phân quyền | AT-01/02, đăng nhập, khóa, gọi trực tiếp service trái quyền, đổi mật khẩu. |
| UC02 Đặt lịch, bảo trì, sửa đơn | AT-03/04/05/17, đặt phòng tương lai, xung đột, hai kết nối, lỗi giữa transaction, đổi lịch đã cọc. |
| UC03 Khách và nhận phòng | AT-06/07, sức chứa, danh sách theo phòng, cọc và ngoại lệ, walk-in, phòng bẩn/bảo trì. |
| UC04 Thu/cọc, hủy, hoàn, hết hạn | AT-08/09/10/17, ví dụ thu 500.000, phí 100.000, hoàn 400.000 vào ngày khác, đồng thời và thử lại. |
| UC05 Gia hạn, dịch vụ và checkout | AT-11/12/13/14/15/17, xung đột gia hạn, snapshot dịch vụ, hoàn dư, in lại, dọn phòng và rollback. |
| UC06 Nâng dữ liệu và báo cáo | AT-16, đối chiếu ID, tổng thu/hoàn, hoàn không rõ ngày, phụ phí và hóa đơn tái dựng. |
| UC07 Tác nghiệp nâng cao P1 | Đoàn nhận/trả riêng, chuyển phòng, biểu giá giờ, danh sách khách, giao ban, bàn giao ca, công suất. |

## 6. Liên kết đầy đủ 35 mã audit với phạm vi

Các task liệt kê là nơi triển khai hoặc hoàn thiện, T02 đưa ra hợp đồng thiết kế. P0/P1/P2 theo phân kỳ backlog, một số audit chia nhiều task và nhiều mức.

| Mã | Use case | Task | Phạm vi | Thực thể / hợp đồng dữ liệu |
|---|---|---|---|---|
| US-01 | UC01 | T05 | P0 | Users |
| US-02 | UC01 | T04 | P0 | Users, AuditLogs |
| US-03 | UC01 | T04–T05 | P0 session và tài khoản theo backlog | Users |
| US-04 | UC01–UC05 | T06 và task nghiệp vụ | P0 | AuditLogs |
| GU-01 | UC03 | T09 | P0 | Customers, BookingDetails, StayGuests |
| GU-02 | UC07 | T24 | P1 | Customers |
| GU-03 | UC07 | T24 | P1 | RoomStays, StayGuests |
| BK-01 | UC02 | T07–T08 | P0 | BookingDetails, RoomStays, RoomBlocks |
| BK-02 | UC02 | T14 | P0 | Bookings, BookingDetails, BookingPolicies, FinancialObligations |
| BK-03 | UC04 | T13 | P0 | Bookings, BookingPolicies, FinancialObligations |
| BK-04 | UC07 | T25 | P1 | BookingDetails, RoomBlocks |
| BK-05 | UC03, UC07 | T15, T25 | P0 walk-in, P1 nguồn/ghi chú | Bookings, RoomStays |
| ST-01 | UC03 | T15 | P0 | Bookings, RoomStays, StayGuests, BookingPolicies |
| ST-02 | UC03, UC07 | T07, T26 | P0 nền dữ liệu, P1 nhận/trả riêng | BookingDetails, RoomStays, InvoiceTransactions |
| ST-03 | UC05 | T16 | P0 | RoomStays, BookingDetails |
| ST-04 | UC07 | T27 | P1 | RoomStays, StayGuests, RoomBlocks |
| ST-05 | UC05, UC07 | T19, T28 | P0 tính cơ sở, P1 chính sách giờ nâng cao | BookingPolicies, RoomStays, InvoiceLines |
| FN-01 | UC04 | T10–T11, T14 | P0 | BookingPolicies, Payments |
| FN-02 | UC04 | T10, T12–T14 | P0 | Payments, Refunds, FinancialObligations, BookingCharges |
| FN-03 | UC05 | T10, T19 | P0 | BookingCharges, Refunds, FinancialObligations |
| FN-04 | UC05 | T17–T20 | P0 | Services, ServiceUsages, InvoiceLines |
| FN-05 | UC05, UC07 | T19, T28 | P0 snapshot cơ sở, P1 giá nâng cao | RoomTypes, BookingDetails, InvoiceLines |
| FN-06 | UC05 | T20 | P0 | Invoices, InvoiceLines, InvoiceTransactions |
| FN-07 | UC07 | T30 | P1 | CashierShifts, Payments, Refunds (P1) |
| FN-08 | UC07 | T33 | P2, cần quyết định mở phạm vi | Receivables (P2), Invoices |
| RM-01 | UC02, UC05 | T07 | P0 | Rooms, RoomBlocks, RoomStatusHistory |
| RM-02 | UC07 | T27 | P1 | RoomStays, RoomBlocks |
| RM-03 | UC07 | T29 | P1 | Rooms, RoomTypes |
| RP-01 | UC06 | T10, T21 | P0 | Payments, Refunds, BookingCharges, Invoices |
| RP-02 | UC07 | T31 | P1 | RoomStays, RoomBlocks, InvoiceLines |
| RP-03 | UC07 | T25 | P1 | Bookings, RoomStays |
| QA-01 | UC01–UC06 | T01, T03, T22 | P0 | SchemaVersions, dữ liệu fixture cho toàn bộ ERD |
| QA-02 | UC01–UC07 | T32 | P1 | Hợp đồng BLL/DAL cho toàn bộ ERD |
| QA-03 | UC06 | T01, T03, T22 | P0 | SchemaVersions |
| QA-04 | UC01–UC07 | T23, T32 | P0 release v2.0, P1 cập nhật v2.1 | ERD và snapshot chứng từ |