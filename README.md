# Hệ thống Lọc khoảng giá và Xếp hạng đánh giá Sản phẩm (`EcommercePriceSystem`)

Đồ án môn học **Cấu trúc dữ liệu & Giải thuật** — **Nhóm H** (3 thành viên: Trần Đăng Khôi, Duy Linh, Phan Phú).

## 1. Giới thiệu dự án

```text
DSA---GROUP-H/
├── README.md                    # Tài liệu hướng dẫn và mô tả kỹ thuật
└── HeThongLocGia/
    ├── HeThongLocGia.csproj     # Cấu hình dự án .NET (net8.0)
    ├── HeThongLocGia.slnx       # Solution file
    ├── Product.cs               # Lớp mô hình thực thể Sản phẩm
    ├── ProductBST.cs            # Cấu trúc Cây tìm kiếm nhị phân theo mức giá & các thao tác CRUD
    ├── ProductSorter.cs         # Các thuật toán sắp xếp (MergeSort, InsertionSort) và lọc tuyến tính
    └── Program.cs               # Sinh dữ liệu giả lập, menu tương tác và đo hiệu năng (Benchmark)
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
DOTNET_ROLL_FORWARD=Major dotnet run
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
| `Rating` | `double` | Điểm đánh giá chất lượng từ `0.0` đến `5.0` sao (khi sinh ngẫu nhiên `1.000.000` sản phẩm lấy trong đoạn `4.0`–`5.0`) — khóa sắp xếp ưu tiên trong `MergeSort`. |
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
   - **Vấn đề cũ:** Khối kiểm tra `if (price < 0 || double.IsNaN(price) || double.IsInfinity(price))` đặt trong Constructor và ném ngoại lệ `ArgumentException` làm chương trình dừng đột ngột ngay tại bước khởi tạo đối tượng khi chạy các bài kiểm thử ca biên.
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
  - **Phím `3` (Cập nhật sản phẩm theo ID):** Tìm đối tượng `Product` theo mã ID (không phân biệt hoa/thường); áp dụng cơ chế **kiểm tra 2 pha** (kiểm tra hợp lệ đủ cả Tên, Giá, `Rating` trước khi áp dụng; nếu có trường sai sẽ giữ nguyên toàn bộ dữ liệu cũ), riêng trường giá gọi `bst.UpdatePrice()` để tái định vị nút trên cây.
  - **Phím `4` (Xóa sản phẩm theo ID):** Gỡ sản phẩm khỏi cây bằng `bst.Remove()` và xóa đồng bộ khỏi `RawData` nếu thao tác trên cây thành công.
  - **Phím `5` (Lọc khoảng giá và xếp hạng):** Nhập khoảng `[minPrice, maxPrice]`, lọc bằng `bst.RangeSearch()` và sắp xếp giảm dần theo `Rating` bằng `ProductSorter.MergeSort()`.
  - **Phím `6` (Đối chứng trên tập dữ liệu hiện tại):** Chạy song song `BST + MergeSort` và `LinearFilter + InsertionSort` trên `RawData`, đối chiếu khớp 100% tập sản phẩm và thứ tự `Rating` giảm dần; đồng thời hiển thị `[LƯU Ý]` giải thích khi nhóm đồng hạng `Rating` khác thứ tự `Id` (do `BST + MergeSort` xếp giá tăng dần còn `LinearFilter + InsertionSort` giữ thứ tự gốc trong `RawData`).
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

5. **Chuẩn hóa mã ID, cập nhật 2 pha và đồng bộ chốt chặn IEEE 754 (commit `987abbb`):**
   - **Vấn đề:** Việc so sánh mã ID phân biệt chữ hoa/thường dễ gây bỏ sót khi nhập `sp01`; đồng thời ở các ca biên, nhập `Rating = NaN`, giá `NaN`/`±Infinity` ở Benchmark hoặc sửa tên trước khi kiểm tra giá/Rating ở `case "3"` có thể gây ghi đè dữ liệu một phần.
   - **Cách sửa:** Chuẩn hóa toàn bộ ID nhập vào bằng `.Trim().ToUpper()`, tách `case "3"` thành 2 pha (kiểm tra hợp lệ đủ 3 trường rồi mới ghi), và đồng bộ điều kiện chặn `NaN`/`±Infinity`/giá âm tại `case "2"`, `case "3"`, `case "7"`.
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
| `Left` / `Right` | `BSTNode?` | Nhánh trái (giá **nhỏ hơn**) / nhánh phải (giá **lớn hơn**). |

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

#### 3.3.4 Ví dụ minh họa trên cây BST (5 mẫu chuột)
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

Phần này ghi lại những lỗi thật mà nhóm gặp trong quá trình viết và kiểm thử. Mỗi lỗi gồm: **Vấn đề → Nguyên nhân → Cách sửa → Bài học**.

**Lỗi 1 — Giá `NaN` làm hỏng cả cây** *(commit `a00e5f7`, xác nhận ở `MT22`)*
- **Vấn đề:** Bản đầu của `Insert` chỉ chặn sản phẩm `null`. Khi thử chèn sản phẩm có giá `NaN`, các sản phẩm chèn sau đó có thể "biến mất" khi tìm kiếm. Nhóm đã mô phỏng: chèn A, `NaN`, B, C thì B và C không còn tìm thấy được.
- **Nguyên nhân:** `NaN` không lớn hơn, không nhỏ hơn, không bằng bất kỳ số nào, nên luôn bị đẩy sang nhánh phải; mọi sản phẩm chèn tiếp theo nối vào sau nó và đường đi tìm kiếm không còn đúng.
- **Cách sửa:** Thêm cổng kiểm tra `!(p.Price >= 0)` (xem 3.3.3a). Một điều kiện chặn được cả giá âm lẫn `NaN`.
- **Bài học:** Số thực (`double`) có giá trị đặc biệt mà phép so sánh thông thường không xử lý được. Với dữ liệu làm "khóa" của cây, phải kiểm tra tính hợp lệ **ngay tại cửa vào**, và nên viết điều kiện theo kiểu "chỉ nhận cái hợp lệ" (`>= 0`) thay vì "loại cái sai" (`< 0`).

**Lỗi 2 — `UpdatePrice` làm mất sản phẩm khi giá mới là `Infinity`** *(commit `0bcf7ec`, xác nhận ở `MT25`)*
- **Vấn đề:** Đổi giá một sản phẩm sang `+Infinity` thì sản phẩm biến mất khỏi cây, trong khi hàm vẫn trả về kết quả bình thường.
- **Nguyên nhân:** `UpdatePrice` ban đầu chỉ kiểm tra giá âm/`NaN`. Với `Infinity` nó cho qua, **xóa** sản phẩm khỏi cây rồi mới **chèn lại**, nhưng `Insert` lại từ chối `Infinity`. Kết quả: đã xóa mà không chèn được.
- **Cách sửa:** (1) Đồng bộ điều kiện giữa `UpdatePrice` và `Insert`; (2) **kiểm tra giá mới trước khi xóa**, nếu không hợp lệ thì thoát ngay, sản phẩm giữ nguyên.
- **Bài học:** Khi một thao tác gồm nhiều bước ("xóa rồi thêm"), phải bảo đảm **hoặc làm xong hết, hoặc không đổi gì**. Hai nơi cùng có luật kiểm tra thì phải dùng cùng một luật; sửa luật ở nơi này mà quên nơi kia sẽ sinh lỗi. Lỗi này chỉ lộ ra nhờ nhóm có test case riêng cho giá `Infinity` khi sửa giá.

**Lỗi 3 — Nên báo lỗi bằng ngoại lệ (exception) hay bỏ qua im lặng?**
- **Vấn đề:** Ý tưởng ban đầu là ném `ArgumentException` ngay trong `Product` khi giá không hợp lệ. Khi chạy các ca kiểm thử biên, chương trình dừng đột ngột ở dữ liệu xấu thay vì tiếp tục xử lý.
- **Cách sửa:** Bỏ ngoại lệ trong `Product`; đặt cổng kiểm tra tại `ProductBST.Insert`, dữ liệu xấu bị **bỏ qua** và số đếm không đổi (`MT21`, `MT22`).
- **Bài học:** `Product` chỉ nên lưu dữ liệu; cây mới là nơi cần bảo vệ khóa tìm kiếm. Đặt kiểm tra đúng chỗ cần bảo vệ thì code gọn hơn. Đổi lại, người gọi `Insert` không biết sản phẩm bị từ chối (xem mục hạn chế 3.3.7).

**Lỗi 4 — Dữ liệu thử nghiệm làm cây "trông không có ích"** *(commit `51c334e`, xác nhận ở `MT33`)*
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
| `a00e5f7` | Chặn `null`, giá âm, `NaN`, `±Infinity` tại `Insert` | `MT21`, `MT22` |
| `0bcf7ec` | Đồng bộ điều kiện chặn `Infinity` trong `UpdatePrice` | `MT25` |

**Những kinh nghiệm chung nhóm rút ra**
1. Kiểm tra dữ liệu ở **cửa vào** của cấu trúc dữ liệu, và dùng một luật chung cho mọi cửa (thêm, sửa).
2. Thao tác nhiều bước phải an toàn: **kiểm tra trước, thay đổi sau**.
3. Viết test case cho ca biên (cây rỗng, `null`, `NaN`, khoảng giá đảo ngược, trùng giá) ngay từ đầu, không đợi có lỗi mới viết.
4. Khi đo hiệu năng, nghi ngờ dữ liệu thử trước khi nghi ngờ thuật toán.
5. Mỗi lần sửa code, chạy lại toàn bộ bộ test (hồi quy) để chắc rằng không làm hỏng phần đã đúng.

#### 3.3.6 Kiểm thử & Hiệu năng liên quan đến `ProductBST`
Toàn bộ các thao tác CRUD, gom nhóm trùng giá và ca biên của `ProductBST` được kiểm chứng trực tiếp trong bộ **34 kịch bản kiểm thử thủ công (`MT01`–`MT34`)** ở Mục 4.1 (trọng tâm: `MT01`, `MT04`–`MT08`, `MT13`–`MT15`, `MT21`–`MT22`, `MT24`–`MT25`, `MT28`–`MT30`).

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

### 3.4 Module `ProductSorter.cs` — Thuật toán Sắp xếp ổn định & Lọc tuyến tính đối chứng

#### 3.4.1 Vai trò trong hệ thống

`ProductSorter.cs` (namespace `EcommercePriceSystem`) phụ trách tầng giải thuật xếp hạng và tạo luồng đối chứng hiệu năng cho toàn bộ hệ thống:

* **Xếp hạng đa tiêu chí giữ tính ổn định (`MergeSort`):** Nhận danh sách `k` sản phẩm đã có sẵn thứ tự giá tăng dần từ `ProductBST.RangeSearch` và sắp xếp giảm dần theo điểm đánh giá (`Rating`) với độ phức tạp $O(k \log k)$ trong mọi trường hợp. Khi hai sản phẩm trùng `Rating`, thuật toán bảo toàn thứ tự giá tăng dần (sản phẩm rẻ hơn đứng trước).

* **Cung cấp luồng cơ sở đối chứng (`LinearFilter` & `InsertionSort`):** Cài đặt tìm kiếm tuần tự $O(N)$ và sắp xếp chèn ổn định $O(k^2)$ làm hệ quy chiếu cho chức năng đối chứng và Benchmark (`case "6"` và `case "7"` trong `Program.cs`), giúp lượng hóa trực tiếp cách biệt giữa kiến trúc tối ưu $O(\log M + k \log k)$ và phương pháp truyền thống $O(N + k^2)$.

* **Đảm bảo an toàn dữ liệu biên:** Xử lý an toàn danh sách `null`, rỗng, một phần tử, khoảng giá đảo ngược (`min > max`) và tự động lọc bỏ các phần tử `null` xen lẫn bên trong danh sách.

#### 3.4.2 Cấu trúc lớp và phương thức

| Phương thức | Phạm vi | Mô tả chức năng | Thời gian | Bộ nhớ phụ | 
| ----- | ----- | ----- | ----- | ----- | 
| `MergeSort(List<Product> products)` | `public static` | Điểm gọi chính sắp xếp giảm dần theo `Rating` giữ tính ổn định; kiểm tra `null`, lọc phần tử `null` nội bộ và gọi đệ quy. | $O(k \log k)$ | $O(k)$ | 
| `MergeSortRecursive(result, left, right)` | `private static` | Chia đôi mảng đệ quy theo chiến lược Chia để trị (Divide & Conquer) đến khi mảng con còn $\le 1$ phần tử. | $O(k \log k)$ | $O(\log k)$ stack | 
| `Merge(result, left, mid, right)` | `private static` | Trộn hai nửa đã có thứ tự `[left..mid]` và `[mid+1..right]` theo `Rating` giảm dần với điều kiện `>=` bảo toàn tính ổn định. | $O(k)$ mỗi tầng | $O(k)$ | 
| `InsertionSort(List<Product> products)` | `public static` | Sắp xếp chèn tại chỗ giảm dần theo `Rating` giữ tính ổn định (dịch phần tử khi `<` ngặt); dùng làm mốc đối chứng với `MergeSort`. | Tốt nhất: $O(k)$ / Trung bình & xấu nhất: $O(k^2)$ | $O(1)$ | 
| `LinearFilter(products, min, max)` | `public static` | Duyệt tuần tự toàn bộ `RawData` lấy các sản phẩm có `Price` thuộc `[min, max]`, bỏ qua phần tử `null`; dùng làm mốc đối chứng với `ProductBST.RangeSearch`. | $O(N)$ | $O(k)$ kết quả | 

#### 3.4.3 Nguyên lý hoạt động & Chốt chặn tính ổn định (Stability)

**a) Chia đôi chống tràn số và điều kiện trộn ổn định trong `MergeSort`:**

```
int mid = left + (right - left) / 2; // Tránh tràn số nguyên khi (left + right) lớn

```

Tại bước trộn (`Merge`), mọi phần tử trong `leftList` đều đứng trước mọi phần tử trong `rightList` ở danh sách đầu vào (tức có `Price` nhỏ hơn hoặc bằng nhờ kết quả duyệt trung thứ tự từ `ProductBST.RangeSearch`):

```
if (leftList[i].Rating >= rightList[j].Rating)
    result[k++] = leftList[i++];
else
    result[k++] = rightList[j++];

```

* Dấu `>=` là chốt chặn bắt buộc để giữ **tính ổn định (Stability)**: khi `Rating` bằng nhau, phần tử thuộc nửa trái (giá rẻ hơn) luôn được chọn trước. Nếu sửa thành `>`, phần tử đắt hơn ở nửa phải sẽ bị đẩy lên trước, phá vỡ yêu cầu nghiệp vụ.

**b) Điều kiện dịch chuyển ổn định trong `InsertionSort`:**

```
while (j >= 0 && products[j].Rating < key.Rating)
{
    products[j + 1] = products[j];
    j--;
}
products[j + 1] = key;

```

* Vòng lặp chỉ dịch phần tử đứng trước sang phải khi `Rating` **nhỏ hơn hẳn (`<`)** `key.Rating`. Khi bằng điểm đánh giá, vòng lặp dừng lại nên thứ tự xuất hiện ban đầu được bảo toàn hoàn toàn.

**c) Phòng vệ dữ liệu biên (`null` và khoảng giá không hợp lệ):**

* Cả `MergeSort` và `InsertionSort` đều kiểm tra `if (products == null) return new List<Product>();`, sau đó loại bỏ phần tử `null` bên trong bằng `products.RemoveAll(p => p == null);` trước khi sắp xếp để ngăn `NullReferenceException`.

* `LinearFilter` thoát sớm và trả về danh sách rỗng khi `products == null || min > max`, đồng thời kiểm tra `p != null` trên từng phần tử.

#### 3.4.4 Ví dụ minh họa tính ổn định (Tập 15 sản phẩm mẫu — Menu 5, `MT03`)

Khi khởi động chương trình, `InitSampleData` nạp sẵn 15 sản phẩm mẫu (`SP01`–`SP15`). Chọn **Menu 5** với khoảng giá `[200.000đ, 500.000đ]`, `ProductBST.RangeSearch` trả về 9 sản phẩm đã tăng dần theo giá; sau khi đi qua `ProductSorter.MergeSort`, danh sách được xếp hạng như sau:

```
Nhóm 4.9★:  SP02 (250.000đ) → SP12 (250.000đ) → SP04 (450.000đ)
Nhóm 4.8★:  SP14 (210.000đ) → SP06 (300.000đ) → SP09 (420.000đ)
Các mức sau: SP07 (300.000đ | 4.6★) → SP03 (320.000đ | 4.5★) → SP13 (380.000đ | 4.2★)

```

Trong cả hai nhóm đồng hạng `4.9★` và `4.8★`, các sản phẩm có giá rẻ hơn luôn đứng trước sản phẩm đắt hơn, đồng thời hai sản phẩm cùng giá `250.000đ` (`SP02`, `SP12`) giữ nguyên thứ tự thêm ban đầu.

#### 3.4.5 Hạn chế đã biết

* `MergeSort` cấp phát hai mảng tạm `leftList` và `rightList` ở mỗi lời gọi `Merge`, tốn bộ nhớ phụ $O(k)$ và tạo thêm áp lực cho Garbage Collector khi $k$ lớn (có thể cải tiến bằng kỹ thuật tái sử dụng một mảng đệm duy nhất).

* Cả `MergeSort` và `InsertionSort` thao tác trực tiếp trên đối tượng `List<Product>` truyền vào (gồm cả `RemoveAll`). Trong chương trình hiện tại, dữ liệu gốc trong `ProductBST` và `RawData` vẫn được bảo toàn vì `RangeSearch` và `LinearFilter` luôn trả về danh sách mới độc lập, nhưng nếu gọi trực tiếp từ bên ngoài cần sao chép danh sách trước khi sắp xếp.

* `InsertionSort` có độ phức tạp $O(k^2)$ nên chỉ phù hợp làm mốc đối chứng thực nghiệm, không dùng cho luồng vận hành chính.

* Trong kịch bản giao diện thương mại điện tử chỉ cần hiển thị Top $K$ sản phẩm đầu bảng (ví dụ Top 15), có thể thay việc sắp xếp toàn bộ $k$ phần tử bằng cấu trúc Heap ($O(k \log K)$) để giảm thêm chi phí xử lý khi $k$ rất lớn.

## 4. Kiểm thử hệ thống (QA) & Kết quả Benchmark thực nghiệm

### 4.1 Bộ 34 kịch bản kiểm thử thủ công trên Menu 7 chức năng (`MT01` – `MT34`)

Toàn bộ chương trình `Program.cs` (đã cập nhật bản vá logic mới nhất tại commit `987abbb`) được kiểm thử thủ công trực tiếp qua giao diện Console (`dotnet run` hoặc `dotnet run --roll-forward Major` trên .NET 10) trên tập 15 sản phẩm mặc định (`SP01`–`SP15`, tạo 13 nút mức giá do trùng giá `250.000đ` và `300.000đ`), chia thành **7 nhóm** với **34 kịch bản**:

| Nhóm | Phạm vi kiểm thử | Mã kịch bản | Số lượng | 
| ----- | ----- | ----- | ----- | 
| **Nhóm 1** | Hiển thị danh sách 15 SP & định dạng bảng (Menu 1) | `MT01` – `MT02` | 2 | 
| **Nhóm 2** | Lọc khoảng giá, ca biên & tính ổn định `MergeSort` (Menu 5) | `MT03` – `MT09` | 7 | 
| **Nhóm 3** | Đối chứng 2 thuật toán trên tập dữ liệu hiện tại (Menu 6) | `MT10` – `MT12` | 3 | 
| **Nhóm 4** | Thêm sản phẩm mới & chặn dữ liệu biên IEEE 754 (Menu 2) | `MT13` – `MT22` | 10 | 
| **Nhóm 5** | Cập nhật sản phẩm 2 pha theo ID & dịch chuyển nút BST (Menu 3) | `MT23` – `MT27` | 5 | 
| **Nhóm 6** | Xóa sản phẩm theo ID đủ 3 trường hợp `DeleteNode` (Menu 4) | `MT28` – `MT31` | 4 | 
| **Nhóm 7** | Benchmark `1.000.000` SP, cô lập dữ liệu & thoát an toàn (Menu 7, 0) | `MT32` – `MT34` | 3 | 


### 4.2 Kết quả thực nghiệm Benchmark (`N = 1.000.000` sản phẩm — Menu 7, `MT33`)

Thực nghiệm trên tập dữ liệu giả lập `1.000.000` sản phẩm (phân bố trên `~4.991` mức giá, đã xáo trộn bằng Fisher-Yates để giữ chiều cao cây BST cân bằng quanh mức `~27`, có bước JIT Warm-up trước khi đo) tại khoảng lọc `150.000đ – 350.000đ`:

| Môi trường đo (.NET 8) | Lọc giá (`BST` vs `Linear`) | Sắp xếp (`Merge` vs `Insertion`) | Tổng thời gian & Hệ số tăng tốc | 
| ----- | ----- | ----- | ----- | 
| **Windows** | `0,3394 ms` vs `33,9600 ms` (\~100,06x) | `22,2090 ms` vs `9758,3581 ms` (\~439,39x) | `~22,5484 ms` vs `~9792,3181 ms` (**\~434,28x**) | 


## 5. Khai báo sử dụng công cụ AI

Nhóm đã sử dụng **Gemini** để gợi ý kịch bản kiểm thử trường hợp biên theo chuẩn dấu phẩy động IEEE 754, tối ưu phương pháp đo Benchmark trong C# (JIT Warm-up, tách đồng hồ `Stopwatch`), rà soát thuật toán và hỗ trợ biên tập trình bày tài liệu `README.md` cùng báo cáo tiểu luận.

Nội dung được hỗ trợ gồm: tổng hợp các ca kiểm thử dữ liệu biên (`null`, giá âm, `NaN`, `±Infinity`, khoảng giá đảo ngược), đề xuất cấu trúc tách bước đo hiệu năng trong `Program.cs`, kiểm tra tính nhất quán của điều kiện giữ tính ổn định trong `ProductSorter.cs` và biên tập khung trình bày tài liệu kỹ thuật.

Nhóm đã tự kiểm chứng bằng cách trực tiếp cài đặt và chỉnh sửa toàn bộ mã nguồn C#, thực thi thủ công bộ **34 kịch bản kiểm thử (`MT01`–`MT34`)** trên giao diện Menu 7 chức năng và chạy thực nghiệm đối chứng trên tập dữ liệu `1.000.000` sản phẩm trên môi trường máy thực tế. Nhóm chịu trách nhiệm hoàn toàn về tính đúng đắn của toàn bộ mã nguồn, kết quả kiểm thử, số liệu thực nghiệm và nội dung tài liệu.