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

            Console.Write("Nhap ten sinh vien can tim: ");
            string tenTimKiem = Console.ReadLine();
            
            var ketQua = dsSinhVien.FindAll(s => s.Name.Equals(tenTimKiem, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine("\nKet qua tim kiem:");
            if (ketQua.Count > 0)
            {
                Console.WriteLine("{0,-10} {1,-20}", "ID", "Ho va Ten");
                Console.WriteLine("-------------------------------");
                foreach (var sv in ketQua)
                {
                    Console.WriteLine(sv.ToString());
                }
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien nao co ten: " + tenTimKiem);
            }

            Console.ReadKey();
        }
    }
}