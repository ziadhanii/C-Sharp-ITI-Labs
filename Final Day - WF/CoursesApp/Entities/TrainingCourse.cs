namespace CoursesApp.Entities;

public class TrainingCourse
{
    public int Id { get; set; }
    public string CourseTitle { get; set; } = "";
    public string Overview { get; set; } = "";
    public string MentorName { get; set; } = "";
    public int DurationInHours { get; set; }
    public string TopicArea { get; set; } = "";
}