using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Security;
using System.Web.Security;
using ShopChanel.Models;
using System.Linq;


namespace ShopChanel.Controllers
{
    public class AccountController : Controller
    {
        DBChanelEntities db = new DBChanelEntities();
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginViewModel creDentials)
        {
            bool userExist = db.Accounts.Any(m => m.UserName == creDentials.Name && m.Password == creDentials.Password);
            Account user = db.Accounts.FirstOrDefault(m => m.UserName == creDentials.Name && m.Password == creDentials.Password);
            if (userExist)
            {
                FormsAuthentication.SetAuthCookie(user.UserName, false);
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", "Tài khoản hoặc mật khẩu sai");
            return View();
        }
        [HttpPost]
        public ActionResult SignUp(Account userInfor)
        {
            db.Accounts.Add(userInfor);
            db.SaveChanges();
            return RedirectToAction("Login");
        }
        public ActionResult SignOut()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index","Home");
        }
    }
}