using System;
using System.Web.Mvc;
using PhoneShop.Data;
using PhoneShop.Models;

namespace PhoneShop.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index(int page = 1, string search = null, int? type = null)
        {
            var data  = DatabaseHelper.GetProductsPaged(page, 12, search, type);
            var types = DatabaseHelper.GetAllProductTypes();
            ViewBag.ProductTypes = types;
            ViewBag.CurrentType  = type;
            return View(data);
        }

        public ActionResult ProductDetail(int id)
        {
            var product = DatabaseHelper.GetProductByID(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }
    }

    public class AccountController : Controller
    {
        public ActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            var hash = HashPassword(model.Password);
            var user = DatabaseHelper.GetUserByCredentials(model.Username, hash);

            if (user == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng!");
                return View(model);
            }

            Session["UserID"]   = user.UserID;
            Session["Username"] = user.Username;
            Session["FullName"] = user.FullName;
            Session["Role"]     = user.Role;

            if (user.Role == "Admin")
                return RedirectToAction("Index", "Product");

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (DatabaseHelper.UsernameExists(model.Username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại!");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                Password = HashPassword(model.Password),
                FullName = model.FullName,
                Email    = model.Email,
                Phone    = model.Phone
            };
            DatabaseHelper.RegisterUser(user);
            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash  = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
