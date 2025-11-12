using System.Web.Mvc;
using System.Web.Routing;

namespace StudentAttendanceSystem
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Custom routes (optional)
            routes.MapRoute(
                name: "Dashboard",
                url: "dashboard",
                defaults: new { controller = "Home", action = "Dashboard" }
            );

            routes.MapRoute(
                name: "MarkAttendance",
                url: "attendance/mark/{studentId}",
                defaults: new { controller = "Attendance", action = "Mark", studentId = UrlParameter.Optional }
            );

            // Default route (fallback)
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Dashboard", id = UrlParameter.Optional }
            );
        }
    }
}
