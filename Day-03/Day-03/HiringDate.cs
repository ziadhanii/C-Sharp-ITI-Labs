namespace Day_03;

struct HiringDate
{
    int day;
    int month;
    int year;

    public HiringDate()
    {
        day = 3;
        month = 3;
        year = 2003;
    }

    public HiringDate(int _day, int _month, int _year)
    {
        Day = _day;
        Month = _month;
        Year = _year;
    }

    public int Day
    {
        set
        {
            if (value > 0 && value <= 31)
                day = value;
            else
                Console.WriteLine("Invalid Day");
        }
        get { return day; }
    }

    public int Month
    {
        set
        {
            if (value > 0 && value <= 12)
                month = value;
            else
                Console.WriteLine("Invalid Month");
        }
        get { return month; }
    }

    public int Year
    {
        set
        {
            if (value > 0)
                year = value;
            else
                Console.WriteLine("Invalid Year");
        }
        get { return year; }
    }

    public string Print()
    {
        return $"{Day}/{Month}/{Year}";
    }
}