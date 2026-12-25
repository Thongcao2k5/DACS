# Hướng dẫn Deploy & Chạy Local — MotoShop DACS

Tài liệu tổng hợp cấu hình triển khai Production (Render + Neon PostgreSQL + Cloudinary) và môi trường phát triển Local.

---

## 1. Kiến trúc Production (Free Stack)

| Thành phần | Nền tảng / Chi tiết | Ghi chú |
|---|---|---|
| **Web App** | **Render Web Service** (Docker) | URL: `https://dacs-pk3c.onrender.com/` |
| **Runtime** | .NET 9.0 (`Dockerfile` multi-stage) | Lắng nghe theo biến `PORT` của Render (mặc định `8080` trong `Dockerfile`) |
| **Database** | **Neon PostgreSQL** (`Npgsql.EntityFrameworkCore.PostgreSQL`) | Tự tạo schema (`EnsureCreatedAsync`) & seed dữ liệu (`DbSeeder.SeedAsync`) khi khởi động |
| **Lưu ảnh Upload** | **Cloudinary** (`FileService.cs`) | Ảnh người dùng/admin upload lên Cloudinary; tự fallback về `wwwroot/uploads/` nếu thiếu key |
| **Health / Keep-Alive** | `GET /health` | Dùng cho UptimeRobot / cron-job ping mỗi 10–14 phút tránh Render Free bị sleep |

---

## 2. Biến môi trường trên Render (Environment Variables)

Vào **Render Dashboard → Web Service → Environment** và khai báo các biến sau *(không commit giá trị thật vào Git / `appsettings.json`)*:

```env
ASPNETCORE_ENVIRONMENT=Production
DATABASE_URL=postgresql://<USER>:<PASSWORD>@<HOST>/<DB>?sslmode=require&channel_binding=require
Cloudinary__CloudName=<YOUR_CLOUD_NAME>
Cloudinary__ApiKey=<YOUR_API_KEY>
Cloudinary__ApiSecret=<YOUR_API_SECRET>
AppUrl=https://dacs-pk3c.onrender.com
```

### Lưu ý kỹ thuật trong `Program.cs`
- `BuildPostgresConnectionString(...)` tự động parse chuỗi URI `postgresql://...` (bao gồm `sslmode=require` và `channel_binding=require`) sang `NpgsqlConnectionStringBuilder`.
- `AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true)` được bật ở đầu `Program.cs` để tương thích `DateTime.Now` với PostgreSQL.
- Khi biến `PORT` tồn tại (trên Render), app lắng nghe `http://0.0.0.0:$PORT` và tắt `UseHttpsRedirection()` vì Render reverse proxy xử lý TLS ở lớp ngoài (kết hợp `UseForwardedHeaders`).
- Nếu muốn siết CORS ở Production nhiều domain, thêm `AllowedOrigins__0`, `AllowedOrigins__1`, ... hoặc đặt `AppUrl`.

---

## 3. Quy trình Build & Deploy lên Render

1. Cấu hình Render Web Service trỏ tới repository `https://github.com/Thongcao2k5/DACS.git`, nhánh `main`, Environment là **Docker** (sử dụng [Dockerfile](Dockerfile)).
2. Kiểm tra build local không lỗi trước khi đẩy code:
   ```powershell
   dotnet build MotoShop.sln -c Release --no-restore
   ```
3. Commit và push lên `main`:
   ```powershell
   git add -A
   git commit -m "Mô tả thay đổi"
   git push origin main
   ```
4. Render tự động trigger build từ `Dockerfile` và deploy bản mới.

---

## 4. Thiết lập chạy Local (kết nối Neon DB & Cloudinary)

### Bước 1: Lưu secrets vào `dotnet user-secrets` (ngoài Git)
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://<USER>:<PASSWORD>@<HOST>/<DB>?sslmode=require&channel_binding=require" --project src\MotoShop\MotoShop.csproj
dotnet user-secrets set "Cloudinary:CloudName" "<YOUR_CLOUD_NAME>" --project src\MotoShop\MotoShop.csproj
dotnet user-secrets set "Cloudinary:ApiKey" "<YOUR_API_KEY>" --project src\MotoShop\MotoShop.csproj
dotnet user-secrets set "Cloudinary:ApiSecret" "<YOUR_API_SECRET>" --project src\MotoShop\MotoShop.csproj
```
*(Do `Program.cs` ưu tiên `ConnectionStrings:DefaultConnection` khi không còn là `Host=localhost`, máy local sẽ kết nối thẳng DB Neon mà không cần sửa `appsettings.json`.)*

### Bước 2: Chạy Hot Reload khi phát triển
```powershell
dotnet watch run --project src\MotoShop\MotoShop.csproj --launch-profile https
```
- Địa chỉ local: `https://localhost:7106` (HTTP: `http://localhost:5201`).
- **Mẹo Hot Reload:** Nếu sửa chữ ký tham số của Action trong Controller khiến trình duyệt báo `AmbiguousMatchException`, nhấn **`Ctrl + R`** ngay trong terminal đang chạy `dotnet watch` để nạp lại endpoint sạch sẽ.
- **Lưu ý port khóa file:** Khi app đang chạy Debug (`dotnet watch`), nếu muốn kiểm tra build song song hãy dùng `-c Release`:
  ```powershell
  dotnet build MotoShop.sln -c Release --no-restore
  ```

---

## 5. Health Check & Keep-Alive Cron (Render Free)

- Endpoint kiểm tra sức khỏe: `https://dacs-pk3c.onrender.com/health` (`HTTP 200`, text `Healthy`).
- Trên Render Free tier, instance tự ngủ sau ~15 phút không có traffic. Có thể tạo monitor miễn phí (UptimeRobot / cron-job.org) gọi `GET https://dacs-pk3c.onrender.com/health` mỗi **10–14 phút**.
