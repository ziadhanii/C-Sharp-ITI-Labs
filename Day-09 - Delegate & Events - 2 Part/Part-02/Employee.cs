namespace Part_02;

public class Employee
{
    public event EventHandler<EmployeeLayOffEventArgs>? EmployeeLayOff;

    protected virtual void OnEmployeeLayOff(EmployeeLayOffEventArgs e)
    {
        EmployeeLayOff?.Invoke(this, e);
    }

    public int EmployeeID { get; set; }

    private DateTime birthDate;

    public DateTime BirthDate
    {
        get { return birthDate; }
        set
        {
            birthDate = value;
            int age = DateTime.Now.Year - birthDate.Year;
            if (DateTime.Now < birthDate.AddYears(age))
                age--;

            if (age > 60)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.AgeAbove60 });
            }
        }
    }

    private int vacationStock;

    public virtual int VacationStock
    {
        get { return vacationStock; }
        set
        {
            vacationStock = value;
            if (vacationStock < 0)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.VacationStockNegative });
            }
        }
    }

    public bool RequestVacation(DateTime From, DateTime To)
    {
        int daysRequested = (To - From).Days;
        if (VacationStock >= daysRequested)
        {
            VacationStock -= daysRequested;
            return true;
        }

        return false;
    }

    public void EndOfYearOperation()
    {
        VacationStock += 10;
    }
}