# Other — Release.Packages-FsLibs.Status.Repository

# Release.Packages-FsLibs.Status.Repository

## Mục đích

Cấu hình logging cho module FsLibs.Status.Repository sử dụng log4net. File này thiết lập các appender, filter và pattern layout để ghi log theo mức độ và định dạng tương ứng.

## Thành phần chính

### Appenders

| Tên | Loại | Mục đích |
|-----|------|----------|
| `Console` | ConsoleAppender | Ghi log ra console, lọc từ INFO đến FATAL |
| `RollingError` | RollingFileAppender | Ghi log lỗi (ERROR-FATAL) vào file, max 2MB/file, 2 backup |
| `RollingFile` | RollingFileAppender | Ghi log debug-warn vào file, max 2MB/file, 2 backup |

### Cấu hình Root Logger

- Mức log: `INFO`
- Gắn các appender: Console, RollingError, RollingFile

## Cách hoạt động

```
Log message → Level check → Matching appenders → Output
```

- **Console**: Hiển thị thông tin từ INFO trở lên
- **RollingError**: Ghi chi tiết lỗi với vị trí gọi (file:line)
- **RollingFile**: Ghi debug/warn với vị trí gọi

## Định dạng log

### Console
```
[%date] %5level [%thread]  - %message%newline
```

### RollingError & RollingFile
```
[%date] [%thread](%file:%line) [%5level] %logger - %message%newline
```

## Kết nối với codebase

File cấu hình này được log4net tự động load khi khởi động ứng dụng. Các lớp trong FsLibs.Status.Repository sử dụng `log4net.LogManager.GetLogger()` để ghi log.

## Lưu ý

- Log được lưu vào thư mục `Logs/`
- File log quay vòng khi đạt 2MB hoặc ngày thay đổi
- Chỉ giữ 2 file backup