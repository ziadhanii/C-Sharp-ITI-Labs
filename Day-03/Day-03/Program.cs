namespace Day_03;

class Program
{
    static void Main(string[] args)
    {
        Employee[] employees = new Employee[10];
        int count = 0;
        int choice;

        do
        {
            Console.WriteLine("\n1 - Insert new employee");
            Console.WriteLine("2 - Display inserted employees only");
            Console.WriteLine("3 - Search by id");
            Console.WriteLine("4 - Search by name");
            Console.WriteLine("5 - Count number of inserted employees");
            Console.WriteLine("6 - Update employee by id");
            Console.WriteLine("7 - Delete employee by id");
            Console.WriteLine("8 - Exit");

            Console.Write("Enter choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    count = InsertEmployee(employees, count);
                    break;

                case 2:
                    PrintEmployees(employees, count);
                    break;

                case 3:
                    SearchById(employees, count);
                    break;

                case 4:
                    SearchByName(employees, count);
                    break;

                case 5:
                    Console.WriteLine($"Inserted Employees Count: {count}");
                    break;

                case 6:
                    UpdateEmployee(employees, count);
                    break;

                case 7:
                    count = DeleteEmployee(employees, count);
                    break;
            }

        } while (choice != 8);
    }

    public static Employee[] MergeArrays(Employee[] arr1, Employee[] arr2)
    {
        Employee[] merged = new Employee[arr1.Length + arr2.Length];

        int index = 0;

        for (int i = 0; i < arr1.Length; i++)
            merged[index++] = arr1[i];

        for (int i = 0; i < arr2.Length; i++)
            merged[index++] = arr2[i];

        return merged;
    }

    static void PrintEmployees(Employee[] employees, int count)
    {
        for (int i = 0; i < count; i++)
        {
            employees[i].Print();
        }
    }


    static int InsertEmployee(Employee[] employees, int count)
    {
        if (count >= employees.Length)
        {
            Console.WriteLine("Array is full");
            return count;
        }

        Employee emp = new Employee();

        int id;

        do
        {
            Console.Write("Enter ID: ");
            id = int.Parse(Console.ReadLine());

            if (id <= 0)
                Console.WriteLine("ID must be greater than 0");

            else if (IsIdExists(employees, count, id))
            {
                Console.WriteLine("ID already exists");
                id = -1;
            }

        } while (id <= 0);

        emp.Id = id;

        string name;
        do
        {
            Console.Write("Enter Name: ");
            name = Console.ReadLine();

            if (name.Length < 3)
                Console.WriteLine("Name must be at least 3 characters");
        }
        while (name.Length < 3);

        emp.Name = name;

        char gender;
        do
        {
            Console.Write("Enter Gender (M/F): ");
            gender = char.Parse(Console.ReadLine().ToUpper());

            if (gender != 'M' && gender != 'F')
                Console.WriteLine("Invalid Gender");
        }
        while (gender != 'M' && gender != 'F');

        emp.Gender = gender;

        decimal salary;
        do
        {
            Console.Write("Enter Salary: ");
            salary = decimal.Parse(Console.ReadLine());

            if (salary < 0)
                Console.WriteLine("Salary cannot be negative");
        }
        while (salary < 0);

        emp.Salary = salary;

        string sec;
        do
        {
            Console.Write("Enter Security Level (Guest | Developer | Secretary | DBA): ");
            sec = Console.ReadLine();
        }
        while (sec != "Guest" &&
               sec != "Developer" &&
               sec != "Secretary" &&
               sec != "DBA");

        emp.SecurityLevel = sec;

        int d, m, y;

        do
        {
            Console.Write("Enter Hire Day (1-31): ");
            d = int.Parse(Console.ReadLine());
        } while (d <= 0 || d > 31);

        do
        {
            Console.Write("Enter Hire Month (1-12): ");
            m = int.Parse(Console.ReadLine());
        } while (m <= 0 || m > 12);

        do
        {
            Console.Write("Enter Hire Year");
            y = int.Parse(Console.ReadLine());
        } while (y < 1970 || y > 2026);

        emp.HireDate = new HiringDate(d, m, y);

        employees[count] = emp;

        Console.WriteLine("Employee Added Successfully");

        return count + 1;
    }
    static bool IsIdExists(Employee[] employees, int count, int id)
    {
        for (int i = 0; i < count; i++)
        {
            if (employees[i].Id == id)
                return true;
        }
        return false;
    }

    static void SearchById(Employee[] employees, int count)
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            if (employees[i].Id == id)
            {
                employees[i].Print();
                return;
            }
        }

        Console.WriteLine("employee not found");
    }

    static void SearchByName(Employee[] employees, int count)
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        for (int i = 0; i < count; i++)
        {
            if (employees[i].Name.ToUpper() == name.ToUpper())
            {
                employees[i].Print();
                return;
            }
        }

        Console.WriteLine("Employee not found");
    }

    static void UpdateEmployee(Employee[] employees, int count)
    {
        Console.Write("Enter ID: ");
        int id = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            if (employees[i].Id == id)
            {
                Console.WriteLine("Updating Employee Data...\n");

                string name;
                do
                {
                    Console.Write("Enter New Name (at least 3 chars): ");
                    name = Console.ReadLine();

                    if (name.Length < 3)
                        Console.WriteLine("Name must be at least 3 characters");
                }
                while (name.Length < 3);

                employees[i].Name = name;

                char gender;
                do
                {
                    Console.Write("Enter New Gender (M/F): ");
                    gender = char.Parse(Console.ReadLine().ToUpper());

                    if (gender != 'M' && gender != 'F')
                        Console.WriteLine("Invalid Gender");
                }
                while (gender != 'M' && gender != 'F');

                employees[i].Gender = gender;

                decimal salary;
                do
                {
                    Console.Write("Enter New Salary: ");
                    salary = decimal.Parse(Console.ReadLine());

                    if (salary < 0)
                        Console.WriteLine("Salary cannot be negative");
                }
                while (salary < 0);

                employees[i].Salary = salary;

                string sec;
                do
                {
                    Console.Write("Enter New Security Level (Guest | Developer | Secretary | DBA): ");
                    sec = Console.ReadLine();
                }
                while (sec != "Guest" &&
                       sec != "Developer" &&
                       sec != "Secretary" &&
                       sec != "DBA");

                employees[i].SecurityLevel = sec;

                int d, m, y;

                do
                {
                    Console.Write("Enter New Hire Day (1-31): ");
                    d = int.Parse(Console.ReadLine());
                } while (d <= 0 || d > 31);

                do
                {
                    Console.Write("Enter New Hire Month (1-12): ");
                    m = int.Parse(Console.ReadLine());
                } while (m <= 0 || m > 12);

                do
                {
                    Console.Write("Enter New Hire Year : ");
                    y = int.Parse(Console.ReadLine());
                } while (y < 1970 || y > 2026);

                employees[i].HireDate = new HiringDate(d, m, y);

                Console.WriteLine("\n Employee Updated Successfully");
                return;
            }
        }

        Console.WriteLine("Employee not found");
    }

    static int DeleteEmployee(Employee[] employees, int count)
    {
        Console.Write("Enter ID: ");
        int id = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            if (employees[i].Id == id)
            {
                for (int j = i; j < count - 1; j++)
                {
                    employees[j] = employees[j + 1];
                }

                Console.WriteLine("Deleted Successfully");
                return count - 1;
            }
        }

        Console.WriteLine("Employee not found");
        return count;
    }

}