using System;
using System.Collections.Generic;
using System.Linq;

namespace TimSoXuatHienNhieuNhat
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> danhSach = new List<int> { 1, 3, 2, 3, 4, 1, 3, 5, 2 };
            Console.WriteLine("Danh sach: " + string.Join(", ", danhSach));

            Dictionary<int, int> tanSuat = new Dictionary<int, int>();

            foreach (int so in danhSach)
            {
                if (tanSuat.ContainsKey(so))
                    tanSuat[so]++;
                else
                    tanSuat[so] = 1;
            }

            int soNhieuNhat = danhSach[0];
            int maxLanXuatHien = 0;

            foreach (var item in tanSuat)
            {
                if (item.Value > maxLanXuatHien)
                {
                    maxLanXuatHien = item.Value;
                    soNhieuNhat = item.Key;
                }
            }

            Console.WriteLine("----------------------------");
            Console.WriteLine($"So xuat hien nhieu nhat la: {soNhieuNhat}");
            Console.WriteLine($"So lan xuat hien: {maxLanXuatHien} lan");

            Console.ReadKey();
        }
    }
}