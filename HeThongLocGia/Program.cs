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

            // CẢI TIẾN DỮ LIỆU THỰC NGHIỆM
            // Code cũ: dùng 10 mức giá cố định -> 1.000.000 SP bị dồn quá nhiều vào 10 nút (~100.000 SP/nút)
            // gây lệch (bias) và giảm hiệu quả tỉa nhánh.
            // Cải tiến: Mở rộng nút ra và trải dài mức giá từ 10.000đ - 5.000.000đ (bước nhảy 1.000đ, tối đa
            // 4.991 mức giá) sát với phân khúc mua sắm thực tế trên sàn TMĐT.
            // double[] price_p = {50000, 100000, 150000, 200000, 250000, 300000, 350000, 400000, 450000, 500000};

            // Khởi tạo các mức độ đánh giá sản phẩm
            double[] rate_p = {4.0, 4.1, 4.2, 4.3, 4.4, 4.5, 4.6, 4.7, 4.8, 4.9, 5.0};

            // Tổng quát hoá ID thành Dn theo số lượng count (VD: 15 -> D2 ; 10000 -> D5)
            int digits = Math.Max(1, count.ToString().Length);
            string IDformat = "D" + digits;

            // Khởi tạo vòng lặp để đưa các thuộc tính của sản phẩm vào trong mảng
            for (int i = 0 ; i < count ; i++)
            {
                // Dn để cho có n khoảng trống. VD: SP00001 -> D5
                string id = "SP" + (i+1).ToString(IDformat);
                // Gán sản phẩm và chỉ số.
                string name = "Sản phẩm " + (i+1);
                // Code cũ: Lấy ngẫu nhiên 1 giá trong 10 mức giá cố định price_p
                // double price = price_p[rnd.Next(price_p.Length)];
                // Code mới: Sinh ngẫu nhiên mức giá từ 10.000đ đến 5.000.000đ (step 1.000đ -> tối đa 4.991 nút)
                double price = rnd.Next(10, 5001) * 1000.0;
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
        // Hàm khởi tạo 15 sản phẩm mặc định khi vừa mở chương trình (dùng cho case 1 -> case 6)
        // Cung cấp cho người dùng dữ liệu để xem, thêm, sửa, xoá và lọc mà không cần phải nạp thủ công dữ liệu
        static void InitSampleData(List<Product> rawData, ProductBST bst)
        {
            // Khởi tạo danh sách chứa 15 sản phẩm mẫu cố định.
            List<Product> samples = new List<Product>
            {
                new Product("SP01", "Chuột M1", 150000, 5.0),
                new Product("SP02", "Chuột M2", 250000, 4.9),
                new Product("SP03", "Chuột M3", 320000, 4.5),
                new Product("SP04", "Chuột M4", 450000, 4.9),
                new Product("SP05", "Chuột M5", 800000, 5.0),
                new Product("SP06", "Bàn phím cơ K1", 300000, 4.8),
                new Product("SP07", "Bàn phím cơ K2", 300000, 4.6),
                new Product("SP08", "Tai nghe H1", 180000, 4.3),
                new Product("SP09", "Tai nghe H2", 420000, 4.8),
                new Product("SP10", "Lót chuột P1", 120000, 4.7),
                new Product("SP11", "Webcam W1", 550000, 4.4),
                new Product("SP12", "Loa mini S1", 250000, 4.9),
                new Product("SP13", "Hub USB-C U1", 380000, 4.2),
                new Product("SP14", "Giá đỡ Laptop L1", 210000, 4.8),
                new Product("SP15", "Micro thu âm M6", 690000, 4.6)
            };
            // Duyệt qua từng sản phẩm mẫu và đưa chúng vào rawData và bst
            // rawData: lưu danh sách gốc để hiển thị và chạy đối chứng tuyến tính.
            // bst: gom nhóm sản phẩm theo từng mức giá trên cây tìm kiếm để lọc nhanh.
            // Cả hai đều có cùng kiểu dữ liệu Product nên khi sửa hoặc xoá sẽ đồng bộ được.
            foreach(Product item in samples)
            {
                rawData.Add(item);
                bst.Insert(item);
            }
        }
        static void Main (string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Khởi tạo List để chứa dữ liệu về các sản phẩm đã khởi tạo
            List<Product> RawData = new List<Product>();
            ProductBST bst = new ProductBST();
            
            // Gọi hàm nạp 15 sản phẩm mẫu vào RawData và cây bst khi vừa mở chương trình.
            InitSampleData(RawData, bst);

            // Giao diện người dùng ban đầu.
            while (true)
            {
                // In tiêu đề và danh sách 7 chức năng của chương trình:
                // Case 1 - 6: Thao tác trực tiếp trên tập dữ liệu mẫu nhỏ (15 sản phẩm) để quan sát các
                // thao tác thêm, sửa, xoá, lọc và kiểm tra các trường hợp biên.
                // Case 7: Tạo 1.000.000 sản phẩm để đo tốc độ thực tế của BST + MergeSort.
                Console.WriteLine("=== HỆ THỐNG LỌC & XẾP HẠNG ĐÁNH GIÁ SẢN PHẨM ===");
                Console.WriteLine("1. Hiển thị danh sách sản phẩm hiện có");
                Console.WriteLine("2. Thêm sản phẩm mới");
                Console.WriteLine("3. Cập nhật sản phẩm (theo ID)");
                Console.WriteLine("4. Xóa sản phẩm (theo ID)");
                Console.WriteLine("5. Lọc khoảng giá và Xếp hạng");
                Console.WriteLine("6. Đối chứng thuật toán trên tập dữ liệu hiện tại");
                Console.WriteLine("7. Chạy Benchmark dữ liệu lớn (1.000.000 sản phẩm)");
                Console.WriteLine("0. Thoát chương trình");
                Console.Write("Chọn chức năng: ");                
                string choice = Console.ReadLine() ?? "";

                if (choice == "0")
                {
                    System.Console.WriteLine("Hẹn gặp lại!!");
                    break;
                }
                // Điều hướng các chức năng.
                switch (choice)
                {
                    case "1":
                        // Kiểm tra xem danh sách hiện tại có bị trống không (đề phòng trường hợp xoá hết sản phẩm ở case 4)
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Danh sách hiện tại đang trống!");
                            break;
                        }
                        // In ra màn hình thông tin hiện tại của danh sách và cấu trúc cây BST hiện tại
                        System.Console.WriteLine($"DANH SÁCH SẢN PHẨM HIỆN CÓ: ({RawData.Count} sản phẩm | {bst.NodeCount} mức giá trên cây | Chiều cao cây: {bst.Height()}) ");

                        // Duyệt qua từng sản phẩm trong danh sách RawData để in ra màn hình.
                        for (int i = 0; i < RawData.Count; i++)
                        {
                            // Ở đây chương trình tự gọi hàm override ToString() trong Product.cs để in ra màn hình định dạng hiển thị đã được set up trước.
                            System.Console.WriteLine(RawData[i]);
                        }
                        break;

                    case "2": 
                        System.Console.WriteLine("==== THÊM SẢN PHẨM MỚI ====");

                        // 1.Nhập và kiểm tra ID của sản phẩm
                        System.Console.Write("Nhập ID sản phẩm (VD: SP01): ");

                        // Kiểm tra null hoặc không nhập gì
                        string newID = Console.ReadLine()?.Trim() ?? "";
                        if (string.IsNullOrEmpty(newID))
                        {
                            System.Console.WriteLine("ID sản phẩm không được để trống!");
                            break;
                        }

                        // Chuyển ID sang chữ in hoa.
                        newID = newID.ToUpper();

                        // Duyệt qua kiểm tra xem ID đã tồn tại trong RawData hay chưa.
                        bool IsDuplicateID = false;
                        foreach (Product item in RawData)
                        {
                            // Kiểm tra có trùng trong trường hợp người dùng nhập không in hoa (VD: sp01)
                            if(item.Id.ToUpper() == newID)
                            {
                                IsDuplicateID = true;
                                break;
                            }
                        }
                        if (IsDuplicateID)
                        {
                            System.Console.WriteLine($"Mã sản phẩm '{newID}' đã tồn tại! Vui lòng chọn mã khác.");
                            break;
                        }

                        // 2. Nhập và kiểm tra tên sản phẩm.
                        System.Console.Write("Nhập tên sản phẩm: ");
                        string newName = Console.ReadLine()?.Trim() ?? "";
                        if (string.IsNullOrEmpty(newName))
                        {
                            System.Console.WriteLine("Tên sản phẩm không được để trống!");
                            break;
                        }

                        // 3. Nhập giá bán
                        System.Console.Write("Nhập giá bán (VNĐ): ");
                        // Dùng TryParse để kiểm tra nếu người dùng nhập chữ.
                        if(!double.TryParse(Console.ReadLine(), out double newPrice))
                        {
                            Console.WriteLine("Giá nhập vào phải là một con số!");
                            break;
                        }

                        // 4. Nhập điểm đánh giá.
                        System.Console.Write("Nhập điểm đánh giá (0.0 - 5.0): ");
                        // Kiểm tra nếu người dùng nhập sai định dạng hoặc không khớp với khoảng được đưa ra.
                        if(!double.TryParse(Console.ReadLine(), out double newRating) || !(newRating >= 0 && newRating <= 5))
                        {
                            Console.WriteLine("Điểm đánh giá không hợp lệ (chỉ nhận từ 0.0 đến 5.0)!");
                            break;
                        }

                        // 5. Tạo đối tượng sản phẩm mới từ 4 thông tin vừa được nhập.
                        Product newProduct = new Product(newID, newName, newPrice, newRating);

                        // 6. Ghi nhận số lượng trên cây trước khi chèn để xem cây có chấp nhận hay không
                        // vì hàm Insert bên trong ProductBST sẽ tự từ chối nếu giá âm, NaN hoặc Infinity.
                        int CountBefore = bst.Count;
                        bst.Insert(newProduct);
                        
                        // Nếu như số lượng sản phẩm không tăng lên tức là cây đã từ chối việc thêm vào, hay nói
                        // cách khác là biến Count++ bên Insert không được chạy do đã return trước khi chạy đến đó vì
                        // đã vi phạm một trong 3 điều kiện nêu trên.
                        if(bst.Count == CountBefore)
                        {
                            System.Console.WriteLine("Thêm không thành công! Mức giá không hợp lệ (giá âm, NaN hoặc Infinity)!");
                            break;
                        }

                        // Chỉ khi vượt qua được if thì mới thêm vào danh sách RawData để hai luồng đồng bộ dữ liệu.
                        RawData.Add(newProduct);
                        System.Console.WriteLine($"Đã thêm thành công sản phẩm: {newProduct}");
                        break;

                    case "3":

                        System.Console.WriteLine("==== CẬP NHẬT SẢN PHẨM ====");
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Danh sách sản phẩm hiện đang trống!");
                            break;
                        }

                        // 1. Nhập mã ID sản phẩm cần sửa
                        System.Console.Write("Nhập ID sản phẩm cần cập nhật (VD: SP01): ");
                        string updateID = Console.ReadLine() ?? "";
                        if (string.IsNullOrEmpty(updateID))
                        {
                            System.Console.WriteLine("ID sản phẩm không được để trống!");
                            break;
                        }
                        updateID = updateID.Trim().ToUpper();

                        // 2. Tìm đối tượng Product tương ứng trong RawData
                        // Vì RawData và bst cùng hướng tới một đối tượng Product trong bộ nhớ nên chỉ cần tìm 1 lần
                        Product? targetUpdate = null;
                        foreach (Product item in RawData)
                        {
                            if (item.Id.ToUpper() == updateID)
                            {
                                targetUpdate = item;
                                break;
                            }
                        }

                        if (targetUpdate == null)
                        {
                            System.Console.WriteLine($"Không tìm thấy sản phẩm có mã '{updateID}'!");
                            break;
                        }

                        // In ra thông tin hiện tại.
                        System.Console.WriteLine($"Thông tin hiện tại: {targetUpdate}");

                        Console.WriteLine("(Nhấn Enter hoặc nhập khoảng trắng để giữ nguyên từng thông tin)");

                        // --- PHA 1: ĐỌC VÀ KIỂM TRA HỢP LỆ ĐỦ 3 TRƯỜNG TRƯỚC ---
                        Console.Write($"Tên mới [{targetUpdate.Name}]: ");
                        string updNameInput = Console.ReadLine() ?? "";
                        bool hasNewName = !string.IsNullOrWhiteSpace(updNameInput);
                        string finalName = hasNewName ? updNameInput.Trim() : targetUpdate.Name;

                        Console.Write($"Giá mới [{targetUpdate.Price:N0}đ]: ");
                        string updPriceInput = Console.ReadLine() ?? "";
                        bool hasNewPrice = !string.IsNullOrWhiteSpace(updPriceInput);
                        double finalPrice = targetUpdate.Price;
                        if (hasNewPrice)
                        {
                            if (!double.TryParse(updPriceInput.Trim(), out finalPrice) || !(finalPrice >= 0) || double.IsInfinity(finalPrice))
                            {
                                Console.WriteLine("Cập nhật thất bại! Mức giá không hợp lệ (giá âm, NaN hoặc Infinity). Dữ liệu cũ được giữ nguyên.");
                                break;
                            }
                        }

                        Console.Write($"Điểm đánh giá mới [{targetUpdate.Rating:F1}]: ");
                        string updRatingInput = Console.ReadLine() ?? "";
                        bool hasNewRating = !string.IsNullOrWhiteSpace(updRatingInput);
                        double finalRating = targetUpdate.Rating;
                        if (hasNewRating)
                        {
                            if (!double.TryParse(updRatingInput.Trim(), out finalRating) || !(finalRating >= 0 && finalRating <= 5))
                            {
                                Console.WriteLine("Cập nhật thất bại! Điểm đánh giá phải nằm trong đoạn [0.0, 5.0]. Dữ liệu cũ được giữ nguyên.");
                                break;
                            }
                        }

                        if (!hasNewName && !hasNewPrice && !hasNewRating)
                        {
                            Console.WriteLine("Không có trường nào thay đổi. Dữ liệu sản phẩm được giữ nguyên.");
                            break;
                        }

                        // --- PHA 2: HỢP LỆ HẾT MỚI ÁP DỤNG CẬP NHẬT ĐỒNG BỘ ---
                        if (hasNewPrice && finalPrice != targetUpdate.Price)
                        {
                            if (!bst.UpdatePrice(targetUpdate, finalPrice))
                            {
                                Console.WriteLine("Cập nhật giá trên cây BST không thành công! Dữ liệu cũ được giữ nguyên.");
                                break;
                            }
                        }

                        targetUpdate.Name = finalName;
                        targetUpdate.Rating = finalRating;
                        Console.WriteLine("Cập nhật sản phẩm thành công!");
                        Console.WriteLine($"Thông tin sau cập nhật: {targetUpdate}");
                        break;

                    case "4":
                        System.Console.WriteLine("==== XÓA SẢN PHẨM ====");
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Danh sách sản phẩm hiện đang trống!");
                            break;
                        }

                        // 1. Nhập ID sản phẩm cần xóa
                        System.Console.Write("Nhập ID sản phẩm cần xóa (VD: SP02): ");
                        string deleteId = Console.ReadLine() ?? "";
                        if (string.IsNullOrEmpty(deleteId))
                        {
                            System.Console.WriteLine("ID sản phẩm không được để trống!");
                            break;
                        }
                        deleteId = deleteId.Trim().ToUpper();

                        // 2. Tìm đối tượng Product cần xóa trong RawData
                        Product? targetDelete = null;
                        foreach (Product item in RawData)
                        {
                            if (item.Id.ToUpper() == deleteId)
                            {
                                targetDelete = item;
                                break;
                            }
                        }

                        if (targetDelete == null)
                        {
                            System.Console.WriteLine($"Không tìm thấy sản phẩm có mã '{deleteId}'!");
                            break;
                        }

                        // 3. Xóa đồng bộ trên cả hai cấu trúc lưu trữ:
                        // bst.Remove(targetDelete): gỡ đúng sản phẩm đó khỏi nút trên cây (VD: nếu nút có nhiều SP trùng giá
                        // như SP02 và SP12 cùng 250.000đ thì SP12 vẫn được giữ nguyên).
                        // RawData.Remove(targetDelete): xóa khỏi danh sách gốc để đồng bộ dữ liệu.
                        if (bst.Remove(targetDelete))
                        {
                            RawData.Remove(targetDelete);
                            System.Console.WriteLine($"Đã xóa thành công sản phẩm: {targetDelete}");
                        }
                        else
                        {
                            System.Console.WriteLine("Xóa không thành công! Không tìm thấy sản phẩm trên cây BST.");
                        }
                        break;
                    
                    case "5":
                        System.Console.WriteLine("==== LỌC KHOẢNG GIÁ VÀ XẾP HẠNG ====");
                        // Kiểm tra xem danh sách hiện tại có bị trống không trước khi lọc
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Danh sách sản phẩm hiện đang trống!");
                            break;
                        }

                        // 1. Nhập giá thấp nhất (min) và cao nhất (max)
                        // Không chặn điều kiện min > max ở bước nhập liệu này để người dùng
                        // có thể thử trực tiếp các ca biên (như min > max hoặc khoảng giá không có sản phẩm)
                        // và kiểm chứng hàm bst.RangeSearch tự trả về danh sách rỗng an toàn.
                        System.Console.Write("Nhập giá thấp nhất (min): ");
                        if (!double.TryParse(Console.ReadLine(), out double minPrice))
                        {
                            System.Console.WriteLine("Giá nhập vào phải là một con số!");
                            break;
                        }

                        System.Console.Write("Nhập giá cao nhất (max): ");
                        if (!double.TryParse(Console.ReadLine(), out double maxPrice))
                        {
                            System.Console.WriteLine("Giá nhập vào phải là một con số!");
                            break;
                        }

                        // 2. Lọc các sản phẩm nằm trong khoảng [minPrice, maxPrice] bằng cây tìm kiếm nhị phân BST
                        List<Product> filtered = bst.RangeSearch(minPrice, maxPrice);

                        // 3. Sắp xếp kết quả bằng MergeSort (Rating giảm dần, nếu trùng Rating thì giá tăng dần)
                        ProductSorter.MergeSort(filtered);

                        // 4. Hiển thị toàn bộ kết quả lọc được trên tập dữ liệu hiện tại
                        System.Console.WriteLine($"Tìm thấy {filtered.Count} sản phẩm trong khoảng [{minPrice:N0} - {maxPrice:N0}]:");
                        if (filtered.Count == 0)
                        {
                            System.Console.WriteLine("Không có sản phẩm nào phù hợp với khoảng giá này.");
                        }
                        else
                        {
                            for (int i = 0; i < filtered.Count; i++)
                            {
                                System.Console.WriteLine(filtered[i]);
                            }
                        }
                        break;

                    case "6":
                        System.Console.WriteLine("==== ĐỐI CHỨNG THUẬT TOÁN TRÊN TẬP DỮ LIỆU HIỆN TẠI ====");
                        if (RawData.Count == 0)
                        {
                            System.Console.WriteLine("Danh sách sản phẩm hiện đang trống!");
                            break;
                        }

                        // 1. Nhập khoảng giá để chạy đối chứng cả 2 luồng xử lý trên cùng tập dữ liệu nhỏ
                        System.Console.Write("Nhập giá thấp nhất (min): ");
                        if (!double.TryParse(Console.ReadLine(), out double checkMin))
                        {
                            System.Console.WriteLine("Giá nhập vào phải là một con số!");
                            break;
                        }

                        System.Console.Write("Nhập giá cao nhất (max): ");
                        if (!double.TryParse(Console.ReadLine(), out double checkMax))
                        {
                            System.Console.WriteLine("Giá nhập vào phải là một con số!");
                            break;
                        }

                        // 2. Chạy Luồng 1: Lọc bằng cây BST + Sắp xếp bằng MergeSort
                        Stopwatch swCheck = Stopwatch.StartNew();
                        List<Product> bstCheckResult = bst.RangeSearch(checkMin, checkMax);
                        ProductSorter.MergeSort(bstCheckResult);
                        swCheck.Stop();
                        double bstCheckTime = swCheck.Elapsed.TotalMilliseconds;

                        // 3. Chạy Luồng 2: Lọc tuyến tính LinearFilter + Sắp xếp chèn InsertionSort
                        swCheck.Restart();
                        List<Product> linearCheckResult = ProductSorter.LinearFilter(RawData, checkMin, checkMax);
                        ProductSorter.InsertionSort(linearCheckResult);
                        swCheck.Stop();
                        double linearCheckTime = swCheck.Elapsed.TotalMilliseconds;

                        // 4. Kiểm tra tính đồng nhất kết quả giữa hai luồng (số lượng và thứ tự từng sản phẩm)
                        bool sameCount = bstCheckResult.Count == linearCheckResult.Count;

                        var bstIds = new HashSet<string>();
                        foreach (var p in bstCheckResult) bstIds.Add(p.Id);

                        var linearIds = new HashSet<string>();
                        foreach (var p in linearCheckResult) linearIds.Add(p.Id);

                        bool sameProductSet = sameCount && bstIds.SetEquals(linearIds);
                        bool sameRatingOrder = sameCount;
                        bool sameExactOrder = sameCount;

                        if (sameCount)
                        {
                            for (int i = 0; i < bstCheckResult.Count; i++)
                            {
                                if (bstCheckResult[i].Rating != linearCheckResult[i].Rating)
                                    sameRatingOrder = false;
                                if (bstCheckResult[i].Id != linearCheckResult[i].Id)
                                    sameExactOrder = false;
                            }
                        }

                        Console.WriteLine("=== KẾT QUẢ ĐỐI CHỨNG ===");
                        // In danh sách sản phẩm lọc được từ luồng 1: BST + MergeSort
                        Console.WriteLine($"[Luồng 1: BST + MergeSort] Tìm thấy {bstCheckResult.Count} sản phẩm:");
                        if (bstCheckResult.Count == 0)
                        {
                            Console.WriteLine("  (Không có sản phẩm nào trong khoảng giá này)");
                        }
                        else
                        {
                            for (int i = 0; i < bstCheckResult.Count; i++)
                            {
                                // Tự động gọi override ToString() của Product để hiển thị đầy đủ ID, Tên, Giá, Rating
                                Console.WriteLine($"  {i + 1}. {bstCheckResult[i]}");
                            }
                        }

                        // In danh sách sản phẩm lọc được từ luồng 2: LinearFilter + InsertionSort
                        Console.WriteLine($"[Luồng 2: LinearFilter + InsertionSort] Tìm thấy {linearCheckResult.Count} sản phẩm:");
                        if (linearCheckResult.Count == 0)
                        {
                            Console.WriteLine("  (Không có sản phẩm nào trong khoảng giá này)");
                        }
                        else
                        {
                            for (int i = 0; i < linearCheckResult.Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {linearCheckResult[i]}");
                            }
                        }
                        if (sameProductSet && sameRatingOrder)
                        {
                            Console.WriteLine($"[KHỚP 100%] Tập sản phẩm ({bstCheckResult.Count} SP) và thứ tự điểm Rating giảm dần hoàn toàn trùng khớp.");
                            if (sameExactOrder)
                            {
                                Console.WriteLine("[KHỚP 100%] Thứ tự ID từng vị trí trùng khớp tuyệt đối.");
                            }
                            else
                            {
                                Console.WriteLine("[LƯU Ý] Khác thứ tự ID ở nhóm sản phẩm đồng hạng Rating:");
                                Console.WriteLine("        - BST + MergeSort: xếp giá tăng dần (đúng nghiệp vụ).");
                                Console.WriteLine("        - LinearFilter + InsertionSort: giữ thứ tự gốc trong RawData (không sắp giá trước).");
                            }
                        }
                        else
                        {
                            Console.WriteLine("[CÓ SAI LỆCH] Tập sản phẩm hoặc thứ tự điểm Rating giữa hai luồng không khớp!");
                        }
                        break;
                    
                    case "7":
                        System.Console.WriteLine("==== CHẠY BENCHMARK DỮ LIỆU LỚN (1.000.000 SẢN PHẨM) ====");

                        // 1. Khởi tạo hai biến cục bộ riêng biệt (bigRawData và bigBst) chỉ dùng trong case 7.
                        // Làm vậy để tách biệt hoàn toàn với RawData và bst ở bên ngoài, tránh làm mất
                        // danh sách 15 sản phẩm mẫu của các case 1 -> 6 sau khi chạy xong Benchmark.
                        List<Product> bigRawData = GenerateData(1000000);
                        ProductBST bigBst = new ProductBST();

                        foreach (Product item in bigRawData)
                        {
                            bigBst.Insert(item);
                        }

                        System.Console.WriteLine($"Đã tạo thành công {bigRawData.Count:N0} sản phẩm!");
                        System.Console.WriteLine($"Cây BST đã dựng xong: {bigBst.NodeCount:N0} nút mức giá | Chiều cao cây: {bigBst.Height()}");

                        // 2. Nhập khoảng giá [min, max] và kiểm tra ràng buộc biên
                        System.Console.Write("Nhập giá thấp nhất (min): ");
                        if (!double.TryParse(Console.ReadLine(), out double benchMin))
                        {
                            System.Console.WriteLine("Giá nhập vào phải là một con số!");
                            break;
                        }

                        System.Console.Write("Nhập giá cao nhất (max): ");
                        if (!double.TryParse(Console.ReadLine(), out double benchMax))
                        {
                            System.Console.WriteLine("Giá nhập vào phải là một con số!");
                            break;
                        }

                        // Chặn đồng thời giá âm, NaN và ±Infinity trước khi chạy Benchmark
                        if (!(benchMin >= 0) || !(benchMax >= 0) || double.IsInfinity(benchMin) || double.IsInfinity(benchMax))
                        {
                            System.Console.WriteLine("Khoảng giá không hợp lệ! Giá phải là số thực hữu hạn không âm (không nhận giá âm, NaN hoặc Infinity).");
                            break;
                        }

                        if (benchMin > benchMax)
                        {
                            System.Console.WriteLine("Giá thấp nhất (min) không được lớn hơn giá cao nhất (max)!");
                            break;
                        }

                        // 3. Chạy nháp (JIT Warm-up) trên mẫu nhỏ để .NET biên dịch sẵn cả 4 hàm,
                        // giúp luồng chạy trước không phải gánh thêm độ trễ khởi động lần đầu.
                        bigBst.RangeSearch(benchMin, benchMax);
                        ProductSorter.LinearFilter(bigRawData, benchMin, benchMax);
                        List<Product> warmUpSample = new List<Product> { bigRawData[0], bigRawData[1] };
                        ProductSorter.MergeSort(new List<Product>(warmUpSample));
                        ProductSorter.InsertionSort(new List<Product>(warmUpSample));

                        // 4. Đo luồng tối ưu: BST (RangeSearch) + MergeSort 
                        Stopwatch sw = Stopwatch.StartNew();
                        List<Product> bstResult = bigBst.RangeSearch(benchMin, benchMax);
                        sw.Stop();
                        double bstFilterTime = sw.Elapsed.TotalMilliseconds;

                        sw.Restart();
                        ProductSorter.MergeSort(bstResult);
                        sw.Stop();
                        double bstSortTime = sw.Elapsed.TotalMilliseconds;

                        // 5. Đo luồng cơ sở (Baseline): LinearFilter + InsertionSort 
                        sw.Restart();
                        List<Product> linearResult = ProductSorter.LinearFilter(bigRawData, benchMin, benchMax);
                        sw.Stop();
                        double linearFilterTime = sw.Elapsed.TotalMilliseconds;

                        sw.Restart();
                        ProductSorter.InsertionSort(linearResult);
                        sw.Stop();
                        double linearSortTime = sw.Elapsed.TotalMilliseconds;

                        // 6. Xuất bảng đối chứng chi tiết từng công đoạn
                        double totalBst = bstFilterTime + bstSortTime;
                        double totalLinear = linearFilterTime + linearSortTime;

                        System.Console.WriteLine($"==== KẾT QUẢ BENCHMARK (Khoảng giá {benchMin:N0} - {benchMax:N0}) ====");
                        System.Console.WriteLine($"[1. Bước Lọc]     BST: {bstFilterTime:F4} ms | Linear: {linearFilterTime:F4} ms (Khớp {bstResult.Count:N0} SP)");
                        if (bstFilterTime > 0)
                        {
                            System.Console.WriteLine($"   => Riêng bước Lọc: BST nhanh hơn gấp {linearFilterTime / bstFilterTime:F2} lần!");
                        }

                        System.Console.WriteLine($"[2. Bước Sắp xếp] MergeSort: {bstSortTime:F4} ms | InsertionSort: {linearSortTime:F4} ms");
                        if (bstSortTime > 0)
                        {
                            System.Console.WriteLine($"   => Riêng bước Sắp xếp: MergeSort nhanh hơn gấp {linearSortTime / bstSortTime:F2} lần!");
                        }

                        System.Console.WriteLine($"[3. Tổng cộng]    BST + MergeSort: {totalBst:F4} ms | Linear + InsertionSort: {totalLinear:F4} ms");
                        if (totalBst > 0)
                        {
                            System.Console.WriteLine($"   => Toàn quy trình: Kiến trúc tối ưu nhanh hơn gấp {totalLinear / totalBst:F2} lần!");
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
