# Báo cáo Assignment — Kiểm thử website bán quần áo

## Mục tiêu
Xây dựng website FashionStore và bộ kiểm thử tự động bằng C#/.NET 8, NUnit 4, Selenium WebDriver 4.

## Chức năng
- Danh mục 8 sản phẩm: áo, quần, váy, phụ kiện.
- Tìm kiếm, lọc danh mục, sắp xếp giá.
- Giỏ hàng, thêm sản phẩm, tính tổng, xóa sản phẩm.
- Form checkout với kiểm tra tên, email, số điện thoại và địa chỉ.

## Kiến trúc kiểm thử
Website HTML/CSS/JavaScript độc lập; Selenium Page Object Model; NUnit test fixture; Chrome Headless; GitHub Actions.

## Bộ test
Smoke test, tìm kiếm, lọc danh mục, thêm giỏ, checkout hợp lệ và chặn checkout khi giỏ trống.

## Cách chạy
Chạy từ thư mục gốc: dotnet restore FashionStore.sln; dotnet build FashionStore.sln; dotnet test FashionStore.Tests/FashionStore.Tests.csproj.

## Bằng chứng
Bổ sung ảnh chạy test, file TRX và link GitHub Actions sau khi thực thi thực tế. Không ghi kết quả giả.

## Giới hạn
Đây là demo frontend; chưa có database, backend, tài khoản, tồn kho thực tế hay cổng thanh toán.