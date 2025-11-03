namespace EmployeeAnalyticsAPI.DTOs
{
    public class SalaryExtremeDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public decimal HighestSalary { get; set; }
        public decimal LowestSalary { get; set; }
        public int EmployeeCount { get; set; }
    }
}