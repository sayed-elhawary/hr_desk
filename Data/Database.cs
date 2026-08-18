using Microsoft.Data.Sqlite;

namespace HRSystem.Data;

public static class Database
{
    private const string ConnectionString = "Data Source=hr.db";

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(ConnectionString);
    }

    // =========================================================
    // Initialize Database
    // =========================================================

    public static void Initialize()
    {
        using var connection = GetConnection();

        connection.Open();

        // =====================================================
        // Enable Foreign Keys
        // =====================================================

        using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
        }

        // =====================================================
        // Create Tables
        // =====================================================

        CreateTables(connection);

        // =====================================================
        // Create Indexes
        // =====================================================

        CreateIndexes(connection);

        // =====================================================
        // Default Admin
        // =====================================================

        CreateDefaultAdmin(connection);
    }

    // =========================================================
    // Create Tables
    // =========================================================

    private static void CreateTables(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();

        command.CommandText = """
        -- =====================================================
        -- Users
        -- =====================================================

        CREATE TABLE IF NOT EXISTS Users
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,

            Username TEXT NOT NULL UNIQUE,

            PasswordHash TEXT NOT NULL,

            Role TEXT NOT NULL
        );


        -- =====================================================
        -- Shifts
        -- =====================================================

        CREATE TABLE IF NOT EXISTS Shifts
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,

            Name TEXT NOT NULL,

            ShiftType TEXT NOT NULL,

            StartTime TEXT NOT NULL,

            EndTime TEXT NOT NULL,

            SickLeaveDeduction TEXT NOT NULL
        );


        -- =====================================================
        -- Shift Working Days
        -- =====================================================

        CREATE TABLE IF NOT EXISTS ShiftWorkingDays
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,

            ShiftId INTEGER NOT NULL,

            DayOfWeek INTEGER NOT NULL,

            FOREIGN KEY (ShiftId)
                REFERENCES Shifts(Id)
                ON DELETE CASCADE
        );


        -- =====================================================
        -- Late Deduction Rules
        -- =====================================================

        CREATE TABLE IF NOT EXISTS LateDeductionRules
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,

            ShiftId INTEGER NOT NULL,

            FromTime TEXT NOT NULL,

            ToTime TEXT NOT NULL,

            DeductionType TEXT NOT NULL,

            DeductionValue INTEGER NOT NULL DEFAULT 0,

            FOREIGN KEY (ShiftId)
                REFERENCES Shifts(Id)
                ON DELETE CASCADE
        );


        -- =====================================================
        -- Employees
        -- =====================================================

        CREATE TABLE IF NOT EXISTS Employees
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,

            -- =================================================
            -- بيانات الموظف
            -- =================================================

            EmployeeCode TEXT NOT NULL UNIQUE,

            Name TEXT NOT NULL,

            JobTitle TEXT NOT NULL,

            Department TEXT,

            ShiftId INTEGER,

            HireDate TEXT,

            Status TEXT NOT NULL DEFAULT 'Active',


            -- =================================================
            -- المرتبات
            -- =================================================

            BasicSalary REAL NOT NULL DEFAULT 0,

            Incentive REAL NOT NULL DEFAULT 0,

            TransportationAllowance REAL NOT NULL DEFAULT 0,

            MealAllowance REAL NOT NULL DEFAULT 0,

            ExpatriationAllowance REAL NOT NULL DEFAULT 0,

            BelongingAllowance REAL NOT NULL DEFAULT 0,

            OtherAllowances REAL NOT NULL DEFAULT 0,


            -- =================================================
            -- الراتب الإجمالي
            -- يتم إدخاله يدويًا
            -- =================================================

            GrossSalary REAL NOT NULL DEFAULT 0,


            -- =================================================
            -- الخصومات
            -- =================================================

            MedicalInsurance REAL NOT NULL DEFAULT 0,

            SocialInsurance REAL NOT NULL DEFAULT 0,


            -- =================================================
            -- الإجازات
            -- =================================================

            AnnualLeaveBalance REAL NOT NULL DEFAULT 0,

            SickLeaveBalance REAL NOT NULL DEFAULT 0,


            -- =================================================
            -- System
            -- =================================================

            CreatedAt TEXT NOT NULL,

            FOREIGN KEY (ShiftId)
                REFERENCES Shifts(Id)
        );


        -- =====================================================
        -- Attendance Records
        -- سجلات البصمة الخام
        --
        -- يتم تخزين كل صف قادم من Excel هنا.
        --
        -- مثال:
        --
        -- 3341 | 5/4/2025 8:55:23 AM | Fingerprint
        -- 3341 | 5/4/2025 5:30:30 PM | IDCard
        --
        -- لا يتم حذف البصمات المتكررة.
        -- =====================================================

        CREATE TABLE IF NOT EXISTS AttendanceRecords
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,

            EmployeeId INTEGER NOT NULL,

            EmployeeCode TEXT NOT NULL,

            Department TEXT,

            EmployeeName TEXT,

            AttendanceDateTime TEXT NOT NULL,

            LocationId TEXT,

            IdNumber TEXT,

            VerifyCode TEXT,

            CardNo TEXT,

            ImportedAt TEXT NOT NULL,

            SourceFile TEXT,

            FOREIGN KEY (EmployeeId)
                REFERENCES Employees(Id)
                ON DELETE CASCADE
        );


        -- =====================================================
        -- Daily Attendance
        -- الحضور اليومي
        --
        -- كل موظف له سجل واحد فقط في اليوم.
        --
        -- أول بصمة = حضور
        -- آخر بصمة = انصراف
        -- =====================================================

        CREATE TABLE IF NOT EXISTS AttendanceDaily
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,

            EmployeeId INTEGER NOT NULL,

            AttendanceDate TEXT NOT NULL,

            CheckIn TEXT,

            CheckOut TEXT,

            WorkMinutes INTEGER NOT NULL DEFAULT 0,

            LateMinutes INTEGER NOT NULL DEFAULT 0,

            EarlyLeaveMinutes INTEGER NOT NULL DEFAULT 0,

            Deduction REAL NOT NULL DEFAULT 0,

            Status TEXT NOT NULL DEFAULT 'Absent',

            Notes TEXT,

            IsManuallyEdited INTEGER NOT NULL DEFAULT 0,

            CreatedAt TEXT NOT NULL,

            UpdatedAt TEXT,

            FOREIGN KEY (EmployeeId)
                REFERENCES Employees(Id)
                ON DELETE CASCADE,

            UNIQUE
            (
                EmployeeId,
                AttendanceDate
            )
        );
        """;

        command.ExecuteNonQuery();


        // =====================================================
        // Migration
        // دعم قواعد البيانات القديمة
        // =====================================================

        EnsureColumn(
            connection,
            "Employees",
            "Department",
            "TEXT");

        EnsureColumn(
            connection,
            "Employees",
            "ShiftId",
            "INTEGER");

        EnsureColumn(
            connection,
            "Employees",
            "HireDate",
            "TEXT");

        EnsureColumn(
            connection,
            "Employees",
            "Status",
            "TEXT NOT NULL DEFAULT 'Active'");

        EnsureColumn(
            connection,
            "Employees",
            "BasicSalary",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "Incentive",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "TransportationAllowance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "MealAllowance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "ExpatriationAllowance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "BelongingAllowance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "OtherAllowances",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "GrossSalary",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "MedicalInsurance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "SocialInsurance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "AnnualLeaveBalance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "SickLeaveBalance",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "Employees",
            "CreatedAt",
            "TEXT");


        // =====================================================
        // Attendance Records Migration
        // =====================================================

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "EmployeeId",
            "INTEGER");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "EmployeeCode",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "Department",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "EmployeeName",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "AttendanceDateTime",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "LocationId",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "IdNumber",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "VerifyCode",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "CardNo",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "ImportedAt",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceRecords",
            "SourceFile",
            "TEXT");


        // =====================================================
        // Attendance Daily Migration
        // =====================================================

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "EmployeeId",
            "INTEGER");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "AttendanceDate",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "CheckIn",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "CheckOut",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "WorkMinutes",
            "INTEGER NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "LateMinutes",
            "INTEGER NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "EarlyLeaveMinutes",
            "INTEGER NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "Deduction",
            "REAL NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "Status",
            "TEXT NOT NULL DEFAULT 'Absent'");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "Notes",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "IsManuallyEdited",
            "INTEGER NOT NULL DEFAULT 0");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "CreatedAt",
            "TEXT");

        EnsureColumn(
            connection,
            "AttendanceDaily",
            "UpdatedAt",
            "TEXT");


        // =====================================================
        // Default Values
        // =====================================================

        EnsureDefaultValues(connection);
    }


    // =========================================================
    // Create Indexes
    // =========================================================

    private static void CreateIndexes(
        SqliteConnection connection)
    {
        using var command =
            connection.CreateCommand();

        command.CommandText = """
        -- =====================================================
        -- Employees
        -- =====================================================

        CREATE INDEX IF NOT EXISTS
        IX_Employees_ShiftId
        ON Employees(ShiftId);


        CREATE INDEX IF NOT EXISTS
        IX_Employees_Status
        ON Employees(Status);


        -- =====================================================
        -- Shift Working Days
        -- =====================================================

        CREATE INDEX IF NOT EXISTS
        IX_ShiftWorkingDays_ShiftId
        ON ShiftWorkingDays(ShiftId);


        -- =====================================================
        -- Late Deduction Rules
        -- =====================================================

        CREATE INDEX IF NOT EXISTS
        IX_LateDeductionRules_ShiftId
        ON LateDeductionRules(ShiftId);


        -- =====================================================
        -- Attendance Records
        -- =====================================================

        CREATE INDEX IF NOT EXISTS
        IX_AttendanceRecords_EmployeeId
        ON AttendanceRecords(EmployeeId);


        CREATE INDEX IF NOT EXISTS
        IX_AttendanceRecords_EmployeeCode
        ON AttendanceRecords(EmployeeCode);


        CREATE INDEX IF NOT EXISTS
        IX_AttendanceRecords_DateTime
        ON AttendanceRecords(AttendanceDateTime);


        CREATE INDEX IF NOT EXISTS
        IX_AttendanceRecords_DateTime_Employee
        ON AttendanceRecords
        (
            EmployeeId,
            AttendanceDateTime
        );


        -- =====================================================
        -- Attendance Daily
        -- =====================================================

        CREATE INDEX IF NOT EXISTS
        IX_AttendanceDaily_EmployeeId
        ON AttendanceDaily(EmployeeId);


        CREATE INDEX IF NOT EXISTS
        IX_AttendanceDaily_Date
        ON AttendanceDaily(AttendanceDate);


        CREATE INDEX IF NOT EXISTS
        IX_AttendanceDaily_EmployeeDate
        ON AttendanceDaily
        (
            EmployeeId,
            AttendanceDate
        );


        -- =====================================================
        -- Users
        -- =====================================================

        CREATE INDEX IF NOT EXISTS
        IX_Users_Role
        ON Users(Role);
        """;

        command.ExecuteNonQuery();
    }


    // =========================================================
    // Ensure Column
    // =========================================================

    private static void EnsureColumn(
        SqliteConnection connection,
        string table,
        string column,
        string definition)
    {
        using var check =
            connection.CreateCommand();

        check.CommandText =
            $"PRAGMA table_info({table})";

        using var reader =
            check.ExecuteReader();

        while (reader.Read())
        {
            string existingColumn =
                reader.GetString(1);

            if (existingColumn.Equals(
                column,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }

        reader.Close();


        using var alter =
            connection.CreateCommand();

        alter.CommandText =
            $"ALTER TABLE {table} ADD COLUMN {column} {definition}";

        alter.ExecuteNonQuery();
    }


    // =========================================================
    // Default Values
    // =========================================================

    private static void EnsureDefaultValues(
        SqliteConnection connection)
    {
        // =====================================================
        // Employees - Annual Leave Balance
        // =====================================================

        using var command =
            connection.CreateCommand();

        command.CommandText = """
            UPDATE Employees
            SET AnnualLeaveBalance = 0
            WHERE AnnualLeaveBalance IS NULL
        """;

        command.ExecuteNonQuery();


        // =====================================================
        // Employees - Sick Leave Balance
        // =====================================================

        using var sickLeaveCommand =
            connection.CreateCommand();

        sickLeaveCommand.CommandText = """
            UPDATE Employees
            SET SickLeaveBalance = 0
            WHERE SickLeaveBalance IS NULL
        """;

        sickLeaveCommand.ExecuteNonQuery();


        // =====================================================
        // CreatedAt
        // =====================================================

        using var createdCommand =
            connection.CreateCommand();

        createdCommand.CommandText = """
            UPDATE Employees
            SET CreatedAt = $date
            WHERE CreatedAt IS NULL
               OR CreatedAt = ''
        """;

        createdCommand.Parameters.AddWithValue(
            "$date",
            DateTime.Now.ToString(
                "yyyy-MM-dd HH:mm:ss"));

        createdCommand.ExecuteNonQuery();


        // =====================================================
        // Attendance Records
        // =====================================================

        using var attendanceImportCommand =
            connection.CreateCommand();

        attendanceImportCommand.CommandText = """
            UPDATE AttendanceRecords
            SET ImportedAt = $date
            WHERE ImportedAt IS NULL
               OR ImportedAt = ''
        """;

        attendanceImportCommand.Parameters.AddWithValue(
            "$date",
            DateTime.Now.ToString(
                "yyyy-MM-dd HH:mm:ss"));

        attendanceImportCommand.ExecuteNonQuery();


        // =====================================================
        // Attendance Daily
        // =====================================================

        using var attendanceCreatedCommand =
            connection.CreateCommand();

        attendanceCreatedCommand.CommandText = """
            UPDATE AttendanceDaily
            SET CreatedAt = $date
            WHERE CreatedAt IS NULL
               OR CreatedAt = ''
        """;

        attendanceCreatedCommand.Parameters.AddWithValue(
            "$date",
            DateTime.Now.ToString(
                "yyyy-MM-dd HH:mm:ss"));

        attendanceCreatedCommand.ExecuteNonQuery();


        // =====================================================
        // Attendance Daily numeric values
        // =====================================================

        using var numericCommand =
            connection.CreateCommand();

        numericCommand.CommandText = """
            UPDATE AttendanceDaily
            SET WorkMinutes = 0
            WHERE WorkMinutes IS NULL;

            UPDATE AttendanceDaily
            SET LateMinutes = 0
            WHERE LateMinutes IS NULL;

            UPDATE AttendanceDaily
            SET EarlyLeaveMinutes = 0
            WHERE EarlyLeaveMinutes IS NULL;

            UPDATE AttendanceDaily
            SET Deduction = 0
            WHERE Deduction IS NULL;

            UPDATE AttendanceDaily
            SET Status = 'Absent'
            WHERE Status IS NULL
               OR Status = '';
        """;

        numericCommand.ExecuteNonQuery();
    }


    // =========================================================
    // Default Admin
    // =========================================================

    private static void CreateDefaultAdmin(
        SqliteConnection connection)
    {
        using var check =
            connection.CreateCommand();

        check.CommandText =
            "SELECT COUNT(*) FROM Users WHERE Username = 'admin'";

        var count =
            Convert.ToInt32(
                check.ExecuteScalar());

        if (count > 0)
            return;


        using var command =
            connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Users
            (
                Username,
                PasswordHash,
                Role
            )
            VALUES
            (
                $username,
                $password,
                $role
            )
        """;

        command.Parameters.AddWithValue(
            "$username",
            "admin");

        command.Parameters.AddWithValue(
            "$password",
            BCrypt.Net.BCrypt.HashPassword(
                "admin123"));

        command.Parameters.AddWithValue(
            "$role",
            "Admin");

        command.ExecuteNonQuery();
    }
}