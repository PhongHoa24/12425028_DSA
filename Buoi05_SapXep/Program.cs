using System;
using System.Text;

namespace Buoi05_SapXep_7_7_2
{
    struct SinhVien_7_1
    {
        public string MaSV;
        public string HoTen;
        public double Diem1, Diem2, Diem3;
        public double DiemTB => (Diem1 + Diem2 + Diem3) / 3.0;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Bài 1 ===");
            BaiTap1_7_7_2();
            Console.WriteLine("\n=== Bài 2 ===");
            BaiTap2_7_7_2();
        }
        // Bài 1
        static void BaiTap1_7_7_2()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            SinhVien_7_1[] ds = new SinhVien_7_1[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"--- Nhập sinh viên thứ {i + 1} ---");
                Console.Write("Mã SV: "); ds[i].MaSV = Console.ReadLine() ?? "";
                Console.Write("Họ tên: "); ds[i].HoTen = Console.ReadLine() ?? "";
                Console.Write("Điểm môn 1: "); ds[i].Diem1 = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("Điểm môn 2: "); ds[i].Diem2 = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("Điểm môn 3: "); ds[i].Diem3 = double.Parse(Console.ReadLine() ?? "0");
            }
            for (int i = 0; i < n - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[j].DiemTB > ds[maxIdx].DiemTB)
                        maxIdx = j;
                }
                SinhVien_7_1 temp = ds[i];
                ds[i] = ds[maxIdx];
                ds[maxIdx] = temp;
            }
            Console.WriteLine("\nDanh sách sinh viên theo Điểm TB từ cao xuống thấp:");
            foreach (var sv in ds)
            {
                Console.WriteLine($"{sv.MaSV} - {sv.HoTen} | ĐTB: {sv.DiemTB:F2}");
            }
        }
        // Bài 2
        static void BaiTap2_7_7_2()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            SinhVien_7_1[] ds = new SinhVien_7_1[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Mã SV {i + 1}: "); ds[i].MaSV = Console.ReadLine() ?? "";
                Console.Write($"Họ tên {i + 1}: "); ds[i].HoTen = Console.ReadLine() ?? "";
            }
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(ds[j].HoTen, ds[j + 1].HoTen, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        SinhVien_7_1 temp = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("\nDanh sách sinh viên sau khi sắp xếp theo họ tên:");
            foreach (var sv in ds)
            {
                Console.WriteLine($"{sv.MaSV} - {sv.HoTen}");
            }
        }
    }
}