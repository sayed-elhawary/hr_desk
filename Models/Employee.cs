namespace HRSystem.Models;

public class Employee
{
    public int Id { get; set; }

    // ==============================
    // بيانات الموظف
    // ==============================

    public string EmployeeCode { get; set; } = "";

    public string Name { get; set; } = "";

    public string JobTitle { get; set; } = "";

    public string Department { get; set; } = "";

    public int? ShiftId { get; set; }

    public DateTime? HireDate { get; set; }

    public string Status { get; set; } = "Active";

    // ==============================
    // الإجازات
    // ==============================

    /// <summary>
    /// رصيد الإجازة السنوية للموظف بالأيام
    /// مثال: 21 يوم
    /// </summary>
    public decimal AnnualLeaveBalance { get; set; }

    // ==============================
    // بيانات المرتب
    // ==============================

    /// <summary>
    /// الراتب الأساسي
    /// مثال: 4100
    /// </summary>
    public decimal BasicSalary { get; set; }

    /// <summary>
    /// الحافز
    /// </summary>
    public decimal Incentive { get; set; }

    /// <summary>
    /// بدل الانتقال
    /// </summary>
    public decimal TransportationAllowance { get; set; }

    /// <summary>
    /// بدل الوجبة
    /// </summary>
    public decimal MealAllowance { get; set; }

    /// <summary>
    /// بدل الاغتراب
    /// </summary>
    public decimal ExpatriationAllowance { get; set; }

    /// <summary>
    /// بدل الانتماء
    /// </summary>
    public decimal BelongingAllowance { get; set; }

    /// <summary>
    /// بدلات أخرى
    /// </summary>
    public decimal OtherAllowances { get; set; }

    /// <summary>
    /// الراتب الإجمالي
    ///
    /// مهم:
    /// القيمة يتم إدخالها يدويًا من شاشة الموظف
    /// ولا يتم حسابها تلقائيًا من البدلات.
    ///
    /// مثال:
    /// الأساسي = 4100
    /// البدلات = 1500
    /// الإجمالي الذي تحدده الشركة = 6000
    /// </summary>
    public decimal GrossSalary { get; set; }

    // ==============================
    // الخصومات
    // ==============================

    /// <summary>
    /// خصم التأمين الطبي
    /// </summary>
    public decimal MedicalInsurance { get; set; }

    /// <summary>
    /// خصم التأمين الاجتماعي
    /// </summary>
    public decimal SocialInsurance { get; set; }

    // ==============================
    // النظام
    // ==============================

    public DateTime CreatedAt { get; set; }
}