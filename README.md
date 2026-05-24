# PhoneHub ASP.NET Core MVC

Website mô phỏng layout thương mại điện tử kiểu CellphoneS bằng ASP.NET Core MVC.

## Chức năng

- Trang chủ catalog với danh mục, banner, deal hot và lưới sản phẩm.
- Tìm kiếm, lọc theo danh mục/thương hiệu, sắp xếp theo giá hoặc mới nhất.
- Chi tiết sản phẩm và giỏ hàng cơ bản bằng session.
- Đăng ký, đăng nhập, đăng xuất bằng cookie authentication.
- Quản trị sản phẩm: thêm, sửa, xóa, xem danh sách.
- Dữ liệu JSON trong `App_Data/products.json` và `App_Data/users.json`.

## Tài khoản admin mẫu

- Email: `admin@phonehub.local`
- Mật khẩu: `Admin@123`

## Chạy project

Cần cài .NET 8 SDK. Sau đó chạy:

```powershell
dotnet restore
dotnet run
```

Mở URL được in ra trong terminal, thường là `https://localhost:5001` hoặc `http://localhost:5000`.
