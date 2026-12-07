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
            ProductBST bst = new ProductBST();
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
                        // Reset lại cây mới trước khi nạp dữ liệu
                        bst = new ProductBST();
                        foreach(Product item in RawData)
                        {
                            bst.Insert(item);
                        }
                        // Kiểm tra lại xem đã đủ số lượng sản phẩm như đã khởi tạo chưa.
                        System.Console.WriteLine($"Đã khởi tạo {RawData.Count} sản phẩm!!");
                        System.Console.WriteLine($"Cây BST đã dựng xong: {bst.NodeCount} nút mức giá | Chiều cao cây: {bst.Height()}");                        
                        break;
                    case "2": 
                        // Kiểm tra nếu người dùng chưa nạp dữ liệu
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Dữ liệu chưa được nạp! Vui lòng nhấn phím 1 trước!");
                            break;
                        }

                        // Cho người dùng nhập giá thấp nhất
                        System.Console.WriteLine("Nhập giá thấp nhất (min): ");
                        if (!double.TryParse(Console.ReadLine(), out double minPrice))
                        {
                            System.Console.WriteLine("Giá nhập không hợp lệ!");
                            break;
                        }

                        // Cho người dùng nhập giá cao nhất
                        System.Console.WriteLine("Nhập giá cao nhất (max): ");
                        if (!double.TryParse(Console.ReadLine(), out double maxPrice))
                        {
                            System.Console.WriteLine("Giá nhập không hợp lệ!");
                            break;
                        }

                        // Lọc bằng thuật toán BST và tự động xếp giá tăng dần
                        List<Product> filtered = bst.RangeSearch(minPrice, maxPrice);

                        // Sắp xếp bằng MergeSort (Rating giảm dần, nếu trùng rating xếp theo giá tăng dần)
                        ProductSorter.MergeSort (filtered);

                        // In ra màn hình của người dùng.

                        // Cái này dùng để giới hạn lại số lượng thông tin sản phẩm được in ra. Nếu như có 300000 sản
                        // phẩm mà in hết ra màn hình thì lại ngốn tài nguyên, nên lấy min là 15 sản phẩm in ra tượng trưng
                        // thôi! Nếu bé hơn 15 thì in ra sô lượng bé hơn.
                        int display_limit = Math.Min(15, filtered.Count); 
                        for (int i = 0; i < display_limit; i++)
                        {
                            // Tự động gọi cái override ToString() trong file Product.cs
                            System.Console.WriteLine(filtered [i]);
                        }
                        // if này để thông báo cho người dùng còn lại bao nhiêu sản phẩm chưa được in ra màn hình
                        // Nếu trong trường hợp số sản phẩm nhiều hơn 15.
                        if (filtered.Count > display_limit)
                        {
                           System.Console.WriteLine($" ... (và {filtered.Count - display_limit} sản phẩm khác!) "); 
                        }
                        break;
                    case "3":
                        // Kiểm tra xem bên trong đã có dữ liệu chưa mới chạy case 3 để test được.
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Chưa có dữ liệu được nạp! Vui lòng quay lại nhấn phím 1 để tạo dữ liệu!");
                            break;
                        }
                        // Lấy khoảng giá từ 150k - 350k để test/
                        double testMin = 150000;
                        double testMax = 350000;

                        // TEST 1: Dùng BST + MergeSort
                        Stopwatch sw = Stopwatch.StartNew();
                        List<Product> bstResult = bst.RangeSearch(testMin, testMax);
                        ProductSorter.MergeSort(bstResult);
                        sw.Stop();
                        double bstTime = sw.Elapsed.TotalMilliseconds;

                        // TEST 2: Dùng LinearFilter + MergeSort
                        sw.Restart();
                        List<Product> linearResult = ProductSorter.LinearFilter(RawData, testMin, testMax);
                        ProductSorter.MergeSort(linearResult);
                        sw.Stop();
                        double linearTime = sw.Elapsed.TotalMilliseconds;

                        // 
                        Console.WriteLine($"=== KẾT QUẢ BENCHMARK (Khoảng giá {testMin:N0} - {testMax:N0}) ===");
                        Console.WriteLine($"1. BST + MergeSort: {bstTime:F4} ms (Tìm thấy {bstResult.Count} SP)");
                        Console.WriteLine($"2. LinearFilter + MergeSort: {linearTime:F4} ms (Tìm thấy {linearResult.Count} SP)");
                        if (bstTime > 0)
                        {
                            Console.WriteLine($" => BST nhanh hơn gấp {linearTime / bstTime:F2} lần!");
                        }
                        break;
                    default:
                        System.Console.WriteLine("Không có chức năng mà bạn chọn! Vui lòng chọn lại!");
                        break;
                }
            }
        }
    }
}
