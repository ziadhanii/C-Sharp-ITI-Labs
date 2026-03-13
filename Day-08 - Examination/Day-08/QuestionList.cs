namespace Day_08;

public class QuestionList : List<Question>
{
    private string _logFileName;

    public QuestionList(string logFileName)
    { 
        _logFileName = logFileName;
    }

    public new void Add(Question question)
    {
        base.Add(question);
            
        try
        {
            using (StreamWriter writer = new StreamWriter(_logFileName, true))
            {
                writer.WriteLine($"[{DateTime.Now}] {question.ToString()}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error logging question: {ex.Message}");
        }
    }
}