using CoursesApp.Business;

namespace CoursesApp.UI;

public class SignInForm : Form
{
    private Panel credentialsPanel = null!;
    private GroupBox grpStaticLoginData = null!;
    private Label lblUsernameCaption = null!;
    private Label lblPasswordCaption = null!;
    private Label lblStaticDataName = null!;
    private Label lblStaticDataUserName = null!;
    private Label lblStaticDataPassword = null!;
    private TextBox txtUsernameInput = null!;
    private TextBox txtPasswordInput = null!;
    private Button btnSignIn = null!;

    public SignInForm()
    {
        InitializeLayout();
    }

    private void InitializeLayout()
    {
        var staticLoginData = TrainingManager.GetStaticLoginData();

        this.Text = "Login";
        this.Size = new Size(520, 500);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.BackColor = Color.White;

        credentialsPanel = new Panel
        {
            Location = new Point(60, 50),
            Size = new Size(340, 200),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };
        credentialsPanel.Paint += (s, e) =>
        {
            e.Graphics.DrawRectangle(new Pen(Color.Red, 2), 0, 0,
                credentialsPanel.Width - 1, credentialsPanel.Height - 1);
        };

        lblUsernameCaption = new Label
        {
            Text = "UserName",
            Location = new Point(20, 35),
            AutoSize = true,
            Font = new Font("Segoe UI", 10)
        };

        txtUsernameInput = new TextBox
        {
            Location = new Point(120, 28),
            Size = new Size(195, 30),
            Font = new Font("Segoe UI", 10)
        };

        lblPasswordCaption = new Label
        {
            Text = "UserPass",
            Location = new Point(20, 110),
            AutoSize = true,
            Font = new Font("Segoe UI", 10)
        };

        txtPasswordInput = new TextBox
        {
            Location = new Point(120, 103),
            Size = new Size(195, 30),
            Font = new Font("Segoe UI", 10),
            PasswordChar = '*'
        };

        credentialsPanel.Controls.AddRange(new Control[]
        {
            lblUsernameCaption, txtUsernameInput, lblPasswordCaption, txtPasswordInput
        });

        grpStaticLoginData = new GroupBox
        {
            Text = "Static Data To Login",
            Location = new Point(60, 265),
            Size = new Size(340, 120),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        lblStaticDataName = new Label
        {
            Text = $"Name: {staticLoginData.DisplayName}",
            Location = new Point(18, 28),
            AutoSize = true,
            Font = new Font("Segoe UI", 9)
        };

        lblStaticDataUserName = new Label
        {
            Text = $"Username: {staticLoginData.LoginName}",
            Location = new Point(18, 55),
            AutoSize = true,
            Font = new Font("Segoe UI", 9)
        };

        lblStaticDataPassword = new Label
        {
            Text = $"Password: {staticLoginData.LoginPassword}",
            Location = new Point(18, 82),
            AutoSize = true,
            Font = new Font("Segoe UI", 9)
        };

        grpStaticLoginData.Controls.AddRange(new Control[]
        {
            lblStaticDataName, lblStaticDataUserName, lblStaticDataPassword
        });

        btnSignIn = new Button
        {
            Text = "Login",
            Location = new Point(160, 400),
            Size = new Size(140, 40),
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSignIn.FlatAppearance.BorderSize = 0;
        btnSignIn.Click += HandleSignInClick;

        this.Controls.AddRange(new Control[]
        {
            credentialsPanel, grpStaticLoginData, btnSignIn
        });
    }

    private void HandleSignInClick(object? sender, EventArgs e)
    {
        string userNameInput = txtUsernameInput.Text.Trim();
        string passwordInput = txtPasswordInput.Text;

        var matchedUser = TrainingManager.ValidateCredentials(userNameInput, passwordInput);

        if (matchedUser != null)
        {
            TrainingManager.SetActiveUser(matchedUser);
            this.Hide();
            var learningHubForm = new LearningHubForm();
            learningHubForm.FormClosed += (s, args) => this.Close();
            learningHubForm.Show();
        }
        else
        {
            MessageBox.Show("Invalid username or password. Please try again.",
                "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPasswordInput.Clear();
            txtPasswordInput.Focus();
        }
    }
}
