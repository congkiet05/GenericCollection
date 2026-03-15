using System;
using System.Collections.Generic;
using System.Linq; 

namespace TimSoLonNhat
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> danhSach = new List<int>();

            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap phan tu thu {i + 1}: ");
                danhSach.Add(int.Parse(Console.ReadLine()));
            }

            if (danhSach.Count > 0)
            {
                int max = danhSach[0]; // Giả sử số đầu tiên là lớn nhất
                foreach (int so in danhSach)
                {
                    if (so > max)
                    {
                        max = so; // Cập nhật max nếu tìm thấy số lớn hơn
                    }
                }
                Console.WriteLine($"\nSo lon nhat (duyet manual) la: {max}");
            }

            Console.ReadKey();
        }
    }
}