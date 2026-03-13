namespace Day_08;

public abstract class Exam : ICloneable, IComparable<Exam>
{
    public int TimeInMinutes { get; set; }
    public int NumberOfQuestions { get; set; }
    public Subject? Subject { get; set; }
    public QuestionList? Questions { get; set; }
    public Dictionary<Question, List<int>> QuestionAnswerDictionary { get; set; }
    public ExamMode Mode { get; set; }

    public event ExamStartingEventHandler? OnExamStarting;

    public Exam(int timeInMinutes, int numberOfQuestions, Subject subject) : this(timeInMinutes, numberOfQuestions)
    {
        Subject = subject;
    }

    public Exam(int timeInMinutes, int numberOfQuestions)
    {
        TimeInMinutes = timeInMinutes;
        NumberOfQuestions = numberOfQuestions;
        QuestionAnswerDictionary = new Dictionary<Question, List<int>>();
        Mode = ExamMode.Queued;
    }

    public abstract void ShowExam();

    public void StartExam()
    {
        Mode = ExamMode.Starting;
        OnExamStarting?.Invoke($"Exam for {Subject?.Name} is starting now  Duration: {TimeInMinutes} minutes");
    }

    public void FinishExam()
    {
        Mode = ExamMode.Finished;
    }

    public int CalculateScore()
    {
        int totalScore = 0;
        foreach (var qa in QuestionAnswerDictionary)
        {
            if (qa.Key.CheckAnswer(qa.Value))
            {
                totalScore += qa.Key.Marks;
            }
        }
        return totalScore;
    }

    public int GetTotalMarks()
    {
        return Questions?.Sum(q => q.Marks) ?? 0;
    }

    public object Clone()
    {
        return this.MemberwiseClone();
    }

    public int CompareTo(Exam? other)
    {
        if (other == null) return 1;
        return this.TimeInMinutes.CompareTo(other.TimeInMinutes);
    }

    public override string ToString()
    {
        return $"Exam: {Subject?.Name} - {NumberOfQuestions} questions, {TimeInMinutes} minutes";
    }

    public override bool Equals(object? obj)
    { 
        return obj is Exam exam ? Subject?.Equals(exam.Subject) == true && TimeInMinutes == exam.TimeInMinutes: false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Subject, TimeInMinutes, NumberOfQuestions);
    }
}