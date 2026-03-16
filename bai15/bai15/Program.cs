using System;
using System.Collections.Generic; 

namespace TuDienAnhViet
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> tuDien = new Dictionary<string, string>();

            // 2. Thêm dữ liệu vào từ điển
            tuDien.Add("hello", "xin chao");
            tuDien.Add("apple", "qua tao");
            tuDien.Add("computer", "may tinh");
            tuDien.Add("student", "sinh vien");
            tuDien.Add("teacher", "giao vien");

            Console.WriteLine("--- CHUONG TRINH TU DIEN ANH - VIET ---");
            Console.Write("Nhap tu tieng Anh can tra: ");
            string tuCanTra = Console.ReadLine().ToLower(); 

            if (tuDien.ContainsKey(tuCanTra))
            {
                string nghia = tuDien[tuCanTra]; 
                Console.WriteLine($" Nghia cua '{tuCanTra}' la: {nghia}");
            }
            else
            {
                Console.WriteLine(" Xin loi, tu nay chua co trong tu dien!");
            }

            Console.ReadKey();
        }
    }
}
