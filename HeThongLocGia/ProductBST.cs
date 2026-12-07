using System.Collections.Generic;
using System; // Updated-1 by Khoi

namespace EcommercePriceSystem
{
    /// <summary>
    /// Nút của cây. Mỗi nút đại diện cho MỘT mức giá duy nhất
    /// và chứa danh sách tất cả sản phẩm có cùng mức giá đó.
    /// Việc này làm cho cây gọn đi do nếu đầu vào chỉ có 10 mức giá thì chỉ có 10 nút!!!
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
    /// Tính chất bất biến: với mọi nút u, khóa cây con trái < u < khóa cây con phải.
    /// </summary>
    public class ProductBST
    {
        // private dùng để giữ cho biến này bên trong class không bị lọt ra ngoài đề phòng
        // đề phòng trường hợp gán bậy bst.root = null là mất luôn dữ liệu của các nút dưới!  
        private BSTNode root; 
        // Đếm tổng số sản phẩm đã được nạp vào cây. Được phép get để in ra thống kê, nhưng
        // chỉ nội bộ trong class này mới được tăng biến đếm mỗi lần chen vào hàng - private.
        public int Count { get; private set; }
        // Đếm số node chứa từng mức giá khác nhau
        public int NodeCount { get; private set; }

        /// <summary>
        /// Chèn sản phẩm vào cây. Dùng vòng lặp (không đệ quy) để tránh
        /// tràn ngăn xếp nếu cây bị lệch.
        /// Lưu ý: hàm Insert chỉ xử lý cho một sản phẩm duy nhất trong mỗi lần thực hiện. Nên nó sẽ
        /// được gọi đi gọi lại n lần với n sản phẩm được tạo
        /// </summary>
        public void Insert(Product p)
        {
            // Bỏ qua sản phẩm không tồn tại để tránh NullReferenceException
            if (p == null) return;
            // Tăng biến số lượng sản phẩm
            Count++;

            // dòng if này chỉ chạy đúng 1 lần cho sản phẩm đầu tiên được thêm vào để đặt làm root.
            // Vì lúc này root đang trống hoàn toàn
            if (root == null)
            {
                // Đặt giá của sản phẩm đầu tiên là root
                root = new BSTNode(p.Price);
                // Thêm sản phẩm p vào bên trong Items của nút gốc vừa dựng.
                root.Items.Add(p);
                // Tăng biến số lượng Node.
                NodeCount++;
                return;
            }

            // Dùng một biến cur (current - nút hiện tại đang đứng) để di chuyển thay cho root.
            BSTNode cur = root;
            // while chạy qua từng tầng của cây cho đến khi tìm được chỗ để đặt p, gặp return thoát khỏi Insert.
            while (true)
            {
                // Nếu giá của sản phẩm bằng giá node
                if (p.Price == cur.Price)
                {
                    // Trùng giá: không tạo nút mới, gom vào danh sách của nút hiện tại
                    cur.Items.Add(p);
                    // Thêm vào xong thì return thoát hàm Insert
                    return;
                }
                // Nếu giá sản phẩm nhỏ hơn giá nút
                else if (p.Price < cur.Price)
                {
                    // Nhánh bên trái chưa có thêm node thì tạo thêm
                    if (cur.Left == null)
                    {
                        // Khởi tạo node mới bên trái
                        cur.Left = new BSTNode(p.Price);
                        // thêm sản phẩm p vào list.
                        cur.Left.Items.Add(p);
                        // tăng số lượng node lên
                        NodeCount++;
                        return;
                    }
                    // nếu bên trái có nhánh thì di chuyển biến cur xuống node bên trái dưới nó.
                    cur = cur.Left;
                }
                // Trường hợp còn lại là giá của p lớn hơn giá của node.
                else
                {
                    // Nếu chưa có node bên phải phía dưới thì tạo thêm
                    if (cur.Right == null)
                    {
                        // Khởi tạo thêm node phía dướ bên phải
                        cur.Right = new BSTNode(p.Price);
                        // Thêm p vào list
                        cur.Right.Items.Add(p);
                        // Tăng số lượng node lên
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
            // Khởi tạo một list để đi xuyên suốt hàm Search bên dưới, nhặt được cái nào thoả
            // điều kiện là cho vào result.
            List<Product> result = new List<Product>();
            // Nếu người dùng nhập min > max thì trả về luôn cái list rỗng, khỏi phải duyệt.
            if (min > max) return result;
            // Đưa min, max, root và cái giỏ hàng result chứa sản phẩm cho hàm Search.
            Search(root, min, max, result);
            // Sau khi hàm Search thực thi xong thì trả kết quả về cho Program.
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

        /// <summary> Chiều cao cây (dùng để minh họa cây có cân bằng hay không).</summary>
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