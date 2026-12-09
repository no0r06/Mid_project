using UMS.DAL.Models;

namespace UMS.BLL.Dto
{
    public class RegistrationResponseDto
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;

        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;

        public RegistrationStatus Status { get; set; }
        public DateTime CreationDate { get; set; }
    }
}