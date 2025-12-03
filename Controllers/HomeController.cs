using System.Web.Mvc;

namespace PawConnect.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            // Redirect logged-in users to their respective dashboards
            if (Session["UserId"] != null && Session["Role"] != null)
            {
                string role = Session["Role"].ToString();

                if (role == "Adopter")
                {
                    return RedirectToAction("Index", "AdopterDashboard");
                }
                else if (role == "Shelter")
                {
                    return RedirectToAction("Index", "ShelterDashboard");
                }
            }

            // Redirect admin to admin dashboard
            if (Session["AdminId"] != null)
            {
                return RedirectToAction("Index", "AdminDashboard");
            }

            // Show homepage only for non-logged-in users
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}