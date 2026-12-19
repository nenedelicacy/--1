using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кт_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            book.Title = "Преступление и наказание";
            book.Pages = 500;
            book.PrintInfo();
            ChangeBookTitle(book);
            Console.WriteLine("Новое название: " + book.Title);
            ReassignBook(book);

            Rectangle r = new Rectangle();
            r.Width = 5;
            r.Height = 10;
            Console.WriteLine("Площадь: " + r.Area());

            Student s = new Student();
            s.Name = "Иван";
            s.Grade = 5;
            s.Print();

            Car car1 = new Car();
            car1.Model = "BMW";
            car1.Speed = 120;
            Car car2 = new Car();
            car2.Model = "Audi";
            car2.Speed = 90;
            car1.PrintInfo();
            car2.PrintInfo();
        }

         static void ChangeBookTitle(Book b)
         {
            b.Title = "Наказание и преступление";
         }

        static void ReassignBook(Book b)
        {
            b = new Book();
            b.Title = "Война и мир";
            b.Pages = 1500;

            Console.WriteLine("Создана новая книга:");
            b.PrintInfo();
        }

    }
}

    class Book
    {
        public string Title;
        private int _pages;

        public int Pages
        {
            get { return _pages; }
            set
            {
                if (value >= 1)
                    _pages = value;
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Книга: {Title}, страниц: {Pages}");
        }
    }

    class Rectangle
    {
        private double _width;
        private double _height;

        public double Width
        {
            get { return _width; }
            set
            {
                if (value > 0)
                    _width = value;
            }
        }

        public double Height
        {
            get { return _height; }
            set
            {
                if (value > 0)
                    _height = value;
            }
        }

        public double Area()
        {
            return _width * _height;
        }
    }

    class Student
    {
        public string Name;
        private int _grade;

        public int Grade
        {
            get { return _grade; }
            set
            {
                if (value >= 1 && value <= 5)
                    _grade = value;
            }
        }

        public void Print()
        {
            Console.WriteLine($"Студент: {Name}, оценка: {Grade}");
        }
    }

    class Car
    {
        public string Model;
        private int _speed;

        public int Speed
        {
            get { return _speed; }
            set
            {
                if (value >= 0)
                    _speed = value;
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Машина: {Model}, скорость: {Speed}");
        }
    }