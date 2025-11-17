using ShopChanel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ShopChanel.Controllers
{
    public class CartController : Controller
    {
        private DBChanelEntities db = new DBChanelEntities();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int ProductID)
        {
            var product = db.Products.Find(ProductID);
            if (product == null) return HttpNotFound();

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

            var existing = cart.FirstOrDefault(c => c.ProductID == product.ProductID);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    NamePro = product.NamePro,
                    Price = Convert.ToDecimal(product.Price),
                    ImagePro = product.ImagePro,
                    Quantity = 1
                });
            }

            Session["Cart"] = cart;
            return Redirect(Request.UrlReferrer?.ToString() ?? Url.Action("Index", "Shop"));
        }

        public ActionResult Index()
        {
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(int productId, int quantity)
        {
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProductID == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int productId)
        {
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            var item = cart.FirstOrDefault(c => c.ProductID == productId);
            if (item != null)
            {
                cart.Remove(item);
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Clear()
        {
            Session["Cart"] = new List<CartItem>();
            return RedirectToAction("Index");
        }
    }
}