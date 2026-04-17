namespace MauiApp2.Models;

public class Salary
{
    public int SalaryId { get; set; }
    public int EmployeeId { get; set; }
    public string PaymentType { get; set; }
    public decimal BaseSalary { get; set; }
    public string BonusType { get; set; }
    public decimal Bonuses { get; set; }
    public int WorkDays { get; set; }
    public int OffDays { get; set; }
    public int DailyWorkHours { get; set; }
    public DateTime StartDate { get; set; }
}