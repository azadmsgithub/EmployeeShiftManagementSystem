using Microsoft.EntityFrameworkCore;
using EmployeeShiftManagement.Data;
using EmployeeShiftManagement.Models;

public class ShiftService : IShiftService
{
    private readonly AppDbContext _context;
    public ShiftService(AppDbContext context) => _context = context;

    public async Task<Shift> AssignShiftAsync(Shift shift)
    {
        bool overlap = await _context.Shifts.AnyAsync(s =>
            s.EmployeeId == shift.EmployeeId && !s.IsDeleted &&
            ((shift.StartTime < s.EndTime) && (shift.EndTime > s.StartTime)));

        if (overlap)
            throw new Exception("Overlapping shift detected.");

        _context.Shifts.Add(shift);
        await _context.SaveChangesAsync();
        return shift;
    }

    public async Task<bool> SoftDeleteShiftAsync(int id)
    {
        var shift = await _context.Shifts.FindAsync(id);
        if (shift == null) return false;
        shift.IsDeleted = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Shift>> GetShiftsAsync(DateTime? start, DateTime? end)
    {
        var query = _context.Shifts.Include(s => s.Employee).Where(s => !s.IsDeleted);
        if (start.HasValue && end.HasValue)
            query = query.Where(s => s.StartTime >= start && s.EndTime <= end);
        return await query.ToListAsync();
    }

    public async Task<double> GetTotalHoursAsync(int empId, DateTime start, DateTime end)
    {
        var shifts = await _context.Shifts
            .Where(s => s.EmployeeId == empId && !s.IsDeleted &&
                        s.StartTime >= start && s.EndTime <= end)
            .ToListAsync();
        return shifts.Sum(s => (s.EndTime - s.StartTime).TotalHours);
    }

    public async Task<Employee> GetTopEmployeeByHoursAsync(int month, int year)
    {
        var query = await _context.Shifts
            .Where(s => s.StartTime.Month == month && s.StartTime.Year == year && !s.IsDeleted)
            .GroupBy(s => s.EmployeeId)
            .Select(g => new
            {
                EmployeeId = g.Key,
                TotalHours = g.Sum(s => (s.EndTime - s.StartTime).TotalHours)
            })
            .OrderByDescending(x => x.TotalHours)
            .FirstOrDefaultAsync();

        return query == null ? null : await _context.Employees.FindAsync(query.EmployeeId);
    }
}
