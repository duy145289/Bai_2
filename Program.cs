using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    // Định nghĩa lớp Student
    class Student
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }

        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        public void Display()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Tạo danh sách ít nhất 5 học sinh
            var students = new List<Student>
            {
                new Student(1, "An", 16),
                new Student(2, "Binh", 17),
                new Student(3, "Anh", 18),
                new Student(4, "Cuong", 14),
                new Student(5, "Dung", 19),
                new Student(6, "Abe", 20)
            };

            // a. In toàn bộ danh sách học sinh
            Console.WriteLine("a. Toàn bộ danh sách học sinh:");
            students.ForEach(s => s.Display());

            // b. Tìm và in ra các học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\nb. Học sinh có tuổi từ 15 đến 18:");
            var tuoi1518 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var student in tuoi1518)
            {
                student.Display();
            }

            // c. Tìm học sinh có tên bắt đầu bằng chữ 'A'
            Console.WriteLine("\nc. Học sinh có tên bắt đầu bằng chữ 'A':");
            var batDauA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));
            foreach (var student in batDauA)
            {
                student.Display();
            }

            // d. Tính tổng tuổi của tất cả học sinh
            Console.WriteLine("\nd. Tổng tuổi của tất cả học sinh:");
            var tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine($"Tổng tuổi: {tongTuoi}");

            // e. Tìm và in ra học sinh có tuổi lớn nhất
            Console.WriteLine("\ne. Học sinh có tuổi lớn nhất:");
            var tuoiMax = students.Max(s => s.Age);
            var lonNhat = students.Where(s => s.Age == tuoiMax);
            foreach (var student in lonNhat)
            {
                student.Display();
            }

            // f. Sắp xếp danh sách theo tuổi tăng dần và in ra
            Console.WriteLine("\nf. Danh sách học sinh theo tuổi tăng dần:");
            var sapXep = students.OrderBy(s => s.Age);
            foreach (var student in sapXep)
            {
                student.Display();
            }

            Console.WriteLine("\n=== KẾT THÚC CHƯƠNG TRÌNH ===");
        }
    }
}