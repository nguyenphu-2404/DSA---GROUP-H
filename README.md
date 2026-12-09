# Hệ thống Lọc khoảng giá và Xếp hạng đánh giá Sản phẩm (`EcommercePriceSystem`)

Đồ án môn học **Cấu trúc dữ liệu & Giải thuật** — **Nhóm H** (3 thành viên: Trần Đăng Khôi, Duy Linh, Phan Phú).

## 1. Giới thiệu dự án

### 1.1. Bối cảnh và mục tiêu
Trên các sàn thương mại điện tử, người dùng thường xuyên lọc sản phẩm trong một khoảng ngân sách `[minPrice, maxPrice]` và yêu cầu sắp xếp kết quả theo điểm đánh giá (`Rating`) từ cao xuống thấp. Khi dữ liệu lên tới hàng triệu sản phẩm, cách duyệt tuần tự toàn bộ danh sách kết hợp các thuật toán sắp xếp cơ bản sẽ gây độ trễ lớn.

Dự án này xây dựng một ứng dụng Console bằng ngôn ngữ C# nhằm:
1. Tổ chức dữ liệu sản phẩm theo giá bán bằng **Cây tìm kiếm nhị phân (`ProductBST`)**, gom các sản phẩm trùng giá vào cùng một nút để giảm số lượng nút trên cây và hỗ trợ cắt nhánh nhanh khi truy vấn khoảng giá.
2. Kết hợp **Thuật toán Sắp xếp trộn (`MergeSort`)** giữ tính ổn định để xếp hạng các sản phẩm sau khi lọc theo tiêu chí `Rating` giảm dần (nếu trùng điểm đánh giá thì giữ nguyên thứ tự giá tăng dần từ cây BST).
3. Thực nghiệm đo lường và so sánh hiệu năng trên tập **1.000.000 sản phẩm** giữa **luồng tối ưu (`BST + MergeSort`)** và **luồng cơ sở (`LinearFilter + InsertionSort`)**.

### 1.2. Kiến trúc hệ thống và cấu trúc thư mục

```text
HeThongLocGia/
├── HeThongLocGia.csproj     # Cấu hình dự án .NET (net8.0)
├── HeThongLocGia.slnx       # Solution file
├── Product.cs               # Lớp mô hình thực thể Sản phẩm
├── ProductBST.cs            # Cấu trúc Cây tìm kiếm nhị phân theo mức giá & các thao tác CRUD
├── ProductSorter.cs         # Các thuật toán sắp xếp (MergeSort, InsertionSort) và lọc tuyến tính
├── Program.cs               # Sinh dữ liệu giả lập, menu tương tác và đo hiệu năng (Benchmark)
└── README.md                # Tài liệu hướng dẫn và mô tả kỹ thuật
```

| Module | Vai trò chính | Độ phức tạp lý thuyết |
| :--- | :--- | :--- |
| `Product.cs` | Lưu trữ thông tin sản phẩm (`Id`, `Name`, `Price`, `Rating`) và định dạng hiển thị bảng. | O(1) |
| `ProductBST.cs` | Quản lý cây BST theo khóa `Price`, hỗ trợ chèn, tìm kiếm, xóa, cập nhật giá và lọc khoảng `[min, max]`. | Chèn/Tìm: O(h) <br> Lọc khoảng: O(log M + k) |
| `ProductSorter.cs` | Cài đặt `MergeSort` (ổn định), `InsertionSort` (ổn định) và `LinearFilter` làm mốc đối chứng. | `MergeSort`: O(k log k) <br> `InsertionSort`: O(k^2) <br> `LinearFilter`: O(N) |
| `Program.cs` | Tạo 1.000.000 sản phẩm giả lập, điều phối menu Console và tách đồng hồ đo Benchmark. | — |

*(Trong đó: N là tổng số sản phẩm, $M$ là số mức giá phân biệt trên cây, h là chiều cao cây, và k là số sản phẩm khớp khoảng giá).*

---

## 2. Hướng dẫn cài đặt và chạy chương trình

### 2.1. Yêu cầu môi trường
- **.NET SDK 8.0** trở lên (nếu máy cài sẵn **.NET 10.0** mà chưa cài runtime 8.0, có thể chạy kèm cờ `--roll-forward Major`).
- IDE khuyến nghị: Visual Studio 2022 hoặc Visual Studio Code (cài thêm C# Dev Kit).

### 2.2. Các bước chạy ứng dụng
Mở Terminal tại thư mục `HeThongLocGia` và thực hiện lần lượt các lệnh:

```bash
# 1. Biên dịch dự án
dotnet build

# 2. Chạy chương trình (trên môi trường .NET 8.0)
dotnet run

# Hoặc chạy trên môi trường chỉ cài .NET 10.0:
dotnet run --roll-forward Major
```

### 2.3. Hướng dẫn sử dụng Menu
Khi chương trình khởi chạy, chọn chức năng bằng cách nhập phím số tương ứng:
- **Phím `1` — Nạp dữ liệu giả lập (1.000.000 sản phẩm):** Sinh ngẫu nhiên 1.000.000 sản phẩm và nạp toàn bộ vào cây `ProductBST`, hiển thị thời gian nạp, số nút mức giá và chiều cao cây.
- **Phím `2` — Lọc khoảng giá và Xếp hạng:** Nhập giá thấp nhất (`minPrice`) và giá cao nhất (`maxPrice`), hệ thống trả về tổng số sản phẩm thỏa điều kiện cùng danh sách 15 sản phẩm có `Rating` cao nhất.
- **Phím `3` — Chạy Benchmark kiểm chứng tốc độ thực thi:** Đối chiếu thời gian chạy của `BST + MergeSort` với `LinearFilter + InsertionSort` trên khoảng giá `150.000đ – 350.000đ`.
- **Phím `0` — Thoát chương trình.**

---

## 3. Chi tiết các Module & Lịch sử cải tiến
### 3.1 Module `Product.cs` — Mô hình hóa thực thể Sản phẩm

#### 3.1.1 Vai trò trong hệ thống
`Product.cs` (thuộc namespace `EcommercePriceSystem`) định nghĩa lớp đối tượng cốt lõi đại diện cho một sản phẩm trên sàn thương mại điện tử, đóng vai trò là đơn vị dữ liệu chuẩn hóa luân chuyển xuyên suốt toàn bộ hệ thống:
- Làm dữ liệu đầu vào khi sinh ngẫu nhiên 1.000.000 sản phẩm trong `Program.cs`.
- Cung cấp khóa chính (`Price`) để phân nhánh và gom nhóm tại các nút trong cây tìm kiếm nhị phân `ProductBST.cs`.
- Cung cấp tiêu chí đa khóa (`Rating` giảm dần, `Price` tăng dần) cho thuật toán sắp xếp `ProductSorter.cs`.

#### 3.1.2 Cấu trúc thuộc tính và phương thức

| Thành phần | Kiểu dữ liệu / Chữ ký | Vai trò & Quy ước |
| :--- | :--- | :--- |
| `Id` | `string` | Mã định danh duy nhất của sản phẩm, định dạng động theo quy mô dữ liệu (`SP0000001` đến `SP1000000` khi N = 1.000.000). |
| `Name` | `string` | Tên hiển thị của sản phẩm (ví dụ: `Sản phẩm 1`). |
| `Price` | `double` | Giá bán sản phẩm (VNĐ) — (khóa tìm kiếm chính) trên cây BST. |
| `Rating` | `double` | Điểm đánh giá chất lượng từ `4.0` đến `5.0` sao — (khóa sắp xếp ưu tiên) trong `MergeSort`. |
| `Product(...)` | `Constructor` | Khởi tạo đối tượng `Product` với đầy đủ 4 thuộc tính (`id`, `name`, `price`, `rating`). |
| `ToString()` | `override string` | Chuẩn hóa chuỗi xuất ra Console theo dạng bảng căn lề cố định để đối chiếu kết quả. |

**Định dạng hiển thị chuẩn của `ToString()`:**
```csharp
return $"[{Id,-9}] {Name,-20} | Giá: {Price,10:N0}đ | Đánh giá: {Rating:F1}*";
```
*(Ví dụ đầu ra: `[SP0000001] Sản phẩm 1           | Giá:    250,000đ | Đánh giá: 4.5*`)*

#### 3.1.3 Lịch sử cải tiến & Khắc phục lỗi 
Mã nguồn cũ được giữ lại dưới dạng chú thích (comment) trong file để lưu vết quá trình rà soát và kiểm thử:

1. **Sửa lỗi định dạng số và lệch khung cột:**
   - **Vấn đề cũ:** Chuỗi định dạng ban đầu viết nhầm ký tự chữ `O` thay vì số `0` (`:NO`) khiến giá tiền không có dấu phân cách hàng nghìn, đồng thời độ rộng khung mã `{Id,-7}` chỉ chứa tối đa 7 ký tự nên khi mã chạy tới hàng triệu (`SP1000000` – 9 ký tự) làm đẩy lệch cột phân cách `|`.
   - **Khắc phục:** Đổi định dạng số sang `:N0` và mở rộng khung căn lề trái thành `{Id,-9}` để bảng kết quả thẳng cột trên mọi quy mô dữ liệu.
2. **Tách bạch trách nhiệm kiểm tra dữ liệu đầu vào:**
   - **Vấn đề cũ:** Khối kiểm tra `if (price < 0 || double.IsNaN(price) || double.IsInfinity(price))` đặt trong Constructor và ném ngoại lệ `ArgumentException` làm chương trình dừng đột ngột ngay tại bước khởi tạo đối tượng khi chạy các bài kiểm thử biên (`TC17`, `TC18`).
   - **Khắc phục:** Vô hiệu hóa khối ném ngoại lệ tại `Product.cs` và chuyển chốt chặn sang `ProductBST.Insert()` theo nguyên lý tách bạch trách nhiệm (Separation of Concerns): `Product` chỉ lưu trữ thuộc tính, còn việc bảo vệ tính toàn vẹn của khóa tìm kiếm do tầng cấu trúc dữ liệu kiểm soát.

---
### 3.2 Module `Program.cs` — Tạo dữ liệu thử nghiệm, Menu điều khiển & Đo hiệu năng

File `Program.cs` là điểm chạy chính của ứng dụng Console, phụ trách tạo tập dữ liệu giả lập 1.000.000 sản phẩm, xử lý menu tương tác người dùng và chạy thực nghiệm so sánh tốc độ giữa hai luồng xử lý: **luồng tối ưu (`BST + MergeSort`)** và **luồng cơ sở (`LinearFilter + InsertionSort`)**.

#### 3.2.1 Các chức năng chính trong file

- **`GenerateData(int count)`**: Tạo ngẫu nhiên `count` sản phẩm (mặc định là `1.000.000` sản phẩm) lưu vào danh sách `RawData`.
   - Mã sản phẩm (`Id`) tự động căn độ dài chữ số theo quy mô dữ liệu (`"D" + digits`, ví dụ `SP0000001` đến `SP1000000`).
   - Giá bán (`Price`) sinh ngẫu nhiên trong khoảng `10.000đ – 5.000.000đ` với bước nhảy `1.000đ` (`rnd.Next(10, 5001) * 1000.0`), tạo ra tối đa `4.991` mức giá khác nhau.
   - Điểm đánh giá (`Rating`) lấy ngẫu nhiên từ `4.0` đến `5.0` sao (làm tròn 1 chữ số thập phân).
- **Menu chức năng trong `Main()`**:
   - **Phím `1` (Nạp dữ liệu):** Gọi `GenerateData(1000000)`, sau đó lần lượt chèn toàn bộ vào cây `ProductBST`. Chương trình dùng `Stopwatch` để đo thời gian nạp và in ra tổng số sản phẩm (`Count`), số nút mức giá (`NodeCount`) cùng chiều cao thực tế của cây (`Height()`).
   - **Phím `2` (Lọc khoảng giá và xếp hạng):** Nhập khoảng `[minPrice, maxPrice]` từ bàn phím, gọi `bst.RangeSearch(minPrice, maxPrice)` để lọc và dùng `ProductSorter.MergeSort` để sắp xếp giảm dần theo `Rating`. Kết quả in ra tổng số sản phẩm tìm thấy kèm danh sách 15 sản phẩm đứng đầu.
   - **Phím `3` (Chạy Benchmark):** Chạy đối chứng tốc độ trên khoảng giá cố định `150.000đ – 350.000đ` (lọc ra khoảng ~40.000 sản phẩm) giữa `BST + MergeSort` và `LinearFilter + InsertionSort`. Kết quả được tách riêng thành 3 phần: thời gian bước Lọc, thời gian bước Sắp xếp và Tổng thời gian toàn quy trình.
   - **Phím `0`:** Thoát chương trình.

---

#### 3.2.2 Các vấn đề gặp phải và cách nhóm khắc phục trong `Program.cs`

Trong quá trình chạy thử nghiệm trên tập 1 triệu bản ghi, file `Program.cs` đã được chỉnh sửa qua 3 đợt (mã nguồn cũ vẫn được giữ lại dưới dạng comment trong file để đối chiếu):

1. **Khắc phục tình trạng dữ liệu bị dồn cục vào 10 nút trên cây BST:**
   - **Vấn đề:** Ở bản đầu tiên, giá sản phẩm chỉ lấy ngẫu nhiên từ một mảng cứng gồm 10 mức giá (`50.000đ` đến `500.000đ`). Điều này làm 1.000.000 sản phẩm bị nhồi hết vào đúng 10 nút (trung bình ~100.000 sản phẩm/nút), khiến cây rất thấp và không thể hiện được khả năng cắt nhánh tìm kiếm của BST.
   - **Cách sửa:** Chuyển sang sinh giá ngẫu nhiên trong dải `10.000đ – 5.000.000đ` (bước nhảy `1.000đ`). Nhờ vậy cây tạo được ~`4.991` nút mức giá (trung bình ~200 sản phẩm/nút, chiều cao cây khoảng `27`), sát với phân bố giá thực tế và giúp hàm `RangeSearch` đạt đúng hiệu quả $O(\log M + k)$.

2. **Tách đồng hồ đo Lọc vs Sắp xếp và thêm bước chạy nháp (Warm-up):**
   - **Vấn đề:** Lúc mới viết hàm Benchmark, nhóm bấm chung một đồng hồ `Stopwatch` cho cả bước lọc lẫn `MergeSort`. Vì thời gian sắp xếp mất vài chục mili-giây trong khi tìm kiếm trên BST chỉ mất hơn 1 mili-giây nên chi phí sắp xếp đã che lấp hoàn toàn tốc độ của cây. Ngoài ra, do chưa có bước chạy nháp nên luồng BST chạy trước phải gánh thêm độ trễ biên dịch lần đầu (JIT) của .NET, dẫn đến kết quả đo bị ngược (`BST nhanh hơn 0.93 lần` so với duyệt tuyến tính).
   - **Cách sửa:** Thêm đoạn chạy nháp ở đầu `case "3"` để .NET biên dịch sẵn mã máy cho cả 4 hàm (`RangeSearch`, `LinearFilter`, `MergeSort`, `InsertionSort` trên mẫu nhỏ 2 phần tử), đồng thời tách riêng `Stopwatch` để đo độc lập từng bước Lọc và Sắp xếp.

3. **Cập nhật luồng đối chứng sang `LinearFilter + InsertionSort` và chuẩn hóa hiển thị:**
   - **Vấn đề:** Nếu cả hai bên đều dùng `MergeSort` thì thực chất chỉ mới so sánh mỗi khâu tìm kiếm. Bên cạnh đó, màn hình Console trên Windows mặc định bị lỗi hiển thị dấu tiếng Việt.
   - **Cách sửa:** Đổi luồng đối chứng sang `LinearFilter + InsertionSort` (O(N + k^2)) để thấy rõ mức chênh lệch khi kết hợp cấu trúc cây và thuật toán sắp xếp O(k log k). Khoảng giá test được giữ ở mức `150.000đ – 350.000đ` (~40.000 sản phẩm) để `InsertionSort` chạy mất vài giây — đủ tạo cách biệt rõ ràng (nhanh hơn khoảng 200–360 lần tùy cấu hình máy) mà không làm treo máy khi chạy demo. Ngoài ra, nhóm bổ sung `Console.OutputEncoding = Encoding.UTF8` ở đầu hàm `Main` và in thêm tổng số lượng sản phẩm khớp điều kiện ở chức năng lọc phím `2`.
