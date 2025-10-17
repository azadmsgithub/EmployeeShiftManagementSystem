public interface IEmployeeService
{
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeDto?> UpdateAsync(Guid id, CreateEmployeeDto dto);
    Task<bool> DeactivateAsync(Guid id);
    Task<PagedResult<EmployeeDto>> GetActiveEmployeesAsync(int page = 1, int pageSize = 10);
    Task<Employee?> GetByIdAsync(Guid id);
}
