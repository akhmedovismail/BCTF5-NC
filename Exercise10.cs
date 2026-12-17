using System;
using System.Collections.Generic;

namespace BCTF5_NC
{
    internal class Exercise10
    {
        public static void Run()
        {
            List<string> students = new List<string>();
            List<int> grades = new List<int>();

            int choice = 0;

            do
            {
                Console.WriteLine("\n--- STUDENT MANAGEMENT SYSTEM ---");
                Console.WriteLine("1. Add student");
                Console.WriteLine("2. View students");
                Console.WriteLine("3. View grades");
                Console.WriteLine("4. Calculate average grade");
                Console.WriteLine("5. Exit");

                try
                {
                    Console.Write("Choose an option: ");
                    choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter student name: ");
                            string name = Console.ReadLine();

                            Console.Write("Enter student grade: ");
                            int grade = int.Parse(Console.ReadLine());

                            if (grade < 0 || grade > 100)
                            {
                                Console.WriteLine("Invalid grade. Enter a number from 0 to 100.");
                            }
                            else
                            {
                                students.Add(name);
                                grades.Add(grade);

                                Console.WriteLine("Student added successfully!");
                            }
                            break;

                        case 2:
                            if (students.Count == 0)
                            {
                                Console.WriteLine("No students available.");
                            }
                            else
                            {
                                Console.WriteLine("Student List:");

                                foreach (string student in students)
                                {
                                    Console.WriteLine(student);
                                }
                            }
                            break;

                        case 3:
                            if (students.Count == 0)
                            {
                                Console.WriteLine("No students available.");
                            }
                            else
                            {
                                Console.WriteLine("Student Grades:");

                                for (int i = 0; i < students.Count; i++)
                                {
                                    Console.WriteLine($"{students[i]} - {grades[i]}");
                                }
                            }
                            break;

                        case 4:
                            if (grades.Count == 0)
                            {
                                Console.WriteLine("No grades available.");
                            }
                            else
                            {
                                int sum = 0;

                                for (int i = 0; i < grades.Count; i++)
                                {
                                    sum += grades[i];
                                }

                                double average = (double)sum / grades.Count;

                                Console.WriteLine($"Average grade: {average}");
                            }
                            break;

                        case 5:
                            Console.WriteLine("Goodbye!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }

            } while (choice != 5);
        }
    }
}