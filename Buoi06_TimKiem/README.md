# Buổi 06 - Tìm kiếm

Họ tên: Nguyễn Phong Hòa · MSV: 12425028

## Bài đã làm
Bài 1, 2 Chương 8
Bài 3, 4, 5 ,6 Cuối sách

## Cách chạy
```
dotnet run --project Buoi06_TimKiem
```
## Kết quả chạy
```
=== Bài 1 ===

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 1
Nhập tên: Phong Hòa
Nhập SĐT: 0123456789

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 1
Nhập tên: Viết Đạt
Nhập SĐT: 0987654321

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 2
Nhập tên hoặc SĐT cần tìm: Phong Hòa
Tìm thấy: Phong Hòa - 0123456789

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 3
Đã sắp xếp danh bạ theo tên.
Nhập tên cần tìm nhị phân: Phong Hòa
Tìm thấy tại vị trí 0: Phong Hòa - 0123456789

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 5
  - Phong Hòa: 0123456789
  - Viết Đạt: 0987654321

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 4
Nhập tên cần xóa: Viết Đạt
Đã xóa 1 mục.

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 5
  - Phong Hòa: 0123456789

--- QUẢN LÝ DANH BẠ ---
1. Nhập / Thêm người dùng
2. Tìm kiếm tuần tự (theo tên hoặc SĐT)
3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên
4. Xóa người dùng theo tên
5. Hiển thị danh bạ
0. Thoát
Chọn: 0

=== Bài 2 ===

--- QUẢN LÝ SINH VIÊN BST ---
1. Thêm sinh viên mới
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (tăng dần theo Mã SV)
0. Thoát
Chọn: 1
Mã SV: sv1
Tên SV: Nguyễn Phong Hòa
Điểm TB: 9

--- QUẢN LÝ SINH VIÊN BST ---
1. Thêm sinh viên mới
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (tăng dần theo Mã SV)
0. Thoát
Chọn: 1
Mã SV: sv2
Tên SV: Nguyễn Viết Đạt
Điểm TB: 8

--- QUẢN LÝ SINH VIÊN BST ---
1. Thêm sinh viên mới
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (tăng dần theo Mã SV)
0. Thoát
Chọn: 2
Nhập Mã SV cần tìm: sv1
Tìm thấy: sv1 | Nguyễn Phong Hòa | ĐTB: 9,00

--- QUẢN LÝ SINH VIÊN BST ---
1. Thêm sinh viên mới
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (tăng dần theo Mã SV)
0. Thoát
Chọn: 4
Danh sách sinh viên trên cây (LNR):
  sv1 | Nguyễn Phong Hòa | ĐTB: 9,00
  sv2 | Nguyễn Viết Đạt | ĐTB: 8,00

--- QUẢN LÝ SINH VIÊN BST ---
1. Thêm sinh viên mới
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (tăng dần theo Mã SV)
0. Thoát
Chọn: 3
Nhập Mã SV cần xóa: sv1
Đã thực hiện thao tác xóa.

--- QUẢN LÝ SINH VIÊN BST ---
1. Thêm sinh viên mới
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (tăng dần theo Mã SV)
0. Thoát
Chọn: 4
Danh sách sinh viên trên cây (LNR):
  sv2 | Nguyễn Viết Đạt | ĐTB: 8,00

--- QUẢN LÝ SINH VIÊN BST ---
1. Thêm sinh viên mới
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (tăng dần theo Mã SV)
0. Thoát
Chọn: 0

=== Bài 3 ===
Nhập số lượng phần tử n: 7
arr[0] = 3
arr[1] = 5
arr[2] = 7
arr[3] = 8
arr[4] = 4
arr[5] = 6
arr[6] = 9
Mảng sau khi sắp xếp tăng dần: 3 4 5 6 7 8 9

=== Bài 4 ===
Nhập số lượng sinh viên: 3
--- Sinh viên 1 ---
Mã SV: sv1
Tên: Nguyễn Phong Hòa
Ngày sinh: 28/04/2006
Quê quán: Hưng Yên
Lớp: 124251
Điểm TB: 9
--- Sinh viên 2 ---
Mã SV: sv2
Tên: Nguyễn Viết Đạt
Ngày sinh: 02/10/2007
Quê quán: Hưng Yên
Lớp: 124251
Điểm TB: 8
--- Sinh viên 3 ---
Mã SV: sv3
Tên: Lê Thành Long
Ngày sinh: 15/11/2007
Quê quán: Hưng Yên
Lớp: 124251
Điểm TB: 8

1. Sắp xếp theo Tên (A-Z):
  sv3 | Lê Thành Long | 15/11/2007 | Hưng Yên | 124251 | ĐTB: 8,00
  sv1 | Nguyễn Phong Hòa | 28/04/2006 | Hưng Yên | 124251 | ĐTB: 9,00
  sv2 | Nguyễn Viết Đạt | 02/10/2007 | Hưng Yên | 124251 | ĐTB: 8,00

2. Sắp xếp theo Mã SV (tăng dần):
  sv1 | Nguyễn Phong Hòa | 28/04/2006 | Hưng Yên | 124251 | ĐTB: 9,00
  sv2 | Nguyễn Viết Đạt | 02/10/2007 | Hưng Yên | 124251 | ĐTB: 8,00
  sv3 | Lê Thành Long | 15/11/2007 | Hưng Yên | 124251 | ĐTB: 8,00

3. Sắp xếp theo Điểm TB (giảm dần):
  sv1 | Nguyễn Phong Hòa | 28/04/2006 | Hưng Yên | 124251 | ĐTB: 9,00
  sv2 | Nguyễn Viết Đạt | 02/10/2007 | Hưng Yên | 124251 | ĐTB: 8,00
  sv3 | Lê Thành Long | 15/11/2007 | Hưng Yên | 124251 | ĐTB: 8,00

=== Bài 5 ===
Nhập số lượng phần tử n: 5
arr[0] = 12
arr[1] = 4
arr[2] = 6
arr[3] = 8
arr[4] = 9
Nhập giá trị X cần tìm: 8
[Linear Search] Tìm thấy 8 tại vị trí: 3
Mảng sau khi sắp xếp tăng dần: 4 6 8 9 12
[Binary Search] Tìm thấy 8 tại vị trí: 2

=== Bài 6 ===
Nhập số lượng sinh viên: 2
--- Sinh viên 1 ---
Mã SV: sv1
Tên: Nguyễn Phong Hòa
Lớp: 124251
Điểm TB: 9
--- Sinh viên 2 ---
Mã SV: sv2
Tên: Nguyễn Viết Đạt
Lớp: 124251
Điểm TB: 8

Danh sách sinh viên có Điểm TB > 7:
  sv1 - Nguyễn Phong Hòa (124251) | ĐTB: 9,00
  sv2 - Nguyễn Viết Đạt (124251) | ĐTB: 8,00

Nhập Mã SV cần tìm trong cây BST: sv2
Tìm thấy trên cây: sv2 - Nguyễn Viết Đạt | Lớp: 124251 | ĐTB: 8,00