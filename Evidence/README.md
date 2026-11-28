# Kết quả kiểm thử Lab 5

| Ca | Kết quả | Minh chứng hoặc lý do |
| --- | --- | --- |
| TC-A01 | Đạt | [Swagger trả 401 khi thiếu token](TC-A01.png) |
| TC-A02 | Bị chặn | Chưa có thông tin đăng nhập MySQL hợp lệ để tạo dữ liệu kiểm thử |
| TC-A03 | Bị chặn | Chưa có thông tin đăng nhập MySQL hợp lệ |
| TC-A04 | Bị chặn | Chưa có thông tin đăng nhập MySQL hợp lệ |
| TC-A05 | Bị chặn | Chưa có thông tin đăng nhập MySQL hợp lệ |
| TC-A06 | Bị chặn | Chưa có thông tin đăng nhập MySQL hợp lệ |
| TC-A07 | Bị chặn | Chưa có thông tin đăng nhập MySQL hợp lệ |
| Workbench trước và sau xóa | Bị chặn | Chưa thực hiện thao tác xóa kiểm thử |

Build Release có 0 lỗi và 0 cảnh báo. OpenAPI tại localhost:5252 liệt kê đúng sáu API. GET và DELETE đều trả 401 với token sai. DELETE thiếu token trả 401. CORS preflight trả header cho phép `http://localhost:3000` và không trả header cho phép `http://localhost:3001`.

MySQL2610 đã chuyển sang RUNNING. MySQL từ chối kết nối `root` khi thiếu mật khẩu với mã 1045. Backend dùng khóa JWT tạm để xác minh Swagger và các yêu cầu không cần database. Cấu hình mật khẩu hợp lệ theo README rồi khởi động lại backend để chạy các ca còn lại.
