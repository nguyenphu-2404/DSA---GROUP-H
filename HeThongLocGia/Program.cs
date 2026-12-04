using System;
using System.Collections.Generic;
using System.Diagnostics;
namespace EcommercePriceSystem
{
    class Program
    {
        // Hàm khởi tạo dữ liệu ngẫu nhiên với count là số lượng muốn tạo.
        static List<Product> GenerateData (int count)
        {
            // Tạo mảng rỗng để chứa sản phẩm.
            List<Product> P = new List<Product>(count);
            // Khởi tạo random dữ liệu.
            Random rnd = new Random();
            // Khởi tạo 2 mảng chứa giá và các đánh giá tiêu chuẩn.
            double[] price_p = {50000, 100000, 150000, 200000, 250000, 300000, 350000, 400000, 450000, 500000};
            double[] rate_p = {4.0, 4.1, 4.2, 4.3, 4.4, 4.5, 4.6, 4.7, 4.8, 4.9, 5.0};
            // Khởi tạo vòng lặp để đưa các thuộc tính của sản phẩm vào trong mảng
            for (int i = 0 ; i < count ; i++)
            {
                // D5 để cho có 5 khoảng trống. VD: SP00001
                string id = "SP" + (i+1).ToString("D5");
                // Gán sản phẩm và chỉ số.
                string name = "Sản phẩm " + (i+1);
                // Lấy ngẫu nhiên 1 giá trong price_p gán vào cho biến price
                double price = price_p[rnd.Next(price_p.Length)];
                // Lấy ngẫu nhiên 1 đánh giá trong rating_p gán vào cho biến rating
                double rating = rate_p[rnd.Next(rate_p.Length)];
                // Thêm toàn bộ những thuộc tính phía trên vào phần tử thứ i của sản phẩm trong P.
                P.Add(new Product(id, name, price, rating)); 
            }
            // Sử dụng nguyên lý của Fisher-Yates để xáo trộn dữ liệu.
            // Sở dĩ phải có bước xáo trộn dữ liệu là vì khi khởi tạo dữ liệu và đưa vào mảng P,
            // Dữ liệu có thể bị quá khớp và xếp theo 1 quy luật nào đó làm cho việc thêm các phần tử vào
            // BST sẽ bị chia không đều, chẳng hạn như trường hợp sắp xếp từ bé đến lớn thì khi xếp vào BST,
            // nó sẽ bị tuột xuống 1 nhánh duy nhất. Lúc này độ phức tạp thay vì phải là O(log N) thì sẽ
            // trở thành O(n) - tốn nhiều thời gian để chạy hơn.

            /// Fisher-Yates hoạt động như sau: 
            /// 1. Đi lùi từ phần tử cuối cùng về phần tử đầu tiên
            /// 2. Tại mỗi vị trí hiện tại i, bốc ngẫu nhiên vị trí j nằm từ đầu mảng đến i (tức là 0 ≤ j < i)
            /// 3. Tráo đổi vị trí j và i cho nhau.
            for (int i = P.Count - 1; i > 0; i--)
            {
                // Cho j là số ngẫu nhiên nhận giá trị từ 0 đến i.
                int j = rnd.Next(i+1);
                // Tiến hành hoán đổi vị trí của các phần tử.
                // Để hoán đổi thì phải cùng kiểu dữ liệu là Product mới đổi được!
                Product temp = P[i];
                P[i] = P[j];
                P[j] = temp;
            }
            return P;
        }
        static void Main (string[] args)
        {
            // Khởi tạo List để chứa dữ liệu về các sản phẩm đã khởi tạo
            List<Product> RawData = new List<Product>();

            // Giao diện người dùng ban đầu.
            while (true)
            {
                System.Console.WriteLine(" === HỆ THỐNG LỌC & XẾP HẠNG ĐÁNH GIÁ SẢN PHẨM ===");
                System.Console.WriteLine("1. Nạp dữ liệu giả lập (1000000 sản phẩm) ");
                System.Console.WriteLine("2. Lọc khoảng giá và Xếp hạng");
                System.Console.WriteLine("3. Chạy Benchmark kiểm chứng tốc độ thực thi");
                System.Console.WriteLine("0. Thoát chương trình");
                System.Console.Write("Chọn chức năng: ");
                string choice = Console.ReadLine();

                if (choice == "0")
                {
                    System.Console.WriteLine("Hẹn gặp lại!!");
                    break;
                }
                // Điều hướng các chức năng.
                switch (choice)
                {
                    case "1":
                        RawData = GenerateData(1000000);
                        // Kiểm tra lại xem đã đủ số lượng sản phẩm như đã khởi tạo chưa!
                        System.Console.WriteLine($"Đã khởi tạo {RawData.Count} sản phẩm!!");
                        break;
                    case "2": // Đợi 2 ông code xong thì tui sẽ code tiếp phần này!!!
                        System.Console.WriteLine("Đang kết nối tính năng lọc giá và xếp hạng đánh giá ....");
                        break;
                    case "3":
                        // Kiểm tra xem bên trong đã có dữ liệu chưa mới chạy case 3 để test được.
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Chưa có dữ liệu được nạp! Vui lòng quay lại nhấn phím 1 để tạo dữ liệu!");
                            break;
                        }
                        // Khởi tạo đồng hồ bấm giờ
                        Stopwatch sw = Stopwatch.StartNew();
                        // TODO: Gọi hàm BST lọc khoảng giá ở đây.
                        // TODO: Gọi hàm sắp xếp MergeSort ở đây.

                        //Dừng đồng hồ sau khi thuật toán chạy xong.
                        sw.Stop();
                        // Dùng thuộc tính sau để lấy số ms mà hệ thống vừa tiêu tốn.
                        System.Console.WriteLine($"Thời gian thực thi: {sw.ElapsedMilliseconds} ms ");
                        break;
                    default:
                        System.Console.WriteLine("Không có chức năng mà bạn chọn! Vui lòng chọn lại!");
                        break;
                }
            }
        }
    }
}
