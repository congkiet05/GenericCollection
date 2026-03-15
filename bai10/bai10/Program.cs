using System;
using System.Collections.Generic;
using System.Linq; 

namespace TimGiaTriNhoNhat
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Khởi tạo danh sách và nhập dữ liệu
            List<int> danhSach = new List<int>();
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap phan tu thu {i + 1}: ");
                danhSach.Add(int.Parse(Console.ReadLine()));
            }

            // Kiểm tra nếu danh sách có phần tử mới thực hiện tìm kiếm
            if (danhSach.Count > 0)
            {
                int minLinq = danhSach.Min();
                Console.WriteLine($"Gia tri nho nhat la: {minLinq}");
            }
            else
            {
                Console.WriteLine("Danh sach dang rong!");
            }

            Console.ReadKey();
        }
    }
}