using System;

namespace tuan11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> dsSinhVien = new List<Student>();

            // Thêm sinh viên vào danh sách
            dsSinhVien.Add(new Student(1, "Nguyen Van A"));
            dsSinhVien.Add(new Student(2, "Tran Thi B"));
            dsSinhVien.Add(new Student(3, "Le Van C"));

            Console.WriteLine("Danh sach truoc khi xoa:");
            foreach (var s in dsSinhVien) 
                Console.WriteLine(s.ToString());

            Console.Write("\nNhap ID sinh vien can xoa: ");
            int idCanXoa;
            if (int.TryParse(Console.ReadLine(), out idCanXoa))
            {
                int soLuongDaXoa = dsSinhVien.RemoveAll(sv => sv.Id == idCanXoa);

                if (soLuongDaXoa > 0)
                {
                    Console.WriteLine($"=> Da xoa thanh cong sinh vien co ID: {idCanXoa}");
                }
                else
                {
                    Console.WriteLine($"=> Khong tim thay sinh vien nao co ID: {idCanXoa}");
                }
            }
            else
            {
                Console.WriteLine("ID khong hop le (phai la so nguyen)!");
            }

            Console.WriteLine("\nDanh sach sau khi cap nhat:");
            foreach (var s in dsSinhVien) 
                Console.WriteLine(s.ToString());

            Console.ReadKey();
        }
    }
}