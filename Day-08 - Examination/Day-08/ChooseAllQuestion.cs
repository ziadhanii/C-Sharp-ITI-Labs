namespace Day_08;

public class ChooseAllQuestion : Question
{
    public ChooseAllQuestion(string header, string body, int marks) : base(header, body, marks)
    {
    }

    public override void Display()
    {
        Console.WriteLine($"\n{Header}");

        
        Console.WriteLine($"{Body} ({Marks} marks)");
        Console.WriteLine("(Select all that apply - separate with commas)");

        foreach (var answer in AnswerList)
        {
            Console.WriteLine(answer);
        }
    }

    public override bool CheckAnswer(List<int> userAnswers)
    {
        return userAnswers.Count == CorrectAnswers.Count && 
               userAnswers.All(CorrectAnswers.Contains) &&
               CorrectAnswers.All(userAnswers.Contains);
    }
}