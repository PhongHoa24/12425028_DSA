# Buổi 03 - Stack + Queue

Họ tên: Nguyễn Phong Hòa · MSV: 12425028

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6 Chương 5
Bài 4, 5 ,6 ,7, 8, 9, 10, 11 Cuối sách

## Cách chạy
```
dotnet run --project Buoi03_Stack_Queue
```
## Kết quả chạy
```
=== Bài 1 ===
Hãy nhập biểu thức cần kiểm tra: (A+B)*C
(A+B)*C -> Hợp lệ

=== Bài 2 ===
Bắt đầu tại: Trang chủ
Truy cập 'google.com' -> Hiện tại: google.com
Truy cập 'youtube.com' -> Hiện tại: youtube.com
Back -> Hiện tại: google.com
Back -> Hiện tại: Trang chủ
Forward -> Hiện tại: google.com
Truy cập 'github.com' -> Hiện tại: github.com
Forward: Không có trang tiếp theo.

=== Bài 3 ===
Gọi: Main() [Tra ve -> OS] (Độ sâu stack: 1)
Gọi: TinhTong(a=3, b=4) [Tra ve -> Main:15] (Độ sâu stack: 2)
Gọi: CongHaiSo(3, 4) [Tra ve -> TinhTong:8] (Độ sâu stack: 3)
Trả về từ: CongHaiSo -> Quay về TinhTong:8 (Độ sâu stack: 2)
Trả về từ: TinhTong -> Quay về Main:15 (Độ sâu stack: 1)
Trả về từ: Main -> Quay về OS (Độ sâu stack: 0)

=== Bài 4 ===
Đang in: TaiLieu_01.pdf | Còn lại: 2
Đang in: BaoCao_02.docx | Còn lại: 1
Đang in: Slide_03.pptx | Còn lại: 0

=== Bài 5 ===
Nhận thành công gói #1: Goi_tin_1
Gói #2 (Goi_tin_2) bị lỗi -> Cần gửi lại
Nhận thành công gói #3: Goi_tin_3

=== Bài 6 ===
Vào hàng đợi: [STT 1] Nguyễn Văn A | Den: 08:00 | DV: Rút tiền
Vào hàng đợi: [STT 2] Trần Thị B | Den: 08:05 | DV: Mở tài khoản
Đang phục vụ: [STT 1] Nguyễn Văn A | Den: 08:00 | DV: Rút tiền | Còn chờ: 1
Vào hàng đợi: [STT 3] Lê Văn C | Den: 08:10 | DV: Đóng tiền điện
Đang phục vụ: [STT 2] Trần Thị B | Den: 08:05 | DV: Mở tài khoản | Còn chờ: 1
Đang phục vụ: [STT 3] Lê Văn C | Den: 08:10 | DV: Đóng tiền điện | Còn chờ: 0

=== Bài 4 ===

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 1
Nhập URL: youtube.com
Đang truy cập: youtube.com

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 3
Không thể tiến lên!

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 0

=== Bài 5 ===
Nhập chuỗi chỉ chứa ký tự '(' và ')': ())()
Xâu sai

=== Bài 6 ===

--- HỆ THỐNG IN ẤN ---
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách hàng đợi
0. Thoát
Chọn: 1
Nhập tên tài liệu cần in: do an
Đã thêm 'do an' vào hàng đợi in.

--- HỆ THỐNG IN ẤN ---
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách hàng đợi
0. Thoát
Chọn: 2
Đang in tài liệu: do an

--- HỆ THỐNG IN ẤN ---
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách hàng đợi
0. Thoát
Chọn: 3
Hàng đợi in đang trống.

--- HỆ THỐNG IN ẤN ---
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách hàng đợi
0. Thoát
Chọn: 0

=== Bài 7 ===

--- ĐƯỜNG TRUYỀN DỮ LIỆU ---
1. Gửi dữ liệu
2. Nhận dữ liệu
3. Hiển thị dữ liệu trong hàng đợi
0. Thoát
Chọn: 1
Nhập gói dữ liệu cần gửi: doan.pdf
Đã gửi gói 'doan.pdf' lên đường truyền.

--- ĐƯỜNG TRUYỀN DỮ LIỆU ---
1. Gửi dữ liệu
2. Nhận dữ liệu
3. Hiển thị dữ liệu trong hàng đợi
0. Thoát
Chọn: 2
Đã nhận và xử lý gói dữ liệu: doan.pdf

--- ĐƯỜNG TRUYỀN DỮ LIỆU ---
1. Gửi dữ liệu
2. Nhận dữ liệu
3. Hiển thị dữ liệu trong hàng đợi
0. Thoát
Chọn: 3
Đường truyền không có gói tin nào.

--- ĐƯỜNG TRUYỀN DỮ LIỆU ---
1. Gửi dữ liệu
2. Nhận dữ liệu
3. Hiển thị dữ liệu trong hàng đợi
0. Thoát
Chọn: 0

=== Bài 8 ===

--- DỊCH VỤ KHÁCH HÀNG ---
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: Phong Hòa
Khách hàng 'Phong Hòa' đã vào hàng đợi.

--- DỊCH VỤ KHÁCH HÀNG ---
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: Viết Đạt
Khách hàng 'Vi?t D?t' đã vào hàng đợi.

--- DỊCH VỤ KHÁCH HÀNG ---
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng chờ
0. Thoát
Chọn: 2
Đang phục vụ khách hàng: Phong Hòa

--- DỊCH VỤ KHÁCH HÀNG ---
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng chờ
0. Thoát
Chọn: 3
Danh sách khách hàng đang chờ:
  1. Vi?t D?t

--- DỊCH VỤ KHÁCH HÀNG ---
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng chờ
0. Thoát
Chọn: 0

=== Bài 9 ===
Nhập biểu thức hậu tố (các phần tử cách nhau bởi dấu cách, VD: 3 4 2 * +): 7 6 + 6 - 8
Lỗi: Biểu thức hậu tố không hợp lệ!

=== Bài 10 ===
Nhập công thức toán học trung tố: (A+B)*C
Biểu thức không hợp lệ

=== Bài 11 ===
Nhập biểu thức trung tố (VD: 3 + 5 * (2 - 4)): (A+B)*C
Lỗi: Biểu thức trung tố không hợp lệ!