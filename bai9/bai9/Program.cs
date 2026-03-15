using System;
using System.Collections.Generic;
using System.Linq; 

namespace LoaiBoTrungLap
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> danhSachGoc = new List<int> { 1, 2, 2, 3, 4, 4, 4, 5, 1 };
            Console.WriteLine("Danh sach ban dau: " + string.Join(", ", danhSachGoc));

            List<int> danhSachDuyNhat = danhSachGoc.Distinct().ToList();

            Console.WriteLine("Danh sach sau khi loai trung: " + string.Join(", ", danhSachDuyNhat));

            Console.ReadKey();
        }
    }
}