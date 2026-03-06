namespace Employee_System;

public class Employee : IComparable
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public HireDate HireDate { get; set; }
    public Gender Gender { get; set; }
    public SecurityPrivilege Privilege { get; set; }

    public Employee(int id, string name, decimal salary, HireDate hireDate,
        Gender gender, SecurityPrivilege privilege)
    {
        Id = id;
        Name = name;
        Salary = salary;
        HireDate = hireDate;
        Gender = gender;
        Privilege = privilege;
    }

    public string Print()
    {
        return $"Id: {Id}\n" +
               $"Name: {Name}\n" +
               $"Salary: {Salary:C}\n" +
               $"Hire Date: {HireDate}\n" +
               $"Gender: {Gender}\n" +
               $"Privilege: {Privilege}";
    }


    public int CompareTo(object? obj)
    {

        Employee passed = (Employee)obj;
        return Salary.CompareTo(passed.Salary);
    }
}