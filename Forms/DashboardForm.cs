using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HRSystem.Forms;

public class DashboardForm : Form
{
    // ==============================
    // Colors
    // ==============================
    private readonly Color BackgroundColor = Color.FromArgb(245, 247, 250);
    private readonly Color CardColor = Color.White;
    private readonly Color TextDark = Color.FromArgb(31, 41, 55);
    private readonly Color TextMuted = Color.FromArgb(107, 114, 128);

    private readonly Color Blue = Color.FromArgb(59, 130, 246);
    private readonly Color Green = Color.FromArgb(16, 185, 129);
    private readonly Color Orange = Color.FromArgb(245, 158, 11);
    private readonly Color Red = Color.FromArgb(239, 68, 68);

    private Panel mainPanel;

    public DashboardForm()
    {
        Text = "لوحة التحكم";

        StartPosition = FormStartPosition.CenterScreen;

        Width = 1200;
        Height = 720;

        MinimumSize = new Size(1000, 650);

        BackColor = BackgroundColor;

        // RTL
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;

        BuildUI();
    }

    // ============================================
    // Build UI
    // ============================================
    private void BuildUI()
    {
        Controls.Clear();

        // Main container
        mainPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            Padding = new Padding(35)
        };

        Controls.Add(mainPanel);

        // ==========================
        // Header
        // ==========================
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 90,
            BackColor = BackgroundColor
        };

        mainPanel.Controls.Add(header);

        var title = new Label
        {
            Text = "لوحة التحكم",
            Dock = DockStyle.Top,
            Height = 48,
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = TextDark,
            TextAlign = ContentAlignment.MiddleRight
        };

        header.Controls.Add(title);

        var subtitle = new Label
        {
            Text = "مرحباً بك، يمكنك متابعة حالة الموظفين والحضور من هنا",
            Dock = DockStyle.Bottom,
            Height = 30,
            Font = new Font("Segoe UI", 10),
            ForeColor = TextMuted,
            TextAlign = ContentAlignment.MiddleRight
        };

        header.Controls.Add(subtitle);

        // ==========================
        // Date
        // ==========================
        var dateLabel = new Label
        {
            Text = DateTime.Now.ToString("dddd، dd MMMM yyyy"),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = TextMuted,
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };

        dateLabel.Location = new Point(0, 20);

        header.Controls.Add(dateLabel);
        dateLabel.BringToFront();

        // ==========================
        // Section title
        // ==========================
        var sectionTitle = new Label
        {
            Text = "ملخص اليوم",
            Dock = DockStyle.Top,
            Height = 50,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = TextDark,
            TextAlign = ContentAlignment.MiddleRight
        };

        mainPanel.Controls.Add(sectionTitle);

        // ==========================
        // Cards container
        // ==========================
        var cardsContainer = new Panel
        {
            Dock = DockStyle.Top,
            Height = 165,
            BackColor = BackgroundColor
        };

        mainPanel.Controls.Add(cardsContainer);

        // RTL ترتيب الكروت من اليمين
        AddCard(
            cardsContainer,
            "إجمالي الموظفين",
            "0",
            "إجمالي الموظفين المسجلين",
            Blue,
            0
        );

        AddCard(
            cardsContainer,
            "الحاضرين اليوم",
            "0",
            "عدد الموظفين الحاضرين",
            Green,
            1
        );

        AddCard(
            cardsContainer,
            "المتأخرين",
            "0",
            "موظفين لديهم تأخير",
            Orange,
            2
        );

        AddCard(
            cardsContainer,
            "الغائبين",
            "0",
            "موظفين غير متواجدين",
            Red,
            3
        );

        // ==========================
        // Bottom area
        // ==========================
        var bottomContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 25, 0, 0),
            BackColor = BackgroundColor
        };

        mainPanel.Controls.Add(bottomContainer);

        // ==========================
        // Attendance panel
        // ==========================
        var attendancePanel = CreateWhitePanel();

        attendancePanel.Dock = DockStyle.Fill;

        bottomContainer.Controls.Add(attendancePanel);

        var attendanceTitle = new Label
        {
            Text = "حالة الحضور اليوم",
            Dock = DockStyle.Top,
            Height = 55,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = TextDark,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(20, 0, 20, 0)
        };

        attendancePanel.Controls.Add(attendanceTitle);

        // ==========================
        // Attendance statistics
        // ==========================
        var statsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20)
        };

        attendancePanel.Controls.Add(statsPanel);

        CreateAttendanceRow(
            statsPanel,
            "حاضر",
            "0",
            Green,
            0
        );

        CreateAttendanceRow(
            statsPanel,
            "متأخر",
            "0",
            Orange,
            1
        );

        CreateAttendanceRow(
            statsPanel,
            "غائب",
            "0",
            Red,
            2
        );
    }

    // ============================================
    // Add Dashboard Card
    // ============================================
    private void AddCard(
        Panel container,
        string title,
        string value,
        string description,
        Color accentColor,
        int index)
    {
        int cardWidth = 240;
        int spacing = 20;

        // من اليمين إلى اليسار
        int x =
            container.Width -
            ((index + 1) * cardWidth) -
            (index * spacing);

        var card = new Panel
        {
            Width = cardWidth,
            Height = 140,
            BackColor = CardColor,
            Location = new Point(x, 5),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        container.Controls.Add(card);

        // Accent line
        var accent = new Panel
        {
            Width = 5,
            Dock = DockStyle.Right,
            BackColor = accentColor
        };

        card.Controls.Add(accent);

        // Title
        var lblTitle = new Label
        {
            Text = title,
            AutoSize = false,
            Width = cardWidth - 35,
            Height = 30,
            Location = new Point(15, 12),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = TextMuted,
            TextAlign = ContentAlignment.MiddleRight
        };

        card.Controls.Add(lblTitle);

        // Value
        var lblValue = new Label
        {
            Text = value,
            AutoSize = false,
            Width = cardWidth - 35,
            Height = 50,
            Location = new Point(15, 42),
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = accentColor,
            TextAlign = ContentAlignment.MiddleRight
        };

        card.Controls.Add(lblValue);

        // Description
        var lblDescription = new Label
        {
            Text = description,
            AutoSize = false,
            Width = cardWidth - 35,
            Height = 25,
            Location = new Point(15, 100),
            Font = new Font("Segoe UI", 9),
            ForeColor = TextMuted,
            TextAlign = ContentAlignment.MiddleRight
        };

        card.Controls.Add(lblDescription);

        // Border
        card.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(229, 231, 235));

            e.Graphics.DrawRectangle(
                pen,
                0,
                0,
                card.Width - 1,
                card.Height - 1
            );
        };
    }

    // ============================================
    // Attendance Row
    // ============================================
    private void CreateAttendanceRow(
        Panel container,
        string title,
        string value,
        Color color,
        int index)
    {
        var row = new Panel
        {
            Height = 55,
            Dock = DockStyle.Top,
            BackColor = Color.White
        };

        container.Controls.Add(row);
        row.BringToFront();

        // Color indicator
        var indicator = new Panel
        {
            Width = 8,
            Dock = DockStyle.Right,
            BackColor = color
        };

        row.Controls.Add(indicator);

        // Title
        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Right,
            Width = 180,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = TextDark,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(10, 0, 15, 0)
        };

        row.Controls.Add(lblTitle);

        // Value
        var lblValue = new Label
        {
            Text = value,
            Dock = DockStyle.Left,
            Width = 100,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = color,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(15, 0, 0, 0)
        };

        row.Controls.Add(lblValue);
    }

    // ============================================
    // White Panel
    // ============================================
    private Panel CreateWhitePanel()
    {
        var panel = new Panel
        {
            BackColor = Color.White,
            Padding = new Padding(1)
        };

        panel.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(229, 231, 235));

            e.Graphics.DrawRectangle(
                pen,
                0,
                0,
                panel.Width - 1,
                panel.Height - 1
            );
        };

        return panel;
    }
}