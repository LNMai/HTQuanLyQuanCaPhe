



--CREATE DATABASE HERMOSACAFE;
--GO
--USE HERMOSACAFE;
--GO
SELECT TenDangNhap FROM TaiKhoan;
select * from NhanVien join TaiKhoan on TaiKhoan.MaTK = NhanVien.MaTK
DELETE FROM TaiKhoan
WHERE TenDangNhap IN ('abc', 'QLMoi', 'anhtuan', 'admin');

SELECT nv.MaNv, nv.HoTen, nv.MaTk, tk.TenDangNhap
FROM NhanVien nv
JOIN TaiKhoan tk ON nv.MaTk = tk.MaTk
ORDER BY nv.MaNv DESC;

select * from dbo.TaiKhoan
select * from dbo.NhanVien
select * from dbo.DanhMucSP
select * from dbo.SanPham
select * from dbo.HoaDon
select * from dbo.ChiTietHD
select * from KhachHang
-- Cập nhật tất cả sản phẩm mặc định
UPDATE SanPham
SET Anh = 'SanPham.png';

-- Cập nhật riêng sản phẩm thuộc danh mục "Khác"
-- Giả sử danh mục "Khác" có MaDm = 4
UPDATE SanPham
SET Anh = 'SanPhamKhac.png'
WHERE MaDm = 4;


-- 1️⃣ Xóa cột DiaChi khỏi bảng KhachHang (nếu tồn tại)
IF EXISTS (SELECT * FROM sys.columns 
           WHERE Name = N'DiaChi' AND Object_ID = Object_ID(N'dbo.KhachHang'))
BEGIN
    ALTER TABLE KhachHang DROP COLUMN DiaChi;
END

-- 2️⃣ Thêm cột DiaChiNhan vào bảng HoaDon
IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE Name = N'DiaChiNhan' AND Object_ID = Object_ID(N'dbo.HoaDon'))
BEGIN
    ALTER TABLE HoaDon ADD DiaChiNhan NVARCHAR(200) NULL;
END

-- 1. Tài khoản (đăng nhập)
CREATE TABLE TaiKhoan (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(20) CHECK (VaiTro IN (N'QL', N'NV'))
);
GO
-- 2. Nhân viên
CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15),
    Email NVARCHAR(100),
	SoCCCD varchar(15),
	SoTKNH varchar(20),
	TaiKhoanNH nvarchar(100),
    MaTK INT FOREIGN KEY REFERENCES TaiKhoan(MaTK)
);
GO

-- 3. Danh mục sản phẩm
CREATE TABLE DanhMucSP (
    MaDM INT IDENTITY(1,1) PRIMARY KEY,
    TenDM NVARCHAR(50) NOT NULL UNIQUE,
    MoTa NVARCHAR(200)
);
GO

-- 4. Sản phẩm
CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    Gia DECIMAL(18,2) NOT NULL CHECK (Gia > 0),
    Anh NVARCHAR(255),
    MoTa NVARCHAR(MAX),
    MaDM INT NOT NULL FOREIGN KEY REFERENCES DanhMucSP(MaDM)
);
GO

-- 6. Hóa đơn
CREATE TABLE HoaDon (
    SoHD INT IDENTITY(1,1) PRIMARY KEY,
    MaNV INT FOREIGN KEY REFERENCES NhanVien(MaNV),
    NgayBan DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) DEFAULT 0,
    TrangThai NVARCHAR(50) DEFAULT N'Đang xử lý' CHECK (TrangThai IN (N'Đang xử lý', N'Hoàn tất', N'Đã hủy'))
);
GO
ALTER TABLE HoaDon DROP CONSTRAINT DF__HoaDon__TrangTha__59FA5E80;
ALTER TABLE HoaDon DROP COLUMN TrangThai;


-- 7. Chi tiết hóa đơn
CREATE TABLE ChiTietHD (
    SoHD INT FOREIGN KEY REFERENCES HoaDon(SoHD),
    MaSP INT FOREIGN KEY REFERENCES SanPham(MaSP),
    SoLuong INT CHECK (SoLuong > 0),
    ThanhTien DECIMAL(18, 2) CHECK (ThanhTien >= 0),
    PRIMARY KEY (SoHD, MaSP)
);
GO


ALTER TABLE ChiTietHD DROP CONSTRAINT PK__ChiTietH__6E4EFBD60E2F9F79; -- hoặc tên ràng buộc thật trong DB
ALTER TABLE ChiTietHD
ADD Id INT IDENTITY(1,1) pRIMARY KEY;
GO

-- Thêm cột ID làm khóa chính mới (tự tăng)
ALTER TABLE ChiTietHD ADD Id INT IDENTITY(1,1) PRIMARY KEY;
GO


CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(200)
);
GO
ALTER TABLE HoaDon
ADD MaKH INT NULL FOREIGN KEY REFERENCES KhachHang(MaKH);
GO

go
INSERT INTO TAIKHOAN(TenDangNhap, MatKhau, VaiTro)
values (N'NgocMai', '12345', N'QL'),
		(N'ThuHang', '12345', N'QL'),
		(N'Dung123', '123', N'NV'),
		(N'Khanh35', '123', N'NV'),
		(N'Phuc99', '123', N'NV');

GO
INSERT INTO NhanVien (HoTen, SDT, Email, SoCCCD, SoTKNH, TaiKhoanNH, MaTK)
VALUES (N'Lại Ngọc Mai', '0905123456', 'maingoc@gmail.com', '012345678901', '2395115063', 'Techcombank', (SELECT MaTK FROM TaiKhoan WHERE TenDangNhap = N'NgocMai')),
		(N'Phạm Thị Thu Hằng', '0912345678', 'hangthu@gmail.com', '012328289401', '0389060715', 'MBBank', (SELECT MaTK FROM TaiKhoan WHERE TenDangNhap = N'ThuHang')),
		(N'Trần Thị Dung', '0912345678', 'dungtran@gmail.com', '012328289011', '0389060715', 'MBBank', (SELECT MaTK FROM TaiKhoan WHERE TenDangNhap = N'Dung123')),
		(N'Phạm Gia Khánh', '0988123123', 'khanhpham@gmail.com', '012345601901', '0395819063', 'Vietcombank', (SELECT MaTK FROM TaiKhoan WHERE TenDangNhap = N'Khanh35')),
		(N'Nguyễn Minh Phúc', '0988123123', 'phucnguyen@gmail.com', '012345018901', '0915115063', 'Techcombank',(SELECT MaTK FROM TaiKhoan WHERE TenDangNhap = N'Phuc99'));
go

INSERT INTO DanhMucSP (TenDM) VALUES (N'Cà phê'), (N'Freeze'), (N'Trà'), (N'Khác');
go

INSERT INTO SanPham (TenSP, Gia, MaDM)
VALUES (N'Bạc xỉu đá', 29000, 1),
	   (N'Bạc xỉu Culi', 55000, 1),
	   (N'Latte', 65000, 1),
	   (N'Americano', 45000, 1),
	   (N'Expresso', 45000, 1),
	   (N'Cappuccino', 65000, 1),
	   (N'Phin sữa đá', 29000, 1),
	   (N'Phin đen đá', 29000, 1),
	   (N'Phin sữa nóng', 29000, 1),
	   (N'Phin đen nóng', 29000, 1),
	   (N'Phindi choco', 45000, 1),
	   (N'Phindi hạnh nhân', 45000, 1),
	   (N'Phindi kem sữa', 45000, 1),
	   (N'Cold Brew', 69000, 1),
	   (N'Freeze Socola', 55000, 2),
       (N'Freeze Trà xanh', 55000, 2),
	   (N'Cookies & Cream', 55000, 2),
	   (N'Classic phin Freeze', 55000, 2),
	   (N'Caramel phin Freeze', 55000, 2),
	   (N'Trà thạch vải', 45000, 3),
	   (N'Trà thạch đào', 45000, 3),
	   (N'Trà xanh đậu đỏ', 45000, 3),
	   (N'Trà sen vàng(sen)', 45000, 3),
	   (N'Trà sen vàng(củ năng)', 45000, 3),
	   (N'Bánh Croissant', 29000, 4),
	   (N'Bánh Mouse Cacao', 35000, 4),
	   (N'Bánh Croissant', 29000, 4),
	   (N'Bánh Mouse Cacao', 35000, 4),
	   (N'Bánh Caramel phô mai', 35000, 4),
	   (N'Bánh Mouse Cacao', 35000, 4),
	   (N'Bánh Tiramisu', 35000, 4),
	   (N'Bánh phô mai trà xanh', 35000, 4),
	   (N'Bánh phô mai chanh dây', 29000, 4),
	   (N'Bánh phô mai cà phê', 29000, 4),
	   (N'Bánh chuối', 29000, 4);
go	 
UPDATE SanPham SET MoTa = N'Socola đậm đà, béo ngậy và ngọt vừa' WHERE TenSp = 'Phindi choco';
GO
UPDATE SanPham SET MoTa = N'Hạnh nhân giòn thơm, hòa quyện cùng socola ngọt dịu' WHERE TenSp = 'Phindi hạnh nhân';
GO
UPDATE SanPham SET MoTa = N'Kem sữa mịn màng, tan ngay trong miệng' WHERE TenSp = 'Phindi kem sữa';
GO
UPDATE SanPham SET MoTa = N'Cà phê lạnh ủ kéo dài, hương thơm đậm đà' WHERE TenSp = 'Cold Brew';
GO
UPDATE SanPham SET MoTa = N'Socola mát lạnh, béo ngậy và sảng khoái' WHERE TenSp = 'Freeze Socola';
GO
UPDATE SanPham SET MoTa = N'Vị trà xanh thanh mát, kem lạnh dịu ngọt' WHERE TenSp = 'Freeze Trà xanh';
GO
UPDATE SanPham SET MoTa = N'Vị bánh quy kết hợp kem béo ngậy, ngon từng ngụm' WHERE TenSp = 'Cookies & Cream';
GO
UPDATE SanPham SET MoTa = N'Cà phê phin kết hợp kem đá xay mát lạnh' WHERE TenSp = 'Classic phin Freeze';
GO
UPDATE SanPham SET MoTa = N'Cà phê phin và caramel ngọt dịu, lạnh tan chảy' WHERE TenSp = 'Caramel phin Freeze';
GO
UPDATE SanPham SET MoTa = N'Trà thơm thanh, thạch vải dai mát' WHERE TenSp = 'Trà thạch vải';
GO
UPDATE SanPham SET MoTa = N'Trà thơm, thạch đào ngọt dịu và mát lạnh' WHERE TenSp = 'Trà thạch đào';
GO
UPDATE SanPham SET MoTa = N'Trà xanh thanh mát hòa quyện đậu đỏ ngọt nhẹ' WHERE TenSp = 'Trà xanh đậu đỏ';
GO
UPDATE SanPham SET MoTa = N'Trà sen vàng thanh nhã, hương thơm tự nhiên' WHERE TenSp = 'Trà sen vàng(sen)';
GO
UPDATE SanPham SET MoTa = N'Trà sen vàng kết hợp củ năng giòn mát, dịu nhẹ' WHERE TenSp = 'Trà sen vàng(củ năng)';
GO
UPDATE SanPham SET MoTa = N'Bánh Croissant giòn tan, thơm bơ tự nhiên' WHERE TenSp = 'Bánh Croissant';
GO
UPDATE SanPham SET MoTa = N'Bánh mousse cacao mịn, thơm ngọt vừa' WHERE TenSp = 'Bánh Mouse Cacao';
GO
UPDATE SanPham SET MoTa = N'Bánh Caramel phô mai béo ngậy, tan trong miệng' WHERE TenSp = 'Bánh Caramel phô mai';
GO
UPDATE SanPham SET MoTa = N'Bánh Tiramisu mềm mịn, thơm cà phê nhẹ nhàng' WHERE TenSp = 'Bánh Tiramisu';
GO
UPDATE SanPham SET MoTa = N'Bánh phô mai trà xanh thanh nhẹ, béo vừa' WHERE TenSp = 'Bánh phô mai trà xanh';
GO
UPDATE SanPham SET MoTa = N'Bánh phô mai chanh dây thơm ngọt, tươi mát' WHERE TenSp = 'Bánh phô mai chanh dây';
GO
UPDATE SanPham SET MoTa = N'Bánh phô mai cà phê béo dịu, thơm cà phê nồng nàn' WHERE TenSp = 'Bánh phô mai cà phê';
GO
UPDATE SanPham SET MoTa = N'Bánh chuối mềm ngọt, thơm mùi chuối tự nhiên' WHERE TenSp = 'Bánh chuối';
GO

UPDATE SanPham 
SET MoTa = N'Hạnh nhân giòn thơm, hòa quyện cùng socola ngọt dịu' 
WHERE MaSP = 12;
GO

UPDATE SanPham 
SET MoTa = N'Kem sữa mịn màng, tan ngay trong miệng' 
WHERE MaSP = 13;
GO

UPDATE SanPham 
SET MoTa = N'Trá thơm thanh, thạch vải dai mát' 
WHERE MaSP = 20;
GO

UPDATE SanPham 
SET MoTa = N'Trá thơm, thạch đào ngọt dịu và mát lạnh' 
WHERE MaSP = 21;
GO

UPDATE SanPham 
SET MoTa = N'Trá xanh thanh mát hòa quyện đậu đỏ ngọt nhẹ' 
WHERE MaSP = 22;
GO

UPDATE SanPham 
SET MoTa = N'Trá sen vàng kết hợp củ năng giòn mát, dịu nhẹ' 
WHERE MaSP = 24;
GO

UPDATE SanPham 
SET MoTa = N'Bánh chuối mềm ngọt, thơm mùi chuối tự nhiên' 
WHERE MaSP = 35;
GO




UPDATE DanhMucSP SET MoTa = N'Cà phê nguyên chất, hương thơm đậm đà và vị tinh tế' WHERE TenDM = 'Cà phê';
GO
UPDATE DanhMucSP SET MoTa = N'Đồ uống lạnh mát, đa dạng vị từ socola, trà xanh đến caramel' WHERE TenDM = 'Freeze';
GO
UPDATE DanhMucSP SET MoTa = N'Trá thơm mát, hòa quyện các loại thảo mộc và trái cây tự nhiên' WHERE TenDM = 'Trà';
GO
UPDATE DanhMucSP SET MoTa = N'Sản phẩm khác đa dạng: bánh ngọt, kem, đồ uống đặc biệt' WHERE TenDM = 'Khác';
GO

