using CoursesApp.Business;

namespace CoursesApp.UI;

public class CourseCatalogForm : Form
{
    private DataGridView coursesGridView;

    public CourseCatalogForm()
    {
        this.Text = "All Courses";
        this.Size = new Size(700, 420);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.White;

        coursesGridView = new DataGridView
        {
            Location = new Point(10, 10),
            Size = new Size(660, 350),
            ReadOnly = true,
            AllowUserToAddRows = false,
            BackgroundColor = Color.White,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            }
        };

        LoadCourses();
        this.Controls.Add(coursesGridView);
    }

    private void LoadCourses()
    {
        coursesGridView.DataSource = null;
        coursesGridView.Columns.Clear();
        coursesGridView.Rows.Clear();

        coursesGridView.ColumnCount = 5;
        coursesGridView.Columns[0].Name = "ID";
        coursesGridView.Columns[1].Name = "Title";
        coursesGridView.Columns[2].Name = "Instructor";
        coursesGridView.Columns[3].Name = "Duration (hrs)";
        coursesGridView.Columns[4].Name = "Category";

        foreach (var trainingCourse in TrainingManager.LoadCourses())
        {
            coursesGridView.Rows.Add(
                trainingCourse.Id,
                trainingCourse.CourseTitle,
                trainingCourse.MentorName,
                trainingCourse.DurationInHours,
                trainingCourse.TopicArea);
        }
    }
}
