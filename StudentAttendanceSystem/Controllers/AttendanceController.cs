using System.Linq;
using System.Web.Mvc;
using StudentAttendanceSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace StudentAttendanceSystem.Controllers
{
    public class AttendanceController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Mark(int? classId, bool success = false)
        {
            ViewBag.Classes = db.Classes.ToList();
            ViewBag.SelectedClassId = classId;

            if (classId == null)
            {
                ViewBag.Students = new List<Student>();
            }
            else
            {
                // Get students enrolled in the selected class
                var students = db.StudentClasses
                    .Include(sc => sc.Student)
                    .Where(sc => sc.ClassId == classId)
                    .Select(sc => sc.Student)
                    .ToList();

                ViewBag.Students = students;
                ViewBag.SelectedClass = db.Classes.FirstOrDefault(c => c.ClassId == classId);
            }

            if (TempData["AttendanceSuccess"] != null)
            {
                ViewBag.Message = TempData["AttendanceSuccess"].ToString();
            }


            
           if (TempData["AttendanceError"] != null)
{
    ViewBag.ErrorMessage = TempData["AttendanceError"].ToString();
}

            return View();
        }


        [HttpPost]
        public ActionResult Mark(List<int> presentStudentIds, DateTime date, int classId)
        {
            DateTime dateOnly = date.Date;

            bool attendanceExists = db.Attendances.Any(a => a.ClassId == classId && DbFunctions.TruncateTime(a.Date) == dateOnly);

            if (attendanceExists)
            {
                TempData["AttendanceError"] = "Attendance for this class and date has already been marked!";
                return RedirectToAction("Mark", new { classId = classId });
            }

            var studentsInClass = db.StudentClasses
                .Where(sc => sc.ClassId == classId)
                .Select(sc => sc.Student)
                .ToList();

            if (!studentsInClass.Any())
            {
                TempData["AttendanceError"] = "No students are enrolled in the selected class.";
                return RedirectToAction("Mark", new { classId = classId });
            }

            foreach (var student in studentsInClass)
            {
                db.Attendances.Add(new Attendance
                {
                    StudentId = student.StudentId,
                    ClassId = classId,
                    Date = dateOnly,
                    IsPresent = presentStudentIds?.Contains(student.StudentId) ?? false
                });
            }

            db.SaveChanges();
            TempData["AttendanceSuccess"] = "Attendance submitted successfully!";
            return RedirectToAction("Mark");
        }


        public ActionResult Index(int? classId, DateTime? date)
        {
            ViewBag.Classes = db.Classes.ToList();
            ViewBag.SelectedClassId = classId;
            ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd") ?? "";

            var attendances = db.Attendances.Include(a => a.Student).Include(a => a.Class).AsQueryable();

            if (classId != null)
            {
                attendances = attendances.Where(a => a.ClassId == classId);
            }

            if (date != null)
            {
                DateTime dateOnly = date.Value.Date;
                attendances = attendances.Where(a => DbFunctions.TruncateTime(a.Date) == dateOnly);
            }

            return View(attendances.ToList());
        }


        


    }
}
