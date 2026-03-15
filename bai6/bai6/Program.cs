using System;
using System.Collections.Generic;

namespace KiemTraPhanTu
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Tạo List và thêm một số trái cây mẫu
            List<string> dsTraiCay = new List<string> { "Tao", "Chuoi", "Cam", "Xoai", "Man" };

            Console.WriteLine("Danh sach hien co: " + string.Join(", ", dsTraiCay));

            // 2. Nhập tên trái cây cần tìm từ bàn phím
            Console.Write("Nhap ten trai cay ban muon tim: ");
            string timKiem = Console.ReadLine();

            // 3. Sử dụng hàm Contains để kiểm tra
            // Lưu ý: Contains phân biệt chữ hoa và chữ thường (VD: 'Tao' khác 'tao')
            bool tonTai = dsTraiCay.Contains(timKiem);

            // 4. Xuất kết quả
            if (tonTai)
            {
                Console.WriteLine($"=> Tuyet voi! '{timKiem}' co trong danh sach.");
            }
            else
            {
                Console.WriteLine($"=> Rat tiec, '{timKiem}' khong ton tai.");
            }

            Console.ReadKey();
        }
    }
}