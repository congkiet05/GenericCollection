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

            Console.WriteLine("{0,-10} {1,-20}", "ID", "Ho va Ten");
            Console.WriteLine("-------------------------------");

            foreach (Student sv in dsSinhVien)
            {
                Console.WriteLine(sv.ToString());
            }

            Console.ReadKey();
        }
    }
}