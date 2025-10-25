using Examination.Models.Database.Courses;
using Examination.Models.Database.ExamData;
using Examination.SQLHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Data;

namespace Examination.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminController : Controller
    {
        SqlHelper helpers = new SqlHelper();
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Admin()
        {
            if (HttpContext.Session.GetString("isAdminLogin") == null) {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            dt = helpers.SelectGetData("sp_AdminDashBoard");
             
            return View(dt);
        }
        public IActionResult LogOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Home", new { area = "" });
        }
        #region Users Report
        public IActionResult UsersReport()
        {
            if (HttpContext.Session.GetString("isAdminLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            dt = helpers.SelectGetData("sp_Report 'Users'");

            return View(dt);
        }
        #endregion
        #region Transcation Report
        public IActionResult TranscationReport()
        {
            if (HttpContext.Session.GetString("isAdminLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            dt = helpers.SelectGetData("sp_Report 'Transcation'");

            return View(dt);
        }
        #endregion
        #region Course Report
        public IActionResult CourseReport()
        {
            if (HttpContext.Session.GetString("isAdminLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            dt = helpers.SelectGetData("sp_Report 'Course'");

            return View(dt);
        }
        #endregion
        #region Course List
        public IActionResult CourseList()
        {
            if (HttpContext.Session.GetString("isAdminLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            Course course = new Course();
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@Action", "GetCourse"));
            ds = helpers.ExecuteProcedure("[sp_ManageAdmin]", parameters.ToArray());
            return View(ds.Tables[0]);
        }
        [HttpPost]
        public IActionResult CourseList(int id)
        {
            return RedirectToAction("EditCourse", new { id = id });
        }
        #endregion
        #region Add Course
        public IActionResult AddCourse()
        {
            if (HttpContext.Session.GetString("isAdminLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            return View();
        }
        [HttpPost]
        public IActionResult AddCourse(Course courses)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter("@Action", "AddCourse"));
                parameters.Add(new SqlParameter("@Field1", courses.course));
                parameters.Add(new SqlParameter("@Field2", courses.StartDate));
                parameters.Add(new SqlParameter("@Field3", courses.EndDate));
                parameters.Add(new SqlParameter("@Field4", courses.Fee));
                parameters.Add(new SqlParameter("@Field5", courses.ExamDate));
                int i = helpers.ExecuteNonQuery("sp_ManageAdmin", parameters.ToArray());
                if (i > 0)
                {
                    ViewBag.Message = "Course Added Succesful !!";
                }
                else
                {
                    ViewBag.Message = "Something went wrong !!";
                }
            }
            catch (Exception ex) { }
            return RedirectToAction("AddCourse"); 
        }
        #endregion
        #region Edit Course
        [HttpGet]
        public IActionResult EditCourse(int id)
        {
            if (HttpContext.Session.GetString("isAdminLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@Action", "GetCourse"));
            parameters.Add(new SqlParameter("@Field", id));
            ds = helpers.ExecuteProcedure("[sp_ManageAdmin]", parameters.ToArray());
            var model = new Course()
            {
                course = ds.Tables[0].Rows[0]["Course"].ToString(),
                Fee = Convert.ToDecimal(ds.Tables[0].Rows[0]["Fee"].ToString()),
                ExamDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["ExamDate"]).ToString("yyyy-MM-dd"),
                StartDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["StartDate"]).ToString("yyyy-MM-dd"),
                EndDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["EndDate"]).ToString("yyyy-MM-dd"),
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult EditCourse(Course courses)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter("@Action", "EditCourse"));
                parameters.Add(new SqlParameter("@Field", courses.Id));
                parameters.Add(new SqlParameter("@Field1", courses.course));
                parameters.Add(new SqlParameter("@Field2", courses.StartDate));
                parameters.Add(new SqlParameter("@Field3", courses.EndDate));
                parameters.Add(new SqlParameter("@Field4", courses.Fee));
                parameters.Add(new SqlParameter("@Field5", courses.ExamDate));
                int i = helpers.ExecuteNonQuery("sp_ManageAdmin", parameters.ToArray());
                if (i > 0)
                {
                    TempData["Message"] = "Course Edit Succesful !!";
                }
                else
                {
                    TempData["Message"] = "Something went wrong !!";
                }
            }
            catch (Exception ex) { }
            return RedirectToAction("EditCourse");
        }
        #endregion
        #region Delete Course
        [HttpPost]
        public IActionResult DeleteCourse(int id)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@Action", "DeleteCourse"));
            parameters.Add(new SqlParameter("@Field", id));
            ds = helpers.ExecuteProcedure("[sp_ManageAdmin]", parameters.ToArray());
            return RedirectToAction("CourseList");
        }
        #endregion
    }
}
