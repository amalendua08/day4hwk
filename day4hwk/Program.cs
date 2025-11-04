using System;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Enter your full name: ");
            string fullName = Console.ReadLine();

            Console.Write("Enter the course name: ");
            string courseName = Console.ReadLine();

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Have you completed the prerequisites? (yes/no): ");
            string prerequisites = Console.ReadLine();

            
            Console.WriteLine("Hello, " + fullName.ToUpper());

            
            bool containsCSharp = courseName.ToLower().Contains("c#");
            Console.WriteLine("Course includes 'C#': " + containsCSharp);

            if (age >= 18 && prerequisites.ToLower() == "yes")
            {
                Console.WriteLine("Registration successful! You meet all the requirements.");
            }
            else
            {
                Console.Write(" Registration failed");

                if (age < 18 && prerequisites.ToLower() != "yes")
                {
                    Console.WriteLine("You are under 18 and have not completed the prerequisites.");
                }
                else if (age < 18)
                {
                    Console.WriteLine("You must be at least 18 years old to register.");
                }
                else
                {
                    Console.WriteLine("You must complete the prerequisites before registering.");
                }
            }
        }
    }
}

