using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLySoNguyen
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> danhSach = new List<int>();

            Console.Write("Ban muon nhap bao nhieu so: ");
            int n = int.Parse(Console.ReadLine());

            // 1. Nhập các số từ bàn phím
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap so thu {i + 1}: ");
                int so = int.Parse(Console.ReadLine());
                danhSach.Add(so);
            }

            // 2. Tính tổng các phần tử
            int tong = 0;
            foreach (int x in danhSach)
            {
                tong += x; // Cộng dồn từng phần tử vào biến tong
            }

            // 3. Xuất kết quả
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Tong cac phan tu la: {tong}");

            Console.ReadKey();
        }
    }
}