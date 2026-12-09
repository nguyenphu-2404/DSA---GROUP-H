using System.Collections.Generic;
using System;

namespace EcommercePriceSystem
{
    // - MergeSort: xếp giảm dần theo Rating, O(k log k), ổn định.
    // - InsertionSort: xếp giảm dần theo Rating, O(k^2), ổn định (dùng làm mốc đối chứng với MergeSort).
    // - LinearFilter: lọc khoảng giá tuần tự O(n), dùng để so tốc độ với BST.
    public class ProductSorter
    {
        // Merge Sort giảm dần theo Rating, O(k log k) mọi trường hợp.
        // Sắp xếp trực tiếp trên danh sách đầu vào và trả về chính nó.
        // Ca biên: null -> danh sách rỗng mới; lọc bỏ phần tử null bên trong; rỗng hoặc 1 phần tử -> trả về nguyên trạng.
        public static List<Product> MergeSort(List<Product> products)
        {
            if (products == null)
                return new List<Product>();

            // Lọc bỏ phần tử null bên trong danh sách (nếu có) để tránh NullReferenceException
            products.RemoveAll(p => p == null);

            if (products.Count <= 1)
                return products;

            MergeSortRecursive(products, 0, products.Count - 1);
            return products;
        }

        // Chia (Divide): chia đôi đệ quy đến khi còn 1 phần tử, rồi trộn ngược lên.
        private static void MergeSortRecursive(List<Product> result, int left, int right)
        {
            if (left >= right) return; // Dừng: mảng con ≤ 1 phần tử đã có thứ tự

            int mid = left + (right - left) / 2; // Tránh tràn số khi (left + right) quá lớn

            MergeSortRecursive(result, left, mid);       // Sắp xếp nửa trái
            MergeSortRecursive(result, mid + 1, right);  // Sắp xếp nửa phải
            Merge(result, left, mid, right);             // Trộn hai nửa đã có thứ tự
        }

        // Trộn (Combine): gộp [left..mid] và [mid+1..right] theo Rating giảm dần.
        // Dùng bộ nhớ phụ O(k).
        private static void Merge(List<Product> result, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            // Sao chép hai nửa sang mảng phụ
            Product[] leftList = new Product[n1];
            Product[] rightList = new Product[n2];

            for (int x = 0; x < n1; x++)
                leftList[x] = result[left + x];

            for (int y = 0; y < n2; y++)
                rightList[y] = result[mid + 1 + y];

            int i = 0;     // Con trỏ leftList
            int j = 0;     // Con trỏ rightList
            int k = left;  // Con trỏ ghi vào result

            while (i < n1 && j < n2)
            {
                // Giữ tính ổn định: dùng >= để khi Rating bằng nhau, phần tử bên trái
                // (giá thấp hơn theo thứ tự BST) được xếp trước, bảo toàn thứ tự giá tăng dần.
                // Nếu đổi thành > thì phần tử giá cao bên phải sẽ nhảy lên trước.
                if (leftList[i].Rating >= rightList[j].Rating)
                    result[k++] = leftList[i++];
                else
                    result[k++] = rightList[j++];
            }

            // Chép phần còn lại của nửa trái (nếu có)
            while (i < n1)
                result[k++] = leftList[i++];

            // Chép phần còn lại của nửa phải (nếu có)
            while (j < n2)
                result[k++] = rightList[j++];
        }

        // Insertion Sort (Sắp xếp chèn) giảm dần theo Rating, độ phức tạp trung bình & xấu nhất O(k^2), không gian phụ O(1).
        // Dùng làm mốc đối chứng trực tiếp với MergeSort O(k log k) trong luồng truyền thống (LinearFilter + InsertionSort).
        public static List<Product> InsertionSort(List<Product> products)
        {
            if (products == null)
                return new List<Product>();

            // Lọc bỏ phần tử null bên trong danh sách (nếu có) để đồng bộ độ an toàn với MergeSort và LinearFilter
            products.RemoveAll(p => p == null);

            if (products.Count <= 1)
                return products;

            for (int i = 1; i < products.Count; i++)
            {
                Product key = products[i];
                int j = i - 1;

                // Giữ tính ổn định: chỉ dịch phần tử sang phải khi Rating nhỏ hơn hẳn (<) key.Rating.
                // Nếu Rating bằng nhau thì dừng lại để giữ nguyên thứ tự xuất hiện ban đầu.
                while (j >= 0 && products[j].Rating < key.Rating)
                {
                    products[j + 1] = products[j];
                    j--;
                }
                products[j + 1] = key;
            }

            return products;
        }

        // Lọc sản phẩm có giá trong [min, max] bằng duyệt tuần tự, O(n).
        // Dùng làm mốc đối chứng với ProductBST.RangeSearch, O(log n + k).
        public static List<Product> LinearFilter(List<Product> products, double min, double max)
        {
            List<Product> result = new List<Product>();

            // Ca biên: danh sách null hoặc khoảng giá không hợp lệ (min > max)
            if (products == null || min > max)
                return result;

            // Kiểm tra từng phần tử từ đầu đến cuối, bỏ qua phần tử null
            for (int i = 0; i < products.Count; i++)
            {
                Product p = products[i];
                if (p != null && p.Price >= min && p.Price <= max)
                    result.Add(p);
            }

            return result;
        }
    }
}