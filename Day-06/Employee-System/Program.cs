using Employee_System;

Employee[] emps = new Employee[3];

for (int i = 0; i < emps.Length; i++)
{
    Console.WriteLine($"\n Enter data for employee {i + 1}");

    int id;
    bool validId;

    do
    {
        Console.Write("Enter Id: ");
        validId = int.TryParse(Console.ReadLine(), out id);

        if (!validId)
        {
            Console.WriteLine("Invalid id");
            continue;
        }

        bool duplicate = false;

        for (int j = 0; j < i; j++)
        {
            if (emps[j].Id == id)
            {
                duplicate = true;
                break;
            }
        }

        if (duplicate)
        {
            Console.WriteLine("This id already exists Enter another id");
            validId = false;
        }

    } while (!validId);


    string name;

    do
    {
        Console.Write("Enter Name: ");
        name = Console.ReadLine();

        if (name.Length < 3)
            Console.WriteLine("Name must be at least 3 characters");

    } while (name.Length < 3);


    decimal salary;
    bool validSalary;

    do
    {
        Console.Write("Enter Salary: ");
        validSalary = decimal.TryParse(Console.ReadLine(), out salary);

        if (!validSalary || salary < 0)
            Console.WriteLine("Invalid Salary");

    } while (!validSalary || salary < 0);


    DateTime hireDate;
    bool validDate;

    do
    {
        Console.Write("Enter Hire Date (yyyy-mm-dd): ");
        validDate = DateTime.TryParse(Console.ReadLine(), out hireDate);

        if (!validDate)
            Console.WriteLine("Invalid Date");

    } while (!validDate);


    Gender gender;
    bool validGender;

    do
    {
        Console.Write("Gender ( M /F ): ");
        string input = Console.ReadLine();

        validGender = Enum.TryParse(input, true, out gender);

        if (!validGender)
            Console.WriteLine("Invalid Gender");

    } while (!validGender);


    SecurityPrivilege privilege = 0;

    Console.WriteLine("Choose Privileges :");
    Console.WriteLine("1 - Guest");
    Console.WriteLine("2 - Developer");
    Console.WriteLine("3 - Secretary");
    Console.WriteLine("4 - DBA");
    Console.WriteLine("enter numbers separated by comma");

    string[] choices = Console.ReadLine().Split(',');

    foreach (var choice in choices)
    {
        switch (choice.Trim())
        {
            case "1":
                privilege |= SecurityPrivilege.Guest;
                break;

            case "2":
                privilege |= SecurityPrivilege.Developer;
                break;

            case "3":
                privilege |= SecurityPrivilege.Secretary;
                break;

            case "4":
                privilege |= SecurityPrivilege.DBA;
                break;

            default:
                Console.WriteLine($"invalid privilege: {choice}");
                break;
        }
    }

    emps[i] = new Employee(id, name, salary, new HireDate(hireDate.Day, hireDate.Month, hireDate.Year), gender, privilege);
}


Console.WriteLine("\nEmployees Data:");

foreach (var emp in emps)
{
    Console.WriteLine(emp);
}


//Employee[] empsToSort =
//{
//    new Employee(1,"Ziad",1000,new HireDate(3,3,2003),Gender.M,SecurityPrivilege.Developer),

//    new Employee(2,"Ali",2000,new HireDate(5,6,2001),Gender.M,SecurityPrivilege.Guest),

//    new Employee(3,"Nour",1500,new HireDate(7,8,2002),Gender.F,SecurityPrivilege.DBA)
//};

//Array.Sort(empsToSort);

//foreach (var emp in empsToSort)
//{
//    Console.WriteLine(emp.Print());
//}