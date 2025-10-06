namespace Ice2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Dictionary example
            Dictionary<int, string> students = new Dictionary<int, string>()
            {
                { 101, "Mohau" },
                { 102, "Alicia" },
                { 103, "John" },
                { 104, "Neo" }
            };

            Console.WriteLine("Student List:");
            foreach (var student in students)
            {
                Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            }


            //Hashsets
            HashSet<string> courseCodes = new HashSet<string>()
            {
                "PROG7312", "PROG7314", "INSY7314", "INSY7312" // Duplicate
            };

            Console.WriteLine("Unique Course Codes:");
            foreach (var code in courseCodes)
            {
                Console.WriteLine(code);
            }

            //Set Operations
            HashSet<string> mathStudents = new HashSet<string> { "John", "Mpho", "Palwanda" };
            HashSet<string> scienceStudents = new HashSet<string> { "Mpho", "Alicia", "Palwanda" };

            // Students in both classes (intersection)
            var bothClasses = new HashSet<string>(mathStudents);
            bothClasses.IntersectWith(scienceStudents);

            // Students only in Math (difference)
            var onlyMath = new HashSet<string>(mathStudents);
            onlyMath.ExceptWith(scienceStudents);

            // All students (union)
            var allStudents = new HashSet<string>(mathStudents);
            allStudents.UnionWith(scienceStudents);

            Console.WriteLine("Students in both classes:");
            Console.WriteLine(string.Join(", ", bothClasses));

            Console.WriteLine("\nStudents only in Math:");
            Console.WriteLine(string.Join(", ", onlyMath));

            Console.WriteLine("\nAll students:");
            Console.WriteLine(string.Join(", ", allStudents));
        }
    }
}
