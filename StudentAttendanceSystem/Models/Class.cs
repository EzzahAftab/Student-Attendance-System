using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentAttendanceSystem.Models
{
    public class Class
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }

        // Navigation property for many-to-many
        public virtual ICollection<StudentClass> StudentClasses { get; set; }
    }

}
