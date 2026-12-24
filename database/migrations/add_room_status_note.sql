USE HotelBookingDB;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Rooms', 'StatusNote') IS NULL
    ALTER TABLE dbo.Rooms ADD StatusNote nvarchar(255) NULL;

-- Chỉ nhận diện những ghi chú tạm thời có nguyên văn trong dữ liệu mẫu.
-- Mô tả do người dùng nhập được giữ lại.
EXEC sys.sp_executesql N'
    UPDATE r
    SET StatusNote = CASE WHEN r.Status = sample.Status THEN COALESCE(r.StatusNote, r.Description)
                          ELSE r.StatusNote END,
        Description = NULL
    FROM dbo.Rooms r
    INNER JOIN (VALUES
        (''102'', ''OCCUPIED'',    N''Phòng đơn đang có khách ở''),
        (''104'', ''MAINTENANCE'', N''Đang hỏng điều hòa, tạm khóa không cho đặt''),
        (''202'', ''RESERVED'',    N''Đã có khách đặt giữ trước''),
        (''203'', ''CLEANING'',    N''Khách vừa trả phòng lúc sáng, đang dọn vệ sinh''),
        (''302'', ''OCCUPIED'',    N''Gia đình 4 người đang lưu trú''),
        (''403'', ''RESERVED'',    N''Khách đoàn đã đặt trước''),
        (''502'', ''OCCUPIED'',    N''Khách VIP đang ở nghỉ dưỡng''),
        (''504'', ''MAINTENANCE'', N''Đang sơn sửa lại ban công, tạm ngưng phục vụ'')
    ) sample(RoomNumber, Status, Note)
        ON r.RoomNumber = sample.RoomNumber
       AND r.Description COLLATE Latin1_General_100_BIN2 = sample.Note COLLATE Latin1_General_100_BIN2;';

COMMIT;
GO
