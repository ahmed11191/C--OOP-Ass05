namespace C__OOP_Ass05
{
    #region Q1
    public interface IShape
    {
        double Area { get; }
        void DisplayShapeInfo();
    }

    public interface ICircle : IShape
    {
        double Radius { get; set; }
    }

    public interface IRectangle : IShape
    {
        double Width { get; set; }
        double Height { get; set; }
    }

    public class Circle : ICircle
    {
        public double Radius { get; set; }
        public double Area => Math.PI * Radius * Radius;
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle: Radius = {Radius}, Area = {Area:F2}");
        }
    }

    public class Rectangle : IRectangle
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double Area => Width * Height;
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle: Width = {Width}, Height = {Height}, Area = {Area:F2}");
        }
    }
    #endregion
    #region Q2
    struct Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
    #endregion
    #region Q3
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

    internal class Program
    {


        static void Main(string[] args)
        {
            #region Q1
            //ICircle circle = new Circle { Radius = 5 };
            //circle.DisplayShapeInfo();

            //IRectangle rectangle = new Rectangle { Width = 4, Height = 6 };
            //rectangle.DisplayShapeInfo();
            #endregion
            #region Q2
            //Console.Write("Enter X1: ");
            //double x1 = double.Parse(Console.ReadLine());
            //Console.Write("Enter Y1: ");
            //double y1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter X2: ");
            //double x2 = double.Parse(Console.ReadLine());
            //Console.Write("Enter Y2: ");
            //double y2 = double.Parse(Console.ReadLine());

            //Point p1 = new Point(x1, y1);
            //Point p2 = new Point(x2, y2);

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"Distance = {distance:F2}");
            #endregion
            #region Q3
            Person[] persons = new Person[3];

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Enter name of person {i + 1}: ");
                string name = Console.ReadLine();
                Console.Write($"Enter age of person {i + 1}: ");
                int age = int.Parse(Console.ReadLine());
                persons[i] = new Person(name, age);
            }

            Person oldest = persons[0];
            for (int i = 1; i < persons.Length; i++)
            {
                if (persons[i].Age > oldest.Age)
                    oldest = persons[i];
            }

            Console.WriteLine($"Oldest Person: {oldest.Name}, Age: {oldest.Age}");
            #endregion

        }
    }
}