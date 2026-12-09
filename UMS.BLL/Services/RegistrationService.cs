using AutoMapper;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.DAL.Models;
using UMS.DAL.Repositories;

namespace UMS.BLL.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRepository _repository;
        private readonly IMapper _mapper;

        public RegistrationService(
            IRegistrationRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ApiResponse> AddOrUpdateRegistration(
            RegistrationRequestDto request)
        {
            Registration registration = new Registration();

            // Check existing registration for update
            if (request.Id.HasValue)
            {
                var existing = await _repository
                    .GetRegistrationById(request.Id.Value);

                if (existing == null)
                    return new ApiResponse(null,
                        "Registration not found",
                        ApiResponseCode.NotFound);

                if (existing.Status == RegistrationStatus.Withdrawn)
                    return new ApiResponse(null,
                        "Cannot update a withdrawn registration",
                        ApiResponseCode.Conflict);

                registration = existing;
            }

            // Validate foreign keys
            var student = await _repository
                .GetStudentById(request.StudentId);

            if (student == null)
                return new ApiResponse(null,
                    "Student not found",
                    ApiResponseCode.NotFound);

            var course = await _repository
                .GetCourseById(request.CourseId);

            if (course == null)
                return new ApiResponse(null,
                    "Course not found",
                    ApiResponseCode.NotFound);

            var semester = await _repository
                .GetSemesterById(request.SemesterId);

            if (semester == null)
                return new ApiResponse(null,
                    "Semester not found",
                    ApiResponseCode.NotFound);

            // Check duplication
            var duplicate = await _repository
                .CheckDuplicateRegistration(
                    request.StudentId,
                    request.CourseId,
                    request.SemesterId);

            if (duplicate != null && duplicate.Id != request.Id)
                return new ApiResponse(null,
                    "Registration already exists",
                    ApiResponseCode.Conflict);

            // Map request to entity
            _mapper.Map(request, registration);

            registration.Student = student;
            registration.Course = course;
            registration.Semester = semester;
            registration.ModificationDate = DateTime.Now;

            // Update
            if (request.Id.HasValue)
            {
                await _repository.UpdateRegistration(registration);

                return new ApiResponse(
                    _mapper.Map<RegistrationResponseDto>(registration),
                    "Registration updated successfully",
                    ApiResponseCode.Success);
            }

            // Add
            registration.CreationDate = DateTime.Now;
            registration.Status = RegistrationStatus.Active;
            registration.TenantId = 1;

            await _repository.AddRegistration(registration);

            return new ApiResponse(
                _mapper.Map<RegistrationResponseDto>(registration),
                "Registration created successfully",
                ApiResponseCode.Created);
        }

        public async Task<ApiResponse> WithdrawRegistration(int id)
        {
            var registration = await _repository
                .GetRegistrationById(id);

            if (registration == null)
                return new ApiResponse(null,
                    "Registration not found",
                    ApiResponseCode.NotFound);

            if (registration.Status == RegistrationStatus.Withdrawn)
                return new ApiResponse(null,
                    "Registration already withdrawn",
                    ApiResponseCode.Success);

            registration.Status = RegistrationStatus.Withdrawn;
            registration.ModificationDate = DateTime.Now;

            await _repository.UpdateRegistration(registration);

            return new ApiResponse(null,
                "Registration withdrawn successfully",
                ApiResponseCode.Success);
        }

        public async Task<ApiResponse> GetRegistrations(
            int? id = null,
            int? studentId = null,
            int? courseId = null,
            int? semesterId = null,
            RegistrationStatus? status = null,
            bool matchAll = true)
        {
            if (status.HasValue && !Enum.IsDefined(status.Value))
                return new ApiResponse(null,
                    "Invalid registration status",
                    ApiResponseCode.BadRequest);

            var registrations = await _repository.GetRegistrations(
                id, studentId, courseId,
                semesterId, status, matchAll);

            var result = _mapper
                .Map<List<RegistrationResponseDto>>(registrations);

            return new ApiResponse(result,
                "Registrations retrieved successfully",
                ApiResponseCode.Success);
        }
    }
}