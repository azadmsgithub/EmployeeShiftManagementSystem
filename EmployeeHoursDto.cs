public class EmployeeHoursDto
{
    public Guid EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public double TotalHours { get; set; }
}
