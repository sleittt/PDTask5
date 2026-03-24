using System;
using System.Drawing;
using System.Runtime.ConstrainedExecution;

namespace Tasks
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Выберите задачу:");
                Console.WriteLine("1. Книга (Задача 1)");
                Console.WriteLine("2. Студент (Задача 2)");
                Console.WriteLine("3. Автомобиль (Задача 3)");
                Console.WriteLine("4. Треугольник (Задача 4)");
                Console.WriteLine("5. Точка (Задача 5)");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": RunBookTask(); break;
                    case "2": RunStudentTask(); break;
                    case "3": RunCarTask(); break;
                    case "4": RunTriangleTask(); break;
                    case "5": RunPointTask(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey(); break;
                }
            }
        }

        // Задача 1: Книга
        static void RunBookTask()
        {
            Console.Clear();
            Console.WriteLine("=== Книга ===\n");

            Book book1 = new Book { title = "Война и мир", pages = 1200 };
            Book book2 = new Book { title = "1984", pages = 300 };
            Book book3 = new Book { pages = 500 }; // название по умолчанию

            book1.GetInfo();
            book2.GetInfo();
            book3.GetInfo();

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        // Задача 2: Студент
        static void RunStudentTask()
        {
            Console.Clear();
            Console.WriteLine("=== Студент ===\n");

            Student student1 = new Student();                     // без параметров
            Student student2 = new Student("Мария");              // только имя
            Student student3 = new Student("Петр", 22);           // имя и возраст

            student1.PrintInfo();
            student2.PrintInfo();
            student3.PrintInfo();

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        // Задача 3: Автомобиль
        static void RunCarTask()
        {
            Console.Clear();
            Console.WriteLine("=== Автомобиль ===\n");

            Car car1 = new Car { brand = "Toyota", model = "Camry", year = 2020 };
            Car car2 = new Car { brand = "BMW", model = "X5", year = 2022 };
            Car car3 = new Car { brand = "Lada", model = "Vesta" }; // год остаётся 2000

            Console.WriteLine($"Машина 1: {car1.brand} {car1.model}, {car1.year}");
            Console.WriteLine($"Машина 2: {car2.brand} {car2.model}, {car2.year}");
            Console.WriteLine($"Машина 3: {car3.brand} {car3.model}, {car3.year}");

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        // Задача 4: Треугольник
        static void RunTriangleTask()
        {
            Console.Clear();
            Console.WriteLine("=== Треугольник ===\n");

            Triangle triangle1 = new Triangle(3, 4, 5);
            Triangle triangle2 = new Triangle(1, 2, 4);

            triangle1.PrintSides();
            Console.WriteLine($"Валидный? {triangle1.IsValid()}\n");

            triangle2.PrintSides();
            Console.WriteLine($"Валидный? {triangle2.IsValid()}");

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        // Задача 5: Точка
        static void RunPointTask()
        {
            Console.Clear();
            Console.WriteLine("=== Точка ===\n");

            Point point1 = new Point(10, 20);
            (int x, int y) = point1;  // деконструкция
            Console.WriteLine($"Координаты точки 1: x = {x}, y = {y}");

            Point point2 = new Point(5, 7);
            (_, int y2) = point2;     // игнорируем X
            Console.WriteLine($"Y координата точки 2: {y2}");

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
    }
}