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

            int tongSo = dsSinhVien.Count;

            Console.WriteLine($"Tong so sinh vien hien co: {tongSo} nguoi.");

            if (dsSinhVien.Count == 0)
            {
                Console.WriteLine("Danh sach dang trong!");
            }
            else
            {
                Console.WriteLine("Danh sach da co du lieu.");
            }

            Console.ReadKey();
        }
    }
}