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
| `Program.cs` | Khởi tạo 15 sản phẩm mẫu mặc định, điều phối menu 7 chức năng (CRUD đồng bộ, lọc & xếp hạng, đối chứng) và chạy Benchmark độc lập trên 1.000.000 sản phẩm. | — |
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

# Hoặc chạy trên môi trường chỉ cài .NET 10.0 (macOS / Windows):
DOTNET_ROLL_FORWARD=Major dotnet run**
```

### 2.3. Hướng dẫn sử dụng Menu
Ngay khi khởi chạy, hệ thống tự động nạp sẵn **15 sản phẩm mẫu (`SP01`–`SP15`)** vào cả `RawData` và cây `ProductBST` để thao tác trực tiếp. Nhập phím số tương ứng để chọn chức năng:
- **Phím `1` — Hiển thị danh sách sản phẩm hiện có:** In toàn bộ danh sách sản phẩm hiện tại cùng tổng số lượng sản phẩm, số nút mức giá (`NodeCount`) và chiều cao thực tế của cây (`Height()`).
- **Phím `2` — Thêm sản phẩm mới:** Nhập `Id`, `Name`, `Price`, `Rating`; tự động chuẩn hóa mã in hoa, chặn trùng `Id` không phân biệt hoa/thường và thêm đồng bộ vào cả `ProductBST` lẫn `RawData`.
- **Phím `3` — Cập nhật sản phẩm (theo ID):** Tìm sản phẩm theo `Id` (nhấn `Enter` để giữ nguyên trường không muốn sửa); nếu đổi giá bán, hệ thống gọi `bst.UpdatePrice()` để dời sản phẩm sang nhánh giá mới trên cây.
- **Phím `4` — Xóa sản phẩm (theo ID):** Tìm và xóa đồng bộ sản phẩm khỏi cả cây `ProductBST` lẫn danh sách `RawData` (nếu nút trên cây có nhiều sản phẩm trùng giá thì các sản phẩm còn lại vẫn được giữ nguyên).
- **Phím `5` — Lọc khoảng giá và Xếp hạng:** Nhập giá thấp nhất (`minPrice`) và giá cao nhất (`maxPrice`), lọc nhanh bằng `bst.RangeSearch()` và sắp xếp kết quả bằng `ProductSorter.MergeSort()` (`Rating` giảm dần, trùng `Rating` xếp giá tăng dần).
- **Phím `6` — Đối chứng thuật toán trên tập dữ liệu hiện tại:** Chạy song song `BST + MergeSort` và `LinearFilter + InsertionSort` trên tập dữ liệu hiện có để đối chiếu kết quả đầu ra của hai luồng.
- **Phím `7` — Chạy Benchmark dữ liệu lớn (1.000.000 sản phẩm):** Sinh độc lập 1.000.000 sản phẩm trên vùng nhớ riêng (`bigRawData`, `bigBst`), chạy JIT Warm-up và xuất bảng so sánh tốc độ từng công đoạn (Lọc, Sắp xếp, Tổng quy trình) mà không làm mất 15 sản phẩm mẫu ban đầu.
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
### 3.2 Module `Program.cs` — Khởi tạo dữ liệu, Menu 7 chức năng & Đo hiệu năng

File `Program.cs` là điểm chạy chính của ứng dụng Console, đảm nhiệm hai nhóm tác vụ tách biệt: quản lý tương tác CRUD và kiểm thử ca biên trên **tập dữ liệu mẫu nhỏ (15 sản phẩm)** ở các phím `1–6`, đồng thời chạy thực nghiệm đối chứng hiệu năng độc lập trên **1.000.000 sản phẩm** ở phím `7`.

#### 3.2.1 Các chức năng chính trong file

- **`InitSampleData(List<Product> rawData, ProductBST bst)`**: Nạp sẵn 15 sản phẩm mẫu (`SP01`–`SP15`) vào cả danh sách `RawData` và cây `bst` ngay khi khởi động chương trình. Bộ dữ liệu mẫu có sẵn các cặp sản phẩm trùng giá (`250.000đ` và `300.000đ`) để minh họa trực quan cơ chế gom nhóm trùng giá của `ProductBST` và tính ổn định của `MergeSort`.
- **`GenerateData(int count)`**: Tạo ngẫu nhiên `count` sản phẩm (dùng riêng cho `case "7"` với `1.000.000` sản phẩm) kèm bước xáo trộn Fisher-Yates trước khi nạp vào cây:
  - Mã sản phẩm (`Id`) tự động căn độ dài chữ số theo quy mô dữ liệu (`"D" + digits`, ví dụ `SP0000001` đến `SP1000000`).
  - Giá bán (`Price`) sinh ngẫu nhiên trong khoảng `10.000đ – 5.000.000đ` với bước nhảy `1.000đ` (`rnd.Next(10, 5001) * 1000.0`), tạo ra tối đa `4.991` mức giá khác nhau.
  - Điểm đánh giá (`Rating`) lấy ngẫu nhiên từ `4.0` đến `5.0` sao (làm tròn 1 chữ số thập phân).
- **Menu 7 chức năng trong `Main()`**:
  - **Phím `1` (Hiển thị danh sách):** Duyệt `RawData` và xuất bảng thông tin sản phẩm kèm thống kê số lượng sản phẩm, số nút mức giá (`NodeCount`) và chiều cao cây (`Height()`).
  - **Phím `2` (Thêm sản phẩm mới):** Chuẩn hóa mã ID sang chữ in hoa (`Trim().ToUpper()`), kiểm tra trùng mã trên `RawData`, đối chiếu `bst.Count` trước và sau khi gọi `bst.Insert()` để đảm bảo chỉ thêm vào `RawData` khi cây chấp nhận mức giá hợp lệ.
  - **Phím `3` (Cập nhật sản phẩm theo ID):** Tìm đối tượng `Product` theo mã ID (không phân biệt hoa/thường); cho phép nhấn `Enter` để giữ nguyên từng trường, riêng trường giá gọi `bst.UpdatePrice()` để tái định vị nút trên cây.
  - **Phím `4` (Xóa sản phẩm theo ID):** Gỡ sản phẩm khỏi cây bằng `bst.Remove()` và xóa đồng bộ khỏi `RawData` nếu thao tác trên cây thành công.
  - **Phím `5` (Lọc khoảng giá và xếp hạng):** Nhập khoảng `[minPrice, maxPrice]`, lọc bằng `bst.RangeSearch()` và sắp xếp giảm dần theo `Rating` bằng `ProductSorter.MergeSort()`.
  - **Phím `6` (Đối chứng trên tập dữ liệu hiện tại):** Chạy song song `BST + MergeSort` và `LinearFilter + InsertionSort` trên `RawData`, so khớp từng vị trí `Id` để xác nhận kết quả đầu ra đồng nhất 100%.
  - **Phím `7` (Chạy Benchmark 1.000.000 sản phẩm):** Khởi tạo hai cấu trúc cục bộ riêng biệt (`bigRawData` và `bigBst`), chạy JIT Warm-up và tách đồng hồ `Stopwatch` đo độc lập thời gian Lọc, thời gian Sắp xếp và Tổng thời gian toàn quy trình.
  - **Phím `0`:** Thoát chương trình.

---

#### 3.2.2 Các vấn đề gặp phải và cách nhóm khắc phục trong `Program.cs`

Trong quá trình xây dựng và kiểm thử ứng dụng, file `Program.cs` đã được hoàn thiện qua nhiều đợt nâng cấp:

1. **Khắc phục tình trạng dữ liệu bị dồn cục vào 10 nút trên cây BST:**
   - **Vấn đề:** Ở bản đầu tiên, giá sản phẩm chỉ lấy ngẫu nhiên từ một mảng cứng gồm 10 mức giá (`50.000đ` đến `500.000đ`), làm 1.000.000 sản phẩm bị nhồi hết vào 10 nút (~100.000 sản phẩm/nút), khiến cây quá thấp và không thể hiện được khả năng cắt nhánh của BST.
   - **Cách sửa:** Chuyển sang sinh giá ngẫu nhiên trong dải `10.000đ – 5.000.000đ` (bước nhảy `1.000đ`), tạo được ~`4.991` nút mức giá (chiều cao cây khoảng `27`), giúp hàm `RangeSearch` đạt đúng hiệu quả $O(\log M + k)$.

2. **Tách đồng hồ đo Lọc vs Sắp xếp và thêm bước chạy nháp (JIT Warm-up):**
   - **Vấn đề:** Việc bấm chung một đồng hồ `Stopwatch` cho cả bước lọc lẫn sắp xếp làm chi phí sắp xếp che lấp tốc độ tìm kiếm của cây; đồng thời luồng chạy trước phải gánh thêm độ trễ biên dịch lần đầu (JIT) của .NET, dẫn đến kết quả đo bị ngược (`0,93x`).
   - **Cách sửa:** Thêm bước chạy nháp ở đầu `case "7"` để .NET biên dịch sẵn mã máy cho cả 4 hàm (`RangeSearch`, `LinearFilter`, `MergeSort`, `InsertionSort` trên mẫu nhỏ 2 phần tử), đồng thời tách riêng `Stopwatch` cho từng công đoạn.

3. **Cập nhật luồng đối chứng sang `LinearFilter + InsertionSort` và chuẩn hóa hiển thị:**
   - **Vấn đề:** Cần một hệ quy chiếu phản ánh đầy đủ chênh lệch giữa kiến trúc tối ưu $O(\log M + k \log k)$ và phương pháp duyệt tuần tự kết hợp sắp xếp cơ bản $O(N + k^2)$, đồng thời xử lý lỗi hiển thị tiếng Việt trên Console.
   - **Cách sửa:** Đối chứng trực tiếp với `LinearFilter + InsertionSort` và cấu hình `Console.OutputEncoding = Encoding.UTF8` ngay đầu hàm `Main`.

4. **Tách biệt dữ liệu mẫu CRUD (`Case 1–6`) khỏi dữ liệu Benchmark lớn (`Case 7`) và đồng bộ cấu trúc song song:**
   - **Vấn đề:** Ở các bản trước, người dùng bắt buộc phải nạp 1.000.000 sản phẩm mới có dữ liệu thao tác, gây khó khăn khi quan sát các thao tác thêm/sửa/xóa từng sản phẩm; ngược lại, nếu chạy Benchmark trên cùng biến `RawData` và `bst` sẽ làm mất toàn bộ dữ liệu mẫu.
   - **Cách sửa:** Bổ sung hàm `InitSampleData` nạp sẵn 15 sản phẩm mẫu lúc khởi động; đồng bộ mọi thao tác CRUD (`case "2"`, `"3"`, `"4"`) giữa danh sách `RawData` và cây `bst` thông qua tham chiếu đối tượng `Product` dùng chung; đồng thời dùng biến cục bộ riêng (`bigRawData`, `bigBst`) trong `case "7"` để tự động giải phóng bộ nhớ sau khi đo xong.

5. **Chuẩn hóa định dạng số thập phân quốc tế (`InvariantCulture`) và chuỗi mã ID:**
   - **Vấn đề:** Trên các máy cài đặt vùng (Locale) tiếng Việt, `double.TryParse` mặc định hiểu dấu phẩy (`,`) là dấu thập phân nên từ chối các giá trị nhập bằng dấu chấm như `4.9`; đồng thời việc so sánh mã ID phân biệt chữ hoa/thường dễ gây bỏ sót khi người dùng nhập `sp01`.
   - **Cách sửa:** Thiết lập `CultureInfo.CurrentCulture = CultureInfo.InvariantCulture` ngay đầu hàm `Main` để thống nhất dấu chấm thập phân trên mọi hệ điều hành, và chuẩn hóa toàn bộ ID nhập vào bằng `.Trim().ToUpper()`.
---
### 3.3 Module `ProductBST.cs` — Cây tìm kiếm theo mức giá và các thao tác thêm, tìm, sửa, xóa

#### 3.3.1 Vai trò trong hệ thống
`ProductBST.cs` (namespace `EcommercePriceSystem`) là nơi lưu toàn bộ sản phẩm, sắp xếp theo giá, để việc lọc theo khoảng giá nhanh hơn so với việc đọc lần lượt cả danh sách. Cụ thể:
- **Gom sản phẩm cùng giá vào một nút:** mỗi nút (`BSTNode`) đại diện cho **một mức giá duy nhất** và chứa danh sách `Items` gồm mọi sản phẩm có giá đó. Số nút bằng số mức giá khác nhau (gọi là `M`), nhỏ hơn rất nhiều so với số sản phẩm (`N`).
- **Lọc khoảng giá bằng cách "bỏ qua nhánh không cần thiết":** chỉ đi vào những nhánh có thể chứa kết quả, không phải xem cả `N` sản phẩm.
- **Kết quả trả về đã tăng dần theo giá:** nhờ duyệt cây theo thứ tự Trái → Gốc → Phải. Danh sách này là đầu vào của `ProductSorter.MergeSort`, nên các sản phẩm bằng điểm đánh giá vẫn được xếp theo thứ tự giá rẻ trước.
- **Quản lý dữ liệu (CRUD):** thêm (`Insert`), đọc (`FindByPrice`, `RangeSearch`), sửa giá (`UpdatePrice`) và xóa (`Remove`).

#### 3.3.2 Cấu trúc lớp và phương thức

**Lớp `BSTNode` (một nút của cây)**

| Thành phần | Kiểu | Ý nghĩa |
| :--- | :--- | :--- |
| `Price` | `double` | Mức giá của nút (không có hai nút cùng giá). |
| `Items` | `List<Product>` | Các sản phẩm có cùng mức giá `Price`. |
| `Left` / `Right` | `BSTNode` | Nhánh trái (giá **nhỏ hơn**) / nhánh phải (giá **lớn hơn**). |

**Lớp `ProductBST` (cả cây)**

| Hàm / thuộc tính | Nhóm | Mô tả | Thời gian chạy |
| :--- | :--- | :--- | :--- |
| `Insert(Product p)` | Thêm | Thêm sản phẩm bằng **vòng lặp**: trùng giá thì bỏ vào `Items` của nút cũ, khác giá thì tạo nút mới. Từ chối (bỏ qua) `null`, giá âm, `NaN`, `Infinity`. | O(h) |
| `RangeSearch(min, max)` | Đọc | Lấy mọi sản phẩm có giá trong `[min, max]`, kết quả tăng dần theo giá. Khoảng sai (`min > max`) hoặc cây rỗng thì trả về danh sách rỗng. | O(log M + k) |
| `FindByPrice(price)` | Đọc | Lấy các sản phẩm có **đúng** mức giá đó. Trả về **bản sao** nên người dùng sửa danh sách không làm hỏng cây. | O(h + s) |
| `UpdatePrice(p, newPrice)` | Sửa | Đổi giá sản phẩm: xóa khỏi vị trí cũ rồi chèn lại theo giá mới. Trả về `false` nếu giá mới không hợp lệ hoặc không tìm thấy sản phẩm (khi đó sản phẩm vẫn nằm yên trong cây). | O(h + s) |
| `Remove(p)` | Xóa | Bỏ đúng sản phẩm `p` khỏi nút; nếu nút hết sản phẩm thì gỡ luôn nút khỏi cây. Trả về `false` nếu không tìm thấy. | O(h + s) |
| `Height()` | Thông tin | Chiều cao cây (viết bằng đệ quy). | O(M) |
| `Count`, `NodeCount` | Thông tin | Số sản phẩm / số nút hiện có (bên ngoài chỉ được đọc). | O(1) |
| `FindNode`, `DeleteNode`, `Search` | Nội bộ | Hàm hỗ trợ, không gọi từ bên ngoài. | — |

*Chú thích:* `h` là chiều cao cây (khoảng log M khi dữ liệu được xáo trộn trước khi nạp); `k` là số sản phẩm tìm được; `s` là số sản phẩm trong một nút.

**Bộ nhớ:** cây dùng O(M) nút và O(N) ô chứa tham chiếu sản phẩm. `RangeSearch` cần thêm O(k) để lưu kết quả và O(h) cho các lần gọi đệ quy.

#### 3.3.3 Cách hoạt động

**a) "Cổng kiểm tra" giá trong `Insert`.** Chỉ một điều kiện là loại được cả sản phẩm rỗng, giá âm, `NaN` (không phải số) và `Infinity` (vô cực):
```csharp
if (p == null || !(p.Price >= 0) || double.IsInfinity(p.Price)) return;
```
Vì sao viết `!(p.Price >= 0)` mà không viết `p.Price < 0`? Với `NaN`, **mọi phép so sánh đều cho kết quả "sai"**: `NaN < 0` là sai nên `NaN` lọt qua cổng, còn `NaN >= 0` cũng sai nên khi đảo ngược (`!`) thì `NaN` bị chặn. Giá `0đ` (hàng khuyến mãi) vẫn hợp lệ.

**b) Lọc khoảng giá (`RangeSearch`) — bỏ qua nhánh không cần xét:**
```csharp
if (node.Price > min) Search(node.Left, min, max, result);               // chỉ đi trái khi bên trái còn có thể có giá >= min
if (node.Price >= min && node.Price <= max) result.AddRange(node.Items); // lấy nút nếu giá nằm trong khoảng
if (node.Price < max) Search(node.Right, min, max, result);              // chỉ đi phải khi bên phải còn có thể có giá <= max
```
- Nếu giá của nút đã `<= min` thì cả nhánh trái toàn giá nhỏ hơn `min`, bỏ qua. Nếu giá nút `>= max` thì cả nhánh phải toàn giá lớn hơn `max`, bỏ qua.
- Vì làm theo thứ tự Trái → Gốc → Phải nên kết quả tự động tăng dần theo giá, không cần sắp xếp thêm.
- Nếu `min` hoặc `max` là `NaN`, mọi phép so sánh đều sai nên không có gì được thêm vào: trả về danh sách rỗng, không báo lỗi.

**c) Xóa (`Remove` → `DeleteNode`).**
- *Bước 1:* tìm nút theo giá, bỏ đúng sản phẩm đó khỏi `Items` (so sánh theo đối tượng, không so sánh theo giá). Các sản phẩm còn lại giữ nguyên thứ tự.
- *Bước 2:* chỉ khi `Items` hết sản phẩm mới xóa nút, theo 3 trường hợp:

| Trường hợp | Tình huống | Cách xử lý |
| :--- | :--- | :--- |
| 1 | Nút là lá (không có con) | Cắt nút khỏi nút cha. |
| 2 | Nút có 1 con | Nối con đó lên thay chỗ nút bị xóa. |
| 3 | Nút có 2 con | Tìm **nút kế cận** (nút nhỏ nhất của nhánh phải, tức mức giá lớn hơn liền sau), chép giá và danh sách sản phẩm của nó lên nút cần xóa, rồi cắt nút kế cận. Cây vẫn đúng quy tắc: trái < nút < phải. |

**d) Sửa giá (`UpdatePrice`).** Cây được sắp theo giá nên không thể sửa giá "tại chỗ". Cách làm: (1) kiểm tra giá mới hợp lệ, (2) xóa sản phẩm theo **giá cũ**, (3) gán giá mới, (4) chèn lại. Thứ tự này không được đảo, vì `Remove` tìm nút theo giá hiện tại của sản phẩm. Sửa tên hoặc điểm đánh giá không ảnh hưởng cây nên gán trực tiếp.

#### 3.3.4 Ví dụ minh họa (5 mẫu chuột — trùng với TC03, TC04)
Nạp theo thứ tự `M4 (450k)`, `M1 (150k)`, `M5 (800k)`, `M2 (250k)`, `M3 (320k)`:
```text
            450k [M4]
           /         \
      150k [M1]     800k [M5]
           \
          250k [M2]
              \
             320k [M3]
```
| Thao tác | Kết quả |
| :--- | :--- |
| `RangeSearch(200k, 500k)` | Đi qua các nút `450k, 150k, 250k, 320k, 800k`; trả về `M2 → M3 → M4` (giá tăng dần). Nút `150k` không được lấy; nhánh con của `800k` không cần xét. |
| `Remove(M5)` (trường hợp 1, nút lá) | Nút `800k` bị cắt khỏi gốc. |
| `Remove(M1)` (trường hợp 2, 1 con) | Nút `250k` được nối lên thay `150k`. |
| `Remove(M4)` (trường hợp 3, gốc có 2 con) | Nút kế cận là `800k`: gốc đổi thành `800k [M5]`, nhánh trái giữ nguyên. |
| `UpdatePrice(M5, 280000)` | Xóa M5 khỏi nút `800k` (nút bị gỡ), chèn lại thành con trái của `320k`. `RangeSearch(200k, 500k)` giờ trả về `M2 → M5 → M3 → M4`. |

#### 3.3.5 Các lỗi đã tìm thấy, cách sửa và bài học rút ra

Phần này ghi lại những lỗi thật mà nhóm gặp trong quá trình viết và kiểm thử. Mỗi lỗi gồm: **Vấn đề → Nguyên nhân → Cách sửa → Bài học**. Các mã `TC` là test case trong tài liệu "Bộ Test Case Toàn Diện" của nhóm.

**Lỗi 1 — Giá `NaN` làm hỏng cả cây** *(TC21, commit a00e5f7)*
- **Vấn đề:** Bản đầu của `Insert` chỉ chặn sản phẩm `null`. Khi thử chèn sản phẩm có giá `NaN`, các sản phẩm chèn sau đó có thể "biến mất" khi tìm kiếm. Nhóm đã mô phỏng: chèn A, `NaN`, B, C thì B và C không còn tìm thấy được.
- **Nguyên nhân:** `NaN` không lớn hơn, không nhỏ hơn, không bằng bất kỳ số nào, nên luôn bị đẩy sang nhánh phải; mọi sản phẩm chèn tiếp theo nối vào sau nó và đường đi tìm kiếm không còn đúng.
- **Cách sửa:** Thêm cổng kiểm tra `!(p.Price >= 0)` (xem 3.3.3a). Một điều kiện chặn được cả giá âm lẫn `NaN`.
- **Bài học:** Số thực (`double`) có giá trị đặc biệt mà phép so sánh thông thường không xử lý được. Với dữ liệu làm "khóa" của cây, phải kiểm tra tính hợp lệ **ngay tại cửa vào**, và nên viết điều kiện theo kiểu "chỉ nhận cái hợp lệ" (`>= 0`) thay vì "loại cái sai" (`< 0`).

**Lỗi 2 — `UpdatePrice` làm mất sản phẩm khi giá mới là `Infinity`** *(TC27, commit 0bcf7ec)*
- **Vấn đề:** Đổi giá một sản phẩm sang `+Infinity` thì sản phẩm biến mất khỏi cây, trong khi hàm vẫn trả về kết quả bình thường.
- **Nguyên nhân:** `UpdatePrice` ban đầu chỉ kiểm tra giá âm/`NaN`. Với `Infinity` nó cho qua, **xóa** sản phẩm khỏi cây rồi mới **chèn lại**, nhưng `Insert` lại từ chối `Infinity`. Kết quả: đã xóa mà không chèn được.
- **Cách sửa:** (1) Đồng bộ điều kiện giữa `UpdatePrice` và `Insert`; (2) **kiểm tra giá mới trước khi xóa**, nếu không hợp lệ thì thoát ngay, sản phẩm giữ nguyên.
- **Bài học:** Khi một thao tác gồm nhiều bước ("xóa rồi thêm"), phải bảo đảm **hoặc làm xong hết, hoặc không đổi gì**. Hai nơi cùng có luật kiểm tra thì phải dùng cùng một luật; sửa luật ở nơi này mà quên nơi kia sẽ sinh lỗi. Lỗi này chỉ lộ ra nhờ nhóm có test case riêng cho giá `Infinity` khi sửa giá.

**Lỗi 3 — Nên báo lỗi bằng ngoại lệ (exception) hay bỏ qua im lặng?**
- **Vấn đề:** Ý tưởng ban đầu là ném `ArgumentException` ngay trong `Product` khi giá không hợp lệ. Khi chạy các ca kiểm thử biên, chương trình dừng đột ngột ở dữ liệu xấu thay vì tiếp tục xử lý.
- **Cách sửa:** Bỏ ngoại lệ trong `Product`; đặt cổng kiểm tra tại `ProductBST.Insert`, dữ liệu xấu bị **bỏ qua** và số đếm không đổi (TC07, TC21, TC22).
- **Bài học:** `Product` chỉ nên lưu dữ liệu; cây mới là nơi cần bảo vệ khóa tìm kiếm. Đặt kiểm tra đúng chỗ cần bảo vệ thì code gọn hơn. Đổi lại, người gọi `Insert` không biết sản phẩm bị từ chối (xem mục hạn chế 3.3.7).

**Lỗi 4 — Dữ liệu thử nghiệm làm cây "trông không có ích"** *(TC29, commit 51c334e)*
- **Vấn đề:** Kết quả đo ban đầu cho thấy cây BST chỉ nhanh bằng ~0,93 lần tìm kiếm tuần tự (tức chậm hơn).
- **Nguyên nhân:** Không phải lỗi của cây. Dữ liệu thử chỉ có **10 mức giá**, nên cây chỉ có 10 nút, mỗi nút chứa khoảng 100.000 sản phẩm; việc "bỏ nhánh" gần như không có tác dụng. Ngoài ra, thời gian lọc và sắp xếp bị đo chung, và chưa chạy khởi động (warm-up) cho trình biên dịch.
- **Cách sửa:** Sinh giá trải từ 10.000đ đến 5.000.000đ (tối đa 4.991 mức giá), cây có khoảng 4.991 nút, cao khoảng 27 tầng; tách đồng hồ đo lọc/sắp xếp; thêm bước chạy khởi động; thêm InsertionSort làm phương án đối chứng.
- **Bài học:** Muốn so sánh hai thuật toán công bằng thì dữ liệu thử phải phản ánh đúng thực tế, và phải đo từng bước riêng. Kết quả "lạ" cần được kiểm tra nguyên nhân trước khi kết luận thuật toán sai.

**Lỗi 5 — Cây có thể bị lệch thành "một đường thẳng"**
- **Vấn đề:** Nếu nạp giá theo thứ tự tăng dần, cây biến thành chuỗi nối tiếp; mỗi lần tìm kiếm phải đi qua gần hết các nút (chậm như tìm tuần tự).
- **Cách sửa:** `Program.cs` xáo trộn dữ liệu (Fisher-Yates) trước khi nạp. `Insert` và `DeleteNode` viết bằng **vòng lặp** để không bị tràn bộ nhớ gọi hàm khi cây sâu.
- **Bài học:** Cây tìm kiếm thường không tự cân bằng; hiệu quả phụ thuộc vào thứ tự dữ liệu đầu vào. Giải pháp triệt để là dùng cây tự cân bằng (AVL, Red-Black) — nhóm ghi nhận ở phần hạn chế.


**Bảng tổng kết quá trình sửa lỗi (theo nhật ký commit của nhóm)**

| Commit | Nội dung | Test case xác nhận |
| :--- | :--- | :--- |
| `a00e5f7` | Chặn `null`, giá âm, `NaN`, `±Infinity` tại `Insert` | TC07, TC21, TC22 |
| `0bcf7ec` | Đồng bộ điều kiện chặn `Infinity` trong `UpdatePrice` | TC27 |

**Những kinh nghiệm chung nhóm rút ra**
1. Kiểm tra dữ liệu ở **cửa vào** của cấu trúc dữ liệu, và dùng một luật chung cho mọi cửa (thêm, sửa).
2. Thao tác nhiều bước phải an toàn: **kiểm tra trước, thay đổi sau**.
3. Viết test case cho ca biên (cây rỗng, `null`, `NaN`, khoảng giá đảo ngược, trùng giá) ngay từ đầu, không đợi có lỗi mới viết.
4. Khi đo hiệu năng, nghi ngờ dữ liệu thử trước khi nghi ngờ thuật toán.
5. Mỗi lần sửa code, chạy lại toàn bộ bộ test (hồi quy) để chắc rằng không làm hỏng phần đã đúng.

#### 3.3.6 Kết quả kiểm thử liên quan đến `ProductBST`
Toàn bộ **30/30 test case đạt (PASS)** trên commit `5569e1d`, vượt yêu cầu tối thiểu 10 test case của đề bài. Các test case liên quan trực tiếp đến cây:

| Mã | Tình huống | Kết quả mong đợi |
| :--- | :--- | :--- |
| TC03 | Nạp 5 mẫu chuột khác giá | `Count = 5`, `NodeCount = 5` |
| TC04 | `RangeSearch(200k, 500k)` | `M2 → M3 → M4`, giá tăng dần |
| TC06 | Cây rỗng | Danh sách rỗng, `Height = 0` |
| TC07 | `Insert(null)` | Không lỗi, `Count = 0` |
| TC08 | 3 sản phẩm cùng giá 300.000đ | `Count = 3`, `NodeCount = 1`, `Height = 1` |
| TC09 / TC10 | `min == max` có / không có sản phẩm | Đúng 1 sản phẩm / rỗng |
| TC11 | `min > max` hoặc chứa `NaN` | Rỗng, không lỗi |
| TC12 | Khoảng giá nằm hẳn ngoài dữ liệu | Rỗng |
| TC21 | Chèn `NaN`, `+Infinity`, `-Infinity` | Từ chối hết, `Count = 0` |
| TC22 | Giá âm / giá 0đ | Từ chối giá âm, nhận giá 0đ |
| TC23 | `FindByPrice` rồi xóa list trả về | Dữ liệu trong cây không đổi |
| TC24 | `Remove` 1 sản phẩm trong nút có 2 sản phẩm | `Count` giảm, `NodeCount` giữ nguyên |
| TC25 | Xóa nút gốc có 2 con | Thay bằng nút kế cận, thứ tự in-order đúng |
| TC26 | `Remove(null)`, đối tượng lạ, nút lá | `false`, `false`, `true` |
| TC27 | `UpdatePrice` hợp lệ và giá âm/`NaN`/`Infinity` | Đổi được giá hợp lệ; giá sai bị từ chối, sản phẩm không mất |

**Hiệu năng (N = 1.000.000 sản phẩm, 4.991 mức giá, cây cao 27 tầng, khoảng giá 150.000đ – 350.000đ, k = 40.272 sản phẩm tìm được):**

| Công đoạn | Phương án tối ưu | Phương án cơ sở | Tăng tốc |
| :--- | :--- | :--- | :--- |
| Lọc | `BST.RangeSearch`: 0,3466 ms | `LinearFilter`: 50,7602 ms | ~146 lần |
| Sắp xếp | `MergeSort`: 29,4043 ms | `InsertionSort`: 32.814 ms | ~1.116 lần |
| Toàn quy trình | ~29,75 ms (~0,03 s) | ~32.865 ms (~32,9 s) | ~1.105 lần |

*(Số liệu lấy từ tài liệu kiểm thử của nhóm, chạy trên .NET 10; kết quả thực tế phụ thuộc máy.)*

#### 3.3.7 Hạn chế đã biết
- `Search` và `Height` dùng đệ quy nên độ sâu gọi hàm bằng chiều cao cây. Với dữ liệu đã xáo trộn thì an toàn; nếu nạp một lượng rất lớn dữ liệu đã sắp xếp mà không xáo trộn, có thể bị tràn bộ nhớ gọi hàm.
- Cây **không tự cân bằng**; hiệu quả O(log M) dựa vào việc dữ liệu được xáo trộn.
- `Insert` trả về `void` nên người gọi không biết sản phẩm được nhận hay bị từ chối (phải kiểm tra `Count`).
- `Remove`, `UpdatePrice`, `FindByPrice` tốn thêm O(s) vì thao tác trên `List<Product>`. `Remove` chỉ xóa khỏi cây, **không** xóa khỏi danh sách gốc `RawData` của `Program.cs`.
- `Product.Price` có setter công khai: nếu đổi giá trực tiếp sau khi đã chèn vào cây thì cây sẽ sai; luôn dùng `UpdatePrice`.
- Chiều cao cây tính bằng đệ quy mất O(M); các chú thích trong code vẫn ghi `O(log n + k)`, nên sửa thành `O(log M + k)` cho thống nhất với tài liệu.
