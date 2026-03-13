namespace Part_02;

public class SalesPerson : Employee
{
    public int AchievedTarget { get; set; }

    public override int VacationStock
    {
        get { return 0; }
        set { }
    }

    public bool CheckTarget(int Quota)
    {
        if (AchievedTarget < Quota)
        {
            OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.FailedTarget });
            return false;
        }

        return true;
    }
}