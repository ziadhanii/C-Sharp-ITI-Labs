using CoursesApp.Business;

namespace CoursesApp.UI;

public class LearningHubForm : Form
{
    private Label lblWelcomeBanner = null!;
    private Label lblAppTitle = null!;
    private Label lblTrackBanner = null!;
    private Button btnLogoutSession = null!;

    private GroupBox grpCourseActions = null!;
    private Button btnOpenCourseCreation = null!;
    private Button btnOpenCourseCatalog = null!;
    private Button btnOpenCourseEditor = null!;
    private Button btnOpenCourseRemoval = null!;

    private GroupBox grpAccountActions = null!;
    private Button btnOpenProfile = null!;
    private Button btnOpenProfileEditor = null!;

    public LearningHubForm()
    {
        InitializeLayout();
    }

    private void InitializeLayout()
    {
        this.Text = "Courses Application";
        this.Size = new Size(860, 560);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        var activeUser = TrainingManager.GetActiveUser();

        lblWelcomeBanner = new Label
        {
            Text = $"Welcome : {activeUser.LoginName}",
            Location = new Point(10, 12),
            AutoSize = false,
            Size = new Size(180, 28),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.MediumSeaGreen,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        lblAppTitle = new Label
        {
            Text = "Courses Application",
            Location = new Point(300, 12),
            AutoSize = false,
            Size = new Size(200, 28),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        lblTrackBanner = new Label
        {
            Text = $"Track : {activeUser.LearningTrack}",
            Location = new Point(640, 12),
            AutoSize = false,
            Size = new Size(180, 28),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.MediumSeaGreen,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        btnLogoutSession = new Button
        {
            Text = "Logout",
            Location = new Point(690, 48),
            Size = new Size(100, 28),
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9),
            Cursor = Cursors.Hand
        };
        btnLogoutSession.FlatAppearance.BorderSize = 0;
        btnLogoutSession.Click += HandleLogoutClick;

        grpCourseActions = new GroupBox
        {
            Text = "Courses",
            Location = new Point(100, 100),
            Size = new Size(330, 310),
            Font = new Font("Segoe UI", 9)
        };

        btnOpenCourseCreation = CreateNavigationButton("Add New Course", new Point(80, 30));
        btnOpenCourseCatalog = CreateNavigationButton("Display App Courses", new Point(80, 90));
        btnOpenCourseEditor = CreateNavigationButton("Update Course", new Point(80, 150));
        btnOpenCourseRemoval = CreateNavigationButton("Delete Course", new Point(80, 210));

        btnOpenCourseCreation.Click += (s, e) => new CourseCreationForm().ShowDialog();
        btnOpenCourseCatalog.Click += (s, e) => new CourseCatalogForm().ShowDialog();
        btnOpenCourseEditor.Click += (s, e) => new CourseEditorForm().ShowDialog();
        btnOpenCourseRemoval.Click += (s, e) => new CourseRemovalForm().ShowDialog();

        grpCourseActions.Controls.AddRange(new Control[]
        {
            btnOpenCourseCreation, btnOpenCourseCatalog, btnOpenCourseEditor, btnOpenCourseRemoval
        });

        grpAccountActions = new GroupBox
        {
            Text = "Personal Information",
            Location = new Point(490, 100),
            Size = new Size(320, 260),
            Font = new Font("Segoe UI", 9)
        };

        btnOpenProfile = CreateNavigationButton("Profile", new Point(60, 40));
        btnOpenProfile.Size = new Size(180, 45);
        btnOpenProfileEditor = CreateNavigationButton("Edit", new Point(60, 100));
        btnOpenProfileEditor.Size = new Size(180, 45);

        btnOpenProfile.Click += (s, e) => new AccountProfileForm().ShowDialog();
        btnOpenProfileEditor.Click += (s, e) => new ProfileEditorForm().ShowDialog();

        grpAccountActions.Controls.AddRange(new Control[] { btnOpenProfile, btnOpenProfileEditor });

        this.Controls.AddRange(new Control[]
        {
            lblWelcomeBanner, lblAppTitle, lblTrackBanner, btnLogoutSession,
            grpCourseActions, grpAccountActions
        });
    }

    private Button CreateNavigationButton(string buttonText, Point buttonLocation)
    {
        var navigationButton = new Button
        {
            Text = buttonText,
            Location = buttonLocation,
            Size = new Size(180, 45),
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        navigationButton.FlatAppearance.BorderSize = 0;
        return navigationButton;
    }

    private void HandleLogoutClick(object? sender, EventArgs e)
    {
        TrainingManager.SetActiveUser(null);
        this.Close();
    }
}
