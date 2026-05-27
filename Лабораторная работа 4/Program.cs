using System;
using System.Collections.Generic;

namespace LaboratoryWork4
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("              ЛАБОРАТОРНАЯ РАБОТА №4              ");
                Console.WriteLine("==================================================");
                Console.WriteLine(" Выберите вариант для отображения (1-14):");
                Console.WriteLine(" 0 - Запустить все варианты последовательно");
                Console.WriteLine(" Выход - Введите любую другую букву или символ");
                Console.WriteLine("==================================================");
                Console.Write("Введите ваш выбор: ");
                string input = Console.ReadLine();
                Console.WriteLine();
                if (input == "0")
                {
                    RunAllVariants();
                }
                else if (int.TryParse(input, out int variant) && variant >= 1 && variant <= 14)
                {
                    RunSingleVariant(variant);
                }
                Console.WriteLine("\nНажмите Enter, чтобы вернуться в главное меню...");
                Console.ReadLine();
            }
        }

        static void RunSingleVariant(int variant)
        {
            Console.WriteLine($"=== ВАРИАНТ {variant} ===\n");
            switch (variant)
            {
                case 1:
                    Phone phone1 = new Phone("+7-999-111-2233", "iPhone 13", 0.174);
                    Phone phone2 = new Phone("+7-999-444-5566", "Samsung S22", 0.167);
                    Phone phone3 = new Phone("+7-999-777-8899", "Xiaomi Mi 11", 0.196);
                    Console.WriteLine($"Телефон 1: Номер = {phone1.number}, Модель = {phone1.model}, Вес = {phone1.weight}кг");
                    Console.WriteLine($"Телефон 2: Номер = {phone2.number}, Модель = {phone2.model}, Вес = {phone2.weight}кг");
                    Console.WriteLine($"Телефон 3: Номер = {phone3.number}, Модель = {phone3.model}, Вес = {phone3.weight}кг");
                    phone1.receiveCall("Алексей");
                    Console.WriteLine($"Номер телефона: {phone1.getNumber()}");
                    phone2.receiveCall("Мария");
                    Console.WriteLine($"Номер телефона: {phone2.getNumber()}");
                    phone3.receiveCall("Иван");
                    Console.WriteLine($"Номер телефона: {phone3.getNumber()}");
                    phone1.sendMessage("+7-911-000-1122", "+7-922-333-4455", "+7-933-555-6677");
                    break;

                case 2:
                    Person person1 = new Person();
                    Person person2 = new Person("Владимир", 25);
                    person1.talk();
                    person2.move();
                    break;

                case 3:
                    Matrix m1 = new Matrix(2, 2);
                    m1.data = new double[,] { { 1, 2 }, { 3, 4 } };
                    Matrix m2 = new Matrix(2, 2);
                    m2.data = new double[,] { { 5, 6 }, { 7, 8 } };
                    Console.WriteLine("Матрица 1:");
                    m1.Print();
                    Console.WriteLine("Матрица 2:");
                    m2.Print();
                    Console.WriteLine("Сложение матриц:");
                    Matrix sumResult = m1.Add(m2);
                    sumResult.Print();
                    Console.WriteLine("Умножение Матрицы 1 на число 2:");
                    Matrix multiplyResult = m1.MultiplyByNumber(2);
                    multiplyResult.Print();
                    break;

                case 4:
                    Reader[] readers = new Reader[2];
                    readers[0] = new Reader("Петров В. В.", 101, "ИВТ", "01.01.2004", "+7-900-123");
                    readers[1] = new Reader("Иванов И. И.", 102, "Экономика", "15.05.2003", "+7-900-456");
                    readers[0].takeBook("Энциклопедия");
                    readers[1].returnBook("Высшая математика");
                    break;

                case 5:
                    Tiles tile1 = new Tiles();
                    tile1.brand = "Kerama Marazzi";
                    tile1.size_h = 30;
                    tile1.size_w = 60;
                    tile1.price = 1200;
                    Tiles tile2 = new Tiles();
                    tile2.brand = "Cersanit";
                    tile2.size_h = 20;
                    tile2.size_w = 20;
                    tile2.price = 650;
                    tile1.getData();
                    tile2.getData();
                    break;

                case 6:
                    Children child1 = new Children();
                    Children child2 = new Children();
                    child1.InputData("Анна", "Сергеева", 7);
                    child2.InputData("Михаил", "Попов", 10);
                    child1.DisplayData();
                    child2.DisplayData();
                    break;

                case 7:
                    Cube cube = new Cube(5);
                    Console.WriteLine($"Куб со стороной: {cube.Edge}");
                    Console.WriteLine($"Площадь грани: {cube.GetFaceArea()}");
                    Console.WriteLine($"Объем куба: {cube.GetVolume()}");
                    break;

                case 8:
                    DecimalCounter counter = new DecimalCounter(5, 0, 10);
                    Console.WriteLine($"Старт счетчика: {counter.CurrentValue}");
                    counter.Increment();
                    Console.WriteLine($"После увеличения: {counter.CurrentValue}");
                    counter.Decrement();
                    counter.Decrement();
                    Console.WriteLine($"После двух уменьшений: {counter.CurrentValue}");
                    break;

                case 9:
                    try
                    {
                        Time time = new Time(14, 30, 0);
                        Console.WriteLine($"Текущее время: {time.Hour}:{time.Minute}:{time.Second}");
                        time.AddMinutes(45);
                        Console.WriteLine($"После добавления 45 минут: {time.Hour}:{time.Minute}:{time.Second}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;

                case 10:
                    Triangle triangle = new Triangle(0, 0, 0, 4, 3, 0);
                    Console.WriteLine($"Периметр: {triangle.GetPerimeter()}");
                    Console.WriteLine($"Площадь: {triangle.GetArea()}");
                    triangle.PrintMedianIntersection();
                    break;

                case 11:
                    Student s1 = new Student("Николаев", "Олег", "Петрович", "ИВТ-21", "ФИТ", 2, "123-456");
                    s1.PrintGroupInfo();
                    break;

                case 12:
                    List<Hardware> components = new List<Hardware>()
                    {
                        new Hardware("Видеокарта", "NVIDIA", "RTX 4090", 100, 150000),
                        new Hardware("Видеокарта", "AMD", "RX 7600", 40, 30000),
                        new Hardware("Процессор", "Intel", "i9-14900K", 95, 60000),
                        new Hardware("Процессор", "AMD", "Ryzen 5 3600", 35, 10000)
                    };
                    Hardware.PrintMostPowerful(components);
                    Hardware.PrintCheapest(components);
                    break;

                case 13:
                    Runner runner = new Runner("Дмитрий", 180, 75, 8000, 140, 500);
                    Console.WriteLine($"Бегун {runner.name} пробежал: {runner.CalculateDistance()} км");
                    break;

                case 14:
                    Pyramid pyramid = new Pyramid(6, 8);
                    Console.WriteLine($"Характеристики пирамиды: Основание = {pyramid.BaseSide}, Высота = {pyramid.Height}");
                    Console.WriteLine($"Объем пирамиды: {pyramid.GetVolume()}");
                    Console.WriteLine($"Площадь полной поверхности: {pyramid.GetSurfaceArea()}");
                    break;
            }
        }

        static void RunAllVariants()
        {
            for (int i = 1; i <= 14; i++)
            {
                RunSingleVariant(i);
                Console.WriteLine(new string('-', 50));
            }
        }
    }


    class Phone
    {
        public string number;
        public string model;
        public double weight;
        public Phone(string number, string model, double weight)
        {
            this.number = number; this.model = model; this.weight = weight;
        }
        public void receiveCall(string name) => Console.WriteLine($"Звонит {name}");
        public string getNumber() => number;
        public void sendMessage(params string[] numbers)
        {
            Console.WriteLine("Отправка сообщения на номера:");
            foreach (var num in numbers) Console.WriteLine(num);
        }
    }


    class Person
    {
        public string fullName;
        public int age;
        public Person() { fullName = "Неизвестно"; age = 0; }
        public Person(string fullName, int age) { this.fullName = fullName; this.age = age; }
        public void move() => Console.WriteLine($"{fullName} идет.");
        public void talk() => Console.WriteLine($"{fullName} говорит.");
    }


    class Matrix
    {
        public double[,] data;
        public int rows, cols;
        public Matrix(int rows, int cols)
        {
            this.rows = rows; this.cols = cols; data = new double[rows, cols];
        }
        public Matrix Add(Matrix other)
        {
            Matrix result = new Matrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result.data[i, j] = this.data[i, j] + other.data[i, j];
            return result;
        }
        public Matrix MultiplyByNumber(double number)
        {
            Matrix result = new Matrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result.data[i, j] = this.data[i, j] * number;
            return result;
        }
        public void Print()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write($"{data[i, j]} \t");
                Console.WriteLine();
            }
        }
    }


    class Reader
    {
        public string fullName;
        public int cardNumber;
        public string faculty, birthDate, phone;
        public Reader(string fullName, int cardNumber, string faculty, string birthDate, string phone)
        {
            this.fullName = fullName; this.cardNumber = cardNumber; this.faculty = faculty; this.birthDate = birthDate; this.phone = phone;
        }
        public void takeBook(string bookName) => Console.WriteLine($"{fullName} взял книгу: {bookName}");
        public void returnBook(string bookName) => Console.WriteLine($"{fullName} вернул книгу: {bookName}");
    }
    class Tiles
    {
        public string brand;
        public double size_h, size_w, price;
        public void getData() => Console.WriteLine($"Плитка {brand}: размер {size_h}x{size_w} см, цена: {price} руб.");
    }

    class Children
    {
        private string firstName, lastName;
        private int age;
        public void InputData(string fName, string lName, int a) { firstName = fName; lastName = lName; age = a; }
        public void DisplayData() => Console.WriteLine($"Ребенок: {firstName} {lastName}, Возраст: {age} лет");
    }

    class Cube
    {
        private double edge;
        public double Edge => edge;
        public Cube(double edge) => this.edge = edge;
        public double GetFaceArea() => edge * edge;
        public double GetVolume() => edge * edge * edge;
    }

    class DecimalCounter
    {
        private int currentValue, min, max;
        public int CurrentValue => currentValue;
        public DecimalCounter() { min = 0; max = 9; currentValue = 0; }
        public DecimalCounter(int start, int min, int max) { this.min = min; this.max = max; this.currentValue = start; }
        public void Increment() { if (currentValue < max) currentValue++; }
        public void Decrement() { if (currentValue > min) currentValue--; }
    }

    class Time
    {
        private int hour, minute, second;
        public int Hour { get => hour; set => hour = (value >= 0 && value < 24) ? value : throw new ArgumentException("Неверный час!"); }
        public int Minute { get => minute; set => minute = (value >= 0 && value < 60) ? value : throw new ArgumentException("Неверная минута!"); }
        public int Second { get => second; set => second = (value >= 0 && value < 60) ? value : throw new ArgumentException("Неверная секунда!"); }
        public Time(int h, int m, int s) { Hour = h; Minute = m; Second = s; }
        public void AddMinutes(int minutes)
        {
            int totalMinutes = hour * 60 + minute + minutes;
            hour = (totalMinutes / 60) % 24; minute = totalMinutes % 60;
        }
    }

    class Triangle
    {
        public double x1, y1, x2, y2, x3, y3;
        public Triangle(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            this.x1 = x1; this.y1 = y1; this.x2 = x2; this.y2 = y2; this.x3 = x3; this.y3 = y3;
        }
        private double GetSide(double ax, double ay, double bx, double by) => Math.Sqrt(Math.Pow(bx - ax, 2) + Math.Pow(by - ay, 2));
        public double GetPerimeter() => GetSide(x1, y1, x2, y2) + GetSide(x2, y2, x3, y3) + GetSide(x3, y3, x1, y1);
        public double GetArea() => Math.Abs((x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2)) / 2.0);
        public void PrintMedianIntersection()
        {
            Console.WriteLine($"Точка пересечения медиан: ({Math.Round((x1 + x2 + x3) / 3, 2)}; {Math.Round((y1 + y2 + y3) / 3, 2)})");
        }
    }

    class Student
    {
        public string lastName, firstName, middleName, group, faculty, phone;
        public int course;
        public Student(string ln, string fn, string mn, string g, string fac, int c, string ph)
        {
            lastName = ln; firstName = fn; middleName = mn; group = g; faculty = fac; course = c; phone = ph;
        }
        public void PrintGroupInfo() => Console.WriteLine($"Студент привязан к группе: {group} (Направление: {faculty})");
    }

    class Hardware
    {
        public string type, brand, model;
        public int powerPoints;
        public double price;
        public Hardware(string t, string b, string m, int p, double pr)
        {
            type = t; brand = b; model = m; powerPoints = p; price = pr;
        }
        public static void PrintMostPowerful(List<Hardware> list)
        {
            Hardware best = list[0];
            foreach (var h in list) if (h.powerPoints > best.powerPoints) best = h;
            Console.WriteLine($"Самый мощный компонент: {best.brand} {best.model} ({best.powerPoints} баллов)");
        }
        public static void PrintCheapest(List<Hardware> list)
        {
            Hardware cheapest = list[0];
            foreach (var h in list) if (h.price < cheapest.price) cheapest = h;
            Console.WriteLine($"Самый дешевый компонент: {cheapest.brand} {cheapest.model} ({cheapest.price} руб)");
        }
    }

    class Runner
    {
        public string name;
        public double height, weight;
        public int steps, heartRate;
        public double calories;
        public Runner(string n, double h, double w, int s, int hr, double c)
        {
            name = n; height = h; weight = w; steps = s; heartRate = hr; calories = c;
        }
        public double CalculateDistance() => Math.Round((steps * ((height / 100.0) * 0.414)) / 1000.0, 2);
    }

    class Pyramid
    {
        private double baseSide, height;
        public double BaseSide => baseSide;
        public double Height => height;
        public Pyramid(double baseSide, double height) { this.baseSide = baseSide; this.height = height; }
        public double GetVolume() => (1.0 / 3.0) * (baseSide * baseSide) * height;
        public double GetSurfaceArea()
        {
            double apothem = Math.Sqrt(Math.Pow(height, 2) + Math.Pow(baseSide / 2.0, 2));
            return (baseSide * baseSide) + 4 * (0.5 * baseSide * apothem);
        }
    }
}