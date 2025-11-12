using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentAttendanceSystem.Models
{
	
        public class StudentClass
        {
        
            public int StudentId { get; set; }
            public int ClassId { get; set; }

            public virtual Student Student { get; set; }
            public virtual Class Class { get; set; }
        }

    }


