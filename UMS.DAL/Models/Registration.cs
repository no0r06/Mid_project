using System;
using System.Collections.Generic;
using System.Text;
using UMS.DAL.Models.UMS.DAL.Models;


namespace UMS.DAL.Models
{
    public class Registration : BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int SemesterId { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }
        public Semester Semester { get; set; }
        public RegistrationStatus Status { get; set; }
    = RegistrationStatus.Active;
    }
}