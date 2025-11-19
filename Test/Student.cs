using System;
using System.Collections.Generic;
using System.Text;

namespace BT2
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public void Input()
        {
            Console.Write("Nhập mã số: ");
            Id = int.Parse(Console.ReadLine());

            Console.Write("Nhập tên: ");
            Name = Console.ReadLine();

            Console.Write("Nhập tuổi: ");
            Age = int.Parse(Console.ReadLine());
        }
        public void ShowInfStudent()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
        }
    }
}
