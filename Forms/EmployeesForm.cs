using HRSystem.Data;
using Microsoft.Data.Sqlite;
using System.Data;

namespace HRSystem.Forms;

public class EmployeesForm : Form
{
    // =========================================================
    // Main Controls
    // =========================================================

    private DataGridView grid = new();

    private TextBox txtSearch = new();
    private Button btnClearSearch = new();

    // Employee Information
    private TextBox txtCode = new();
    private TextBox txtName = new();
    private TextBox txtJobTitle = new();
    private TextBox txtDepartment = new();

    private ComboBox cmbShift = new();
    private ComboBox cmbStatus = new();

    private DateTimePicker dtHireDate = new();

    // Leave
    private NumericUpDown numAnnualLeave = new();

    // Salary
    private NumericUpDown numBasicSalary = new();
    private NumericUpDown numIncentive = new();
    private NumericUpDown numTransportation = new();
    private NumericUpDown numMeal = new();
    private NumericUpDown numExpatriation = new();
    private NumericUpDown numBelonging = new();
    private NumericUpDown numOtherAllowances = new();

    // Insurance
    private NumericUpDown numMedicalInsurance = new();
    private NumericUpDown numSocialInsurance = new();

    // Gross Salary - MANUAL
    private NumericUpDown numGrossSalary = new();

    // Buttons
    private Button btnSave = new();
    private Button btnNew = new();
    private Button btnArchive = new();
    private Button btnDelete = new();

    // Scroll
    private Panel scrollPanel = new();
    private Panel contentPanel = new();

    // Status
    private Label lblFormMode = new();
    private Label lblEmployeeCount = new();

    private int? editingEmployeeId = null;

    // =========================================================
    // Constructor
    // =========================================================

    public EmployeesForm()
    {
        Text = "إدارة الموظفين";

        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;

        WindowState = FormWindowState.Maximized;

        MinimumSize = new Size(1100, 700);

        BackColor = Color.FromArgb(244, 247, 251);

        StartPosition = FormStartPosition.CenterScreen;

        BuildUI();

        // مهم:
        // تحميل الـ ComboBoxes أولاً
        // قبل NewEmployee()
        LoadStatus();
        LoadShifts();

        LoadEmployees();

        NewEmployee();
    }

    // =========================================================
    // Build UI
    // =========================================================

    private void BuildUI()
    {
        SuspendLayout();

        Controls.Clear();

        // =====================================================
        // Main Header
        // =====================================================

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.White,
            Padding = new Padding(28, 15, 28, 12)
        };

        Controls.Add(headerPanel);

        // Header title
        var title = new Label
        {
            Text = "إدارة الموظفين",
            AutoSize = true,
            Location = new Point(28, 12),
            Font = new Font(
                "Segoe UI",
                21,
                FontStyle.Bold),
            ForeColor = Color.FromArgb(28, 39, 57)
        };

        headerPanel.Controls.Add(title);

        // Subtitle
        var subtitle = new Label
        {
            Text = "إضافة وتعديل وإدارة بيانات الموظفين والمرتبات",
            AutoSize = true,
            Location = new Point(30, 49),
            Font = new Font(
                "Segoe UI",
                9),
            ForeColor = Color.FromArgb(110, 120, 135)
        };

        headerPanel.Controls.Add(subtitle);

        // =====================================================
        // Search Area
        // =====================================================

        var searchContainer = new Panel
        {
            Width = 430,
            Height = 48,
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right,
            BackColor = Color.FromArgb(247, 249, 252),
            Location = new Point(
                Math.Max(
                    500,
                    ClientSize.Width - 470),
                22)
        };

        headerPanel.Controls.Add(searchContainer);

        // Search icon / label
        var searchLabel = new Label
        {
            Text = "بحث",
            AutoSize = true,
            Location = new Point(10, 5),
            Font = new Font(
                "Segoe UI",
                8,
                FontStyle.Bold),
            ForeColor = Color.FromArgb(90, 105, 125)
        };

        searchContainer.Controls.Add(searchLabel);

        txtSearch = new TextBox
        {
            Location = new Point(10, 21),
            Width = 325,
            Height = 25,
            BorderStyle = BorderStyle.None,
            Font = new Font(
                "Segoe UI",
                10),
            PlaceholderText = "كود الموظف أو اسم الموظف..."
        };

        txtSearch.TextChanged += TxtSearch_TextChanged;

        searchContainer.Controls.Add(txtSearch);

        // Clear search
        btnClearSearch = new Button
        {
            Text = "×",
            Location = new Point(345, 11),
            Width = 35,
            Height = 30,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance =
            {
                BorderSize = 0
            },
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(100, 110, 125),
            Font = new Font(
                "Segoe UI",
                14,
                FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        btnClearSearch.Click += (_, _) =>
        {
            txtSearch.Clear();
            txtSearch.Focus();
        };

        searchContainer.Controls.Add(btnClearSearch);

        // =====================================================
        // Scroll Panel
        // =====================================================

        scrollPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.FromArgb(244, 247, 251),
            Padding = new Padding(20, 20, 20, 20)
        };

        Controls.Add(scrollPanel);

        // Make header remain above scroll panel
        Controls.SetChildIndex(
            headerPanel,
            0);

        // =====================================================
        // Content Panel
        // =====================================================

        contentPanel = new Panel
        {
            Location = new Point(20, 20),
            Size = new Size(
                Math.Max(
                    1050,
                    ClientSize.Width - 60),
                1180),
            BackColor = Color.Transparent
        };

        scrollPanel.Controls.Add(contentPanel);

        // =====================================================
        // Employee Information Card
        // =====================================================

        var employeeCard = CreateCard(
            "بيانات الموظف",
            "المعلومات الأساسية الخاصة بالموظف",
            new Point(0, 0),
            new Size(1050, 270));

        contentPanel.Controls.Add(employeeCard);

        // Employee Code
        AddField(
            employeeCard,
            "كود الموظف",
            txtCode,
            25,
            72,
            220);

        // Name
        AddField(
            employeeCard,
            "اسم الموظف",
            txtName,
            270,
            72,
            300);

        // Job
        AddField(
            employeeCard,
            "الوظيفة",
            txtJobTitle,
            595,
            72,
            200);

        // Department
        AddField(
            employeeCard,
            "القسم",
            txtDepartment,
            820,
            72,
            200);

        // Shift
        AddComboField(
            employeeCard,
            "الشيفت",
            cmbShift,
            25,
            152,
            280);

        // Hire date
        AddDateField(
            employeeCard,
            "تاريخ التعيين",
            dtHireDate,
            330,
            152,
            220);

        // Status
        AddComboField(
            employeeCard,
            "حالة الموظف",
            cmbStatus,
            575,
            152,
            220);

        // Mode label
        lblFormMode = new Label
        {
            Text = "موظف جديد",
            AutoSize = true,
            Location = new Point(
                820,
                160),
            Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Bold),
            ForeColor = Color.FromArgb(
                25,
                135,
                84)
        };

        employeeCard.Controls.Add(lblFormMode);

        // =====================================================
        // Leave Card
        // =====================================================

        var leaveCard = CreateCard(
            "الإجازات",
            "رصيد الإجازات السنوية",
            new Point(0, 290),
            new Size(330, 210));

        contentPanel.Controls.Add(leaveCard);

        AddNumericField(
            leaveCard,
            "رصيد الإجازة السنوية",
            numAnnualLeave,
            25,
            72,
            270,
            365);

        var leaveHint = new Label
        {
            Text =
                "عدد الأيام السنوية المستحقة للموظف.\n" +
                "يمكن تعديل الرصيد حسب سياسة الشركة.",
            Location = new Point(
                25,
                135),
            Width = 280,
            Height = 45,
            ForeColor = Color.FromArgb(
                120,
                130,
                145),
            Font = new Font(
                "Segoe UI",
                8)
        };

        leaveCard.Controls.Add(leaveHint);

        // =====================================================
        // Insurance Card
        // =====================================================

        var insuranceCard = CreateCard(
            "التأمينات والخصومات",
            "الخصومات الشهرية الخاصة بالموظف",
            new Point(350, 290),
            new Size(330, 210));

        contentPanel.Controls.Add(insuranceCard);

        AddNumericField(
            insuranceCard,
            "خصم التأمين الطبي",
            numMedicalInsurance,
            25,
            72,
            130);

        AddNumericField(
            insuranceCard,
            "خصم التأمين الاجتماعي",
            numSocialInsurance,
            175,
            72,
            130);

        var insuranceHint = new Label
        {
            Text =
                "القيم يتم حفظها كما تم إدخالها\n" +
                "ولا يتم حسابها تلقائيًا.",
            Location = new Point(
                25,
                135),
            Width = 280,
            Height = 45,
            ForeColor = Color.FromArgb(
                120,
                130,
                145),
            Font = new Font(
                "Segoe UI",
                8)
        };

        insuranceCard.Controls.Add(insuranceHint);

        // =====================================================
        // Salary Card
        // =====================================================

        var salaryCard = CreateCard(
            "بيانات المرتب والبدلات",
            "تفاصيل الراتب الأساسي والإجمالي والبدلات",
            new Point(700, 290),
            new Size(350, 440));

        contentPanel.Controls.Add(salaryCard);

        AddNumericField(
            salaryCard,
            "الراتب الأساسي",
            numBasicSalary,
            25,
            72,
            140);

        AddNumericField(
            salaryCard,
            "الراتب الإجمالي",
            numGrossSalary,
            180,
            72,
            140);

        AddNumericField(
            salaryCard,
            "الحافز",
            numIncentive,
            25,
            145,
            140);

        AddNumericField(
            salaryCard,
            "بدل انتقال",
            numTransportation,
            180,
            145,
            140);

        AddNumericField(
            salaryCard,
            "بدل وجبة",
            numMeal,
            25,
            218,
            140);

        AddNumericField(
            salaryCard,
            "بدل اغتراب",
            numExpatriation,
            180,
            218,
            140);

        AddNumericField(
            salaryCard,
            "بدل انتماء",
            numBelonging,
            25,
            291,
            140);

        AddNumericField(
            salaryCard,
            "بدلات أخرى",
            numOtherAllowances,
            180,
            291,
            140);

        var grossHint = new Label
        {
            Text =
                "ملاحظة\n" +
                "الراتب الإجمالي يتم إدخاله يدويًا\n" +
                "ولا يتم حسابه تلقائيًا.",
            Location = new Point(
                25,
                355),
            Width = 295,
            Height = 65,
            ForeColor = Color.FromArgb(
                80,
                95,
                115),
            Font = new Font(
                "Segoe UI",
                8,
                FontStyle.Bold)
        };

        salaryCard.Controls.Add(grossHint);

        // =====================================================
        // Buttons Area
        // =====================================================

        var buttonsCard = CreateCard(
            "إجراءات الموظف",
            "إدارة سجل الموظف",
            new Point(0, 520),
            new Size(680, 210));

        contentPanel.Controls.Add(buttonsCard);

        // New
        btnNew = CreateButton(
            "موظف جديد",
            25,
            78,
            140,
            48);

        btnNew.Click +=
            (_, _) => NewEmployee();

        buttonsCard.Controls.Add(btnNew);

        // Save
        btnSave = CreateButton(
            "حفظ الموظف",
            180,
            78,
            150,
            48);

        btnSave.BackColor =
            Color.FromArgb(
                25,
                135,
                84);

        btnSave.ForeColor = Color.White;

        btnSave.FlatAppearance.BorderSize = 0;

        btnSave.Click += SaveEmployee;

        buttonsCard.Controls.Add(btnSave);

        // Archive
        btnArchive = CreateButton(
            "أرشفة الموظف",
            345,
            78,
            145,
            48);

        btnArchive.BackColor =
            Color.FromArgb(
                255,
                193,
                7);

        btnArchive.ForeColor =
            Color.FromArgb(
                45,
                45,
                45);

        btnArchive.FlatAppearance.BorderSize = 0;

        btnArchive.Click +=
            ArchiveEmployee;

        buttonsCard.Controls.Add(btnArchive);

        // Delete
        btnDelete = CreateButton(
            "حذف نهائي",
            505,
            78,
            130,
            48);

        btnDelete.BackColor =
            Color.FromArgb(
                220,
                53,
                69);

        btnDelete.ForeColor =
            Color.White;

        btnDelete.FlatAppearance.BorderSize = 0;

        btnDelete.Click +=
            DeleteEmployee;

        buttonsCard.Controls.Add(btnDelete);

        // =====================================================
        // Employees List Card
        // =====================================================

        var listCard = CreateCard(
            "قائمة الموظفين",
            "اضغط مرتين على الموظف لفتح بياناته وتعديلها",
            new Point(0, 750),
            new Size(1050, 390));

        contentPanel.Controls.Add(listCard);

        // Employee count
        lblEmployeeCount = new Label
        {
            Text = "0 موظف",
            AutoSize = true,
            Location = new Point(
                900,
                18),
            Font = new Font(
                "Segoe UI",
                9,
                FontStyle.Bold),
            ForeColor = Color.FromArgb(
                80,
                95,
                115)
        };

        listCard.Controls.Add(lblEmployeeCount);

        // Grid
        grid = new DataGridView
        {
            Location = new Point(
                20,
                70),
            Size = new Size(
                1010,
                295),

            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right,

            BackgroundColor = Color.White,

            BorderStyle = BorderStyle.None,

            ReadOnly = true,

            AllowUserToAddRows = false,

            AllowUserToDeleteRows = false,

            AllowUserToResizeRows = false,

            SelectionMode =
                DataGridViewSelectionMode.FullRowSelect,

            MultiSelect = false,

            AutoGenerateColumns = false,

            RowHeadersVisible = false,

            EnableHeadersVisualStyles = false,

            AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None,

            RowTemplate =
            {
                Height = 38
            }
        };

        grid.ColumnHeadersDefaultCellStyle =
            new DataGridViewCellStyle
            {
                BackColor =
                    Color.FromArgb(
                        31,
                        41,
                        55),

                ForeColor = Color.White,

                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold),

                Alignment =
                    DataGridViewContentAlignment.MiddleCenter,

                SelectionBackColor =
                    Color.FromArgb(
                        31,
                        41,
                        55),

                SelectionForeColor =
                    Color.White
            };

        grid.DefaultCellStyle =
            new DataGridViewCellStyle
            {
                Font = new Font(
                    "Segoe UI",
                    9),

                Alignment =
                    DataGridViewContentAlignment.MiddleCenter,

                SelectionBackColor =
                    Color.FromArgb(
                        225,
                        235,
                        248),

                SelectionForeColor =
                    Color.FromArgb(
                        30,
                        40,
                        55),

                BackColor = Color.White,

                Padding = new Padding(
                    5,
                    0,
                    5,
                    0)
            };

        grid.AlternatingRowsDefaultCellStyle =
            new DataGridViewCellStyle
            {
                BackColor =
                    Color.FromArgb(
                        249,
                        250,
                        252)
            };

        grid.CellBorderStyle =
            DataGridViewCellBorderStyle.SingleHorizontal;

        grid.GridColor =
            Color.FromArgb(
                230,
                234,
                240);

        grid.CellDoubleClick +=
            GridCellDoubleClick;

        CreateGridColumns();

        listCard.Controls.Add(grid);

        // =====================================================
        // Resize
        // =====================================================

        Resize += (_, _) =>
        {
            UpdateResponsiveLayout();
        };

        UpdateResponsiveLayout();

        ResumeLayout();
    }

    // =========================================================
    // Responsive Layout
    // =========================================================

    private void UpdateResponsiveLayout()
    {
        if (contentPanel == null ||
            scrollPanel == null)
            return;

        int width =
            Math.Max(
                1050,
                scrollPanel.ClientSize.Width - 45);

        contentPanel.Width = width;

        // Header search
        foreach (Control control in Controls)
        {
            if (control is Panel panel &&
                panel.Dock == DockStyle.Top)
            {
                foreach (Control child in panel.Controls)
                {
                    if (child is Panel search &&
                        search.Width == 430)
                    {
                        search.Left =
                            Math.Max(
                                450,
                                panel.ClientSize.Width - 470);
                    }
                }
            }
        }

        // Main cards
        foreach (Control control in contentPanel.Controls)
        {
            if (control is Panel card &&
                card.Tag is string &&
                card.Tag.ToString() == "full-width-card")
            {
                card.Width =
                    contentPanel.Width;
            }
        }

        // Employee card
        var employeeCard =
            contentPanel.Controls
                .OfType<Panel>()
                .FirstOrDefault(p =>
                    p.Tag?.ToString() ==
                    "employee-card");

        if (employeeCard != null)
        {
            employeeCard.Width =
                contentPanel.Width;
        }

        // List card
        var listCard =
            contentPanel.Controls
                .OfType<Panel>()
                .FirstOrDefault(p =>
                    p.Tag?.ToString() ==
                    "list-card");

        if (listCard != null)
        {
            listCard.Width =
                contentPanel.Width;

            if (grid != null)
            {
                grid.Width =
                    Math.Max(
                        500,
                        listCard.ClientSize.Width - 40);
            }

            if (lblEmployeeCount != null)
            {
                lblEmployeeCount.Left =
                    Math.Max(
                        700,
                        listCard.ClientSize.Width - 150);
            }
        }

        // Salary card
        var salaryCard =
            contentPanel.Controls
                .OfType<Panel>()
                .FirstOrDefault(p =>
                    p.Tag?.ToString() ==
                    "salary-card");

        // Content height
        contentPanel.Height = 1180;
    }

    // =========================================================
    // Create Card
    // =========================================================

    private Panel CreateCard(
        string title,
        string subtitle,
        Point location,
        Size size)
    {
        var panel = new Panel
        {
            Location = location,
            Size = size,

            BackColor = Color.White,

            BorderStyle =
                BorderStyle.None,

            Padding = new Padding(
                20,
                15,
                20,
                15)
        };

        // Add simple shadow-like border
        panel.Paint += (_, e) =>
        {
            using var pen =
                new Pen(
                    Color.FromArgb(
                        225,
                        230,
                        237));

            e.Graphics.DrawRectangle(
                pen,
                0,
                0,
                panel.Width - 1,
                panel.Height - 1);
        };

        var titleLabel = new Label
        {
            Text = title,
            Location = new Point(
                20,
                13),
            AutoSize = true,
            Font = new Font(
                "Segoe UI",
                13,
                FontStyle.Bold),
            ForeColor =
                Color.FromArgb(
                    31,
                    41,
                    55)
        };

        panel.Controls.Add(titleLabel);

        var subtitleLabel = new Label
        {
            Text = subtitle,
            Location = new Point(
                22,
                39),
            AutoSize = true,
            Font = new Font(
                "Segoe UI",
                8),
            ForeColor =
                Color.FromArgb(
                    130,
                    140,
                    155)
        };

        panel.Controls.Add(subtitleLabel);

        return panel;
    }

    // =========================================================
    // Text Field
    // =========================================================

    private void AddField(
        Panel parent,
        string labelText,
        Control control,
        int x,
        int y,
        int width)
    {
        var label = new Label
        {
            Text = labelText,

            Location =
                new Point(
                    x,
                    y),

            Width = width,

            Height = 22,

            Font =
                new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold),

            ForeColor =
                Color.FromArgb(
                    75,
                    85,
                    100)
        };

        parent.Controls.Add(label);

        control.Location =
            new Point(
                x,
                y + 25);

        control.Width = width;

        control.Height = 34;

        if (control is TextBox textBox)
        {
            textBox.BorderStyle =
                BorderStyle.FixedSingle;

            textBox.Font =
                new Font(
                    "Segoe UI",
                    10);

            textBox.BackColor =
                Color.FromArgb(
                    252,
                    253,
                    255);
        }

        parent.Controls.Add(control);
    }

    // =========================================================
    // Combo Field
    // =========================================================

    private void AddComboField(
        Panel parent,
        string labelText,
        ComboBox control,
        int x,
        int y,
        int width)
    {
        AddField(
            parent,
            labelText,
            control,
            x,
            y,
            width);

        control.DropDownStyle =
            ComboBoxStyle.DropDownList;

        control.FlatStyle =
            FlatStyle.Flat;

        control.Font =
            new Font(
                "Segoe UI",
                9);

        control.BackColor =
            Color.White;
    }

    // =========================================================
    // Date Field
    // =========================================================

    private void AddDateField(
        Panel parent,
        string labelText,
        DateTimePicker control,
        int x,
        int y,
        int width)
    {
        AddField(
            parent,
            labelText,
            control,
            x,
            y,
            width);

        control.Format =
            DateTimePickerFormat.Short;

        control.Font =
            new Font(
                "Segoe UI",
                9);

        control.CalendarFont =
            new Font(
                "Segoe UI",
                9);
    }

    // =========================================================
    // Numeric Field
    // =========================================================

    private void AddNumericField(
        Panel parent,
        string labelText,
        NumericUpDown control,
        int x,
        int y,
        int width,
        decimal maximum = 100000000)
    {
        var label = new Label
        {
            Text = labelText,

            Location =
                new Point(
                    x,
                    y),

            Width = width,

            Height = 22,

            Font =
                new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold),

            ForeColor =
                Color.FromArgb(
                    75,
                    85,
                    100)
        };

        parent.Controls.Add(label);

        control.Location =
            new Point(
                x,
                y + 25);

        control.Width = width;

        control.Height = 34;

        control.DecimalPlaces = 2;

        control.Minimum = 0;

        control.Maximum = maximum;

        control.ThousandsSeparator = true;

        control.Font =
            new Font(
                "Segoe UI",
                9);

        parent.Controls.Add(control);
    }

    // =========================================================
    // Button
    // =========================================================

    private Button CreateButton(
        string text,
        int x,
        int y,
        int width,
        int height)
    {
        var button = new Button
        {
            Text = text,

            Location =
                new Point(
                    x,
                    y),

            Width = width,

            Height = height,

            Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold),

            FlatStyle =
                FlatStyle.Flat,

            Cursor =
                Cursors.Hand,

            BackColor =
                Color.White,

            ForeColor =
                Color.FromArgb(
                    45,
                    55,
                    70)
        };

        button.FlatAppearance.BorderColor =
            Color.FromArgb(
                220,
                225,
                232);

        button.FlatAppearance.BorderSize =
            1;

        button.MouseEnter += (_, _) =>
        {
            if (button == btnSave)
                return;

            button.BackColor =
                Color.FromArgb(
                    240,
                    243,
                    248);
        };

        button.MouseLeave += (_, _) =>
        {
            if (button == btnSave)
                return;

            if (button == btnArchive)
            {
                button.BackColor =
                    Color.FromArgb(
                        255,
                        193,
                        7);

                return;
            }

            if (button == btnDelete)
            {
                button.BackColor =
                    Color.FromArgb(
                        220,
                        53,
                        69);

                return;
            }

            button.BackColor =
                Color.White;
        };

        return button;
    }

    // =========================================================
    // Search
    // =========================================================

    private void TxtSearch_TextChanged(
        object? sender,
        EventArgs e)
    {
        string search =
            txtSearch.Text.Trim();

        LoadEmployees(search);
    }

    // =========================================================
    // Grid Columns
    // =========================================================

    private void CreateGridColumns()
    {
        grid.Columns.Clear();

        grid.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                Visible = false
            });

        AddGridColumn(
            "الكود",
            "EmployeeCode",
            100);

        AddGridColumn(
            "اسم الموظف",
            "Name",
            220);

        AddGridColumn(
            "الوظيفة",
            "JobTitle",
            150);

        AddGridColumn(
            "القسم",
            "Department",
            130);

        AddGridColumn(
            "الشيفت",
            "ShiftName",
            140);

        AddGridColumn(
            "الأساسي",
            "BasicSalary",
            120);

        AddGridColumn(
            "الإجمالي",
            "GrossSalary",
            120);

        AddGridColumn(
            "الإجازة السنوية",
            "AnnualLeaveBalance",
            120);

        AddGridColumn(
            "الحالة",
            "Status",
            130);
    }

    private void AddGridColumn(
        string header,
        string property,
        int width)
    {
        grid.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                HeaderText = header,

                DataPropertyName =
                    property,

                Width = width,

                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            });
    }

    // =========================================================
    // Load Status
    // =========================================================

    private void LoadStatus()
    {
        cmbStatus.Items.Clear();

        cmbStatus.Items.Add(
            new StatusItem
            {
                Value = "Active",
                Name = "على رأس العمل"
            });

        cmbStatus.Items.Add(
            new StatusItem
            {
                Value = "Suspended",
                Name = "موقوف"
            });

        cmbStatus.Items.Add(
            new StatusItem
            {
                Value = "Archived",
                Name = "مؤرشف"
            });

        cmbStatus.DisplayMember =
            "Name";

        cmbStatus.ValueMember =
            "Value";

        SetComboIndexSafe(
            cmbStatus,
            0);
    }

    // =========================================================
    // Load Shifts
    // =========================================================

    private void LoadShifts()
    {
        cmbShift.Items.Clear();

        cmbShift.Items.Add(
            new ShiftItem
            {
                Id = null,
                Name = "بدون شيفت"
            });

        try
        {
            using var connection =
                Database.GetConnection();

            connection.Open();

            using var command =
                connection.CreateCommand();

            command.CommandText = """
                SELECT
                    Id,
                    Name,
                    ShiftType
                FROM Shifts
                ORDER BY Name
            """;

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                int id =
                    reader.GetInt32(0);

                string name =
                    reader.IsDBNull(1)
                        ? ""
                        : reader.GetString(1);

                string type =
                    reader.IsDBNull(2)
                        ? ""
                        : reader.GetString(2);

                string typeName =
                    type.Equals(
                        "Evening",
                        StringComparison.OrdinalIgnoreCase)
                        ? "مسائي"
                        : "صباحي";

                cmbShift.Items.Add(
                    new ShiftItem
                    {
                        Id = id,

                        Name =
                            $"{name} - {typeName}"
                    });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "تعذر تحميل الشيفتات.\n\n" +
                ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        cmbShift.DisplayMember =
            "Name";

        SetComboIndexSafe(
            cmbShift,
            0);
    }

    // =========================================================
    // Load Employees
    // =========================================================

    private void LoadEmployees(
        string search = "")
    {
        var table =
            new DataTable();

        try
        {
            using var connection =
                Database.GetConnection();

            connection.Open();

            using var command =
                connection.CreateCommand();

            // البحث هنا فقط:
            // 1- EmployeeCode
            // 2- Name
            command.CommandText = """
                SELECT
                    e.Id,
                    e.EmployeeCode,
                    e.Name,
                    e.JobTitle,

                    COALESCE(
                        e.Department,
                        ''
                    ) AS Department,

                    COALESCE(
                        s.Name,
                        'بدون شيفت'
                    ) AS ShiftName,

                    e.BasicSalary,
                    e.GrossSalary,

                    e.AnnualLeaveBalance,

                    CASE
                        WHEN e.Status = 'Active'
                            THEN 'على رأس العمل'

                        WHEN e.Status = 'Suspended'
                            THEN 'موقوف'

                        WHEN e.Status = 'Archived'
                            THEN 'مؤرشف'

                        ELSE e.Status
                    END AS Status

                FROM Employees e

                LEFT JOIN Shifts s
                    ON e.ShiftId = s.Id

                WHERE
                    $search = ''
                    OR e.EmployeeCode LIKE $pattern
                    OR e.Name LIKE $pattern

                ORDER BY e.Id DESC
            """;

            command.Parameters.AddWithValue(
                "$search",
                search);

            command.Parameters.AddWithValue(
                "$pattern",
                $"%{search}%");

            using var reader =
                command.ExecuteReader();

            table.Load(reader);

            grid.DataSource =
                table;

            UpdateEmployeeCount(
                table.Rows.Count);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "تعذر تحميل الموظفين.\n\n" +
                ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // Employee Count
    // =========================================================

    private void UpdateEmployeeCount(
        int count)
    {
        if (lblEmployeeCount == null)
            return;

        lblEmployeeCount.Text =
            count == 1
                ? "موظف واحد"
                : $"{count} موظف";
    }

    // =========================================================
    // Save Employee
    // =========================================================

    private void SaveEmployee(
        object? sender,
        EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(
            txtCode.Text))
        {
            ShowWarning(
                "من فضلك أدخل كود الموظف.");

            txtCode.Focus();

            return;
        }

        if (string.IsNullOrWhiteSpace(
            txtName.Text))
        {
            ShowWarning(
                "من فضلك أدخل اسم الموظف.");

            txtName.Focus();

            return;
        }

        if (string.IsNullOrWhiteSpace(
            txtJobTitle.Text))
        {
            ShowWarning(
                "من فضلك أدخل الوظيفة.");

            txtJobTitle.Focus();

            return;
        }

        int? shiftId = null;

        if (cmbShift.SelectedItem
            is ShiftItem shift &&
            shift.Id.HasValue)
        {
            shiftId =
                shift.Id.Value;
        }

        string status =
            GetSelectedStatus();

        using var connection =
            Database.GetConnection();

        connection.Open();

        try
        {
            if (editingEmployeeId.HasValue)
            {
                UpdateEmployee(
                    connection,
                    shiftId,
                    status);
            }
            else
            {
                InsertEmployee(
                    connection,
                    shiftId,
                    status);
            }

            bool wasEditing =
                editingEmployeeId.HasValue;

            MessageBox.Show(
                wasEditing
                    ? "تم تعديل بيانات الموظف بنجاح."
                    : "تم إنشاء الموظف بنجاح.",
                "تم الحفظ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadEmployees();

            NewEmployee();
        }
        catch (SqliteException ex)
            when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show(
                "كود الموظف موجود بالفعل.\n\n" +
                "من فضلك استخدم كودًا مختلفًا.",
                "الكود موجود",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "حدث خطأ:\n\n" +
                ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // Get Selected Status
    // =========================================================

    private string GetSelectedStatus()
    {
        if (cmbStatus.SelectedItem
            is StatusItem item)
        {
            return item.Value;
        }

        return "Active";
    }

    // =========================================================
    // Insert
    // =========================================================

    private void InsertEmployee(
        SqliteConnection connection,
        int? shiftId,
        string status)
    {
        using var command =
            connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Employees
            (
                EmployeeCode,
                Name,
                JobTitle,
                Department,
                ShiftId,
                HireDate,
                Status,

                BasicSalary,
                GrossSalary,

                Incentive,
                TransportationAllowance,
                MealAllowance,
                ExpatriationAllowance,
                BelongingAllowance,
                OtherAllowances,

                MedicalInsurance,
                SocialInsurance,

                AnnualLeaveBalance,

                CreatedAt
            )
            VALUES
            (
                $code,
                $name,
                $job,
                $department,
                $shift,
                $hireDate,
                $status,

                $basic,
                $gross,

                $incentive,
                $transportation,
                $meal,
                $expatriation,
                $belonging,
                $other,

                $medical,
                $social,

                $annualLeave,

                $created
            )
        """;

        AddEmployeeParameters(
            command,
            shiftId,
            status,
            includeCreatedAt: true);

        command.ExecuteNonQuery();
    }

    // =========================================================
    // Update
    // =========================================================

    private void UpdateEmployee(
        SqliteConnection connection,
        int? shiftId,
        string status)
    {
        if (!editingEmployeeId.HasValue)
            return;

        using var command =
            connection.CreateCommand();

        command.CommandText = """
            UPDATE Employees

            SET
                EmployeeCode = $code,
                Name = $name,
                JobTitle = $job,
                Department = $department,
                ShiftId = $shift,
                HireDate = $hireDate,
                Status = $status,

                BasicSalary = $basic,
                GrossSalary = $gross,

                Incentive = $incentive,
                TransportationAllowance = $transportation,
                MealAllowance = $meal,
                ExpatriationAllowance = $expatriation,
                BelongingAllowance = $belonging,
                OtherAllowances = $other,

                MedicalInsurance = $medical,
                SocialInsurance = $social,

                AnnualLeaveBalance = $annualLeave

            WHERE Id = $id
        """;

        AddEmployeeParameters(
            command,
            shiftId,
            status,
            includeCreatedAt: false);

        command.Parameters.AddWithValue(
            "$id",
            editingEmployeeId.Value);

        command.ExecuteNonQuery();
    }

    // =========================================================
    // Parameters
    // =========================================================

    private void AddEmployeeParameters(
        SqliteCommand command,
        int? shiftId,
        string status,
        bool includeCreatedAt)
    {
        command.Parameters.AddWithValue(
            "$code",
            txtCode.Text.Trim());

        command.Parameters.AddWithValue(
            "$name",
            txtName.Text.Trim());

        command.Parameters.AddWithValue(
            "$job",
            txtJobTitle.Text.Trim());

        command.Parameters.AddWithValue(
            "$department",
            txtDepartment.Text.Trim());

        command.Parameters.AddWithValue(
            "$shift",
            shiftId.HasValue
                ? shiftId.Value
                : DBNull.Value);

        command.Parameters.AddWithValue(
            "$hireDate",
            dtHireDate.Value.ToString(
                "yyyy-MM-dd"));

        command.Parameters.AddWithValue(
            "$status",
            status);

        command.Parameters.AddWithValue(
            "$basic",
            numBasicSalary.Value);

        command.Parameters.AddWithValue(
            "$gross",
            numGrossSalary.Value);

        command.Parameters.AddWithValue(
            "$incentive",
            numIncentive.Value);

        command.Parameters.AddWithValue(
            "$transportation",
            numTransportation.Value);

        command.Parameters.AddWithValue(
            "$meal",
            numMeal.Value);

        command.Parameters.AddWithValue(
            "$expatriation",
            numExpatriation.Value);

        command.Parameters.AddWithValue(
            "$belonging",
            numBelonging.Value);

        command.Parameters.AddWithValue(
            "$other",
            numOtherAllowances.Value);

        command.Parameters.AddWithValue(
            "$medical",
            numMedicalInsurance.Value);

        command.Parameters.AddWithValue(
            "$social",
            numSocialInsurance.Value);

        command.Parameters.AddWithValue(
            "$annualLeave",
            numAnnualLeave.Value);

        if (includeCreatedAt)
        {
            command.Parameters.AddWithValue(
                "$created",
                DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss"));
        }
    }

    // =========================================================
    // New Employee
    // =========================================================

    private void NewEmployee()
    {
        editingEmployeeId = null;

        txtCode.Clear();
        txtName.Clear();
        txtJobTitle.Clear();
        txtDepartment.Clear();

        SetComboIndexSafe(
            cmbShift,
            0);

        SetComboIndexSafe(
            cmbStatus,
            0);

        dtHireDate.Value =
            DateTime.Today;

        SetNumericValue(
            numAnnualLeave,
            21);

        SetNumericValue(
            numBasicSalary,
            0);

        SetNumericValue(
            numGrossSalary,
            0);

        SetNumericValue(
            numIncentive,
            0);

        SetNumericValue(
            numTransportation,
            0);

        SetNumericValue(
            numMeal,
            0);

        SetNumericValue(
            numExpatriation,
            0);

        SetNumericValue(
            numBelonging,
            0);

        SetNumericValue(
            numOtherAllowances,
            0);

        SetNumericValue(
            numMedicalInsurance,
            0);

        SetNumericValue(
            numSocialInsurance,
            0);

        btnDelete.Enabled = false;

        btnArchive.Enabled = false;

        if (lblFormMode != null)
        {
            lblFormMode.Text =
                "● موظف جديد";

            lblFormMode.ForeColor =
                Color.FromArgb(
                    25,
                    135,
                    84);
        }

        txtCode.Focus();
    }

    // =========================================================
    // Safe ComboBox SelectedIndex
    // =========================================================

    private void SetComboIndexSafe(
        ComboBox combo,
        int index)
    {
        if (combo.Items.Count == 0)
        {
            combo.SelectedIndex = -1;
            return;
        }

        if (index < 0)
        {
            combo.SelectedIndex = -1;
            return;
        }

        if (index >= combo.Items.Count)
        {
            combo.SelectedIndex =
                combo.Items.Count - 1;

            return;
        }

        combo.SelectedIndex = index;
    }

    // =========================================================
    // Grid Double Click
    // =========================================================

    private void GridCellDoubleClick(
        object? sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (!grid.Columns.Contains("Id"))
            return;

        var value =
            grid.Rows[e.RowIndex]
                .Cells["Id"]
                .Value;

        if (value == null ||
            value == DBNull.Value)
            return;

        if (!int.TryParse(
            value.ToString(),
            out int id))
            return;

        LoadEmployee(id);
    }

    // =========================================================
    // Load Employee
    // =========================================================

    private void LoadEmployee(int id)
    {
        using var connection =
            Database.GetConnection();

        connection.Open();

        using var command =
            connection.CreateCommand();

        command.CommandText = """
            SELECT
                Id,
                EmployeeCode,
                Name,
                JobTitle,
                Department,
                ShiftId,
                HireDate,
                Status,

                BasicSalary,
                GrossSalary,

                Incentive,
                TransportationAllowance,
                MealAllowance,
                ExpatriationAllowance,
                BelongingAllowance,
                OtherAllowances,

                MedicalInsurance,
                SocialInsurance,

                AnnualLeaveBalance

            FROM Employees

            WHERE Id = $id
        """;

        command.Parameters.AddWithValue(
            "$id",
            id);

        using var reader =
            command.ExecuteReader();

        if (!reader.Read())
            return;

        editingEmployeeId =
            reader.GetInt32(0);

        txtCode.Text =
            GetStringSafe(
                reader,
                1);

        txtName.Text =
            GetStringSafe(
                reader,
                2);

        txtJobTitle.Text =
            GetStringSafe(
                reader,
                3);

        txtDepartment.Text =
            GetStringSafe(
                reader,
                4);

        int? shiftId =
            reader.IsDBNull(5)
                ? null
                : Convert.ToInt32(
                    reader.GetValue(5));

        SetSelectedShift(
            shiftId);

        if (!reader.IsDBNull(6))
        {
            string dateText =
                reader.GetValue(6)
                    ?.ToString() ?? "";

            if (DateTime.TryParse(
                dateText,
                out var hireDate))
            {
                if (hireDate <
                    dtHireDate.MinDate)
                {
                    hireDate =
                        dtHireDate.MinDate;
                }

                if (hireDate >
                    dtHireDate.MaxDate)
                {
                    hireDate =
                        dtHireDate.MaxDate;
                }

                dtHireDate.Value =
                    hireDate;
            }
        }

        string status =
            reader.IsDBNull(7)
                ? "Active"
                : reader.GetString(7);

        SetSelectedStatus(
            status);

        SetNumericValue(
            numBasicSalary,
            ToDecimal(reader, 8));

        SetNumericValue(
            numGrossSalary,
            ToDecimal(reader, 9));

        SetNumericValue(
            numIncentive,
            ToDecimal(reader, 10));

        SetNumericValue(
            numTransportation,
            ToDecimal(reader, 11));

        SetNumericValue(
            numMeal,
            ToDecimal(reader, 12));

        SetNumericValue(
            numExpatriation,
            ToDecimal(reader, 13));

        SetNumericValue(
            numBelonging,
            ToDecimal(reader, 14));

        SetNumericValue(
            numOtherAllowances,
            ToDecimal(reader, 15));

        SetNumericValue(
            numMedicalInsurance,
            ToDecimal(reader, 16));

        SetNumericValue(
            numSocialInsurance,
            ToDecimal(reader, 17));

        SetNumericValue(
            numAnnualLeave,
            ToDecimal(reader, 18));

        btnDelete.Enabled = true;

        btnArchive.Enabled =
            !status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase);

        if (lblFormMode != null)
        {
            lblFormMode.Text =
                "● تعديل بيانات الموظف";

            lblFormMode.ForeColor =
                Color.FromArgb(
                    13,
                    110,
                    253);
        }
    }

    // =========================================================
    // Get Safe String
    // =========================================================

    private string GetStringSafe(
        SqliteDataReader reader,
        int index)
    {
        if (reader.IsDBNull(index))
            return "";

        return reader.GetValue(index)
            ?.ToString() ?? "";
    }

    // =========================================================
    // Set Selected Status
    // =========================================================

    private void SetSelectedStatus(
        string status)
    {
        if (cmbStatus.Items.Count == 0)
            return;

        for (
            int i = 0;
            i < cmbStatus.Items.Count;
            i++)
        {
            if (cmbStatus.Items[i]
                is StatusItem item &&
                item.Value.Equals(
                    status,
                    StringComparison.OrdinalIgnoreCase))
            {
                cmbStatus.SelectedIndex =
                    i;

                return;
            }
        }

        SetComboIndexSafe(
            cmbStatus,
            0);
    }

    // =========================================================
    // Safe NumericUpDown Setter
    // =========================================================

    private void SetNumericValue(
        NumericUpDown control,
        decimal value)
    {
        try
        {
            if (value <
                control.Minimum)
            {
                value =
                    control.Minimum;
            }

            if (value >
                control.Maximum)
            {
                value =
                    control.Maximum;
            }

            control.Value =
                value;
        }
        catch
        {
            control.Value =
                control.Minimum;
        }
    }

    // =========================================================
    // Safe Decimal
    // =========================================================

    private decimal ToDecimal(
        SqliteDataReader reader,
        int index)
    {
        if (reader.IsDBNull(index))
            return 0;

        try
        {
            decimal value =
                Convert.ToDecimal(
                    reader.GetValue(index));

            if (value < 0)
                value = 0;

            if (value > 100000000)
                value = 100000000;

            return value;
        }
        catch
        {
            return 0;
        }
    }

    // =========================================================
    // Select Shift
    // =========================================================

    private void SetSelectedShift(
        int? shiftId)
    {
        if (cmbShift.Items.Count == 0)
            return;

        for (
            int i = 0;
            i < cmbShift.Items.Count;
            i++)
        {
            if (cmbShift.Items[i]
                is ShiftItem item)
            {
                if (item.Id == shiftId)
                {
                    cmbShift.SelectedIndex =
                        i;

                    return;
                }
            }
        }

        SetComboIndexSafe(
            cmbShift,
            0);
    }

    // =========================================================
    // Archive Employee
    // =========================================================

    private void ArchiveEmployee(
        object? sender,
        EventArgs e)
    {
        if (!editingEmployeeId.HasValue)
            return;

        var result =
            MessageBox.Show(
                "هل تريد أرشفة هذا الموظف؟\n\n" +
                "سيتم الاحتفاظ بكل بياناته التاريخية.",
                "أرشفة الموظف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

        if (result !=
            DialogResult.Yes)
        {
            return;
        }

        try
        {
            using var connection =
                Database.GetConnection();

            connection.Open();

            using var command =
                connection.CreateCommand();

            command.CommandText = """
                UPDATE Employees
                SET Status = 'Archived'
                WHERE Id = $id
            """;

            command.Parameters.AddWithValue(
                "$id",
                editingEmployeeId.Value);

            command.ExecuteNonQuery();

            MessageBox.Show(
                "تمت أرشفة الموظف بنجاح.",
                "نجاح",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadEmployees();

            NewEmployee();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "تعذر أرشفة الموظف.\n\n" +
                ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // Delete Employee
    // =========================================================

    private void DeleteEmployee(
        object? sender,
        EventArgs e)
    {
        if (!editingEmployeeId.HasValue)
            return;

        var result =
            MessageBox.Show(
                "⚠ هذا حذف نهائي.\n\n" +
                "سيتم حذف الموظف من قاعدة البيانات.\n" +
                "هل أنت متأكد؟",
                "حذف نهائي",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

        if (result !=
            DialogResult.Yes)
        {
            return;
        }

        try
        {
            using var connection =
                Database.GetConnection();

            connection.Open();

            using var command =
                connection.CreateCommand();

            command.CommandText = """
                DELETE FROM Employees
                WHERE Id = $id
            """;

            command.Parameters.AddWithValue(
                "$id",
                editingEmployeeId.Value);

            command.ExecuteNonQuery();

            MessageBox.Show(
                "تم حذف الموظف نهائيًا.",
                "نجاح",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoadEmployees();

            NewEmployee();
        }
        catch (SqliteException ex)
        {
            MessageBox.Show(
                "تعذر حذف الموظف.\n\n" +
                ex.Message,
                "خطأ في قاعدة البيانات",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "حدث خطأ أثناء الحذف.\n\n" +
                ex.Message,
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // Warning
    // =========================================================

    private void ShowWarning(
        string message)
    {
        MessageBox.Show(
            message,
            "تنبيه",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    // =========================================================
    // Shift Item
    // =========================================================

    private class ShiftItem
    {
        public int? Id { get; set; }

        public string Name { get; set; } = "";

        public override string ToString()
        {
            return Name;
        }
    }

    // =========================================================
    // Status Item
    // =========================================================

    private class StatusItem
    {
        public string Value { get; set; } = "";

        public string Name { get; set; } = "";

        public override string ToString()
        {
            return Name;
        }
    }
}