# Tự đánh giá và đánh giá chéo - Nhóm 2

Thang điểm: 1 (rất ít đóng góp) – 5 (đóng góp chính, đáng tin cậy).

## 1. Tự đánh giá

| Thành viên | Module đã làm | Mức đóng góp (%) | Điểm tự chấm (1–5) | Phần làm chưa tốt / bài học |
|------------|---------------|------------------|--------------------|-----------------------------|
| Nguyễn Thành Đức (`2001240089`) | Dựng lại khung project chuẩn (PR #2), CSDL Somee, `AccountController` (Cookie Auth, PBKDF2), review PR và cấu hình CI/CD GitHub Actions | 27% | 4.8 / 5 | Còn sót lỗi chưa xóa `TempData["Msg"]` trong hàm `Login` của `AccountController` làm lặp thông báo sau khi đăng ký; học được cách cấu hình CI/CD tự động deploy lên host. |
| Lương Tuấn Anh (`2001240011`) | Toàn bộ Task 4 (PR #5 & PR #6): Giỏ hàng AJAX, Thanh toán Transaction, Đơn hàng, Yêu thích, Tư vấn, CRUD Admin, Hoàn hàng & Phân loại khách hàng | 27% | 4.7 / 5 | Phần giao diện CRUD Thương hiệu và Loại máy vẫn dùng form scaffold mặc định chưa trau chuốt nhiều; học được cách dùng transaction và `ExecuteUpdateAsync` để chống âm tồn kho. |
| Võ Trí Thức (`2001240486`) | Giao diện Client (`_LayoutUser`, `_LayoutAuth`, `site.css`), trang `/Shop`, 2 `ViewComponent`, `IMemoryCache` (PR #4), kiểm thử & tổng hợp tài liệu | 23% | 4.5 / 5 | Lúc làm giao diện chưa pull code mới thường xuyên nên bị conflict ở `_LayoutUser.cshtml`; nắm vững cách tách `ViewComponent` và `PartialView` không dính truy vấn DB. |
| Nguyễn Đăng Khoa (`2001240205`) | Phân hệ `Areas/Admin`, `_LayoutAdmin`, phân quyền 2 Role, `ThongKeRepository` + biểu đồ `Chart.js` (PR #3) và kiểm thử chéo | 23% | 4.5 / 5 | Giai đoạn sau chủ yếu tập trung vào phần thống kê và test chéo; rút kinh nghiệm cách viết truy vấn `GroupBy` trên EF Core sao cho gọn và không bị N+1 query. |

## 2. Đánh giá chéo

### Bảng 1 – Người đánh giá: Nguyễn Thành Đức
| Người được đánh giá | Điểm (1–5) | Nhận xét cụ thể (việc đã làm, thái độ, hỗ trợ nhóm) | Cần cải thiện |
|---------------------|------------|------------------------------------------------------|---------------|
| Lương Tuấn Anh | 4.6 | Khối lượng code rất nhiều và chắc tay (PR #5 và PR #6), từ luồng giỏ hàng AJAX, đặt hàng transaction cho tới các trang quản trị Admin, hoàn hàng đều chạy ổn định. | Nên làm đẹp thêm giao diện các trang Thương hiệu, Loại máy cho đồng bộ với trang Đồng hồ. |
| Võ Trí Thức | 4.5 | Xây dựng bộ giao diện Client nhìn sạch sẽ, responsive tốt trên điện thoại; xử lý phần `IMemoryCache` cho menu và chịu khó test kỹ để bắt ra lỗi `TempData`. | Cần chú ý kiểm tra kỹ xung đột file layout khi nhiều người cùng sửa. |
| Nguyễn Đăng Khoa | 4.5 | Dựng khung `Areas/Admin`, phân quyền 2 role và làm phần thống kê 4 biểu đồ `Chart.js` rất trực quan, số liệu khớp với đơn hàng dưới DB. | Nên tham gia thêm vào phần viết tài liệu kiến trúc ở chặng cuối. |

### Bảng 2 – Người đánh giá: Lương Tuấn Anh
| Người được đánh giá | Điểm (1–5) | Nhận xét cụ thể (việc đã làm, thái độ, hỗ trợ nhóm) | Cần cải thiện |
|---------------------|------------|------------------------------------------------------|---------------|
| Nguyễn Thành Đức | 4.8 | Nhóm trưởng có trách nhiệm, dựng lại khung project chuẩn và làm sẵn phần đăng nhập/phân quyền từ đầu giúp cả nhóm dễ code tiếp; fix lỗi FTP và deploy tự động lên Somee rất nhanh. | Cần kiểm tra kỹ các thông báo `TempData` khi chuyển hướng giữa Register và Login. |
| Võ Trí Thức | 4.5 | Giao diện trang chủ và trang cửa hàng làm chỉn chu, các thẻ đồng hồ hiển thị rõ thông số; hỗ trợ tổng hợp tài liệu và ảnh test cho cả nhóm. | Nên bổ sung thêm phần xem nhiều ảnh phụ ở trang chi tiết nếu có thời gian. |
| Nguyễn Đăng Khoa | 4.5 | Phần phân quyền chặn khách vào `/Admin` hoạt động chặt chẽ, trang tổng quan Admin nhiều biểu đồ dễ nhìn, test chéo kỹ các chức năng CRUD. | Cần trao đổi sớm hơn lúc chia nhỏ các model thống kê. |

### Bảng 3 – Người đánh giá: Võ Trí Thức
| Người được đánh giá | Điểm (1–5) | Nhận xét cụ thể (việc đã làm, thái độ, hỗ trợ nhóm) | Cần cải thiện |
|---------------------|------------|------------------------------------------------------|---------------|
| Nguyễn Thành Đức | 4.8 | Dựng nền tảng CSDL và cấu trúc thư mục rõ ràng, review từng Pull Request kỹ trước khi gộp vào `main`, hỗ trợ xử lý các lỗi trên hosting kịp thời. | Đôi lúc cấu hình lại server hơi gấp nên cả nhóm phải cập nhật theo. |
| Lương Tuấn Anh | 4.7 | Gánh nhiều nghiệp vụ khó nhất của đồ án (giỏ hàng, mã giảm giá, trừ tồn kho, duyệt đơn, hoàn hàng), code có kiểm tra điều kiện chặt chẽ. | Một vài trang danh mục phụ bên Admin giao diện còn đơn giản. |
| Nguyễn Đăng Khoa | 4.5 | Hoàn thành đúng hạn phần Admin Area và biểu đồ doanh thu ngay từ chặng đầu, phối hợp test chéo các luồng thanh toán và hoàn hàng nhiệt tình. | Nên comment giải thích rõ hơn ở các câu truy vấn tổng hợp trong `ThongKeRepository`. |

### Bảng 4 – Người đánh giá: Nguyễn Đăng Khoa
| Người được đánh giá | Điểm (1–5) | Nhận xét cụ thể (việc đã làm, thái độ, hỗ trợ nhóm) | Cần cải thiện |
|---------------------|------------|------------------------------------------------------|---------------|
| Nguyễn Thành Đức | 4.8 | Tổ chức quy trình nhánh Git và Pull Request bài bản, cấu hình được GitHub Actions tự deploy giúp nhóm tiết kiệm rất nhiều thời gian test trên host thật. | Nên fix nốt lỗi nhỏ `TempData` ở `AccountController` sau khi nộp báo cáo. |
| Lương Tuấn Anh | 4.7 | Xử lý rất kỹ các trường hợp biên như hết hàng, mã giảm giá hết hạn, hủy đơn trả hàng về kho; hỗ trợ đồng bộ script SQL lên Somee chuẩn. | Cần tách bớt một số đoạn xử lý dài trong `CartController` sang Service. |
| Võ Trí Thức | 4.5 | Thiết kế màu sắc, font chữ và bố cục trang khách hàng đẹp, có tính thẩm mỹ; phát hiện lỗi trung thực trong quá trình kiểm thử. | Nên gom các file script nhỏ vào thư mục gọn hơn. |

## 3. Tổng hợp

| Thành viên | Tự chấm | Trung bình điểm của bạn đánh giá | Ghi chú chênh lệch lớn (nếu có) |
|------------|---------|-----------------------------------|----------------------------------|
| Nguyễn Thành Đức (`2001240089`) | 4.8 | **4.80** | Không có chênh lệch |
| Lương Tuấn Anh (`2001240011`) | 4.7 | **4.67** | Không có chênh lệch |
| Võ Trí Thức (`2001240486`) | 4.7 | **4.75** | Không có chênh lệch |
| Nguyễn Đăng Khoa (`2001240205`) | 4.7 | **4.70** | Không có chênh lệch |

## 4. Đối chiếu với lịch sử Git

*(Đối chiếu trực tiếp từ lịch sử Commits & Pull Requests trên repository `pbui763258/Nhom2_LTW`)*:
- **`pbui763258` (Nguyễn Thành Đức):** Thực hiện commit dựng lại khung dự án ASP.NET Core 8.0, scaffold `DbContext`, Cookie Auth + `AccountController` (`PR #2`), cấu hình CI/CD GitHub Actions (`PR #6`) và trực tiếp review/merge toàn bộ các Pull Request (`#2`, `#3`, `#4`, `#5`, `#6`) vào nhánh `main`.
- **`nguyenkhoa2713-ship-it` (Nguyễn Đăng Khoa):** Thực hiện commit hoàn thành `Admin Area`, phân quyền cho 2 Role và thống kê `Chart.js` (`PR #3`).
- **`vthuc442006-create` (Võ Trí Thức):** Thực hiện commit hoàn thành giao diện Client, 2 `ViewComponent`, `MemoryCache`, chuẩn hóa CSDL EF Core (`PR #4`) và cập nhật tài liệu `README.md`.
- **`tuananhtp5b` (Lương Tuấn Anh):** Thực hiện commit hoàn thành Task 4 — Giỏ hàng AJAX, Thanh toán Transaction, Đơn hàng, Yêu thích, Tư vấn, CRUD Admin (`PR #5`) và cập nhật tính năng Hoàn hàng, Khách hàng, Bảo mật (`PR #6`).