using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Green_Bakery_Project.Controllers
{
    public class AdminPanelController : Controller
    {
        
        // GET: AdminPanel
        public ActionResult Dashboard()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            return View();
        }
    }
}