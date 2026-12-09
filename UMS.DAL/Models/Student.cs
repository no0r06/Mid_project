using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.DAL.Models
{
    namespace UMS.DAL.Models
    {
        public class Student : BaseEntity
        {
            public string Fname { get; set; }
            public string Lname { get; set; }
            public string Email { get; set; }

            public ICollection<Registration> Registrations { get; set; }
                = new List<Registration>();
        }
    }
}
