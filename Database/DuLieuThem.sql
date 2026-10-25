/* ============================================================================
   DuLieuThem.sql - Thêm 3 thương hiệu (Hamilton, Longines, Bulova) và 18 đồng hồ nữa
   Chạy SAU DuLieuMau.sql. Chạy lại nhiều lần không bị trùng. Giá và thông số chỉ mang tính minh họa.
   Ảnh: wwwroot/images/products/{slug}.svg (+ -1, -2). Muốn dùng ảnh thật: UPDATE DongHo SET AnhBia = N'https://...'
   ============================================================================ */
USE QuanLyShopDongHo;
GO

INSERT INTO ThuongHieu (TenTH, MoTa)
SELECT v.TenTH, v.MoTa
FROM (VALUES
 (N'Hamilton', N'Thương hiệu Thụy Sĩ gốc Mỹ, nổi tiếng với dòng Khaki Field phong cách quân đội'),
 (N'Longines', N'Thương hiệu Thụy Sĩ lâu đời (thành lập 1832), biểu tượng là chiếc đồng hồ cánh cung và đôi cánh'),
 (N'Bulova', N'Thương hiệu Mỹ thành lập năm 1875, đồng hồ cổ điển giá dễ tiếp cận')
) v(TenTH, MoTa)
WHERE NOT EXISTS (SELECT 1 FROM ThuongHieu t WHERE t.TenTH = v.TenTH);
GO

INSERT INTO DongHo (TenDH, MaTH, MaLM, GiaBan, GiaKhuyenMai, SoLuongTon, AnhBia,
                    ChatLieuDay, Kinh, GioiTinh, DuongKinh, ChongNuoc, BaoHanh, MoTa)
SELECT v.TenDH, th.MaTH, lm.MaLM, v.GiaBan, v.GiaKM, v.Ton, v.Anh,
       v.ChatLieu, v.Kinh, v.GT, v.DK, v.CN, v.BH, v.MoTa
FROM (VALUES
 (N'Hamilton Khaki Field Mechanical 38mm', N'Hamilton', N'Automatic', 19500000, 18500000, 7, N'hamilton-khaki-field.svg',
  N'Dây vải', N'Kính Sapphire', N'Nam', 38, 5, 24,
  N'Phong cách đồng hồ quân đội Mỹ, mặt số đen số Ả Rập rõ ràng, dây vải NATO xanh rêu. Máy cơ lên cót tay, trữ cót khoảng 80 giờ.'),
 (N'Hamilton Khaki Field Quartz 38mm', N'Hamilton', N'Quartz', 9900000, NULL, 9, N'hamilton-khaki-quartz.svg',
  N'Dây da', N'Kính Sapphire', N'Nam', 38, 10, 24,
  N'Phiên bản quartz của dòng Khaki Field: mặt kem cổ điển, kính Sapphire, bền và chính xác, không cần lên cót.'),
 (N'Longines Conquest Classic 41mm', N'Longines', N'Automatic', 38900000, 36900000, 4, N'longines-conquest-classic.svg',
  N'Dây da', N'Kính Sapphire', N'Nam', 41, 3, 24,
  N'Dress watch Thụy Sĩ mặt xanh navy, kim dạ quang, đáy kính trong nhìn thấy bộ máy tự lên cót.'),
 (N'Longines DolceVita (nữ)', N'Longines', N'Quartz', 29500000, NULL, 3, N'longines-dolcevita.svg',
  N'Dây da', N'Kính Sapphire', N'Nữ', 23, 3, 24,
  N'Đồng hồ nữ dáng chữ nhật thanh lịch, vỏ vàng hồng, mặt ngọc trai. Phù hợp làm quà tặng.'),
 (N'Bulova Classic Automatic', N'Bulova', N'Automatic', 9800000, 8900000, 8, N'bulova-classic-automatic.svg',
  N'Dây da', N'Kính khoáng', N'Nam', 41, 3, 24,
  N'Mặt số kem vỏ vàng, máy cơ tự lên cót, kiểu dáng cổ điển giá dễ tiếp cận.'),
 (N'Bulova Marine Star Chronograph', N'Bulova', N'Quartz', 8500000, 7700000, 10, N'bulova-marine-star.svg',
  N'Dây cao su', N'Kính khoáng', N'Nam', 43, 10, 24,
  N'Chronograph thể thao mặt xanh đậm, chống nước 100m, 3 kim phụ bấm giờ.'),
 (N'Bulova Crystal Collection (nữ)', N'Bulova', N'Quartz', 7900000, 6900000, 12, N'bulova-crystal-nu.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 32, 3, 24,
  N'Đồng hồ nữ mạ vàng, viền đính đá nhỏ quanh mặt số, dây kim loại mềm, sáng và nổi bật.'),
 (N'Casio G-Shock GM-2100-1A', N'Casio', N'Quartz', 5490000, 4990000, 16, N'casio-gm2100.svg',
  N'Dây cao su', N'Kính khoáng', N'Nam', 44.4, 20, 12,
  N'Bản vỏ thép không gỉ viền kim loại của GA-2100, mỏng nhẹ, chống sốc, chống nước 200m.'),
 (N'Casio Vintage A700WMG-9A', N'Casio', N'Quartz', 2490000, NULL, 20, N'casio-a700wmg.svg',
  N'Dây kim loại', N'Kính khoáng', N'Unisex', 36.8, 3, 12,
  N'Mẫu retro màn hình điện tử màu vàng, đèn nền, báo thức, bấm giờ. Nhỏ gọn, dễ phối đồ.'),
 (N'Casio MTP-1302D-7A1', N'Casio', N'Quartz', 1590000, 1390000, 26, N'casio-mtp1302.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nam', 38.5, 5, 12,
  N'Đồng hồ công sở mặt trắng 3 kim có lịch ngày, giá dễ tiếp cận, pin khoảng 3 năm.'),
 (N'Seiko 5 Sports Field SRPG', N'Seiko', N'Automatic', 8900000, 7900000, 9, N'seiko5-field.svg',
  N'Dây vải', N'Kính Hardlex', N'Nam', 39.4, 10, 12,
  N'Seiko 5 Sports kiểu field watch xanh quân đội, máy cơ 4R36 tự lên cót, lịch ngày thứ.'),
 (N'Citizen Tsuyosa Automatic', N'Citizen', N'Automatic', 10900000, 9900000, 7, N'citizen-tsuyosa.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nam', 40, 5, 24,
  N'Mặt số màu ngọc lam, máy cơ Calibre 8210, dây kim loại liền vỏ, phong cách trẻ trung.'),
 (N'Citizen Eco-Drive Chandler', N'Citizen', N'Eco-Drive', 6200000, 5600000, 13, N'citizen-chandler.svg',
  N'Dây da', N'Kính khoáng', N'Nam', 42, 10, 24,
  N'Phong cách quân đội Eco-Drive: không cần thay pin, dây da nâu, chống nước 100m.'),
 (N'Orient Kamasu', N'Orient', N'Automatic', 6790000, NULL, 11, N'orient-kamasu.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nam', 41.8, 20, 12,
  N'Đồng hồ lặn mặt xanh lục, vành xoay một chiều, chống nước 200m, máy cơ tự lên cót.'),
 (N'Tissot Gentleman Powermatic 80', N'Tissot', N'Automatic', 21900000, 20900000, 5, N'tissot-gentleman.svg',
  N'Dây kim loại', N'Kính Sapphire', N'Nam', 40, 10, 24,
  N'Mặt số xám xanh, máy Powermatic 80 trữ cót 80 giờ, kính Sapphire, chống nước 100m.'),
 (N'Fossil Neutra Chronograph', N'Fossil', N'Quartz', 3290000, 2790000, 19, N'fossil-neutra.svg',
  N'Dây da', N'Kính khoáng', N'Nam', 44, 5, 24,
  N'Chronograph vỏ vàng hồng dây da nâu, phong cách thời trang dễ phối đồ công sở.'),
 (N'Fossil Carlie Mini (nữ)', N'Fossil', N'Quartz', 2590000, 2190000, 21, N'fossil-carlie.svg',
  N'Dây kim loại', N'Kính khoáng', N'Nữ', 28, 3, 24,
  N'Đồng hồ nữ nhỏ gọn 28mm dây lưới vàng hồng, hợp cổ tay nhỏ.'),
 (N'Daniel Wellington Iconic Link 36mm', N'Daniel Wellington', N'Quartz', 4590000, 3890000, 15, N'dw-iconic-link.svg',
  N'Dây kim loại', N'Kính khoáng', N'Unisex', 36, 3, 24,
  N'Dây kim loại dạng mắt xích, mặt trắng tối giản, kiểu dáng unisex.')
) v(TenDH, TenTH, TenLM, GiaBan, GiaKM, Ton, Anh, ChatLieu, Kinh, GT, DK, CN, BH, MoTa)
JOIN ThuongHieu th ON th.TenTH = v.TenTH
JOIN LoaiMay    lm ON lm.TenLM = v.TenLM
WHERE NOT EXISTS (SELECT 1 FROM DongHo d WHERE d.TenDH = v.TenDH);
GO

-- Ảnh phụ: -1 cận cảnh mặt số, -2 mặt sau (chỉ thêm cho mẫu chưa có)
INSERT INTO HinhAnh (MaDH, DuongDan, ThuTu)
SELECT d.MaDH, REPLACE(d.AnhBia, N'.svg', N'-' + CAST(n.ThuTu AS NVARCHAR(2)) + N'.svg'), n.ThuTu
FROM DongHo d
CROSS JOIN (VALUES (1), (2)) n(ThuTu)
WHERE d.AnhBia LIKE N'%.svg'
  AND NOT EXISTS (SELECT 1 FROM HinhAnh h WHERE h.MaDH = d.MaDH AND h.ThuTu = n.ThuTu);
GO

SELECT COUNT(*) AS TongDongHo FROM DongHo;
GO
