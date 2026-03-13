using CoursesApp.Business;

namespace CoursesApp.UI;

public class ProfileEditorForm : Form
{
    private TextBox txtDisplayNameInput;
    private TextBox txtEmailAddressInput;
    private TextBox txtPhoneNumberInput;
    private TextBox txtTrackInput;

    public ProfileEditorForm()
    {
        var activeUser = TrainingManager.GetActiveUser();
        this.Text = "Edit Profile";
        this.Size = new Size(400, 320);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        int currentTop = 20;
        txtDisplayNameInput = CreateInputField("Full Name:", activeUser.DisplayName, ref currentTop);
        txtEmailAddressInput = CreateInputField("Email:", activeUser.EmailAddress, ref currentTop);
        txtPhoneNumberInput = CreateInputField("Phone:", activeUser.PhoneNumber, ref currentTop);
        txtTrackInput = CreateInputField("Track:", activeUser.LearningTrack, ref currentTop);

        var btnSaveProfile = new Button
        {
            Text = "Save",
            Location = new Point(90, currentTop + 10),
            Size = new Size(100, 35),
            BackColor = Color.MediumSeaGreen,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSaveProfile.FlatAppearance.BorderSize = 0;
        btnSaveProfile.Click += (s, e) =>
        {
            TrainingManager.UpdateProfile(
                txtDisplayNameInput.Text.Trim(),
                txtEmailAddressInput.Text.Trim(),
                txtPhoneNumberInput.Text.Trim(),
                txtTrackInput.Text.Trim());

            MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        };

        var btnCancelAction = new Button
        {
            Text = "Cancel",
            Location = new Point(205, currentTop + 10),
            Size = new Size(100, 35),
            BackColor = Color.Gray,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCancelAction.FlatAppearance.BorderSize = 0;
        btnCancelAction.Click += (s, e) => this.Close();

        this.Controls.AddRange(new Control[] { btnSaveProfile, btnCancelAction });
    }

    private TextBox CreateInputField(string labelText, string initialValue, ref int currentTop)
    {
        var fieldLabel = new Label { Text = labelText, Location = new Point(20, currentTop + 3), AutoSize = true };
        var inputBox = new TextBox { Location = new Point(140, currentTop), Size = new Size(220, 25), Text = initialValue };
        this.Controls.AddRange(new Control[] { fieldLabel, inputBox });
        currentTop += 50;
        return inputBox;
    }
}