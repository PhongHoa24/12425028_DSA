using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi03_Stack_Queue
{
    class StackFrame
    {
        public string TenHam { get; set; }
        public string ThamSo { get; set; }
        public string DiaChiTraVe { get; set; }
        public StackFrame(string tenHam, string thamSo, string diaChiTraVe)
        {
            TenHam = tenHam;
            ThamSo = thamSo;
            DiaChiTraVe = diaChiTraVe;
        }
        public override string ToString()
        {
            return $"{TenHam}({ThamSo}) [Tra ve -> {DiaChiTraVe}]";
        }
    }
    class DataPacket
    {
        public int Id { get; set; }
        public string NoiDung { get; set; }
        public bool BiLoi { get; set; }
        public DataPacket(int id, string noiDung, bool biLoi = false)
        {
            Id = id;
            NoiDung = noiDung;
            BiLoi = biLoi;
        }
    }
    class KhachHang
    {
        public int SoThuTu { get; set; }
        public string HoTen { get; set; }
        public string ThoiGianDen { get; set; }
        public string LoaiDichVu { get; set; }
        public KhachHang(int stt, string hoTen, string thoiGianDen, string loaiDichVu)
        {
            SoThuTu = stt;
            HoTen = hoTen;
            ThoiGianDen = thoiGianDen;
            LoaiDichVu = loaiDichVu;
        }
        public override string ToString()
        {
            return $"[STT {SoThuTu}] {HoTen} | Den: {ThoiGianDen} | DV: {LoaiDichVu}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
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
            Console.WriteLine("\n=== Bài 4 ===");
            Bai4_TuThucHanh();
            Console.WriteLine("\n=== Bài 5 ===");
            Bai5_TuThucHanh();
            Console.WriteLine("\n=== Bài 6 ===");
            Bai6_TuThucHanh();
            Console.WriteLine("\n=== Bài 7 ===");
            Bai7_TuThucHanh();
            Console.WriteLine("\n=== Bài 8 ===");
            Bai8_TuThucHanh();
            Console.WriteLine("\n=== Bài 9 ===");
            Bai9_TuThucHanh();
            Console.WriteLine("\n=== Bài 10 ===");
            Bai10_TuThucHanh();
            Console.WriteLine("\n=== Bài 11 ===");
            Bai11_TuThucHanh();
        }
        // Bài 1
        static bool KiemTraNgoacHopLe(string bieuThuc)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in bieuThuc)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;
                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == ']' && top != '[') ||
                        (c == '}' && top != '{'))
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;
        }

        static void Bai1()
        {
            Console.Write("Hãy nhập biểu thức cần kiểm tra: ");
            string bt1 = Console.ReadLine() ?? "";
            Console.WriteLine($"{bt1} -> {(KiemTraNgoacHopLe(bt1) ? "Hợp lệ" : "Không hợp lệ")}");
        }
        // Bài 2
        static void Bai2()
        {
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string currentPage = "Trang chủ";
            void TruyCap(string url)
            {
                backStack.Push(currentPage);
                currentPage = url;
                forwardStack.Clear();
                Console.WriteLine($"Truy cập '{url}' -> Hiện tại: {currentPage}");
            }
            void Back()
            {
                if (backStack.Count == 0)
                {
                    Console.WriteLine("Back: Không có trang trước đó.");
                    return;
                }
                forwardStack.Push(currentPage);
                currentPage = backStack.Pop();
                Console.WriteLine($"Back -> Hiện tại: {currentPage}");
            }
            void Forward()
            {
                if (forwardStack.Count == 0)
                {
                    Console.WriteLine("Forward: Không có trang tiếp theo.");
                    return;
                }
                backStack.Push(currentPage);
                currentPage = forwardStack.Pop();
                Console.WriteLine($"Forward -> Hiện tại: {currentPage}");
            }
            Console.WriteLine($"Bắt đầu tại: {currentPage}");
            TruyCap("google.com");
            TruyCap("youtube.com");
            Back();
            Back();
            Forward();
            TruyCap("github.com");
            Forward();
        }
        // Bài 3
        static void Bai3()
        {
            Stack<StackFrame> callStack = new Stack<StackFrame>();
            void GoiHam(string tenHam, string thamSo, string diaChiTraVe)
            {
                StackFrame frame = new StackFrame(tenHam, thamSo, diaChiTraVe);
                callStack.Push(frame);
                Console.WriteLine($"Gọi: {frame} (Độ sâu stack: {callStack.Count})");
            }
            void TraVeHam()
            {
                if (callStack.Count == 0) return;
                StackFrame frame = callStack.Pop();
                Console.WriteLine($"Trả về từ: {frame.TenHam} -> Quay về {frame.DiaChiTraVe} (Độ sâu stack: {callStack.Count})");
            }
            GoiHam("Main", "", "OS");
            GoiHam("TinhTong", "a=3, b=4", "Main:15");
            GoiHam("CongHaiSo", "3, 4", "TinhTong:8");
            TraVeHam();
            TraVeHam();
            TraVeHam();
        }
        // Bài 4
        static void Bai4()
        {
            Queue<string> queueIn = new Queue<string>();
            queueIn.Enqueue("TaiLieu_01.pdf");
            queueIn.Enqueue("BaoCao_02.docx");
            queueIn.Enqueue("Slide_03.pptx");
            while (queueIn.Count > 0)
            {
                string file = queueIn.Dequeue();
                Console.WriteLine($"Đang in: {file} | Còn lại: {queueIn.Count}");
            }
        }
        // Bài 5
        static void Bai5()
        {
            Queue<DataPacket> queueGoiTin = new Queue<DataPacket>();
            queueGoiTin.Enqueue(new DataPacket(1, "Goi_tin_1"));
            queueGoiTin.Enqueue(new DataPacket(2, "Goi_tin_2", true));
            queueGoiTin.Enqueue(new DataPacket(3, "Goi_tin_3"));
            while (queueGoiTin.Count > 0)
            {
                DataPacket pkt = queueGoiTin.Dequeue();
                if (pkt.BiLoi)
                    Console.WriteLine($"Gói #{pkt.Id} ({pkt.NoiDung}) bị lỗi -> Cần gửi lại");
                else
                    Console.WriteLine($"Nhận thành công gói #{pkt.Id}: {pkt.NoiDung}");
            }
        }
        // Bài 6
        static void Bai6()
        {
            Queue<KhachHang> hangDoi = new Queue<KhachHang>();
            int stt = 1;
            void KhachDen(string ten, string gioDen, string loaiDV)
            {
                KhachHang kh = new KhachHang(stt++, ten, gioDen, loaiDV);
                hangDoi.Enqueue(kh);
                Console.WriteLine($"Vào hàng đợi: {kh}");
            }
            void PhucVu()
            {
                if (hangDoi.Count == 0)
                {
                    Console.WriteLine("Hàng đợi rỗng.");
                    return;
                }
                KhachHang kh = hangDoi.Dequeue();
                Console.WriteLine($"Đang phục vụ: {kh} | Còn chờ: {hangDoi.Count}");
            }
            KhachDen("Nguyễn Văn A", "08:00", "Rút tiền");
            KhachDen("Trần Thị B", "08:05", "Mở tài khoản");
            PhucVu();
            KhachDen("Lê Văn C", "08:10", "Đóng tiền điện");
            PhucVu();
            PhucVu();
        }
        // Bài 4 Cuối sách
        static void Bai4_TuThucHanh()
        {
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string currentPage = "";
            void Visit(string url)
            {
                if (!string.IsNullOrEmpty(currentPage))
                {
                    backStack.Push(currentPage);
                }
                currentPage = url;
                forwardStack.Clear();
                Console.WriteLine($"Đang truy cập: {currentPage}");
            }
            void Back()
            {
                if (backStack.Count > 0)
                {
                    forwardStack.Push(currentPage);
                    currentPage = backStack.Pop();
                    Console.WriteLine($"Quay lại: {currentPage}");
                }
                else
                {
                    Console.WriteLine("Không thể quay lại!");
                }
            }
            void Forward()
            {
                if (forwardStack.Count > 0)
                {
                    backStack.Push(currentPage);
                    currentPage = forwardStack.Pop();
                    Console.WriteLine($"Tiến lên: {currentPage}");
                }
                else
                {
                    Console.WriteLine("Không thể tiến lên!");
                }
            }
            void ShowCurrentPage()
            {
                Console.WriteLine(string.IsNullOrEmpty(currentPage)
                    ? "Chưa truy cập trang nào."
                    : $"Trang hiện tại: {currentPage}");
            }
            while (true)
            {
                Console.WriteLine("\n=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===");
                Console.WriteLine("1. Truy cập trang mới");
                Console.WriteLine("2. Quay lại");
                Console.WriteLine("3. Tiến lên");
                Console.WriteLine("4. Hiển thị trang hiện tại");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine() ?? "";
                if (chon == "1")
                {
                    Console.Write("Nhập URL: ");
                    string url = Console.ReadLine() ?? "";
                    Visit(url);
                }
                else if (chon == "2") Back();
                else if (chon == "3") Forward();
                else if (chon == "4") ShowCurrentPage();
                else if (chon == "0") break;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
        // Bài 5 Cuối sách
        static bool KiemTraXauNgoacDon(string s)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in s)
            {
                if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    if (stack.Count == 0) return false;
                    stack.Pop();
                }
                else
                {
                    return false; 
                }
            }
            return stack.Count == 0;
        }
        static void Bai5_TuThucHanh()
        {
            Console.Write("Nhập chuỗi chỉ chứa ký tự '(' và ')': ");
            string s = Console.ReadLine() ?? "";
            Console.WriteLine(KiemTraXauNgoacDon(s) ? "Xâu đúng" : "Xâu sai");
        }
        // Bài 6 Cuối sách
        static void Bai6_TuThucHanh()
        {
            Queue<string> printQueue = new Queue<string>();
            void ThemYeuCauIn()
            {
                Console.Write("Nhập tên tài liệu cần in: ");
                string doc = Console.ReadLine() ?? "";
                printQueue.Enqueue(doc);
                Console.WriteLine($"Đã thêm '{doc}' vào hàng đợi in.");
            }
            void XuLyYeuCauIn()
            {
                if (printQueue.Count > 0)
                {
                    string doc = printQueue.Dequeue();
                    Console.WriteLine($"Đang in tài liệu: {doc}");
                }
                else
                {
                    Console.WriteLine("Không có yêu cầu in nào!");
                }
            }
            void HienThiHangDoi()
            {
                if (printQueue.Count == 0)
                {
                    Console.WriteLine("Hàng đợi in đang trống.");
                    return;
                }
                Console.WriteLine("Danh sách tài liệu đang chờ in:");
                int i = 1;
                foreach (var item in printQueue)
                {
                    Console.WriteLine($"  {i++}. {item}");
                }
            }
            while (true)
            {
                Console.WriteLine("\n--- HỆ THỐNG IN ẤN ---");
                Console.WriteLine("1. Thêm yêu cầu in mới");
                Console.WriteLine("2. Xử lý (in) một yêu cầu");
                Console.WriteLine("3. Hiển thị danh sách hàng đợi");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine() ?? "";
                if (chon == "1") ThemYeuCauIn();
                else if (chon == "2") XuLyYeuCauIn();
                else if (chon == "3") HienThiHangDoi();
                else if (chon == "0") break;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
        // Bài 7 Cuối sách
        static void Bai7_TuThucHanh()
        {
            Queue<string> dataQueue = new Queue<string>();
            void GuiDuLieu()
            {
                Console.Write("Nhập gói dữ liệu cần gửi: ");
                string packet = Console.ReadLine() ?? "";
                dataQueue.Enqueue(packet);
                Console.WriteLine($"Đã gửi gói '{packet}' lên đường truyền.");
            }
            void NhanDuLieu()
            {
                if (dataQueue.Count > 0)
                {
                    string packet = dataQueue.Dequeue();
                    Console.WriteLine($"Đã nhận và xử lý gói dữ liệu: {packet}");
                }
                else
                {
                    Console.WriteLine("Không có dữ liệu để nhận!");
                }
            }
            void HienThiDuLieu()
            {
                if (dataQueue.Count == 0)
                {
                    Console.WriteLine("Đường truyền không có gói tin nào.");
                    return;
                }
                Console.WriteLine("Các gói dữ liệu đang chờ trên đường truyền:");
                foreach (var p in dataQueue)
                {
                    Console.WriteLine($"  - {p}");
                }
            }
            while (true)
            {
                Console.WriteLine("\n--- ĐƯỜNG TRUYỀN DỮ LIỆU ---");
                Console.WriteLine("1. Gửi dữ liệu");
                Console.WriteLine("2. Nhận dữ liệu");
                Console.WriteLine("3. Hiển thị dữ liệu trong hàng đợi");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine() ?? "";
                if (chon == "1") GuiDuLieu();
                else if (chon == "2") NhanDuLieu();
                else if (chon == "3") HienThiDuLieu();
                else if (chon == "0") break;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
        // Bài 8 Cuối sách
        static void Bai8_TuThucHanh()
        {
            Queue<string> customerQueue = new Queue<string>();

            void ThemKhachHang()
            {
                Console.Write("Nhập tên hoặc số thứ tự khách hàng: ");
                string kh = Console.ReadLine() ?? "";
                customerQueue.Enqueue(kh);
                Console.WriteLine($"Khách hàng '{kh}' đã vào hàng đợi.");
            }
            void PhucVuKhachHang()
            {
                if (customerQueue.Count > 0)
                {
                    string kh = customerQueue.Dequeue();
                    Console.WriteLine($"Đang phục vụ khách hàng: {kh}");
                }
                else
                {
                    Console.WriteLine("Không có khách hàng nào trong hàng đợi!");
                }
            }
            void HienThiKhachCho()
            {
                if (customerQueue.Count == 0)
                {
                    Console.WriteLine("Hiện không có khách hàng nào đang chờ.");
                    return;
                }
                Console.WriteLine("Danh sách khách hàng đang chờ:");
                int stt = 1;
                foreach (var kh in customerQueue)
                {
                    Console.WriteLine($"  {stt++}. {kh}");
                }
            }
            while (true)
            {
                Console.WriteLine("\n--- DỊCH VỤ KHÁCH HÀNG ---");
                Console.WriteLine("1. Thêm khách hàng mới vào hàng đợi");
                Console.WriteLine("2. Phục vụ khách hàng");
                Console.WriteLine("3. Hiển thị danh sách khách hàng chờ");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine() ?? "";

                if (chon == "1") ThemKhachHang();
                else if (chon == "2") PhucVuKhachHang();
                else if (chon == "3") HienThiKhachCho();
                else if (chon == "0") break;
                else Console.WriteLine("Lựa chọn không hợp lệ!");
            }
        }
        // Bài 9 Cuối sách
        static bool IsOperand(string s)
        {
            return float.TryParse(s, out _);
        }
        static float TinhGiaTriHauTo(string postfix)
        {
            Stack<float> stack = new Stack<float>();
            string[] tokens = postfix.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string x in tokens)
            {
                if (IsOperand(x))
                {
                    stack.Push(float.Parse(x));
                }
                else if (x == "+" || x == "-" || x == "*" || x == "/")
                {
                    if (stack.Count < 2)
                        throw new InvalidOperationException("Biểu thức hậu tố không hợp lệ!");
                    float a = stack.Pop(); // Toán hạng thứ 2
                    float b = stack.Pop(); // Toán hạng thứ 1
                    float r = 0;
                    switch (x)
                    {
                        case "+": r = b + a; break;
                        case "-": r = b - a; break;
                        case "*": r = b * a; break;
                        case "/":
                            if (a == 0) throw new DivideByZeroException("Lỗi chia cho 0!");
                            r = b / a;
                            break;
                    }
                    stack.Push(r);
                }
                else
                {
                    throw new InvalidOperationException($"Ký tự không hợp lệ: {x}");
                }
            }
            if (stack.Count != 1)
                throw new InvalidOperationException("Biểu thức hậu tố không hợp lệ!");

            return stack.Pop();
        }
        static void Bai9_TuThucHanh()
        {
            Console.Write("Nhập biểu thức hậu tố (các phần tử cách nhau bởi dấu cách, VD: 3 4 2 * +): ");
            string postfix = Console.ReadLine() ?? "";
            try
            {
                float kq = TinhGiaTriHauTo(postfix);
                Console.WriteLine($"Giá trị của biểu thức hậu tố: {kq}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
        }
        // Bài 10 Cuối sách
        static bool KiemTraBieuThucTrungTo(string expr, bool chiNgoacDon = false)
        {
            if (string.IsNullOrWhiteSpace(expr)) return false;
            string s = expr.Replace(" ", "");
            if (s.Length == 0) return false;
            bool LaToanTu(char c) => c == '+' || c == '-' || c == '*' || c == '/';
            bool LaNgoacMo(char c) => chiNgoacDon ? c == '(' : (c == '(' || c == '[' || c == '{');
            bool LaNgoacDong(char c) => chiNgoacDon ? c == ')' : (c == ')' || c == ']' || c == '}');
            if (LaToanTu(s[0]) || LaToanTu(s[s.Length - 1])) return false;
            Stack<char> stack = new Stack<char>();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (!char.IsDigit(c) && !LaToanTu(c) && !LaNgoacMo(c) && !LaNgoacDong(c))
                    return false;
                if (LaNgoacMo(c))
                {
                    stack.Push(c);
                    if (i + 1 < s.Length && (LaToanTu(s[i + 1]) || LaNgoacDong(s[i + 1])))
                        return false;
                }
                else if (LaNgoacDong(c))
                {
                    if (stack.Count == 0) return false;
                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == ']' && top != '[') ||
                        (c == '}' && top != '{'))
                        return false;
                    if (i + 1 < s.Length && (char.IsDigit(s[i + 1]) || LaNgoacMo(s[i + 1])))
                        return false;
                }
                else if (LaToanTu(c))
                {
                    if (i + 1 < s.Length && (LaToanTu(s[i + 1]) || LaNgoacDong(s[i + 1])))
                        return false;
                }
                else if (char.IsDigit(c))
                {
                    if (i + 1 < s.Length && LaNgoacMo(s[i + 1]))
                        return false;
                }
            }
            return stack.Count == 0;
        }
        static void Bai10_TuThucHanh()
        {
            Console.Write("Nhập công thức toán học trung tố: ");
            string expr = Console.ReadLine() ?? "";
            Console.WriteLine(KiemTraBieuThucTrungTo(expr, false) ? "Biểu thức hợp lệ" : "Biểu thức không hợp lệ");
        }
        // Bài 11 Cuối sách
        static int Pri(string op)
        {
            if (op == "*" || op == "/") return 2;
            if (op == "+" || op == "-") return 1;
            return 0;
        }
        static string ChuanHoaTrungTo(string expr)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < expr.Length; i++)
            {
                char c = expr[i];
                if (c == ' ') continue;
                if (c == '+' || c == '-' || c == '*' || c == '/' || c == '(' || c == ')')
                {
                    sb.Append(' ').Append(c).Append(' ');
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
        static string HauTo(string E)
        {
            Stack<string> St = new Stack<string>();
            StringBuilder E1 = new StringBuilder();
            string chuanHoa = ChuanHoaTrungTo(E);
            IEnumerable<string> enumer = chuanHoa.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string s in enumer)
            {
                if (s == "(")
                {
                    St.Push(s);
                }
                else if (s == ")")
                {
                    while (St.Count > 0 && St.Peek() != "(")
                    {
                        E1.Append(St.Pop()).Append(' ');
                    }
                    if (St.Count > 0) St.Pop();
                }
                else if (IsOperand(s))
                {
                    E1.Append(s).Append(' ');
                }
                else
                {
                    while (St.Count > 0 && Pri(St.Peek()) >= Pri(s))
                    {
                        E1.Append(St.Pop()).Append(' ');
                    }
                    St.Push(s);
                }
            }
            while (St.Count > 0)
            {
                E1.Append(St.Pop()).Append(' ');
            }
            return E1.ToString().Trim();
        }

        static void Bai11_TuThucHanh()
        {
            Console.Write("Nhập biểu thức trung tố (VD: 3 + 5 * (2 - 4)): ");
            string expr = Console.ReadLine() ?? "";
            if (!KiemTraBieuThucTrungTo(expr, true))
            {
                Console.WriteLine("Lỗi: Biểu thức trung tố không hợp lệ!");
                return;
            }
            string postfix = HauTo(expr);
            Console.WriteLine($"Biểu thức hậu tố tương ứng: {postfix}");
            try
            {
                float ketQua = TinhGiaTriHauTo(postfix);
                Console.WriteLine($"Kết quả biểu thức: {ketQua}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tính toán: {ex.Message}");
            }
        }
    }
}