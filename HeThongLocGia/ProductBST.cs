using System.Collections.Generic;

namespace EcommercePriceSystem
{
    /// <summary>
    /// Nút của cây. Mỗi nút đại diện cho MỘT mức giá duy nhất
    /// và chứa danh sách tất cả sản phẩm có cùng mức giá đó.
    /// </summary>
    public class BSTNode
    {
        public double Price;                          // Khóa của nút
        public List<Product> Items = new List<Product>(); // Các sản phẩm trùng giá
        public BSTNode? Left;                          // Cây con trái: giá NHỎ hơn
        public BSTNode? Right;                         // Cây con phải: giá LỚN hơn

        public BSTNode(double price)
        {
            Price = price;
        }
    }

    /// <summary>
    /// Cây tìm kiếm nhị phân theo khóa Price (tự cài đặt 100%).
    /// </summary>
    public class ProductBST
    {
        private BSTNode? root;

        public int Count { get; private set; }   // Tổng số sản phẩm đã chèn
        public int NodeCount { get; private set; } // Số nút (số mức giá khác nhau)

        /// <summary>
        /// Chèn sản phẩm vào cây. Dùng vòng lặp (không đệ quy) để tránh tràn ngăn xếp nếu cây bị lệch.
        /// </summary>
        public void Insert(Product p)
        {
            // Code cũ: chỉ xử lý các giá trị null, loại bỏ chúng!
            // Hạn chế: Không xử lý được các giá trị giá âm, NaN, Infinity!
            // if (p == null) return; // Bỏ qua sản phẩm rỗng để tránh NullReferenceException

            // Code mới: Xử lý null, giá âm, NaN, Infinity! Tránh sập chương trình!!
            if(p == null || !(p.Price >= 0) || double.IsInfinity(p.Price)) return;

            Count++;
                
            if (root == null)
            {
                root = new BSTNode(p.Price);
                root.Items.Add(p);
                NodeCount++;
                return;
            }

            BSTNode cur = root;
            while (true)
            {
                if (p.Price == cur.Price)
                {
                    // Trùng giá: KHÔNG tạo nút mới, gom vào danh sách của nút hiện tại
                    cur.Items.Add(p);
                    return;
                }
                else if (p.Price < cur.Price)
                {
                    if (cur.Left == null)
                    {
                        cur.Left = new BSTNode(p.Price);
                        cur.Left.Items.Add(p);
                        NodeCount++;
                        return;
                    }
                    cur = cur.Left;
                }
                else
                {
                    if (cur.Right == null)
                    {
                        cur.Right = new BSTNode(p.Price);
                        cur.Right.Items.Add(p);
                        NodeCount++;
                        return;
                    }
                    cur = cur.Right;
                }
            }
        }

        /// <summary>
        /// Lọc các sản phẩm có giá trong [min, max].
        /// Độ phức tạp O(log n + k). Kết quả tự động TĂNG DẦN theo giá
        /// nhờ duyệt trung thứ tự (Trái -> Gốc -> Phải).
        /// Min > Max hoặc cây rỗng -> trả về danh sách rỗng.
        /// </summary>
        public List<Product> RangeSearch(double min, double max)
        {
            List<Product> result = new List<Product>();
            if (min > max) return result; // Ca biên: khoảng giá không hợp lệ
            Search(root, min, max, result);
            return result;
        }

        private void Search(BSTNode? node, double min, double max, List<Product> result)
        {
            if (node == null) return;

            // CẮT NHÁNH TRÁI: chỉ đi trái nếu node.Price > min.
            // Nếu node.Price <= min thì toàn bộ cây con trái có giá < node.Price <= min
            // => chắc chắn nằm ngoài khoảng, bỏ qua hoàn toàn.
            if (node.Price > min)
                Search(node.Left, min, max, result);

            // XỬ LÝ NÚT GIỮA: nếu giá nằm trong [min, max] thì lấy toàn bộ sản phẩm của nút.
            if (node.Price >= min && node.Price <= max)
                result.AddRange(node.Items);

            // CẮT NHÁNH PHẢI: chỉ đi phải nếu node.Price < max.
            // Nếu node.Price >= max thì toàn bộ cây con phải có giá > node.Price >= max
            // => chắc chắn nằm ngoài khoảng, bỏ qua hoàn toàn.
            if (node.Price < max)
                Search(node.Right, min, max, result);
        }

        /// <summary>Chiều cao cây (dùng để minh họa cây có cân bằng hay không).</summary>
        public int Height()
        {
            return Height(root);
        }

        private int Height(BSTNode? node)
        {
            if (node == null) return 0;
            int l = Height(node.Left);
            int r = Height(node.Right);
            return 1 + (l > r ? l : r);
        }
        // ================= CRUD: ĐỌC / SỬA / XÓA =================
        // (Create = Insert, Read = FindByPrice + RangeSearch, Update = UpdatePrice, Delete = Remove)

        /// <summary>
        /// ĐỌC: tìm nút có đúng mức giá price. Không có thì trả về null. O(h).
        /// </summary>
        private BSTNode? FindNode(double price)
        {
            BSTNode? cur = root;
            while (cur != null)
            {
                if (price == cur.Price) return cur;
                cur = (price < cur.Price) ? cur.Left : cur.Right;
            }
            return null;
        }

        /// <summary>
        /// ĐỌC: lấy tất cả sản phẩm có đúng mức giá price (không có thì trả về danh sách rỗng).
        /// Trả về BẢN SAO để bên ngoài không làm hỏng danh sách bên trong nút.
        /// </summary>
        public List<Product> FindByPrice(double price)
        {
            BSTNode? node = FindNode(price);
            if (node == null) return new List<Product>();
            return new List<Product>(node.Items);
        }

        /// <summary>
        /// XÓA: xóa một sản phẩm khỏi cây. Trả về true nếu xóa được, false nếu không tìm thấy.
        /// Bước 1: bỏ sản phẩm khỏi danh sách Items của nút cùng giá.
        /// Bước 2: nếu Items rỗng thì nút không còn ý nghĩa, xóa hẳn nút khỏi cây.
        /// Lưu ý: chỉ xóa khỏi CÂY, không xóa khỏi danh sách RawData của chương trình.
        /// </summary>
        public bool Remove(Product p)
        {
            if (p == null) return false;

            BSTNode? node = FindNode(p.Price);
            if (node == null) return false;

            // List.Remove so sánh theo tham chiếu (Product không override Equals),
            // nên chỉ xóa đúng đối tượng p. Các phần tử còn lại giữ nguyên thứ tự.
            if (!node.Items.Remove(p)) return false;
            Count--;

            // Nút hết sản phẩm thì gỡ nút khỏi cây
            if (node.Items.Count == 0)
            {
                DeleteNode(p.Price);
                NodeCount--;
            }
            return true;
        }

        /// <summary>
        /// Xóa hẳn nút có khóa price khỏi cây (dùng vòng lặp). Có 3 trường hợp:
        /// TH1: nút là lá, gỡ nút.
        /// TH2: nút có 1 con, nối con đó lên nút cha.
        /// TH3: nút có 2 con, thay bằng NÚT KẾ CẬN (nút nhỏ nhất ở cây con phải).
        /// </summary>
        private void DeleteNode(double price)
        {
            // Tìm nút cần xóa và nút cha của nó
            BSTNode? parent = null;
            BSTNode? node = root;
            while (node != null && node.Price != price)
            {
                parent = node;
                node = (price < node.Price) ? node.Left : node.Right;
            }
            if (node == null) return;

            if (node.Left != null && node.Right != null)
            {
                // TH3: tìm nút kế cận = nút trái nhất của cây con phải.
                // Chọn nó vì là giá lớn hơn kế tiếp, đặt vào vị trí này vẫn giữ đúng: trái < nút < phải.
                BSTNode succParent = node;
                BSTNode succ = node.Right;
                while (succ.Left != null)
                {
                    succParent = succ;
                    succ = succ.Left;
                }

                // Chép khóa và danh sách sản phẩm của nút kế cận lên nút cần xóa
                node.Price = succ.Price;
                node.Items = succ.Items;

                // Gỡ nút kế cận khỏi vị trí cũ (nó không có con trái, chỉ có thể có con phải)
                if (succParent.Left == succ) succParent.Left = succ.Right;
                else succParent.Right = succ.Right;
                return;
            }

            // TH1 + TH2: có tối đa 1 con. Nếu không có con trái thì lấy con phải (có thể là null = lá).
            BSTNode? child = (node.Left != null) ? node.Left : node.Right;
            if (parent == null) root = child;               // xóa chính nút gốc
            else if (parent.Left == node) parent.Left = child;
            else parent.Right = child;
        }

        /// <summary>
        /// SỬA: đổi giá của sản phẩm. Vì cây sắp xếp theo giá nên phải xóa sản phẩm khỏi vị trí cũ
        /// (theo giá cũ) rồi chèn lại theo giá mới. Trả về false nếu giá mới không hợp lệ
        /// (âm hoặc NaN) hoặc không tìm thấy sản phẩm trong cây; khi đó sản phẩm giữ nguyên.
        /// (Sửa Name hoặc Rating thì không ảnh hưởng cây, chỉ cần gán trực tiếp.)
        /// </summary>
        public bool UpdatePrice(Product p, double newPrice)
        {
            // Code cũ: !(newPrice >= 0) chỉ chặn được giá âm và NaN, để lọt Infinity
            // làm sản phẩm bị Remove khỏi cây nhưng lại bị Insert từ chối (lỗi TC27).
            // if (p == null || !(newPrice >= 0)) return false;

            // Code mới: Đồng bộ điều kiện chặn null, giá âm, NaN và Infinity với hàm Insert
            if (p == null || !(newPrice >= 0) || double.IsInfinity(newPrice)) return false;
                        
            if (!Remove(p)) return false;   // phải xóa TRƯỚC khi đổi giá, vì Remove tìm theo giá cũ
            p.Price = newPrice;
            Insert(p);
            return true;
        }
    }
}