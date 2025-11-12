using StudentAttendanceSystem.Models;
using System.Linq;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System;

public class HomeController : Controller
{
    private AppDbContext db = new AppDbContext();

    public ActionResult Dashboard()
    {
        ViewBag.TotalStudents = db.Students.Count();
        ViewBag.TotalClasses = db.Classes.Count();
        ViewBag.TotalAttendance = db.Attendances.Count();

        var classes = db.Classes.ToList();

        var classCharts = new List<object>();

        foreach (var cls in classes)
        {
            var studentsInClass = db.StudentClasses
                .Where(sc => sc.ClassId == cls.ClassId)
                .Select(sc => sc.Student)
                .ToList();

            var studentData = studentsInClass.Select(s =>
            {
                var totalDays = db.Attendances.Count(a => a.StudentId == s.StudentId && a.ClassId == cls.ClassId);
                var presentDays = db.Attendances.Count(a => a.StudentId == s.StudentId && a.ClassId == cls.ClassId && a.IsPresent);

                var percentage = totalDays > 0 ? (presentDays * 100.0 / totalDays) : 0;

                return new
                {
                    Name = s.Name,
                    AttendancePercentage = Math.Round(percentage, 2)
                };
            }).ToList();

            classCharts.Add(new
            {
                ClassName = cls.ClassName,
                ChartData = studentData
            });
        }

        ViewBag.ClassCharts = JsonConvert.SerializeObject(classCharts);

        return View();
    }
}
