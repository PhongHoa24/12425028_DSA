using System;
using System.Text;

namespace Buoi04_Cay
{
    class Node
    {
        public int info;
        public Node left, right;
        public Node(int data)
        {
            info = data;
            left = null;
            right = null;
        }
    }
    internal class Program
    {
        static Node InsertBST(Node root, int x)
        {
            if (root == null) return new Node(x);
            if (x < root.info)
                root.left = InsertBST(root.left, x);
            else if (x > root.info)
                root.right = InsertBST(root.right, x);
            return root;
        }
        static Node FindNode(Node root, int x)
        {
            if (root == null || root.info == x) return root;
            Node foundLeft = FindNode(root.left, x);
            if (foundLeft != null) return foundLeft;
            return FindNode(root.right, x);
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            // Khởi tạo cây BST mẫu:
            //         50
            //        /  \
            //      30    70
            //     /  \  /  \
            //    20  40 60  85
            //          /
            //         55
            Node root = null;
            int[] values = { 50, 30, 70, 20, 40, 60, 85, 55 };
            foreach (int v in values)
            {
                root = InsertBST(root, v);
            }
            Console.WriteLine("=== BÀI 1 ===");
            Console.WriteLine($"Tổng số nút trên cây: {Count(root)}");
            Console.WriteLine("\n=== BÀI 2 ===");
            Console.WriteLine($"Tổng giá trị các nút: {Sum(root)}");
            Console.WriteLine("\n=== BÀI 3 ===");
            Console.Write("Duyệt NLR (Pre-order):  ");
            Preorder(root);
            Console.WriteLine();
            Console.Write("Duyệt LNR (In-order):   ");
            Inorder(root);
            Console.WriteLine();
            Console.Write("Duyệt LRN (Post-order): ");
            Postorder(root);
            Console.WriteLine();
            Console.WriteLine("\n=== BÀI 4 ===");
            Console.Write("Các nút chẵn: ");
            PrintEven(root);
            Console.WriteLine();
            Console.WriteLine("\n=== BÀI 5 ===");
            Console.WriteLine($"Số lượng nút có giá trị chẵn: {CountEven(root)}");
            Console.WriteLine("\n=== BÀI 6 ===");
            int x = 30;
            Node target = FindNode(root, x);
            Console.WriteLine($"Nút {x} có số con trực tiếp là: {CountDirectChildren(target)}");
            Console.WriteLine($"Nút {x} có tổng số nút con cháu (cây con) là: {CountDescendants(target)}");
            Console.WriteLine("\n=== BÀI 7 ===");
            Console.Write("Các nút trên cây con trái của gốc: ");
            PrintLeftSubtree(root);
            Console.WriteLine();
            Console.WriteLine("\n=== BÀI 8 ===");
            Console.Write("Duyệt NLR (Pre-order):  ");
            Preorder(root);
            Console.WriteLine();
            Console.Write("Duyệt LNR (In-order):   ");
            Inorder(root);
            Console.WriteLine();
            Console.Write("Duyệt LRN (Post-order): ");
            Postorder(root);
            Console.WriteLine();
            Console.WriteLine("=== BÀI 3 Cuối sách ===");
            Console.WriteLine($"Tổng số nút trên cây: {Count(root)}");
            Console.WriteLine("\n=== BÀI 4 Cuối sách ===");
            Console.Write("Duyệt NLR (Pre-order):  ");
            Preorder(root);
            Console.WriteLine();
            Console.Write("Duyệt LNR (In-order):   ");
            Inorder(root);
            Console.WriteLine();
            Console.Write("Duyệt LRN (Post-order): ");
            Postorder(root);
            Console.WriteLine();
            Console.WriteLine("\n===BÀI 5 Cuối sách ===");
            Console.WriteLine($"Tổng giá trị các nút: {Sum(root)}");
            Console.WriteLine("\n=== BÀI 6 Cuối sách ===");
            Console.Write("Các nút chẵn: ");
            PrintEven(root);
            Console.WriteLine();
            Console.WriteLine("\n=== BÀI 7 Cuối sách ===");
            Console.WriteLine($"Số lượng nút có giá trị chẵn: {CountEven(root)}");
            Console.WriteLine("\n=== BÀI 8 Cuối sách ===");
            Console.Write("Các nút trên cây con trái của gốc: ");
            PrintLeftSubtree(root);
            Console.WriteLine();
        }
        // Bài 1 & Bài 3 Cuối sách
        public static int Count(Node T)
        {
            if (T == null) return 0;
            return Count(T.left) + Count(T.right) + 1;
        }
        // Bài 2 & Bài 5 Cuối sách
        public static long Sum(Node T)
        {
            if (T == null) return 0;
            return T.info + Sum(T.left) + Sum(T.right);
        }
        // Bài 3, 8 & Bài 4 Cuối sách
        public static void Preorder(Node T) // NLR
        {
            if (T == null) return;
            Console.Write(T.info + " ");
            Preorder(T.left);
            Preorder(T.right);
        }
        public static void Inorder(Node T) // LNR
        {
            if (T == null) return;
            Inorder(T.left);
            Console.Write(T.info + " ");
            Inorder(T.right);
        }
        public static void Postorder(Node T) // LRN
        {
            if (T == null) return;
            Postorder(T.left);
            Postorder(T.right);
            Console.Write(T.info + " ");
        }
        // Bài 4 & Bài 6 Cuối sách
        public static void PrintEven(Node T)
        {
            if (T != null)
            {
                if (T.info % 2 == 0)
                    Console.Write(T.info + " ");
                PrintEven(T.left);
                PrintEven(T.right);
            }
        }
        // Bài 5 & Bài 7 Cuối sách
        public static int CountEven(Node T)
        {
            if (T == null) return 0;
            return ((T.info % 2 == 0) ? 1 : 0) + CountEven(T.left) + CountEven(T.right);
        }
        // Bài 6
        public static int CountDirectChildren(Node p)
        {
            if (p == null) return 0;
            int count = 0;
            if (p.left != null) count++;
            if (p.right != null) count++;
            return count;
        }
        public static int CountDescendants(Node p)
        {
            if (p == null) return 0;
            return Count(p.left) + Count(p.right);
        }
        // Bài 7 & Bài 8 Cuối sách
        public static void PrintLeftSubtree(Node T)
        {
            if (T == null || T.left == null) return;
            Inorder(T.left);
        }
    }
}
