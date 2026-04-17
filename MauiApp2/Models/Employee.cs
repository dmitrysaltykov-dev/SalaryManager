namespace MauiApp2.Models
{
    public class Employee
    { 
        public int EmployeeId { get; set; } 
        public string EmployeeName { get; set; } 
        public int EmployeeAge { get; set; }
        public string EmployeePosition { get; set; }
        public int EmployeeExperience { get; set; }
        public string EmployeeDescription { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public Employee()
        {
            EmployeeId = 0;
            EmployeeName = $"Employee{EmployeeId}";
            EmployeeAge = 0;
            EmployeePosition = "None";
            EmployeeExperience = 0;
            EmployeeDescription = string.Empty;
        }
    }
}
