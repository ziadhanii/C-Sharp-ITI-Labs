namespace Employee_System;

public class HireDate
{
    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    public HireDate(int day, int month, int year)
    {
        Day = day;
        Month = month;
        Year = year;
    }

    public string Print()
    {
        return $"{Day}/{Month}/{Year}";
    }
}