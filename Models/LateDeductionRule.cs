namespace HRSystem.Models;

public class LateDeductionRule
{
    public int Id { get; set; }

    public int ShiftId { get; set; }

    public TimeSpan FromTime { get; set; }

    public TimeSpan ToTime { get; set; }

    public string DeductionType { get; set; } = "";

    public int DeductionValue { get; set; }
}