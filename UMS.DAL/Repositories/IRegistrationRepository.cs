using UMS.DAL.Models;
using UMS.DAL.Models.UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public interface IRegistrationRepository
    {
        Task<Student?> GetStudentById(int id);

        Task<Course?> GetCourseById(int id);

        Task<Semester?> GetSemesterById(int id);

        Task<Registration?> GetRegistrationById(int id);

        Task<Registration?> CheckDuplicateRegistration(
            int studentId,
            int courseId,
            int semesterId);

        Task<Registration> AddRegistration(
            Registration registration);

        Task<Registration> UpdateRegistration(
            Registration registration);

        Task<List<Registration>> GetRegistrations(
            int? id = null,
            int? studentId = null,
            int? courseId = null,
            int? semesterId = null,
            RegistrationStatus? status = null,
            bool matchAll = true);
    }
}