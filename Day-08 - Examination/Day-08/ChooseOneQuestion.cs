namespace Day_08;

public class ChooseOneQuestion : Question
{
    public ChooseOneQuestion(string header, string body, int marks) : base(header, body, marks)
    {
    }

    public override void Display()
    {
        Console.WriteLine($"\n{Header}");
        Console.WriteLine($"{Body} ({Marks} marks)");

        foreach (var answer in AnswerList)
        {
            Console.WriteLine(answer);
        }
    }

    public override bool CheckAnswer(List<int> userAnswers)
    {
        return userAnswers.Count == 1 && CorrectAnswers.Contains(userAnswers[0]);
    }
}
