namespace Day_08;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Subject(int subjectId, string subjectName)
    {
        Id = subjectId;
        Name = subjectName;
    }

    public override string ToString()
    {
        return Name;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Subject subject)
            return Id == subject.Id;
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}