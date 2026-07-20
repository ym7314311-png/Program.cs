using System;
using System.Linq;
using System.Collections.Generic;
public class Employee
{
    private string name;
    private int age;
    private double salary;
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                name = "Unknown";
            }
            else
            {
                name = value;
            }
        }
    }
    public int Age
    {
        get
        {
            return age;
        }
        set
        {
            if (value >= 18 && value <= 60)
            {
                age = value;
            }
            else
            {
                Console.WriteLine("Error : The age must be between 18 and 60");
            }
        }
    }
    public double Salary
    {
        get
        {
            return salary;
        }
        set
        {
            if (value > 0)
            {
                salary = value;
            }
            else
            {
                Console.WriteLine("Error : The salary must be a positive value");
            }
        }
    }
    public Employee()
    {
        Name = "Unknown";
        Age = 18;
        salary = 0;
    }
    public Employee(string name, int age, double salary)
    {
        Name = name;
        Age = age;
        Salary = salary;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Name : {Name} , Age : {Age} , Salary : {Salary}");
    }
    public void GiveRaise(double amount)
    {
        if (amount > 0)
        {
            Salary += amount;
        }
        else if (amount == 0)
        {

        }
        else
        {
            Console.WriteLine("Error : Raise amount must be a positive value");
        }
    }
}

public class Program

{
    public static void Main()
    {
        Employee emp = new Employee();
        Console.WriteLine("Default Employee : ");
        emp.DisplayInfo();
        Console.WriteLine();
        Console.WriteLine("Enter employee data");
        Console.Write("Enter employee name : ");
        string InputName = Console.ReadLine();
        Console.Write("Enter employee age : ");
        int InputAge = int.Parse(Console.ReadLine());
        Console.Write("Enter employee salary : ");
        double InputSalary = double.Parse(Console.ReadLine());
        Employee emp1 = new Employee(InputName, InputAge, InputSalary);
        Console.WriteLine("View current employee data");
        emp1.DisplayInfo();
        Console.WriteLine();
        Console.Write("Enter the amount of the salary increase : ");
        double RaiseAmount = double.Parse(Console.ReadLine());
        emp1.GiveRaise(RaiseAmount);
        Console.WriteLine("Enter the data after modification");
        emp1.DisplayInfo();
    }
}
