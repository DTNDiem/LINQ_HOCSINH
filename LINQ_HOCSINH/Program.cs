using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_HOCSINH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tao danh sach 5 hoc sinh
            List<Student> students = new List<Student>()
            {
                new Student(1, "An", 15),
                new Student(2, "Binh", 17),
                new Student(3, "Anh", 18),
                new Student(4, "Cuong", 20),
                new Student(5, "Dung", 16)
            };

            // a.In danh sách toàn bộ danh sách học sinh
            Console.WriteLine("a. Danh sach hoc sinh:");
            foreach (var s in students)
                s.Show();

            // b.Tìm , in ra danh sách học sinh tuổi từ 15 đến 18
            Console.WriteLine("\nb. Hoc sinh tu 15 den 18 tuoi:");
            var ageStudents = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in ageStudents)
                s.Show();

            // c.Tìm , in ra học sinh có tên bắt đầu bằng chữ "A"
            Console.WriteLine("\nc. Hoc sinh co ten bat dau bang A:");
            var nameStudents = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in nameStudents)
                s.Show();

            // d.Tính tổng tuổi của tất cả học sinh trong danh sách
            Console.WriteLine("\nd. Tong tuoi hoc sinh:");
            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine(totalAge);

            // e.Tìm và in ra học sinh có tuổi lớn nhất
            Console.WriteLine("\ne. Hoc sinh co tuoi lon nhat:");
            int maxAge = students.Max(s => s.Age);
            var oldestStudents = students.Where(s => s.Age == maxAge);
            foreach (var s in oldestStudents)
                s.Show();

            // f.Sắp xếp danh sách học sinh theo tuổi tăng dần và in ra danh sách sau khi sắp xếp
            Console.WriteLine("\nf. Danh sach sau khi sap xep:");
            var sortedStudents = students.OrderBy(s => s.Age);
            foreach (var s in sortedStudents)
                s.Show();
            Console.ReadLine();
        }
    }
}
        
    

