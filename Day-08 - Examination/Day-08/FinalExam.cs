namespace Day_08;

public class FinalExam : Exam
{
    public FinalExam(int timeInMinutes, int numberOfQuestions, Subject subject)
        : base(timeInMinutes, numberOfQuestions, subject)
    {
    }

    public FinalExam(int timeInMinutes, int numberOfQuestions)
        : base(timeInMinutes, numberOfQuestions)
    {
    }

    public override void ShowExam()
    {
        Console.WriteLine($"Subject: {Subject?.Name}");
        Console.WriteLine($"Time: {TimeInMinutes} minutes");
        Console.WriteLine($"Total Questions: {NumberOfQuestions}");
        Console.WriteLine($"Total Marks: {GetTotalMarks()}");

        foreach (var question in Questions!)
        {
            question.Display();

            Console.Write("answer: ");

            string input = Console.ReadLine() ?? "";

            List<int> userAnswers = new List<int>();

            if (!string.IsNullOrWhiteSpace(input))
            {
                var parts = input.Split(',');
                foreach (var part in parts)
                {
                    if (int.TryParse(part.Trim(), out int answer))
                    {
                        userAnswers.Add(answer);
                    }
                }
            }

            QuestionAnswerDictionary[question] = userAnswers;
        }

        FinishExam();
    }
}