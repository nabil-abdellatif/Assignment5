using System;

namespace Assignment2_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Array of Persons

            Person[] people = new Person[3];
            people[0] = new Person("Ali", 20);
            people[1] = new Person("Sara", 25);
            people[2] = new Person("Omar", 30);

            foreach (var person in people)
            {
                Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            }

            Console.WriteLine();
            #endregion


            #region  Point Distance
            Console.WriteLine("Enter coordinates for Point 1 (x then y):");
            string? p1xInput = Console.ReadLine();
            string? p1yInput = Console.ReadLine();

            Console.WriteLine("Enter coordinates for Point 2 (x then y):");
            string? p2xInput = Console.ReadLine();
            string? p2yInput = Console.ReadLine();

            if (double.TryParse(p1xInput, out double p1x) &&
                double.TryParse(p1yInput, out double p1y) &&
                double.TryParse(p2xInput, out double p2x) &&
                double.TryParse(p2yInput, out double p2y))
            {
                Point p1 = new Point { X = p1x, Y = p1y };
                Point p2 = new Point { X = p2x, Y = p2y };

                double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
                Console.WriteLine($"Distance between points: {distance}");
            }
            else
            {
                Console.WriteLine("Invalid coordinates entered.");
            }
            Console.WriteLine();
            #endregion


            #region  Oldest Person
            Person[] persons = new Person[3];

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Enter name for person {i + 1}: ");
                string? nameInput = Console.ReadLine();

                Console.Write($"Enter age for person {i + 1}: ");
                string? ageInput = Console.ReadLine();

                if (!string.IsNullOrEmpty(nameInput) && int.TryParse(ageInput, out int age))
                {
                    persons[i] = new Person { Name = nameInput, Age = age };
                }
                else
                {
                    Console.WriteLine("Invalid input, using default values.");
                    persons[i] = new Person { Name = "Unknown", Age = 0 };
                }
            }

            Person oldest = persons[0];
            foreach (var person in persons)
            {
                if (person.Age > oldest.Age)
                {
                    oldest = person;
                }
            }

            Console.WriteLine($"Oldest person: {oldest.Name}, Age: {oldest.Age}");
            Console.WriteLine();
            #endregion


            #region Rectangle with Encapsulation

            Rectangle rect = new Rectangle();
            Console.Write("Enter width: ");
            string widthInput = Console.ReadLine() ?? "0"; 
            if (double.TryParse(widthInput, out double widthValue))
                rect.Width = widthValue;
            else
                Console.WriteLine("Invalid width input! Defaulted to 0.");

            Console.Write("Enter height: ");
            string heightInput = Console.ReadLine() ?? "0"; 
            if (double.TryParse(heightInput, out double heightValue))
                rect.Height = heightValue;
            else
                Console.WriteLine("Invalid height input! Defaulted to 0.");

            rect.DisplayInfo();

            #endregion
        }
    }

    // ===== Struct Definitions =====

    #region Struct Person
    struct Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
    #endregion

    #region Struct Point
    struct Point
    {
        public double X { get; set; }
        public double Y { get; set; }
    }
    #endregion

    #region Struct Rectangle
    struct Rectangle
    {
        private double width;
        private double height;

        public double Width
        {
            get => width;
            set
            {
                if (value < 0)
                    Console.WriteLine("Width cannot be negative!");
                else
                    width = value;
            }
        }

        public double Height
        {
            get => height;
            set
            {
                if (value < 0)
                    Console.WriteLine("Height cannot be negative!");
                else
                    height = value;
            }
        }

        public double Area => width * height;

        public void DisplayInfo()
        {
            Console.WriteLine($"Width: {width}, Height: {height}, Area: {Area}");
        }
    }
    #endregion
}