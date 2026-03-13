namespace Part_02;

class BoardMember : Employee
{
    public override int VacationStock
    {
        get { return 0; }
        set { }
    }

    private DateTime birthDate;
    public new DateTime BirthDate
    {
        get { return birthDate; }
        set { birthDate = value; }
    }

    public void Resign()
    {
        OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.Resignation });
    }
}
