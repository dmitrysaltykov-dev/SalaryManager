namespace MauiApp2.Models
{
    public class Department
    { 
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentDescription { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public Department()
        {
            DepartmentId = 0;
            DepartmentName = $"Department{DepartmentId}";
            DepartmentDescription = string.Empty ;
        }
    }
}
