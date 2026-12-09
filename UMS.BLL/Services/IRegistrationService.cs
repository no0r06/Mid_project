using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.DAL.Models;

namespace UMS.BLL.Services
{
    public interface IRegistrationService
    {
        Task<ApiResponse> AddOrUpdateRegistration(
            RegistrationRequestDto request);

        Task<ApiResponse> WithdrawRegistration(int id);

        Task<ApiResponse> GetRegistrations(
            int? id = null,
            int? studentId = null,
            int? courseId = null,
            int? semesterId = null,
            RegistrationStatus? status = null,
            bool matchAll = true);
    }
}