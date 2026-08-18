using HRSystem.Data;
using Microsoft.Data.Sqlite;

namespace HRSystem.Forms;

public class LoginForm : Form
{
    private TextBox txtUsername = new();
    private TextBox txtPassword = new();
    private Button btnLogin = new();

    public LoginForm()
    {
        Text = "تسجيل الدخول";
        Width = 450;
        Height = 500;
        StartPosition = FormStartPosition.CenterScreen;

        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;

        BuildUI();
    }

    private void BuildUI()
    {
        var title = new Label
        {
            Text = "نظام الموارد البشرية",
            AutoSize = false,
            Width = 350,
            Height = 50,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            Location = new Point(50, 50)
        };

        var usernameLabel = new Label
        {
            Text = "اسم المستخدم",
            Location = new Point(50, 130),
            Width = 350
        };

        txtUsername.Location = new Point(50, 160);
        txtUsername.Width = 350;
        txtUsername.Height = 35;

        var passwordLabel = new Label
        {
            Text = "كلمة المرور",
            Location = new Point(50, 210),
            Width = 350
        };

        txtPassword.Location = new Point(50, 240);
        txtPassword.Width = 350;
        txtPassword.Height = 35;
        txtPassword.PasswordChar = '●';

        btnLogin.Text = "دخول";
        btnLogin.Location = new Point(50, 310);
        btnLogin.Width = 350;
        btnLogin.Height = 45;

        btnLogin.Click += Login;

        Controls.Add(title);
        Controls.Add(usernameLabel);
        Controls.Add(txtUsername);
        Controls.Add(passwordLabel);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);

        AcceptButton = btnLogin;
    }

    private void Login(object? sender, EventArgs e)
    {
        var username = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(
                "من فضلك أدخل اسم المستخدم وكلمة المرور",
                "تنبيه",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        using var connection = Database.GetConnection();

        connection.Open();

        var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Username, PasswordHash, Role
            FROM Users
            WHERE Username = $username
        """;

        command.Parameters.AddWithValue("$username", username);

        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            MessageBox.Show(
                "اسم المستخدم أو كلمة المرور غير صحيحة",
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return;
        }

        var passwordHash = reader.GetString(2);

        if (!BCrypt.Net.BCrypt.Verify(password, passwordHash))
        {
            MessageBox.Show(
                "اسم المستخدم أو كلمة المرور غير صحيحة",
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return;
        }

        Hide();

        var mainForm = new MainForm();

        mainForm.FormClosed += (_, _) => Close();

        mainForm.Show();
    }
}