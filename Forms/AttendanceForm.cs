using HRSystem.Data;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Xml.Linq;

namespace HRSystem.Forms;

public class AttendanceForm : Form
{
    // ==============================
    // Design System (kept minimal on purpose)
    // ==============================

    private static readonly Color ColorPrimary = Color.FromArgb(37, 99, 235);
    private static readonly Color ColorPrimaryDark = Color.FromArgb(29, 78, 216);
    private static readonly Color ColorSuccess = Color.FromArgb(5, 150, 105);
    private static readonly Color ColorSuccessDark = Color.FromArgb(4, 120, 87);
    private static readonly Color ColorWarning = Color.FromArgb(202, 138, 4);
    private static readonly Color ColorWarningDark = Color.FromArgb(161, 98, 7);
    private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
    private static readonly Color ColorDangerDark = Color.FromArgb(185, 28, 28);
    private static readonly Color ColorMuted = Color.FromArgb(100, 116, 139);
    private static readonly Color ColorMutedDark = Color.FromArgb(71, 85, 105);
    private static readonly Color ColorDark = Color.FromArgb(28, 39, 58);
    private static readonly Color ColorBackground = Color.FromArgb(245, 247, 250);
    private static readonly Color ColorText = Color.FromArgb(28, 39, 58);
    private static readonly Color ColorTextMuted = Color.FromArgb(100, 110, 125);

    private static readonly Font FontTitle = new("Segoe UI", 16, FontStyle.Bold);
    private static readonly Font FontHint = new("Segoe UI", 9);
    private static readonly Font FontButton = new("Segoe UI", 9.5F, FontStyle.Bold);
    private static readonly Font FontLabel = new("Segoe UI", 9, FontStyle.Bold);
    private static readonly Font FontBody = new("Segoe UI", 9.5F);
    private static readonly Font FontSummary = new("Segoe UI", 9.5F, FontStyle.Bold);

    // ==============================
    // Controls
    // ==============================

    private readonly DataGridView grid = new();
    private readonly DateTimePicker dateFrom = new();
    private readonly DateTimePicker dateTo = new();
    private readonly TextBox employeeCodeBox = new();
    private readonly Label totalLabel = new();
    private readonly Label importedLabel = new();
    private readonly Button editButton = new();
    private readonly Button deleteAllButton = new();
    private readonly Panel summaryPanel = new();
    private readonly Label summaryLabel = new();
    private readonly CheckBox chkShowAllDays = new();

    private const string DbDateFormat = "yyyy-MM-dd HH:mm:ss";

    private int? selectedRowId = null;
    private int? selectedEmployeeId = null;
    private string selectedDate = "";
    private DataGridViewRow? selectedRow = null;
    private Form? editDialog = null;

    public AttendanceForm()
    {
        Text = "الحضور والانصراف";
        BackColor = ColorBackground;
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Dock = DockStyle.Fill;

        BuildUI();
        EnableGridDoubleBuffering();
        LoadEmployeeSuggestions();
        LoadAttendance();
    }

    // ==============================
    // Build UI
    // ==============================

    private void BuildUI()
    {
        SuspendLayout();

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 150,
            BackColor = Color.White,
            Padding = new Padding(20, 10, 20, 10)
        };

        var title = new Label
        {
            Text = "الحضور والانصراف",
            Location = new Point(20, 12),
            Size = new Size(400, 32),
            Font = FontTitle,
            ForeColor = ColorText,
            TextAlign = ContentAlignment.MiddleRight
        };

        header.Controls.Add(title);

        // ---- Toolbar row ----

        var toolbar = new FlowLayoutPanel
        {
            Location = new Point(20, 48),
            Size = new Size(1000, 40),
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        var importButton = CreateButton("📥 استيراد Excel", ColorSuccess, ColorSuccessDark);
        importButton.Margin = new Padding(0, 0, 10, 0);
        importButton.Click += (_, _) => ImportExcel();

        var refreshButton = CreateButton("🔄 تحديث", ColorMuted, ColorMutedDark);
        refreshButton.Margin = new Padding(0, 0, 10, 0);
        refreshButton.Click += (_, _) => LoadAttendance();

        editButton.Text = "✏️ تعديل";
        editButton.Width = 130;
        editButton.Height = 36;
        editButton.Margin = new Padding(0, 0, 10, 0);
        StyleButton(editButton, ColorWarning, ColorWarningDark);
        editButton.Enabled = false;
        editButton.Click += (_, _) => OpenEditDialog();

        deleteAllButton.Text = "🗑️ حذف الكل";
        deleteAllButton.Width = 125;
        deleteAllButton.Height = 36;
        StyleButton(deleteAllButton, ColorDanger, ColorDangerDark);
        deleteAllButton.Click += (_, _) => DeleteAllRecords();

        toolbar.Controls.Add(importButton);
        toolbar.Controls.Add(refreshButton);
        toolbar.Controls.Add(editButton);
        toolbar.Controls.Add(deleteAllButton);

        header.Controls.Add(toolbar);

        // ---- Filter row ----

        var filterRow = new FlowLayoutPanel
        {
            Location = new Point(20, 96),
            Size = new Size(1150, 40),
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        var fromLabel = CreateLabel("من");
        fromLabel.Margin = new Padding(0, 8, 4, 0);

        dateFrom.Format = DateTimePickerFormat.Short;
        dateFrom.Width = 120;
        dateFrom.Font = FontBody;
        dateFrom.Margin = new Padding(0, 2, 14, 0);
        dateFrom.Value = DateTime.Today.AddDays(-30);
        dateFrom.ValueChanged += (_, _) => LoadAttendance();

        var toLabel = CreateLabel("إلى");
        toLabel.Margin = new Padding(0, 8, 4, 0);

        dateTo.Format = DateTimePickerFormat.Short;
        dateTo.Width = 120;
        dateTo.Font = FontBody;
        dateTo.Margin = new Padding(0, 2, 14, 0);
        dateTo.Value = DateTime.Today;
        dateTo.ValueChanged += (_, _) => LoadAttendance();

        employeeCodeBox.Width = 240;
        employeeCodeBox.Height = 30;
        employeeCodeBox.Font = FontBody;
        employeeCodeBox.Margin = new Padding(0, 2, 14, 0);
        employeeCodeBox.PlaceholderText = "🔍 بحث بالكود أو الاسم";
        employeeCodeBox.TextChanged += (_, _) => ApplySearchFilter();

        chkShowAllDays.Text = "عرض كل الأيام";
        chkShowAllDays.AutoSize = true;
        chkShowAllDays.Font = FontBody;
        chkShowAllDays.Margin = new Padding(0, 8, 14, 0);
        chkShowAllDays.Checked = true;
        chkShowAllDays.CheckedChanged += (_, _) => LoadAttendance();

        var clearFilterButton = CreateButton("✖ مسح", ColorMuted, ColorMutedDark);
        clearFilterButton.Width = 90;
        clearFilterButton.Margin = new Padding(0, 0, 14, 0);
        clearFilterButton.Click += (_, _) =>
        {
            employeeCodeBox.Clear();
            dateFrom.Value = DateTime.Today.AddDays(-30);
            dateTo.Value = DateTime.Today;
            chkShowAllDays.Checked = true;
            LoadAttendance();
        };

        totalLabel.AutoSize = true;
        totalLabel.Font = FontLabel;
        totalLabel.ForeColor = ColorText;
        totalLabel.Margin = new Padding(0, 10, 0, 0);

        filterRow.Controls.Add(fromLabel);
        filterRow.Controls.Add(dateFrom);
        filterRow.Controls.Add(toLabel);
        filterRow.Controls.Add(dateTo);
        filterRow.Controls.Add(employeeCodeBox);
        filterRow.Controls.Add(chkShowAllDays);
        filterRow.Controls.Add(clearFilterButton);
        filterRow.Controls.Add(totalLabel);

        header.Controls.Add(filterRow);

        // ---- Summary bar (single lightweight line) ----

        summaryPanel.Dock = DockStyle.Bottom;
        summaryPanel.Height = 42;
        summaryPanel.BackColor = ColorDark;

        summaryLabel.Dock = DockStyle.Fill;
        summaryLabel.TextAlign = ContentAlignment.MiddleCenter;
        summaryLabel.Font = FontSummary;
        summaryLabel.ForeColor = Color.White;

        summaryPanel.Controls.Add(summaryLabel);

        // ---- Data grid ----

        grid.Dock = DockStyle.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoGenerateColumns = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.RowTemplate.Height = 36;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersDefaultCellStyle.BackColor = ColorDark;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = FontLabel;
        grid.DefaultCellStyle.Font = FontBody;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 242);
        grid.DefaultCellStyle.SelectionForeColor = ColorText;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
        grid.SelectionChanged += Grid_SelectionChanged;

        AddGridColumn("Id", "Id", 0);
        AddGridColumn("EmployeeId", "EmployeeId", 0);
        AddGridColumn("EmployeeCode", "الكود", 90);
        AddGridColumn("EmployeeName", "اسم الموظف", 170);
        AddGridColumn("Department", "القسم", 130);
        AddGridColumn("AttendanceDate", "التاريخ", 110);
        AddGridColumn("DayOfWeek", "اليوم", 80);
        AddGridColumn("CheckIn", "الحضور", 120);
        AddGridColumn("CheckOut", "الانصراف", 120);
        AddGridColumn("WorkTime", "ساعات العمل", 100);
        AddGridColumn("LateMinutes", "التأخير", 80);
        AddGridColumn("EarlyLeaveMinutes", "انصراف مبكر", 100);
        AddGridColumn("Deduction", "الخصم", 80);
        AddGridColumn("Status", "الحالة", 100);
        AddGridColumn("IsHoliday", "إجازة", 70);
        AddGridColumn("LeaveType", "نوع الإجازة", 110);
        AddGridColumn("Notes", "ملاحظات", 200);

        HideColumn("Id");
        HideColumn("EmployeeId");

        // ---- Bottom status ----

        var bottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            BackColor = Color.White
        };

        importedLabel.Dock = DockStyle.Right;
        importedLabel.Width = 550;
        importedLabel.TextAlign = ContentAlignment.MiddleRight;
        importedLabel.Font = FontHint;
        importedLabel.ForeColor = ColorTextMuted;

        bottom.Controls.Add(importedLabel);

        Controls.Add(grid);
        Controls.Add(summaryPanel);
        Controls.Add(bottom);
        Controls.Add(header);

        ResumeLayout();
    }

    private void EnableGridDoubleBuffering()
    {
        // Reduces flicker and speeds up rendering when many rows are added at once.
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            grid,
            new object[] { true });
    }

    private Button CreateButton(string text, Color backColor, Color hoverColor)
    {
        var button = new Button
        {
            Text = text,
            Width = 125,
            Height = 36,
            Font = FontButton
        };

        StyleButton(button, backColor, hoverColor);
        return button;
    }

    private void StyleButton(Button button, Color backColor, Color hoverColor)
    {
        button.ForeColor = Color.White;
        button.BackColor = backColor;
        button.FlatStyle = FlatStyle.Flat;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = hoverColor;
        button.FlatAppearance.MouseDownBackColor = hoverColor;
    }

    private Label CreateLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = FontLabel,
            ForeColor = ColorText
        };
    }

    private void AddGridColumn(string name, string header, int width)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = name,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private void HideColumn(string name)
    {
        var column = grid.Columns[name];
        if (column != null)
            column.Visible = false;
    }

    // ==============================
    // Selection
    // ==============================

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count > 0)
        {
            selectedRow = grid.SelectedRows[0];

            var idCell = selectedRow.Cells["Id"];
            var empIdCell = selectedRow.Cells["EmployeeId"];
            var dateCell = selectedRow.Cells["AttendanceDate"];

            selectedRowId = idCell.Value != null && int.TryParse(idCell.Value.ToString(), out int id)
                ? id
                : 0;

            selectedEmployeeId = empIdCell.Value != null && int.TryParse(empIdCell.Value.ToString(), out int empId)
                ? empId
                : (int?)null;

            selectedDate = dateCell.Value?.ToString() ?? "";

            editButton.Enabled = selectedEmployeeId.HasValue;

            editButton.Text = (selectedRowId ?? 0) > 0
                ? "✏️ تعديل"
                : "➕ تسجيل حضور";
        }
        else
        {
            selectedRowId = null;
            selectedEmployeeId = null;
            selectedDate = "";
            editButton.Enabled = false;
            editButton.Text = "✏️ تعديل";
        }
    }

    // ==============================
    // Search (client-side, instant)
    // ==============================

    private void ApplySearchFilter()
    {
        string query = employeeCodeBox.Text.Trim();

        grid.SuspendLayout();

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (string.IsNullOrEmpty(query))
            {
                row.Visible = true;
                continue;
            }

            string code = row.Cells["EmployeeCode"].Value?.ToString() ?? "";
            string name = row.Cells["EmployeeName"].Value?.ToString() ?? "";

            row.Visible =
                code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                name.Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        grid.ResumeLayout();

        UpdateVisibleCount();
    }

    private void UpdateVisibleCount()
    {
        int total = grid.Rows.Count;
        int visible = 0;

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.Visible)
                visible++;
        }

        totalLabel.Text = visible == total
            ? $"عدد السجلات: {total}"
            : $"الظاهر: {visible} من {total}";
    }

    // ==============================
    // Employee suggestions (for search autocomplete)
    // ==============================

    private void LoadEmployeeSuggestions()
    {
        try
        {
            var source = new AutoCompleteStringCollection();

            using var connection = Database.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Name, EmployeeCode FROM Employees ORDER BY Name";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                source.Add(reader.GetString(0));
                source.Add(reader.GetString(1));
            }

            employeeCodeBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            employeeCodeBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
            employeeCodeBox.AutoCompleteCustomSource = source;
        }
        catch
        {
            // Suggestions are a nice-to-have; ignore failures silently.
        }
    }

    // ==============================
    // Load Attendance
    // ==============================

    private void LoadAttendance()
    {
        try
        {
            DateTime fromDate = dateFrom.Value.Date;
            DateTime toDate = dateTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var connection = Database.GetConnection();
            connection.Open();

            // All employees (search filtering happens client-side, instantly)
            var employeeList = new List<(int Id, string Code, string Name, string Department, int? ShiftId)>();

            using var empCommand = connection.CreateCommand();
            empCommand.CommandText = """
            SELECT Id, EmployeeCode, Name, COALESCE(Department, '') AS Department, ShiftId
            FROM Employees
            """;

            using var empReader = empCommand.ExecuteReader();
            while (empReader.Read())
            {
                employeeList.Add((
                    empReader.GetInt32(0),
                    empReader.GetString(1),
                    empReader.GetString(2),
                    empReader.GetString(3),
                    empReader.IsDBNull(4) ? null : (int?)empReader.GetInt32(4)
                ));
            }

            if (employeeList.Count == 0)
            {
                grid.Rows.Clear();
                totalLabel.Text = "لا يوجد موظفين";
                UpdateSummary(0, 0, 0, 0, 0, 0, 0, 0);
                return;
            }

            // Existing attendance records in range
            var attendanceRecords = new Dictionary<(int EmployeeId, DateTime Date), AttendanceRecord>();

            using var attCommand = connection.CreateCommand();
            attCommand.CommandText = """
            SELECT
                d.Id, d.EmployeeId, d.AttendanceDate, d.CheckIn, d.CheckOut, d.WorkMinutes,
                d.LateMinutes, d.EarlyLeaveMinutes, d.Deduction, d.Status,
                COALESCE(d.Notes, '') AS Notes, d.IsManuallyEdited
            FROM AttendanceDaily d
            WHERE date(d.AttendanceDate) >= date($from)
              AND date(d.AttendanceDate) <= date($to)
            """;

            attCommand.Parameters.AddWithValue("$from", fromDate.ToString("yyyy-MM-dd"));
            attCommand.Parameters.AddWithValue("$to", toDate.ToString("yyyy-MM-dd"));

            using var attReader = attCommand.ExecuteReader();
            while (attReader.Read())
            {
                int empId = attReader.GetInt32(1);
                DateTime date = DateTime.Parse(attReader.GetString(2));

                attendanceRecords[(empId, date)] = new AttendanceRecord
                {
                    Id = attReader.GetInt32(0),
                    EmployeeId = empId,
                    AttendanceDate = date,
                    CheckIn = attReader.IsDBNull(3) ? null : attReader.GetString(3),
                    CheckOut = attReader.IsDBNull(4) ? null : attReader.GetString(4),
                    WorkMinutes = attReader.GetInt32(5),
                    LateMinutes = attReader.GetInt32(6),
                    EarlyLeaveMinutes = attReader.GetInt32(7),
                    Deduction = attReader.GetDouble(8),
                    Status = attReader.GetString(9),
                    Notes = attReader.GetString(10),
                    IsManuallyEdited = attReader.GetInt32(11) == 1
                };
            }

            int totalDays = (toDate - fromDate).Days + 1;
            var allDates = new List<DateTime>(totalDays);
            for (int i = 0; i < totalDays; i++)
                allDates.Add(fromDate.AddDays(i));

            var shiftWorkingDays = new Dictionary<int, HashSet<int>>();
            foreach (var emp in employeeList)
            {
                if (emp.ShiftId.HasValue && !shiftWorkingDays.ContainsKey(emp.ShiftId.Value))
                {
                    using var shiftCmd = connection.CreateCommand();
                    shiftCmd.CommandText = "SELECT DayOfWeek FROM ShiftWorkingDays WHERE ShiftId = $shiftId";
                    shiftCmd.Parameters.AddWithValue("$shiftId", emp.ShiftId.Value);

                    var days = new HashSet<int>();
                    using var shiftReader = shiftCmd.ExecuteReader();
                    while (shiftReader.Read())
                        days.Add(shiftReader.GetInt32(0));

                    shiftWorkingDays[emp.ShiftId.Value] = days;
                }
            }

            bool showAllDays = chkShowAllDays.Checked;
            var newRows = new List<DataGridViewRow>();

            int rowCount = 0;
            int totalWorkMinutes = 0;
            int presentDays = 0;
            int absentDays = 0;
            int lateDays = 0;
            int holidayDays = 0;
            int sickLeaveDays = 0;
            int annualLeaveDays = 0;

            foreach (var emp in employeeList)
            {
                foreach (var date in allDates)
                {
                    var key = (emp.Id, date);
                    bool hasRecord = attendanceRecords.TryGetValue(key, out var record);

                    string status = "Absent";
                    string notes = "";
                    string? checkIn = null;
                    string? checkOut = null;
                    int workMinutes = 0;
                    int lateMinutes = 0;
                    int earlyLeaveMinutes = 0;
                    double deduction = 0;
                    int recordId = 0;
                    bool isWeeklyHoliday = false;
                    string leaveType = "";

                    if (hasRecord && record != null)
                    {
                        status = record.Status;
                        notes = record.Notes;
                        checkIn = record.CheckIn;
                        checkOut = record.CheckOut;
                        workMinutes = record.WorkMinutes;
                        lateMinutes = record.LateMinutes;
                        earlyLeaveMinutes = record.EarlyLeaveMinutes;
                        deduction = record.Deduction;
                        recordId = record.Id;

                        if (notes.Contains("إجازة سنوية", StringComparison.OrdinalIgnoreCase))
                        {
                            leaveType = "إجازة سنوية";
                            annualLeaveDays++;
                        }
                        else if (notes.Contains("إجازة مرضية", StringComparison.OrdinalIgnoreCase))
                        {
                            leaveType = "إجازة مرضية";
                            sickLeaveDays++;
                        }
                        else if (notes.Contains("إجازة أسبوعية", StringComparison.OrdinalIgnoreCase))
                        {
                            isWeeklyHoliday = true;
                            leaveType = "إجازة أسبوعية";
                            holidayDays++;
                        }

                        if (status == "Absent" && !isWeeklyHoliday && string.IsNullOrEmpty(leaveType))
                        {
                            if (emp.ShiftId.HasValue && shiftWorkingDays.TryGetValue(emp.ShiftId.Value, out var workDays))
                            {
                                int dayOfWeek = (int)date.DayOfWeek;
                                if (!workDays.Contains(dayOfWeek))
                                {
                                    isWeeklyHoliday = true;
                                    leaveType = "إجازة أسبوعية";
                                    holidayDays++;
                                }
                                else
                                {
                                    absentDays++;
                                }
                            }
                            else
                            {
                                absentDays++;
                            }
                        }
                        else if (status == "Present" || status == "Late" || status == "Incomplete")
                        {
                            presentDays++;
                            if (status == "Late")
                                lateDays++;
                            totalWorkMinutes += workMinutes;
                        }
                    }
                    else
                    {
                        if (emp.ShiftId.HasValue && shiftWorkingDays.TryGetValue(emp.ShiftId.Value, out var workDays))
                        {
                            int dayOfWeek = (int)date.DayOfWeek;
                            if (!workDays.Contains(dayOfWeek))
                            {
                                isWeeklyHoliday = true;
                                leaveType = "إجازة أسبوعية";
                                holidayDays++;
                                status = "Absent";
                                notes = "إجازة أسبوعية";
                            }
                            else
                            {
                                absentDays++;
                                status = "Absent";
                                notes = "غياب";
                            }
                        }
                        else
                        {
                            absentDays++;
                            status = "Absent";
                            notes = "غياب";
                        }
                    }

                    // "عرض كل الأيام" مطفأ = نعرض بس الأيام اللي فيها بصمة فعلية (أسرع بكثير على مدى تاريخ كبير)
                    if (!showAllDays && !hasRecord)
                        continue;

                    string checkInStr = "";
                    string checkOutStr = "";
                    if (!string.IsNullOrEmpty(checkIn) && DateTime.TryParse(checkIn, out var ci))
                        checkInStr = ci.ToString("hh:mm:ss tt");
                    if (!string.IsNullOrEmpty(checkOut) && DateTime.TryParse(checkOut, out var co))
                        checkOutStr = co.ToString("hh:mm:ss tt");

                    string workTimeStr = FormatWorkTime(workMinutes);
                    string translatedStatus = TranslateStatus(status);

                    var row = new DataGridViewRow();
                    row.CreateCells(
                        grid,
                        recordId,
                        emp.Id,
                        emp.Code,
                        emp.Name,
                        emp.Department,
                        date.ToString("yyyy-MM-dd"),
                        date.ToString("dddd", new CultureInfo("ar-EG")),
                        checkInStr,
                        checkOutStr,
                        workTimeStr,
                        lateMinutes.ToString(),
                        earlyLeaveMinutes.ToString(),
                        deduction.ToString("0.##"),
                        translatedStatus,
                        isWeeklyHoliday ? "نعم" : "",
                        leaveType,
                        notes
                    );

                    newRows.Add(row);
                    rowCount++;
                }
            }

            grid.SuspendLayout();
            grid.Rows.Clear();
            grid.Rows.AddRange(newRows.ToArray());
            grid.ResumeLayout();

            UpdateSummary(rowCount, totalWorkMinutes, presentDays, absentDays, lateDays, holidayDays, sickLeaveDays, annualLeaveDays);

            editButton.Enabled = false;

            ApplySearchFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "تعذر تحميل بيانات الحضور والانصراف.\n\n" + ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void UpdateSummary(int totalRecords, int totalWorkMinutes, int presentDays, int absentDays,
        int lateDays, int holidayDays, int sickLeaveDays, int annualLeaveDays)
    {
        int totalHours = totalWorkMinutes / 60;
        int totalMinutes = totalWorkMinutes % 60;
        string hoursText = $"{totalHours}:{totalMinutes:D2}";

        summaryLabel.Text =
            $"الأيام: {totalRecords}   |   ساعات العمل: {hoursText}   |   حضور: {presentDays}   |   " +
            $"غياب: {absentDays}   |   تأخير: {lateDays}   |   إجازات أسبوعية: {holidayDays}   |   " +
            $"سنوية: {annualLeaveDays}   |   مرضية: {sickLeaveDays}";
    }

    private string TranslateStatus(string status)
    {
        return status switch
        {
            "Present" => "✅ حاضر",
            "Late" => "⏰ متأخر",
            "Incomplete" => "⚠️ بصمة ناقصة",
            "Absent" => "❌ غائب",
            _ => status
        };
    }

    private string FormatWorkTime(int minutes)
    {
        if (minutes <= 0)
            return "0:00";

        int hours = minutes / 60;
        int remaining = minutes % 60;
        return $"{hours}:{remaining:00}";
    }

    private void DeleteAllRecords()
    {
        var result = MessageBox.Show(
            "⚠️ هل أنت متأكد من حذف جميع سجلات الحضور والانصراف في النطاق المحدد؟\n\n" +
            "سيتم حذف جميع السجلات نهائياً ولا يمكن استعادتها.",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        try
        {
            using var connection = Database.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = """
            DELETE FROM AttendanceDaily
            WHERE date(AttendanceDate) >= date($from)
              AND date(AttendanceDate) <= date($to)
            """;

            command.Parameters.AddWithValue("$from", dateFrom.Value.Date.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$to", dateTo.Value.Date.ToString("yyyy-MM-dd"));

            int deletedCount = command.ExecuteNonQuery();

            transaction.Commit();

            MessageBox.Show(
                $"✅ تم حذف {deletedCount} سجل بنجاح.",
                "تم الحذف",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadAttendance();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "❌ فشل حذف السجلات.\n\n" + ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // Open Edit Dialog — supports editing an existing record
    // AND creating one for an absence day (no record yet)
    // =========================================================

    private void OpenEditDialog()
    {
        if (selectedEmployeeId == null)
        {
            MessageBox.Show("يرجى اختيار سجل للتعديل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int recordId = selectedRowId ?? 0;

        try
        {
            using var connection = Database.GetConnection();
            connection.Open();

            int employeeId;
            string employeeCode;
            string employeeName;
            string attendanceDate;
            string? checkIn = null;
            string? checkOut = null;
            string status = "Absent";
            string notes = "";

            if (recordId > 0)
            {
                using var command = connection.CreateCommand();
                command.CommandText = """
                SELECT
                    d.Id, d.EmployeeId, e.EmployeeCode, e.Name AS EmployeeName,
                    d.AttendanceDate, d.CheckIn, d.CheckOut, d.Status, d.Notes
                FROM AttendanceDaily d
                INNER JOIN Employees e ON e.Id = d.EmployeeId
                WHERE d.Id = $id
                """;
                command.Parameters.AddWithValue("$id", recordId);

                using var reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("لم يتم العثور على السجل.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                employeeId = Convert.ToInt32(reader["EmployeeId"]);
                employeeCode = reader["EmployeeCode"]?.ToString() ?? "";
                employeeName = reader["EmployeeName"]?.ToString() ?? "";
                attendanceDate = reader["AttendanceDate"]?.ToString() ?? "";
                checkIn = reader["CheckIn"]?.ToString();
                checkOut = reader["CheckOut"]?.ToString();
                status = reader["Status"]?.ToString() ?? "Absent";
                notes = reader["Notes"]?.ToString() ?? "";
            }
            else
            {
                // Absence day with no AttendanceDaily record yet — we'll create one.
                employeeId = selectedEmployeeId.Value;
                attendanceDate = selectedDate;

                using var command = connection.CreateCommand();
                command.CommandText = "SELECT EmployeeCode, Name FROM Employees WHERE Id = $id";
                command.Parameters.AddWithValue("$id", employeeId);

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    employeeCode = reader.GetString(0);
                    employeeName = reader.GetString(1);
                }
                else
                {
                    employeeCode = "";
                    employeeName = "";
                }
            }

            editDialog = new Form
            {
                Text = recordId > 0
                    ? $"✏️ تعديل حضور - {employeeName} ({employeeCode})"
                    : $"➕ تسجيل حضور ليوم غياب - {employeeName} ({employeeCode}) - {attendanceDate}",
                Size = new Size(650, 480),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true,
                BackColor = ColorBackground
            };

            int y = 20;

            var statusLabel = new Label
            {
                Text = "الحالة:",
                Location = new Point(500, y),
                Size = new Size(100, 30),
                Font = FontBody,
                TextAlign = ContentAlignment.MiddleRight
            };

            var statusCombo = new ComboBox
            {
                Location = new Point(350, y),
                Size = new Size(140, 30),
                Font = FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            statusCombo.Items.AddRange(new object[] { "Present", "Late", "Incomplete", "Absent" });
            statusCombo.SelectedItem = status;

            y += 45;

            var checkInLabel = new Label
            {
                Text = "وقت الحضور:",
                Location = new Point(500, y),
                Size = new Size(100, 30),
                Font = FontBody,
                TextAlign = ContentAlignment.MiddleRight
            };

            var checkInPicker = new DateTimePicker
            {
                Location = new Point(350, y),
                Size = new Size(140, 30),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            checkInPicker.Value = !string.IsNullOrEmpty(checkIn) && DateTime.TryParse(checkIn, out var ci)
                ? ci
                : DateTime.Now.Date;

            y += 45;

            var checkOutLabel = new Label
            {
                Text = "وقت الانصراف:",
                Location = new Point(500, y),
                Size = new Size(100, 30),
                Font = FontBody,
                TextAlign = ContentAlignment.MiddleRight
            };

            var checkOutPicker = new DateTimePicker
            {
                Location = new Point(350, y),
                Size = new Size(140, 30),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            checkOutPicker.Value = !string.IsNullOrEmpty(checkOut) && DateTime.TryParse(checkOut, out var co)
                ? co
                : DateTime.Now.Date;

            y += 45;

            var leaveLabel = new Label
            {
                Text = "نوع الإجازة:",
                Location = new Point(500, y),
                Size = new Size(100, 30),
                Font = FontBody,
                TextAlign = ContentAlignment.MiddleRight
            };

            var leaveCombo = new ComboBox
            {
                Location = new Point(350, y),
                Size = new Size(140, 30),
                Font = FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            leaveCombo.Items.AddRange(new object[] { "لا يوجد", "إجازة سنوية", "إجازة مرضية" });

            if (notes.Contains("إجازة سنوية", StringComparison.OrdinalIgnoreCase))
                leaveCombo.SelectedItem = "إجازة سنوية";
            else if (notes.Contains("إجازة مرضية", StringComparison.OrdinalIgnoreCase))
                leaveCombo.SelectedItem = "إجازة مرضية";
            else
                leaveCombo.SelectedItem = "لا يوجد";

            y += 45;

            var notesLabel = new Label
            {
                Text = "ملاحظات:",
                Location = new Point(500, y),
                Size = new Size(100, 30),
                Font = FontBody,
                TextAlign = ContentAlignment.MiddleRight
            };

            var notesTextBox = new TextBox
            {
                Location = new Point(100, y),
                Size = new Size(390, 30),
                Font = FontBody,
                Text = notes
            };

            y += 55;

            var balanceLabel = new Label
            {
                Location = new Point(100, y),
                Size = new Size(460, 25),
                Font = FontHint,
                ForeColor = ColorText,
                TextAlign = ContentAlignment.MiddleRight
            };

            double annualLeaveBalance = 0;
            using (var balanceCommand = connection.CreateCommand())
            {
                balanceCommand.CommandText = "SELECT AnnualLeaveBalance FROM Employees WHERE Id = $employeeId";
                balanceCommand.Parameters.AddWithValue("$employeeId", employeeId);
                var result = balanceCommand.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    annualLeaveBalance = Convert.ToDouble(result);
            }

            balanceLabel.Text = $"رصيد الإجازات السنوية: {annualLeaveBalance} يوم";

            y += 40;

            var saveButton = new Button
            {
                Text = "💾 حفظ",
                Location = new Point(250, y),
                Size = new Size(120, 40),
                Font = FontButton
            };
            StyleButton(saveButton, ColorSuccess, ColorSuccessDark);

            var cancelButton = new Button
            {
                Text = "❌ إلغاء",
                Location = new Point(380, y),
                Size = new Size(120, 40),
                Font = FontButton
            };
            StyleButton(cancelButton, ColorMuted, ColorMutedDark);

            saveButton.Click += (_, _) =>
            {
                try
                {
                    string selectedStatus = statusCombo.SelectedItem?.ToString() ?? "Absent";
                    string selectedLeave = leaveCombo.SelectedItem?.ToString() ?? "لا يوجد";

                    string newNotes = notesTextBox.Text.Trim();
                    newNotes = newNotes.Replace("إجازة سنوية", "").Replace("إجازة مرضية", "").Trim();

                    bool isAnnualLeave = selectedLeave == "إجازة سنوية";
                    bool isSickLeave = selectedLeave == "إجازة مرضية";

                    if (isAnnualLeave || isSickLeave)
                    {
                        if (isAnnualLeave && annualLeaveBalance < 1)
                        {
                            MessageBox.Show("رصيد الإجازات السنوية غير كافٍ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (!string.IsNullOrEmpty(newNotes))
                            newNotes += " - ";
                        newNotes += selectedLeave;
                    }

                    bool hasCheckIn = DateTime.TryParse(
                        attendanceDate + " " + checkInPicker.Value.ToString("HH:mm:ss"),
                        out var ciFull);

                    bool hasCheckOut = DateTime.TryParse(
                        attendanceDate + " " + checkOutPicker.Value.ToString("HH:mm:ss"),
                        out var coFull);

                    string? checkInFull = hasCheckIn ? ciFull.ToString(DbDateFormat) : null;
                    string? checkOutFull = hasCheckOut ? coFull.ToString(DbDateFormat) : null;

                    using var tx = connection.BeginTransaction();

                    if (recordId > 0)
                    {
                        using var updateCommand = connection.CreateCommand();
                        updateCommand.Transaction = tx;

                        updateCommand.CommandText = """
                        UPDATE AttendanceDaily
                        SET
                            CheckIn = $checkIn,
                            CheckOut = $checkOut,
                            Status = $status,
                            Notes = $notes,
                            IsManuallyEdited = 1,
                            UpdatedAt = $updatedAt
                        WHERE Id = $id
                        """;

                        updateCommand.Parameters.AddWithValue("$checkIn", (object?)checkInFull ?? DBNull.Value);
                        updateCommand.Parameters.AddWithValue("$checkOut", (object?)checkOutFull ?? DBNull.Value);
                        updateCommand.Parameters.AddWithValue("$status", selectedStatus);
                        updateCommand.Parameters.AddWithValue("$notes", newNotes);
                        updateCommand.Parameters.AddWithValue("$updatedAt", DateTime.Now.ToString(DbDateFormat));
                        updateCommand.Parameters.AddWithValue("$id", recordId);

                        updateCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        int workMinutes = 0;
                        if (hasCheckIn && hasCheckOut && coFull >= ciFull)
                            workMinutes = (int)Math.Round((coFull - ciFull).TotalMinutes);

                        using var insertCommand = connection.CreateCommand();
                        insertCommand.Transaction = tx;

                        insertCommand.CommandText = """
                        INSERT INTO AttendanceDaily
                        (EmployeeId, AttendanceDate, CheckIn, CheckOut, WorkMinutes, LateMinutes, EarlyLeaveMinutes,
                         Deduction, Status, Notes, IsManuallyEdited, CreatedAt, UpdatedAt)
                        VALUES
                        ($employeeId, $date, $checkIn, $checkOut, $workMinutes, 0, 0, 0, $status, $notes, 1, $createdAt, $updatedAt)
                        ON CONFLICT(EmployeeId, AttendanceDate)
                        DO UPDATE SET
                            CheckIn = excluded.CheckIn,
                            CheckOut = excluded.CheckOut,
                            WorkMinutes = excluded.WorkMinutes,
                            Status = excluded.Status,
                            Notes = excluded.Notes,
                            IsManuallyEdited = 1,
                            UpdatedAt = excluded.UpdatedAt
                        """;

                        var now = DateTime.Now.ToString(DbDateFormat);

                        insertCommand.Parameters.AddWithValue("$employeeId", employeeId);
                        insertCommand.Parameters.AddWithValue("$date", attendanceDate);
                        insertCommand.Parameters.AddWithValue("$checkIn", (object?)checkInFull ?? DBNull.Value);
                        insertCommand.Parameters.AddWithValue("$checkOut", (object?)checkOutFull ?? DBNull.Value);
                        insertCommand.Parameters.AddWithValue("$workMinutes", workMinutes);
                        insertCommand.Parameters.AddWithValue("$status", selectedStatus);
                        insertCommand.Parameters.AddWithValue("$notes", newNotes);
                        insertCommand.Parameters.AddWithValue("$createdAt", now);
                        insertCommand.Parameters.AddWithValue("$updatedAt", now);

                        insertCommand.ExecuteNonQuery();
                    }

                    if (isAnnualLeave)
                    {
                        using var balanceUpdate = connection.CreateCommand();
                        balanceUpdate.Transaction = tx;
                        balanceUpdate.CommandText = """
                        UPDATE Employees
                        SET AnnualLeaveBalance = AnnualLeaveBalance - 1
                        WHERE Id = $employeeId AND AnnualLeaveBalance > 0
                        """;
                        balanceUpdate.Parameters.AddWithValue("$employeeId", employeeId);
                        balanceUpdate.ExecuteNonQuery();
                    }

                    tx.Commit();

                    MessageBox.Show("✅ تم حفظ التعديلات بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    editDialog.Close();
                    LoadAttendance();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ فشل حفظ التعديلات.\n\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            cancelButton.Click += (_, _) => editDialog.Close();

            editDialog.Controls.Add(statusLabel);
            editDialog.Controls.Add(statusCombo);
            editDialog.Controls.Add(checkInLabel);
            editDialog.Controls.Add(checkInPicker);
            editDialog.Controls.Add(checkOutLabel);
            editDialog.Controls.Add(checkOutPicker);
            editDialog.Controls.Add(leaveLabel);
            editDialog.Controls.Add(leaveCombo);
            editDialog.Controls.Add(notesLabel);
            editDialog.Controls.Add(notesTextBox);
            editDialog.Controls.Add(balanceLabel);
            editDialog.Controls.Add(saveButton);
            editDialog.Controls.Add(cancelButton);

            editDialog.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show("❌ فشل فتح نافذة التعديل.\n\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // Import Excel
    // =========================================================

    private void ImportExcel()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "اختيار ملف الحضور والانصراف",
            Filter = "Excel Files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var extension = Path.GetExtension(dialog.FileName).ToLowerInvariant();
            List<AttendanceImportRow> rows;

            if (extension == ".xlsx")
                rows = ReadXlsx(dialog.FileName);
            else
                rows = ReadDelimitedFile(dialog.FileName);

            if (rows.Count == 0)
            {
                MessageBox.Show("لم يتم العثور على صفوف تحتوي على No. و Date/Time.", "استيراد",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = ImportRows(rows, dialog.FileName);
            LoadAttendance();

            MessageBox.Show(
                "✅ تم الاستيراد بنجاح.\n\n" +
                $"📊 عدد الصفوف المقروءة: {result.Read}\n" +
                $"✅ تمت إضافتها: {result.Inserted}\n" +
                $"⚠️ تم تجاهلها (كود الموظف غير موجود): {result.UnknownEmployee}\n" +
                $"⚠️ تم تجاهلها (تاريخ/وقت غير صالح): {result.InvalidDate}\n" +
                $"⚠️ تم تجاهلها (مكررة): {result.Duplicate}\n" +
                $"📥 البصمات الخام المخزنة: {result.RawInserted}",
                "استيراد الحضور",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            importedLabel.Text = $"📁 آخر ملف: {Path.GetFileName(dialog.FileName)} | ✅ تمت إضافة {result.Inserted} صف.";
        }
        catch (Exception ex)
        {
            MessageBox.Show("❌ فشل استيراد الملف.\n\n" + ex.Message, "خطأ في الاستيراد",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private ImportResult ImportRows(List<AttendanceImportRow> rows, string sourceFile)
    {
        using var connection = Database.GetConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        var result = new ImportResult { Read = rows.Count };
        var employees = LoadEmployeesForImport(connection, transaction);
        var touchedDates = new HashSet<(int EmployeeId, DateTime Date)>();
        var seenRaw = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in rows)
        {
            if (!TryParseAttendanceDate(row.DateTimeValue, out var dateTime))
            {
                result.InvalidDate++;
                continue;
            }

            string employeeCode = NormalizeEmployeeCode(row.EmployeeCode);
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                result.UnknownEmployee++;
                continue;
            }

            if (!employees.TryGetValue(employeeCode, out var employee))
            {
                result.UnknownEmployee++;
                continue;
            }

            string rawKey = employee.Id + "|" + dateTime.ToString("yyyy-MM-dd HH:mm:ss");
            if (!seenRaw.Add(rawKey))
            {
                result.Duplicate++;
                continue;
            }

            InsertRawAttendance(connection, transaction, employee, dateTime, sourceFile);
            result.RawInserted++;
            touchedDates.Add((employee.Id, dateTime.Date));
            result.Inserted++;
        }

        foreach (var item in touchedDates)
        {
            RebuildDailyAttendance(connection, transaction, item.EmployeeId, item.Date);
        }

        transaction.Commit();
        return result;
    }

    private Dictionary<string, EmployeeInfo> LoadEmployeesForImport(
        Microsoft.Data.Sqlite.SqliteConnection connection,
        Microsoft.Data.Sqlite.SqliteTransaction transaction)
    {
        var result = new Dictionary<string, EmployeeInfo>(StringComparer.OrdinalIgnoreCase);

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
        SELECT Id, EmployeeCode, Name, COALESCE(Department, '') AS Department, ShiftId
        FROM Employees
        """;

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            string code = NormalizeEmployeeCode(reader["EmployeeCode"]?.ToString());
            if (string.IsNullOrWhiteSpace(code))
                continue;

            result[code] = new EmployeeInfo
            {
                Id = Convert.ToInt32(reader["Id"]),
                EmployeeCode = code,
                Name = reader["Name"]?.ToString() ?? "",
                Department = reader["Department"]?.ToString() ?? "",
                ShiftId = reader["ShiftId"] == DBNull.Value ? null : Convert.ToInt32(reader["ShiftId"])
            };
        }

        return result;
    }

    private void InsertRawAttendance(
        Microsoft.Data.Sqlite.SqliteConnection connection,
        Microsoft.Data.Sqlite.SqliteTransaction transaction,
        EmployeeInfo employee,
        DateTime dateTime,
        string sourceFile)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
        INSERT INTO AttendanceRecords
        (EmployeeId, EmployeeCode, Department, EmployeeName, AttendanceDateTime, ImportedAt, SourceFile)
        VALUES ($employeeId, $employeeCode, $department, $employeeName, $dateTime, $importedAt, $sourceFile)
        """;

        command.Parameters.AddWithValue("$employeeId", employee.Id);
        command.Parameters.AddWithValue("$employeeCode", employee.EmployeeCode);
        command.Parameters.AddWithValue("$department", employee.Department);
        command.Parameters.AddWithValue("$employeeName", employee.Name);
        command.Parameters.AddWithValue("$dateTime", dateTime.ToString(DbDateFormat));
        command.Parameters.AddWithValue("$importedAt", DateTime.Now.ToString(DbDateFormat));
        command.Parameters.AddWithValue("$sourceFile", Path.GetFileName(sourceFile));

        command.ExecuteNonQuery();
    }

    private void RebuildDailyAttendance(
        Microsoft.Data.Sqlite.SqliteConnection connection,
        Microsoft.Data.Sqlite.SqliteTransaction transaction,
        int employeeId,
        DateTime date)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
        SELECT AttendanceDateTime
        FROM AttendanceRecords
        WHERE EmployeeId = $employeeId
          AND date(AttendanceDateTime) = date($date)
        ORDER BY AttendanceDateTime ASC
        """;

        command.Parameters.AddWithValue("$employeeId", employeeId);
        command.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd"));

        var punches = new List<DateTime>();

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                if (TryParseAttendanceDate(reader["AttendanceDateTime"]?.ToString(), out var dt))
                    punches.Add(dt);
            }
        }

        if (punches.Count == 0)
        {
            bool isHoliday = CheckIfWeeklyHoliday(date.ToString("yyyy-MM-dd"), employeeId, connection, transaction);
            if (isHoliday)
            {
                UpsertDaily(connection, transaction, employeeId, date, null, null, 0, 0, 0, 0,
                    "Absent", "إجازة أسبوعية");
            }
            return;
        }

        var checkIn = punches.First();
        var checkOut = punches.Count > 1 ? punches.Last() : (DateTime?)null;

        int workMinutes = 0;
        if (checkOut.HasValue && checkOut.Value >= checkIn)
        {
            workMinutes = (int)Math.Round((checkOut.Value - checkIn).TotalMinutes);
        }

        int lateMinutes;
        int earlyLeaveMinutes;
        double deduction;

        string status = checkOut.HasValue ? "Present" : "Incomplete";
        string notes = checkOut.HasValue ? "" : "يوجد حضور بدون بصمة انصراف.";

        CalculateShiftRules(connection, transaction, employeeId, date, checkIn, checkOut,
            out lateMinutes, out earlyLeaveMinutes, out deduction);

        if (lateMinutes > 0 && checkOut.HasValue)
            status = "Late";

        bool isWeeklyHoliday = CheckIfWeeklyHoliday(date.ToString("yyyy-MM-dd"), employeeId, connection, transaction);
        if (isWeeklyHoliday)
        {
            status = "Absent";
            notes = "إجازة أسبوعية";
        }

        UpsertDaily(connection, transaction, employeeId, date, checkIn, checkOut,
            workMinutes, lateMinutes, earlyLeaveMinutes, deduction, status, notes);
    }

    private bool CheckIfWeeklyHoliday(string dateString, int employeeId,
        Microsoft.Data.Sqlite.SqliteConnection connection,
        Microsoft.Data.Sqlite.SqliteTransaction? transaction = null)
    {
        try
        {
            if (!DateTime.TryParse(dateString, out var date))
                return false;

            int dayOfWeek = (int)date.DayOfWeek;

            using var shiftCommand = connection.CreateCommand();
            if (transaction != null)
                shiftCommand.Transaction = transaction;

            shiftCommand.CommandText = """
            SELECT e.ShiftId
            FROM Employees e
            WHERE e.Id = $id
            """;
            shiftCommand.Parameters.AddWithValue("$id", employeeId);

            var shiftId = shiftCommand.ExecuteScalar();
            if (shiftId == null || shiftId == DBNull.Value)
                return false;

            using var workingDayCommand = connection.CreateCommand();
            if (transaction != null)
                workingDayCommand.Transaction = transaction;

            workingDayCommand.CommandText = """
            SELECT COUNT(*)
            FROM ShiftWorkingDays
            WHERE ShiftId = $shiftId AND DayOfWeek = $dayOfWeek
            """;
            workingDayCommand.Parameters.AddWithValue("$shiftId", Convert.ToInt32(shiftId));
            workingDayCommand.Parameters.AddWithValue("$dayOfWeek", dayOfWeek);

            int count = Convert.ToInt32(workingDayCommand.ExecuteScalar());
            return count == 0;
        }
        catch
        {
            return false;
        }
    }

    private void CalculateShiftRules(
        Microsoft.Data.Sqlite.SqliteConnection connection,
        Microsoft.Data.Sqlite.SqliteTransaction transaction,
        int employeeId,
        DateTime date,
        DateTime checkIn,
        DateTime? checkOut,
        out int lateMinutes,
        out int earlyLeaveMinutes,
        out double deduction)
    {
        lateMinutes = 0;
        earlyLeaveMinutes = 0;
        deduction = 0;

        int? shiftId = null;

        using (var employeeCommand = connection.CreateCommand())
        {
            employeeCommand.Transaction = transaction;
            employeeCommand.CommandText = "SELECT ShiftId FROM Employees WHERE Id = $id";
            employeeCommand.Parameters.AddWithValue("$id", employeeId);

            var value = employeeCommand.ExecuteScalar();
            if (value != null && value != DBNull.Value)
                shiftId = Convert.ToInt32(value);
        }

        if (!shiftId.HasValue)
            return;

        string? startTime = null;
        string? endTime = null;

        using (var shiftCommand = connection.CreateCommand())
        {
            shiftCommand.Transaction = transaction;
            shiftCommand.CommandText = "SELECT StartTime, EndTime FROM Shifts WHERE Id = $id";
            shiftCommand.Parameters.AddWithValue("$id", shiftId.Value);

            using var reader = shiftCommand.ExecuteReader();
            if (!reader.Read())
                return;

            startTime = reader["StartTime"]?.ToString();
            endTime = reader["EndTime"]?.ToString();
        }

        if (!TimeSpan.TryParse(startTime, out var shiftStart))
            return;

        if (!TimeSpan.TryParse(endTime, out var shiftEnd))
            return;

        var scheduledIn = date.Date.Add(shiftStart);
        var scheduledOut = date.Date.Add(shiftEnd);

        if (checkIn > scheduledIn)
        {
            lateMinutes = (int)Math.Round((checkIn - scheduledIn).TotalMinutes);
        }

        if (checkOut.HasValue && checkOut.Value < scheduledOut)
        {
            earlyLeaveMinutes = (int)Math.Round((scheduledOut - checkOut.Value).TotalMinutes);
        }

        if (lateMinutes > 0)
        {
            using var ruleCommand = connection.CreateCommand();
            ruleCommand.Transaction = transaction;

            ruleCommand.CommandText = """
            SELECT
                DeductionType,
                DeductionValue
            FROM LateDeductionRules
            WHERE ShiftId = $shiftId
              AND time($checkInTime) >= time(FromTime)
              AND time($checkInTime) <= time(ToTime)
            ORDER BY DeductionValue DESC
            LIMIT 1
            """;

            ruleCommand.Parameters.AddWithValue("$shiftId", shiftId.Value);
            ruleCommand.Parameters.AddWithValue("$checkInTime", checkIn.TimeOfDay.ToString(@"hh\:mm\:ss"));

            using var reader = ruleCommand.ExecuteReader();

            if (reader.Read())
            {
                string type = reader["DeductionType"]?.ToString() ?? "";
                double value = Convert.ToDouble(reader["DeductionValue"]);

                if (type.Equals("Minutes", StringComparison.OrdinalIgnoreCase))
                {
                    deduction = value;
                }
                else if (type.Equals("QuarterDay", StringComparison.OrdinalIgnoreCase))
                {
                    deduction = value * 0.25;
                }
                else if (type.Equals("HalfDay", StringComparison.OrdinalIgnoreCase))
                {
                    deduction = value * 0.5;
                }
                else if (type.Equals("FullDay", StringComparison.OrdinalIgnoreCase))
                {
                    deduction = value;
                }
                else
                {
                    deduction = value;
                }
            }
        }
    }

    private void UpsertDaily(
        Microsoft.Data.Sqlite.SqliteConnection connection,
        Microsoft.Data.Sqlite.SqliteTransaction transaction,
        int employeeId,
        DateTime date,
        DateTime? checkIn,
        DateTime? checkOut,
        int workMinutes,
        int lateMinutes,
        int earlyLeaveMinutes,
        double deduction,
        string status,
        string notes)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;

        command.CommandText = """
        INSERT INTO AttendanceDaily
        (EmployeeId, AttendanceDate, CheckIn, CheckOut, WorkMinutes, LateMinutes, EarlyLeaveMinutes,
         Deduction, Status, Notes, IsManuallyEdited, CreatedAt, UpdatedAt)
        VALUES
        ($employeeId, $date, $checkIn, $checkOut, $workMinutes, $lateMinutes, $earlyLeaveMinutes,
         $deduction, $status, $notes, 0, $createdAt, $updatedAt)
        ON CONFLICT(EmployeeId, AttendanceDate)
        DO UPDATE SET
            CheckIn = excluded.CheckIn,
            CheckOut = excluded.CheckOut,
            WorkMinutes = excluded.WorkMinutes,
            LateMinutes = excluded.LateMinutes,
            EarlyLeaveMinutes = excluded.EarlyLeaveMinutes,
            Deduction = excluded.Deduction,
            Status = excluded.Status,
            Notes = excluded.Notes,
            UpdatedAt = excluded.UpdatedAt
        WHERE AttendanceDaily.IsManuallyEdited = 0;
        """;

        var now = DateTime.Now.ToString(DbDateFormat);

        command.Parameters.AddWithValue("$employeeId", employeeId);
        command.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$checkIn", checkIn.HasValue ? checkIn.Value.ToString(DbDateFormat) : DBNull.Value);
        command.Parameters.AddWithValue("$checkOut", checkOut.HasValue ? checkOut.Value.ToString(DbDateFormat) : DBNull.Value);
        command.Parameters.AddWithValue("$workMinutes", workMinutes);
        command.Parameters.AddWithValue("$lateMinutes", lateMinutes);
        command.Parameters.AddWithValue("$earlyLeaveMinutes", earlyLeaveMinutes);
        command.Parameters.AddWithValue("$deduction", deduction);
        command.Parameters.AddWithValue("$status", status);
        command.Parameters.AddWithValue("$notes", notes);
        command.Parameters.AddWithValue("$createdAt", now);
        command.Parameters.AddWithValue("$updatedAt", now);

        command.ExecuteNonQuery();
    }

    // Excel reading methods
    private List<AttendanceImportRow> ReadXlsx(string filePath)
    {
        using var archive = ZipFile.OpenRead(filePath);
        var sharedStrings = ReadSharedStrings(archive);
        var workbook = ReadXml(archive, "xl/workbook.xml");
        var rels = ReadXml(archive, "xl/_rels/workbook.xml.rels");

        var ns = (XNamespace)"http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var relNs = (XNamespace)"http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        var firstSheet = workbook.Descendants(ns + "sheet").FirstOrDefault();
        if (firstSheet == null)
            throw new InvalidOperationException("ملف Excel لا يحتوي على Sheet.");

        string relationshipId = (string?)firstSheet.Attribute(relNs + "id") ?? "";
        string? target = rels.Descendants()
            .Where(x => (string?)x.Attribute("Id") == relationshipId)
            .Select(x => (string?)x.Attribute("Target"))
            .FirstOrDefault();

        if (string.IsNullOrWhiteSpace(target))
            throw new InvalidOperationException("تعذر تحديد ورقة Excel.");

        target = target.Replace('\\', '/');
        if (!target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
            target = "xl/" + target.TrimStart('/');

        if (!archive.Entries.Any(x => x.FullName.Equals(target, StringComparison.OrdinalIgnoreCase)))
            target = "xl/" + target.TrimStart('/');

        var worksheet = ReadXml(archive, target);
        var sheetData = worksheet.Descendants(ns + "sheetData").FirstOrDefault();

        if (sheetData == null)
            return new List<AttendanceImportRow>();

        var rows = sheetData.Elements(ns + "row").ToList();
        if (rows.Count == 0)
            return new List<AttendanceImportRow>();

        var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var firstRowValues = ReadXlsxRow(rows[0], sharedStrings, ns);

        foreach (var pair in firstRowValues)
        {
            string header = NormalizeHeader(pair.Value);
            if (header == "NO." || header == "NO")
                headerMap["No"] = pair.Key;
            else if (header == "DATE/TIME" || header == "DATETIME" || header == "DATE TIME")
                headerMap["DateTime"] = pair.Key;
        }

        if (!headerMap.ContainsKey("No") || !headerMap.ContainsKey("DateTime"))
            throw new InvalidOperationException("يجب أن يحتوي الملف على العمودين No. و Date/Time.");

        var result = new List<AttendanceImportRow>();
        for (int i = 1; i < rows.Count; i++)
        {
            var values = ReadXlsxRow(rows[i], sharedStrings, ns);
            values.TryGetValue(headerMap["No"], out var code);
            values.TryGetValue(headerMap["DateTime"], out var dateTime);

            if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(dateTime))
                continue;

            result.Add(new AttendanceImportRow { EmployeeCode = code ?? "", DateTimeValue = dateTime ?? "" });
        }

        return result;
    }

    private List<string> ReadSharedStrings(ZipArchive archive)
    {
        var entry = archive.Entries.FirstOrDefault(
            x => x.FullName.Equals("xl/sharedStrings.xml", StringComparison.OrdinalIgnoreCase));

        if (entry == null)
            return new List<string>();

        var doc = XDocument.Load(entry.Open());
        var ns = (XNamespace)"http://schemas.openxmlformats.org/spreadsheetml/2006/main";

        return doc.Descendants(ns + "si")
            .Select(x => string.Concat(x.Descendants(ns + "t").Select(t => t.Value)))
            .ToList();
    }

    private Dictionary<int, string> ReadXlsxRow(XElement row, List<string> sharedStrings, XNamespace ns)
    {
        var result = new Dictionary<int, string>();

        foreach (var cell in row.Elements(ns + "c"))
        {
            string reference = (string?)cell.Attribute("r") ?? "";
            int columnIndex = GetColumnIndex(reference);
            string type = (string?)cell.Attribute("t") ?? "";
            string value = "";

            if (type == "inlineStr")
            {
                value = string.Concat(cell.Descendants(ns + "t").Select(x => x.Value));
            }
            else
            {
                string raw = cell.Element(ns + "v")?.Value ?? "";
                if (type == "s" && int.TryParse(raw, out var index) && index >= 0 && index < sharedStrings.Count)
                    value = sharedStrings[index];
                else
                    value = raw;
            }

            result[columnIndex] = value;
        }

        return result;
    }

    private XDocument ReadXml(ZipArchive archive, string entryName)
    {
        var entry = archive.Entries.FirstOrDefault(
            x => x.FullName.Equals(entryName, StringComparison.OrdinalIgnoreCase));

        if (entry == null)
            throw new InvalidOperationException($"ملف Excel الداخلي غير موجود: {entryName}");

        using var stream = entry.Open();
        return XDocument.Load(stream);
    }

    private int GetColumnIndex(string reference)
    {
        int result = 0;
        foreach (char c in reference)
        {
            if (!char.IsLetter(c))
                break;
            result = result * 26 + (char.ToUpperInvariant(c) - 'A' + 1);
        }
        return Math.Max(0, result - 1);
    }

    private List<AttendanceImportRow> ReadDelimitedFile(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
            return new List<AttendanceImportRow>();

        char delimiter = DetectDelimiter(lines[0]);
        var headers = SplitDelimitedLine(lines[0], delimiter);

        int noIndex = FindHeaderIndex(headers, "NO.", "NO");
        int dateTimeIndex = FindHeaderIndex(headers, "DATE/TIME", "DATETIME", "DATE TIME");

        if (noIndex < 0 || dateTimeIndex < 0)
            throw new InvalidOperationException("يجب أن يحتوي الملف على العمودين No. و Date/Time.");

        var result = new List<AttendanceImportRow>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            var values = SplitDelimitedLine(lines[i], delimiter);
            string code = noIndex < values.Count ? values[noIndex] : "";
            string dateTime = dateTimeIndex < values.Count ? values[dateTimeIndex] : "";

            result.Add(new AttendanceImportRow { EmployeeCode = code, DateTimeValue = dateTime });
        }

        return result;
    }

    private char DetectDelimiter(string line)
    {
        int tabs = line.Count(c => c == '\t');
        int commas = line.Count(c => c == ',');
        int semicolons = line.Count(c => c == ';');

        if (tabs >= commas && tabs >= semicolons)
            return '\t';
        if (semicolons > commas)
            return ';';
        return ',';
    }

    private List<string> SplitDelimitedLine(string line, char delimiter)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        bool quoted = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                    continue;
                }
                quoted = !quoted;
                continue;
            }

            if (c == delimiter && !quoted)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
                continue;
            }

            current.Append(c);
        }

        result.Add(current.ToString().Trim());
        return result;
    }

    private int FindHeaderIndex(List<string> headers, params string[] accepted)
    {
        for (int i = 0; i < headers.Count; i++)
        {
            string normalized = NormalizeHeader(headers[i]);
            if (accepted.Any(x => normalized.Equals(NormalizeHeader(x), StringComparison.OrdinalIgnoreCase)))
                return i;
        }
        return -1;
    }

    private string NormalizeHeader(string? value)
    {
        return (value ?? "")
            .Trim()
            .Trim('\uFEFF')
            .ToUpperInvariant()
            .Replace(" ", "")
            .Replace("_", "");
    }

    private string NormalizeEmployeeCode(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "";

        string text = value.Trim();

        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
        {
            if (number == decimal.Truncate(number))
                return decimal.Truncate(number).ToString(CultureInfo.InvariantCulture);
        }

        return text;
    }

    private bool TryParseAttendanceDate(string? value, out DateTime dateTime)
    {
        dateTime = default;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        string text = value.Trim();

        string[] formats =
        {
            "M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt", "MM/dd/yyyy h:mm:ss tt", "MM/dd/yyyy h:mm tt",
            "d/M/yyyy h:mm:ss tt", "d/M/yyyy h:mm tt", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm",
            "M/d/yyyy H:mm:ss", "M/d/yyyy H:mm"
        };

        if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces, out dateTime))
            return true;

        if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dateTime))
            return true;

        if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var serial))
        {
            try
            {
                dateTime = DateTime.FromOADate(serial);
                return true;
            }
            catch { return false; }
        }

        return false;
    }

    private sealed class AttendanceImportRow
    {
        public string EmployeeCode { get; set; } = "";
        public string DateTimeValue { get; set; } = "";
    }

    private sealed class EmployeeInfo
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; } = "";
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";
        public int? ShiftId { get; set; }
    }

    private sealed class ImportResult
    {
        public int Read { get; set; }
        public int Inserted { get; set; }
        public int RawInserted { get; set; }
        public int UnknownEmployee { get; set; }
        public int InvalidDate { get; set; }
        public int Duplicate { get; set; }
    }

    private sealed class AttendanceRecord
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public int WorkMinutes { get; set; }
        public int LateMinutes { get; set; }
        public int EarlyLeaveMinutes { get; set; }
        public double Deduction { get; set; }
        public string Status { get; set; } = "Absent";
        public string Notes { get; set; } = "";
        public bool IsManuallyEdited { get; set; }
    }
}