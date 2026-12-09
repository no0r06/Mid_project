using Microsoft.EntityFrameworkCore;
using UMS.DAL.Data;
using UMS.DAL.Models;
using UMS.DAL.Models.UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private readonly AppDbContext _context;

        public RegistrationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _context.students.FindAsync(id);
        }

        public async Task<Course?> GetCourseById(int id)
        {
            return await _context.courses.FindAsync(id);
        }

        public async Task<Semester?> GetSemesterById(int id)
        {
            return await _context.semesters.FindAsync(id);
        }

        public async Task<Registration?> GetRegistrationById(int id)
        {
            return await _context.registrations.FindAsync(id);
        }



        public async Task<Registration> AddRegistration(
    Registration registration)
        {
            await _context.registrations.AddAsync(registration);
            await _context.SaveChangesAsync();

            return registration;
        }
        public async Task<Registration> UpdateRegistration(
     Registration registration)
        {
            _context.registrations.Update(registration);
            await _context.SaveChangesAsync();

            return registration;
        }


        public async Task<Registration?> CheckDuplicateRegistration(
    int studentId,
    int courseId,
    int semesterId)
        {
            return await _context.registrations
                .FirstOrDefaultAsync(r =>
                    r.StudentId == studentId &&
                    r.CourseId == courseId &&
                    r.SemesterId == semesterId);
        }

        public async Task<List<Registration>> GetRegistrations(
    int? id = null,
    int? studentId = null,
    int? courseId = null,
    int? semesterId = null,
    RegistrationStatus? status = null,
    bool matchAll = true)
        {
            var query = _context.registrations
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(r => r.Id == id.Value);

            if (semesterId.HasValue)
                query = query.Where(r => r.SemesterId == semesterId.Value);

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            if (!matchAll && studentId.HasValue && courseId.HasValue)
            {
                query = query.Where(r =>
                    r.StudentId == studentId.Value ||
                    r.CourseId == courseId.Value);
            }
            else
            {
                if (studentId.HasValue)
                    query = query.Where(r => r.StudentId == studentId.Value);

                if (courseId.HasValue)
                    query = query.Where(r => r.CourseId == courseId.Value);
            }

            return await query.ToListAsync();
        }
    }
}