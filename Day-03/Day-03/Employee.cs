
namespace Day_03;

struct Employee
{
    int id;
    string name;
    char gender;
    string securityLevel;
    decimal salary;
    HiringDate hireDate;

    public Employee()
    {
        id = 0;
        name = "";
        gender = 'M';
        securityLevel = "";
        salary = 0;
        hireDate = new HiringDate(1, 1, 2003);
    }

    public Employee(int _id, string _name, char _gender, string _securityLevel, decimal _salary, int _day, int _month, int _year)
    {
        id = _id;
        name = _name;
        gender = _gender;
        securityLevel = _securityLevel;
        hireDate = new HiringDate(_day, _month, _year);
        salary = _salary;

    }

    public int Id
    {
        set
        {
            if (value > 0)
                id = value;
        }
        get
        {
            return id;
        }
    }

    public string Name
    {
        set
        {
            if (value.Length >= 3)
                name = value;
        }
        get
        {
            return name;
        }
    }

    public char Gender
    {
        set
        {
            if (value == 'M' || value == 'F')
                gender = value;
        }
        get
        {
            return gender;
        }
    }

    public string SecurityLevel
    {
        set
        {
            securityLevel = value;
        }
        get
        {
            return securityLevel;
        }
    }

    public decimal Salary
    {
        set
        {
            if (value >= 0 && value <= 100000)
                salary = value;
        }
        get
        {
            return salary;
        }
    }

    public HiringDate HireDate
    {
        set
        {
            hireDate = value;
        }
        get
        {
            return hireDate;
        }
    }




    public void Print()
    {
        Console.WriteLine($"ID : {Id} , Name : {Name} , Gender : {Gender} , Security : {SecurityLevel} , Salary : {Salary} , Hire Date : {hireDate.Print()}");
    }

}