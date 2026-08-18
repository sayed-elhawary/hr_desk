using System.Drawing.Drawing2D;
using HRSystem.Data;
using Microsoft.Data.Sqlite;

namespace HRSystem.Forms;

public class ShiftForm : Form
{
    // ==============================
    // Design System
    // ==============================

    private static readonly Color ColorPrimary = Color.FromArgb(37, 99, 235);
    private static readonly Color ColorPrimaryDark = Color.FromArgb(29, 78, 216);
    private static readonly Color ColorPrimaryLight = Color.FromArgb(219, 234, 254);

    private static readonly Color ColorSuccess = Color.FromArgb(5, 150, 105);
    private static readonly Color ColorSuccessDark = Color.FromArgb(4, 120, 87);

    private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
    private static readonly Color ColorDangerLight = Color.FromArgb(254, 226, 226);

    private static readonly Color ColorMorning = Color.FromArgb(217, 119, 6);
    private static readonly Color ColorEvening = Color.FromArgb(79, 70, 229);

    private static readonly Color ColorBackground = Color.FromArgb(244, 246, 249);
    private static readonly Color ColorCard = Color.White;
    private static readonly Color ColorBorder = Color.FromArgb(226, 232, 240);
    private static readonly Color ColorHeaderBg = Color.FromArgb(30, 41, 59);

    private static readonly Color ColorTextPrimary = Color.FromArgb(15, 23, 42);
    private static readonly Color ColorTextSecondary = Color.FromArgb(100, 116, 139);
    private static readonly Color ColorTextMuted = Color.FromArgb(148, 163, 184);

    private static readonly Font FontTitle = new("Segoe UI", 18F, FontStyle.Bold);
    private static readonly Font FontSubtitle = new("Segoe UI", 9.5F, FontStyle.Regular);
    private static readonly Font FontSectionHeader = new("Segoe UI", 12F, FontStyle.Bold);
    private static readonly Font FontLabel = new("Segoe UI", 9.5F, FontStyle.Bold);
    private static readonly Font FontBody = new("Segoe UI", 10F, FontStyle.Regular);
    private static readonly Font FontButton = new("Segoe UI", 10F, FontStyle.Bold);
    private static readonly Font FontSmall = new("Segoe UI", 8.5F, FontStyle.Regular);

    // ==============================
    // Main Controls
    // ==============================

    private TextBox txtName = new();

    private RadioButton rbMorning = new();
    private RadioButton rbEvening = new();

    private DateTimePicker dtStart = new();
    private DateTimePicker dtEnd = new();

    private ComboBox cmbSickLeave = new();

    private CheckBox[] dayChecks = new CheckBox[7];

    private FlowLayoutPanel rulesPanel = new();

    private ComboBox cmbExistingShifts = new();

    private Button btnNew = new();
    private Button btnSave = new();
    private Button btnDelete = new();

    private Label lblEndDateInfo = new();
    private Panel pnlInfoBadge = new();

    private int? editingShiftId = null;

    // ==============================
    // Constructor
    // ==============================

    public ShiftForm()
    {
        Text = "إعدادات الشيفتات";

        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;

        AutoScroll = true;
        BackColor = ColorBackground;
        Font = FontBody;

        ClientSize = new Size(1040, 820);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(860, 600);

        BuildUI();

        LoadShifts();
    }

    // ==============================
    // Build UI
    // ==============================

    private void BuildUI()
    {
        SuspendLayout();

        // =====================================
        // Header
        // =====================================

        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(1040, 96),
            BackColor = ColorHeaderBg,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        Controls.Add(header);

        var title = new Label
        {
            Text = "إعدادات الشيفتات",
            Font = FontTitle,
            ForeColor = Color.White,
            Location = new Point(30, 20),
            AutoSize = true
        };

        header.Controls.Add(title);

        var subtitle = new Label
        {
            Text = "إدارة أوقات الدوام، أيام العمل، وقواعد خصم التأخير لكل شيفت",
            Font = FontSubtitle,
            ForeColor = Color.FromArgb(203, 213, 225),
            Location = new Point(30, 58),
            AutoSize = true
        };

        header.Controls.Add(subtitle);

        int contentX = 30;
        int contentWidth = 960;
        int y = 116;

        // =====================================
        // Card: Existing shifts
        // =====================================

        var cardSelect = CreateCard(contentX, y, contentWidth, 86);

        AddCardTitle(cardSelect, "اختيار شيفت للتعديل");

        cmbExistingShifts.Location = new Point(24, 46);
        cmbExistingShifts.Width = 560;
        cmbExistingShifts.Height = 36;
        cmbExistingShifts.Font = FontBody;
        cmbExistingShifts.FlatStyle = FlatStyle.Flat;

        cmbExistingShifts.DropDownStyle =
            ComboBoxStyle.DropDownList;

        cmbExistingShifts.SelectedIndexChanged +=
            ExistingShiftChanged;

        cardSelect.Controls.Add(cmbExistingShifts);

        btnNew.Text = "+ شيفت جديد";
        btnNew.Location = new Point(610, 42);
        btnNew.Width = 160;
        btnNew.Height = 44;

        StyleOutlineButton(btnNew, ColorPrimary, ColorPrimaryLight);

        btnNew.Click += (_, _) => NewShift();

        cardSelect.Controls.Add(btnNew);

        y += 86 + 18;

        // =====================================
        // Card: Basic info
        // =====================================

        var cardBasic = CreateCard(contentX, y, contentWidth, 480);

        AddCardTitle(cardBasic, "البيانات الأساسية");

        // --- Name ---

        AddFieldLabel(cardBasic, "اسم الشيفت", 24, 54);

        txtName.Location = new Point(24, 80);
        txtName.Width = 500;
        txtName.Height = 34;
        txtName.Font = FontBody;
        txtName.BorderStyle = BorderStyle.FixedSingle;

        cardBasic.Controls.Add(txtName);

        // --- Shift Type ---

        AddFieldLabel(cardBasic, "نوع الشيفت", 24, 132);

        rbMorning.Text = "☀  صباحي";
        rbMorning.Location = new Point(24, 160);
        rbMorning.Width = 150;
        rbMorning.Height = 42;
        rbMorning.Checked = true;

        rbEvening.Text = "🌙  مسائي";
        rbEvening.Location = new Point(184, 160);
        rbEvening.Width = 150;
        rbEvening.Height = 42;

        StyleShiftTypeToggle(rbMorning, ColorMorning);
        StyleShiftTypeToggle(rbEvening, ColorEvening);

        rbMorning.CheckedChanged += ShiftTypeChanged;
        rbEvening.CheckedChanged += ShiftTypeChanged;

        cardBasic.Controls.Add(rbMorning);
        cardBasic.Controls.Add(rbEvening);

        // --- Working Days ---

        AddFieldLabel(cardBasic, "أيام العمل", 24, 220);

        string[] days =
        {
            "الأحد",
            "الاثنين",
            "الثلاثاء",
            "الأربعاء",
            "الخميس",
            "الجمعة",
            "السبت"
        };

        for (int i = 0; i < days.Length; i++)
        {
            dayChecks[i] = new CheckBox
            {
                Text = days[i],
                Width = 118,
                Height = 40,
                Location = new Point(24 + i * 124, 248)
            };

            StyleDayChip(dayChecks[i]);

            cardBasic.Controls.Add(dayChecks[i]);
        }

        // --- Start / End Time ---

        AddFieldLabel(cardBasic, "وقت بداية الشيفت", 24, 308);

        ConfigureTimePicker(dtStart);
        dtStart.Location = new Point(24, 336);

        cardBasic.Controls.Add(dtStart);

        AddFieldLabel(cardBasic, "وقت نهاية الشيفت", 300, 308);

        ConfigureTimePicker(dtEnd);
        dtEnd.Location = new Point(300, 336);

        cardBasic.Controls.Add(dtEnd);

        // --- Overnight info badge ---

        pnlInfoBadge.Location = new Point(24, 392);
        pnlInfoBadge.Size = new Size(880, 48);
        ApplyRoundedCorners(pnlInfoBadge, 8);

        lblEndDateInfo.Text =
            "الشيفت الصباحي: بصمة الحضور والانصراف في نفس اليوم";

        lblEndDateInfo.Dock = DockStyle.Fill;
        lblEndDateInfo.TextAlign = ContentAlignment.MiddleRight;
        lblEndDateInfo.Padding = new Padding(14, 0, 14, 0);
        lblEndDateInfo.Font = FontLabel;

        pnlInfoBadge.Controls.Add(lblEndDateInfo);
        cardBasic.Controls.Add(pnlInfoBadge);

        y += 480 + 18;

        // =====================================
        // Card: Sick Leave
        // =====================================

        var cardSick = CreateCard(contentX, y, contentWidth, 112);

        AddCardTitle(cardSick, "خصم الإجازة المرضية");

        cmbSickLeave.Location = new Point(24, 50);
        cmbSickLeave.Width = 400;
        cmbSickLeave.Height = 36;
        cmbSickLeave.Font = FontBody;
        cmbSickLeave.FlatStyle = FlatStyle.Flat;

        cmbSickLeave.DropDownStyle =
            ComboBoxStyle.DropDownList;

        cmbSickLeave.Items.AddRange(new object[]
        {
            "بدون خصم",
            "خصم ربع يوم",
            "خصم نصف يوم",
            "خصم يوم كامل"
        });

        cmbSickLeave.SelectedIndex = 0;

        cardSick.Controls.Add(cmbSickLeave);

        y += 112 + 18;

        // =====================================
        // Card: Late Deduction Rules
        // =====================================

        var cardRules = CreateCard(contentX, y, contentWidth, 420);

        AddCardTitle(cardRules, "قواعد خصم التأخير");

        var rulesHint = new Label
        {
            Text = "أضف نطاقات زمنية للتأخير وحدد نوع الخصم المطبق على كل نطاق",
            Font = FontSmall,
            ForeColor = ColorTextSecondary,
            Location = new Point(24, 44),
            AutoSize = true
        };

        cardRules.Controls.Add(rulesHint);

        rulesPanel.Location = new Point(24, 76);
        rulesPanel.Width = 912;
        rulesPanel.Height = 280;
        rulesPanel.BackColor = ColorBackground;
        rulesPanel.AutoScroll = true;
        rulesPanel.WrapContents = false;
        rulesPanel.FlowDirection = FlowDirection.TopDown;

        cardRules.Controls.Add(rulesPanel);

        var addRuleButton = new Button
        {
            Text = "+ إضافة قاعدة تأخير",
            Location = new Point(24, 368),
            Width = 220,
            Height = 40
        };

        StyleOutlineButton(addRuleButton, ColorPrimary, ColorPrimaryLight);

        addRuleButton.Click += (_, _) => AddLateRule();

        cardRules.Controls.Add(addRuleButton);

        y += 420 + 26;

        // =====================================
        // Actions
        // =====================================

        btnSave.Text = "حفظ الشيفت";
        btnSave.Location = new Point(contentX, y);
        btnSave.Width = 220;
        btnSave.Height = 48;

        StyleFilledButton(btnSave, ColorSuccess, ColorSuccessDark, Color.White);

        btnSave.Click += SaveShift;

        Controls.Add(btnSave);

        btnDelete.Text = "حذف الشيفت";
        btnDelete.Location = new Point(contentX + 240, y);
        btnDelete.Width = 180;
        btnDelete.Height = 48;

        StyleOutlineButton(btnDelete, ColorDanger, ColorDangerLight);

        btnDelete.Click += DeleteShift;

        Controls.Add(btnDelete);

        // =====================================
        // Initial State
        // =====================================

        NewShift();

        ResumeLayout();
    }

    // ==============================
    // Design Helpers
    // ==============================

    private static GraphicsPath GetRoundedPath(Rectangle bounds, int radius)
    {
        int d = radius * 2;

        var path = new GraphicsPath();

        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);

        path.CloseFigure();

        return path;
    }

    private static void ApplyRoundedCorners(Control control, int radius)
    {
        if (control.Width <= 0 || control.Height <= 0)
            return;

        using var path = GetRoundedPath(
            new Rectangle(0, 0, control.Width, control.Height),
            radius);

        control.Region = new Region(path);
    }

    private Panel CreateCard(int x, int y, int width, int height)
    {
        var card = new Panel
        {
            Location = new Point(x, y),
            Width = width,
            Height = height,
            BackColor = ColorCard
        };

        ApplyRoundedCorners(card, 14);

        card.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using var path = GetRoundedPath(
                new Rectangle(0, 0, card.Width - 1, card.Height - 1),
                14);

            using var pen = new Pen(ColorBorder, 1);

            e.Graphics.DrawPath(pen, path);
        };

        Controls.Add(card);

        return card;
    }

    private void AddCardTitle(Panel card, string text)
    {
        var label = new Label
        {
            Text = text,
            Font = FontSectionHeader,
            ForeColor = ColorTextPrimary,
            Location = new Point(24, 16),
            AutoSize = true
        };

        card.Controls.Add(label);
    }

    private void AddFieldLabel(Control parent, string text, int x, int y)
    {
        var label = new Label
        {
            Text = text,
            Location = new Point(x, y),
            Width = 250,
            Height = 24,
            Font = FontLabel,
            ForeColor = ColorTextSecondary
        };

        parent.Controls.Add(label);
    }

    private void ConfigureTimePicker(DateTimePicker picker)
    {
        picker.Format = DateTimePickerFormat.Custom;
        picker.CustomFormat = "HH:mm";
        picker.ShowUpDown = true;
        picker.Width = 220;
        picker.Height = 35;
        picker.Font = FontBody;
    }

    private void StyleFilledButton(Button btn, Color back, Color hover, Color fore)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = back;
        btn.ForeColor = fore;
        btn.Font = FontButton;
        btn.Cursor = Cursors.Hand;

        ApplyRoundedCorners(btn, 10);

        btn.MouseEnter += (_, _) => btn.BackColor = hover;
        btn.MouseLeave += (_, _) => btn.BackColor = back;
    }

    private void StyleOutlineButton(Button btn, Color accent, Color hoverBack)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = accent;
        btn.BackColor = Color.White;
        btn.ForeColor = accent;
        btn.Font = FontButton;
        btn.Cursor = Cursors.Hand;

        ApplyRoundedCorners(btn, 10);

        btn.MouseEnter += (_, _) => btn.BackColor = hoverBack;
        btn.MouseLeave += (_, _) => btn.BackColor = Color.White;
    }

    private void StyleShiftTypeToggle(RadioButton rb, Color accent)
    {
        rb.Appearance = Appearance.Button;
        rb.FlatStyle = FlatStyle.Flat;
        rb.FlatAppearance.BorderSize = 1;
        rb.TextAlign = ContentAlignment.MiddleCenter;
        rb.Font = FontLabel;
        rb.Cursor = Cursors.Hand;

        ApplyRoundedCorners(rb, 8);

        void Refresh()
        {
            if (rb.Checked)
            {
                rb.BackColor = accent;
                rb.ForeColor = Color.White;
                rb.FlatAppearance.BorderColor = accent;
            }
            else
            {
                rb.BackColor = Color.White;
                rb.ForeColor = ColorTextSecondary;
                rb.FlatAppearance.BorderColor = ColorBorder;
            }
        }

        Refresh();

        rb.CheckedChanged += (_, _) => Refresh();
    }

    private void StyleDayChip(CheckBox cb)
    {
        cb.Appearance = Appearance.Button;
        cb.FlatStyle = FlatStyle.Flat;
        cb.FlatAppearance.BorderSize = 1;
        cb.TextAlign = ContentAlignment.MiddleCenter;
        cb.Font = FontLabel;
        cb.Cursor = Cursors.Hand;

        ApplyRoundedCorners(cb, 8);

        void Refresh()
        {
            if (cb.Checked)
            {
                cb.BackColor = ColorPrimary;
                cb.ForeColor = Color.White;
                cb.FlatAppearance.BorderColor = ColorPrimary;
            }
            else
            {
                cb.BackColor = Color.White;
                cb.ForeColor = ColorTextSecondary;
                cb.FlatAppearance.BorderColor = ColorBorder;
            }
        }

        Refresh();

        cb.CheckedChanged += (_, _) => Refresh();
    }

    // ==============================
    // Shift Type
    // ==============================

    private void ShiftTypeChanged(
        object? sender,
        EventArgs e)
    {
        if (rbEvening.Checked)
        {
            lblEndDateInfo.Text =
                "الشيفت المسائي: بصمة الحضور في يوم والانصراف في اليوم التالي";

            lblEndDateInfo.ForeColor = ColorEvening;
            pnlInfoBadge.BackColor = Color.FromArgb(238, 236, 253);
        }
        else
        {
            lblEndDateInfo.Text =
                "الشيفت الصباحي: بصمة الحضور والانصراف في نفس اليوم";

            lblEndDateInfo.ForeColor = ColorMorning;
            pnlInfoBadge.BackColor = Color.FromArgb(254, 243, 226);
        }
    }

    // ==============================
    // Load Shifts
    // ==============================

    private void LoadShifts()
    {
        cmbExistingShifts.Items.Clear();

        using var connection =
            Database.GetConnection();

        connection.Open();

        var command =
            connection.CreateCommand();

        command.CommandText = """
            SELECT
                Id,
                Name,
                ShiftType
            FROM Shifts
            ORDER BY Id DESC
        """;

        using var reader =
            command.ExecuteReader();

        while (reader.Read())
        {
            var item = new ShiftListItem
            {
                Id = reader.GetInt32(0),

                Name = reader.GetString(1),

                ShiftType = reader.GetString(2)
            };

            cmbExistingShifts.Items.Add(item);
        }

        cmbExistingShifts.DisplayMember = "DisplayName";

        if (cmbExistingShifts.Items.Count > 0)
        {
            cmbExistingShifts.SelectedIndex = 0;
        }
        else
        {
            NewShift();
        }
    }

    // ==============================
    // Existing Shift Changed
    // ==============================

    private void ExistingShiftChanged(
        object? sender,
        EventArgs e)
    {
        if (cmbExistingShifts.SelectedItem
            is not ShiftListItem item)
        {
            return;
        }

        LoadShift(item.Id);
    }

    // ==============================
    // Load Shift For Edit
    // ==============================

    private void LoadShift(int shiftId)
    {
        using var connection =
            Database.GetConnection();

        connection.Open();

        var command =
            connection.CreateCommand();

        command.CommandText = """
            SELECT
                Id,
                Name,
                ShiftType,
                StartTime,
                EndTime,
                SickLeaveDeduction
            FROM Shifts
            WHERE Id = $id
        """;

        command.Parameters.AddWithValue(
            "$id",
            shiftId);

        using var reader =
            command.ExecuteReader();

        if (!reader.Read())
            return;

        editingShiftId =
            reader.GetInt32(0);

        txtName.Text =
            reader.GetString(1);

        string shiftType =
            reader.GetString(2);

        rbMorning.Checked =
            shiftType == "Morning";

        rbEvening.Checked =
            shiftType == "Evening";

        string startTime =
            reader.GetString(3);

        string endTime =
            reader.GetString(4);

        SetTimePicker(
            dtStart,
            startTime);

        SetTimePicker(
            dtEnd,
            endTime);

        string sick =
            reader.GetString(5);

        cmbSickLeave.SelectedIndex =
            sick switch
            {
                "None" => 0,
                "QuarterDay" => 1,
                "HalfDay" => 2,
                "FullDay" => 3,
                _ => 0
            };
        reader.Close();

        // ==================================
        // Load Working Days
        // ==================================

        foreach (var check in dayChecks)
            check.Checked = false;

        var daysCommand =
            connection.CreateCommand();

        daysCommand.CommandText = """
            SELECT DayOfWeek
            FROM ShiftWorkingDays
            WHERE ShiftId = $shiftId
        """;

        daysCommand.Parameters.AddWithValue(
            "$shiftId",
            shiftId);

        using var daysReader =
            daysCommand.ExecuteReader();

        while (daysReader.Read())
        {
            int day =
                daysReader.GetInt32(0);

            if (day >= 0 && day < 7)
                dayChecks[day].Checked = true;
        }

        // ==================================
        // Load Late Rules
        // ==================================

        rulesPanel.Controls.Clear();

        var rulesCommand =
            connection.CreateCommand();

        rulesCommand.CommandText = """
            SELECT
                FromTime,
                ToTime,
                DeductionType,
                DeductionValue
            FROM LateDeductionRules
            WHERE ShiftId = $shiftId
            ORDER BY FromTime
        """;

        rulesCommand.Parameters.AddWithValue(
            "$shiftId",
            shiftId);

        using var rulesReader =
            rulesCommand.ExecuteReader();

        while (rulesReader.Read())
        {
            string from =
                rulesReader.GetString(0);

            string to =
                rulesReader.GetString(1);

            string type =
                rulesReader.GetString(2);

            int value =
                rulesReader.GetInt32(3);

            AddLateRule(
                from,
                to,
                type,
                value);
        }

        if (rulesPanel.Controls.Count == 0)
        {
            AddLateRule();
        }

        ShiftTypeChanged(null, EventArgs.Empty);
    }

    // ==============================
    // New Shift
    // ==============================

    private void NewShift()
    {
        editingShiftId = null;

        txtName.Clear();

        rbMorning.Checked = true;

        foreach (var check in dayChecks)
            check.Checked = false;

        cmbSickLeave.SelectedIndex = 0;

        dtStart.Value =
            DateTime.Today.AddHours(9);

        dtEnd.Value =
            DateTime.Today.AddHours(17);

        rulesPanel.Controls.Clear();

        AddLateRule();

        btnDelete.Enabled = false;

        ShiftTypeChanged(null, EventArgs.Empty);

        if (cmbExistingShifts.Items.Count > 0)
        {
            cmbExistingShifts.SelectedIndex = -1;
        }
    }

    // ==============================
    // Time Picker
    // ==============================

    private void SetTimePicker(
        DateTimePicker picker,
        string value)
    {
        if (TimeSpan.TryParse(
            value,
            out var time))
        {
            picker.Value =
                DateTime.Today.Add(time);
        }
    }

    // ==============================
    // Add Late Rule
    // ==============================

    private void AddLateRule(
        string from = "09:10",
        string to = "09:30",
        string type = "Minutes",
        int value = 10)
    {
        var row = new Panel
        {
            Width = 880,
            Height = 66,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 10)
        };

        ApplyRoundedCorners(row, 10);

        row.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using var path = GetRoundedPath(
                new Rectangle(0, 0, row.Width - 1, row.Height - 1),
                10);

            using var pen = new Pen(ColorBorder, 1);

            e.Graphics.DrawPath(pen, path);
        };

        var fromLabel = new Label
        {
            Text = "من",
            Location = new Point(16, 24),
            Width = 30,
            Font = FontSmall,
            ForeColor = ColorTextSecondary
        };

        var fromTime = CreateTimePicker(from);
        fromTime.Width = 110;
        fromTime.Location = new Point(50, 18);

        var toLabel = new Label
        {
            Text = "إلى",
            Location = new Point(175, 24),
            Width = 30,
            Font = FontSmall,
            ForeColor = ColorTextSecondary
        };

        var toTime = CreateTimePicker(to);
        toTime.Width = 110;
        toTime.Location = new Point(205, 18);

        var typeLabel = new Label
        {
            Text = "نوع الخصم",
            Location = new Point(335, 24),
            Width = 65,
            Font = FontSmall,
            ForeColor = ColorTextSecondary
        };

        var deductionType = new ComboBox
        {
            Location = new Point(408, 18),
            Width = 160,
            Font = FontBody,
            FlatStyle = FlatStyle.Flat,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        deductionType.Items.AddRange(
            new object[]
            {
                "دقائق",
                "ربع يوم",
                "نصف يوم",
                "يوم كامل"
            });

        deductionType.SelectedIndex =
            type switch
            {
                "Minutes" => 0,
                "QuarterDay" => 1,
                "HalfDay" => 2,
                "FullDay" => 3,
                _ => 0
            };

        var minutesBox = new NumericUpDown
        {
            Location = new Point(585, 18),
            Width = 70,
            Font = FontBody,

            Minimum = 1,

            Maximum = 1440,

            Value = Math.Max(
                1,
                Math.Min(
                    1440,
                    value))
        };

        var minutesLabel = new Label
        {
            Text = "دقيقة",
            Location = new Point(660, 24),
            Width = 50,
            Font = FontSmall,
            ForeColor = ColorTextSecondary
        };

        var deleteButton = new Button
        {
            Text = "حذف",
            Location = new Point(778, 13),
            Width = 80,
            Height = 38
        };

        StyleOutlineButton(deleteButton, ColorDanger, ColorDangerLight);

        deleteButton.Click += (_, _) =>
        {
            rulesPanel.Controls.Remove(row);

            row.Dispose();
        };

        deductionType.SelectedIndexChanged +=
            (_, _) =>
            {
                bool showMinutes =
                    deductionType.SelectedIndex == 0;

                minutesBox.Visible =
                    showMinutes;

                minutesLabel.Visible =
                    showMinutes;
            };

        row.Controls.Add(fromLabel);
        row.Controls.Add(fromTime);

        row.Controls.Add(toLabel);
        row.Controls.Add(toTime);

        row.Controls.Add(typeLabel);
        row.Controls.Add(deductionType);

        row.Controls.Add(minutesBox);
        row.Controls.Add(minutesLabel);

        row.Controls.Add(deleteButton);

        rulesPanel.Controls.Add(row);

        bool initialMinutes =
            deductionType.SelectedIndex == 0;

        minutesBox.Visible =
            initialMinutes;

        minutesLabel.Visible =
            initialMinutes;
    }

    // ==============================
    // Create Time Picker
    // ==============================

    private DateTimePicker CreateTimePicker(
        string time)
    {
        var picker = new DateTimePicker();

        ConfigureTimePicker(picker);

        SetTimePicker(
            picker,
            time);

        return picker;
    }

    // ==============================
    // Save Shift
    // ==============================

    private void SaveShift(
        object? sender,
        EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(
            txtName.Text))
        {
            MessageBox.Show(
                "من فضلك أدخل اسم الشيفت",
                "تنبيه",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        bool hasWorkingDay =
            dayChecks.Any(x => x.Checked);

        if (!hasWorkingDay)
        {
            MessageBox.Show(
                "يجب اختيار يوم عمل واحد على الأقل",
                "تنبيه",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // ==================================
        // Validate Late Rules
        // ==================================

        if (!ValidateLateRules())
            return;

        string shiftType =
            rbMorning.Checked
                ? "Morning"
                : "Evening";

        string sickDeduction =
            cmbSickLeave.SelectedIndex switch
            {
                0 => "None",
                1 => "QuarterDay",
                2 => "HalfDay",
                3 => "FullDay",
                _ => "None"
            };

        using var connection =
            Database.GetConnection();

        connection.Open();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            int shiftId;

            // ==================================
            // Update
            // ==================================

            if (editingShiftId.HasValue)
            {
                shiftId =
                    editingShiftId.Value;

                var updateCommand =
                    connection.CreateCommand();

                updateCommand.Transaction =
                    transaction;

                updateCommand.CommandText = """
                    UPDATE Shifts
                    SET
                        Name = $name,
                        ShiftType = $type,
                        StartTime = $start,
                        EndTime = $end,
                        SickLeaveDeduction = $sick
                    WHERE Id = $id
                """;

                updateCommand.Parameters.AddWithValue(
                    "$name",
                    txtName.Text.Trim());

                updateCommand.Parameters.AddWithValue(
                    "$type",
                    shiftType);

                updateCommand.Parameters.AddWithValue(
                    "$start",
                    dtStart.Value.ToString("HH:mm"));

                updateCommand.Parameters.AddWithValue(
                    "$end",
                    dtEnd.Value.ToString("HH:mm"));

                updateCommand.Parameters.AddWithValue(
                    "$sick",
                    sickDeduction);

                updateCommand.Parameters.AddWithValue(
                    "$id",
                    shiftId);

                updateCommand.ExecuteNonQuery();

                // Delete old working days
                var deleteDays =
                    connection.CreateCommand();

                deleteDays.Transaction =
                    transaction;

                deleteDays.CommandText = """
                    DELETE FROM ShiftWorkingDays
                    WHERE ShiftId = $shiftId
                """;

                deleteDays.Parameters.AddWithValue(
                    "$shiftId",
                    shiftId);

                deleteDays.ExecuteNonQuery();

                // Delete old rules
                var deleteRules =
                    connection.CreateCommand();

                deleteRules.Transaction =
                    transaction;

                deleteRules.CommandText = """
                    DELETE FROM LateDeductionRules
                    WHERE ShiftId = $shiftId
                """;

                deleteRules.Parameters.AddWithValue(
                    "$shiftId",
                    shiftId);

                deleteRules.ExecuteNonQuery();
            }

            // ==================================
            // Insert New
            // ==================================

            else
            {
                var insertCommand =
                    connection.CreateCommand();

                insertCommand.Transaction =
                    transaction;

                insertCommand.CommandText = """
                    INSERT INTO Shifts
                    (
                        Name,
                        ShiftType,
                        StartTime,
                        EndTime,
                        SickLeaveDeduction
                    )
                    VALUES
                    (
                        $name,
                        $type,
                        $start,
                        $end,
                        $sick
                    );

                    SELECT last_insert_rowid();
                """;

                insertCommand.Parameters.AddWithValue(
                    "$name",
                    txtName.Text.Trim());

                insertCommand.Parameters.AddWithValue(
                    "$type",
                    shiftType);

                insertCommand.Parameters.AddWithValue(
                    "$start",
                    dtStart.Value.ToString("HH:mm"));

                insertCommand.Parameters.AddWithValue(
                    "$end",
                    dtEnd.Value.ToString("HH:mm"));

                insertCommand.Parameters.AddWithValue(
                    "$sick",
                    sickDeduction);

                shiftId =
                    Convert.ToInt32(
                        insertCommand.ExecuteScalar());
            }

            // ==================================
            // Save Working Days
            // ==================================

            for (int i = 0;
                 i < dayChecks.Length;
                 i++)
            {
                if (!dayChecks[i].Checked)
                    continue;

                var command =
                    connection.CreateCommand();

                command.Transaction =
                    transaction;

                command.CommandText = """
                    INSERT INTO ShiftWorkingDays
                    (
                        ShiftId,
                        DayOfWeek
                    )
                    VALUES
                    (
                        $shiftId,
                        $day
                    )
                """;

                command.Parameters.AddWithValue(
                    "$shiftId",
                    shiftId);

                command.Parameters.AddWithValue(
                    "$day",
                    i);

                command.ExecuteNonQuery();
            }

            // ==================================
            // Save Late Rules
            // ==================================

            foreach (Control control
                     in rulesPanel.Controls)
            {
                if (control is not Panel row)
                    continue;

                var pickers =
                    row.Controls
                        .OfType<DateTimePicker>()
                        .ToList();

                var combo =
                    row.Controls
                        .OfType<ComboBox>()
                        .First();

                var numeric =
                    row.Controls
                        .OfType<NumericUpDown>()
                        .First();

                var fromPicker =
                    pickers[0];

                var toPicker =
                    pickers[1];

                string deductionType =
                    combo.SelectedIndex switch
                    {
                        0 => "Minutes",
                        1 => "QuarterDay",
                        2 => "HalfDay",
                        3 => "FullDay",
                        _ => "Minutes"
                    };

                int deductionValue =
                    deductionType == "Minutes"
                        ? (int)numeric.Value
                        : 0;

                var command =
                    connection.CreateCommand();

                command.Transaction =
                    transaction;

                command.CommandText = """
                    INSERT INTO LateDeductionRules
                    (
                        ShiftId,
                        FromTime,
                        ToTime,
                        DeductionType,
                        DeductionValue
                    )
                    VALUES
                    (
                        $shiftId,
                        $from,
                        $to,
                        $type,
                        $value
                    )
                """;

                command.Parameters.AddWithValue(
                    "$shiftId",
                    shiftId);

                command.Parameters.AddWithValue(
                    "$from",
                    fromPicker.Value.ToString(
                        "HH:mm"));

                command.Parameters.AddWithValue(
                    "$to",
                    toPicker.Value.ToString(
                        "HH:mm"));

                command.Parameters.AddWithValue(
                    "$type",
                    deductionType);

                command.Parameters.AddWithValue(
                    "$value",
                    deductionValue);

                command.ExecuteNonQuery();
            }

            transaction.Commit();

            MessageBox.Show(
                editingShiftId.HasValue
                    ? "تم تعديل الشيفت بنجاح"
                    : "تم إنشاء الشيفت بنجاح",
                "نجاح",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadShifts();
        }
        catch (Exception ex)
        {
            transaction.Rollback();

            MessageBox.Show(
                "حدث خطأ أثناء حفظ الشيفت:\n\n"
                + ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // ==============================
    // Validate Late Rules
    // ==============================

    private bool ValidateLateRules()
    {
        var rules = new List<(TimeSpan From, TimeSpan To)>();

        foreach (Control control
                 in rulesPanel.Controls)
        {
            if (control is not Panel row)
                continue;

            var pickers =
                row.Controls
                    .OfType<DateTimePicker>()
                    .ToList();

            if (pickers.Count < 2)
                continue;

            TimeSpan from =
                pickers[0].Value.TimeOfDay;

            TimeSpan to =
                pickers[1].Value.TimeOfDay;

            if (from >= to)
            {
                MessageBox.Show(
                    "وقت بداية قاعدة التأخير يجب أن يكون قبل وقت النهاية.",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            foreach (var existing in rules)
            {
                bool overlap =
                    from < existing.To &&
                    to > existing.From;

                if (overlap)
                {
                    MessageBox.Show(
                        "يوجد تداخل بين قواعد خصم التأخير.",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }
            }

            rules.Add((from, to));
        }

        return true;
    }

    // ==============================
    // Delete Shift
    // ==============================

    private void DeleteShift(
        object? sender,
        EventArgs e)
    {
        if (!editingShiftId.HasValue)
            return;

        var result =
            MessageBox.Show(
                "هل أنت متأكد من حذف هذا الشيفت؟\n\n"
                + "سيتم حذف قواعد التأخير وأيام العمل المرتبطة به.",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        using var connection =
            Database.GetConnection();

        connection.Open();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            int shiftId =
                editingShiftId.Value;

            var rules =
                connection.CreateCommand();

            rules.Transaction =
                transaction;

            rules.CommandText = """
                DELETE FROM LateDeductionRules
                WHERE ShiftId = $id
            """;

            rules.Parameters.AddWithValue(
                "$id",
                shiftId);

            rules.ExecuteNonQuery();

            var days =
                connection.CreateCommand();

            days.Transaction =
                transaction;

            days.CommandText = """
                DELETE FROM ShiftWorkingDays
                WHERE ShiftId = $id
            """;

            days.Parameters.AddWithValue(
                "$id",
                shiftId);

            days.ExecuteNonQuery();

            var shift =
                connection.CreateCommand();

            shift.Transaction =
                transaction;

            shift.CommandText = """
                DELETE FROM Shifts
                WHERE Id = $id
            """;

            shift.Parameters.AddWithValue(
                "$id",
                shiftId);

            shift.ExecuteNonQuery();

            transaction.Commit();

            MessageBox.Show(
                "تم حذف الشيفت بنجاح",
                "نجاح",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadShifts();

            NewShift();
        }
        catch (Exception ex)
        {
            transaction.Rollback();

            MessageBox.Show(
                "حدث خطأ أثناء الحذف:\n\n"
                + ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // ==============================
    // Shift List Item
    // ==============================

    private class ShiftListItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string ShiftType { get; set; } = "";

        public string DisplayName
        {
            get
            {
                string type =
                    ShiftType == "Evening"
                        ? "مسائي"
                        : "صباحي";

                return $"{Name} - {type}";
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}