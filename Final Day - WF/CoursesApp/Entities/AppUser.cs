namespace CoursesApp.Entities;

public class AppUser
{
    public int Id { get; set; }
    public string LoginName { get; set; } = "";
    public string LoginPassword { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string EmailAddress { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string LearningTrack { get; set; } = "";
    public string ProfileImagePath { get; set; } = "";
}