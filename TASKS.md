# HotelBookingManagement v2.0 — Backlog triển khai

## 1. Mục đích và phạm vi

File này là nơi theo dõi tiến độ triển khai dự án portfolio theo từng task. Phân tích nghiệp vụ, bằng chứng mã nguồn và mục tiêu dài hạn được lưu tại [Portfolio-Upgrade-Plan.md](docs/Portfolio-Upgrade-Plan.md).

- Baseline: v1.0.4, nhánh `develop`, commit `203fe17` tại thời điểm lập kế hoạch.
- Stack: C#, .NET 10, WinForms, SQL Server, ADO.NET và kiến trúc phân tầng hiện tại.
- Mục tiêu v2.0: PMS cho một khách sạn nhỏ, có đầy đủ các luồng nghiệp vụ P0 và một bộ kiểm thử có thể tái lập.
- Mục tiêu v2.1: hoàn thiện các nghiệp vụ P1 còn lại. P2 được xem xét sau khi v2.1 ổn định.
- Trạng thái hiện tại: T01–T04 đã được chủ dự án nghiệm thu, D01–D12 đã chốt; T05 đã bàn giao và chờ nghiệm thu, các task T06–T33 chờ thực hiện.

## 2. Vai trò và quy trình làm việc

### 2.1. Chủ dự án và agent

| Vai trò | Trách nhiệm |
|---|---|
| Chủ dự án | Quyết định chính sách nghiệp vụ và thay đổi phạm vi; kiểm thử thực tế theo kịch bản của task; xác nhận kết quả. |
| Agent chính | Chịu trách nhiệm đầu cuối về thiết kế, phân chia công việc, tích hợp, code review, test tự động, xử lý lỗi, tài liệu và cập nhật tiến độ. Chủ động quyết định các chi tiết kỹ thuật thông thường trong phạm vi đã chốt. |
| Subagent | Thực hiện các phần việc được giao trong task đang chạy, kèm kết quả kiểm thử và danh sách file thay đổi. Agent chính kiểm tra và tích hợp kết quả. |

### 2.2. Chính sách sử dụng model

Các model dưới đây đã xuất hiện trong danh sách model có thể gọi khi lập backlog.

Cấu hình dự án ở [`.codex/config.toml`](.codex/config.toml), vai trò riêng trong [`.codex/agents/`](.codex/agents) và hướng dẫn tự động đọc tại [AGENTS.md](AGENTS.md). Dùng `explorer`/`tester` cho Luna, `coder`/`reviewer` cho Terra, `specialist` cho Astra khi đủ điều kiện; Sol là agent điều phối chính. Quy tắc và model mặc định thuộc phạm vi repository.

| Model | Model ID | Vai trò và phạm vi |
|---|---|---|
| GPT-6.2 Sol | `gpt-6.2-sol` | Agent chính (Orchestrator), lập kế hoạch, chia việc, ghép code, review và điều phối toàn bộ task. |
| GPT-6.1 Terra | `gpt-6.1-terra` | Subagent triển khai logic nghiệp vụ mức vừa, SQL, tích hợp UI, refactor nhiều file. |
| GPT-6 Luna | `gpt-6-luna` | Subagent đọc/quét codebase, tài liệu, boilerplate, unit test và kiểm tra checklist. |
| GPT-6.3 Astra | `gpt-6.3-astra` | Chỉ dùng khi cần chốt thiết kế phức tạp có ảnh hưởng nhiều module, debug vấn đề khó hoặc review bảo mật. Agent chính nêu lý do khi sử dụng. |

Quy tắc phân công và tiết kiệm token:

| Độ phức tạp | Phân công mặc định | Điều chỉnh khi cần |
|---|---|---|
| Nhỏ | Sol + 1 Luna (explorer hoặc tester), công việc ngắn có ích và không trùng lặp. | Sol xử lý phần triển khai đơn giản. |
| Trung bình | Sol + 1 Terra (coder) + 1 Luna (explorer hoặc tester). | Chọn vai trò Luna theo phần việc thực sự thiếu; tái sử dụng agent khi có follow-up. |
| Lớn hoặc rủi ro cao | Sol + các vai trò cần thiết, thay phiên theo dependency. | Thêm Terra reviewer độc lập cho nghiệp vụ tiền, phân quyền, migration, transaction/concurrency hoặc sửa nhiều module có rủi ro. |
| Đặc biệt khó | Sol + Astra specialist cho vấn đề được khoanh vùng. | Chỉ gọi khi cần quyết định kiến trúc khó, debug phức tạp hoặc review bảo mật; ghi lý do. |

- Tối đa **hai subagent đồng thời**. Có thể dùng nhiều vai trò tuần tự trong một task nếu cần sau khi những agent trước đã kết thúc. Các nhãn agent trong từng task là phương án dự kiến, không phải yêu cầu tạo tất cả agent được liệt kê.
- Agent chính xác định công việc khó/độc lập trước khi tạo subagent. Mỗi phần việc có một người chịu trách nhiệm, phạm vi file và API/schema rõ ràng, tiêu chí nghiệm thu xác định. Không giao nhiều agent đọc, build, test cùng một tập nội dung nếu không có giá trị kiểm chứng độc lập.
- Tái sử dụng agent còn phù hợp khi sửa lỗi của phần việc cũ; kết thúc agent đã hoàn thành hoặc không cần thiết. Chỉ chuyển cho reviewer diff và ngữ cảnh nghiệp vụ liên quan. Giữ review độc lập với người viết code cho thay đổi có rủi ro cao.
- Có thể làm song song các phần độc lập **trong cùng một task**. Task cấp dự án vẫn hoàn tất tuần tự. Agent chính có thể làm công việc tích hợp trong khi chờ subagent; sử dụng wait thay vì kiểm tra trạng thái liên tục.
- Từ T04, ưu tiên bắt đầu mỗi task trong thread mới, đọc `AGENTS.md`, trạng thái/task tương ứng, quyết định đã chốt và phần code cần thiết. Sửa lỗi nghiệm thu cùng task có thể tiếp tục thread hiện tại bằng handover ngắn. Nếu client không hỗ trợ mở thread mới, rút gọn ngữ cảnh làm việc, sử dụng kết quả đã xác minh và tiếp tục task đang được giao.
- Khi gọi subagent, mặc định dùng `fork_turns="none"` nếu công cụ hỗ trợ. Prompt giao việc phải tự đủ ngữ cảnh: ID task, quy tắc đã duyệt, file/symbol cần đọc, phạm vi sở hữu, phát hiện đã có, đầu ra và trách nhiệm kiểm thử. Chỉ fork lịch sử rộng hơn khi có dependency quan trọng cần ngữ cảnh đó và ghi lý do; không mang toàn bộ hội thoại theo mặc định.
- Gộp các lượt tìm kiếm/đọc độc lập; ưu tiên `rg` với symbol đã biết, đọc theo dòng/hàm và giới hạn output vào số liệu, lỗi, đường dẫn và bằng chứng cần thiết. Tái dùng kết quả kiểm chứng, lưu log dài vào file, tránh đưa lại nguyên tài liệu, log build thành công hoặc cây UI dài vào context. Khi thiếu bằng chứng hoặc nghiệp vụ có rủi ro cao, đọc và kiểm tra sâu hơn.
- Chờ subagent hoặc tiến trình bằng wait có giới hạn (thường 30–60 giây, cập nhật người dùng khi cần), thay cho polling nhanh hoặc hỏi tiến độ lặp lại. Trong lúc chờ, chỉ xử lý phần việc độc lập có ích, không đọc/build/test trùng với người đã được phân công.
- Graphify phục vụ truy vết cấu trúc và dependency nhiều module, dùng query ngắn theo symbol và xác minh lại bằng source. T02/D01–D12 và `TASKS.md` hiện hành là nguồn có thẩm quyền về nghiệp vụ. Dùng hook code graph, không refresh lại nếu revision đã được cập nhật. Kiểm tra độ mới graph tài liệu trước khi truy vấn và lúc bàn giao; chỉ trích lại semantic của file đã đổi theo nhu cầu thực tế (truy vấn phụ thuộc dữ liệu mới, yêu cầu chủ dự án, dependency không thể giải quyết bằng source trực tiếp). Nếu tạm hoãn, ghi rõ stale/deferred và đọc tài liệu gốc; cập nhật status hoặc bảng token đơn thuần không bắt buộc trích lại toàn văn.
- Agent chính review diff và xác minh kết quả cuối; phân công một đầu mối chạy từng build/test/SQL write nặng. Việc bỏ kiểm tra trùng lặp không làm giảm tiêu chí nghiệm thu.
- Model của agent chính được chọn ở phiên điều phối. Nếu phiên hiện tại chưa chạy GPT-6.2 Sol, thông báo sự khác biệt để chủ dự án biết. Khi một model được yêu cầu không khả dụng, báo rõ và thống nhất điều chỉnh phân công nếu cần.

#### Giám sát usage từ T04

- Ghi nhận mốc usage đầu task. Đo theo checkpoint trước triển khai đáng kể, sau tích hợp subagent/trước xác minh cuối và khi bàn giao nếu nhật ký có dữ liệu. Bao gồm agent chính và subagent trực thuộc task, loại bỏ ngữ cảnh usage của task trước và lượt hỏi ngoài task; phân biệt cached input, uncached input, output và số lượt model thực đo. Nếu chỉ có số sự kiện usage, ghi rõ là số sự kiện.
- So sánh theo độ phức tạp/phạm vi task và độ dài context, nhận diện việc cached input tăng do nhiều lượt gửi lại context, uncached input tăng do đọc mới và output tăng do triển khai/log. Khi phát hiện mức tăng bất thường, giảm lượt gọi/truy xuất lặp, thu gọn giao việc và dừng phần việc dư thừa; báo ngắn gọn nguyên nhân và điều chỉnh tại checkpoint. Không quy đổi trực tiếp số token thành chi phí hoặc giới hạn Codex.
- Không áp dụng trần token cứng, không cắt review độc lập khi rủi ro yêu cầu, không bỏ test bắt buộc, rollback/concurrency/permission checks hoặc bằng chứng nghiệm thu để đạt một chỉ tiêu usage. Nếu client thực sự hết quota hoặc lỗi công cụ, lưu trạng thái/bằng chứng và phần còn thiếu; tiếp tục khi có thể theo quy trình hiện hành.

### 2.3. Cách bắt đầu, dừng và hoàn thành task

Chủ dự án yêu cầu bằng mã, ví dụ `Triển khai T04` hoặc `Tiếp tục task hiện tại`. Agent chính đọc task tương ứng, kiểm tra trạng thái các task trước và điều kiện thực tế của repository.

| Trạng thái | Ý nghĩa |
|---|---|
| `TODO` | Chưa bắt đầu. |
| `IN_PROGRESS` | Agent đang thực hiện. |
| `BLOCKED` | Có dependency chưa đạt, lỗi môi trường hoặc quyết định nghiệp vụ quan trọng đang chờ chủ dự án. |
| `READY_FOR_TEST` | Agent đã triển khai, tự kiểm tra và cung cấp hướng dẫn test. Chờ chủ dự án nghiệm thu thực tế hoặc duyệt tài liệu đối với task thiết kế. |
| `DONE` | Chủ dự án đã xác nhận nghiệm thu, các điều kiện hoàn thành đều đạt. |
| `DEFERRED` | Chủ dự án quyết định lùi task và đã cập nhật phạm vi/dependency liên quan. |

- Tại một thời điểm, chỉ có một task cấp dự án ở `IN_PROGRESS` hoặc `READY_FOR_TEST`. Task tiếp theo cần task trước ở `DONE`, trừ task được chủ dự án chấp thuận hoãn và có phương án dependency rõ ràng.
- Khi bắt đầu task, agent chính đổi trạng thái thành `IN_PROGRESS`, ghi những giả định ảnh hưởng kết quả, tạo nhánh theo quy ước dự án nếu cần và bảo toàn các thay đổi có sẵn của người dùng.
- Agent tự xử lý lỗi phát sinh và các quyết định kỹ thuật trong phạm vi task. Chỉ cần chủ dự án quyết định khi thay đổi chính sách, phạm vi, hoặc có lựa chọn ảnh hưởng đáng kể đến nghiệp vụ hay dữ liệu.
- Khi sẵn sàng nghiệm thu, agent cập nhật `READY_FOR_TEST`, ghi ngắn gọn thay đổi, lệnh/test đã chạy, bằng chứng, cách test UI/SQL hoặc duyệt tài liệu, dữ liệu demo và giới hạn còn tồn tại. Nếu nhật ký usage có sẵn, ghi token thực đo theo lượt task (input/cached/uncached/output/model call), tính cả subagent nhưng loại trừ lượt hỏi sau task. Không quy đổi trực tiếp token thành chi phí hoặc hạn mức.
- Nếu chủ dự án phát hiện lỗi khi test, tiếp tục sửa trong cùng task, tự kiểm tra lại và bàn giao lại. Nếu phát sinh yêu cầu ngoài phạm vi, thêm vào backlog theo đúng thứ tự phụ thuộc.
- Sau khi chủ dự án nghiệm thu, cập nhật `DONE`, ghi bằng chứng và mã commit tương ứng. Tích hợp các thay đổi đã nghiệm thu vào `develop` theo quy trình Git bên dưới.

#### Quy trình Git cho dự án cá nhân

- Chủ dự án cho phép agent chủ động commit và push trực tiếp lên nhánh phù hợp với phạm vi công việc. Dùng nhánh task ngắn khi cần cô lập thay đổi hoặc giảm xung đột.
- Merge trực tiếp nhánh task vào `develop` sau khi đạt nghiệm thu và kiểm tra tích hợp. Khi `develop` ổn định và đủ điều kiện phát hành, merge trực tiếp vào `main` theo quyền đã giao.
- Pull Request là tùy chọn, chỉ tạo khi chủ dự án yêu cầu cụ thể. CI vẫn tự động chạy khi push vào `develop` hoặc `main`; agent theo dõi kết quả và xử lý lỗi trong phạm vi task.
- Kiểm tra diff, bảo toàn thay đổi đang làm, sử dụng Conventional Commits và ghi commit/test evidence khi bàn giao. Phát hành theo quy trình CD và quyền của chủ dự án.

### 2.4. Definition of Done

- Đủ tiêu chí nghiệm thu của task và không còn lỗi nghiêm trọng trong phạm vi task.
- Kiểm tra đầu vào, phân quyền và lỗi ở tầng nghiệp vụ. Các thao tác ghi nhiều bảng giữ nhất quán khi lỗi, ghi đồng thời hoặc thử lại.
- Build thành công; test liên quan và regression hiện có thành công. Với task tài liệu, rà soát tính nhất quán và liên kết.
- Migration có thể áp dụng trên bản sao DB v1.0.4 hoặc schema hiện hành; kiểm thử cài mới và nâng cấp theo phạm vi bị ảnh hưởng. Dữ liệu thực tế chỉ thao tác khi đã có quyền và phương án phù hợp.
- Có test case nghiệp vụ, dữ liệu/tình huống mẫu và kết quả thực tế của agent. Chủ dự án có hướng dẫn test ngắn, cụ thể.
- Agent chính review phần việc của subagent; mã nguồn dùng lại logic hiện có, giữ kiến trúc và UI nhất quán.
- Cập nhật checklist tiến độ, ghi nhận kết quả kiểm thử của chủ dự án và vấn đề còn mở có ID theo dõi.

### 2.5. Điều phối build/test và tài nguyên máy

- Chỉ một tác vụ build/test ghi DB nặng tại một thời điểm. Có thể cho agent đọc code hoặc review song song. Khi máy thiếu bộ nhớ hoặc CPU/disk cao, giảm parallelism và chạy các bước nặng tuần tự.
- Với thay đổi code, đầu mối build/test chạy build của phần đã tích hợp và bộ test liên quan. Lệnh build mặc định dùng tối đa hai MSBuild worker và vô hiệu hóa build server duy trì sau lệnh:

  ```powershell
  dotnet build HotelBookingManagement.slnx --disable-build-servers -m:2 --nologo -v minimal
  dotnet test HotelBookingManagement.slnx --no-build --disable-build-servers --nologo -v minimal
  ```

- Nếu project smoke/fixture nằm ngoài solution, build riêng khi có thay đổi cần kiểm tra. Sau đó chạy `--no-build` với binary đã được xác minh. Không chạy build/test solution lặp lại khi không có thay đổi ảnh hưởng kết quả; rerun test bị ảnh hưởng sau mỗi fix và kiểm tra regression cuối cùng tương ứng với rủi ro.
- Test SQL thực hiện trên database thử nghiệm riêng như quy định hiện tại. Không làm song song các ca ghi dùng chung dữ liệu nếu chưa có fixture riêng. Với task tài liệu, kiểm tra nội dung/link/consistency mà không cần build lại một solution không đổi.
- Sau khi kiểm thử, dừng các tiến trình kiểm thử do task khởi chạy nếu đã xong, giữ app nghiệm thu nếu chủ dự án cần. Ưu tiên `--disable-build-servers`; nếu build server còn tồn tại và đã xác minh không có build khác đang cần nó, có thể dùng `dotnet build-server shutdown --msbuild`. Giữ SQL Server, IDE và các tiến trình khác của chủ dự án hoạt động bình thường.
- Handover ghi kiểm tra đã thực hiện, các test không chạy và lý do, tiến trình test cần giữ lại, mức token và số lượt model/sự kiện usage đã ghi nhận khi có dữ liệu. Hai mốc quan sát dưới đây dùng để đo xu hướng từ T04, xét khác biệt phạm vi và không đặt trần token cứng khiến test hay xử lý lỗi bị cắt.

| Mốc | Lượt ghi nhận | Cached input | Uncached input | Output | Tổng token |
|---|---:|---:|---:|---:|---:|
| T01 | 124 model calls | 12.186.418 | 155.627 | 29.332 | 12.371.377 |
| T03 | 247 sự kiện usage | 41.469.110 | 645.352 | 94.926 | 42.209.388 |

T03 có tổng token gấp khoảng 3,41 lần T01, uncached input gấp 4,15 lần; quy mô và số lượt xử lý khác nhau. T03 dùng lại thread dài, fork rộng, nhiều lượt kiểm tra tiến độ và refresh ngữ nghĩa cuối task. Mốc trước đồng bộ Graphify cuối và commit là 36.468.251 token; mốc gần cuối là 42.209.388, gồm nhiều hoạt động bàn giao và đồng bộ graph. Không quy toàn bộ phần chênh lệch cho Graphify. Các biện pháp từ T04 hướng tới giảm context bị gửi lặp và công việc dư thừa, giữ các tiêu chí chất lượng tại mục 2.4.

## 3. Danh sách task tuần tự

Các ID audit (`US-xx`, `BK-xx`, v.v.) tham chiếu trực tiếp đến kế hoạch nâng cấp. Các task có chung ID audit sẽ hoàn thành từng phần công việc của hạng mục đó. Mỗi task có đầu vào là toàn bộ kết quả task đứng trước và các quyết định nghiệp vụ đã được chốt.

### M0. Baseline và thiết kế

#### T01 — Xác minh baseline và thiết lập môi trường kiểm thử

- [x] `DONE` | P0 | QA-01, QA-03 | Luna kiểm kê/kiểm thử, Terra thiết lập/review độc lập.
- Việc làm: kiểm tra branch/tag, build, test hiện có, migration, phiên bản DB; bảo toàn file chưa commit. Tạo dữ liệu/DB kiểm thử tách biệt, cách chọn connection string và quy trình tái lập lỗi.
- Nghiệm thu: ghi nhận baseline, build/test nghiêm túc kèm kết quả, chạy app và smoke test đặt–nhận–trả trên DB test; có cách cài mới tái lập.
- Chủ dự án duyệt kết quả baseline và test mở ứng dụng.
- Bằng chứng bàn giao: [T01-Baseline-Test.md](docs/T01-Baseline-Test.md). Nhánh `feat/portfolio-t01-baseline`; build 0 warning/0 error; unit test 37/37; smoke SQL 4 lần thành công, lần cuối booking #11 (475.000 ₫, số dư 0, phòng 101 AVAILABLE sau dọn). DB test `HotelBookingDB_T01`; giao diện mở và login Manager thành công, số liệu Dashboard khớp DB test. Chủ dự án xác nhận đã kiểm thử T01 và mọi thứ hoạt động ổn vào 2026-12-31.

#### T02 — Chốt quy tắc nghiệp vụ, phạm vi và thiết kế dữ liệu v2.0

- [x] `DONE` | P0 | Toàn bộ 35 mã audit | Luna khảo sát, Terra xây bản thiết kế, Astra* review kiến trúc khi cần.
- Việc làm: xác định actor/ma trận quyền, trạng thái booking/phòng/thanh toán và các ca ngoại lệ; chốt chính sách cọc, no-show, hủy/hoàn, giá/ngày giờ, định nghĩa báo cáo, ranh giới P0/P1; ERD + hợp đồng dữ liệu cho phòng, khách, tiền, dịch vụ, hóa đơn và audit. Định nghĩa phân kỳ dữ liệu lịch sử, cách đánh dấu thông tin thiếu và thứ tự migration.
- Nghiệm thu: tài liệu quyết định nghiệp vụ có ví dụ số tiền và thời điểm, quy tắc trạng thái, liên kết use case/ERD với 35 hạng mục; giải quyết dependency giữa booking, hoàn tiền, từng phòng và hóa đơn. Có kế hoạch nâng schema theo từng task trên DB đang chạy.
- Chủ dự án quyết định các chính sách nghiệp vụ còn mở và duyệt thiết kế. Các task sau triển khai schema theo chức năng.
- Bàn giao: [quy tắc nghiệp vụ và D01–D12 đã duyệt](docs/T02-Business-Rules.md), [ERD, hợp đồng dữ liệu và migration](docs/T02-Data-Design.md), [kết quả rà soát và nghiệm thu](docs/T02-Handover.md).

#### T03 — Nền tảng cấu hình, migration và SQL integration test

- [x] `DONE` | P0 | QA-01, QA-03 | Terra triển khai, Luna test.
- Việc làm: cấu hình kết nối linh hoạt, migration đánh phiên bản có kiểm tra, fixture/runner SQL test, seed demo và hợp đồng chạy test; kiểm tra dữ liệu cũ, cách sao lưu/khôi phục bản test.
- Nghiệm thu: cài mới schema hiện hành và nâng bản sao v1.0.4 thành công; chạy test hai lần tái lập được, không ghi nhầm vào DB mặc định; tài liệu hướng dẫn cài.
- Chủ dự án test kết nối bằng cấu hình của mình.
- Bàn giao: [Cấu hình, migration, SQL integration và hướng dẫn nghiệm thu](docs/T03-Configuration-Migration.md).

### M1. Quản trị hệ thống

#### T04 — Phân quyền tập trung và xác thực phiên người dùng

- [x] `DONE` | P0 | US-02, phần session US-03 | Terra BLL/UI, Luna test, Astra* khi review bảo mật.
- Việc làm: ma trận quyền Manager/Receptionist, kiểm tra quyền ở đường gọi nghiệp vụ và kiểm tra account còn hiệu lực; UI phản ánh quyền.
- Nghiệm thu: Manager thực hiện được nghiệp vụ có quyền, Receptionist bị từ chối khi gọi thao tác trái quyền trực tiếp qua service; test trạng thái khóa tài khoản và quyền đã đổi.
- Chủ dự án đăng nhập hai vai trò và thử thao tác bị hạn chế.
- Bàn giao: [Ma trận quyền, kiểm thử và hướng dẫn nghiệm thu T04](docs/T04-Authorization.md). Build PASS, 57/57 unit test, SQL smoke T04 và hồi quy T01 PASS, kiểm tra UI hai vai trò và đổi/khóa quyền trong phiên PASS. Chủ dự án đã nghiệm thu.

#### T05 — Quản lý tài khoản nhân viên

- [ ] `READY_FOR_TEST` | P0 | US-01, US-03 | Terra CRUD/BLL/UI, Luna test, Astra* review bảo mật khi cần.
- Việc làm: danh sách, tạo, sửa, đổi vai trò, khóa/mở, đổi/đặt lại mật khẩu; bảo vệ Manager cuối cùng, giữ liên kết lịch sử. Triển khai hash mật khẩu mới và tương thích hash cũ theo thiết kế T02.
- Nghiệm thu: tài khoản mới đăng nhập được, trạng thái khóa có hiệu lực, không trùng username, quyền cập nhật đúng; không mất lịch sử đơn; mật khẩu cũ nâng cấp theo quy tắc đã chốt.
- Chủ dự án test CRUD, đổi mật khẩu, khóa và mở lại nhân viên (AT-01/02).
- Bàn giao: [Quản lý tài khoản, migration, bảo mật và nghiệm thu T05](docs/T05-Staff-Accounts.md). Build PASS, 68/68 unit test, SQL T05 và lifecycle PASS, 48 xác nhận hồi quy migration T03, kiểm tra UI hai vai trò PASS.

#### T06 — Nhật ký nghiệp vụ

- [ ] `TODO` | P0 | US-04 | Terra storage/service/UI, Luna test.
- Việc làm: nền tảng `AuditLogs`, tra cứu theo actor, đối tượng và thời gian, tích hợp các thao tác quản trị đã có; xác định hợp đồng ghi audit cùng transaction cho các task tiếp theo.
- Nghiệm thu: biết ai đã tạo/khóa/sửa tài khoản, dữ liệu log đủ truy vết và không chứa password/giấy tờ không cần thiết; transaction lỗi không tạo log thành công sai.
- Chủ dự án thao tác tài khoản và đối chiếu nhật ký.

### M2. Lịch phòng, khách và đặt phòng

#### T07 — Mô hình lịch từng phòng, tình trạng buồng phòng và lịch bảo trì

- [ ] `TODO` | P0 | RM-01, nền tảng BK-01/ST-02 | Terra DAL/BLL, Luna migration và test, Astra* nếu mô hình trạng thái cần review khó.
- Việc làm: tách tình trạng vật lý khỏi chiếm dụng phòng, lưu khoảng bảo trì và lịch sử; chuẩn bị `BookingDetails`/`RoomStays` để truy vấn lịch từng phòng, tương thích bản cũ. Tích hợp các thao tác dọn phòng/bảo trì hiện có.
- Nghiệm thu: phòng đang có khách và bảo trì phản ánh đúng hai dữ kiện; khoảng bảo trì được truy vấn theo ngày; đọc được lịch cũ, bắt đầu/kết thúc có audit.
- Chủ dự án test thao tác bảo trì và hoàn thành dọn phòng.

#### T08 — Sửa thuật toán phòng khả dụng và chống double-booking

- [ ] `TODO` | P0 | BK-01 | Terra logic và SQL, Luna regression.
- Việc làm: thống nhất kiểm tra khoảng thời gian trong query/service/transaction, lọc theo lịch và quy tắc sẵn sàng bàn giao; dùng cơ chế khóa phù hợp với ghi đồng thời.
- Nghiệm thu: phòng đang có khách được đặt tương lai nếu hợp lệ; booking hoặc bảo trì giao nhau bị từ chối; hai kết nối cùng đặt chỉ một thành công, không có dữ liệu mồ côi.
- Chủ dự án test đặt tuần sau, trùng lịch và phòng bảo trì (AT-03/04).

#### T09 — Số khách, sức chứa và danh sách khách theo phòng

- [ ] `TODO` | P0 | GU-01 | Terra schema/UI/business, Luna test.
- Việc làm: người đặt, số người dự kiến, liên kết khách thực tế theo phòng/số người; xác thực sức chứa và dữ liệu hồ sơ, giao diện ghi nhận khách.
- Nghiệm thu: khách đặt ba phòng có thể gán danh sách người lưu trú từng phòng; báo lỗi hoặc ngoại lệ theo chính sách với quá sức chứa; dữ liệu khách/booking cũ đọc được.
- Chủ dự án thử đặt và gán khách nhiều phòng (AT-06).

### M3. Tiền cọc, hoàn tiền và vòng đời đặt phòng

#### T10 — Mô hình giao dịch tài chính và migration lịch sử

- [ ] `TODO` | P0 | FN-01, FN-02, nền tảng FN-03/RP-01 | Terra schema/DAL, Luna đối soát, Astra* nếu thiết kế tài chính đa module cần review.
- Việc làm: giao dịch thu và hoàn tách riêng, liên kết, người thực hiện, purpose, thời điểm, trạng thái, quy tắc idempotency và giới hạn hoàn; tương thích tiền đã thu cũ. Migration `REFUNDED` lịch sử giữ số tiền và đánh dấu ngày hoàn chưa biết.
- Nghiệm thu: số dư trước/sau nâng cấp khớp, dữ liệu thu gốc được giữ, không suy diễn ngày hoàn; API tính tổng thu/hoàn ròng chính xác và có integration test chống cập nhật cạnh tranh.
- Chủ dự án đối chiếu các đơn mẫu có cọc, thanh toán, hoàn tiền trước/sau migration (AT-16).

#### T11 — Xác nhận đặt phòng và thu tiền cọc

- [ ] `TODO` | P0 | FN-01 | Terra flow dịch vụ/UI, Luna test.
- Việc làm: đưa xác nhận/thu cọc vào luồng đặt phòng, chính sách mức cọc và miễn/ngoại lệ, số tiền còn phải thu, chứng từ thu; phân biệt cọc và thanh toán trước/trong lưu trú.
- Nghiệm thu: ghi cọc khi khách chưa nhận phòng, kiểm tra số thực thu và mức yêu cầu, thông báo trạng thái rõ, audit thu tiền.
- Chủ dự án tạo đơn tương lai, xác nhận và thu cọc trước nhận phòng (AT-07 phần cọc).

#### T12 — Tiền hoàn, phí hủy và hủy đặt phòng

- [ ] `TODO` | P0 | FN-02 | Terra transaction/UI, Luna test cạnh tranh, Astra* nếu lỗi khó hoặc review tính nhất quán.
- Việc làm: hủy toàn bộ hoặc phần phù hợp scope, mức phí hủy và hoàn theo chính sách; xử lý lặp an toàn, giải phóng lịch đúng. Lưu lý do/người/phương thức/giờ hoàn, theo dõi hoàn cần thực hiện và tạo hợp đồng nghiệp vụ hoàn tiền tái dùng.
- Nghiệm thu: thu 500.000đ, giữ phí hủy 100.000đ, hoàn 400.000đ; không hoàn vượt hoặc hoàn lặp; hủy và giải phóng lịch nhất quán. Dữ liệu giao dịch có ngày thu/hoàn riêng.
- Chủ dự án test hủy chưa cọc, có cọc, hoàn một phần (AT-08/09 phần nghiệp vụ).

#### T13 — Hết hạn giữ chỗ và xử lý no-show

- [ ] `TODO` | P0 | BK-03 | Terra workflow/transaction, Luna test.
- Việc làm: hạn giữ chỗ, thời điểm no-show, thao tác giải phóng lịch; sử dụng chính sách và hợp đồng hoàn tiền T12 đối với đơn đã thu tiền, ghi lý do/người xử lý và kiểm tra cạnh tranh với xác nhận/nhận phòng.
- Nghiệm thu: hết hạn/no-show cập nhật đúng trạng thái thực, giải phóng lịch, chính sách tiền cọc thực thi một lần; thử lại không sinh hoàn lặp hay ghi đè đơn đã nhận phòng.
- Chủ dự án test đơn chưa cọc hết hạn, đơn có cọc nhưng khách không đến và kiểm tra lịch (AT-10).

#### T14 — Sửa thông tin đặt phòng trước nhận phòng và đối soát cọc

- [ ] `TODO` | P0 | BK-02, FN-01, FN-02 | Terra tích hợp, Luna regression.
- Việc làm: sửa ngày, phòng, số khách trước nhận, kiểm tra lịch trừ chính đơn, tính lại giá; tích hợp sổ thu/hoàn T10–T12 để xử lý thêm tiền, cọc thừa và hoàn chênh lệch; transaction và audit nhất quán.
- Nghiệm thu: đơn chưa cọc và đã cọc đều có thể đổi hợp lệ, chi tiết và tiền cập nhật đúng; trường hợp thất bại không mất booking/lịch/số dư; không thể tiếp tục luồng nếu trạng thái tài chính yêu cầu xử lý mà chưa hoàn thành.
- Chủ dự án test đổi ngày/phòng thành công, bị trùng và đổi đơn có cọc sang giá mới (AT-05).

### M4. Lưu trú và dịch vụ

#### T15 — Chuẩn hóa nhận phòng và walk-in

- [ ] `TODO` | P0 | ST-01, phần luồng nhanh BK-05 | Terra UI/BLL, Luna test.
- Việc làm: xác nhận theo chính sách, kiểm tra tiền cọc, sức chứa, danh sách khách và readiness; luồng walk-in vào/thu tiền/nhận ngay tương ứng, lưu người thực hiện và thời gian. Dùng hợp đồng lịch từng phòng của T07.
- Nghiệm thu: đơn chưa đủ điều kiện bị chặn hoặc qua ngoại lệ có quyền/lý do; nhận thành công đúng phòng, không check-in lặp; khách walk-in có đường vào hợp lệ.
- Chủ dự án test nhận phòng đã cọc, thiếu cọc, phòng chưa dọn, walk-in (AT-07).

#### T16 — Gia hạn lưu trú và xử lý khách quá hạn trả

- [ ] `TODO` | P0 | ST-03 | Terra business/DAL/UI, Luna test.
- Việc làm: gia hạn theo phòng/đơn, kiểm tra lịch mới và xung đột, cập nhật giá/thời điểm; cảnh báo khách quá hạn, tránh bàn giao phòng khi khách chưa trả thực tế.
- Nghiệm thu: gia hạn lịch trống thành công, lịch đã có người đặt bị từ chối; dữ liệu cũ không đổi khi lỗi, audit được ai gia hạn.
- Chủ dự án test gia hạn thành công/thất bại và tình huống quá hạn (AT-11).

#### T17 — Quản lý danh mục dịch vụ

- [ ] `TODO` | P0 | FN-04 phần danh mục | Terra CRUD nhiều tầng, Luna test.
- Việc làm: dịch vụ, đơn vị, đơn giá, trạng thái, quyền sửa giá/ngừng dùng, tìm kiếm; bảo vệ lịch sử dịch vụ.
- Nghiệm thu: thêm nước/giặt ủi, thay giá, ngừng kinh doanh; giới hạn quyền và giá hợp lệ; chuẩn bị snapshot để các giao dịch sau giữ giá cũ.
- Chủ dự án thao tác quản lý danh mục dịch vụ.

#### T18 — Ghi nhận sử dụng dịch vụ trong lưu trú

- [ ] `TODO` | P0 | FN-04 phần sử dụng | Terra schema/business/UI, Luna test.
- Việc làm: nhập từng dòng dịch vụ theo phòng/booking, số lượng, giá tại thời điểm ghi, người/thời gian; chỉnh sửa hoặc hủy có audit, tổng tiền phát sinh từ dữ liệu.
- Nghiệm thu: ghi nhiều dịch vụ, thay giá danh mục không đổi tiền đã ghi; khách/đơn không hợp lệ bị chặn; sửa/xóa có lịch sử và tổng phí đúng.
- Chủ dự án ghi nước và giặt ủi, chỉnh sửa số lượng, đổi giá danh mục (AT-12 phần sử dụng).

### M5. Thanh toán cuối kỳ, hóa đơn và báo cáo

#### T19 — Tính tiền lưu trú, dịch vụ và hoàn khoản thu dư

- [ ] `TODO` | P0 | FN-03, FN-04 phần tổng tiền | Terra billing/transaction, Luna kiểm thử biên.
- Việc làm: chốt tiền phòng theo thời gian/giá đã lưu, cộng từng dòng dịch vụ, điều chỉnh có lý do, khấu trừ thu ròng; hoàn thu dư qua T10/12; thanh toán phần thiếu và chống chốt lặp.
- Nghiệm thu: khách ở thực tế khác dự kiến vẫn được đối soát; đã thu 1.000.000đ, hóa đơn 700.000đ hoàn 300.000đ; công thức thống nhất UI/service/DAL, lỗi giữa transaction rollback.
- Chủ dự án test trả sớm, thanh toán thiếu, đủ và thu dư (AT-13).

#### T20 — Hóa đơn chốt và tích hợp check-out

- [ ] `TODO` | P0 | FN-06, FN-04 phần hóa đơn | Terra invoice/UI, Luna test và snapshot.
- Việc làm: `Invoices`, `InvoiceLines`, số hóa đơn, snapshot thông tin cần thiết, người/ngày phát hành, lịch sử thu/hoàn; phối hợp transaction checkout, dọn phòng và bản in. Di chuyển phụ phí lịch sử thành dòng điều chỉnh minh bạch, không suy diễn nội dung thiếu.
- Nghiệm thu: một lần chốt tạo một hóa đơn; in xem đầy đủ giá/số lượng dịch vụ và khoản thu/hoàn, in lại không đổi sau sửa danh mục/khách; phòng chuyển trạng thái đúng khi checkout; migration hóa đơn lịch sử khả dụng theo thiết kế.
- Chủ dự án test thanh toán, in/preview hóa đơn, sửa dữ liệu danh mục và mở lại bản đã chốt (AT-12/14/15).

#### T21 — Báo cáo dòng tiền, hoàn tiền và doanh thu

- [ ] `TODO` | P0 | RP-01 | Terra báo cáo/SQL/UI, Luna đối soát số liệu.
- Việc làm: báo cáo thu, hoàn, thu ròng theo ngày giao dịch; phân biệt số dư cọc và doanh thu phòng/dịch vụ theo kỳ quy định; xuất dữ liệu và xử lý lịch sử chưa biết ngày hoàn minh bạch.
- Nghiệm thu: thu ngày 1, hoàn ngày 2 hiển thị đúng kỳ, số liệu khớp giao dịch chi tiết và hóa đơn; xuất CSV đúng bộ lọc và không làm sai báo cáo cũ do migration.
- Chủ dự án đối chiếu báo cáo nhiều ngày, cọc chưa lưu trú, hủy có phí, hóa đơn có dịch vụ (AT-08 mở rộng).

### M6. Ổn định và phát hành v2.0

#### T22 — Kiểm thử end-to-end, bảo mật, đồng thời và migration

- [ ] `TODO` | P0 | QA-01, QA-03, regression toàn bộ P0 | Luna chạy test và checklist, Terra sửa lỗi, Astra* review bảo mật hoặc lỗi transaction phức tạp.
- Việc làm: chạy đủ AT-01 tới AT-17 của kế hoạch trong phạm vi P0; kiểm tra nhiều kết nối, rollback, lỗi thu/hoàn lặp, quyền, DB upgrade và fresh install; phân loại lỗi để sửa, không đóng khi lỗi nghiêm trọng còn mở.
- Nghiệm thu: mọi AT bắt buộc thuộc P0 đạt (có kết quả thực tế), test/unit/SQL integration chạy tái lập; các giới hạn P1 chưa thực hiện được ghi rõ.
- Chủ dự án nghiệm thu demo end-to-end với DB mẫu, gồm ca đặt tương lai, đổi lịch, cọc, dịch vụ, check-out và hủy/hoàn.

#### T23 — Tài liệu, bản phát hành và portfolio v2.0

- [ ] `TODO` | P0 (release) | QA-04 | Luna tài liệu và checklist, Terra sửa packaging nếu cần.
- Việc làm: cập nhật README Việt/Anh, ERD/use case/state diagram, hướng dẫn cài mới/nâng cấp, dữ liệu demo, bằng chứng test, ảnh UI; kiểm tra build/CI và bộ cài phù hợp repo; chuẩn bị release note và kịch bản demo. Phát hành theo quyền chủ dự án đã giao sau nghiệm thu.
- Nghiệm thu: người dùng mới có thể cài/chạy demo theo README; phạm vi đã kiểm thử và giới hạn được mô tả đúng; v1.0.4 được giữ làm mốc đối chiếu, phiên bản v2.0 có artifacts sẵn sàng.
- Chủ dự án chạy smoke test bản đóng gói và duyệt portfolio/release.

### M7. Nâng cao trải nghiệm và nghiệp vụ v2.1

Các task sau vẫn chạy tuần tự. Sau v2.0, chủ dự án có thể quyết định tiếp tục phạm vi v2.1 hoặc dừng ở bản portfolio đã nghiệm thu.

#### T24 — Hoàn thiện hồ sơ khách và danh sách lưu trú

- [ ] `TODO` | P1 | GU-02, GU-03 | Terra schema/BLL/UI, Luna test.
- Việc làm: chuẩn hóa phone, cho phép số liên hệ dùng chung theo chính sách, loại giấy tờ và bảo vệ thông tin; danh sách khách từng phòng, đến/đi, xuất theo quyền.
- Nghiệm thu: khách cùng số liên hệ nhưng khác giấy tờ hợp lệ; không nhập trùng hồ sơ; xuất đúng người đang ở và trường dữ liệu được quyền xem.
- Chủ dự án test khách gia đình, khách quốc tế và xuất danh sách.

#### T25 — Lịch phòng trực quan và giao ban lễ tân

- [ ] `TODO` | P1 | BK-04, BK-05 phần ghi chú/nguồn, RP-03 | Terra UI/business, Luna dữ liệu/test.
- Việc làm: lịch tuần/tháng theo phòng, booking/bảo trì, mở chi tiết, nguồn đặt, yêu cầu đặc biệt, danh sách đến/đi/no-show/quá hạn.
- Nghiệm thu: lịch trực quan phản ánh dữ liệu và các thay đổi; mở nhanh công việc của lễ tân; lọc đúng ngày/phòng.
- Chủ dự án test lịch, thao tác chi tiết và danh sách giao ban.

#### T26 — Nhận và trả phòng từng phần đối với khách đoàn

- [ ] `TODO` | P1 | ST-02 | Terra state/transaction/UI, Luna test, Astra* nếu có vấn đề trạng thái nhiều phòng khó.
- Việc làm: giờ đến/đi và trạng thái theo lượt phòng, tổng hợp trạng thái booking, phân bổ phí/tiền, chốt phòng riêng và hóa đơn theo quy tắc T02.
- Nghiệm thu: đặt ba phòng, nhận/trả khác giờ/khác ngày; từng phòng có trạng thái đúng, chi tiết tiền nhất quán, không thu trùng, các đơn cũ còn đọc được.
- Chủ dự án test khách đoàn nhận/trả lệch giờ.

#### T27 — Đổi phòng trong lúc khách đang ở và xử lý phòng hỏng

- [ ] `TODO` | P1 | ST-04, RM-02 | Terra transaction và UI, Luna test.
- Việc làm: đổi phòng đang ở sang phòng hợp lệ, kiểm tra lịch/sức chứa, ghi phân bổ thời gian/giá và khách, xử lý bảo trì phòng cũ, cảnh báo khách đặt bị ảnh hưởng.
- Nghiệm thu: đổi phòng thành công hoặc rollback toàn bộ khi phòng đích không hợp lệ, lịch sử không mất, phí và lịch hai phòng đúng.
- Chủ dự án test chuyển phòng do hỏng điều hòa và chuyển phòng khi phòng đích bị trùng.

#### T28 — Chính sách giá và giờ nhận/trả phòng nâng cao

- [ ] `TODO` | P1 | ST-05, FN-05 | Terra tính giá/UI, Luna test biên.
- Việc làm: giờ chuẩn, nhận sớm/trả muộn, giá theo ngày/cuối tuần, giảm giá/điều chỉnh có thẩm quyền; snapshot giá và áp dụng thống nhất trong báo giá, gia hạn, chốt hóa đơn.
- Nghiệm thu: bảng tình huống giá và giờ cho kết quả đúng, bản in lịch sử không đổi khi cập nhật giá; xử lý ngày lễ/cuối tuần theo chính sách đã chốt.
- Chủ dự án test giá thường/cuối tuần, nhận sớm/trả muộn và giảm giá.

#### T29 — Ngừng khai thác phòng và loại phòng

- [ ] `TODO` | P1 | RM-03 | Terra BLL/DAL, Luna test.
- Việc làm: ngừng/khôi phục khai thác phòng và loại phòng có lịch sử; xác định ảnh hưởng đơn tương lai và báo cáo công suất.
- Nghiệm thu: phòng ngừng hoạt động bị loại khỏi lịch bán theo đúng thời điểm; lịch sử vẫn hiển thị; có cảnh báo đơn đang ảnh hưởng.
- Chủ dự án test ngừng rồi khôi phục phòng có lịch sử.

#### T30 — Bàn giao ca thu ngân và đối chiếu tiền mặt

- [ ] `TODO` | P1 | FN-07 | Terra schema/business/UI, Luna test.
- Việc làm: mở/đóng ca, ghi đầu kỳ, giao dịch thu/hoàn trong ca, kiểm đếm cuối ca, giải trình chênh lệch và báo cáo quản lý.
- Nghiệm thu: tổng thu/chi qua các phương thức và tiền mặt cuối ca khớp, ca đã chốt truy xuất được và điều chỉnh có audit.
- Chủ dự án thử mở ca, thu, hoàn, bàn giao và đối chiếu lệch.

#### T31 — Báo cáo công suất và hiệu suất kinh doanh

- [ ] `TODO` | P1 | RP-02 | Terra SQL/business/dashboard, Luna kiểm tra công thức.
- Việc làm: room-night, công suất theo kỳ, ADR, RevPAR theo mẫu số và doanh thu đã chốt, lọc theo loại phòng và trạng thái khai thác, đối chiếu giai đoạn bảo trì/ngừng phòng.
- Nghiệm thu: bộ dữ liệu nhỏ tính tay cho kết quả giống hệ thống; số liệu lịch sử, phòng-đêm và bộ lọc có thể giải thích.
- Chủ dự án đối chiếu dashboard với dữ liệu mẫu.

#### T32 — Hoàn thiện cấu trúc code, regression và release v2.1

- [ ] `TODO` | P1 | QA-02, QA-04, regression P1 | Terra refactor có phạm vi, Luna test/tài liệu, Astra* nếu review bảo mật cần thiết.
- Việc làm: hợp đồng service/repository dễ test, giảm trùng lặp quy tắc, kiểm tra regression toàn bộ v2.0 và P1; cập nhật README, demo và test CI/package, chuẩn bị release v2.1 theo quy trình.
- Nghiệm thu: refactor giữ đúng hành vi, toàn bộ tiêu chí v2.0/v2.1 đạt; demo portfolio thể hiện các tình huống nâng cao và giới hạn còn mở.
- Chủ dự án nghiệm thu v2.1 và xác nhận phát hành.

### M8. Phần mở rộng tùy chọn

#### T33 — Công nợ khách doanh nghiệp

- [ ] `TODO` | P2 | FN-08 | Terra nghiệp vụ, Luna test, Astra* nếu cần chốt thiết kế tài chính khó.
- Việc làm: chỉ triển khai khi chủ dự án quyết định mở phạm vi khách doanh nghiệp; hạn mức/hạn trả, điều kiện phê duyệt, khoản thu sau lưu trú và báo cáo công nợ. Điều chỉnh chính sách doanh thu đã chốt ở T02 khi cần.
- Nghiệm thu: checkout theo quyền với dư nợ hợp lệ, thu một phần/toàn bộ về sau, báo cáo phải thu và lịch sử nhất quán.
- Chủ dự án test quy trình khách công ty và xác nhận release mở rộng.

## 4. Theo dõi tiến độ

| Milestone | Phạm vi task | Hoàn thành | Trạng thái |
|---|---|---:|---|
| M0 | T01–T03 | 3/3 | DONE |
| M1 | T04–T06 | 1/3 | READY_FOR_TEST (T05) |
| M2 | T07–T09 | 0/3 | TODO |
| M3 | T10–T14 | 0/5 | TODO |
| M4 | T15–T18 | 0/4 | TODO |
| M5 | T19–T21 | 0/3 | TODO |
| M6 | T22–T23 | 0/2 | TODO |
| M7 | T24–T32 | 0/9 | TODO |
| M8 | T33 | 0/1 | TODO |
| Tổng | T01–T33 | 4/33 | READY_FOR_TEST (T05) |

- Task gần nhất đã hoàn thành: **T04 (DONE)**.
- Task chờ nghiệm thu: **T05 (READY_FOR_TEST)**.
- Task tiếp theo: T06 sau khi T05 DONE.
- Mốc v2.0: T01–T23.
- Mốc v2.1: T24–T32, sau khi v2.0 được nghiệm thu.
- Task tùy chọn: T33.

### Nhật ký cập nhật

| Task | Ngày | Trạng thái | Kết quả/bằng chứng | Xác nhận chủ dự án |
|---|---|---|---|---|
| — | 2026-12-30 | TODO | Khởi tạo backlog v2.0/v2.1 từ kế hoạch 35 hạng mục, xác minh model ID. | Chờ bắt đầu T01 |
| T01 | 2026-12-30 | IN_PROGRESS | Tạo nhánh feat/portfolio-t01-baseline, kiểm kê hiện trạng và phân công subagent. | — |
| T01 | 2026-12-30 | READY_FOR_TEST | [Kết quả kiểm thử và hướng dẫn nghiệm thu](docs/T01-Baseline-Test.md); build PASS, 37/37 test, SQL smoke #11 PASS và đăng nhập app trên DB test. | Chờ kiểm thử |
| T01 | 2026-12-31 | DONE | Chủ dự án kiểm thử và xác nhận mọi thứ hoạt động ổn. Không yêu cầu sửa thêm. | Đã nghiệm thu |
| T02 | 2026-12-31 | IN_PROGRESS | Khảo sát schema, thiết kế quy tắc, ERD và migration theo task. | — |
| T02 | 2026-12-31 | READY_FOR_TEST | [Bàn giao thiết kế](docs/T02-Handover.md), truy vết 35/35 audit, 12 đề xuất D01–D12. | Chờ chốt chính sách và nghiệm thu |
| T02 | 2026-12-31 | DONE | Chủ dự án duyệt toàn bộ D01–D12 và thiết kế. [Tài liệu nghiệm thu](docs/T02-Handover.md). | Đã nghiệm thu |
| T03 | 2026-12-31 | IN_PROGRESS | Nhánh feat/portfolio-t03-migrations, cấu hình, migration runner và fixture DB riêng. | — |
| T03 | 2026-12-31 | READY_FOR_TEST | [Kết quả kiểm thử và bàn giao](docs/T03-Configuration-Migration.md); build PASS, 46/46 test, hai lượt SQL integration PASS trên DB riêng. | Chờ nghiệm thu kết nối |
| T03 | 2027-01-02 | DONE | Chủ dự án xác nhận đã nghiệm thu T03. | Đã nghiệm thu |
| T04 | 2027-01-02 | IN_PROGRESS | Nhánh feat/portfolio-t04-authorization. | — |
| T04 | 2027-01-02 | READY_FOR_TEST | [Kết quả kiểm thử](docs/T04-Authorization.md); build 0 lỗi/0 warning, 57/57 unit test, SQL smoke và UI PASS. | Chờ nghiệm thu hai vai trò |
| T04 | 2027-01-02 | DONE | Chủ dự án xác nhận đã nghiệm thu T04. | Đã nghiệm thu |
| T05 | 2027-01-02 | IN_PROGRESS | Nhánh feat/portfolio-t05-staff-accounts. | — |
| T05 | 2027-01-02 | READY_FOR_TEST | [Kết quả kiểm thử](docs/T05-Staff-Accounts.md); build 0 lỗi/0 warning, 68/68 test, SQL và UI PASS, 48 ca hồi quy migration. | Chờ nghiệm thu tài khoản nhân viên |
| — | 2026-12-31 | Quyết định quy trình | Từ T04 áp dụng quy tắc ngữ cảnh hẹp, subagent không fork mặc định, truy xuất/Graphify theo nhu cầu, wait và checkpoint usage tại mục 2.2/2.5. Giữ tiêu chí nghiệm thu và kiểm thử. | Chủ dự án yêu cầu |
| — | 2026-12-30 | Quyết định quy trình | Chuyển sang Git workflow cho dự án cá nhân, commit/push/merge trực tiếp, giữ nguyên nghiệm thu task và CI. | Chủ dự án xác nhận |

### Mẫu bàn giao task

Khi chuyển `READY_FOR_TEST`, ghi một mục trong nhật ký hoặc liên kết bằng chứng có nội dung sau.

```text
Task ID và trạng thái:
Phạm vi đã thực hiện:
Subagent (model, phần việc và kết quả):
Token usage (nếu có: input/cached/uncached/output, số lượt gọi, phạm vi đo):
File/module đã thay đổi:
Migration và dữ liệu test:
Build/test do agent thực hiện và kết quả:
Hướng dẫn test cho chủ dự án, kết quả mong đợi:
Vấn đề/giới hạn còn mở (nếu có):
Tiến trình test/build còn giữ để nghiệm thu (nếu có):
Commit/nhánh hoặc vị trí artifact (nếu có):
Kết quả nghiệm thu của chủ dự án:
```

Nếu mã audit có nhiều task triển khai, chỉ xem hạng mục audit hoàn thành sau khi toàn bộ task liên quan ở phạm vi release hiện tại đã đạt nghiệm thu. Agent chính kiểm tra lại phạm vi khi đóng từng milestone.
