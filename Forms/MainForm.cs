namespace HRSystem.Forms;

public class MainForm : Form
{
    // =========================================================
    // Main Controls
    // =========================================================

    private readonly Panel sidebar = new();
    private readonly Panel contentPanel = new();

    // =========================================================
    // Constructor
    // =========================================================

    public MainForm()
    {
        Text = "نظام الموارد البشرية";

        WindowState = FormWindowState.Maximized;

        MinimumSize = new Size(1200, 700);

        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;

        StartPosition = FormStartPosition.CenterScreen;

        BackColor = Color.FromArgb(245, 247, 250);

        BuildUI();

        ShowDashboard();
    }

    // =========================================================
    // Build Main UI
    // =========================================================

    private void BuildUI()
    {
        SuspendLayout();

        // -----------------------------------------------------
        // Sidebar
        // -----------------------------------------------------

        sidebar.Dock = DockStyle.Right;
        sidebar.Width = 230;
        sidebar.BackColor = Color.FromArgb(28, 39, 58);

        // -----------------------------------------------------
        // Content
        // -----------------------------------------------------

        contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = Color.FromArgb(245, 247, 250);

        Controls.Add(contentPanel);
        Controls.Add(sidebar);

        BuildSidebar();

        ResumeLayout();
    }

    // =========================================================
    // Sidebar
    // =========================================================

    private void BuildSidebar()
    {
        // -----------------------------------------------------
        // Logo / Title
        // -----------------------------------------------------

        var title = new Label
        {
            Text = "HR SYSTEM",

            Dock = DockStyle.Top,

            Height = 80,

            TextAlign = ContentAlignment.MiddleCenter,

            Font = new Font(
                "Segoe UI",
                18,
                FontStyle.Bold),

            ForeColor = Color.White,

            BackColor = Color.FromArgb(28, 39, 58)
        };

        sidebar.Controls.Add(title);

        // -----------------------------------------------------
        // Dashboard
        // -----------------------------------------------------

        AddMenuButton(
            "لوحة التحكم",
            90,
            ShowDashboard);

        // -----------------------------------------------------
        // Employees
        // -----------------------------------------------------

        AddMenuButton(
            "الموظفين",
            145,
            ShowEmployees);

        // -----------------------------------------------------
        // Shifts
        // -----------------------------------------------------

        AddMenuButton(
            "الشيفتات",
            200,
            ShowShifts);

        // -----------------------------------------------------
        // Attendance
        // -----------------------------------------------------

        AddMenuButton(
            "الحضور والانصراف",
            255,
            ShowAttendance);

        // -----------------------------------------------------
        // Salaries
        // -----------------------------------------------------

        AddMenuButton(
            "المرتبات",
            310,
            ShowSalaries);

        // -----------------------------------------------------
        // Vacations
        // -----------------------------------------------------

        AddMenuButton(
            "الإجازات",
            365,
            ShowVacations);

        // -----------------------------------------------------
        // Logout
        // -----------------------------------------------------

        AddMenuButton(
            "تسجيل الخروج",
            440,
            Logout);
    }

    // =========================================================
    // Add Menu Button
    // =========================================================

    private void AddMenuButton(
        string text,
        int top,
        Action action)
    {
        var button = new Button
        {
            Text = text,

            Width = 210,

            Height = 45,

            Location = new Point(10, top),

            Font = new Font(
                "Segoe UI",
                11,
                FontStyle.Regular),

            ForeColor = Color.White,

            BackColor = Color.FromArgb(28, 39, 58),

            FlatStyle = FlatStyle.Flat,

            Cursor = Cursors.Hand,

            TextAlign = ContentAlignment.MiddleCenter,

            UseVisualStyleBackColor = false
        };

        button.FlatAppearance.BorderSize = 0;

        button.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(45, 60, 85);

        button.FlatAppearance.MouseDownBackColor =
            Color.FromArgb(55, 75, 105);

        button.Click += (_, _) =>
        {
            action();
        };

        sidebar.Controls.Add(button);
    }

    // =========================================================
    // Clear Content
    // =========================================================

    private void ClearContent()
    {
        foreach (Control control in contentPanel.Controls)
        {
            control.Dispose();
        }

        contentPanel.Controls.Clear();
    }

    // =========================================================
    // Show Embedded Form
    // =========================================================

    private void ShowForm(Form form)
    {
        ClearContent();

        form.TopLevel = false;

        form.FormBorderStyle =
            FormBorderStyle.None;

        form.Dock =
            DockStyle.Fill;

        form.Margin = Padding.Empty;

        contentPanel.Controls.Add(form);

        form.Show();

        form.BringToFront();
    }

    // =========================================================
    // Dashboard
    // =========================================================

    private void ShowDashboard()
    {
        try
        {
            ShowForm(
                new DashboardForm());
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح لوحة التحكم.",
                ex);
        }
    }

    // =========================================================
    // Employees
    // =========================================================

    private void ShowEmployees()
    {
        try
        {
            ShowForm(
                new EmployeesForm());
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح صفحة الموظفين.",
                ex);
        }
    }

    // =========================================================
    // Shifts
    // =========================================================

    private void ShowShifts()
    {
        try
        {
            ShowForm(
                new ShiftForm());
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح صفحة الشيفتات.",
                ex);
        }
    }

    // =========================================================
    // Attendance
    // =========================================================

    private void ShowAttendance()
    {
        try
        {
            ShowForm(
                new AttendanceForm());
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح صفحة الحضور والانصراف.",
                ex);
        }
    }

    // =========================================================
    // Salaries
    // =========================================================

    private void ShowSalaries()
    {
        ClearContent();

        var panel = CreateComingSoonPanel(
            "المرتبات",
            "صفحة المرتبات سيتم إضافتها لاحقًا.");

        contentPanel.Controls.Add(panel);
    }

    // =========================================================
    // Vacations
    // =========================================================

    private void ShowVacations()
    {
        ClearContent();

        var panel = CreateComingSoonPanel(
            "الإجازات",
            "صفحة الإجازات سيتم إضافتها لاحقًا.");

        contentPanel.Controls.Add(panel);
    }

    // =========================================================
    // Coming Soon Panel
    // =========================================================

    private Panel CreateComingSoonPanel(
        string title,
        string message)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(
                245,
                247,
                250)
        };

        var card = new Panel
        {
            Size = new Size(
                500,
                220),

            BackColor = Color.White,

            BorderStyle =
                BorderStyle.FixedSingle
        };

        card.Location = new Point(
            Math.Max(
                20,
                (panel.ClientSize.Width - card.Width) / 2),

            Math.Max(
                20,
                (panel.ClientSize.Height - card.Height) / 2));

        card.Anchor =
            AnchorStyles.None;

        var titleLabel = new Label
        {
            Text = title,

            Location =
                new Point(20, 35),

            Size =
                new Size(460, 45),

            TextAlign =
                ContentAlignment.MiddleCenter,

            Font =
                new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold),

            ForeColor =
                Color.FromArgb(
                    28,
                    39,
                    58)
        };

        var messageLabel = new Label
        {
            Text = message,

            Location =
                new Point(20, 95),

            Size =
                new Size(460, 40),

            TextAlign =
                ContentAlignment.MiddleCenter,

            Font =
                new Font(
                    "Segoe UI",
                    11),

            ForeColor =
                Color.FromArgb(
                    110,
                    120,
                    135)
        };

        card.Controls.Add(titleLabel);
        card.Controls.Add(messageLabel);

        panel.Controls.Add(card);

        panel.Resize += (_, _) =>
        {
            card.Left =
                Math.Max(
                    20,
                    (panel.ClientSize.Width -
                     card.Width) / 2);

            card.Top =
                Math.Max(
                    20,
                    (panel.ClientSize.Height -
                     card.Height) / 2);
        };

        return panel;
    }

    // =========================================================
    // Error Message
    // =========================================================

    private void ShowError(
        string message,
        Exception ex)
    {
        MessageBox.Show(
            message +
            "\n\n" +
            ex.Message,

            "خطأ",

            MessageBoxButtons.OK,

            MessageBoxIcon.Error);
    }

    // =========================================================
    // Logout
    // =========================================================

    private void Logout()
    {
        var result =
            MessageBox.Show(
                "هل تريد تسجيل الخروج؟",

                "تسجيل الخروج",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        Close();
    }

    // =========================================================
    // Form Closing
    // =========================================================

    protected override void OnFormClosing(
        FormClosingEventArgs e)
    {
        try
        {
            foreach (Control control
                     in contentPanel.Controls)
            {
                control.Dispose();
            }

            contentPanel.Controls.Clear();
        }
        catch
        {
            // تجاهل أي خطأ أثناء إغلاق البرنامج.
        }

        base.OnFormClosing(e);
    }
}