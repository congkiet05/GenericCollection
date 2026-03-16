using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tuan11
{
    internal class Student
    {
        public String Name;
        public double Score; 

        public Student(String name, double score)
        {
            this.Name = name;
            this.Score = score;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Name: {0}, Score: {1}", Name, Score);
        }
    }
}
