namespace Day_08;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Student(int studentId, string studentName)
    {
        Id = studentId;
        Name = studentName;
    }

    public void OnExamStarted(string message)
    {
        Console.WriteLine($"notification to {Name}: {message}");
    }


    public override string ToString()
    {
        return Name;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Student student)
            return Id == student.Id;
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}