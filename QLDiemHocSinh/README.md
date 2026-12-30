# Phần mềm quản lý điểm học sinh trường THPT Tùng Thiện

Đồ án học phần 2, đề số 03. Sinh viên: Trần Tùng Lâm - 2300250.
C# Windows Forms (.NET Framework 4.7.2) và SQL Server.

![Màn hình chính](TaiLieu/man-hinh-chinh.png)

## Chức năng

- Hồ sơ học sinh, lớp học, môn học: thêm, sửa, xóa, tìm kiếm
- Nhập điểm thường xuyên, giữa kỳ, cuối kỳ; trọng số thay đổi được
- Điểm rèn luyện, số buổi nghỉ
- Tổng kết học kỳ và cả năm, xét lên lớp kèm căn cứ, xuất CSV

## Cài đặt

1. Mở `QLDiemHocSinh.sql` bằng SSMS, nhấn F5. Kịch bản **xóa** CSDL `QLDiemHocSinh` cũ nếu có rồi tạo lại.
2. So ba bảng kết quả ở cuối với phần "KẾT QUẢ ĐÚNG" trong tệp.
3. Mở `QLDiemHocSinh.sln` bằng Visual Studio.
4. Nếu máy chủ không phải `.\SQLEXPRESS`, sửa phần `Server` trong `QLDiemHocSinh/App.config`.
5. Nhấn F5. Màn hình chính phải hiện 48 học sinh, 6 lớp, 12 môn, 43 em đủ điều kiện.

## Ghi chú

- Học sinh, giáo viên và điểm trong CSDL mẫu đều là dữ liệu giả định.
- Cách tính theo Thông tư 22/2021/TT-BGDĐT. Ngưỡng đổi điểm rèn luyện sang mức (80, 65, 50) là quy ước của đồ án.
