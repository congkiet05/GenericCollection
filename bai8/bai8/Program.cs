using System;
using System.Collections.Generic;

namespace DaoNguocDanhSach
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Tạo danh sách mẫu
            List<int> danhSach = new List<int> { 1, 5, 2, 9, 3 };

            Console.WriteLine("Danh sach ban dau: " + string.Join(", ", danhSach));

            // 2. Sử dụng phương thức Reverse()
            danhSach.Reverse();

            // 3. In kết quả
            Console.WriteLine("Danh sach sau khi dao nguoc: " + string.Join(", ", danhSach));


            Console.ReadKey();
        }
    }
}