using System;
using System.Collections.Generic;

namespace BaiTapList
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Tạo List<int>
            List<int> danhSachSoNguyen = new List<int>();

            // 2. Thêm 5 số bất kỳ vào danh sách
            danhSachSoNguyen.Add(10);
            danhSachSoNguyen.Add(25);
            danhSachSoNguyen.Add(7);
            danhSachSoNguyen.Add(42);
            danhSachSoNguyen.Add(19);

            // 3. In các phần tử ra màn hình
            Console.WriteLine("Cac phan tu trong danh sach la:");

            // Sử dụng vòng lặp foreach để duyệt qua từng phần tử
            foreach (int so in danhSachSoNguyen)
            {
                Console.WriteLine(so);
            }

            // Giữ màn hình để xem kết quả
            Console.WriteLine("\nNhan phim bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}