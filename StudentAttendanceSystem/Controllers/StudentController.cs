using StudentAttendanceSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace StudentAttendanceSystem.Controllers
{
    public class StudentController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index(int? classId)
        {
            var students = db.Students.Include(s => s.StudentClasses.Select(sc => sc.Class)).AsQueryable();

            if (classId.HasValue)
            {
                students = students.Where(s => s.StudentClasses.Any(sc => sc.ClassId == classId));
            }

            ViewBag.ClassList = new SelectList(db.Classes, "ClassId", "ClassName", classId);
            ViewBag.SelectedClassId = classId;

            return View(students.ToList());
        }

        public ActionResult Create()
        {
            ViewBag.ClassIds = new MultiSelectList(db.Classes, "ClassId", "ClassName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student student, int[] ClassIds)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Check if a student with the same RegistrationNumber already exists
                    var existingStudent = db.Students
                        .Include(s => s.StudentClasses)
                        .FirstOrDefault(s => s.RegistrationNumber == student.RegistrationNumber);

                    if (existingStudent != null)
                    {
                        // If student exists, assign them to new classes (if not already assigned)
                        foreach (int classId in ClassIds ?? new int[] { })
                        {
                            bool alreadyAssigned = existingStudent.StudentClasses
                                .Any(sc => sc.ClassId == classId);

                            if (!alreadyAssigned)
                            {
                                db.StudentClasses.Add(new StudentClass
                                {
                                    StudentId = existingStudent.StudentId,
                                    ClassId = classId
                                });
                            }
                        }

                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Student already exists. Assigned to new class successfully.";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        // Create new student
                        student.StudentClasses = new List<StudentClass>();
                        foreach (int classId in ClassIds ?? new int[] { })
                        {
                            student.StudentClasses.Add(new StudentClass
                            {
                                ClassId = classId
                            });
                        }

                        db.Students.Add(student);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Student created and assigned to class successfully.";
                        return RedirectToAction("Index");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred: " + ex.Message);
                }
            }

            // If we reach here, redisplay the form with selected values
            ViewBag.ClassIds = new MultiSelectList(db.Classes, "ClassId", "ClassName", ClassIds);
            return View(student);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.Students.Include(s => s.StudentClasses).FirstOrDefault(s => s.StudentId == id);
            if (student == null) return HttpNotFound();

            var selectedClassIds = student.StudentClasses.Select(sc => sc.ClassId).ToArray();
            ViewBag.ClassIds = new MultiSelectList(db.Classes, "ClassId", "ClassName", selectedClassIds);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Student updatedStudent, int[] ClassIds)
        {
            if (ModelState.IsValid)
            {
                // Check for duplicate registration number (excluding current)
                bool regNumberConflict = db.Students.Any(s =>
                    s.StudentId != updatedStudent.StudentId &&
                    s.RegistrationNumber == updatedStudent.RegistrationNumber);

                if (regNumberConflict)
                {
                    ModelState.AddModelError("", "Registration number already exists.");
                    ViewBag.ClassIds = new MultiSelectList(db.Classes, "ClassId", "ClassName", ClassIds);
                    return View(updatedStudent);
                }

                // Get existing student from DB including navigation properties
                var studentInDb = db.Students
                    .Include(s => s.StudentClasses)
                    .FirstOrDefault(s => s.StudentId == updatedStudent.StudentId);

                if (studentInDb == null)
                {
                    return HttpNotFound();
                }

                // Update scalar properties
                studentInDb.Name = updatedStudent.Name;
                studentInDb.RegistrationNumber = updatedStudent.RegistrationNumber;

                // Sync classes
                var selectedClassIds = ClassIds ?? new int[] { };
                var currentClassIds = studentInDb.StudentClasses.Select(sc => sc.ClassId).ToList();

                // Remove unselected classes
                foreach (var existing in studentInDb.StudentClasses.Where(sc => !selectedClassIds.Contains(sc.ClassId)).ToList())
                {
                    db.StudentClasses.Remove(existing);
                }

                // Add new selected classes
                foreach (var classId in selectedClassIds)
                {
                    if (!currentClassIds.Contains(classId))
                    {
                        db.StudentClasses.Add(new StudentClass
                        {
                            StudentId = studentInDb.StudentId,
                            ClassId = classId
                        });
                    }
                }

                db.SaveChanges();
                TempData["SuccessMessage"] = "Student updated successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.ClassIds = new MultiSelectList(db.Classes, "ClassId", "ClassName", ClassIds);
            return View(updatedStudent);
        }

        public ActionResult Delete(int id)
        {
            var student = db.Students.Find(id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int studentId)
        {
            var student = db.Students.Include(s => s.StudentClasses).FirstOrDefault(s => s.StudentId == studentId);
            if (student == null) return HttpNotFound();

            // Remove associated StudentClass entries
            foreach (var sc in student.StudentClasses.ToList())
            {
                db.StudentClasses.Remove(sc);
            }

            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
