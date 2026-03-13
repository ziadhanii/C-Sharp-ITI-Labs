namespace Day_08;

public abstract class Question : ICloneable, IComparable<Question>
{
    public string Header { get; set; }
    public string Body { get; set; }
    public int Marks { get; set; }
    public AnswerList AnswerList { get; set; }
    public List<int> CorrectAnswers { get; set; }

    public Question(string header, string body, int marks)
    {
        Header = header;
        Body = body;
        Marks = marks;
        AnswerList = new AnswerList();
        CorrectAnswers = new List<int>();
    }

    public abstract void Display();
    public abstract bool CheckAnswer(List<int> userAnswers);

    public object Clone()
    {
        return this.MemberwiseClone();
    }

    public int CompareTo(Question? other)
    {
        if (other == null) return 1;
        return this.Marks.CompareTo(other.Marks);
    }

    public override string ToString()
    {
        return $"{Header} {Body} - {Marks} marks";
    }

    public override bool Equals(object? obj)
    {
        if (obj is Question question)
            return Header == question.Header && Body == question.Body && Marks == question.Marks;
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Header, Body, Marks);
    }
}