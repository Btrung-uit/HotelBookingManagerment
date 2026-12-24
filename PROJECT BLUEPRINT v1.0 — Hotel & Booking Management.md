# PROJECT BLUEPRINT v1.0

## Hotel & Booking Management System

**Course:** Lập trình trực quan  
**Language:** C#  
**GUI Framework:** Windows Forms (WinForms)  
**IDE:** Visual Studio  
**Database:** SQL Server  
**Team size:** 4 members  
**Project role:** Team Leader + Developer  
**Target:** Hoàn thành trước giữa tháng 11/2026

---

# 1. PROJECT OVERVIEW

## 1.1. Problem Statement

Các nghiệp vụ khách sạn cơ bản thường liên quan đến nhiều đối tượng và trạng thái:

- Khách hàng
- Phòng
- Loại phòng
- Đặt phòng
- Nhận phòng
- Trả phòng
- Thanh toán
- Hóa đơn

Nếu quản lý thủ công hoặc bằng các bảng dữ liệu rời rạc, dễ xảy ra:

- Trùng lịch đặt phòng.
- Không theo dõi chính xác trạng thái phòng.
- Tính tiền sai.
- Khó tra cứu lịch sử khách hàng.
- Khó theo dõi doanh thu.
- Dữ liệu không nhất quán giữa các nghiệp vụ.

## 1.2. Proposed Solution

Xây dựng hệ thống **Hotel & Booking Management System** bằng C# WinForms, cung cấp một giao diện desktop thân thiện cho nhân viên khách sạn.

Hệ thống tập trung vào quy trình:

```text
Customer
   ↓
Booking
   ↓
Check-in
   ↓
Stay
   ↓
Check-out
   ↓
Payment / Invoice
   ↓
Room Cleaning
   ↓
Available
```

## 1.3. Target Users

### Primary User

**Receptionist / Front Desk Staff**

Thực hiện:

- Quản lý khách hàng.
- Kiểm tra phòng.
- Tạo booking.
- Check-in.
- Check-out.
- Thanh toán.

### Secondary User

**Manager**

Thực hiện:

- Theo dõi dashboard.
- Xem phòng.
- Xem booking.
- Xem doanh thu.
- Quản lý người dùng.

---

# 2. PROJECT OBJECTIVES

## 2.1. Functional Objectives

Hệ thống phải hỗ trợ:

1. Đăng nhập.
2. Quản lý khách hàng.
3. Quản lý loại phòng.
4. Quản lý phòng.
5. Tìm phòng trống.
6. Tạo booking.
7. Kiểm tra booking trùng lịch.
8. Hủy booking.
9. Check-in.
10. Check-out.
11. Tính tiền.
12. Thanh toán.
13. Hóa đơn.
14. Dashboard.
15. Báo cáo cơ bản.

## 2.2. Technical Objectives

Nhóm phải thể hiện được:

- Object-Oriented Programming.
- Separation of concerns.
- Layered architecture.
- Database relational design.
- CRUD.
- Validation.
- Exception handling.
- Business logic.
- SQL queries.
- Git/GitHub workflow.
- Debugging.
- Testing.

## 2.3. UX Objectives

Giao diện phải:

- Nhất quán.
- Dễ học.
- Không quá màu mè.
- Dễ nhìn.
- Dữ liệu thẳng hàng.
- Nút chức năng rõ ràng.
- Có validation.
- Có thông báo lỗi/thành công.
- Có confirmation với thao tác nguy hiểm.

---

# 3. PROJECT SCOPE

## 3.1. IN SCOPE — BẮT BUỘC

### Authentication

- Login.
- Logout.
- Role cơ bản.

### Customer Management

- Create.
- Read.
- Update.
- Delete / deactivate.
- Search.
- View booking history.

### Room Management

- Room list.
- Room type.
- Room price.
- Capacity.
- Status.
- Search/filter.

### Booking Management

- Create booking.
- Select customer.
- Select dates.
- Search available rooms.
- Add room.
- Calculate estimated total.
- Cancel booking.
- View booking details.

### Check-in

- Find booking.
- Verify guest.
- Confirm check-in.
- Update room status.

### Check-out

- View current stay.
- Calculate final amount.
- Confirm payment.
- Complete checkout.
- Update room status.

### Payment

- Cash.
- Bank transfer/card nếu nhóm có thời gian.
- Payment status.
- Payment history.

### Dashboard

- Total rooms.
- Available rooms.
- Occupied rooms.
- Today's check-in.
- Today's check-out.
- Revenue.

---

# 4. OUT OF SCOPE

Để tránh scope creep, v1.0 KHÔNG bắt buộc:

- Online booking qua website.
- Mobile application.
- Email/SMS notification.
- Online payment gateway.
- AI chatbot.
- Integration với OTA như Booking.com/Agoda.
- Multi-branch hotel.
- Real-time cloud synchronization.
- Advanced accounting.
- Inventory management.
- Housekeeping module phức tạp.

Nếu core system hoàn thành sớm mới xem xét feature mở rộng.

---

# 5. ACTORS

```text
                ┌─────────────────────┐
                │ Hotel Management App│
                └──────────┬──────────┘
                           │
              ┌────────────┴────────────┐
              │                         │
       Receptionist                  Manager
              │                         │
       Booking / Check-in        Dashboard / Report
       Check-out / Payment       Room / Customer
```

---

# 6. CORE USER FLOWS

## 6.1. Booking Flow

```text
Open Booking
      ↓
Select Customer
      ↓
Select Check-in / Check-out
      ↓
System checks available rooms
      ↓
Select Room
      ↓
Calculate estimated price
      ↓
Confirm booking
      ↓
Booking Created
```

## 6.2. Check-in Flow

```text
Find Booking
      ↓
Verify Customer
      ↓
Verify Room
      ↓
Confirm Check-in
      ↓
Room = OCCUPIED
      ↓
Booking = CHECKED_IN
```

## 6.3. Check-out Flow

```text
Find Active Booking
      ↓
Calculate room cost
      ↓
Add services / surcharge
      ↓
Apply discount
      ↓
Calculate final total
      ↓
Payment
      ↓
Generate Invoice
      ↓
Booking = COMPLETED
      ↓
Room = CLEANING
```

Sau khi phòng được xử lý:

```text
CLEANING → AVAILABLE
```

---

# 7. SYSTEM ARCHITECTURE

## 7.1. Architecture

Áp dụng layered architecture:

```text
┌──────────────────────────────────────┐
│         PRESENTATION LAYER           │
│             WinForms                 │
│ Login / Dashboard / Forms            │
└──────────────────┬───────────────────┘
                   │
┌──────────────────▼───────────────────┐
│          BUSINESS LAYER              │
│ Services / Validation / Rules        │
│ BookingService                       │
│ RoomService                          │
│ CustomerService                      │
│ PaymentService                       │
└──────────────────┬───────────────────┘
                   │
┌──────────────────▼───────────────────┐
│          DATA ACCESS LAYER           │
│ Repository / Query / DB Access       │
└──────────────────┬───────────────────┘
                   │
┌──────────────────▼───────────────────┐
│              SQL SERVER              │
└──────────────────────────────────────┘
```

## 7.2. Rule

WinForms **không trực tiếp chứa toàn bộ business logic**.

Không nên:

```text
Button_Click()
{
    150 dòng SQL + validation + calculation
}
```

Nên:

```text
Button_Click()
      ↓
BookingService.CreateBooking()
      ↓
BookingRepository
      ↓
SQL Server
```

---

# 8. PROJECT STRUCTURE

Đề xuất:

```text
HotelBookingManagement/
│
├── HotelBookingManagement.sln
│
├── src/
│   │
│   ├── HotelBookingManagement/
│   │   ├── Forms/
│   │   ├── Controls/
│   │   ├── Program.cs
│   │   └── UI/
│   │
│   ├── HotelBookingManagement.Business/
│   │   ├── Services/
│   │   ├── Validators/
│   │   └── Interfaces/
│   │
│   ├── HotelBookingManagement.Data/
│   │   ├── Repositories/
│   │   ├── Database/
│   │   └── Interfaces/
│   │
│   └── HotelBookingManagement.Models/
│       ├── Customer.cs
│       ├── Room.cs
│       ├── RoomType.cs
│       ├── Booking.cs
│       ├── BookingDetail.cs
│       ├── Payment.cs
│       └── User.cs
│
├── database/
│   ├── schema.sql
│   └── seed.sql
│
├── docs/
│   ├── ERD.png
│   ├── Architecture.png
│   ├── UseCase.png
│   ├── UI/
│   └── Report/
│
├── README.md
├── .gitignore
└── LICENSE
```

---

# 9. DATABASE DESIGN

## 9.1. Main Tables

### Users

```text
UserId
Username
PasswordHash
FullName
Role
IsActive
CreatedAt
```

### Customers

```text
CustomerId
FullName
Phone
Email
IdentityNumber
Address
DateOfBirth
CreatedAt
```

### RoomTypes

```text
RoomTypeId
Name
Capacity
PricePerNight
Description
```

### Rooms

```text
RoomId
RoomNumber
RoomTypeId
Floor
Status
Description
```

Status:

```text
AVAILABLE
RESERVED
OCCUPIED
CLEANING
MAINTENANCE
```

### Bookings

```text
BookingId
CustomerId
BookingDate
CheckInDate
CheckOutDate
Status
TotalAmount
CreatedBy
CreatedAt
```

Status:

```text
PENDING
CONFIRMED
CHECKED_IN
COMPLETED
CANCELLED
```

### BookingDetails

```text
BookingDetailId
BookingId
RoomId
PricePerNight
NumberOfNights
Subtotal
```

### Payments

```text
PaymentId
BookingId
Amount
PaymentMethod
PaymentDate
Status
```

---

# 10. DATABASE RELATIONSHIPS

```text
User
 │
 └──────< Booking

Customer
 │
 └──────< Booking
              │
              └──────< BookingDetail >────── Room
                                             │
                                             └──── RoomType

Booking
 │
 └──────< Payment
```

Relationship summary:

```text
Customer 1 ─── N Booking
User     1 ─── N Booking
Booking  1 ─── N BookingDetail
Room     1 ─── N BookingDetail
RoomType 1 ─── N Room
Booking  1 ─── N Payment
```

---

# 11. IMPORTANT BUSINESS RULES

## BR-01 — Check-out must be after check-in

```text
CheckOutDate > CheckInDate
```

Nếu không:

```text
Reject booking
```

## BR-02 — Không được double booking

Hai booking bị xem là overlap nếu:

```text
ExistingCheckIn < NewCheckOut
AND
ExistingCheckOut > NewCheckIn
```

Nếu tồn tại booking overlap:

```text
Room không khả dụng
```

## BR-03 — Không check-in booking đã cancelled

```text
CANCELLED → Check-in prohibited
```

## BR-04 — Không check-out booking chưa check-in

```text
CONFIRMED/PENDING → Check-out prohibited
```

## BR-05 — Room status phải đồng bộ

Ví dụ:

```text
Check-in  → OCCUPIED
Check-out → CLEANING
Cleaning complete → AVAILABLE
```

## BR-06 — Tổng tiền

```text
RoomCost
= NumberOfNights × PricePerNight

FinalAmount
= RoomCost
+ ServiceCost
+ Surcharge
- Discount
```

## BR-07 — Không được thanh toán vượt tổng tiền

```text
PaymentAmount <= RemainingAmount
```

---

# 12. CORE ALGORITHMS

## Algorithm 1 — Room Availability

### Input

```text
CheckInDate
CheckOutDate
```

### Processing

Tìm các room có booking overlap:

```text
ExistingCheckIn < RequestedCheckOut
AND
ExistingCheckOut > RequestedCheckIn
```

Loại các phòng có:

```text
MAINTENANCE
OCCUPIED
```

Tùy business rule, phòng RESERVED cũng phải được loại nếu overlap.

### Output

```text
List<Room>
```

---

# 13. ALGORITHM 2 — PRICE CALCULATION

```text
NumberOfNights
= CheckOutDate - CheckInDate

RoomCost
= NumberOfNights × PricePerNight

FinalAmount
= RoomCost
+ ServiceCost
+ Surcharge
- Discount
```

Hệ thống phải đảm bảo:

```text
FinalAmount >= 0
```

---

# 14. ALGORITHM 3 — ROOM STATUS TRANSITION

```text
AVAILABLE
    │
    ├── Booking ──→ RESERVED
    │
RESERVED
    │
    └── Check-in ──→ OCCUPIED
                         │
                         └── Check-out ──→ CLEANING
                                             │
                                             └── AVAILABLE
```

Một số trạng thái không được phép chuyển trực tiếp nếu vi phạm nghiệp vụ.

---

# 15. UI/UX DESIGN SYSTEM

## 15.1. Overall Style

Phong cách:

**Modern Hotel Management Dashboard**

Nguyên tắc:

- Clean.
- Professional.
- Consistent.
- Information-first.
- Không sử dụng quá nhiều animation.

## 15.2. Layout

Main window:

```text
┌─────────────────────────────────────────────────────────┐
│ Logo             Hotel Management          User ▼       │
├───────────────┬─────────────────────────────────────────┤
│ Dashboard     │                                         │
│               │                 Content                 │
│ Bookings      │                                         │
│               │                                         │
│ Customers     │                                         │
│               │                                         │
│ Rooms         │                                         │
│               │                                         │
│ Payments      │                                         │
│               │                                         │
│ Reports       │                                         │
└───────────────┴─────────────────────────────────────────┘
```

## 15.3. Design Rules

Tất cả form:

- Label thẳng hàng.
- TextBox cùng chiều rộng trong cùng nhóm.
- Button cùng style.
- Table có header rõ.
- Padding nhất quán.
- Error message rõ nghĩa.
- Delete luôn yêu cầu confirmation.

## 15.4. Color Roles

Không cần khóa exact hex ở v1.0; nhóm nên chọn **1 màu primary + neutral + semantic colors**.

Semantic:

```text
Success → Green
Warning → Yellow/Orange
Danger  → Red
Info    → Blue
```

---

# 16. SCREENS

## Screen 01 — Login

Elements:

```text
Username
Password
Login
Remember me
Error message
```

---

## Screen 02 — Dashboard

Cards:

```text
Total Rooms
Available
Occupied
Today's Bookings
Today's Check-in
Today's Check-out
Revenue
```

---

## Screen 03 — Customer Management

```text
Search
Add
Edit
Deactivate
Refresh

DataGridView:
ID
Name
Phone
Email
Identity
```

---

## Screen 04 — Room Management

```text
Search
Filter by status
Filter by room type
Add
Edit
Update status
```

Table:

```text
Room Number
Room Type
Capacity
Price
Floor
Status
```

---

## Screen 05 — Room Type Management

```text
Type Name
Capacity
Price
Description
```

---

## Screen 06 — Booking

Đây là màn hình quan trọng nhất.

Layout:

```text
Customer
[ Search Customer ]

[ Check-in Date ]

[ Check-out Date ]

[ Search Available Rooms ]

Available Rooms
────────────────────
Room 101
Room 102
Room 205

Selected Rooms
────────────────────

Price Summary
────────────────────

Subtotal
Discount
Surcharge
Total

[ Confirm Booking ]
```

---

## Screen 07 — Check-in

```text
Search Booking
      ↓
Booking information
      ↓
Guest information
      ↓
Room information
      ↓
[ Confirm Check-in ]
```

---

## Screen 08 — Check-out / Invoice

```text
Booking
Customer
Room
Check-in
Check-out
Number of nights

Room cost
Service cost
Surcharge
Discount
Total

Payment method

[ Complete Payment ]
[ Generate Invoice ]
```

---

## Screen 09 — Reports

Có thể gồm:

```text
Revenue by date
Booking count
Occupancy
Room status
```

Nếu không đủ thời gian, chỉ cần báo cáo dạng bảng.

---

# 17. TEAM STRUCTURE

Phân công cuối kỳ cập nhật ngày 24/12/2026 gồm 86 task. TV04 phụ trách P02, P05, A07, UI01 và DASH01. TV01 phụ trách Payment/Invoice, TEST05, tài liệu và slide. TV02 phụ trách UI03–UI06, TV03 phụ trách DASH03–DASH05. Chi tiết owner từng task ở mục 23, tiến độ được theo dõi trong [timeline nhóm](https://docs.google.com/spreadsheets/d/1yGsYUffg9vA8gsQ2gE1DiugGsMJ9MA_JmzzgwFhy874/edit?gid=545511042#gid=545511042).

| Thành viên | MSSV | Vai trò | Số task |
| :--- | :---: | :--- | :---: |
| Nguyễn Đức Bảo Trung | 25521963 | TV01 — Leader | 35 |
| Lê Gia Bảo | 25520132 | TV02 | 22 |
| Nguyễn Thành Phát | 25521372 | TV03 | 24 |
| Lê Anh Duy | 23520365 | TV04 | 5 |

## MEMBER 01 — TV01 / LEADER

Trưởng nhóm điều phối tích hợp, GitHub và review.

- Planning (P01, P03, P08).
- Architecture (A01, A02, A06).
- Database (DB01, DB02, DB03, DB04, DB05, DB06, DB07).
- Authentication (AUTH01, AUTH02, AUTH03, AUTH04).
- Payment (PAY01, PAY02, PAY03, PAY04, PAY05).
- UI/UX (UI02).
- Testing (TEST05, TEST06, TEST07, TEST08).
- Documentation (DOC01, DOC02, DOC03).
- Presentation (PRES01, PRES02, PRES03, PRES04).
- Release (REL01).

---

## MEMBER 02 — TV02 / CUSTOMER, ROOM & UI

- Planning (P06).
- Architecture (A03, A04).
- Customer (CUS01, CUS02, CUS03, CUS04, CUS05).
- Room (ROOM01, ROOM02, ROOM03, ROOM04, ROOM05, ROOM06).
- Dashboard / Report (DASH02).
- UI/UX (UI03, UI04, UI05, UI06).
- Testing (TEST01, TEST02).
- Presentation (PRES05).

---

## MEMBER 03 — TV03 / BOOKING, CHECK-IN/OUT & DASHBOARD

- Planning (P04, P07).
- Architecture (A05).
- Booking (BOOK01, BOOK02, BOOK03, BOOK04, BOOK05, BOOK06, BOOK07, BOOK08).
- Check-in / Check-out (CI01, CI02, CI03, CI04, CO01, CO02, CO03).
- Dashboard / Report (DASH03, DASH04, DASH05).
- Testing (TEST03, TEST04).
- Presentation (PRES06).

---

## MEMBER 04 — TV04 / PLANNING, ARCHITECTURE & UI

TV04 thực hiện các nhiệm vụ đã phân công ở giai đoạn lập kế hoạch, thiết kế kiến trúc và giao diện.

- Planning (P02, P05).
- Architecture (A07).
- Dashboard / Report (DASH01).
- UI/UX (UI01).

---

# 18. IMPORTANT TEAM RULE

Phân chia ownership trong timeline là **khung trách nhiệm**, không phải con số dùng để "chia điểm" một cách máy móc.

Thực tế contribution sẽ được chứng minh bằng:

```text
Tasks
+
Issues
+
Commits
+
Pull Requests
+
Code
+
Report
+
Presentation
```

---

# 19. GITHUB WORKFLOW

## Branches

```text
main
develop

feature/auth
feature/customer
feature/room
feature/booking
feature/checkin
feature/payment
feature/dashboard
feature/foundation
feature/ui-system
```

`feature/navigation` được gộp vào `feature/auth`. Không cần tạo `release/v1.0`; phát hành cuối kỳ dùng Pull Request `develop → main`. Các branch `docs/<topic>` chỉ tạo khi bắt đầu làm tài liệu hoặc slide.

## Flow

```text
Issue
 ↓
Task branch (ưu tiên branch ngắn theo task)
 ↓
Code
 ↓
Commit
 ↓
Push
 ↓
Pull Request
 ↓
Review
 ↓
Merge vào develop
 ↓
Pull Request develop → main khi bản tích hợp ổn định
```

---

# 20. COMMIT CONVENTION

Sử dụng:

```text
feat:
fix:
refactor:
docs:
test:
chore:
```

Ví dụ:

```text
feat: add customer management form
feat: implement room availability checking
feat: add booking creation workflow
fix: prevent overlapping bookings
fix: validate invalid checkout date
refactor: move booking logic to service layer
test: add booking validation tests
docs: update database setup guide
```

Không dùng commit:

```text
update
abc
test
final
final2
fix fix
```

---

# 21. ISSUE NAMING

Format:

```text
[MODULE] Task description
```

Ví dụ:

```text
[AUTH] Implement login
[CUSTOMER] Create customer form
[ROOM] Implement room CRUD
[BOOKING] Implement availability checking
[BOOKING] Prevent duplicate booking
[PAYMENT] Implement invoice calculation
[UI] Standardize form layout
[DOCS] Write installation guide
```

---

# 22. GITHUB PROJECT BOARD

Columns:

```text
BACKLOG
   ↓
TODO
   ↓
IN PROGRESS
   ↓
CODE REVIEW
   ↓
TESTING
   ↓
DONE
```

Mỗi task cần:

```text
Title
Owner
Priority
Deadline
Module
Status
```

---

# 23. BACKLOG V1.0

Danh sách phân công cuối kỳ ngày 24/12/2026. Các mã task và owner theo bảng đã chốt của nhóm.

## A. Planning — 8 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| P01 | Xác định bài toán và mục tiêu | TV01 |
| P02 | Xác định người dùng mục tiêu | TV04 |
| P03 | Chốt phạm vi v1.0 | TV01 |
| P04 | Chốt yêu cầu chức năng | TV03 |
| P05 | Chốt yêu cầu phi chức năng | TV04 |
| P06 | Hoàn thiện Use Case | TV02 |
| P07 | Hoàn thiện user flow | TV03 |
| P08 | Duyệt blueprint và phân công | TV01 |

---

## B. Architecture — 7 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| A01 | Tạo solution WinForms hợp lệ | TV01 |
| A02 | Thiết lập project layers | TV01 |
| A03 | Khai báo shared Models | TV02 |
| A04 | Khai báo repository interfaces | TV02 |
| A05 | Khai báo service interfaces | TV03 |
| A06 | Thiết lập dependency flow | TV01 |
| A07 | Hoàn thiện sơ đồ kiến trúc | TV04 |

---

## C. Database — 7 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| DB01 | Tạo database và connection mẫu | TV01 |
| DB02 | Tạo bảng Users | TV01 |
| DB03 | Tạo bảng Customers | TV01 |
| DB04 | Tạo bảng RoomTypes | TV01 |
| DB05 | Tạo bảng Rooms | TV01 |
| DB06 | Tạo Bookings, Details, Payments | TV01 |
| DB07 | Tạo seed data phục vụ demo | TV01 |

---

## D. Authentication — 4 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| AUTH01 | Làm giao diện đăng nhập | TV01 |
| AUTH02 | Xây authentication service | TV01 |
| AUTH03 | Xử lý mật khẩu và tài khoản inactive | TV01 |
| AUTH04 | Thêm logout và session cơ bản | TV01 |

---

## E. Customer — 5 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| CUS01 | Làm form Customer | TV02 |
| CUS02 | Xây Customer CRUD | TV02 |
| CUS03 | Thêm Customer validation | TV02 |
| CUS04 | Thêm Customer search | TV02 |
| CUS05 | Hiển thị booking history | TV02 |

---

## F. Room — 6 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| ROOM01 | Làm RoomType form | TV02 |
| ROOM02 | Xây Room CRUD | TV02 |
| ROOM03 | Quản lý room status | TV02 |
| ROOM04 | Thêm Room search | TV02 |
| ROOM05 | Thêm lọc theo loại/trạng thái | TV02 |
| ROOM06 | Thêm Room validation | TV02 |

---

## G. Booking — 8 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| BOOK01 | Làm Booking form | TV03 |
| BOOK02 | Chọn khách hàng cho booking | TV03 |
| BOOK03 | Kiểm tra ngày hợp lệ | TV03 |
| BOOK04 | Truy vấn phòng còn trống | TV03 |
| BOOK05 | Chặn trùng lịch đặt phòng | TV03 |
| BOOK06 | Tạo và lưu booking | TV03 |
| BOOK07 | Hủy booking | TV03 |
| BOOK08 | Ước tính giá booking | TV03 |

---

## H. Check-in / Check-out — 7 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| CI01 | Làm Check-in form | TV03 |
| CI02 | Tìm booking để check-in | TV03 |
| CI03 | Xác thực điều kiện check-in | TV03 |
| CI04 | Cập nhật room status khi check-in | TV03 |
| CO01 | Làm Check-out form | TV03 |
| CO02 | Tính hóa đơn cuối kỳ lưu trú | TV03 |
| CO03 | Cập nhật booking/room khi check-out | TV03 |

---

## I. Payment — 5 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| PAY01 | Làm Payment form | TV01 |
| PAY02 | Thêm Payment validation | TV01 |
| PAY03 | Tạo và lưu payment | TV01 |
| PAY04 | Sinh invoice | TV01 |
| PAY05 | Hiển thị payment history | TV01 |

---

## J. Dashboard / Report — 5 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| DASH01 | Làm dashboard layout | TV04 |
| DASH02 | Thống kê trạng thái phòng | TV02 |
| DASH03 | Thống kê booking | TV03 |
| DASH04 | Thống kê doanh thu | TV03 |
| DASH05 | Làm Report screen | TV03 |

---

## K. UI/UX — 6 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| UI01 | Xây design system chung | TV04 |
| UI02 | Xây main navigation | TV01 |
| UI03 | Chuẩn hóa buttons | TV02 |
| UI04 | Chuẩn hóa forms | TV02 |
| UI05 | Chuẩn hóa DataGridView | TV02 |
| UI06 | Thông báo lỗi/thành công | TV02 |

---

## L. Testing — 8 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| TEST01 | Test Customer module | TV02 |
| TEST02 | Test Room module | TV02 |
| TEST03 | Test Booking và conflict | TV03 |
| TEST04 | Test Check-in/out | TV03 |
| TEST05 | Test Payment/Invoice | TV01 |
| TEST06 | Integration testing end-to-end | TV01 |
| TEST07 | Fix bugs theo mức độ ưu tiên | TV01 |
| TEST08 | Final regression testing | TV01 |

---

## M. Documentation — 3 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| DOC01 | Chụp ảnh UI và cập nhật README | TV01 |
| DOC02 | Hoàn thiện ERD, architecture, use case | TV01 |
| DOC03 | Viết báo cáo và phân công đóng góp | TV01 |

---

## N. Presentation — 6 tasks

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| PRES01 | Lên outline slide | TV01 |
| PRES02 | Thiết kế slide demo | TV01 |
| PRES03 | Viết kịch bản thuyết trình | TV01 |
| PRES04 | Tập demo và thuyết trình | TV01 |
| PRES05 | Tập demo và thuyết trình | TV02 |
| PRES06 | Tập demo và thuyết trình | TV03 |

---

## O. Release — 1 task

| Mã task | Công việc | Owner |
| :--- | :--- | :---: |
| REL01 | Sửa lỗi sau buổi tập và chốt bản nộp | TV01 |

---

**Tổng cộng: 86 task**

| Thành viên | Số task |
| :--- | :---: |
| TV01 | 35 |
| TV02 | 22 |
| TV03 | 24 |
| TV04 | 5 |
| Tổng | 86 |

Số task dùng để theo dõi phân công và tiến độ. Mức độ đóng góp được xem xét dựa trên công việc và minh chứng thực tế theo mục 18.

---

# 24. DEFINITION OF DONE

Một task chỉ được xem là DONE khi:

```text
☐ Code complete
☐ Database works
☐ Validation exists
☐ UI follows design system
☐ Error handling exists
☐ Tested locally
☐ No obvious crash
☐ Commit created
☐ Push to GitHub
☐ Pull Request created
☐ Reviewed
☐ Merged
```

---

# 25. TIMELINE

## PHASE 1 — 11/10 → 14/10

### Foundation Contract

Deliverables:

```text
☐ Scope, Use Case và user flow được chốt
☐ ERD và schema v1 được chốt bởi TV01
☐ Solution/layers/Models/interfaces nền tảng
☐ UI design system cơ bản
☐ GitHub branches, task board và ownership file
```

### GATE 1

Không bắt đầu feature lớn nếu:

- Chưa có ERD.
- Chưa có architecture.
- Chưa chia module.
- Chưa có Git workflow.
- Schema v1 và Models chưa được TV01 review/merge.

---

# PHASE 2 — 15/10 → 17/10

## Foundation

Deliverables:

```text
☐ Solution
☐ Project layers
☐ SQL Server database
☐ Connection
☐ Models
☐ Base repositories và seed data
☐ Login
☐ Main Form
☐ Navigation
```

### GATE 2

Chạy được:

```text
Login
 ↓
Dashboard
 ↓
Navigation
 ↓
Database
```

---

# PHASE 3 — 18/10 → 25/10

## Core Management

Deliverables:

```text
☐ Customer
☐ Room Type
☐ Room
☐ Booking
☐ Availability
☐ Booking conflict detection
```

### GATE 3

Luồng sau phải chạy:

```text
Customer
 ↓
Search room
 ↓
Book room
 ↓
Booking saved
```

---

# PHASE 4 — 26/10 → 01/11

## Hotel Operations

Deliverables:

```text
☐ Check-in
☐ Check-out
☐ Payment
☐ Invoice
☐ Room state transition
☐ Dashboard basic statistics
```

### GATE 4

Phải hoàn thành:

```text
Booking
 ↓
Check-in
 ↓
Occupied
 ↓
Check-out
 ↓
Payment
 ↓
Invoice
 ↓
Cleaning
 ↓
Available
```

---

# PHASE 5 — 02/11 → 06/11

## UI/UX + Integration

Deliverables:

```text
☐ Standardized UI
☐ Dashboard polishing
☐ Table formatting
☐ Validation
☐ Notifications
☐ Search/filter
☐ Final navigation
```

### GATE 5

Người mới sử dụng hệ thống phải có thể hiểu cách dùng mà không cần developer hướng dẫn từng control.

---

# PHASE 6 — 07/11 → 10/11

## Testing & Stabilization

Deliverables:

```text
☐ Functional testing
☐ Integration testing
☐ Invalid input testing
☐ Booking conflict testing
☐ Payment testing
☐ Bug fixing
☐ Regression testing
```

### GATE 6

Không còn:

```text
Critical bug
Crash ở core workflow
Double booking
Sai tổng tiền
Sai trạng thái phòng
```

---

# PHASE 7 — 11/11 → 15/11

## Finalization

Từ 10/11 là **feature freeze**. Từ thời điểm này:

**KHÔNG THÊM FEATURE LỚN.**

Chỉ:

```text
☐ Fix bugs
☐ UI polishing
☐ README
☐ Report
☐ Screenshots
☐ Presentation
☐ Demo script
☐ Final GitHub cleanup
```

### Finalization checkpoints

```text
11–13/11  Documentation, report, screenshots và slide
14/11     Tổng duyệt demo/thuyết trình
15/11     Buffer cuối, release và chốt bản nộp
```

---

# 26. REPORT STRUCTURE

## Chapter 1 — Introduction

```text
1.1 Problem
1.2 Motivation
1.3 Objectives
1.4 Target Users
1.5 Scope
```

## Chapter 2 — Requirement Analysis

```text
2.1 Functional requirements
2.2 Non-functional requirements
2.3 Use case
2.4 User flow
```

## Chapter 3 — System Design

```text
3.1 Architecture
3.2 Project structure
3.3 Database
3.4 ERD
```

## Chapter 4 — Implementation

```text
4.1 Authentication
4.2 Customer
4.3 Room
4.4 Booking
4.5 Check-in
4.6 Check-out
4.7 Payment
4.8 Dashboard
```

## Chapter 5 — Algorithms

```text
5.1 Availability checking
5.2 Booking conflict
5.3 Price calculation
5.4 Room state transition
```

## Chapter 6 — Testing

```text
6.1 Test strategy
6.2 Test cases
6.3 Results
6.4 Bug fixes
```

## Chapter 7 — Conclusion

```text
7.1 Achievements
7.2 Limitations
7.3 Future development
```

## Appendix

```text
Screenshots
Database
GitHub
Team contribution
```

---

# 27. PRESENTATION — 6 SLIDES

## Slide 1 — Problem

```text
Hotel management problem
↓
Booking conflicts
↓
Room tracking
↓
Billing
```

## Slide 2 — Solution & Workflow

```text
Customer
→ Booking
→ Check-in
→ Stay
→ Check-out
→ Payment
```

## Slide 3 — Architecture

```text
WinForms
↓
Business
↓
Data
↓
SQL Server
```

## Slide 4 — UI / Core Features

Screenshots:

```text
Dashboard
Booking
Room
Check-in
Check-out
```

## Slide 5 — Technical Highlights

```text
Room availability
Booking conflict detection
Price calculation
State management
Layered architecture
```

## Slide 6 — Result / Contribution

```text
Functional
Usable
Maintainable
GitHub
Team contribution
```

---

# 28. DEMO SCRIPT

Demo không nên click lung tung.

Script chuẩn:

```text
01 Login
02 Dashboard
03 Create/Search customer
04 Open booking
05 Select date
06 Find available room
07 Create booking
08 Check-in
09 Show room = OCCUPIED
10 Check-out
11 Calculate bill
12 Payment
13 Generate invoice
14 Show room = CLEANING
15 Finish
```

Nếu có sự cố, phải có demo dataset dự phòng.

---

# 29. TEST DATA

Nên chuẩn bị sẵn:

```text
20 Customers
20–30 Rooms
4–5 Room Types
10–20 Bookings
5–10 Payments
```

Trong đó cần cố tình có:

```text
Available room
Reserved room
Occupied room
Cleaning room
Maintenance room

Upcoming booking
Current booking
Completed booking
Cancelled booking
```

---

# 30. README REQUIREMENTS

README phải có:

```text
# Hotel & Booking Management

## Overview

## Features

## Technology Stack

## Architecture

## Database

## Project Structure

## Requirements

## Installation

## Database Setup

## Configuration

## Demo Account

## Screenshots

## Team Members

## GitHub Workflow
```

Không commit credential thật.

---

# 31. FINAL QUALITY CHECKLIST

## Functional

```text
☐ Login
☐ Customer CRUD
☐ Room CRUD
☐ Booking
☐ Availability
☐ Check-in
☐ Check-out
☐ Payment
☐ Invoice
☐ Dashboard
```

## UI/UX

```text
☐ Alignment
☐ Consistent spacing
☐ Consistent buttons
☐ Clear typography
☐ Clear validation
☐ Confirmation dialogs
☐ Navigation consistency
☐ No unnecessary decoration
```

## Technical

```text
☐ Layered architecture
☐ OOP
☐ Repository/service separation
☐ Validation
☐ Exception handling
☐ SQL Server
☐ Business logic
☐ Algorithms documented
```

## GitHub

```text
☐ Public repository for report/demo phase
☐ Meaningful commits
☐ Branches
☐ Pull requests
☐ README
☐ No secrets
☐ Contribution traceable
```

## Documentation

```text
☐ Report
☐ ERD
☐ Architecture diagram
☐ Use case
☐ Screenshots
☐ Test cases
☐ Team contribution
```

---

# 32. PROJECT SUCCESS CRITERIA

Đồ án v1.0 được coi là hoàn thành khi đạt 5 điều kiện:

### S1 — Functional

Core workflow chạy end-to-end:

```text
Booking → Check-in → Check-out → Payment
```

### S2 — UX

Người dùng có thể thực hiện nghiệp vụ mà không bị rối.

### S3 — Technical

Source code có architecture rõ ràng.

### S4 — Evidence

GitHub thể hiện quá trình đóng góp thực tế.

### S5 — Presentation

Nhóm giải thích được:

```text
Why?
What?
How?
Algorithm?
Architecture?
Database?
Contribution?
```

---

# 33. LEADER OPERATING RULES

Leader phải giữ 6 nguyên tắc:

## Rule 1

Không thêm feature nếu core chưa ổn.

## Rule 2

Không merge code chưa review.

## Rule 3

Không để một thành viên giữ toàn bộ kiến thức của một module mà không ai khác hiểu.

## Rule 4

Mỗi tuần phải có một bản build chạy được.

## Rule 5

Report phải được viết song song với implementation.

## Rule 6

Từ 10/11 trở đi ưu tiên stability, không ưu tiên feature mới.

---

# 34. WEEKLY REVIEW

Mỗi cuối tuần nhóm họp khoảng 30–45 phút.

Agenda:

```text
1. Tuần này đã hoàn thành gì?
2. Task nào đang blocked?
3. Có bug nào?
4. Có thay đổi scope không?
5. Tuần sau làm gì?
6. GitHub có phản ánh đúng contribution không?
7. Report đã cập nhật chưa?
```

Cuối buổi phải có:

```text
DONE
BLOCKED
NEXT WEEK
```

---

# 35. FINAL PROJECT POSITIONING

Tên dự án:

**Hotel & Booking Management System**

Một câu mô tả:

> A desktop hotel management application developed with C# WinForms and SQL Server to manage customers, rooms, bookings, check-in/check-out and payment workflows through a structured and user-friendly interface.

Thông điệp khi báo cáo:

> **Nhóm không tập trung vào số lượng chức năng, mà tập trung xây dựng một quy trình quản lý khách sạn hoàn chỉnh, nhất quán và có thể sử dụng thực tế ở quy mô nhỏ.**

---

# 36. VERSION CONTROL OF THIS BLUEPRINT

**Version:** v1.0  
**Date:** 01/10/2026

Changes after v1.0 should be classified:

```text
Minor
→ UI adjustment
→ text
→ small validation

Moderate
→ additional report
→ minor feature

Major
→ new module
→ database change
→ architecture change
```

Major changes must be reviewed by all 4 members before implementation.

---

# 37. IMMEDIATE ACTIONS — 01/10/2026

Trong buổi họp đầu tiên, nhóm chỉ cần hoàn thành 10 việc sau:

```text
[01] Chốt tên project
[02] Chốt scope
[03] Chốt 4 thành viên + owner
[04] Tạo GitHub repository
[05] Tạo GitHub Project
[06] Chốt architecture
[07] Vẽ ERD
[08] Vẽ 8–9 wireframe màn hình
[09] Tạo solution C#
[10] Tạo milestone G1
```

Khi 10 mục này hoàn thành, nhóm mới bắt đầu implementation.

---

# 38. ONE-PAGE PROJECT MAP

```text
                  HOTEL & BOOKING MANAGEMENT
                              │
             ┌────────────────┼────────────────┐
             │                │                │
          Customer          Room            Booking
             │                │                │
             └────────────────┼────────────────┘
                              │
                         Check-in
                              │
                         Occupied
                              │
                        Check-out
                              │
                           Payment
                              │
                           Invoice
                              │
                          Cleaning
                              │
                          Available

TECHNICAL FOUNDATION
──────────────────────────────────────
C# + WinForms
Layered Architecture
SQL Server
Repository + Service
GitHub
Testing

DOCUMENTATION
──────────────────────────────────────
ERD
Use Case
Architecture
Report
Screenshots
README
Presentation
```

---

# 39. DEFINITION OF PROJECT DONE

Project v1.0 is complete when:

```text
CORE WORKFLOW       ████████████████████ 100%
DATABASE            ████████████████████ 100%
ARCHITECTURE        ████████████████████ 100%
UI/UX               ████████████████████ 100%
TESTING             ████████████████████ 100%
GITHUB              ████████████████████ 100%
REPORT              ████████████████████ 100%
PRESENTATION        ████████████████████ 100%
DEMO                ████████████████████ 100%
```

**Final priority order:**

```text
1. Correctness
2. Core workflow
3. Data integrity
4. UI/UX consistency
5. Architecture
6. Testing
7. Documentation
8. Nice-to-have features
```
