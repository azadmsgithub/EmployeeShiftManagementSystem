public interface IShiftService
{
    Task<ShiftDto> CreateAsync(CreateShiftDto dto);
    Task<ShiftDto?> GetByIdAsync(Guid id);
    Task<ShiftDto?> UpdateAsync(Guid id, CreateShiftDto dto);
    Task<bool> SoftDeleteAsync(Guid id);
    Task<IEnumerable<ShiftDto>> GetShiftsAsync(DateTime? start, DateTime? end);
    Task<TimeSpan> GetTotalHoursAsync(Guid employeeId, DateTime from, DateTime to);
    Task<EmployeeHoursDto?> GetEmployeeWithMostHoursAsync(int year, int month);
    Task<double> GetAverageHoursAsync(DateTime from, DateTime to);
}
