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
            Id = id;
            Name = name;
            Price = price;
            Rating = rating;
        }
    // Hàm này nhằm báo với hệ thống C# là sử dụng hàm này "đè lên" thay vì ToString() mặc định của 
    // C# sẽ không in ra kết quả là tên class. Dùng để in các thuộc tính của sản phẩm.
    public override string ToString()
        {
            return $"[{Id,-7}] {Name, -20} | Giá: {Price, 10:NO}đ | Đánh giá: {Rating:F1}*";
        }
    }
}