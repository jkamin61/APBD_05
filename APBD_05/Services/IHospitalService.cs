using APBD_05.DTOs;

namespace APBD_05.Services;

public interface IHospitalService
{
    Task<List<PatientDto>> GetPatientsAsync(string? search);
    Task<int> AssignBedAsync(string pesel, AssignBedRequestDto dto);
}
