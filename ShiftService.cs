using System.Collections.Concurrent;

public sealed class ShiftService : IShiftService
{
    private readonly ConcurrentDictionary<Guid, Shift> _shifts = new();
    private readonly IEmployeeService _employees;

    public ShiftService(IEmployeeService employees)
    {
        _employees = employees;
        Seed(DemoData.EmployeeIdOne, new DateTime(2026, 12, 17, 9, 0, 0), 8);
        Seed(DemoData.EmployeeIdTwo, new DateTime(2026, 12, 17, 10, 0, 0), 6);
    }

    public async Task<ShiftDto> CreateAsync(CreateShiftDto dto)
    {
        Validate(dto);
        var employee = await _employees.GetByIdAsync(dto.EmployeeId);
        if (employee is not { IsActive: true })
            throw new ArgumentException("An active employee is required.", nameof(dto));
        if (HasOverlap(dto))
            throw new InvalidOperationException("Overlapping shift detected.");

        var shift = new Shift
        {
            EmployeeId = dto.EmployeeId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };
        _shifts[shift.Id] = shift;
        return ToDto(shift);
    }

    public Task<ShiftDto?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(_shifts.TryGetValue(id, out var shift) && !shift.IsDeleted
            ? ToDto(shift)
            : null);
    }

    public async Task<ShiftDto?> UpdateAsync(Guid id, CreateShiftDto dto)
    {
        Validate(dto);
        if (!_shifts.TryGetValue(id, out var shift) || shift.IsDeleted)
            return null;

        var employee = await _employees.GetByIdAsync(dto.EmployeeId);
        if (employee is not { IsActive: true })
            return null;
        if (HasOverlap(dto, id))
            throw new InvalidOperationException("Overlapping shift detected.");

        shift.EmployeeId = dto.EmployeeId;
        shift.StartTime = dto.StartTime;
        shift.EndTime = dto.EndTime;
        return ToDto(shift);
    }

    public Task<bool> SoftDeleteAsync(Guid id)
    {
        if (!_shifts.TryGetValue(id, out var shift) || shift.IsDeleted)
            return Task.FromResult(false);

        shift.IsDeleted = true;
        return Task.FromResult(true);
    }

    public Task<IEnumerable<ShiftDto>> GetShiftsAsync(DateTime? start, DateTime? end)
    {
        var shifts = _shifts.Values
            .Where(shift => !shift.IsDeleted)
            .Where(shift => !start.HasValue || shift.StartTime >= start.Value)
            .Where(shift => !end.HasValue || shift.EndTime <= end.Value)
            .OrderBy(shift => shift.StartTime)
            .Select(ToDto)
            .ToArray();
        return Task.FromResult<IEnumerable<ShiftDto>>(shifts);
    }

    public async Task<TimeSpan> GetTotalHoursAsync(Guid employeeId, DateTime from, DateTime to)
    {
        var shifts = await GetShiftsAsync(from, to);
        var total = shifts
            .Where(shift => shift.EmployeeId == employeeId)
            .Sum(shift => (shift.EndTime - shift.StartTime).TotalHours);
        return TimeSpan.FromHours(total);
    }

    public async Task<EmployeeHoursDto?> GetEmployeeWithMostHoursAsync(int year, int month)
    {
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));

        var top = _shifts.Values
            .Where(shift => !shift.IsDeleted && shift.StartTime.Year == year && shift.StartTime.Month == month)
            .GroupBy(shift => shift.EmployeeId)
            .Select(group => new { EmployeeId = group.Key, Hours = group.Sum(shift => (shift.EndTime - shift.StartTime).TotalHours) })
            .OrderByDescending(group => group.Hours)
            .FirstOrDefault();

        if (top == null) return null;
        var employee = await _employees.GetByIdAsync(top.EmployeeId);
        return employee == null
            ? null
            : new EmployeeHoursDto { EmployeeId = employee.Id, FullName = $"{employee.FirstName} {employee.LastName}", TotalHours = top.Hours };
    }

    public async Task<double> GetAverageHoursAsync(DateTime from, DateTime to)
    {
        var shifts = (await GetShiftsAsync(from, to)).ToArray();
        return shifts.Length == 0
            ? 0
            : shifts.Average(shift => (shift.EndTime - shift.StartTime).TotalHours);
    }

    private void Seed(Guid employeeId, DateTime startTime, int hours)
    {
        var shift = new Shift { EmployeeId = employeeId, StartTime = startTime, EndTime = startTime.AddHours(hours) };
        _shifts[shift.Id] = shift;
    }

    private static void Validate(CreateShiftDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
            throw new ArgumentException("Shift end time must be after its start time.", nameof(dto));
    }

    private bool HasOverlap(CreateShiftDto dto, Guid? excludeShiftId = null) =>
        _shifts.Values.Any(shift =>
            shift.Id != excludeShiftId &&
            !shift.IsDeleted &&
            shift.EmployeeId == dto.EmployeeId &&
            dto.StartTime < shift.EndTime &&
            dto.EndTime > shift.StartTime);

    private static ShiftDto ToDto(Shift shift) => new()
    {
        Id = shift.Id,
        EmployeeId = shift.EmployeeId,
        StartTime = shift.StartTime,
        EndTime = shift.EndTime
    };
}
