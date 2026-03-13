using CoursesApp.Business;
using CoursesApp.Entities;

namespace CoursesApp.UI;

public class CourseEditorForm : Form
{
    private ComboBox cmbCourseSelector;
    private TextBox txtCourseTitleInput;
    private TextBox txtCourseDescriptionInput;
    private TextBox txtInstructorNameInput;
    private TextBox txtDurationHoursInput;
    private TextBox txtCategoryInput;

    public CourseEditorForm()
    {
        this.Text = "Update Course";
        this.Size = new Size(420, 420);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        var lblCourseSelector = new Label { Text = "Select Course:", Location = new Point(20, 20), AutoSize = true };
        cmbCourseSelector = new ComboBox
        {
            Location = new Point(160, 17),
            Size = new Size(220, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        LoadCourseSelections();
        cmbCourseSelector.SelectedIndexChanged += HandleCourseSelectionChanged;

        this.Controls.AddRange(new Control[] { lblCourseSelector, cmbCourseSelector });

        int currentTop = 65;
        txtCourseTitleInput = CreateInputField("Title:", ref currentTop);
        txtCourseDescriptionInput = CreateInputField("Description:", ref currentTop);
        txtInstructorNameInput = CreateInputField("Instructor:", ref currentTop);
        txtDurationHoursInput = CreateInputField("Duration (hrs):", ref currentTop);
        txtCategoryInput = CreateInputField("Category:", ref currentTop);

        var btnUpdateCourse = new Button
        {
            Text = "Update",
            Location = new Point(100, currentTop + 10),
            Size = new Size(100, 35),
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnUpdateCourse.FlatAppearance.BorderSize = 0;
        btnUpdateCourse.Click += HandleUpdateCourseClick;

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

        this.Controls.AddRange(new Control[] { btnUpdateCourse, btnCancelAction });
    }

    private void LoadCourseSelections()
    {
        cmbCourseSelector.Items.Clear();
        foreach (var trainingCourse in TrainingManager.LoadCourses())
        {
            cmbCourseSelector.Items.Add($"{trainingCourse.Id} - {trainingCourse.CourseTitle}");
        }
    }

    private TextBox CreateInputField(string labelText, ref int currentTop)
    {
        var fieldLabel = new Label { Text = labelText, Location = new Point(20, currentTop + 3), AutoSize = true };
        var inputBox = new TextBox { Location = new Point(160, currentTop), Size = new Size(210, 25) };
        this.Controls.AddRange(new Control[] { fieldLabel, inputBox });
        currentTop += 45;
        return inputBox;
    }

    private void HandleCourseSelectionChanged(object? sender, EventArgs e)
    {
        var selectedCourse = TrainingManager.LoadCourseByIndex(cmbCourseSelector.SelectedIndex);
        if (selectedCourse == null)
        {
            return;
        }

        PopulateCourseFields(selectedCourse);
    }

    private void PopulateCourseFields(TrainingCourse selectedCourse)
    {
        txtCourseTitleInput.Text = selectedCourse.CourseTitle;
        txtCourseDescriptionInput.Text = selectedCourse.Overview;
        txtInstructorNameInput.Text = selectedCourse.MentorName;
        txtDurationHoursInput.Text = selectedCourse.DurationInHours.ToString();
        txtCategoryInput.Text = selectedCourse.TopicArea;
    }

    private void HandleUpdateCourseClick(object? sender, EventArgs e)
    {
        if (cmbCourseSelector.SelectedIndex < 0)
        {
            MessageBox.Show("Select a course first.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtCourseTitleInput.Text))
        {
            MessageBox.Show("Title is required.");
            return;
        }

        TrainingManager.UpdateCourse(cmbCourseSelector.SelectedIndex, BuildUpdatedCourseDetails());

        MessageBox.Show("Course updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Close();
    }

    private TrainingCourse BuildUpdatedCourseDetails()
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
