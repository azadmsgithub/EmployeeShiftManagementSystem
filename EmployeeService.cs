using System.Collections.Concurrent;

public sealed class EmployeeService : IEmployeeService
{
    private readonly ConcurrentDictionary<Guid, Employee> _employees = new();

    public EmployeeService()
    {
        _employees[DemoData.EmployeeIdOne] = new Employee
        {
            Id = DemoData.EmployeeIdOne,
            FirstName = "Alex",
            LastName = "Morgan",
            Email = "alex.morgan@example.com"
        };
        _employees[DemoData.EmployeeIdTwo] = new Employee
        {
            Id = DemoData.EmployeeIdTwo,
            FirstName = "Jordan",
            LastName = "Lee",
            Email = "jordan.lee@example.com"
        };
    }

    public Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email
        };
        _employees[employee.Id] = employee;
        return Task.FromResult(ToDto(employee));
    }

    public Task<EmployeeDto?> UpdateAsync(Guid id, CreateEmployeeDto dto)
    {
        if (!_employees.TryGetValue(id, out var employee))
            return Task.FromResult<EmployeeDto?>(null);

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        return Task.FromResult<EmployeeDto?>(ToDto(employee));
    }

    public Task<bool> DeactivateAsync(Guid id)
    {
        if (!_employees.TryGetValue(id, out var employee))
            return Task.FromResult(false);

        employee.IsActive = false;
        return Task.FromResult(true);
    }

    public Task<PagedResult<EmployeeDto>> GetActiveEmployeesAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));

        var active = _employees.Values
            .Where(employee => employee.IsActive)
            .OrderBy(employee => employee.LastName)
            .ThenBy(employee => employee.FirstName)
            .ToArray();

        var result = new PagedResult<EmployeeDto>
        {
            Items = active.Skip((page - 1) * pageSize).Take(pageSize).Select(ToDto).ToArray(),
            Page = page,
            PageSize = pageSize,
            TotalCount = active.Length
        };
        return Task.FromResult(result);
    }

    public Task<Employee?> GetByIdAsync(Guid id)
    {
        _employees.TryGetValue(id, out var employee);
        return Task.FromResult(employee);
    }

    private static EmployeeDto ToDto(Employee employee) => new()
    {
        Id = employee.Id,
        FullName = $"{employee.FirstName} {employee.LastName}",
        Email = employee.Email,
        IsActive = employee.IsActive
    };
}

public static class DemoData
{
    public static readonly Guid EmployeeIdOne = Guid.Parse("a0d4ad30-3f53-4c96-a86e-67fdfcf9e001");
    public static readonly Guid EmployeeIdTwo = Guid.Parse("a0d4ad30-3f53-4c96-a86e-67fdfcf9e002");
}
