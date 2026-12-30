# Phần mềm quản lý điểm học sinh trường THPT Tùng Thiện

Đồ án học phần 2, đề số 03. C# Windows Forms (.NET Framework 4.7.2) và SQL Server.

![Màn hình chính](QLDiemHocSinh/TaiLieu/man-hinh-chinh.png)

Làm lần lượt từ bước 1 đến bước 5. Nếu máy đã có Visual Studio, SQL Server và SSMS thì bắt đầu từ bước 2.

## Bước 1. Cài phần mềm cần có

| Phần mềm | Lưu ý khi cài |
|---|---|
| [Visual Studio Community](https://visualstudio.microsoft.com/downloads/) | Chọn nhóm **.NET desktop development** |
| [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) | Chọn **Basic**. Tên máy chủ mặc định là `.\SQLEXPRESS` |
| SQL Server Management Studio (SSMS) | Cuối màn hình cài SQL Server có nút **Install SSMS** |

## Bước 2. Tải về và giải nén

1. Trên trang này bấm nút xanh **Code**, chọn **Download ZIP**.
   Không tải tệp `QLDiemHocSinh.zip` trong danh sách tệp, đó là bản cũ.
2. **Trước khi giải nén:** chuột phải vào tệp vừa tải, chọn **Properties**, đánh dấu **Unblock** rồi bấm OK. Không thấy ô Unblock thì bỏ qua. Nếu quên bước này, Visual Studio có thể báo lỗi các tệp `.resx`.
3. Giải nén ra thư mục có đường dẫn ngắn, ví dụ `D:\QLDiem`. Không chạy trực tiếp trong tệp ZIP.

## Bước 3. Tạo cơ sở dữ liệu

1. Mở SSMS. Ô **Server name** gõ `.\SQLEXPRESS`, **Authentication** chọn Windows Authentication, đánh dấu **Trust server certificate** nếu có, bấm **Connect**.
2. Vào **File > Open > File**, chọn `QLDiemHocSinh/QLDiemHocSinh.sql`.
3. Nhấn **F5**.

> Kịch bản **xóa** CSDL `QLDiemHocSinh` cũ (nếu có) rồi tạo lại từ đầu.

Chạy xong phải hiện ba bảng kết quả đúng như sau:

| Bảng | Kết quả đúng |
|---|---|
| 1 | 6 lớp, 48 học sinh, 12 môn, 54 dòng môn của lớp, 4511 con điểm, 96 dòng rèn luyện |
| 2 | Khá 22, Tốt 12, Đạt 11, Chưa đạt 2, Chưa đủ điểm 1 |
| 3 | Được lên lớp 29, Hoàn thành chương trình 14, Đánh giá lại trong hè 2, Rèn luyện trong hè 1, Không được lên lớp 1, Chưa đủ dữ liệu 1 |

## Bước 4. Chạy chương trình

1. Mở `QLDiemHocSinh/QLDiemHocSinh.sln` bằng Visual Studio.
2. Nếu ở bước 3 không kết nối bằng `.\SQLEXPRESS`, mở `App.config` và sửa phần `Server=` cho đúng tên đã gõ trong SSMS.
3. Nhấn **F5**.

Màn hình chính phải hiện **48 học sinh, 6 lớp, 12 môn, 43 em đủ điều kiện**, góc dưới bên trái ghi "Đã kết nối cơ sở dữ liệu QLDiemHocSinh".

## Bước 5. Dùng thử từng chức năng

| Thực đơn | Làm gì để xem |
|---|---|
| Danh mục > Hồ sơ học sinh | Bấm một dòng để xem hồ sơ và ảnh; gõ `Lê` vào ô Tìm kiếm, chọn lớp 10A1 rồi tìm |
| Danh mục > Lớp học | Chọn 11A1, bỏ dấu môn Toán, bấm Sửa: chương trình phải chặn |
| Danh mục > Môn học | Bấm một môn để xem số tiết và số cột điểm thường xuyên |
| Điểm > Nhập điểm môn học | Chọn lớp 10A1, môn Giáo dục quốc phòng và an ninh, học kỳ I; sửa cuối kỳ của HS0001 từ 7,5 thành 9, bấm Lưu: TB môn từ 7,5 thành 8,2 |
| Điểm > Điểm rèn luyện | Xem điểm rèn luyện, mức, số buổi nghỉ |
| Điểm > Trọng số và quy định | Gõ trọng số bằng 0 rồi Lưu: chương trình phải từ chối |
| Kết quả > Tổng kết điểm | Chọn lớp 10A1, cả năm |
| Kết quả > Xét lên lớp | Bấm một học sinh để xem căn cứ xét ở bên phải |

Muốn đưa dữ liệu về như ban đầu: đóng chương trình rồi chạy lại tệp `.sql` ở bước 3.

## Khi gặp lỗi

| Hiện tượng | Cách xử lý |
|---|---|
| "Không kết nối được cơ sở dữ liệu" | 1. Nhấn Win + R, gõ `services.msc`, tìm **SQL Server (SQLEXPRESS)**, bấm Start. 2. Kiểm tra đã làm bước 3. 3. Kiểm tra `Server=` trong `App.config` |
| SSMS không kết nối được bằng `.\SQLEXPRESS` | Xem tên trong ngoặc của dịch vụ SQL Server ở `services.msc`. Ghi `(MSSQLSERVER)` thì tên máy chủ là dấu chấm `.` |
| SSMS báo lỗi chứng chỉ (certificate) | Đánh dấu **Trust server certificate** ở màn hình đăng nhập |
| "Couldn't process file ... .resx" | Xóa thư mục đã giải nén, làm lại bước 2, nhớ **Unblock** |
| Visual Studio báo thiếu .NET Framework 4.7.2 | Mở Visual Studio Installer, bấm **Modify**, tab **Individual components**, chọn **.NET Framework 4.7.2 targeting pack** |
| Chữ tiếng Việt bị lỗi khi chạy tệp SQL | Mở tệp bằng SSMS theo **File > Open**, không sao chép từ trình duyệt rồi dán |

## Cấu trúc thư mục

```
QLDiemHocSinh/
├── QLDiemHocSinh.sql      Tạo CSDL: 8 bảng, 7 view, 3 trigger, dữ liệu mẫu
├── QLDiemHocSinh.sln      Mở bằng Visual Studio
└── QLDiemHocSinh/
    ├── App.config         Chuỗi kết nối
    ├── Frm*.cs            9 form giao diện
    ├── Db.cs              Kết nối, truy vấn, giao dịch
    ├── KiemTra.cs         Kiểm tra dữ liệu nhập
    └── HinhAnh/           Ảnh học sinh minh họa
```

## Ghi chú

- Học sinh, giáo viên và điểm trong CSDL mẫu đều là dữ liệu giả định.
- Cách tính theo Thông tư 22/2021/TT-BGDĐT. Ngưỡng đổi điểm rèn luyện sang mức (80, 65, 50) là quy ước của đồ án.
