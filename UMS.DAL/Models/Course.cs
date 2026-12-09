using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.DAL.Models
{
    public class Course : BaseEntity
        {
            public string Name { get; set; }
            public string Code { get; set; }
            public int Credits { get; set; }

            public ICollection<Registration> Registrations { get; set; }
                = new List<Registration>();
        }
    
}
