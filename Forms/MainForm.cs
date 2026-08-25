using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HRSystem.Forms;

public class MainForm : Form
{
    // =========================================================
    // COLORS
    // =========================================================

    private static readonly Color PageBackground =
        Color.FromArgb(245, 247, 250);

    private static readonly Color SidebarBackground =
        Color.FromArgb(17, 24, 39);

    private static readonly Color SidebarHover =
        Color.FromArgb(31, 41, 55);

    private static readonly Color SidebarActive =
        Color.FromArgb(37, 99, 235);

    private static readonly Color SidebarBorder =
        Color.FromArgb(31, 41, 55);

    private static readonly Color White =
        Color.White;

    private static readonly Color TextDark =
        Color.FromArgb(31, 41, 55);

    private static readonly Color TextMuted =
        Color.FromArgb(107, 114, 128);

    private static readonly Color TextLight =
        Color.FromArgb(203, 213, 225);

    private static readonly Color Green =
        Color.FromArgb(34, 197, 94);


    // =========================================================
    // MAIN CONTROLS
    // =========================================================

    private readonly Panel sidebar = new();

    private readonly Panel contentPanel = new();

    private Button? activeButton;

    private Label? pageTitle;

    private Label? pageSubtitle;


    // =========================================================
    // CONSTRUCTOR
    // =========================================================

    public MainForm()
    {
        Text = "نظام الموارد البشرية";

        StartPosition =
            FormStartPosition.CenterScreen;

        WindowState =
            FormWindowState.Maximized;

        MinimumSize =
            new Size(1100, 650);

        BackColor =
            PageBackground;

        // RTL للنصوص والمحتوى
        RightToLeft =
            RightToLeft.Yes;

        RightToLeftLayout =
            true;

        DoubleBuffered = true;

        BuildUI();

        ShowDashboard();
    }


    // =========================================================
    // BUILD MAIN UI
    // =========================================================

    private void BuildUI()
    {
        SuspendLayout();

        // =====================================================
        // CONTENT
        // =====================================================

        contentPanel.Dock =
            DockStyle.Fill;

        contentPanel.BackColor =
            PageBackground;

        contentPanel.Padding =
            new Padding(30);


        // =====================================================
        // SIDEBAR
        // مهم جدًا:
        // الـ Navbar الآن على الشمال
        // =====================================================

        sidebar.Dock =
            DockStyle.Left;

        sidebar.Width =
            270;

        sidebar.BackColor =
            SidebarBackground;

        sidebar.Padding =
            Padding.Empty;


        // =====================================================
        // ADD CONTROLS
        // =====================================================

        // المحتوى أولاً
        Controls.Add(contentPanel);

        // ثم الـ Sidebar
        // Dock Left سيضعه على أقصى الشمال
        Controls.Add(sidebar);


        // =====================================================
        // BUILD
        // =====================================================

        BuildSidebar();

        BuildContentHeader();

        ResumeLayout();
    }


    // =========================================================
    // SIDEBAR
    // =========================================================

    private void BuildSidebar()
    {
        sidebar.Controls.Clear();


        // =====================================================
        // HEADER
        // =====================================================

        var header = new Panel
        {
            Dock = DockStyle.Top,

            Height = 125,

            BackColor =
                SidebarBackground
        };

        sidebar.Controls.Add(header);


        // =====================================================
        // LOGO
        // =====================================================

        var logo = new Panel
        {
            Width = 52,

            Height = 52,

            BackColor =
                Color.FromArgb(
                    37,
                    99,
                    235
                ),

            Location =
                new Point(
                    18,
                    18
                )
        };

        logo.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            using var brush =
                new SolidBrush(
                    Color.FromArgb(
                        37,
                        99,
                        235
                    )
                );

            e.Graphics.FillEllipse(
                brush,
                0,
                0,
                logo.Width - 1,
                logo.Height - 1
            );

            using var font =
                new Font(
                    "Segoe UI",
                    14,
                    FontStyle.Bold
                );

            using var textBrush =
                new SolidBrush(
                    Color.White
                );

            const string text = "HR";

            SizeF size =
                e.Graphics.MeasureString(
                    text,
                    font
                );

            e.Graphics.DrawString(
                text,
                font,
                textBrush,
                (logo.Width - size.Width) / 2,
                (logo.Height - size.Height) / 2
            );
        };

        header.Controls.Add(logo);


        // =====================================================
        // APP NAME
        // =====================================================

        var appName = new Label
        {
            Text =
                "نظام الموارد البشرية",

            Width = 175,

            Height = 28,

            Location =
                new Point(
                    75,
                    20
                ),

            Font =
                new Font(
                    "Segoe UI",
                    11.5f,
                    FontStyle.Bold
                ),

            ForeColor =
                White,

            TextAlign =
                ContentAlignment.MiddleRight
        };

        header.Controls.Add(appName);


        // =====================================================
        // APP SUBTITLE
        // =====================================================

        var appSubtitle = new Label
        {
            Text =
                "إدارة الموظفين والحضور",

            Width = 175,

            Height = 24,

            Location =
                new Point(
                    75,
                    49
                ),

            Font =
                new Font(
                    "Segoe UI",
                    8.5f
                ),

            ForeColor =
                Color.FromArgb(
                    148,
                    163,
                    184
                ),

            TextAlign =
                ContentAlignment.MiddleRight
        };

        header.Controls.Add(appSubtitle);


        // =====================================================
        // SEPARATOR
        // =====================================================

        var separator = new Panel
        {
            Dock = DockStyle.Top,

            Height = 1,

            BackColor =
                SidebarBorder
        };

        sidebar.Controls.Add(separator);


        // =====================================================
        // MENU TITLE
        // =====================================================

        var menuTitle = new Label
        {
            Dock = DockStyle.Top,

            Height = 45,

            Text =
                "القائمة الرئيسية",

            Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold
                ),

            ForeColor =
                Color.FromArgb(
                    100,
                    116,
                    139
                ),

            TextAlign =
                ContentAlignment.MiddleRight,

            Padding =
                new Padding(
                    0,
                    0,
                    20,
                    0
                )
        };

        sidebar.Controls.Add(menuTitle);


        // =====================================================
        // MENU
        // =====================================================

        AddMenuButton(
            "لوحة التحكم",
            "⌂",
            ShowDashboard
        );

        AddMenuButton(
            "الموظفين",
            "♙",
            ShowEmployees
        );

        AddMenuButton(
            "الشيفتات",
            "◷",
            ShowShifts
        );

        AddMenuButton(
            "الحضور والانصراف",
            "✓",
            ShowAttendance
        );

        AddMenuButton(
            "المرتبات",
            "ج",
            ShowSalaries
        );

        AddMenuButton(
            "الإجازات",
            "□",
            ShowVacations
        );


        // =====================================================
        // FLEXIBLE SPACE
        // =====================================================

        var spacer = new Panel
        {
            Dock = DockStyle.Fill,

            BackColor =
                SidebarBackground
        };

        sidebar.Controls.Add(spacer);


        // =====================================================
        // LOGOUT
        // =====================================================

        AddLogoutButton();


        // =====================================================
        // USER PANEL
        // =====================================================

        var userPanel = new Panel
        {
            Dock = DockStyle.Bottom,

            Height = 78,

            BackColor =
                Color.FromArgb(
                    13,
                    19,
                    31
                )
        };

        sidebar.Controls.Add(userPanel);


        // =====================================================
        // USER AVATAR
        // =====================================================

        var avatar = new Label
        {
            Text = "م",

            Width = 42,

            Height = 42,

            Location =
                new Point(
                    18,
                    17
                ),

            BackColor =
                Color.FromArgb(
                    37,
                    99,
                    235
                ),

            ForeColor =
                White,

            Font =
                new Font(
                    "Segoe UI",
                    12,
                    FontStyle.Bold
                ),

            TextAlign =
                ContentAlignment.MiddleCenter
        };

        userPanel.Controls.Add(avatar);


        // =====================================================
        // USER NAME
        // =====================================================

        var userName = new Label
        {
            Text =
                "المستخدم",

            Width = 170,

            Height = 23,

            Location =
                new Point(
                    72,
                    12
                ),

            Font =
                new Font(
                    "Segoe UI",
                    9.5f,
                    FontStyle.Bold
                ),

            ForeColor =
                White,

            TextAlign =
                ContentAlignment.MiddleRight
        };

        userPanel.Controls.Add(userName);


        // =====================================================
        // USER STATUS
        // =====================================================

        var status = new Label
        {
            Text =
                "● متصل الآن",

            Width = 170,

            Height = 22,

            Location =
                new Point(
                    72,
                    36
                ),

            Font =
                new Font(
                    "Segoe UI",
                    8.5f
                ),

            ForeColor =
                Green,

            TextAlign =
                ContentAlignment.MiddleRight
        };

        userPanel.Controls.Add(status);
    }


    // =========================================================
    // MENU BUTTON
    // =========================================================

    private void AddMenuButton(
        string text,
        string icon,
        Action action)
    {
        var button = new Button
        {
            Dock = DockStyle.Top,

            Height = 54,

            Text =
                $"{icon}    {text}",

            Font =
                new Font(
                    "Segoe UI",
                    10.5f,
                    FontStyle.Regular
                ),

            ForeColor =
                TextLight,

            BackColor =
                SidebarBackground,

            FlatStyle =
                FlatStyle.Flat,

            Cursor =
                Cursors.Hand,

            TextAlign =
                ContentAlignment.MiddleRight,

            Padding =
                new Padding(
                    0,
                    0,
                    20,
                    0
                ),

            UseVisualStyleBackColor =
                false,

            TabStop = false
        };


        button.FlatAppearance.BorderSize =
            0;

        button.FlatAppearance.MouseOverBackColor =
            SidebarHover;

        button.FlatAppearance.MouseDownBackColor =
            SidebarHover;


        // =====================================================
        // ACTIVE INDICATOR
        // يظهر في أقصى يمين الزر
        // =====================================================

        button.Paint += (_, e) =>
        {
            if (activeButton != button)
                return;

            using var brush =
                new SolidBrush(
                    Color.FromArgb(
                        96,
                        165,
                        250
                    )
                );

            e.Graphics.FillRectangle(
                brush,
                button.Width - 4,
                0,
                4,
                button.Height
            );
        };


        // =====================================================
        // CLICK
        // =====================================================

        button.Click += (_, _) =>
        {
            SetActiveButton(button);

            action();
        };


        // =====================================================
        // HOVER
        // =====================================================

        button.MouseEnter += (_, _) =>
        {
            if (activeButton != button)
            {
                button.BackColor =
                    SidebarHover;
            }
        };


        button.MouseLeave += (_, _) =>
        {
            if (activeButton != button)
            {
                button.BackColor =
                    SidebarBackground;
            }
        };


        sidebar.Controls.Add(button);
    }


    // =========================================================
    // LOGOUT
    // =========================================================

    private void AddLogoutButton()
    {
        var button = new Button
        {
            Dock = DockStyle.Bottom,

            Height = 52,

            Text =
                "↩    تسجيل الخروج",

            Font =
                new Font(
                    "Segoe UI",
                    10.5f
                ),

            ForeColor =
                Color.FromArgb(
                    248,
                    113,
                    113
                ),

            BackColor =
                Color.FromArgb(
                    17,
                    24,
                    39
                ),

            FlatStyle =
                FlatStyle.Flat,

            Cursor =
                Cursors.Hand,

            TextAlign =
                ContentAlignment.MiddleRight,

            Padding =
                new Padding(
                    0,
                    0,
                    20,
                    0
                ),

            UseVisualStyleBackColor =
                false,

            TabStop = false
        };


        button.FlatAppearance.BorderSize =
            0;

        button.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(
                69,
                29,
                37
            );

        button.FlatAppearance.MouseDownBackColor =
            Color.FromArgb(
                90,
                32,
                40
            );


        button.Click += (_, _) =>
        {
            Logout();
        };


        sidebar.Controls.Add(button);
    }


    // =========================================================
    // CONTENT HEADER
    // =========================================================

    private void BuildContentHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,

            Height = 82,

            BackColor =
                PageBackground
        };

        contentPanel.Controls.Add(header);


        // =====================================================
        // PAGE TITLE
        // =====================================================

        pageTitle = new Label
        {
            Text =
                "لوحة التحكم",

            Dock = DockStyle.Top,

            Height = 45,

            Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold
                ),

            ForeColor =
                TextDark,

            TextAlign =
                ContentAlignment.MiddleRight
        };

        header.Controls.Add(pageTitle);


        // =====================================================
        // PAGE SUBTITLE
        // =====================================================

        pageSubtitle = new Label
        {
            Text =
                "مرحباً بك في نظام الموارد البشرية",

            Dock = DockStyle.Bottom,

            Height = 28,

            Font =
                new Font(
                    "Segoe UI",
                    9.5f
                ),

            ForeColor =
                TextMuted,

            TextAlign =
                ContentAlignment.MiddleRight
        };

        header.Controls.Add(pageSubtitle);
    }


    // =========================================================
    // PAGE HEADER
    // =========================================================

    private void SetPageHeader(
        string title,
        string subtitle)
    {
        if (pageTitle != null)
            pageTitle.Text = title;

        if (pageSubtitle != null)
            pageSubtitle.Text = subtitle;
    }


    // =========================================================
    // ACTIVE BUTTON
    // =========================================================

    private void SetActiveButton(
        Button button)
    {
        if (activeButton != null)
        {
            activeButton.BackColor =
                SidebarBackground;

            activeButton.ForeColor =
                TextLight;

            activeButton.Invalidate();
        }


        activeButton =
            button;


        activeButton.BackColor =
            SidebarActive;

        activeButton.ForeColor =
            White;

        activeButton.Invalidate();
    }


    // =========================================================
    // CLEAR CONTENT
    // =========================================================

    private void ClearContent()
    {
        contentPanel.SuspendLayout();

        foreach (
            Control control
            in contentPanel.Controls)
        {
            control.Dispose();
        }

        contentPanel.Controls.Clear();

        contentPanel.ResumeLayout();
    }


    // =========================================================
    // SHOW FORM
    // =========================================================

    private void ShowForm(Form form)
    {
        ClearContent();

        form.TopLevel =
            false;

        form.FormBorderStyle =
            FormBorderStyle.None;

        form.Dock =
            DockStyle.Fill;

        form.Margin =
            Padding.Empty;

        form.RightToLeft =
            RightToLeft.Yes;

        form.RightToLeftLayout =
            true;

        contentPanel.Controls.Add(form);

        form.Show();

        form.BringToFront();
    }


    // =========================================================
    // DASHBOARD
    // =========================================================

    private void ShowDashboard()
    {
        try
        {
            ShowForm(
                new DashboardForm()
            );

            SetPageHeader(
                "لوحة التحكم",
                "ملخص شامل لحالة الموظفين والحضور اليوم"
            );

            SetActiveMenuByText(
                "لوحة التحكم"
            );
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح لوحة التحكم.",
                ex
            );
        }
    }


    // =========================================================
    // EMPLOYEES
    // =========================================================

    private void ShowEmployees()
    {
        try
        {
            ShowForm(
                new EmployeesForm()
            );

            SetPageHeader(
                "الموظفين",
                "إدارة بيانات الموظفين"
            );

            SetActiveMenuByText(
                "الموظفين"
            );
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح صفحة الموظفين.",
                ex
            );
        }
    }


    // =========================================================
    // SHIFTS
    // =========================================================

    private void ShowShifts()
    {
        try
        {
            ShowForm(
                new ShiftForm()
            );

            SetPageHeader(
                "الشيفتات",
                "إدارة مواعيد وأنظمة العمل"
            );

            SetActiveMenuByText(
                "الشيفتات"
            );
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح صفحة الشيفتات.",
                ex
            );
        }
    }


    // =========================================================
    // ATTENDANCE
    // =========================================================

    private void ShowAttendance()
    {
        try
        {
            ShowForm(
                new AttendanceForm()
            );

            SetPageHeader(
                "الحضور والانصراف",
                "متابعة الحضور والانصراف والتأخير"
            );

            SetActiveMenuByText(
                "الحضور والانصراف"
            );
        }
        catch (Exception ex)
        {
            ShowError(
                "تعذر فتح صفحة الحضور والانصراف.",
                ex
            );
        }
    }


    // =========================================================
    // SALARIES
    // =========================================================

    private void ShowSalaries()
    {
        ClearContent();

        var panel =
            CreateComingSoonPanel(
                "المرتبات",
                "إدارة المرتبات والحسابات"
            );

        contentPanel.Controls.Add(panel);

        SetPageHeader(
            "المرتبات",
            "إدارة المرتبات والحسابات"
        );

        SetActiveMenuByText(
            "المرتبات"
        );
    }


    // =========================================================
    // VACATIONS
    // =========================================================

    private void ShowVacations()
    {
        ClearContent();

        var panel =
            CreateComingSoonPanel(
                "الإجازات",
                "إدارة الإجازات والطلبات"
            );

        contentPanel.Controls.Add(panel);

        SetPageHeader(
            "الإجازات",
            "إدارة الإجازات والطلبات"
        );

        SetActiveMenuByText(
            "الإجازات"
        );
    }


    // =========================================================
    // ACTIVE MENU
    // =========================================================

    private void SetActiveMenuByText(
        string text)
    {
        foreach (
            Control control
            in sidebar.Controls)
        {
            if (control is Button button &&
                button.Text.Contains(text))
            {
                SetActiveButton(button);

                return;
            }
        }
    }


    // =========================================================
    // COMING SOON
    // =========================================================

    private Panel CreateComingSoonPanel(
        string title,
        string message)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,

            BackColor =
                PageBackground
        };


        var card = new Panel
        {
            Width = 500,

            Height = 220,

            BackColor =
                White
        };


        panel.Controls.Add(card);


        var cardTitle = new Label
        {
            Text =
                title,

            Dock = DockStyle.Top,

            Height = 75,

            Font =
                new Font(
                    "Segoe UI",
                    20,
                    FontStyle.Bold
                ),

            ForeColor =
                TextDark,

            TextAlign =
                ContentAlignment.MiddleCenter
        };

        card.Controls.Add(cardTitle);


        var cardMessage = new Label
        {
            Text =
                message,

            Dock = DockStyle.Top,

            Height = 55,

            Font =
                new Font(
                    "Segoe UI",
                    10
                ),

            ForeColor =
                TextMuted,

            TextAlign =
                ContentAlignment.MiddleCenter
        };

        card.Controls.Add(cardMessage);


        var line = new Panel
        {
            Width = 70,

            Height = 4,

            BackColor =
                SidebarActive
        };

        card.Controls.Add(line);


        panel.Resize += (_, _) =>
        {
            card.Left =
                (panel.ClientSize.Width -
                 card.Width) / 2;

            card.Top =
                (panel.ClientSize.Height -
                 card.Height) / 2;

            line.Left =
                (card.Width -
                 line.Width) / 2;

            line.Top = 145;
        };


        return panel;
    }


    // =========================================================
    // ERROR
    // =========================================================

    private void ShowError(
        string message,
        Exception ex)
    {
        MessageBox.Show(
            message +
            Environment.NewLine +
            Environment.NewLine +
            ex.Message,

            "خطأ",

            MessageBoxButtons.OK,

            MessageBoxIcon.Error
        );
    }


    // =========================================================
    // LOGOUT
    // =========================================================

    private void Logout()
    {
        var result =
            MessageBox.Show(
                "هل تريد تسجيل الخروج من النظام؟",

                "تسجيل الخروج",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question
            );


        if (result != DialogResult.Yes)
            return;


        Close();
    }


    // =========================================================
    // FORM CLOSING
    // =========================================================

    protected override void OnFormClosing(
        FormClosingEventArgs e)
    {
        try
        {
            foreach (
                Control control
                in contentPanel.Controls)
            {
                if (control is Form form)
                    form.Dispose();
            }

            contentPanel.Controls.Clear();
        }
        catch
        {
        }

        base.OnFormClosing(e);
    }
}