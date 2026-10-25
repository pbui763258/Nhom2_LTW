/* ============================================================================
   DuLieuMau.sql  -  Bổ sung dữ liệu cho QuanLyShopDongHo
   - Thêm 3 thương hiệu (Tissot, Fossil, Daniel Wellington) và 19 đồng hồ mới (tổng 26 mẫu)
   - Gắn ảnh .svg cho cả 7 mẫu cũ và 19 mẫu mới, thêm 2 ảnh phụ cho mỗi mẫu (cận cảnh, mặt sau)
   - Viết lại mô tả của 7 mẫu cũ (đang là "Dữ liệu mẫu")
   - Chạy được nhiều lần (không bị trùng): chạy SAU script QuanLyShopDongHo.sql của nhóm.
   - Không đổi cấu trúc bảng. Giá và thông số chỉ mang tính minh họa cho đồ án.
   ============================================================================ */
USE QuanLyShopDongHo;
GO

-- 1. Thương hiệu mới
INSERT INTO ThuongHieu (TenTH, MoTa)
SELECT v.TenTH, v.MoTa
FROM (VALUES
 (N'Tissot',            N'Thương hiệu Thụy Sĩ thuộc Swatch Group, nổi tiếng với dòng máy cơ Powermatic 80'),
 (N'Fossil',            N'Thương hiệu thời trang của Mỹ, đồng hồ quartz kiểu dáng hiện đại, giá dễ tiếp cận'),
 (N'Daniel Wellington', N'Thương hiệu Thụy Điển theo phong cách tối giản, dây thay nhanh không cần dụng cụ')
) v(TenTH, MoTa)
WHERE NOT EXISTS (SELECT 1 FROM ThuongHieu t WHERE t.TenTH = v.TenTH);
GO

-- 2. Đồng hồ mới (tra MaTH, MaLM theo tên nên không phụ thuộc số thứ tự ID)
INSERT INTO DongHo (TenDH, MaTH, MaLM, GiaBan, GiaKhuyenMai, SoLuongTon, AnhBia,
                    ChatLieuDay, Kinh, GioiTinh, DuongKinh, ChongNuoc, BaoHanh, MoTa)
SELECT v.TenDH, th.MaTH, lm.MaLM, v.GiaBan, v.GiaKM, v.Ton, v.Anh,
       v.ChatLieu, v.Kinh, v.GT, v.DK, v.CN, v.BH, v.MoTa
FROM (VALUES
 (N'Casio A168WA', N'Casio', N'Quartz', 1350000, 1190000, 35, N'casio-a168wa.svg',
  N'Dây kim loại', N'Kính khoáng', N'Unisex', 36.8, 3, 12,
  N'Mẫu đồng hồ điện tử phong cách retro, màn hình LCD có đèn nền, báo thức và bấm giờ. Nhẹ, bền, dễ phối đồ.'),
 (N'Casio G-Shock DW-5600E-1V', N'Casio', N'Quartz', 2650000, NULL, 28, N'casio-dw5600.svg',
  N'Dây cao su', N'Kính khoáng', N'Nam', 42.8, 20, 12,
  N'Thiết kế vuông kinh điển của dòng G-Shock, chống sốc, chống nước 200m, đèn nền LED và bấm giờ thể thao.'),
 (N'Casio G-Shock GA-B2100-1A1', N'Casio', N'Quartz', 4890000, 4390000, 14, N'casio-gab2100.svg',
  N'Dây cao su', N'Kính khoáng', N'Nam', 45.4, 20, 12,
  N'Phiên bản vỏ Carbon Core Guard mỏng nhẹ, dùng pin năng lượng mặt trời, kết nối Bluetooth với điện thoại.'),
 (N'Casio LTP-1183', N'Casio', N'Quartz', 1090000, NULL, 30, N'casio-ltp1183.svg',
  N'Dây da', N'Kính khoáng', N'Nữ', 33.0, 3, 12,
  N'Đồng hồ nữ mặt tròn nhỏ gọn, dây da mềm, phù hợp đi làm và đi học. Pin dùng khoảng 3 năm.'),
 (N'Casio Edifice EFB-710D', N'Casio', N'Quartz', 5290000, 4790000, 9, N'casio-edifice.svg',
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 44.0, 10, 12,
  N'Dòng Edifice lấy cảm hứng từ xe đua, mặt số 3 kim phụ bấm giờ chronograph, kính Sapphire chống trầy.'),
 (N'Orient Mako II', N'Orient', N'Automatic', 6290000, 5690000, 12, N'orient-mako2.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nam', 41.5, 20, 12,
  N'Đồng hồ lặn máy cơ tự lên cót, vành bezel xoay một chiều, chống nước 200m, dạ quang rõ ở nơi thiếu sáng.'),
 (N'Orient Sun & Moon', N'Orient', N'Automatic', 7490000, NULL, 8, N'orient-sunmoon.svg',
  N'Dây da', N'Kính khoáng', N'Nam', 42.5, 5, 12,
  N'Mặt số hiển thị ngày đêm đặc trưng, máy cơ tự lên cót, trữ cót khoảng 40 giờ. Phong cách cổ điển lịch lãm.'),
 (N'Seiko Presage Cocktail Time SRPB43', N'Seiko', N'Automatic', 12900000, 11900000, 6, N'seiko-presage-cocktail.svg',
  N'Dây da', N'Kính Hardlex', N'Nam', 40.5, 5, 12,
  N'Mặt số xanh sunray lấy cảm hứng từ ly cocktail, máy cơ 4R35 tự lên cót, thiết kế dress watch thanh lịch.'),
 (N'Seiko Prospex Turtle SRPE93', N'Seiko', N'Automatic', 12500000, NULL, 5, N'seiko-prospex-turtle.svg',
  N'Dây cao su', N'Kính Hardlex', N'Nam', 45.0, 20, 12,
  N'Đồng hồ lặn dáng vỏ rùa nổi tiếng, chống nước 200m, vành xoay một chiều, dây cao su mềm ôm tay.'),
 (N'Citizen Promaster Diver BN0150', N'Citizen', N'Eco-Drive', 8290000, 7490000, 10, N'citizen-promaster-diver.svg',
  N'Dây cao su', N'Kính khoáng', N'Nam', 44.0, 20, 24,
  N'Đồng hồ lặn dùng năng lượng ánh sáng Eco-Drive, không cần thay pin, chống nước 200m, bezel xoay một chiều.'),
 (N'Citizen Eco-Drive Elegant (nữ)', N'Citizen', N'Eco-Drive', 5990000, 5390000, 13, N'citizen-eco-nu.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 29.0, 5, 24,
  N'Đồng hồ nữ vỏ vàng hồng, mặt số champagne, dùng năng lượng ánh sáng nên không phải thay pin.'),
 (N'Tissot PRX Powermatic 80', N'Tissot', N'Automatic', 17900000, NULL, 6, N'tissot-prx.svg',
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 40.0, 10, 24,
  N'Thiết kế thập niên 70 với dây kim loại liền vỏ, máy Powermatic 80 trữ cót 80 giờ, kính Sapphire.'),
 (N'Tissot Everytime 40mm', N'Tissot', N'Quartz', 6590000, 5990000, 11, N'tissot-everytime.svg',
  N'Dây da', N'Kính Sapphire', N'Nam', 40.0, 3, 24,
  N'Đồng hồ quartz Thụy Sĩ mặt trắng tối giản, có lịch ngày, dây da đen, dùng được hằng ngày từ đi làm đến dự tiệc.'),
 (N'Tissot Le Locle Powermatic 80', N'Tissot', N'Automatic', 18900000, 17900000, 4, N'tissot-lelocle.svg',
  N'Dây da', N'Kính Sapphire', N'Nam', 39.3, 3, 24,
  N'Dòng dress watch cổ điển lấy tên từ thành phố Le Locle, mặt số vân guilloché, máy cơ trữ cót 80 giờ.'),
 (N'Fossil Grant Chronograph', N'Fossil', N'Quartz', 3990000, 2990000, 20, N'fossil-grant.svg',
  N'Dây da', N'Kính khoáng', N'Nam', 44.0, 5, 24,
  N'Đồng hồ chronograph phong cách thời trang, mặt số 3 kim phụ, dây da nâu, hợp trang phục smart casual.'),
 (N'Fossil Jacqueline (nữ)', N'Fossil', N'Quartz', 2890000, 2390000, 22, N'fossil-jacqueline.svg',
  N'Dây da', N'Kính khoáng', N'Nữ', 36.0, 3, 24,
  N'Đồng hồ nữ vỏ vàng hồng, dây da sáng màu, mặt số trắng nhẹ nhàng, phù hợp phong cách thanh lịch.'),
 (N'Daniel Wellington Classic 40mm', N'Daniel Wellington', N'Quartz', 3990000, 3290000, 25, N'dw-classic-40.svg',
  N'Dây da', N'Kính khoáng', N'Unisex', 40.0, 3, 24,
  N'Mặt số trắng tối giản, vỏ vàng hồng, dây da đen thay nhanh không cần dụng cụ. Kiểu dáng unisex.'),
 (N'Daniel Wellington Classic Petite 32mm', N'Daniel Wellington', N'Quartz', 3690000, NULL, 18, N'dw-petite-32.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 32.0, 3, 24,
  N'Phiên bản nhỏ 32mm dây lưới kim loại màu vàng hồng, mỏng nhẹ, phù hợp cổ tay nhỏ.'),
 (N'Rolex Oyster Perpetual 41', N'Rolex', N'Automatic', 169000000, NULL, 1, N'rolex-op41.svg',
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 41.0, 10, 60,
  N'Mẫu Oyster Perpetual không lịch, vỏ thép Oystersteel, mặt số xanh, máy cơ tự lên cót chuẩn chronometer, bảo hành 5 năm.')
) v(TenDH, TenTH, TenLM, GiaBan, GiaKM, Ton, Anh, ChatLieu, Kinh, GT, DK, CN, BH, MoTa)
JOIN ThuongHieu th ON th.TenTH = v.TenTH
JOIN LoaiMay    lm ON lm.TenLM = v.TenLM
WHERE NOT EXISTS (SELECT 1 FROM DongHo d WHERE d.TenDH = v.TenDH);
GO

-- 3. Ảnh bìa của 7 mẫu cũ: đổi .jpg -> .svg (chỉ đúng 7 tên trong script gốc)
UPDATE DongHo SET AnhBia = REPLACE(AnhBia, N'.jpg', N'.svg')
WHERE AnhBia IN (N'casio-ga2100.jpg', N'casio-mtp1374.jpg', N'orient-bambino.jpg', N'seiko5-sports.jpg',
                 N'citizen-ecodrive.jpg', N'rolex-submariner.jpg', N'casio-babyg.jpg');
GO

-- 4. Mô tả cho 7 mẫu cũ (chỉ sửa dòng còn là "Dữ liệu mẫu")
UPDATE d SET d.MoTa = v.MoTa
FROM DongHo d
JOIN (VALUES
 (N'Casio G-Shock GA-2100', N'Thiết kế bát giác mỏng nhẹ được gọi là "CasiOak", vỏ nhựa chống sốc, mặt số analog kết hợp màn hình điện tử, chống nước 200m.'),
 (N'Casio MTP-1374D', N'Đồng hồ nam dây kim loại mặt trắng, có lịch ngày, kiểu dáng công sở gọn gàng, pin dùng khoảng 3 năm.'),
 (N'Orient Bambino Automatic', N'Dress watch mặt kính vòm, máy cơ tự lên cót, dây da nâu cổ điển. Lựa chọn quen thuộc cho người mới chơi đồng hồ cơ.'),
 (N'Seiko 5 Sports Automatic', N'Dòng Seiko 5 Sports bền bỉ, máy cơ tự lên cót có lịch ngày, dây kim loại, phù hợp dùng hằng ngày.'),
 (N'Citizen Eco-Drive Titanium', N'Vỏ và dây titanium nhẹ, chống dị ứng, dùng năng lượng ánh sáng Eco-Drive nên không cần thay pin.'),
 (N'Rolex Submariner Date', N'Đồng hồ lặn biểu tượng của Rolex, vỏ thép Oystersteel, bezel xoay một chiều, chống nước 300m, kính Sapphire.'),
 (N'Casio Baby-G BGA-290', N'Phiên bản G-Shock dành cho nữ, màu hồng nổi bật, chống sốc, chống nước 100m, có đèn nền và bấm giờ.')
) v(TenDH, MoTa) ON v.TenDH = d.TenDH
WHERE d.MoTa = N'Dữ liệu mẫu';
GO

-- 5. Ảnh phụ: mỗi mẫu có 2 ảnh (slug-1.svg cận cảnh mặt số, slug-2.svg mặt sau)
DELETE FROM HinhAnh WHERE DuongDan IN (N'casio-ga2100-1.jpg', N'casio-ga2100-2.jpg', N'orient-bambino-1.jpg');
GO
INSERT INTO HinhAnh (MaDH, DuongDan, ThuTu)
SELECT d.MaDH, REPLACE(d.AnhBia, N'.svg', N'-' + CAST(n.ThuTu AS NVARCHAR(2)) + N'.svg'), n.ThuTu
FROM DongHo d
CROSS JOIN (VALUES (1), (2)) n(ThuTu)
WHERE d.AnhBia LIKE N'%.svg'
  AND NOT EXISTS (SELECT 1 FROM HinhAnh h WHERE h.MaDH = d.MaDH AND h.ThuTu = n.ThuTu);
GO

-- Kiểm tra nhanh
SELECT th.TenTH, COUNT(*) AS SoMau FROM DongHo d JOIN ThuongHieu th ON th.MaTH = d.MaTH GROUP BY th.TenTH ORDER BY SoMau DESC;
SELECT COUNT(*) AS TongDongHo FROM DongHo;
GO
