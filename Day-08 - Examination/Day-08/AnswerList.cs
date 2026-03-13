namespace Day_08;

public class AnswerList : List<Answer>
{
    public void AddAnswer(Answer answer)
    {
        this.Add(answer);
    }

    public override string ToString()
    {
        return string.Join("\n", this);
    }
}