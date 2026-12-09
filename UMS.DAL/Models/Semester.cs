using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.DAL.Models
{
    public class Semester : BaseEntity
    {
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<Registration> Registrations { get; set; }
            = new List<Registration>();
    }
}