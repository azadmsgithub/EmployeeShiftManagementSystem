using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class ShiftsController : ControllerBase
{
    private readonly IShiftService _service;
    public ShiftsController(IShiftService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateShiftDto dto)
    {
        var shift = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = shift.Id }, shift);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var shift = await _service.GetByIdAsync(id);
        if (shift == null) return NotFound();
        return Ok(shift);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateShiftDto dto)
    {
        var shift = await _service.UpdateAsync(id, dto);
        if (shift == null) return NotFound();
        return Ok(shift);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> SoftDelete(Guid id)
    {
        var ok = await _service.SoftDeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        var shifts = await _service.GetShiftsAsync(from, to);
        return Ok(shifts);
    }

    [HttpGet("total-hours/{employeeId}")]
    public async Task<IActionResult> TotalHours(Guid employeeId, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var hours = await _service.GetTotalHoursAsync(employeeId, from, to);
        return Ok(new { totalHours = hours.TotalHours });
    }

    [HttpGet("top-worker")]
    public async Task<IActionResult> TopWorker([FromQuery] int year, [FromQuery] int month)
    {
        var top = await _service.GetEmployeeWithMostHoursAsync(year, month);
        if (top == null) return NotFound();
        return Ok(top);
    }

    [HttpGet("average-hours")]
    public async Task<IActionResult> Average([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var avg = await _service.GetAverageHoursAsync(from, to);
        return Ok(new { averageHours = avg });
    }
}
