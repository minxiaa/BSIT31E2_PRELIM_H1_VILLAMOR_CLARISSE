using System;
using System.Collections.Generic;

List<string> students = new List<string>();
List<double> gr1 = new List<double>();
List<double> gr2 = new List<double>();
List<double> gr3 = new List<double>();

while (true)
{
    Console.WriteLine("\n===== STUDENT SYSTEM =====");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View All Students");
    Console.WriteLine("3. Compute Average Grade");
    Console.WriteLine("4. Find Highest Grade");
    Console.WriteLine("5. Exit");
    Console.WriteLine("==========================");
    Console.Write("Choose an option: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid input. Please enter a number from 1-5.\n");
        continue;
    }

    if (choice == 1)
    {
        Console.Write("\nEnter student name: ");
        string name = Console.ReadLine();
        students.Add(name);

        Console.Write("Enter grade 1: ");
        double g1 = double.Parse(Console.ReadLine());
        gr1.Add(g1);

        Console.Write("Enter grade 2: ");
        double g2 = double.Parse(Console.ReadLine());
        gr2.Add(g2);

        Console.Write("Enter grade 3: ");
        double g3 = double.Parse(Console.ReadLine());
        gr3.Add(g3);

        Console.WriteLine("Student added successfully!\n");
    }

    else if (choice == 2)
    {
        if (students.Count == 0)
        {
            Console.WriteLine("\nStudent list is empty...");
        }
        else
        {

            for (int i = 0; i < students.Count; i++)
            {
                double average = (gr1[i] + gr2[i] + gr3[i]) / 3;

                Console.WriteLine($"\nName: {students[i]}");
                Console.WriteLine($"Grades: {gr1[i]}, {gr2[i]}, {gr3[i]}");
                Console.WriteLine($"Average: {average:F2}");
            }

            Console.WriteLine();
        }
    }

    else if (choice == 3)
    {
        if (students.Count == 0)
        {
            Console.WriteLine("\nStudent list is empty...");
        }
        else
        {
            Console.WriteLine("\n===== CLASS AVERAGE =====");

            double totalAverages = 0;

            for (int i = 0; i < students.Count; i++)
            {
                double average = (gr1[i] + gr2[i] + gr3[i]) / 3;
                totalAverages += average;
            }

            double classAverage = totalAverages / students.Count;

            Console.WriteLine($"Overall Average Grade: {classAverage:F2}");
        }
    }

    else if (choice == 4)
    {
        if (students.Count == 0)
        {
            Console.WriteLine("\nStudent list is empty...");
        }
        else
        {
            double highestAverage = (gr1[0] + gr2[0] + gr3[0]) / 3;
            string topStudent = students[0];

            for (int i = 1; i < students.Count; i++)
            {
                double average = (gr1[i] + gr2[i] + gr3[i]) / 3;

                if (average > highestAverage)
                {
                    highestAverage = average;
                    topStudent = students[i];
                }
            }

            Console.WriteLine("\n===== HIGHEST GRADE =====");
            Console.WriteLine($"Top Student: {topStudent}");
            Console.WriteLine($"Highest Average: {highestAverage:F2}");
        }
    }

    else if (choice == 5)
    {
        Console.WriteLine("\nExiting program...");
        Console.WriteLine("Goodbye!");
        break;
    }

    else
    {
        Console.WriteLine("Invalid input. Please only type 1-5.");
    }
}