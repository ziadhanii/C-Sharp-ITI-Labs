namespace Day_08;
public class Answer
{
    public int Id { get; set; }
    public string Text { get; set; }

    public Answer(int id, string text)
    {
        Id = id;
        Text = text;
    }

    public override string ToString()
    {
        return $"{Id}. {Text}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is Answer answer)
            return Id == answer.Id && Text == answer.Text;
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Text);
    }
}
