using StudentAttendanceSystem.Models;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

public class ClassController : Controller
{
    private AppDbContext db = new AppDbContext();

    // GET: Class
    public ActionResult Index() => View(db.Classes.ToList());

    // GET: Class/Create
    public ActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(Class cls)
    {
        if (ModelState.IsValid)
        {
            // Check if class with same name already exists (case-insensitive)
            bool exists = db.Classes.Any(c => c.ClassName.ToLower() == cls.ClassName.ToLower());

            if (exists)
            {
                ModelState.AddModelError("ClassName", "Class name already exists.");
                return View(cls);
            }

            db.Classes.Add(cls);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(cls);
    }



    // GET: Class/Edit/5
    public ActionResult Edit(int id)
    {
        var cls = db.Classes.Find(id);
        if (cls == null) return HttpNotFound();
        return View(cls);
    }
    // POST: Class/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(Class cls)
    {
        if (ModelState.IsValid)
        {
            // Check for duplicate class name (excluding current)
            bool exists = db.Classes.Any(c =>
                c.ClassId != cls.ClassId && c.ClassName.ToLower() == cls.ClassName.ToLower());

            if (exists)
            {
                ModelState.AddModelError("ClassName", "Class name already exists.");
                return View(cls);
            }

            db.Entry(cls).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(cls);
    }

    public ActionResult Delete(int? id)
    {
        if (id == null)
        {
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }

        var classEntity = db.Classes.Find(id);
        if (classEntity == null)
        {
            return HttpNotFound();
        }

        return View(classEntity);
    }


    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int id)
    {
        var cls = db.Classes.Find(id);
        if (cls == null) return HttpNotFound();

        // Check if this class has any related attendance records
        bool hasAttendance = db.Attendances.Any(a => a.ClassId == id);
        if (hasAttendance)
        {
            // Store error message temporarily (e.g., using TempData)
            TempData["DeleteError"] = "Cannot delete this class because it has attendance records.";
            return RedirectToAction("Delete", new { id = id });
        }

        db.Classes.Remove(cls);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

}
