# Tests — FSHelper.Unit.Test

# FSHelper.Unit.Test Module Documentation

## Overview

`FSHelper.Unit.Test` là bộ test đơn vị cho thư viện `Foreshow.Helper`. Module chứa các test case viết bằng MSTest framework, tập trung vào việc xác thực chức năng của các extension method, helper class và service communication.

## Module Structure

```
FSHelper.Unit.Test/
├── CommunicationTests/
│   ├── Every8d/
│   │   └── Every8DAccesserTests.cs
│   ├── Mail/
│   │   └── MailSenderTests.cs
│   ├── NetworkShare/
│   │   └── NetworkShareAccesserTests.cs
│   └── Xmpp/
│       └── XmppAccesserTests.cs
├── CsvHelperTests/
│   └── CsvHelperReadFuncTests.cs
├── Cache/
│   └── InMemoryCacheTests.cs
├── DB/
│   └── SqlHelperTests.cs
├── Foreshow.Helper.Test/
│   ├── DataTableExtensionsTests.cs
│   ├── DateRangeTests.cs
│   ├── DoubleRangeTests.cs
│   ├── HttpClientExtensionsTests.cs
│   ├── IEnumerableExtensionsTests.cs
│   ├── IntExtensionsTests.cs
│   ├── JsonExtensionsTests.cs
│   ├── ObjectExtensionsTests.cs
│   ├── OperationStatusTest.cs
│   ├── StatisticsExtensionTest.cs
│   ├── StringCipherTests.cs
│   ├── StringExtensionsTests.cs
│   ├── StringFunctionTests.cs
│   ├── TimeExtensionsTests.cs
│   ├── UriHelperTests.cs
│   └── Windows/
│       ├── FileExtensionsTests.cs
│       └── FileHelperTests.cs
```

## Test Categories

### 1. Communication Tests

#### Every8DAccesserTests
- **Purpose**: Test gửi SMS qua dịch vụ Every8D
- **Key Methods**:
  - `SendSmsTest()`: Gửi tin nhắn SMS và kiểm tra credit
  - `GetCreditTest()`: Kiểm tra số dư credit
- **Dependencies**: `Every8DAccesser`, `IOperationStatus`

#### MailSenderTests
- **Purpose**: Test gửi email với đính kèm
- **Key Methods**:
  - `MailSenderTest()`: Gửi email đơn giản và có đính kèm
  - `MailSenderAttachTest()`: Gửi email với file đính kèm
- **Dependencies**: `MailSender`, `MailSenderSettings`, `IMailSender`

#### NetworkShareAccesserTests
- **Purpose**: Test truy cập network share
- **Key Methods**:
  - `AccessTest115()`: Truy cập máy chủ 10.2.1.15
  - `AccessTestHV01()`: Truy cập máy chủ 10.2.0.11
- **Dependencies**: `NetworkShareAccesser`, extension methods `ToUncPath()`, `GetFileName()`

#### XmppAccesserTests
- **Purpose**: Test giao tiếp XMPP (Jabber)
- **Key Methods**:
  - `SendMessageSingleTest()`: Gửi tin nhắn đơn
  - `SendMessageMultiTest()`: Gửi tin nhắn đa người nhận
  - `SendMessageAccountFSJabberTest()`: Gửi từ tài khoản Jabber khác
  - `RosterListTest()`: Lấy danh sách liệt kê
- **Dependencies**: `XmppAccesser`, `Contact`

### 2. Extension Method Tests

#### StringExtensionsTests
- **Purpose**: Test các extension method xử lý chuỗi
- **Key Methods**:
  - `TestMatchTest()`: Kiểm tra pattern matching
  - `JoinFormatTest()`: Nối chuỗi với định dạng
  - `ReplaceDictionaryTest()`: Thay thế theo từ điển
  - `ToDefaultToUtf8Test()`: Chuyển mã hóa UTF-8
  - `CheckEncodeTest()`: Kiểm tra chuyển đổi mã hóa Big5 ↔ UTF-8

#### IEnumerableExtensionsTests
- **Purpose**: Test các extension method cho IEnumerable
- **Key Methods**:
  - `To2DArrayTest()`: Chuyển đổi sang mảng 2 chiều
  - `To2DArrayAllPropertiesTest()`: Chuyển đổi tất cả thuộc tính
  - `DataShapedObjectTest()`: Tạo đối tượng có dạng dữ liệu
  - `ApplySortTest()`: Sắp xếp theo thuộc tính

#### JsonExtensionsTests
- **Purpose**: Test các extension method xử lý JSON
- **Key Methods**:
  - `JsonMultiDArrayTest()`: Xử lý mảng đa chiều JSON
  - `ParseJsonPropertiesTest()`: Phân tích thuộc tính JSON
  - `To1DArrayTest()`: Chuyển đổi sang mảng 1 chiều
  - `ToJObjectTest()`: Chuyển đổi sang JObject

#### ObjectExtensionsTests
- **Purpose**: Test các extension method cho Object
- **Key Methods**:
  - `GetPropertiesTests()`: Lấy thuộc tính phản áo
  - `PropertiesToStringTest()`: Chuyển thuộc tính thành chuỗi
  - `CreateDataShapedObjectTest()`: Tạo đối tượng có dạng dữ liệu

### 3. Model Tests

#### DateRangeTests
- **Purpose**: Test lớp DateRange
- **Key Methods**:
  - `ToStringAllValueTest()`: DateRange với cả start và end
  - `ToStringStartNullValueTest()`: DateRange chỉ có end
  - `ToStringEndNullValueTest()`: DateRange chỉ có start
  - `CheckDateRange()`: Kiểm tra tính toán thời gian

#### DoubleRangeTests
- **Purpose**: Test lớp DoubleRange
- **Key Methods**:
  - `DoubleRangeTest()`: Kiểm tra phạm vi giá trị double
- **Status**: Được đánh dấu `[Ignore]`

#### StatisticsExtensionTest
- **Purpose**: Test các hàm thống kê
- **Key Methods**:
  - `BinomialProbabilityFair()`: Xác suất binomial cho đồng xì
  - `Factorial_One()`, `Factorial_Five()`, `Factorial_Zero()`: Giai thừa
  - `MeanOnListOfDoubleShouldReturnMean()`: Trung bình cộng
  - `MedianOnOddListOfDoubleShouldReturnMedian()`: Trung vị (số lẻ)
  - `VarianceOnLargeSpreadListShouldReturnValid()`: Phương sai
  - `StandardDeviationOnLargeSpreadListShouldReturnValid()`: Độ lệch chuẩn

### 4. Helper Tests

#### InMemoryCacheTests
- **Purpose**: Test bộ nhớ đệm trong bộ nhớ
- **Key Methods**:
  - `GetCacheKeyTest()`: Tạo cache key từ delegate
  - `GetOrUpdateRuntimeDataTest()`: Get hoặc update dữ liệu runtime
- **Dependencies**: `InMemoryCache`, `ICache`, `OperationStatus`

#### SqlHelperTests
- **Purpose**: Test SQL helper
- **Key Methods**:
  - `ExecuteNonQueryTest()`: Thực thi truy vấn không trả về
- **Dependencies**: `SqlHelper`, `DBSetting`

#### CsvHelperReadFuncTests
- **Purpose**: Test đọc file CSV
- **Key Methods**:
  - `CsvHelperReadNoHeaderTest()`: Đọc CSV không có header
  - `CsvHelperReadHeaderTest()`: Đọc CSV có header
- **Dependencies**: CsvHelper library

## Key Components

### Test Attributes

```csharp
[TestClass]           // Đánh dấu lớp test
[TestMethod]          // Đánh dấu phương thức test
[TestClass]           // Lớp test
[Ignore]              // Bỏ qua test
[TestCategory("...")] // Phân loại test
[ExpectedException]   // Kiểm tra ngoại lệ
```

### Assertion Patterns

```csharp
// Kiểm tra điều kiện đúng/sai
Assert.IsTrue(condition);
Assert.IsFalse(condition);

// Kiểm tra bằng nhau
Assert.AreEqual(expected, actual);

// Kiểm tra ngoại lệ
Assert.ThrowsException<ExceptionType>(() => { ... });

// Thất bại test
Assert.Fail();
```

### Test Data Patterns

```csharp
// Tạo dữ liệu mẫu
private List<TestClass> TestClassSampleData(int numOfData = 10)
{
    var testlist = new List<TestClass>();
    for (int i = 0; i < numOfData; i++)
    {
        testlist.Add(new TestClass { Id = i, Name = Guid.NewGuid().ToString() });
    }
    return testlist;
}
```

## Integration with Codebase

### Dependency Flow

```mermaid
graph TD
    A[Test Classes] --> B[Extension Methods]
    A --> C[Helper Classes]
    A --> D[Model Classes]
    B --> E[Foreshow.Helper]
    C --> E
    D --> E
    A --> F[External Libraries]
    F --> CsvHelper
    F --> Newtonsoft_Json["Newtonsoft.Json"]
```

### Key Integration Points

1. **Extension Methods**: Các test kiểm tra extension method trên các kiểu cơ bản (string, int, double, IEnumerable, etc.)

2. **Helper Classes**: Test các lớp helper như `MailSender`, `SqlHelper`, `FileHelper`

3. **Model Classes**: Test các lớp model như `DateRange`, `DoubleRange`, `OperationStatus`

4. **External Dependencies**: Sử dụng CsvHelper, Newtonsoft.Json, MSTest framework

## Running Tests

### MSTest Command Line
```bash
# Chạy tất cả test
mstest /testcontainer:FSHelper.Unit.Test.dll

# Chạy test theo tên lớp
mstest /testcontainer:FSHelper.Unit.Test.dll /testname:SendSmsTest

# Chạy test theo category
mstest /testcontainer:FSHelper.Unit.Test.dll /category:Helper.OperationStatus
```

### Visual Studio
- Mở Test Explorer
- Chọn test cần chạy
- Click "Run Selected Tests"

## Test Configuration

### App.config Settings
```xml
<configuration>
  <appSettings>
    <!-- Các thiết lập cấu hình test -->
  </appSettings>
</configuration>
```

### Test Categories
- `Helper.OperationStatus`
- `Helper.Range`
- `BinomialProbability`
- `QuartilesTests`
- `AveragesTests`
- `SpreadTest`
- `Helper.Files`
- `File.Helper`

## Best Practices Observed

1. **Arrange-Act-Assert Pattern**: Mỗi test theo cấu trúc chuẩn
2. **Descriptive Test Names**: Tên test mô tả rõ mục đích
3. **Isolated Tests**: Mỗi test độc lập, không phụ thuộc vào nhau
4. **Console Output**: Sử dụng Console.WriteLine để debug
5. **Exception Handling**: Test các trường hợp ngoại lệ

## Notes

- Nhiều test được đánh dấu `[Ignore]` do cần môi trường thực hoặc cấu hình đặc biệt
- Test communication (Every8D, Mail, NetworkShare, Xmpp) cần thông tin xác thực thực
- Test encoding (Big5, UTF-8) cần file mẫu trong thư mục dự án