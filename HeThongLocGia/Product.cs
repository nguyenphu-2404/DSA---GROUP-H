using System;
namespace EcommercePriceSystem
{
    public class Product
    {
            // Khởi tạo các thuộc tính để nhận diện sản phẩm.
            public string Id {get; set;}
            public string Name {get; set;}
            public double Price {get; set;}
            public double Rating {get; set;}
    // Hàm khởi tạo các giá trị của các thuộc tính của sản phẩm
    public Product(string id, string name, double price, double rating)
        {
            // Ngăn chặn trường hợp giá âm hoặc bị lỗi số thực (NaN)
            // if(price < 0 || double.IsNaN(price) || double.IsInfinity(price))
            // {
            //     throw new ArgumentException("Giá sản phẩm không hợp lệ (Không được âm hoặc NaN)!");
            // } 
            // Phần này nhóm em định sẽ xử lý giá âm và NaN ở đây tuy nhiên sau khi xem xét lại thì nhóm quyết định
            // sẽ thêm vào phần xử lý này vào bên file ProductBST ở phần đầu vào Insert để chặn luôn ở đó!!!

            Id = id;
            Name = name;
            Price = price;
            Rating = rating;
        }
    // Hàm này nhằm báo với hệ thống C# là sử dụng hàm này "đè lên" thay vì ToString() mặc định của 
    // C# sẽ không in ra kết quả là tên class. Dùng để in các thuộc tính của sản phẩm.
    public override string ToString()
        {
            // Nhóm cải thiện từ {Id,-7} thành -9 để khắc phục lỗi lệch cột khi cho sản phẩm chạy tới D7.
            // Đồng thời sửa từ NO -> N0
            return $"[{Id,-9}] {Name, -20} | Giá: {Price, 10:N0}đ | Đánh giá: {Rating:F1}*";
        }
    }
}