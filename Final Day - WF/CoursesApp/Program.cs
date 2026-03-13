using CoursesApp.UI;

namespace CoursesApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new SignInForm());
    }
}
