using System.Linq;
using System.Web.Mvc;
using Green_Bakery_Project.Models;
using Green_Bakery_Project.Models.Account;

namespace Green_Bakery_Project.Controllers
{
    public class AdminController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return View(new Admin());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Admin model)
        {
            if (model == null)
            {
                return new HttpStatusCodeResult(400);
            }

            if (string.IsNullOrWhiteSpace(model.Username))
            {
                ModelState.AddModelError(nameof(model.Username), "Kullanıcı adı boş olamaz.");
            }

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "Şifre boş olamaz.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Admin admin;
            using (var db = new Green_Bakery_DbContext())
            {
                admin = db.AdminsTable.FirstOrDefault(a => a.Username == model.Username && a.Password == model.Password);
            }

            if (admin == null)
            {
                ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
                return View(model);
            }

            

            Session["AdminId"] = admin.AdminId;
            Session["AdminUsername"] = admin.Username;
            return RedirectToAction("Dashboard", "AdminPanel");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Admin");
        }

    }
}