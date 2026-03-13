namespace Day_08;

public class PracticeExam : Exam
{
    public PracticeExam(int timeInMinutes, int numberOfQuestions, Subject subject) 
        : base(timeInMinutes, numberOfQuestions, subject)
    {
    }

    public PracticeExam(int timeInMinutes, int numberOfQuestions) 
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
            Console.Write("Your answer(s): ");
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

        int questionNumber = 1;
        
        foreach (var qa in QuestionAnswerDictionary)
        {
            Console.WriteLine($"Question {questionNumber}: {qa.Key.Body}");
            Console.WriteLine($"answer: {string.Join(", ", qa.Value)}");
            Console.WriteLine($"Correct answer : {string.Join(", ", qa.Key.CorrectAnswers)}");
            bool isCorrect = qa.Key.CheckAnswer(qa.Value);
            Console.WriteLine($"Status: {(isCorrect ? "CORRECT" : "INCORRECT")}");
            Console.WriteLine($"Points: {(isCorrect ? qa.Key.Marks : 0)}/{qa.Key.Marks}\n");
            questionNumber++;
        }

        int score = CalculateScore();
        int total = GetTotalMarks();
        double percentage = (double)score / total * 100;
            
        Console.WriteLine($"Final Score: {score}/{total} ({percentage:F2}%)");
    }
}