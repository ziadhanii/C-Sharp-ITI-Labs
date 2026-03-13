using CoursesApp.Business;

namespace CoursesApp.UI;

public class AccountProfileForm : Form
{
    public AccountProfileForm()
    {
        var activeUser = TrainingManager.GetActiveUser();
        this.Text = "Profile";
        this.Size = new Size(380, 500);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.White;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        var picProfilePreview = new PictureBox
        {
            Location = new Point(130, 15),
            Size = new Size(100, 100),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightGray,
            SizeMode = PictureBoxSizeMode.Zoom
        };
        picProfilePreview.Paint += (s, e) =>
        {
            if (picProfilePreview.Image == null)
            {
                var g = e.Graphics;
                g.DrawString("No Image", new Font("Segoe UI", 9), Brushes.Gray,
                    new RectangleF(10, 35, 80, 30));
            }
        };

        if (!string.IsNullOrEmpty(activeUser.ProfileImagePath) && File.Exists(activeUser.ProfileImagePath))
            picProfilePreview.Image = Image.FromFile(activeUser.ProfileImagePath);

        var btnChangePhoto = new Button
        {
            Text = "Change Photo",
            Location = new Point(130, 125),
            Size = new Size(100, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btnChangePhoto.FlatAppearance.BorderSize = 0;
        btnChangePhoto.Click += (s, e) =>
        {
            using var imageDialog = new OpenFileDialog
            {
                Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Select Profile Image"
            };
            if (imageDialog.ShowDialog() == DialogResult.OK)
            {
                TrainingManager.UpdateProfileImage(imageDialog.FileName);
                picProfilePreview.Image = Image.FromFile(imageDialog.FileName);
            }
        };

        int currentTop = 165;
        void AddInfoRow(string captionText, string captionValue)
        {
            this.Controls.Add(new Label { Text = captionText, Location = new Point(20, currentTop), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            this.Controls.Add(new Label { Text = captionValue, Location = new Point(140, currentTop), AutoSize = true, Font = new Font("Segoe UI", 9) });
            currentTop += 35;
        }

        AddInfoRow("Username:", activeUser.LoginName);
        AddInfoRow("Full Name:", activeUser.DisplayName);
        AddInfoRow("Email:", activeUser.EmailAddress);
        AddInfoRow("Phone:", activeUser.PhoneNumber);
        AddInfoRow("Track:", activeUser.LearningTrack);

        var btnCloseProfile = new Button
        {
            Text = "Close",
            Location = new Point(130, currentTop + 10),
            Size = new Size(100, 35),
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCloseProfile.FlatAppearance.BorderSize = 0;
        btnCloseProfile.Click += (s, e) => this.Close();

        this.Controls.AddRange(new Control[] { picProfilePreview, btnChangePhoto, btnCloseProfile });
    }
}
