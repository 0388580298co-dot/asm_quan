# FashionStore — Clothing Store & UI Test Automation

Bài tập xây dựng website bán quần áo FashionStore và kiểm thử giao diện tự động bằng C#/.NET 8, NUnit 4, Selenium WebDriver 4.

## 1. Chức năng website

- Giao diện cửa hàng thời trang responsive cho desktop, tablet và mobile.
- 40 sản phẩm mẫu thuộc 4 nhóm: Áo, Quần, Váy, Phụ kiện.
- Tìm kiếm theo tên; lọc danh mục; sắp xếp theo giá và tên.
- Danh sách yêu thích; lọc riêng các sản phẩm đã yêu thích.
- Giỏ hàng: thêm sản phẩm, tăng/giảm số lượng, xóa sản phẩm, tính tổng tiền.
- Lưu giỏ hàng và danh sách yêu thích bằng LocalStorage.
- Tính điều kiện miễn phí vận chuyển từ 599.000₫.
- Form đặt hàng có kiểm tra dữ liệu và lưu đơn hàng demo vào LocalStorage.
- Thông báo thao tác, trạng thái giỏ hàng trống và giao diện tối ưu cho màn hình nhỏ.

## 2. Công nghệ

- Frontend: HTML5, CSS3, JavaScript thuần.
- Test: C# / .NET 8, NUnit 4, Selenium WebDriver 4.
- Pattern: Page Object Model.
- CI: GitHub Actions, Chrome Headless, TRX test report.

## 3. Cấu trúc dự án

```text
FashionStore.Web/
  index.html
  styles.css
  app.js
FashionStore.Tests/
  Configuration/
  Infrastructure/
  Pages/
  Tests/
docs/
.github/workflows/tests.yml
FashionStore.sln
```

## 4. Cách chạy website

1. Clone hoặc tải repository.
2. Mở thư mục `FashionStore.Web`.
3. Mở file `index.html` bằng Chrome hoặc Edge.
4. Có kết nối Internet để tải ảnh sản phẩm và Google Fonts; các chức năng giỏ hàng vẫn chạy ở trình duyệt.

Không cần database hoặc API key. Đây là frontend demo: chưa có máy chủ xử lý đơn hàng, đăng nhập thật, quản lý kho hoặc cổng thanh toán.

## 5. Chạy kiểm thử tự động

Yêu cầu .NET SDK 8 và Google Chrome.

Mở terminal tại thư mục gốc repository:

```bash
dotnet restore FashionStore.sln
dotnet build FashionStore.sln
dotnet test FashionStore.Tests/FashionStore.Tests.csproj
```

Mặc định Chrome chạy headless. Để xem trình duyệt khi chạy test, đặt biến môi trường `TestSettings__Headless=false`.

Xuất kết quả TRX:

```bash
dotnet test FashionStore.Tests/FashionStore.Tests.csproj --logger "trx;LogFileName=fashionstore-tests.trx"
```

GitHub Actions tự động restore, build, chạy test và lưu TRX artifact mỗi khi push lên nhánh main.

## 6. Sinh viên

- Họ và tên: Phạm Hồ Nhất Trung
- Mã sinh viên: PD12911
- Lớp: DS21301

## 7. Lưu ý học thuật

Chỉ ghi nhận test PASS/FAIL theo kết quả thực tế trong Test Explorer, file TRX hoặc GitHub Actions. Không sử dụng ảnh minh họa giả làm bằng chứng.
