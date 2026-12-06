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
        public BSTNode Left;                           // Cây con trái: giá NHỎ hơn
        public BSTNode Right;                          // Cây con phải: giá LỚN hơn

        public BSTNode(double price)
        {
            Price = price;
        }
    }

    /// <summary>
    /// Cây tìm kiếm nhị phân theo khóa Price (tự cài đặt 100%).
    /// Tính chất bất biến: với mọi nút u, khóa cây con trái &lt; u &lt; khóa cây con phải.
    /// </summary>
    public class ProductBST
    {
        private BSTNode root;

        public int Count { get; private set; }   // Tổng số sản phẩm đã chèn
        public int NodeCount { get; private set; } // Số nút (số mức giá khác nhau)

        /// <summary>
        /// Chèn sản phẩm vào cây. Dùng vòng lặp (không đệ quy) để tránh
        /// tràn ngăn xếp nếu cây bị lệch.
        /// </summary>
        public void Insert(Product p)
        {
            if (p == null) return; // Bỏ qua sản phẩm rỗng để tránh NullReferenceException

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

        private void Search(BSTNode node, double min, double max, List<Product> result)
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

        private int Height(BSTNode node)
        {
            if (node == null) return 0;
            int l = Height(node.Left);
            int r = Height(node.Right);
            return 1 + (l > r ? l : r);
        }
    }
}