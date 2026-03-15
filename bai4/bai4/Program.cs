using System;
using System.Collections.Generic;
using System.Linq;

namespace DemSoChan
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Tạo và nhập danh sách
            List<int> danhSach = new List<int>();
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap phan tu thu {i + 1}: ");
                danhSach.Add(int.Parse(Console.ReadLine()));
            }

            // 2. Thuật toán đếm số chẵn
            int soLuongChan = 0;
            foreach (int so in danhSach)
            {
                // Kiểm tra nếu số chia cho 2 dư 0 thì là số chẵn
                if (so % 2 == 0)
                {
                    soLuongChan++; // Tăng biến đếm lên 1
                }
            }

            // 3. Xuất kết quả
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Co tat ca {soLuongChan} so chan trong danh sach.");

            Console.ReadKey();
        }
    }
}
