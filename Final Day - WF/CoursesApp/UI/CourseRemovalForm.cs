using CoursesApp.Business;

namespace CoursesApp.UI;

public class CourseRemovalForm : Form
{
    private ComboBox cmbCourseSelector;
    private Label lblCourseTitleValue;
    private Label lblInstructorValue;
    private Label lblCategoryValue;

    public CourseRemovalForm()
    {
        this.Text = "Delete Course";
        this.Size = new Size(400, 280);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        var lblCourseSelector = new Label { Text = "Select Course:", Location = new Point(20, 20), AutoSize = true };
        cmbCourseSelector = new ComboBox
        {
            Location = new Point(140, 17),
            Size = new Size(220, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        LoadCourseSelections();
        cmbCourseSelector.SelectedIndexChanged += HandleCourseSelectionChanged;

        lblCourseTitleValue = new Label { Location = new Point(20, 65), AutoSize = true, ForeColor = Color.DimGray };
        lblInstructorValue = new Label { Location = new Point(20, 95), AutoSize = true, ForeColor = Color.DimGray };
        lblCategoryValue = new Label { Location = new Point(20, 125), AutoSize = true, ForeColor = Color.DimGray };

        var btnDeleteCourse = new Button
        {
            Text = "Delete",
            Location = new Point(80, 175),
            Size = new Size(100, 35),
            BackColor = Color.Crimson,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnDeleteCourse.FlatAppearance.BorderSize = 0;
        btnDeleteCourse.Click += HandleDeleteCourseClick;

        var btnCancelAction = new Button
        {
            Text = "Cancel",
            Location = new Point(200, 175),
            Size = new Size(100, 35),
            BackColor = Color.Gray,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCancelAction.FlatAppearance.BorderSize = 0;
        btnCancelAction.Click += (s, e) => this.Close();

        this.Controls.AddRange(new Control[]
        {
            lblCourseSelector, cmbCourseSelector, lblCourseTitleValue, lblInstructorValue, lblCategoryValue, btnDeleteCourse, btnCancelAction
        });
    }

    private void LoadCourseSelections()
    {
        cmbCourseSelector.Items.Clear();
        foreach (var trainingCourse in TrainingManager.LoadCourses())
        {
            cmbCourseSelector.Items.Add($"{trainingCourse.Id} - {trainingCourse.CourseTitle}");
        }
    }

    private void HandleCourseSelectionChanged(object? sender, EventArgs e)
    {
        var selectedCourse = TrainingManager.LoadCourseByIndex(cmbCourseSelector.SelectedIndex);
        if (selectedCourse == null)
        {
            return;
        }

        lblCourseTitleValue.Text = $"Title: {selectedCourse.CourseTitle}";
        lblInstructorValue.Text = $"Instructor: {selectedCourse.MentorName}";
        lblCategoryValue.Text = $"Category: {selectedCourse.TopicArea}";
    }

    private void HandleDeleteCourseClick(object? sender, EventArgs e)
    {
        if (cmbCourseSelector.SelectedIndex < 0)
        {
            MessageBox.Show("Select a course first.");
            return;
        }

        var result = MessageBox.Show("Are you sure you want to delete this course?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            TrainingManager.DeleteCourse(cmbCourseSelector.SelectedIndex);
            MessageBox.Show("Course deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
