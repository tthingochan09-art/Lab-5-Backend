# GAM106 Lab 5 Backend

ASP.NET Core 8 Web API, Entity Framework Core và MySQL. Source được dựng từ commit ASM1 `c1dbd2104d989e86220b3a54c2367e3d19501df0` trên [GitHub ASM1](https://github.com/tthingochan09-art/GAM106-ASM1-GameApi).

## Chạy trên Windows

Cần .NET 8 runtime và SDK tương thích, cùng MySQL đang chạy ở `127.0.0.1:3306` với schema ASM1 hiện có `gam106_game`. MySQL2610 đọc `D:\MySQL\my.ini` và sử dụng dữ liệu tại `D:\MySQL-ASM1\Data`. Nếu dịch vụ đang dừng, mở **Services** bằng **Run as administrator** và chọn **Start** cho **MySQL2610**.

Mở PowerShell tại thư mục source. Các biến dưới đây có hiệu lực trong phiên hiện tại. Nhập mật khẩu MySQL hiện có tại lời nhắc. Khóa JWT được tạo cho phiên chạy này và token cũ sẽ hết hiệu lực khi đổi khóa.

```powershell
Set-Location D:\ASM1\Lab5
$env:NUGET_PACKAGES = 'D:\NuGetPackages'
$env:TEMP = 'D:\Temp'
$env:TMP = 'D:\Temp'
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:MySql__Password = Read-Host 'Mật khẩu MySQL' -MaskInput  # PowerShell 7
$jwtBytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($jwtBytes) } finally { $rng.Dispose() }
$env:Jwt__Key = [Convert]::ToBase64String($jwtBytes)
dotnet restore
dotnet build -c Release --no-restore
dotnet run -c Release --no-build --no-launch-profile -- --urls http://localhost:5252
```

Nếu đã có tất cả gói trong cache, có thể dùng `dotnet restore --source D:\NuGetPackages -p:NuGetAudit=false` để restore ngoại tuyến. Có thể cấu hình thông tin máy chủ và người dùng bằng `ConnectionStrings__GameDb`. Cấu hình phiên bản mặc định là `26.10.0-mysql`; dùng `MySql__ServerVersion` nếu dùng phiên bản MySQL khác. Lab 5 dùng schema sẵn có. Backend chỉ cập nhật schema khi chạy với cờ `--migrate`.

Swagger UI ở [http://localhost:5252/swagger](http://localhost:5252/swagger). Dùng `POST /api/auth/login` để lấy token, sau đó dán riêng giá trị token vào nút **Authorize**. Origin được phép gọi từ trình duyệt là `http://localhost:3000`, với mọi method và header.

## API

| Method | Route | Kết quả chính |
| --- | --- | --- |
| POST | `/api/auth/register` | Đăng ký tài khoản |
| POST | `/api/auth/login` | Đăng nhập và cấp JWT |
| POST | `/api/characters` | Tạo nhân vật của tài khoản hiện tại |
| PUT | `/api/characters/{id}` | Cập nhật nhân vật của tài khoản hiện tại |
| GET | `/api/characters` | 200, danh sách nhân vật của tài khoản hiện tại theo ID tăng dần. Tài khoản trống nhận `[]` |
| DELETE | `/api/characters/{id}` | 204 khi xóa thành công. 404 kèm `{"message":"Không tìm thấy nhân vật của bạn"}` nếu ID thiếu hoặc thuộc tài khoản khác |

Các route nhân vật yêu cầu JWT hợp lệ. Thiếu token hoặc token sai trả 401.

## Kiểm thử

Dùng hai tài khoản mới A và B. Dùng Swagger tạo đúng hai nhân vật cho A. Ghi lại ID của nhân vật dùng trong kiểm thử xóa.

| Ca | Thao tác và kết quả mong đợi |
| --- | --- |
| TC-A01 | Gọi GET khi chưa Authorize, nhận 401 |
| TC-A02 | Authorize bằng A, gọi GET, nhận đúng hai nhân vật theo ID tăng dần |
| TC-A03 | Đổi sang token B, gọi GET, nhận mảng rỗng |
| TC-A04 | B gọi DELETE với ID của A, nhận 404. Gọi GET với A để xác nhận ID vẫn còn |
| TC-A05 | A gọi DELETE với ID đó, nhận 204 |
| TC-A06 | A gọi lại DELETE cùng ID, nhận 404 |
| TC-A07 | A gọi GET, xác nhận ID vừa xóa không còn và nhân vật còn lại vẫn xuất hiện |

Trong MySQL Workbench, chạy truy vấn sau ngay trước và sau TC-A05. Thay `123` bằng AccountId thực tế của A.

```sql
SELECT Id, AccountId, Name, Class, Level, HP
FROM gam106_game.Characters
WHERE AccountId = 123
ORDER BY Id;
```

Lưu ảnh Swagger và Workbench trong `Evidence`. Ghi nhận trạng thái thực tế trong `Evidence/README.md`.

## Bản sửa CreatedAt và phản hồi API

Với bản database đang có, chạy migration một lần bằng tài khoản MySQL có quyền cập nhật schema và bảng lịch sử EF. Nếu ASM1 và Lab 5 trỏ vào cùng database, chỉ cần chạy migration từ một trong hai project. Thiết lập các biến môi trường kết nối và JWT theo hướng dẫn ở trên, rồi chạy tại thư mục project:

```powershell
dotnet run -- --migrate
```

Migration chỉ thêm hai cột nullable `CreatedAt` vào `Accounts` và `Characters`. Dữ liệu cũ có giá trị `null` vì thời điểm tạo ban đầu chưa được lưu. Bản ghi mới lưu thời gian UTC. Đăng nhập thành công trả `token` và `username`. Lỗi 401 và 404 trả JSON có trường `message`.

Nếu đang kết nối Workbench bằng tài khoản quản trị, có thể chạy một lần [script SQL](Data/ApplyCreatedAt.sql) trên database `gam106_game` đã có migration `InitialCreate`, thay cho lệnh `--migrate`. Sau khi nâng schema, dừng phiên Lab 5 đang chạy rồi build và khởi động bản mới với các biến môi trường hiện có.
