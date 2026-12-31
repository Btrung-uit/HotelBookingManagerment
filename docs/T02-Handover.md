# T02 — Bàn giao nghiệm thu

Trạng thái: **DONE** (chủ dự án nghiệm thu ngày 31/12/2026).

## Kết quả

- [Quy tắc nghiệp vụ](T02-Business-Rules.md) — D01–D12 đã duyệt, actor/ma trận quyền, giá/cọc/hủy/no-show, vòng đời booking, từng phòng, tiền, ví dụ số tiền và thời điểm, 7 nhóm use case, liên kết 35 mã audit đến use case, task, phạm vi và mô hình dữ liệu.
- [Thiết kế dữ liệu và migration](T02-Data-Design.md) — hai ERD logic, khóa/ràng buộc, hợp đồng ghi dữ liệu và concurrency, chuyển lịch sử v1.0.4, thứ tự nâng schema T03–T23 và ranh giới mở rộng P1/P2.
- [Backlog](../TASKS.md) — T02 DONE, T03 TODO.

## Kiểm chứng

| Nội dung | Kết quả |
|---|---|
| Số mã audit | 35/35, so sánh bằng PowerShell với bảng kế hoạch, không thiếu/thừa mã. |
| Chính sách đã duyệt | 12/12 D01–D12, chủ dự án chấp thuận toàn bộ. |
| Mermaid | Một sơ đồ trạng thái và hai ERD, kiểm tra thủ công quan hệ, tên trạng thái và các fence; chưa render Mermaid. |
| Liên kết Markdown | Các liên kết tương đối trong hai tài liệu trỏ tới đường dẫn tồn tại; kiểm tra số cột bảng truy vết. |
| Rà soát chéo | Đã thống nhất trạng thái detail/stay và COMPLETED cho ledger, giải thích cardinality P0/P1, khoanh vùng ngoại lệ lịch sử và mốc chốt phí. |
| Build/test/migration | T02 là task tài liệu, không thay đổi mã ứng dụng. Khi đóng T02 và tích hợp baseline T01, build solution PASS (0 warning, 0 error), unit test PASS 37/37. Không chạy migration hay ghi lại DB; kiểm chứng triển khai thuộc T03–T22. |

## Phân công và tài nguyên

- Agent chính: tích hợp, thiết kế ERD/migration, rà soát, cập nhật task. Model chính xác của phiên chính không được công cụ hiện tại xác nhận là GPT-6.2 Sol.
- Explorer (GPT-6 Luna): khảo sát schema, migration và DAL hiện hành; tái sử dụng cho lượt rà soát chéo hai tài liệu.
- Coder (GPT-6.1 Terra): soạn tài liệu quy tắc, đề xuất quyết định, use case và truy vết audit.
- Hai subagent đồng thời tối đa, không dùng Astra. Không build/test/ghi SQL, không tạo tiến trình nghiệm thu mới.

Nhánh bàn giao: feat/portfolio-t01-baseline. Các file baseline T01 đã nghiệm thu được ghi lại trong commit riêng trước commit T02; các file T02 và TASKS.md được commit sau đó để tích hợp vào develop.

## Nghiệm thu chủ dự án

Ngày 31/12/2026, chủ dự án xác nhận đồng ý toàn bộ D01–D12 và yêu cầu đóng T02 trạng thái DONE, tích hợp develop, chưa triển khai T03.

Các chính sách đã duyệt trở thành baseline cho các task sau. Thiết kế không yêu cầu sửa bổ sung trước khi đóng T02. T03 vẫn TODO, chỉ bắt đầu khi chủ dự án yêu cầu.

## Mức tiêu thụ token ghi nhận

Ảnh chụp nhật ký usage của phiên chính và hai subagent trước lệnh ghi bàn giao cuối (bao gồm lượt rà soát lại explorer):

| Phiên | Sự kiện usage | Input cache | Input không cache | Output | Tổng token |
|---|---:|---:|---:|---:|---:|
| Agent chính | 19 | 871369 | 64496 | 13477 | 949342 |
| Subagent (phiên a5ac) | 10 | 480646 | 74011 | 2356 | 557013 |
| Subagent (phiên b86a) | 9 | 426894 | 67091 | 6501 | 500486 |
| Tổng | 38 | 1778909 | 205598 | 22334 | 2006841 |

Số sự kiện token_count có usage trong ba nhật ký là số lượt ghi nhận, chưa xác minh tương ứng 1:1 với model calls; không bao gồm phần phát sinh sau thời điểm đo. Không có căn cứ quy đổi thành chi phí hoặc hạn mức.

