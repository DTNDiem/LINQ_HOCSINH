using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_HOCSINH
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
        public void Show()
        {
            Console.WriteLine("ID: {0}, Ten: {1}, Tuoi: {2}", Id, Name, Age);
        }

    }
}
