
namespace EnumeratorAndEnumerable;
    internal class Program
    {
        static void Main(string[] args)
        {
            Student studentGroup = new Student();

            foreach (Student s in studentGroup)
            {
                System.Console.WriteLine($"Name: {s.Name}, Unit: {s.Unit}");
            }
        }
    }



