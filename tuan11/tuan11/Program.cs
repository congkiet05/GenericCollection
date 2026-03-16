using System;
using System.Buffers;

namespace tuan11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> dsSinhVien = new List<Student>
            {
                new Student("Nguyen Van A", 7.5),
                new Student("Tran Thi B", 9.2),
                new Student("Le Van C", 8.8),
                new Student("Hoang thi D", 9.2) 
            };

            if (dsSinhVien.Count > 0)
            {
                foreach(Student sv in dsSinhVien)
                {
                    sv.ShowInfo();
                }

                Student svBest = dsSinhVien[0];

                foreach (Student sv in dsSinhVien)
                {
                    if (sv.Score > svBest.Score)
                    {
                        svBest = sv;
                    }
                }

                // 3. In kết quả
                Console.WriteLine("--- Sinh vien co diem cao nhat ---");
                foreach (Student sv in dsSinhVien)
                {
                    if (sv.Score == svBest.Score)
                    {
                        sv.ShowInfo();
                    }
                }
            }
            else
            {
                Console.WriteLine("Danh sach trong!");
            }


            Console.ReadKey();
        }
    }
}