using System;

class Program
{
    static void Main(string[] args)
    {
        // Part 4 (1) - Test Abstraction:
        // Compiler Error: CS0144 - Cannot create an instance of the abstract type or interface 'SchoolMember'
        // SchoolMember test = new SchoolMember("Test", 101);

        // Polymorphism: Base class type holding derived class objects
        SchoolMember member1 = new Teacher("Mr. Cruz", 2045, "Computer Programming II");
        SchoolMember member2 = new Student("Angela Reyes", 1082, "TVL-ICT");

        // Encapsulation check: Passing a negative ID (-5) triggers the property's validation rule (defaults to 1000)
        SchoolMember member3 = new Student("Marco Santos", -5, "TVL-ICT");

        // Part 4 (2) - Instantiate Staff object
        SchoolMember member4 = new Staff("Ms. Dizon", 3010, "Registrar");

        // Store all objects in a single parent-type array
        SchoolMember[] directory = { member1, member2, member3, member4 };

        foreach (SchoolMember person in directory)
        {
            person.DisplayProfile();
            person.PerformRole();
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
