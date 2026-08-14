using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

namespace MultithreadedStudentTaskManager
{
    // Student class
    class Student
    {
        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public double Marks { get; set; }

        public Student(string studentName, string studentNumber, double marks)
        {
            StudentName = studentName;
            StudentNumber = studentNumber;
            Marks = marks;
        }
    }

    class Program
    {
        // List containing students
        static List<Student> students = new List<Student>()
        {
            new Student("Lefa", "ST001", 75),
            new Student("Thabo", "ST002", 68),
            new Student("Kagiso", "ST003", 72),
            new Student("Mpho", "ST004", 61),
            new Student("Tshepo", "ST005", 66)
        };

        // Method 1: Display student information
        static void DisplayStudentInformation()
        {
            Console.WriteLine("Student Information Thread Started...");
            Console.WriteLine("Thread ID: " + Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();

            foreach (Student student in students)
            {
                Console.WriteLine("Student: " + student.StudentName);
                Console.WriteLine("Student Number: " + student.StudentNumber);
                Console.WriteLine("Marks: " + student.Marks);
                Console.WriteLine("-----------------------------");

                // Small delay to demonstrate threading
                Thread.Sleep(500);
            }

            Console.WriteLine("Student Information Thread Completed...");
            Console.WriteLine();
        }

        // Method 2: Calculate average mark
        static void CalculateAverage()
        {
            Console.WriteLine("Calculating Average Thread Started...");
            Console.WriteLine("Thread ID: " + Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();

            double total = 0;

            foreach (Student student in students)
            {
                total += student.Marks;
                Thread.Sleep(300);
            }

            double average = total / students.Count;

            Console.WriteLine("Average Mark: " + average.ToString("F2"));
            Console.WriteLine();
            Console.WriteLine("Calculating Average Thread Completed...");
            Console.WriteLine();
        }

        // Method 3: Generate report
        static void GenerateReport()
        {
            Console.WriteLine("Report Thread Started...");
            Console.WriteLine("Thread ID: " + Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();

            Thread.Sleep(1000);

            Console.WriteLine("========== STUDENT REPORT ==========");
            Console.WriteLine("Number of Students: " + students.Count);
            Console.WriteLine("Report Generation Complete.");
            Console.WriteLine("====================================");
            Console.WriteLine();

            Console.WriteLine("Report Thread Completed...");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("   MULTITHREADED STUDENT TASK MANAGER");
            Console.WriteLine("==============================================");
            Console.WriteLine();

            // Create three threads
            Thread studentInfoThread = new Thread(DisplayStudentInformation);
            Thread averageThread = new Thread(CalculateAverage);
            Thread reportThread = new Thread(GenerateReport);

            // Start the threads
            studentInfoThread.Start();
            averageThread.Start();
            reportThread.Start();

            // Wait for all threads to finish
            studentInfoThread.Join();
            averageThread.Join();
            reportThread.Join();

            Console.WriteLine();
            Console.WriteLine("==============================================");
            Console.WriteLine("All student management tasks completed.");
            Console.WriteLine("Main Thread Completed.");
            Console.WriteLine("==============================================");

            Console.ReadKey();
        }





    }
}
 