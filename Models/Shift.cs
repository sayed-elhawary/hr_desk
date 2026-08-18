namespace HRSystem.Models;

public class Shift
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string ShiftType { get; set; } = "";

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public string SickLeaveDeduction { get; set; } = "None";
}