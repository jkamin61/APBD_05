using APBD_05.DTOs;
using APBD_05.Exceptions;
using APBD_05.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_05.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly IHospitalService _service;

    public PatientsController(IHospitalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var result = await _service.GetPatientsAsync(search);
        return Ok(result);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed(string pesel, AssignBedRequestDto dto)
    {
        try
        {
            var id = await _service.AssignBedAsync(pesel, dto);
            return Created($"/api/patients/{pesel}/bedassignments/{id}", new { id });
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}
