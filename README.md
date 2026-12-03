# FashionStore — Clothing Store Test Automation

Dự án kiểm thử tự động một cửa hàng thời trang trực tuyến mẫu bằng C# / .NET 8, NUnit 4 và Selenium WebDriver 4. Website demo được đặt trong `FashionStore.Web` để có thể chạy offline, không phụ thuộc website bên thứ ba.

## Công nghệ
- C# / .NET 8
- NUnit 4, NUnit3TestAdapter
- Selenium WebDriver 4
- Chrome / Chrome Headless
- GitHub Actions

## Chức năng website demo
- Trang chủ cửa hàng thời trang, danh mục sản phẩm và tìm kiếm
- Lọc theo danh mục, sắp xếp giá
- Giỏ hàng: thêm, tăng/giảm số lượng, xóa sản phẩm
- Thanh toán và kiểm tra dữ liệu người nhận
- Responsive desktop/mobile

## Cấu trúc
```text
FashionStore.Web/       Website HTML/CSS/JavaScript dùng làm đối tượng kiểm thử
FashionStore.Tests/     Bộ kiểm thử Selenium NUnit theo Page Object Model
  Configuration/
  Infrastructure/
  Pages/
  TestData/
  Tests/
docs/                   Báo cáo assignment, AI review, CI results
.github/workflows/      CI chạy build và test
FashionStore.sln
```

## Yêu cầu
- .NET SDK 8
- Google Chrome

## Chạy
```bash
dotnet restore FashionStore.sln
dotnet build FashionStore.sln
dotnet test FashionStore.Tests/FashionStore.Tests.csproj
```
Website demo được mở trực tiếp từ file HTML trong repository nên không cần database, API key hoặc tài khoản bên ngoài. Mặc định Chrome chạy headless; đặt `TestSettings__Headless=false` để xem trình duyệt.

## Kết quả
```bash
dotnet test FashionStore.Tests/FashionStore.Tests.csproj --logger "trx;LogFileName=fashionstore-tests.trx"
```
Ảnh màn hình khi test lỗi được lưu trong `screenshots/`. CI lưu file TRX làm artifact.

## Lưu ý học thuật
Các kết quả kiểm thử chỉ được xem là đã chạy khi có log/TRX hoặc GitHub Actions thực tế. Không sử dụng ảnh minh họa giả làm bằng chứng.