using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Buoi05_TimKiem_ThucHanh
{
    struct DanhBa
    {
        public string Ten;
        public string SoDienThoai;
    }
    class SinhVien_BST
    {
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public double DiemTB { get; set; }
        public override string ToString() => $"{MaSV} | {TenSV} | ĐTB: {DiemTB:F2}";
    }

    class BSTNode_SV
    {
        public SinhVien_BST Data;
        public BSTNode_SV Left, Right;
        public BSTNode_SV(SinhVien_BST sv)
        {
            Data = sv;
            Left = Right = null;
        }
    }
    struct SinhVien_5_3
    {
        public string MaSV;
        public string Ten;
        public string NgaySinh;
        public string QueQuan;
        public string Lop;
        public double DiemTB;
    }
    class NodeSV_B6
    {
        public SinhVien_5_3 Data;
        public NodeSV_B6 Left, Right;
        public NodeSV_B6(SinhVien_5_3 sv)
        {
            Data = sv;
            Left = Right = null;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Bài 1 ===");
            Bai1();
            Console.WriteLine("\n=== Bài 2 ===");
            Bai2();
            Console.WriteLine("\n=== Bài 3 ===");
            Bai3();
            Console.WriteLine("\n=== Bài 4 ===");
            Bai4();
            Console.WriteLine("\n=== Bài 5 ===");
            Bai5();
            Console.WriteLine("\n=== Bài 6 ===");
            Bai6();
        }
        // Bài 1
        static void Bai1()
        {
            List<DanhBa> ds = new List<DanhBa>();
            void HienThiDanhBa()
            {
                if (ds.Count == 0) { Console.WriteLine("Danh bạ trống."); return; }
                foreach (var item in ds)
                    Console.WriteLine($"  - {item.Ten}: {item.SoDienThoai}");
            }
            void SapXepTheoTen()
            {
                for (int i = 0; i < ds.Count - 1; i++)
                {
                    for (int j = i + 1; j < ds.Count; j++)
                    {
                        if (string.Compare(ds[i].Ten, ds[j].Ten, StringComparison.OrdinalIgnoreCase) > 0)
                        {
                            DanhBa tmp = ds[i];
                            ds[i] = ds[j];
                            ds[j] = tmp;
                        }
                    }
                }
            }
            int TimNhiPhanTheoTen(string tenCanTim)
            {
                int left = 0, right = ds.Count - 1;
                while (left <= right)
                {
                    int mid = left + (right - left) / 2;
                    int cmp = string.Compare(ds[mid].Ten, tenCanTim, StringComparison.OrdinalIgnoreCase);
                    if (cmp == 0) return mid;
                    if (cmp < 0) left = mid + 1;
                    else right = mid - 1;
                }
                return -1;
            }
            while (true)
            {
                Console.WriteLine("\n--- QUẢN LÝ DANH BẠ ---");
                Console.WriteLine("1. Nhập / Thêm người dùng");
                Console.WriteLine("2. Tìm kiếm tuần tự (theo tên hoặc SĐT)");
                Console.WriteLine("3. Sắp xếp theo tên & Tìm kiếm nhị phân theo tên");
                Console.WriteLine("4. Xóa người dùng theo tên");
                Console.WriteLine("5. Hiển thị danh bạ");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine() ?? "";
                if (chon == "1")
                {
                    Console.Write("Nhập tên: "); string ten = Console.ReadLine() ?? "";
                    Console.Write("Nhập SĐT: "); string sdt = Console.ReadLine() ?? "";
                    ds.Add(new DanhBa { Ten = ten, SoDienThoai = sdt });
                }
                else if (chon == "2")
                {
                    Console.Write("Nhập tên hoặc SĐT cần tìm: ");
                    string key = Console.ReadLine() ?? "";
                    bool timThay = false;
                    foreach (var item in ds)
                    {
                        if (item.Ten.Equals(key, StringComparison.OrdinalIgnoreCase) || item.SoDienThoai == key)
                        {
                            Console.WriteLine($"Tìm thấy: {item.Ten} - {item.SoDienThoai}");
                            timThay = true;
                        }
                    }
                    if (!timThay) Console.WriteLine("Không tìm thấy!");
                }
                else if (chon == "3")
                {
                    SapXepTheoTen();
                    Console.WriteLine("Đã sắp xếp danh bạ theo tên.");
                    Console.Write("Nhập tên cần tìm nhị phân: ");
                    string ten = Console.ReadLine() ?? "";
                    int idx = TimNhiPhanTheoTen(ten);
                    Console.WriteLine(idx != -1
                        ? $"Tìm thấy tại vị trí {idx}: {ds[idx].Ten} - {ds[idx].SoDienThoai}"
                        : "Không tìm thấy!");
                }
                else if (chon == "4")
                {
                    Console.Write("Nhập tên cần xóa: ");
                    string tenXoa = Console.ReadLine() ?? "";
                    int removed = ds.RemoveAll(x => x.Ten.Equals(tenXoa, StringComparison.OrdinalIgnoreCase));
                    Console.WriteLine(removed > 0 ? $"Đã xóa {removed} mục." : "Không tìm thấy để xóa.");
                }
                else if (chon == "5") HienThiDanhBa();
                else if (chon == "0") break;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
        // Bài 2
        static void Bai2()
        {
            BSTNode_SV root = null;
            BSTNode_SV InsertBST(BSTNode_SV node, SinhVien_BST sv)
            {
                if (node == null) return new BSTNode_SV(sv);
                int cmp = string.Compare(sv.MaSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp < 0) node.Left = InsertBST(node.Left, sv);
                else if (cmp > 0) node.Right = InsertBST(node.Right, sv);
                else Console.WriteLine("Mã sinh viên đã tồn tại!");
                return node;
            }
            BSTNode_SV SearchBST(BSTNode_SV node, string maSV)
            {
                if (node == null) return null;
                int cmp = string.Compare(maSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return node;
                return cmp < 0 ? SearchBST(node.Left, maSV) : SearchBST(node.Right, maSV);
            }
            BSTNode_SV FindMin(BSTNode_SV node)
            {
                while (node.Left != null) node = node.Left;
                return node;
            }
            BSTNode_SV DeleteBST(BSTNode_SV node, string maSV)
            {
                if (node == null) return null;
                int cmp = string.Compare(maSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp < 0) node.Left = DeleteBST(node.Left, maSV);
                else if (cmp > 0) node.Right = DeleteBST(node.Right, maSV);
                else
                {
                    if (node.Left == null) return node.Right;
                    if (node.Right == null) return node.Left;

                    BSTNode_SV minRight = FindMin(node.Right);
                    node.Data = minRight.Data;
                    node.Right = DeleteBST(node.Right, minRight.Data.MaSV);
                }
                return node;
            }
            void InorderLNR(BSTNode_SV node)
            {
                if (node == null) return;
                InorderLNR(node.Left);
                Console.WriteLine("  " + node.Data);
                InorderLNR(node.Right);
            }
            while (true)
            {
                Console.WriteLine("\n--- QUẢN LÝ SINH VIÊN BST ---");
                Console.WriteLine("1. Thêm sinh viên mới");
                Console.WriteLine("2. Tìm kiếm sinh viên theo Mã SV");
                Console.WriteLine("3. Xóa sinh viên theo Mã SV");
                Console.WriteLine("4. Hiển thị danh sách (tăng dần theo Mã SV)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine() ?? "";
                if (chon == "1")
                {
                    Console.Write("Mã SV: "); string ma = Console.ReadLine() ?? "";
                    Console.Write("Tên SV: "); string ten = Console.ReadLine() ?? "";
                    Console.Write("Điểm TB: "); double dtb = double.Parse(Console.ReadLine() ?? "0");
                    root = InsertBST(root, new SinhVien_BST { MaSV = ma, TenSV = ten, DiemTB = dtb });
                }
                else if (chon == "2")
                {
                    Console.Write("Nhập Mã SV cần tìm: ");
                    string ma = Console.ReadLine() ?? "";
                    var found = SearchBST(root, ma);
                    Console.WriteLine(found != null ? "Tìm thấy: " + found.Data : "Không tìm thấy sinh viên!");
                }
                else if (chon == "3")
                {
                    Console.Write("Nhập Mã SV cần xóa: ");
                    string ma = Console.ReadLine() ?? "";
                    root = DeleteBST(root, ma);
                    Console.WriteLine("Đã thực hiện thao tác xóa.");
                }
                else if (chon == "4")
                {
                    Console.WriteLine("Danh sách sinh viên trên cây (LNR):");
                    InorderLNR(root);
                }
                else if (chon == "0") break;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
        // Bài 3
        static void Bai3()
        {
            Console.Write("Nhập số lượng phần tử n: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"arr[{i}] = ");
                arr[i] = int.Parse(Console.ReadLine() ?? "0");
            }
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            Console.WriteLine("Mảng sau khi sắp xếp tăng dần: " + string.Join(" ", arr));
        }
        // Bài 4
        static void Bai4()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            SinhVien_5_3[] ds = new SinhVien_5_3[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"--- Sinh viên {i + 1} ---");
                Console.Write("Mã SV: "); ds[i].MaSV = Console.ReadLine() ?? "";
                Console.Write("Tên: "); ds[i].Ten = Console.ReadLine() ?? "";
                Console.Write("Ngày sinh: "); ds[i].NgaySinh = Console.ReadLine() ?? "";
                Console.Write("Quê quán: "); ds[i].QueQuan = Console.ReadLine() ?? "";
                Console.Write("Lớp: "); ds[i].Lop = Console.ReadLine() ?? "";
                Console.Write("Điểm TB: "); ds[i].DiemTB = double.Parse(Console.ReadLine() ?? "0");
            }
            void HoanDoi(ref SinhVien_5_3 a, ref SinhVien_5_3 b)
            {
                SinhVien_5_3 tmp = a; a = b; b = tmp;
            }
            void InDS(string tieuDe)
            {
                Console.WriteLine($"\n{tieuDe}:");
                foreach (var sv in ds)
                    Console.WriteLine($"  {sv.MaSV} | {sv.Ten} | {sv.NgaySinh} | {sv.QueQuan} | {sv.Lop} | ĐTB: {sv.DiemTB:F2}");
            }
            for (int i = 0; i < n - 1; i++)
                for (int j = i + 1; j < n; j++)
                    if (string.Compare(ds[i].Ten, ds[j].Ten, StringComparison.OrdinalIgnoreCase) > 0)
                        HoanDoi(ref ds[i], ref ds[j]);
            InDS("1. Sắp xếp theo Tên (A-Z)");
            for (int i = 0; i < n - 1; i++)
                for (int j = i + 1; j < n; j++)
                    if (string.Compare(ds[i].MaSV, ds[j].MaSV, StringComparison.OrdinalIgnoreCase) > 0)
                        HoanDoi(ref ds[i], ref ds[j]);
            InDS("2. Sắp xếp theo Mã SV (tăng dần)");
            for (int i = 0; i < n - 1; i++)
                for (int j = i + 1; j < n; j++)
                    if (ds[i].DiemTB < ds[j].DiemTB)
                        HoanDoi(ref ds[i], ref ds[j]);
            InDS("3. Sắp xếp theo Điểm TB (giảm dần)");
        }
        // Bài 5
        static void Bai5()
        {
            Console.Write("Nhập số lượng phần tử n: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"arr[{i}] = ");
                arr[i] = int.Parse(Console.ReadLine() ?? "0");
            }
            Console.Write("Nhập giá trị X cần tìm: ");
            int x = int.Parse(Console.ReadLine() ?? "0");
            int posLinear = -1;
            for (int i = 0; i < n; i++)
            {
                if (arr[i] == x) { posLinear = i; break; }
            }
            Console.WriteLine(posLinear != -1
                ? $"[Linear Search] Tìm thấy {x} tại vị trí: {posLinear}"
                : $"[Linear Search] Không tồn tại {x}");
            Array.Sort(arr);
            Console.WriteLine("Mảng sau khi sắp xếp tăng dần: " + string.Join(" ", arr));
            int left = 0, right = n - 1, posBinary = -1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (arr[mid] == x) { posBinary = mid; break; }
                if (arr[mid] < x) left = mid + 1;
                else right = mid - 1;
            }
            Console.WriteLine(posBinary != -1
                ? $"[Binary Search] Tìm thấy {x} tại vị trí: {posBinary}"
                : $"[Binary Search] Không tồn tại {x}");
        }
        // Bài 6
        static void Bai6()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            SinhVien_5_3[] ds = new SinhVien_5_3[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"--- Sinh viên {i + 1} ---");
                Console.Write("Mã SV: "); ds[i].MaSV = Console.ReadLine() ?? "";
                Console.Write("Tên: "); ds[i].Ten = Console.ReadLine() ?? "";
                Console.Write("Lớp: "); ds[i].Lop = Console.ReadLine() ?? "";
                Console.Write("Điểm TB: "); ds[i].DiemTB = double.Parse(Console.ReadLine() ?? "0");
            }
            Console.WriteLine("\nDanh sách sinh viên có Điểm TB > 7:");
            foreach (var sv in ds)
            {
                if (sv.DiemTB > 7.0)
                    Console.WriteLine($"  {sv.MaSV} - {sv.Ten} ({sv.Lop}) | ĐTB: {sv.DiemTB:F2}");
            }
            NodeSV_B6 ChenNode(NodeSV_B6 root, SinhVien_5_3 sv)
            {
                if (root == null) return new NodeSV_B6(sv);
                int cmp = string.Compare(sv.MaSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp < 0) root.Left = ChenNode(root.Left, sv);
                else if (cmp > 0) root.Right = ChenNode(root.Right, sv);
                return root;
            }
            NodeSV_B6 TimKiemBST(NodeSV_B6 root, string maSV)
            {
                if (root == null) return null;
                int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return root;
                return cmp < 0 ? TimKiemBST(root.Left, maSV) : TimKiemBST(root.Right, maSV);
            }
            NodeSV_B6 caySV = null;
            foreach (var sv in ds)
            {
                caySV = ChenNode(caySV, sv);
            }
            Console.Write("\nNhập Mã SV cần tìm trong cây BST: ");
            string maCanTim = Console.ReadLine() ?? "";
            NodeSV_B6 kq = TimKiemBST(caySV, maCanTim);
            if (kq != null)
                Console.WriteLine($"Tìm thấy trên cây: {kq.Data.MaSV} - {kq.Data.Ten} | Lớp: {kq.Data.Lop} | ĐTB: {kq.Data.DiemTB:F2}");
            else
                Console.WriteLine("Không tìm thấy sinh viên có mã này!");
        }
    }
}