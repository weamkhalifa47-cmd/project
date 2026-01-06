using System;
using System.Collections.Generic;
using System.Linq;

enum Grade
{
    Fail,
    Good,
    VeryGood,
    Excellent
}

class Student
{
    public int Id;
    public string FullName;
    public string Governorate;
    public double Exam1;
    public double Exam2;
    public double Average;
    public Grade Grade;
}

class Program
{
  
    static LinkedList<Student> students = new LinkedList<Student>();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Student Management System ===");
        Console.WriteLine("Enter data for 5 students:\n");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Student {i + 1}");
            students.AddLast(CreateStudent());
            Console.WriteLine("----------------------------");
        }

        int choice;
        do
        {
            ShowMenu();
            while (!int.TryParse(Console.ReadLine(), out choice))
                Console.Write("Please enter a valid number: ");

            switch (choice)
            {
                case 1:
                    DisplayStudents();
                    break;

                case 2:
                    SortMenu();
                    break;

                case 3:
                    SearchMenu();
                    break;

                case 4:
                    AddStudentMenu();
                    break;

                case 0:
                    Console.WriteLine("Program terminated.");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

        } while (choice != 0);
    }

    static void ShowMenu()
    {
        Console.WriteLine("\nChoose an option:");
        Console.WriteLine("1- Display all students");
        Console.WriteLine("2- Sort students");
        Console.WriteLine("3- Search students by average (Recursive)");
        Console.WriteLine("4- Add new student");
        Console.WriteLine("0- Exit");
        Console.Write("Your choice: ");
    }

    static Student CreateStudent()
    {
        Student s = new Student();

        Console.Write("Student ID: ");
        while (!int.TryParse(Console.ReadLine(), out s.Id))
            Console.Write("Enter a valid number: ");

        Console.Write("Full name: ");
        s.FullName = Console.ReadLine();

        Console.Write("Governorate: ");
        s.Governorate = Console.ReadLine();

        Console.Write("Exam 1 mark: ");
        while (!double.TryParse(Console.ReadLine(), out s.Exam1))
            Console.Write("Enter a valid number: ");

        Console.Write("Exam 2 mark: ");
        while (!double.TryParse(Console.ReadLine(), out s.Exam2))
            Console.Write("Enter a valid number: ");

        s.Average = (s.Exam1 + s.Exam2) / 2;

        s.Grade = CalculateGrade(s.Average);

        return s;
    }

    static Grade CalculateGrade(double avg)
    {
        if (avg >= 85) return Grade.Excellent;
        if (avg >= 75) return Grade.VeryGood;
        if (avg >= 60) return Grade.Good;
        return Grade.Fail;
    }

    static void DisplayStudents()
    {
        Console.WriteLine("\n--- Students List ---");
        foreach (var s in students)
            PrintStudent(s);
    }

    static void PrintStudent(Student s)
    {
        Console.WriteLine(
          $"ID: {s.Id} | Name: {s.FullName} | Governorate: {s.Governorate} | " +
          $"Average: {s.Average:F2} | Grade: {s.Grade}"
        );
    }

    static void SortMenu()
    {
        Console.WriteLine("\nChoose sorting method:");
        Console.WriteLine("1- Sort by name (A-Z)");
        Console.WriteLine("2- Sort by average (Ascending)");
        Console.Write("Your choice: ");

        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice))
            Console.Write("Enter a valid number: ");

        if (choice == 1)
            SortByName();
        else if (choice == 2)
            SortByAverage();
        else
            Console.WriteLine("Invalid choice.");
    }
    
    static void SortByName()
    {
        var list = students.OrderBy(s => s.FullName).ToList();
        students = new LinkedList<Student>(list);
        Console.WriteLine("Students sorted by name successfully.");
    }

    static void SortByAverage()
    {
        var list = students.OrderBy(s => s.Average).ToList();
        students = new LinkedList<Student>(list);
        Console.WriteLine("Students sorted by average successfully.");
    }

    static void SearchMenu()
    {
        Console.Write("Enter average to search for: ");
        double mark;
        while (!double.TryParse(Console.ReadLine(), out mark))
            Console.Write("Enter a valid number: ");

        var list = students.ToList();
        bool found = false;

        RecursiveSearch(list, mark, 0, ref found);

        if (!found)
            Console.WriteLine("No students found with this average.");
    }

    static void RecursiveSearch(List<Student> list, double mark, int index, ref bool found)
    {
        if (index == list.Count)
            return;

        if (Math.Round(list[index].Average) == Math.Round(mark))
        {
            PrintStudent(list[index]);
            found = true;
        }

        RecursiveSearch(list, mark, index + 1, ref found);
    }

    static void AddStudentMenu()
    {
        Console.WriteLine("Where do you want to add the student?");
        Console.WriteLine("1- At the beginning");
        Console.WriteLine("2- At the end");
        Console.Write("Your choice: ");

        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice))
            Console.Write("Enter a valid number: ");

        Student s = CreateStudent();

        if (choice == 1)
            students.AddFirst(s);
        else if (choice == 2)
            students.AddLast(s);
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        Console.WriteLine("Student added successfully.");
    }
}
