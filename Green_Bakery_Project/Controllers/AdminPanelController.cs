using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Globalization;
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
                orders = db.OrdersTable
                    .Include(order => order.Customer)
                    .Include(order => order.OrderProducts.Select(item => item.Product))
                    .OrderBy(order => order.OrderId)
                    .ToList();
            }
            return View(orders);
        }
        public ActionResult AddOrder()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            var order = new Order();
            using (var db = new Green_Bakery_DbContext())
            {
                PopulateAddOrderOptions(db, null, new Dictionary<int, int>());
            }

            return View(order);
        }

        public ActionResult AddProduct()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            return View(new Product { ProductStatus = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddProduct([Bind(Include = "ProductName,ProductPrice,ProductInfo,ProductStatus,ProductStock")] Product product)
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            var priceText = (product.ProductPrice ?? string.Empty).Trim();
            var normalizedPrice = priceText.Replace(',', '.');
            decimal price;
            if (!decimal.TryParse(normalizedPrice, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price)
                || price <= 0
                || decimal.Round(price, 2) != price)
            {
                ModelState.AddModelError("ProductPrice", "Fiyat sıfırdan büyük olmalı ve en fazla iki ondalık basamak içermelidir.");
            }
            else
            {
                product.ProductPrice = price.ToString("0.##", CultureInfo.InvariantCulture);
            }

            if (ModelState.IsValid)
            {
                using (var db = new Green_Bakery_DbContext())
                {
                    db.ProductsTable.Add(product);
                    db.SaveChanges();
                }

                TempData["ProductSuccessMessage"] = "Ürün başarıyla eklendi.";
                return RedirectToAction("Products");
            }

            return View(product);
        }

        [HttpGet]
        public ActionResult EditProduct(int? id)
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            if (!id.HasValue || id.Value <= 0)
            {
                return HttpNotFound();
            }

            using (var db = new Green_Bakery_DbContext())
            {
                var product = db.ProductsTable.Find(id.Value);
                if (product == null)
                {
                    return HttpNotFound();
                }

                return View(product);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProduct(int id, [Bind(Include = "ProductName,ProductPrice,ProductInfo,ProductStatus,ProductStock")] Product product)
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            var priceText = (product.ProductPrice ?? string.Empty).Trim();
            var normalizedPrice = priceText.Replace(',', '.');
            decimal price;
            if (!decimal.TryParse(normalizedPrice, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price)
                || price <= 0
                || decimal.Round(price, 2) != price)
            {
                ModelState.AddModelError("ProductPrice", "Fiyat sıfırdan büyük olmalı ve en fazla iki ondalık basamak içermelidir.");
            }
            else
            {
                product.ProductPrice = price.ToString("0.##", CultureInfo.InvariantCulture);
            }

            using (var db = new Green_Bakery_DbContext())
            {
                var existingProduct = db.ProductsTable.Find(id);
                if (existingProduct == null)
                {
                    return HttpNotFound();
                }

                if (!ModelState.IsValid)
                {
                    return View(product);
                }

                existingProduct.ProductName = product.ProductName;
                existingProduct.ProductPrice = product.ProductPrice;
                existingProduct.ProductInfo = product.ProductInfo;
                existingProduct.ProductStatus = product.ProductStatus;
                existingProduct.ProductStock = product.ProductStock;
                db.SaveChanges();
            }

            TempData["ProductSuccessMessage"] = "Ürün bilgileri güncellendi.";
            return RedirectToAction("Products");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProductStock(int productId, int productStock)
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            if (!ModelState.IsValid || productStock < 0)
            {
                TempData["ProductErrorMessage"] = "Stok miktarı 0 veya daha büyük bir tam sayı olmalıdır.";
                return RedirectToAction("Products");
            }

            using (var db = new Green_Bakery_DbContext())
            {
                var product = db.ProductsTable.Find(productId);
                if (product == null)
                {
                    TempData["ProductErrorMessage"] = "Stok güncellenecek ürün bulunamadı.";
                    return RedirectToAction("Products");
                }

                product.ProductStock = productStock;
                db.SaveChanges();
            }

            TempData["ProductSuccessMessage"] = "Ürün stoğu güncellendi.";
            return RedirectToAction("Products");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddOrder([Bind(Include = "CustomerId,Address,IsGift")] Order order, Dictionary<int, int> productQuantities)
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            productQuantities = productQuantities ?? new Dictionary<int, int>();
            var requestedQuantities = productQuantities.Where(item => item.Value > 0).ToDictionary(item => item.Key, item => item.Value);

            if (requestedQuantities.Count == 0)
            {
                ModelState.AddModelError("productQuantities", "En az bir ürün için adet seçin.");
            }
            if (productQuantities.Any(item => item.Value < 0))
            {
                ModelState.AddModelError("productQuantities", "Ürün adetleri negatif olamaz.");
            }
            if (string.IsNullOrWhiteSpace(order.Address))
            {
                ModelState.AddModelError("Address", "Teslimat adresi zorunludur.");
            }

            var totalQuantity = requestedQuantities.Values.Aggregate(0L, (total, quantity) => total + quantity);
            if (totalQuantity > int.MaxValue)
            {
                ModelState.AddModelError("productQuantities", "Sipariş toplam adedi sınırı aşıyor.");
            }

            using (var db = new Green_Bakery_DbContext())
            {
                if (!db.UsersTable.Any(user => user.UserId == order.CustomerId))
                {
                    ModelState.AddModelError("CustomerId", "Geçerli bir müşteri seçin.");
                }

                var requestedProductIds = requestedQuantities.Keys.ToArray();
                var products = db.ProductsTable
                    .Where(product => requestedProductIds.Contains(product.ProductId) && product.ProductStatus)
                    .ToList();

                if (products.Count != requestedProductIds.Length)
                {
                    ModelState.AddModelError("productQuantities", "Seçilen ürünlerden biri artık mevcut değil veya satışta değil.");
                }

                foreach (var product in products)
                {
                    var requestedQuantity = requestedQuantities[product.ProductId];
                    if (product.ProductStock < requestedQuantity)
                    {
                        ModelState.AddModelError("productQuantities", product.ProductName + " için stok yetersiz. Mevcut stok: " + product.ProductStock + ", istenen adet: " + requestedQuantity + ".");
                    }
                }

                if (ModelState.IsValid)
                {
                    order.Quantity = (int)totalQuantity;
                    foreach (var product in products)
                    {
                        var requestedQuantity = requestedQuantities[product.ProductId];
                        product.ProductStock -= requestedQuantity;
                        order.OrderProducts.Add(new OrderProduct
                        {
                            Product = product,
                            Quantity = requestedQuantity
                        });
                    }

                    db.OrdersTable.Add(order);
                    db.SaveChanges();
                    TempData["OrderSuccessMessage"] = "Sipariş başarıyla oluşturuldu.";
                    return RedirectToAction("Orders");
                }

                PopulateAddOrderOptions(db, order.CustomerId, productQuantities);
            }

            return View(order);
        }

        private void PopulateAddOrderOptions(Green_Bakery_DbContext db, int? selectedCustomerId, IDictionary<int, int> selectedProductQuantities)
        {
            var customers = db.UsersTable.OrderBy(user => user.UserName).ToList();
            var products = db.ProductsTable
                .Where(product => product.ProductStatus)
                .OrderBy(product => product.ProductName)
                .ToList();

            ViewBag.CustomerOptions = new SelectList(customers, "UserId", "UserName", selectedCustomerId);
            ViewBag.Products = products;
            ViewBag.SelectedProductQuantities = selectedProductQuantities;
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Admin");
        }
    }
}