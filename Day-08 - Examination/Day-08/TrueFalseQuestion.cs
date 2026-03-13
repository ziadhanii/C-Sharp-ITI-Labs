
namespace Day_08;

public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion(string header, string body, int marks) : base(header, body, marks)
    {
    }

    public override void Display()
    {
        Console.WriteLine($"\n{Header}");
        Console.WriteLine($"{Body} ({Marks} marks)");
        Console.WriteLine("1. True");
        Console.WriteLine("2. False");
    }

    public override bool CheckAnswer(List<int> userAnswers)
    {
        return userAnswers.Count == CorrectAnswers.Count && 
               userAnswers.All(CorrectAnswers.Contains);
    }
}