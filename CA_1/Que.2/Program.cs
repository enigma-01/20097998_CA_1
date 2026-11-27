
using System;
using System.Collections.Generic;

class Program
{
    // Dictionary to store student records
    static Dictionary<string, Student> students =
        new Dictionary<string, Student>();
    static void Main(string[] args)
    {
        AddSampleStudents();

        int choice = -1;

        do
        {
            Console.WriteLine("\n//////////////////////////////////");
            Console.WriteLine("       STUDENT RECORD SYSTEM");
            Console.WriteLine("//////////////////////////////////");
            Console.WriteLine("1. Search Student");
            Console.WriteLine("2. Display Total Students");
            Console.WriteLine("0. Exit");
            Console.WriteLine("//////////////////////////////////");

            Console.Write("Enter your choice: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                choice = -1;
                continue;
            }

            switch (choice)
            {
                case 1:
                    SearchStudent();
                    break;

                case 2:
                    Console.WriteLine(
                        "Total Students Stored: " + students.Count);
                    break;

                case 0:
                    Console.WriteLine(
                        "Thank you for using Student Records!");
                    break;

                default:
                    Console.WriteLine("Invalid choice try again.");
                    break;
            }

        } while (choice != 0);
    }

    static void SearchStudent()
    {
        Console.Write("\nEnter Student ID: ");
        string id = Console.ReadLine() ?? "";

        if (students.ContainsKey(id))
        {
            Console.WriteLine("\nStudent record found!");
            students[id].DisplayDetails();
        }
        else
        {
            Console.WriteLine("\nStudent ID not found.");
        }
    }
    static void AddSampleStudents()
    {
        students.Add("20056", new Student(
            "20001010", "steve rogers",
            new int[] { 70, 69, 58, 63, 72 },
            new string[] { "B+", "B", "C", "B", "B+" }));

        students.Add("20057", new Student(
            "20001011", "Tony Stark",
            new int[] { 80, 77, 69, 79, 85 },
            new string[] { "A", "B+", "B", "B+", "A" }));

        students.Add("20058", new Student(
            "20001012", "Natasha Romanoff",
            new int[] { 68, 70, 60, 75, 68 },
            new string[] { "B", "B+", "C+", "B+", "B" }));

        students.Add("20059", new Student(
            "20001013", "Bruce banner",
            new int[] { 55, 60, 58, 62, 65 },
            new string[] { "C", "C+", "C", "C+", "B" }));

        students.Add("20060", new Student(
            "20001014", "Peter Parker",
            new int[] { 90, 85, 83, 92, 87 },
            new string[] { "A+", "A", "A", "A+", "A" }));

        students.Add("20001015", new Student(
            "20001015", "Amanda",
            new int[] { 78, 68, 75, 70, 78 },
            new string[] { "B+", "B", "B+", "B+", "B+" }));

        students.Add("20063", new Student(
            "20001016", "Oliver",
            new int[] { 60, 62, 65, 58, 70 },
            new string[] { "C+", "C+", "B", "C", "B+" }));

        students.Add("20065", new Student(
            "20001017", "Jimmy",
            new int[] { 78, 82, 74, 80, 76 },
            new string[] { "B+", "A", "B+", "A", "B+" }));

        students.Add("20067", new Student(
            "20001018", "Alexander",
            new int[] { 85, 88, 80, 84, 90 },
            new string[] { "A", "A", "A", "A", "A+" }));

        students.Add("20068", new Student(
            "20001019", "Sophia",
            new int[] { 50, 55, 60, 52, 58 },
            new string[] { "C", "C", "C+", "C", "C" }));

        students.Add("20069", new Student(
            "20001020", "Josh Murphy",
            new int[] { 68, 72, 70, 75, 73 },
            new string[] { "B", "B+", "B+", "B+", "B+" }));

        students.Add("20072", new Student(
            "20001021", "Anna Lucia",
            new int[] { 84, 90, 88, 87, 98 },
            new string[] { "A", "A+", "A", "A", "A+" }));

        students.Add("20073", new Student(
            "20001022", "Jackson Smith",
            new int[] { 75, 77, 72, 80, 73 },
            new string[] { "B+", "B+", "B+", "A", "B+" }));

        students.Add("20074", new Student(
            "20001023", "David Laid",
            new int[] { 68, 65, 68, 60, 66 },
            new string[] { "C+", "B", "B", "C+", "B" }));

        students.Add("20078", new Student(
            "20001024", "Chris Bumstead",
            new int[] { 82, 85, 80, 88, 84 },
            new string[] { "A", "A", "A", "A", "A" }));

        students.Add("20079", new Student(
            "20001025", "Ramon",
            new int[] { 58, 62, 55, 60, 64 },
            new string[] { "C", "C+", "C", "C+", "B" }));

        students.Add("20081", new Student(
            "20001026", "Yami sukehiro",
            new int[] { 70, 74, 76, 72, 78 },
            new string[] { "B+", "B+", "B+", "B+", "B+" }));

        students.Add("20082", new Student(
            "20001027", "Asta",
            new int[] { 95, 92, 90, 94, 96 },
            new string[] { "A+", "A+", "A+", "A+", "A+" }));

        students.Add("20083", new Student(
            "20001028", "Amanda Waller",
            new int[] { 69, 68, 64, 70, 77 },
            new string[] { "B", "B", "B", "B+", "B+" }));

        students.Add("20084", new Student(
            "20001029", "James Jonnathan",
            new int[] { 79, 73, 78, 78, 80 },
            new string[] { "B+", "B+", "B+", "B+", "A" }));
    }
}
