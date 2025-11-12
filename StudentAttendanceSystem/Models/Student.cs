using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace StudentAttendanceSystem.Models
{
	public class Student
	{
        
        
            public int StudentId { get; set; }
            public string Name { get; set; }

            [MaxLength(100)]
            [Index(IsUnique = true)]
            public string RegistrationNumber { get; set; }

            // Navigation property for many-to-many
            public virtual ICollection<StudentClass> StudentClasses { get; set; }
        }

    
}