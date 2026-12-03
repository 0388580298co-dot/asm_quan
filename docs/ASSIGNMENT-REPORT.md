# BÁO CÁO ASSIGNMENT — WEBSITE BÁN QUẦN ÁO FASHIONSTORE

## 1. Thông tin sinh viên

- Họ và tên: Phạm Hồ Nhất Trung
- Mã sinh viên: PD12911
- Lớp: DS21301

## 2. Mục tiêu

Xây dựng một website bán quần áo mẫu có giao diện thân thiện, các thao tác mua sắm cơ bản và bộ kiểm thử giao diện tự động. Công nghệ kiểm thử sử dụng C#/.NET 8, NUnit 4 và Selenium WebDriver 4.

## 3. Phân tích chức năng

Website có 40 sản phẩm mẫu, chia thành 4 danh mục: Áo, Quần, Váy và Phụ kiện.

Các chức năng chính:
- Hiển thị danh sách sản phẩm và ảnh minh họa.
- Tìm kiếm sản phẩm theo tên.
- Lọc theo danh mục và sắp xếp theo giá/tên.
- Thêm, bỏ yêu thích và lọc danh sách yêu thích.
- Thêm sản phẩm vào giỏ, tăng/giảm số lượng, xóa sản phẩm.
- Tự động tính tổng tiền và thông báo điều kiện miễn phí vận chuyển.
- Nhập thông tin giao hàng, kiểm tra dữ liệu và mô phỏng tạo đơn hàng.
- Lưu giỏ hàng, yêu thích và đơn hàng demo trong LocalStorage.

## 4. Công nghệ và kiến trúc

- HTML5: cấu trúc nội dung.
- CSS3: bố cục, responsive và hiệu ứng.
- JavaScript: xử lý tìm kiếm, lọc, giỏ hàng, yêu thích và checkout.
- C#/.NET 8: viết mã kiểm thử tự động.
- NUnit 4: tổ chức và thực thi test case.
- Selenium WebDriver 4: điều khiển Chrome.
- Page Object Model: tách locator và thao tác trang khỏi test case.
- GitHub Actions: tự động build và chạy kiểm thử.

## 5. Danh sách kiểm thử

1. Smoke test: trang chủ tải và hiển thị đủ 40 sản phẩm.
2. Search: tìm kiếm sản phẩm Linen.
3. Category filter: lọc danh mục Áo.
4. Cart: thêm sản phẩm và kiểm tra tổng tiền.
5. Cart quantity: tăng số lượng và xóa sản phẩm.
6. Checkout: nhập dữ liệu hợp lệ và hoàn tất đơn demo.
7. Empty cart: không cho phép thanh toán khi giỏ trống.
8. Wishlist: thêm yêu thích và lọc sản phẩm yêu thích.

## 6. Cách chạy

Mở website bằng cách mở `FashionStore.Web/index.html` trong Chrome.

Chạy test tại thư mục gốc:

```bash
dotnet restore FashionStore.sln
dotnet build FashionStore.sln
dotnet test FashionStore.Tests/FashionStore.Tests.csproj
```

## 7. Giới hạn và hướng phát triển

Đây là website frontend phục vụ bài tập và kiểm thử giao diện. Đơn hàng chỉ được lưu ở LocalStorage trên trình duyệt hiện tại; website chưa có backend, database, đăng nhập người dùng, quản trị viên, quản lý tồn kho đồng bộ hoặc thanh toán trực tuyến. Có thể phát triển tiếp bằng ASP.NET Core Web API/MVC, SQL Server, xác thực và phân quyền.

## 8. Bằng chứng kiểm thử

Bổ sung ảnh chụp Test Explorer, file TRX và đường dẫn GitHub Actions sau khi chạy thành công. Không ghi kết quả kiểm thử chưa được thực thi.
