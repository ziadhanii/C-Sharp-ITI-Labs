using CoursesApp.Entities;
using CoursesApp.Repository;

namespace CoursesApp.Business;

public static class TrainingManager
{
    public static AppUser GetStaticLoginData()
    {
        return AppRepository.RegisteredUsers.Last();
    }

    public static AppUser? ValidateCredentials(string userNameInput, string passwordInput)
    {
        return AppRepository.RegisteredUsers.FirstOrDefault(registeredUser =>
            registeredUser.LoginName.Equals(userNameInput, StringComparison.OrdinalIgnoreCase) &&
            registeredUser.LoginPassword == passwordInput);
    }

    public static void SetActiveUser(AppUser? userProfile)
    {
        AppRepository.ActiveUser = userProfile;
    }

    public static AppUser GetActiveUser()
    {
        return AppRepository.ActiveUser ?? throw new InvalidOperationException("No active user is currently signed in.");
    }

    public static IReadOnlyList<TrainingCourse> LoadCourses()
    {
        return AppRepository.TrainingCourses;
    }

    public static TrainingCourse? LoadCourseByIndex(int selectedCourseIndex)
    {
        return selectedCourseIndex >= 0 && selectedCourseIndex < AppRepository.TrainingCourses.Count
            ? AppRepository.TrainingCourses[selectedCourseIndex]
            : null;
    }

    public static void CreateCourse(TrainingCourse trainingCourse)
    {
        trainingCourse.Id = AppRepository.GetNextTrainingCourseId();
        AppRepository.TrainingCourses.Add(trainingCourse);
    }

    public static void UpdateCourse(int selectedCourseIndex, TrainingCourse updatedCourseDetails)
    {
        var storedCourse = LoadCourseByIndex(selectedCourseIndex)
            ?? throw new InvalidOperationException("The selected course could not be found.");

        storedCourse.CourseTitle = updatedCourseDetails.CourseTitle;
        storedCourse.Overview = updatedCourseDetails.Overview;
        storedCourse.MentorName = updatedCourseDetails.MentorName;
        storedCourse.DurationInHours = updatedCourseDetails.DurationInHours;
        storedCourse.TopicArea = updatedCourseDetails.TopicArea;
    }

    public static void DeleteCourse(int selectedCourseIndex)
    {
        if (selectedCourseIndex < 0 || selectedCourseIndex >= AppRepository.TrainingCourses.Count)
        {
            throw new InvalidOperationException("The selected course could not be found.");
        }

        AppRepository.TrainingCourses.RemoveAt(selectedCourseIndex);
    }

    public static void UpdateProfile(string displayNameInput, string emailAddressInput, string phoneNumberInput, string learningTrackInput)
    {
        var activeUser = GetActiveUser();
        activeUser.DisplayName = displayNameInput;
        activeUser.EmailAddress = emailAddressInput;
        activeUser.PhoneNumber = phoneNumberInput;
        activeUser.LearningTrack = learningTrackInput;
    }

    public static void UpdateProfileImage(string profileImagePath)
    {
        GetActiveUser().ProfileImagePath = profileImagePath;
    }
}