using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Green_Bakery_Project.Models;
using Green_Bakery_Project.Models.Shop;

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
        public ActionResult Products()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            List<Product> products;
            using (var db = new Green_Bakery_DbContext())
            {
                products = db.ProductsTable.OrderBy(product => product.ProductName).ToList();
            }

            return View(products);
        }
        public ActionResult Orders()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            List<Order> orders;
            using (var db = new Green_Bakery_DbContext())
            {
                orders = db.OrdersTable.OrderBy(order => order.OrderId).ToList();
            }
            return View(orders);
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Admin");
        }
    }
}