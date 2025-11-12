using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentAttendanceSystem.Models
{
	public class Attendance
	{
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public int ClassId { get; set; } 
        public virtual Student Student { get; set; }
        public virtual Class Class { get; set; } 
    }
}