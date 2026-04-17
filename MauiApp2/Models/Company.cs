namespace MauiApp2.Models
{
    public class Company 
    {
        public int CompanyId { get; set; } 
        public string CompanyName { get; set; }
        public string CompanyDescription { get; set; }
        public List<Department> Departments { get; set; } = new List<Department>();
        public Company()
        {
            CompanyId = 0;
            CompanyName = $"Company{CompanyId}";
            CompanyDescription = string.Empty ;
        }
    }
}
