namespace Tasks
{
    public class Student
    {
        public string name;
        public int age;

        // Конструктор без параметров
        public Student() : this("Иван", 18) { }

        // Конструктор с одним параметром (имя)
        public Student(string name) : this(name, 18) { }

        // Конструктор с двумя параметрами
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {name}, Возраст: {age}");
        }
    }
}