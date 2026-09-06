# Other — Foreshow.Helper-FSHelper.Status

### Module: Foreshow.Helper.Status

#### Purpose
Quản lý trạng thái hệ thống, cấu hình server, lưu trữ dữ liệu trạng thái (DataEntry) qua Entity Framework. Cung cấp mô hình dữ liệu cho việc tuần tự hóa XML và truy vấn DB.

#### Key Components

*   **`Foreshow.Helper.Status.Model`**: Định nghĩa cấu trúc dữ liệu.
    *   `ArrayOfProfileDefinition`: Wrapper cho danh sách `ProfileDefinition`, hỗ trợ `XmlSerializer`.
    *   `DataEntry`, `DataEntryItemInfo`: Đại diện cho các bản ghi trạng thái và thông tin mục dữ liệu.
    *   `StatusServerConfiguration`: Cấu hình kết nối server.
*   **`Foreshow.Helper.Status.Repository`**: Lớp truy cập dữ liệu.
    *   `StatusDbContext`: Context EF cho DB trạng thái.
    *   `StatusRepository`: Triển khai `IStatusRepository`, thực hiện CRUD cho `DataEntry`.
*   **`Foreshow.Helper.Status`**: Tiện ích hỗ trợ.
    *   `LevelIndicatorHelper`: Xử lý chỉ báo mức độ (Severity/Quality).

#### Architecture

```mermaid
graph TD
    A[Status.Model] --> B[Status.Repository]
    B --> C[Status.Service/App]
    B --> D[(SQL Server)]
    E[Foreshow.Helper] --> B
```

#### Data Flow
1.  **Cấu hình**: `StatusServerConfiguration` đọc thiết lập từ DB thông qua `StatusRepository`.
2.  **Ghi dữ liệu**: `DataEntry` được tạo, truyền qua `StatusRepository.DataEntryInsert` để lưu vào DB.
3.  **Truy vấn**: `GetDataEntriesByPath` hoặc `GetDataEntriesByPathTime` lọc dữ liệu theo đường dẫn (Path) và thời gian.

#### Integration
*   Phụ thuộc `Foreshow.Helper.Repository` (cho `DBSetting`).
*   Sử dụng `log4net` để ghi log.
*   Sử dụng `EntityFramework.BulkInsert` để tối ưu hiệu năng ghi dữ liệu lớn.

#### Notes
*   `ArrayOfProfileDefinition` dùng `[XmlElement]` để tương thích với cấu trúc XML cũ.
*   `StatusRepository` yêu cầu `FSDeveloperSigned.snk` để ký assembly.
*   `Migrations` bị tắt (`AutomaticMigrationsEnabled = false`), cần chạy lệnh `Add-Migration` thủ công khi thay đổi schema.