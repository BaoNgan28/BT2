
using BT2;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<Student> studentList = new List<Student>
        {
            new Student { Id = 101, Name = "An", Age = 16 },
            new Student { Id = 102, Name = "Binh", Age = 19 },
            new Student { Id = 103, Name = "Anh", Age = 17 },
            new Student { Id = 104, Name = "Chi", Age = 15 },
            new Student { Id = 105, Name = "Minh", Age = 19 }
        };

        int choice;

        do
        {
            Console.WriteLine("\n============== MENU ==============");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Hiển thị danh sách sinh viên");
            Console.WriteLine("3. Học sinh có tuổi từ 15 đến 18");
            Console.WriteLine("4. Học sinh có tên bắt đầu bằng chữ A");
            Console.WriteLine("5. Tổng tuổi của tất cả học sinh trong danh sách");
            Console.WriteLine("6. Học sinh có tuổi lớn nhất");
            Console.WriteLine("7. Sắp xếp theo tuổi tăng dần");
            Console.WriteLine("0. Thoát");
            Console.WriteLine("\n============== MENU ==============");
            Console.Write("Chọn: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddStudent(studentList);
                    break;

                case 2:
                    DisplayStudentList(studentList);
                    break;

                case 3:
                    FindAge(studentList);
                    break;

                case 4:
                    FindName(studentList);
                    break;

                case 5:
                    SumAge(studentList);
                    break;

                case 6:
                    OldestStudent(studentList);
                    break;

                case 7:
                    SortAge(studentList);
                    break;

                case 0:
                    Console.WriteLine("Thoát chương trình...");
                    break;
            }

        } while (choice != 0);
    }

    static void AddStudent(List<Student> studentList)
    {
        Console.WriteLine("Nhập thông tin sinh viên :");
        Student student = new Student();
        student.Input();
        studentList.Add(student);
        Console.WriteLine("Thêm sinh viên thành công!");
    }

    static void DisplayStudentList(List<Student> studentList)
    {
        Console.WriteLine("Danh sách chi tiết sinh viên: ");
        foreach (Student student in studentList)
        {
            student.ShowInfStudent();
        }
    }

    static void FindAge(List<Student> list)
    {
        var result = list.Where(s => s.Age >= 15 && s.Age <= 18);

        Console.WriteLine("Học sinh tuổi từ 15 đến 18 :");
        foreach (var s in result)
            s.ShowInfStudent();
    }

    static void FindName(List<Student> list)
    {
        var result = list.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));

        Console.WriteLine("=== Học sinh tên bắt đầu bằng A ===");
        foreach (var s in result)
            s.ShowInfStudent();
    }

    static void SumAge(List<Student> list)
    {
        int sum = list.Sum(s => s.Age);
        Console.WriteLine("Tổng tuổi: " + sum);
    }

    static void OldestStudent(List<Student> list)
    {
        int maxAge = list.Max(s => s.Age);
        var result = list.Where(s => s.Age == maxAge);

        Console.WriteLine("Học sinh lớn tuổi nhất :");
        foreach (var s in result)
            s.ShowInfStudent();
    }

    static void SortAge(List<Student> list)
    {
        var sorted = list.OrderBy(s => s.Age);

        Console.WriteLine("=== Danh sách học sinh theo tuổi tăng dần ===");
        foreach (var s in sorted)
            s.ShowInfStudent();
    }
}

