using System;
using System.Collections.Generic;

namespace SapXepDanhSach
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> danhSach = new List<int>();

            // 1. Nhập danh sách từ bàn phím
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap phan tu thu {i + 1}: ");
                danhSach.Add(int.Parse(Console.ReadLine()));
            }

            // 2. In danh sách trước khi sắp xếp
            Console.WriteLine("\nDanh sach ban dau: " + string.Join(", ", danhSach));

            // 3. Sắp xếp tăng dần
            // Phương thức Sort() sẽ thay đổi trực tiếp thứ tự các phần tử trong danh sách gốc
            danhSach.Sort();

            // 4. In kết quả sau khi sắp xếp
            Console.WriteLine("Danh sach sau khi sap xep tang dan: " + string.Join(", ", danhSach));


            Console.ReadKey();
        }
    }
}