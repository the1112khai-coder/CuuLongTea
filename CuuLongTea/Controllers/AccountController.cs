using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using CuuLongTea.Models;

namespace CuuLongTea.Controllers
{
    public class AccountController : ShopController
    {
        [Authorize, ActionName("Profile")]
        public ActionResult MyProfile()
        {
            var id = CustomerId;
            var account = Db.Customers.SingleOrDefault(c => c.Id == id);
            if (account == null)
            {
                FormsAuthentication.SignOut();
                return RedirectToAction("Login");
            }
            ViewBag.Saved = Db.Drinks.Where(d => d.Active &&
                Db.Favorites.Any(f => f.CustomerId == id && f.DrinkId == d.Id)).ToList();
            return View(account);
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public ActionResult UpdateProfile(string fullName, string currentPassword, string newPassword)
        {
            var id = CustomerId;
            var account = Db.Customers.Single(c => c.Id == id);
            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 80)
                TempData["Result"] = "Hãy kiểm tra họ tên.";
            else if (!string.IsNullOrEmpty(newPassword) && (newPassword.Length < 8 || newPassword.Length > 128 ||
                string.IsNullOrEmpty(currentPassword) || !Passwords.Matches(currentPassword, account.PasswordHash)))
                TempData["Result"] = "Kiểm tra mật khẩu hiện tại và mật khẩu mới (8–128 ký tự).";
            else
            {
                account.FullName = fullName.Trim();
                if (!string.IsNullOrEmpty(newPassword)) account.PasswordHash = Passwords.Hash(newPassword);
                Db.SaveChanges();
                TempData["Result"] = "Đã cập nhật tài khoản.";
            }
            return RedirectToAction("Profile");
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public ActionResult SaveDrink(int id, bool remove = false)
        {
            var user = CustomerId;
            var saved = Db.Favorites.SingleOrDefault(f => f.CustomerId == user && f.DrinkId == id);
            if (remove && saved != null) Db.Favorites.Remove(saved);
            if (!remove && saved == null && Db.Drinks.Any(d => d.Id == id && d.Active))
                Db.Favorites.Add(new Favorite { CustomerId = user, DrinkId = id });
            Db.SaveChanges();
            return RedirectToAction("Profile");
        }

        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        private ActionResult SignIn(Customer customer, string returnUrl)
        {
            FormsAuthentication.SetAuthCookie(customer.Id.ToString(), false);
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("History", "Orders");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Login(LoginInput input, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(input);
            var email = input.Email.Trim().ToLowerInvariant();
            var customer = Db.Customers.SingleOrDefault(c => c.Email == email);
            if (customer != null && Passwords.Matches(input.Password, customer.PasswordHash))
                return SignIn(customer, returnUrl);
            ModelState.AddModelError("", "Email hoặc mật khẩu chưa đúng.");
            return View(input);
        }

        public ActionResult Register(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Register(RegisterInput input, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(input);
            var customer = new Customer
            {
                FullName = input.FullName.Trim(), Email = input.Email.Trim().ToLowerInvariant(),
                PasswordHash = Passwords.Hash(input.Password)
            };
            Db.Customers.Add(customer);
            try { Db.SaveChanges(); }
            catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException sql &&
                                              (sql.Number == 2627 || sql.Number == 2601))
            {
                ModelState.AddModelError("Email", "Email này đã đăng ký. Bạn đăng nhập nhé.");
                return View(input);
            }
            return SignIn(customer, returnUrl);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }
    }
}
