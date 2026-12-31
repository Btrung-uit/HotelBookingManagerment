# Graphify cho HotelBookingManagement

Graphify được dùng làm chỉ mục cục bộ cho agent khi điều tra quan hệ liên tầng, tìm vị trí sửa code và truy xuất tài liệu kỹ thuật. Mã nguồn và các quyết định được chủ dự án nghiệm thu là bằng chứng chính khi triển khai.

## Cài đặt và sử dụng

Từ thư mục gốc của repo trên Windows, chạy một lần:

```powershell
./scripts/Setup-Graphify.ps1
```

Script cài Python 3.12 và `graphifyy[sql]==0.9.139` vào `.graphify-tools/`, không thay đổi PATH hệ thống, tạo skill Codex riêng cho repo, xây graph và cài Git hooks. Nếu chưa có `uv`, script dùng GitHub CLI tải bản phát hành uv 0.14.0 chính thức. Các file sinh tự động trong `.graphify-tools/`, `graphify-out/` và `.codex/skills/graphify/` được Git bỏ qua.

Ví dụ truy vấn trong PowerShell:

```powershell
$graphify = '.\.graphify-tools\venv\Scripts\graphify.exe'
& $graphify def CreateBooking
& $graphify callers BookingService.CreateBooking
& $graphify callees BookingService.CreateBooking
& $graphify query 'CreateBooking' --budget 1000 --depth 2
& $graphify def Bookings
```

Graph tương tác có tại `graphify-out/graph.html`. Đối với agent, truy vấn cụ thể và đọc các đoạn source được chỉ ra sẽ hiệu quả hơn việc đưa toàn bộ graph hoặc report vào context.

## Đồng bộ graph

- Git hooks `post-commit`, `post-checkout`, `post-merge`, `post-rewrite` cập nhật graph mã nguồn trong nền, không gọi LLM. Lệnh `& $graphify update .` cập nhật khi có thay đổi chưa commit. Chỉ điều phối một lần cập nhật nặng ở một thời điểm.
- Đường dẫn repo có khoảng trắng và ký tự tiếng Việt, nên script sửa interpreter pin của hook sang đường dẫn tương đối và bật UTF-8. `graphify hook status` có thể báo hook khác mẫu mặc định (`out of date`) sau chỉnh sửa tương thích này. Chạy lại script setup nếu cần cài lại hook. Log chạy nền ở `~/.cache/graphify-rebuild.log`.
- Graphify bỏ qua file Designer và tài nguyên WinForms, báo cáo, ảnh, thư mục build và các script quản trị Graphify. Khi cần hiểu event wiring, SQL nhúng trong chuỗi hoặc interface dispatch, agent kiểm chứng trực tiếp source. SQL seed và chương trình smoke top-level C# đã không tạo symbol trong lần extract đầu tiên.
- Để kiểm tra tài liệu kỹ thuật đã thay đổi hay chưa, chạy `& .\.graphify-tools\venv\Scripts\python.exe scripts/GraphifyDocuments.py`. Trạng thái dựa trên SHA-256 của TASKS.md và các file Markdown trực tiếp trong `docs/`, ngoại trừ hướng dẫn này, cùng sự tồn tại của các node semantic trong graph.
- Khi tài liệu thay đổi, agent sử dụng skill Graphify tại `.codex/skills/graphify/SKILL.md` và `references/extraction-spec.md` để trích semantic fragment chỉ cho các file được liệt kê là cần refresh. Ghi JSON vào `graphify-out/.graphify-project-docs.json`, gồm `nodes`, `edges`, `hyperedges` và `coverage` (số dòng đọc thực tế theo đường dẫn repo). Đọc trọn từng tài liệu thay đổi, dùng nguồn và dòng chính xác, ghi rõ đề xuất còn chờ nghiệm thu. Giữ nguyên các node từ tài liệu không đổi, không cần đọc lại toàn bộ tài liệu.
- Import bằng `& .\.graphify-tools\venv\Scripts\python.exe scripts/GraphifyDocuments.py --import-fragment`, sau đó `& $graphify cluster-only . --no-label`. Kiểm tra freshness lần nữa. Nếu nối lại graph từ máy mới, trích semantic cho tất cả tài liệu được checker yêu cầu. Hook không gọi LLM để tự diễn giải Markdown; agent thực hiện refresh semantic trong quy trình bàn giao khi tài liệu thay đổi.

## Kiểm chứng thực tế ngày 31/12/2026

Graph ban đầu gồm 1.056 node, 3.025 edge từ bộ quét 79 file code/cấu hình. Sáu tài liệu kỹ thuật được agent đọc và bổ sung 36 semantic node, trong đó T02 được đánh dấu chờ chủ dự án chốt D01–D12. Sau các lần cập nhật, graph có 1.102 node và 3.065 edge, giữ đủ 36 semantic node. Truy vấn thử thành công luồng booking, bảng `Bookings` và các đề xuất nghiệp vụ T02.

Kiểm tra hook bằng một lớp C# tạm thời cho thấy symbol được thêm và loại khỏi graph sau hai lần kích hoạt hook `post-checkout`. Không để lại file tạm trong repo. Cơ chế native hook `post-commit` cũng đã khởi chạy tiến trình cập nhật thành công sau khi sửa interpreter pin.

### Benchmark dữ liệu truy xuất

Chạy `& .\.graphify-tools\venv\Scripts\python.exe scripts/Measure-Graphify.py`. Script đo số token thật của stdout/stderr bằng tokenizer `o200k_base` cho cùng năm nhóm symbol nghiệp vụ, kiểm tra coverage của các file đích đã xác định trước và lưu kết quả chi tiết trong `graphify-out/benchmark/results.json`. Cách Graphify sử dụng query giới hạn 1000 token, depth 2; nếu thiếu file đích thì bổ sung kết quả `rg` gốc. Baseline thứ nhất dùng `rg -n`, baseline thứ hai dùng `rg -n -C 2`. Cả hai chỉ tìm trong `src` và `tests`, bỏ file Designer.

| Câu hỏi | `rg` | `rg -C 2` | Graphify | Graphify + fallback (khi thiếu) |
|---|---:|---:|---:|---:|
| Tạo booking | 284 | 992 | 817 | 817 |
| Phòng trống | 667 | 1.907 | 834 | 834 |
| Hủy booking | 328 | 1.240 | 794 | 794 |
| Đăng nhập | 769 | 2.607 | 823 | 823 |
| Lịch sử khách | 278 | 1.158 | 787 | 1.065 |
| **Tổng** | **2.326** | **7.904** | **4.055** | **4.333** |

Graphify độc lập tìm được 16/17 file đích; dùng fallback tìm được 17/17. Trên mẫu này, Graphify + fallback giảm **45,2%** payload so với `rg -C 2`, nhưng sử dụng **86,3% nhiều token hơn** `rg` thuần. Đọc toàn bộ các file đích cho năm câu hỏi sẽ đưa 49.807 token vào context; đây chỉ là tham chiếu quy mô dữ liệu, không phải baseline tương đương.

Kết quả đo retrieval không phải là số token tổng của một task, chi phí API hay hạn mức sử dụng Codex. Muốn biết mức tiết kiệm toàn task, cần tiếp tục ghi token cached/uncached/output, số model call, số lượt tìm kiếm, độ chính xác và thời gian như đã quy định trong `TASKS.md`. Dùng `rg` với symbol đã biết và Graphify cho khám phá quan hệ nhiều module; luôn đối chiếu bằng chứng bằng source.

Tham khảo [Graphify CLI Quickstart](https://docs.graphify.com/open-source/quickstart) và [Keep your code graph up to date](https://docs.graphify.com/open-source/features/keep-the-graph-fresh).
