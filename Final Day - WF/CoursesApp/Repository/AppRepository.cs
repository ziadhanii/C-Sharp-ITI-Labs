using CoursesApp.Entities;

namespace CoursesApp.Repository;

public static class AppRepository
{
    public static AppUser? ActiveUser { get; set; }

    public static List<AppUser> RegisteredUsers { get; } = new()
    {
        new AppUser
        {
            Id = 1,
            LoginName = "admin",
            LoginPassword = "admin123",
            DisplayName = "System Admin",
            EmailAddress = "admin@training.com",
            PhoneNumber = "01012345678",
            LearningTrack = "Software Engineering"
        },
        new AppUser
        {
            Id = 2,
            LoginName = "ziad",
            LoginPassword = "ziad1234",
            DisplayName = "Ziad Hany",
            EmailAddress = "ziadhani64@gmail.com",
            PhoneNumber = "01554530991",
            LearningTrack = "Backend Development"
        }
    };

    public static List<TrainingCourse> TrainingCourses { get; } = new()
    {
        new TrainingCourse
        {
            Id = 1,
            CourseTitle = "OOP",
            Overview = "Understand OOP principles using C# such as encapsulation, inheritance, and polymorphism",
            MentorName = "Dr. Nasr",
            DurationInHours = 25,
            TopicArea = "Programming"
        },
        new TrainingCourse
        {
            Id = 2,
            CourseTitle = "API .NET",
            Overview = "Learn how to build RESTful APIs using ASP.NET Core and best practices",
            MentorName = "Eng. Mohammed Elshaify",
            DurationInHours = 35,
            TopicArea = "Backend"
        },
        new TrainingCourse
        {
            Id = 3,
            CourseTitle = "Database Design and SQL",
            Overview = "Learn relational database concepts, normalization, and advanced SQL queries",
            MentorName = "Eng. Rami",
            DurationInHours = 20,
            TopicArea = "Database"
        }
    };

    private static int _nextTrainingCourseId = 4;

    public static int GetNextTrainingCourseId() => _nextTrainingCourseId++;
}