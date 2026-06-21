using System;
using System.Collections.Generic;

List<Student> students = new List<Student>();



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

        Console.WriteLine("\nEnter student name: ");

        string name = Console.ReadLine();



        Console.WriteLine("Enter grade 1: ");

        string frst = Console.ReadLine();

        int g1 = Convert.ToInt32(frst);



        Console.WriteLine("Enter grade 2: ");

        string snd = Console.ReadLine();

        int g2 = Convert.ToInt32(snd);



        Console.WriteLine("Enter grade 3: ");

        string trd = Console.ReadLine();

        int g3 = Convert.ToInt32(trd);


        Student student = new(name, g1, g2, g3);

        students.Add(student);


    }


    else if (choice == 2)

    {

        if (students.Count == 0)

        {

            Console.WriteLine("\nStudent list is empty...");

        }

        else
        {

            foreach (Student student in students)
            {

                Console.WriteLine($"\nstudent.printname()");
                Console.WriteLine(student.Grades());
                Console.WriteLine($"Average: {student.Average():F2}");

            }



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

            double add = 0;
            foreach (Student student in students)
            {
                double average = student.Average();
                add += average;

            }

            double classave = add / students.Count;
            Console.WriteLine($"Overall Average Grade: {classave:F2}");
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

            Console.WriteLine("\n===== HIGHEST GRADE =====");

            Student topStudent = students[0];

            foreach (Student student in students)
            {
                if (student.Average() > topStudent.Average())
                {
                    topStudent = student;
                }
            }

            Console.WriteLine($"Top Student: {topStudent.Name()}");
            Console.WriteLine($"Highest Average: {topStudent.Average():F2}");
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

