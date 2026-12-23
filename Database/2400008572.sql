USE [master];
GO
SET NOCOUNT ON;
IF DB_ID(N'2400008572') IS NOT NULL
    THROW 50001, N'Đã có database 2400008572. Dừng để bảo toàn dữ liệu.', 1;
EXEC(N'CREATE DATABASE [2400008572]');
EXEC [2400008572].sys.sp_executesql N'
SET XACT_ABORT ON;
BEGIN TRANSACTION;
CREATE TABLE dbo.Tastes(Id int PRIMARY KEY,Name nvarchar(40) NOT NULL UNIQUE);
CREATE TABLE dbo.Drinks(
    Id int PRIMARY KEY, TasteId int NOT NULL REFERENCES dbo.Tastes(Id),
    Name nvarchar(100) NOT NULL UNIQUE, Description nvarchar(600) NOT NULL,
    Price int NOT NULL CHECK(Price>0),Photo varchar(80) NOT NULL UNIQUE,Active bit NOT NULL DEFAULT 1
);
CREATE TABLE dbo.Customers(
    Id int IDENTITY PRIMARY KEY, FullName nvarchar(80) NOT NULL,
    Email nvarchar(254) NOT NULL UNIQUE, PasswordHash varchar(200) NOT NULL
);
CREATE TABLE dbo.Favorites(
    Id int IDENTITY PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(Id),
    DrinkId int NOT NULL REFERENCES dbo.Drinks(Id),
    UNIQUE(CustomerId,DrinkId)
);
CREATE TABLE dbo.Orders(
    Id int IDENTITY PRIMARY KEY, CustomerId int NOT NULL REFERENCES dbo.Customers(Id),
    CreatedUtc datetime2 NOT NULL, RequestId uniqueidentifier NOT NULL,
    Total int NOT NULL CHECK(Total>0), UNIQUE(CustomerId, RequestId)
);
CREATE TABLE dbo.OrderLines(
    Id int IDENTITY PRIMARY KEY, OrderId int NOT NULL REFERENCES dbo.Orders(Id),
    DrinkId int NOT NULL REFERENCES dbo.Drinks(Id), DrinkName nvarchar(300) NOT NULL,
    Quantity int NOT NULL CHECK(Quantity BETWEEN 1 AND 99),
    UnitPrice int NOT NULL CHECK(UnitPrice>0), Cup nvarchar(160) NOT NULL
);
INSERT dbo.Tastes VALUES (1,N''Trà đậm''),(2,N''Hương rang''),(3,N''Mật & kem'');
INSERT dbo.Drinks(Id,TasteId,Name,Description,Price,Photo) VALUES
(1,1,N''Trà sữa ô long'',N''Ô long thơm hoa, vị chát nhẹ tan dần trong sữa. Trân châu đen làm ngụm cuối thêm dai.'',36000,''tra-1.jpg''),
(2,1,N''Trà sữa hồng trà'',N''Hồng trà lên màu hổ phách, thơm đậm ngay từ ngụm đầu. Sữa đặc để lại chút ngọt ở cuối lưỡi.'',35000,''tra-2.jpg''),
(3,1,N''Trà sữa bá tước'',N''Hương cam bergamot thoảng trên nền trà đen và sữa tươi. Vị thanh, hợp với người thích trà thơm.'',39000,''tra-3.jpg''),
(4,1,N''Trà sữa Assam'',N''Trà Assam vị mạnh, gợi mùi mạch nha. Thêm sữa để vị trà dịu đi mà vẫn rõ nét.'',34000,''tra-4.jpg''),
(5,1,N''Trà sữa Phổ Nhĩ'',N''Phổ Nhĩ có hương gỗ và vị trầm. Sữa béo làm mềm hậu chát của lá trà.'',42000,''tra-5.jpg''),
(6,1,N''Trà sữa thiết quan âm'',N''Thiết quan âm thơm hoa lan, pha sữa tươi để giữ hậu trà trong và nhẹ.'',41000,''tra-6.jpg''),
(7,2,N''Trà sữa ô long rang'',N''Ô long rang có mùi hạt nướng, vị đậm hơn ô long thường. Lớp sữa mịn kéo dài hậu ngọt.'',38000,''tra-7.jpg''),
(8,2,N''Trà sữa gạo rang'',N''Gạo rang thơm như cốm, hòa với trà và sữa thành một ly dịu nhẹ.'',36000,''tra-8.jpg''),
(9,2,N''Trà sữa mè đen'',N''Mè đen xay mịn đem lại sắc xám và vị bùi trên nền trà sữa.'',39000,''tra-9.jpg''),
(10,2,N''Trà sữa hạt dẻ'',N''Hạt dẻ ngọt bùi quyện trong trà sữa, thơm nhẹ và sánh hơn dòng trà đậm.'',41000,''tra-10.jpg''),
(11,2,N''Trà sữa hạnh nhân rang'',N''Hạnh nhân rang thơm ấm, điểm thêm vị hạt cho nền trà pha sữa tươi.'',42000,''tra-11.jpg''),
(12,2,N''Trà sữa caramel cháy'',N''Đường thắng đến màu cánh gián cho chút đắng nhẹ, cân bằng với vị béo của sữa.'',40000,''tra-12.jpg''),
(13,3,N''Trà sữa mật ong'',N''Mật ong làm dịu vị chát của trà, để lại chút hương hoa sau lớp sữa.'',37000,''tra-13.jpg''),
(14,3,N''Trà sữa kem trứng'',N''Lớp kem trứng mịn màng phủ trên trà sữa đậm. Nhấp qua lớp kem trước khi khuấy đều.'',41000,''tra-14.jpg''),
(15,3,N''Trà sữa kem muối'',N''Kem mặn nhẹ trên nền trà sữa. Vị muối làm nổi bật hậu ngọt của trà.'',40000,''tra-15.jpg''),
(16,3,N''Hồng trà mật ong'',N''Hồng trà pha mật ong, thanh và thơm nhẹ. Món trà trong không sữa.'',33000,''tra-16.jpg''),
(17,3,N''Ô long rang'',N''Ô long rang nguyên vị, thơm hạt và có hậu ngọt kéo dài. Không thêm sữa.'',36000,''tra-17.jpg''),
(18,3,N''Trà đen'',N''Trà đen ủ đậm, màu nâu đỏ, hơi chát ở đầu lưỡi. Dành cho người thích trà không sữa.'',30000,''tra-18.jpg'');
COMMIT;
SELECT DB_NAME() AS DatabaseName, COUNT(*) AS Drinks, COUNT(DISTINCT TasteId) AS GroupsCount FROM dbo.Drinks;
';
