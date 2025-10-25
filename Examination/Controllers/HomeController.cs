using System.Data;
using System.Diagnostics;
using Examination.Models;
using Examination.Models.LoginDetails;
using Examination.SQLHelpers;
using Microsoft.AspNetCore.Mvc;

namespace Examination.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        DataTable dt=new DataTable();
        SqlHelper sqlHelper=new SqlHelper();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginDetail login)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (login.UserType == "Admin")
                    {
                        dt = sqlHelper.Authentication(login);
                        if (Convert.ToBoolean(dt.Rows[0][0]) == true)
                        {
                            HttpContext.Session.SetString("isAdminLogin", dt.ToString());
                            return RedirectToAction("Admin", "Admin", new { area = "Admin" });
                        }
                    }
                    else if (login.UserType == "User")
                    {
                        dt = sqlHelper.Authentication(login);
                        if (Convert.ToBoolean(dt.Rows[0][0]) == true)
                        {
                            HttpContext.Session.SetString("isUserLogin", dt.ToString());
                            return RedirectToAction("User", "Users", new { area = "Users" });
                        }
                    }
                    TempData["LogMessage"] = "Invalid UserName and Password !!";
                    return RedirectToAction("Login");
                }
                catch (Exception ex) { }
            }
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
