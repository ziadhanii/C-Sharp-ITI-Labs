using CoursesApp.Business;
using CoursesApp.Entities;

namespace CoursesApp.UI;

public class CourseCreationForm : Form
{
    private TextBox txtCourseTitleInput;
    private TextBox txtCourseDescriptionInput;
    private TextBox txtInstructorNameInput;
    private TextBox txtDurationHoursInput;
    private TextBox txtCategoryInput;

    public CourseCreationForm()
    {
        this.Text = "Add New Course";
        this.Size = new Size(420, 380);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        int currentTop = 20;
        txtCourseTitleInput = CreateInputField("Title:", ref currentTop);
        txtCourseDescriptionInput = CreateInputField("Description:", ref currentTop);
        txtInstructorNameInput = CreateInputField("Instructor:", ref currentTop);
        txtDurationHoursInput = CreateInputField("Duration (hrs):", ref currentTop);
        txtCategoryInput = CreateInputField("Category:", ref currentTop);

        var btnCreateCourse = new Button
        {
            Text = "Save",
            Location = new Point(100, currentTop + 10),
            Size = new Size(100, 35),
            BackColor = Color.MediumSeaGreen,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCreateCourse.FlatAppearance.BorderSize = 0;
        btnCreateCourse.Click += HandleCreateCourseClick;

        var btnCancelAction = new Button
        {
            Text = "Cancel",
            Location = new Point(215, currentTop + 10),
            Size = new Size(100, 35),
            BackColor = Color.Gray,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCancelAction.FlatAppearance.BorderSize = 0;
        btnCancelAction.Click += (s, e) => this.Close();

        this.Controls.AddRange(new Control[] { btnCreateCourse, btnCancelAction });
    }

    private TextBox CreateInputField(string labelText, ref int currentTop)
    {
        var fieldLabel = new Label { Text = labelText, Location = new Point(20, currentTop + 3), AutoSize = true };
        var inputBox = new TextBox { Location = new Point(160, currentTop), Size = new Size(210, 25) };
        this.Controls.AddRange(new Control[] { fieldLabel, inputBox });
        currentTop += 45;
        return inputBox;
    }

    private void HandleCreateCourseClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCourseTitleInput.Text))
        {
            MessageBox.Show("Title is required.");
            return;
        }

        TrainingManager.CreateCourse(BuildCourseFromInputs());

        MessageBox.Show("Course added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Close();
    }

    private TrainingCourse BuildCourseFromInputs()
    {
        return new TrainingCourse
        {
            CourseTitle = txtCourseTitleInput.Text.Trim(),
            Overview = txtCourseDescriptionInput.Text.Trim(),
            MentorName = txtInstructorNameInput.Text.Trim(),
            DurationInHours = int.TryParse(txtDurationHoursInput.Text, out int durationValue) ? durationValue : 0,
            TopicArea = txtCategoryInput.Text.Trim()
        };
    }
}
