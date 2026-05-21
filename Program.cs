using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Marks_of_stundent_detials
{
    // ---- student  details using class and object ----
    public class Student
    {

        static string collegename = "ABC College";

        int sid;
        string sname;
        int age;
        int marks;
        int avg;
        int totalmarks;
    }
    //    public void studentdetails()
    //    {

    //            Console.WriteLine("Enter Student ID:");
    //            sid = int.Parse(Console.ReadLine());

    //            Console.WriteLine("Enter Student Name:");
    //            sname = Console.ReadLine();

    //            Console.WriteLine("Enter Student Age:");
    //            age = int.Parse(Console.ReadLine());
    //    }
    //    public void displayCollege()
    //    {
    //        Console.WriteLine("College Name: " + collegename);
    //    }


    //    public void StudentResult()
    //    {
    //        Console.WriteLine("Enter Student ID:");
    //        sid = int.Parse(Console.ReadLine());

    //        Console.WriteLine("Enter Student Name:");
    //        sname = Console.ReadLine();

    //        Console.WriteLine("Enter Student Age:");
    //        age = int.Parse(Console.ReadLine());
    //        Console.WriteLine("enter student marks:");
    //         marks = Convert.ToInt32(Console.ReadLine());
    //        if (marks >= 90)
    //        {
    //            Console.WriteLine("Grade: A");
    //        }
    //        else if (marks >= 80)
    //        {
    //            Console.WriteLine("Grade: B");
    //        }
    //        else if (marks >= 70)
    //        {
    //            Console.WriteLine("Grade: C");
    //        }
    //        else if (marks >= 60)
    //        {
    //            Console.WriteLine("Grade: D");
    //        }
    //        else
    //        {
    //            Console.WriteLine("Grade: F");
    //        }
    //        avg = marks / 5;
    //        totalmarks = marks * 5;

    //    }
    //    public void CalculateAverage(int id, string sname, int sage,int Marks)
    //    {
    //        int sid = id;
    //        string sname1 = sname;
    //        int age = sage;
    //        int marsks = Marks;



    //    }

    //    public void DisplayStudentDetails()
    //    {
    //        Console.WriteLine("Student ID is: " + sid);
    //        Console.WriteLine("Student Name is: " + sname);
    //        Console.WriteLine("Student Age is: " + age);
    //        Console.WriteLine("Student Marks is: " + marks);
    //        Console.WriteLine("Average Marks: " + avg);
    //        Console.WriteLine("Total Marks: " + totalmarks);
    //
    //  }
    //---- employee details using class and object based on local methods ---
    //class employee
    //{
    //    static string companyname = "ABC Company";
    //    int empid;
    //    string empname;
    //    double salary;
    //    public void employeedetails()
    //    {
    //        Console.WriteLine("Enter Employee ID:");
    //        empid = int.Parse(Console.ReadLine());
    //        Console.WriteLine("Enter Employee Name:");
    //        empname = Console.ReadLine();
    //        Console.WriteLine("Enter Employee Salary:");
    //        salary = double.Parse(Console.ReadLine());
    //    }
    //    public void displaycompany()
    //    {
    //        Console.WriteLine("Company Name: " + companyname);
    //    }
    //    public void displayemployeedetails()
    //    {
    //        Console.WriteLine("Employee ID is: " + empid);
    //        Console.WriteLine("Employee Name is: " + empname);
    //        Console.WriteLine("Employee Salary is: " + salary);
    //    }
    //    public void CalculateBonus(int id, string name, double salary, double percentage)
    //    {
    //        int empid = id;
    //        string empname = name;
    //        double empsalary = salary;
    //        double bonus = empsalary * 0.1;
    //        double salarywithbonus = empsalary * (percentage / 100);
    //        Console.WriteLine("Employee Bonus is: " + bonus);
    //        Console.WriteLine("Employee Salary with Bonus is: " + empsalary + salarywithbonus);

    ////    }
    //}
    //----Constructor in class and object ---
    class student
    {
        int id;     //---system define constructor---
        string name;

        //public student()  //--- constructor---
        //{
        //     id = 101;
        //     name = "sita"; //---user define constructor---

        //}

        public void studentdetails()
        {
            Console.WriteLine("Student ID is: " + id);
            Console.WriteLine("Student Name is: " + name);
        }
    }

    internal class Program
        {
       
        static void Main(string[] args)
        {
            //    Student obj = new Student();

            //    obj.displayCollege();
            //    obj.studentdetails();
            //    obj.StudentResult();
            //    obj.DisplayStudentDetails();

            //    obj.CalculateAverage(101,"sita",21,99);
            //    Student obj1 = new Student();
            //    obj1.StudentResult();
            //    obj1.StudentResult();
            //    obj1.DisplayStudentDetails();
            //    obj1.CalculateAverage(102,"ram",23,88);
            //   Student obj2 = new Student();
            //    obj2.StudentResult();
            //    obj2.DisplayStudentDetails();
            //    obj2.studentdetails();
            //    obj2.CalculateAverage(103,"hanuman",22,77);

            //    Console.ReadLine();
            //}
            //--- employee details using class and object based on local methods ---
            //employee emp = new employee();
            //emp.displaycompany();
            //emp.employeedetails();
            //emp.displayemployeedetails();
            //emp.CalculateBonus(101, "sita", 50000, 8900);
            //Console.WriteLine("-----------------------------");
            //employee emp1 = new employee();
            //emp1.displaycompany();
            //emp1.employeedetails();
            //emp1.displayemployeedetails();
            //emp1.CalculateBonus(102, "ram", 60000, 8900);
            //Console.WriteLine("-----------------------------");
            //employee emp2 = new employee();
            //emp2.displaycompany();
            //emp2.employeedetails();
            //emp2.displayemployeedetails();
            //emp2.CalculateBonus(103, "hanuman", 70000, 8900);
            //Console.ReadLine();
            student obj = new student();
            obj.studentdetails();
                Console.ReadLine();
        }   
    }
}
