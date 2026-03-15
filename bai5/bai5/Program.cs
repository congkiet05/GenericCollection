using System;
using System.Collections.Generic;

namespace QuanLySinhVien
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Tạo List chứa tên sinh viên và thêm dữ liệu mẫu
            List<string> dsSinhVien = new List<string> { "An", "Binh", "Chi", "Dung", "Hanh" };

            Console.WriteLine("Danh sach sinh vien hien tai:");
            Console.WriteLine(string.Join(", ", dsSinhVien));

            // 2. Nhập tên cần xóa từ bàn phím
            Console.Write("\nNhap ten sinh vien muon xoa: ");
            string tenCanXoa = Console.ReadLine();

            // 3. Thực hiện xóa
            // Hàm Remove trả về true nếu xóa thành công, false nếu không tìm thấy
            bool ketQua = dsSinhVien.Remove(tenCanXoa);

            // 4. Thông báo kết quả
            if (ketQua)
            {
                Console.WriteLine($"\nDa xoa sinh vien '{tenCanXoa}' thanh cong.");
            }
            else
            {
                Console.WriteLine($"\nKhong tim thay sinh vien nao co ten '{tenCanXoa}'.");
            }

            // 5. In lại danh sách sau khi xóa
            Console.WriteLine("Danh sach sau khi cap nhat:");
            Console.WriteLine(string.Join(", ", dsSinhVien));

            Console.ReadKey();
        }
    }
}