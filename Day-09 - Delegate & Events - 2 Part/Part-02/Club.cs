namespace Part_02;

public class Club
{
    public int ClubID { get; set; }
    public string ClubName { get; set; }
    List<Employee> Members = new List<Employee>();

    public void AddMember(Employee E)
    {
        Members.Add(E);
        E.EmployeeLayOff += RemoveMember;
    }

    public void RemoveMember(object sender, EmployeeLayOffEventArgs e)
    {
        if (e.Cause == LayOffCause.VacationStockNegative)
        {
            Employee employee = sender as Employee;
            if (employee != null && Members.Contains(employee))
            {
                Members.Remove(employee);
                Console.WriteLine($"Employee {employee.EmployeeID} removed from Club {ClubName} due to {e.Cause}");
            }
        }
    }
}