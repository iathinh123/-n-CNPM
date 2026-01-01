CREATE DATABASE QLKHACHSAN
USE QLKHACHSAN
DROP DATABASE QLKHACHSAN
--> 1. Bảng CHUCVU
CREATE TABLE CHUCVU
(
	MaCV CHAR(5) PRIMARY KEY,
	TenCV NVARCHAR(50),
);
--> 2. Bảng NGUOIDUNG
CREATE TABLE NGUOIDUNG
(
    MaTK CHAR(5) PRIMARY KEY,
    MaCV CHAR(5),
    TenTK NVARCHAR(50),
    MatKhau NVARCHAR(20),
    HoTen NVARCHAR(50),
    SDT VARCHAR(15),
    Gmail NVARCHAR(50),
    NgaySinh DATETIME,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(50),
    CCCD VARCHAR(20),
    CONSTRAINT FK_NGUOIDUNG_CHUCVU FOREIGN KEY (MaCV) REFERENCES CHUCVU(MaCV)
);
--> 3. Bảng LOAIPHONG
CREATE TABLE LOAIPHONG
(
    MaLP CHAR(5) PRIMARY KEY,
    TenLP NVARCHAR(50),
    SoNguoi INT
);
--> 4. Bảng PHONG
CREATE TABLE PHONG
(
    MaPhong CHAR(5) PRIMARY KEY,
    MaLP CHAR(5),
    Gia DECIMAL(18,2),
    TrangThai NVARCHAR(30),
    GhiChu NVARCHAR(100),

    CONSTRAINT FK_PHONG_LOAIPHONG FOREIGN KEY (MaLP) REFERENCES LOAIPHONG(MaLP)
);
--> 5. Bảng DATPHONG
CREATE TABLE DATPHONG
(
    MaDP CHAR(5) PRIMARY KEY,
    MaPhong CHAR(5),
    MaTK CHAR(5),
    NgayNhan DATE,
    NgayTra DATE,
    DatCoc DECIMAL(18,2),
    CONSTRAINT FK_DATPHONG_PHONG FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    CONSTRAINT FK_DATPHONG_NGUOIDUNG FOREIGN KEY (MaTK) REFERENCES NGUOIDUNG(MaTK)
);
--> 6. Bảng DICHVU
CREATE TABLE DICHVU
(
    MaDV CHAR(5) PRIMARY KEY,
    TenDV NVARCHAR(50),
    GiaDV DECIMAL(18,2)
);
--> 7. Bảng SDDICHVU
CREATE TABLE SDDICHVU
(
    MaSDDV CHAR(5) PRIMARY KEY,
    MaDP CHAR(5),
    MaDV CHAR(5),
    SoLuong INT,
	CONSTRAINT FK_SDDV_DATPHONG FOREIGN KEY (MaDP) REFERENCES DATPHONG(MaDP),
    CONSTRAINT FK_SDDV_DICHVU FOREIGN KEY (MaDV) REFERENCES DICHVU(MaDV)
);
--> 8. Bảng PHUTHU
CREATE TABLE PHUTHU
(
    MaPT CHAR(5) PRIMARY KEY,
    TenPT NVARCHAR(50),
    GiaPT DECIMAL(18,2)
);
--> 9. Bảng CTPHUTHU
CREATE TABLE CTPHUTHU
(
    MaCTPT CHAR(5) PRIMARY KEY,
    MaPT CHAR(5),
    MaDP CHAR(5),
    SoLuong INT,
    CONSTRAINT FK_CTPHUTHU_PHUTHU FOREIGN KEY (MaPT) REFERENCES PHUTHU(MaPT),
    CONSTRAINT FK_CTPHUTHU_DATPHONG FOREIGN KEY (MaDP) REFERENCES DATPHONG(MaDP)
);
--> 10. Bảng HOADON
CREATE TABLE HOADON
(
    MaHD CHAR(5) PRIMARY KEY,
    NgayLapHD DATE,
    TrangThai NVARCHAR(20),
    TongTien DECIMAL(18,2),
);
--> 11. Bảng CTHD
CREATE TABLE CTHD
(
    MaCTHD CHAR(5) PRIMARY KEY,
    MaHD CHAR(5),
    MaDP CHAR(5),
    ThanhTien DECIMAL(18,2),
    CONSTRAINT FK_CTHD_HOADON FOREIGN KEY (MaHD) REFERENCES HOADON(MaHD),
	CONSTRAINT FK_CTHD_DATPHONG FOREIGN KEY (MaDP) REFERENCES DATPHONG(MaDP)
);
--> 12. Bảng DANHGIA
CREATE TABLE DANHGIA
(
    MaHD CHAR(5) PRIMARY KEY,
    NoiDung NVARCHAR(200),
    SoSao INT,
    CONSTRAINT FK_DANHGIA_HOADON FOREIGN KEY (MaHD) REFERENCES HOADON(MaHD)
);

CREATE TABLE KHACHHANG_NHANTIN
(
    ID INT IDENTITY(1,1) PRIMARY KEY, -- Tự tăng
    Gmail NVARCHAR(100) NOT NULL,
    NgayDangKy DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE LOAIPHONG_DICHVU (
    MaLP CHAR(5) NOT NULL, -- Đổi từ VARCHAR(10) thành CHAR(5) cho khớp bảng gốc
    MaDV CHAR(5) NOT NULL, -- Đổi từ CHAR(5) (nếu cần kiểm tra lại bảng DICHVU dùng gì)
    PRIMARY KEY (MaLP, MaDV),
    FOREIGN KEY (MaLP) REFERENCES LOAIPHONG(MaLP),
    FOREIGN KEY (MaDV) REFERENCES DICHVU(MaDV)
);
-- 2. Gán dịch vụ cho từng loại phòng (Dữ liệu mẫu)

-- === LOẠI LP001 (Standard - Phòng thường) ===
-- Chỉ có Nước suối (DV001) và Dọn phòng (DV002 - Giặt ủi/Dọn)
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP001', 'DV001'); 
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP001', 'DV002');

-- === LOẠI LP002 (Deluxe - Phòng cao cấp) ===
-- Có Nước suối, Ăn sáng Buffet (DV005), Giặt ủi
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP002', 'DV001');
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP002', 'DV005'); -- Ăn sáng
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP002', 'DV002');

-- === LOẠI LP004 (VIP / Suite - Phòng Sang Trọng) ===
-- Full dịch vụ: Ăn sáng, Đưa đón sân bay, Spa, Trăng mật...
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP004', 'DV001'); -- Nước suối
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP004', 'DV005'); -- Ăn sáng Buffet
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP004', 'DV006'); -- Đưa đón sân bay
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP004', 'DV009'); -- Spa & Massage
INSERT INTO LOAIPHONG_DICHVU VALUES ('LP004', 'DV008');

EXEC sp_rename 'DATPHONG.AnhCCCD', 'CCCD', 'COLUMN';

UPDATE DICHVU SET DonVi = N'Chai' WHERE MaDV = 'DV001';
UPDATE DICHVU SET DonVi = N'Kg' WHERE MaDV = 'DV002';
UPDATE DICHVU SET DonVi = N'Suất' WHERE MaDV = 'DV003';
UPDATE DICHVU SET DonVi = N'Giờ' WHERE MaDV = 'DV004';
ALTER TABLE DICHVU ADD DonVi NVARCHAR(20);
GO
IF NOT EXISTS (SELECT * FROM DICHVU WHERE MaDV = 'DV005')
INSERT INTO DICHVU (MaDV, TenDV, GiaDV, DonVi) VALUES 
('DV005', N'Ăn sáng (Buffet)', 300000, N'Người/Ngày'),
('DV006', N'Đưa đón sân bay', 500000, N'Lượt'),
('DV007', N'Giường phụ (Extra Bed)', 750000, N'Cái/Đêm'),
('DV008', N'Trang trí phòng trăng mật', 1200000, N'Gói'),
('DV009', N'Spa & Massage', 600000, N'Suất');

INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT005', N'Phụ thu thêm người lớn', 150000);
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT006', N'Phụ thu trẻ em (6-12 tuổi)', 100000);

-- 2. Nhóm Vi phạm quy định (Phạt nặng)
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT007', N'Phạt hút thuốc trong phòng', 1000000);
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT008', N'Mang thú cưng trái phép', 500000);

-- 3. Nhóm Hư hỏng đồ vải (Rất hay gặp)
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT009', N'Làm bẩn ga/đệm (Vết ố nặng)', 300000);
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT010', N'Làm hỏng/rách khăn tắm', 150000);

-- 4. Nhóm Đồ đạc nhỏ & Minibar
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT011', N'Vỡ ly/cốc thủy tinh', 50000);
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT012', N'Vỡ gạt tàn/Bình hoa', 100000);
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT013', N'Làm mất dép đi trong phòng', 80000);

-- 5. Phụ thu Lễ Tết (Nếu khách sạn tăng giá dịp lễ)
INSERT INTO PHUTHU (MaPT, TenPT, GiaPT) VALUES ('PT014', N'Phụ thu ngày Lễ/Tết', 200000);

ALTER TABLE NGUOIDUNG DROP CONSTRAINT UQ_CCCD;
GO

-- BƯỚC 2: Tạo luật mới thông minh hơn
-- "Chỉ bắt trùng nếu có số liệu, còn nếu NULL thì bỏ qua"
CREATE UNIQUE INDEX UQ_CCCD_AllowNull 
ON NGUOIDUNG(CCCD) 
WHERE CCCD IS NOT NULL;
GO

-- 2. Cập nhật tài khoản 'ketoan01' (TK004) sang chức vụ mới này
-- (Lưu ý: Nếu bạn chưa có user này thì bỏ qua dòng update, chỉ cần nhớ CV003 là Kế toán)
UPDATE NGUOIDUNG 
SET MaCV = 'CV002' 
WHERE TenTK IN ('letan01', 'letan02');

-- B. Gán Kế toán (ketoan01) -> CV003
UPDATE NGUOIDUNG 
SET MaCV = 'CV003' 
WHERE TenTK = 'ketoan01';
UPDATE CHUCVU 
SET TenCV = N'Kế toán' 
WHERE MaCV = 'CV003';
UPDATE NGUOIDUNG 
SET MaCV = 'CV004'
WHERE TenTK NOT IN ('admin', 'letan01', 'letan02', 'ketoan01');
IF NOT EXISTS (SELECT * FROM CHUCVU WHERE MaCV = 'CV003')
BEGIN
    INSERT INTO CHUCVU (MaCV, TenCV) VALUES ('CV003', N'Kế toán');
END
IF NOT EXISTS (SELECT * FROM CHUCVU WHERE MaCV = 'CV003')
BEGIN
    INSERT INTO CHUCVU (MaCV, TenCV) VALUES ('CV003', N'Kế toán');
END

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SDDICHVU' and xtype='U')
CREATE TABLE SDDICHVU (
    MaSDDV VARCHAR(50) PRIMARY KEY, -- Tăng độ dài để chứa mã GUID
    MaDP VARCHAR(20),
    MaDV CHAR(5),
    SoLuong INT
);

-- Thêm Khách hàng (CV004) nếu chưa có
IF NOT EXISTS (SELECT * FROM CHUCVU WHERE MaCV = 'CV004')
BEGIN
    INSERT INTO CHUCVU (MaCV, TenCV) VALUES ('CV004', N'Khách hàng');
END
INSERT INTO CHUCVU VALUES
('CV001', N'Admin'),
('CV002', N'Nhân viên');


-- 1. Tạo hóa đơn cho Đơn đặt phòng DP003 (3.600.000 VNĐ) - Ngày 13/12/2025
INSERT INTO HOADON (MaHD, NgayLapHD, TrangThai, TongTien)
VALUES ('HD003', '2025-12-13', N'Đã thanh toán', 3600000);

-- Liên kết hóa đơn này với DP003
INSERT INTO CTHD (MaCTHD, MaHD, MaDP, ThanhTien)
VALUES ('CT003', 'HD003', 'DP003', 3600000);


-- 2. Tạo hóa đơn cho Đơn đặt phòng DP004 (3.600.000 VNĐ) - Ngày 13/12/2025
INSERT INTO HOADON (MaHD, NgayLapHD, TrangThai, TongTien)
VALUES ('HD004', '2025-12-13', N'Đã thanh toán', 3600000);

INSERT INTO CTHD (MaCTHD, MaHD, MaDP, ThanhTien)
VALUES ('CT004', 'HD004', 'DP004', 3600000);


-- 3. Tạo hóa đơn cho Đơn đặt phòng DP005 (2.200.000 VNĐ) - Ngày 14/12/2025
INSERT INTO HOADON (MaHD, NgayLapHD, TrangThai, TongTien)
VALUES ('HD005', '2025-12-14', N'Đã thanh toán', 2200000);

INSERT INTO CTHD (MaCTHD, MaHD, MaDP, ThanhTien)
VALUES ('CT005', 'HD005', 'DP005', 2200000);


-- 4. Tạo hóa đơn cho Đơn đặt phòng DP006 (1.300.000 VNĐ) - Ngày 14/12/2025
INSERT INTO HOADON (MaHD, NgayLapHD, TrangThai, TongTien)
VALUES ('HD006', '2025-12-14', N'Đã thanh toán', 1300000);

INSERT INTO CTHD (MaCTHD, MaHD, MaDP, ThanhTien)
VALUES ('CT006', 'HD006', 'DP006', 1300000);

INSERT INTO NGUOIDUNG VALUES
('TK001', 'CV001', 'admin', 'admin123', N'Nguyễn Minh Quân', '0912345678', 'admin@hotel.com', '1980-03-12', N'Nam', N'Hà Nội', '012345678'),

('TK002', 'CV002', 'letan01', '123456', N'Trần Thị Lan', '0988777665', 'lan@hotel.com', '1999-07-21', N'Nữ', N'Đà Nẵng', '023456789'),

('TK003', 'CV002', 'letan02', '123456', N'Phạm Anh Huy', '0977221133', 'huy@hotel.com', '1997-11-10', N'Nam', N'HCM', '034556789'),

('TK004', 'CV002', 'ketoan01', '123456', N'Lê Mỹ Nhi', '0966332211', 'nhi@hotel.com', '2000-05-15', N'Nữ', N'Cần Thơ', '045667891');

INSERT INTO LOAIPHONG VALUES
('LP001', N'Phòng đơn', 1),
('LP002', N'Phòng đôi', 2),
('LP003', N'Phòng Gia đình', 4),
('LP004', N'Phòng VIP', 2);

INSERT INTO PHONG VALUES
('P101', 'LP001', 450000, N'Trống', N''),
('P102', 'LP001', 450000, N'Đang ở', N''),
('P201', 'LP002', 650000, N'Trống', N''),
('P202', 'LP002', 650000, N'Đã đặt', N''),
('P301', 'LP003', 1100000, N'Trống', N''),
('P401', 'LP004', 1800000, N'Trống', N'');

INSERT INTO DATPHONG VALUES
('DP001', 'P102', 'TK002', '2025-11-28', '2025-11-30', 300000),
('DP002', 'P202', 'TK003', '2025-12-02', '2025-12-05', 350000);

INSERT INTO DICHVU VALUES
('DV001', N'Nước suối', 10000),
('DV002', N'Giặt ủi', 50000),
('DV003', N'Bữa sáng', 70000),
('DV004', N'Massage', 300000);

INSERT INTO SDDICHVU VALUES
('SD001', 'DP001', 'DV001', 4),   
('SD002', 'DP001', 'DV003', 2), 
('SD003', 'DP002', 'DV004', 1);   

INSERT INTO PHUTHU VALUES
('PT001', N'Check-in sớm', 200000),
('PT002', N'Check-out muộn', 250000),
('PT003', N'Mất chìa khóa phòng', 150000),
('PT004', N'Dọn phòng thêm', 60000);

INSERT INTO CTPHUTHU VALUES
('CTT01', 'PT001', 'DP001', 1),
('CTT02', 'PT004', 'DP001', 2);

INSERT INTO HOADON VALUES
('HD001', '2025-11-30', N'Đã thanh toán', 0),
('HD002', '2025-12-05', N'Chưa thanh toán', 0);

INSERT INTO CTHD VALUES
('CTD01', 'HD001', 'DP001', 0),
('CTD02', 'HD002', 'DP002', 0);

INSERT INTO DANHGIA VALUES
('HD001', N'Phòng sạch sẽ, nhân viên nhiệt tình. Tôi rất hài lòng!', 5);

