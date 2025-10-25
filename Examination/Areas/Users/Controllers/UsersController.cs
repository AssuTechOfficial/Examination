using Examination.Models.Database.ExamData;
using Examination.Models.PaymentGetway;
using Examination.Models.RegistrationDetails;
using Examination.SQLHelpers;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Org.BouncyCastle.Cms;
using Razorpay.Api;
using System.Data;
using System.Net;
using System.Web;


namespace Examination.Areas.Users.Controllers
{
    [Area("Users")]
    public class UsersController : Controller
    {
        SqlHelper helpers = new SqlHelper();
        DataSet ds = new DataSet();
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult User()
        {
            if (HttpContext.Session.GetString("isUserLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            return View();
        }
        public IActionResult LogOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Home", new { area = "" });
        }
        [HttpGet]
        public IActionResult Registration()
        { 
            return View();
        }
        [HttpPost]
        public IActionResult Registration(RegistrationDetail registration)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@Action", "Registration"));
            parameters.Add(new SqlParameter("@Field1", registration.FullName));
            parameters.Add(new SqlParameter("@Field2", registration.Email));
            parameters.Add(new SqlParameter("@Field3", registration.Mobile));
            parameters.Add(new SqlParameter("@Field4", registration.Password));
            int result = helpers.ExecuteNonQuery("sp_ManageUser", parameters.ToArray());
            if(result > 0)
            {
                ViewBag.Message = "Registration Successful !!";
            }
            else
            {
                ViewBag.Message = "Registration Failed !!";
            } 
            return RedirectToAction("Registration"); 
        }
        [HttpGet]
        public IActionResult ExamForm(int id)
        {
            if (HttpContext.Session.GetString("isUserLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@Action", "GetExamDetails"));
            parameters.Add(new SqlParameter("@Field", id));
            ds = helpers.ExecuteProcedure("sp_ManageUser", parameters.ToArray());
            var model = new ExamDetails()
            {
                RegistrationCourse = ds.Tables[0].Rows[0]["Course"].ToString(), 
                Fee = Convert.ToDecimal(ds.Tables[0].Rows[0]["Fee"].ToString()),
                ExamDate= Convert.ToDateTime(ds.Tables[0].Rows[0]["ExamDate"]).ToString("yyyy-MM-dd"),
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult ExamForm(ExamDetails exam)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter("@Action", "ExamForm"));
                parameters.Add(new SqlParameter("@Field1", exam.StudentName));
                parameters.Add(new SqlParameter("@Field2", exam.RegistrationNumber));
                parameters.Add(new SqlParameter("@Field3", exam.RegistrationCourse));
                parameters.Add(new SqlParameter("@Field4", exam.Fee));
                parameters.Add(new SqlParameter("@Field5", exam.ExamDate));
                parameters.Add(new SqlParameter("@Field6", exam.FillDate));
                parameters.Add(new SqlParameter("@Field7", exam.Remark));
                parameters.Add(new SqlParameter("@Field8", exam.Mobile));
                helpers.ExecuteNonQuery("sp_ManageUser", parameters.ToArray());
                DataTable dt = helpers.SelectGetData("select max(id) as id from tbl_FillForm");
                Dictionary<string, string> payment = new Dictionary<string, string>()
                {
                    {"Id",dt.Rows[0]["id"].ToString()},
                    {"Amount",exam.Fee.ToString() },
                    {"Name", exam.StudentName},
                    {"Mobile", exam.Mobile.ToString()},
                    {"ExamDate",exam.ExamDate },
                    {"Course",exam.RegistrationCourse },
                    {"RegistrationNo",exam.RegistrationNumber }
                };
                string jsonData = JsonConvert.SerializeObject(payment);
                HttpContext.Session.SetString("PaymentData", jsonData);
            }
            catch (Exception ex) { }
            return RedirectToAction("PaymentGetway");

        }
        #region List
        [HttpGet]
        public IActionResult ExamList()
        {
            if (HttpContext.Session.GetString("isUserLogin") == null)
            {
                return RedirectToAction("Login", "Home", new { area = "" });
            }
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@Action", "GetExamDetails"));
            ds = helpers.ExecuteProcedure("sp_ManageUser", parameters.ToArray());
            return View(ds.Tables[0]);
        }
        [HttpPost]
        public IActionResult ExamList(int id)
        {
            return RedirectToAction("ExamForm", new { id = id });
        }
        #endregion
        public IActionResult PaymentGetway()
        {
            try
            {
                string jsonData = HttpContext.Session.GetString("PaymentData");
                Dictionary<string, string> payment = new Dictionary<string, string>();
                payment = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonData);
                Random generator = new Random();
                string r = generator.Next(0, 999999).ToString("D6");
                string reciept_id = "rcptid" + r;
                int Amount = (int)(Convert.ToDecimal(payment["Amount"]) * 100);
                Dictionary<string, object> options = new Dictionary<string, object>();
                options.Add("amount", Convert.ToString(Amount));
                options.Add("currency", "INR");
                options.Add("receipt", reciept_id);
                payment["receipt"] = reciept_id;
                HttpContext.Session.SetString("PaymentData", JsonConvert.SerializeObject(payment));

                RazorpayClient client = new RazorpayClient(RazorPayConfig.Merchant_Key, RazorPayConfig.Merchant_ID);
                Order order = client.Order.Create(options);
                paymentGetway vm = new paymentGetway()
                {
                    OrderId = order["id"].ToString(),
                    Amount = Amount,
                    Name = payment["Name"],
                    Mobile = Convert.ToInt64(payment["Mobile"])
                };
                return View(vm);
            }
            catch (Exception) { }
            return View();
        }
        public IActionResult CheckOut(paymentGetway paymentGetway)
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                string paymentId = paymentGetway.payment_id;
                string OrderID = paymentGetway.OrderId;
                string Signature = paymentGetway.signature;
                RazorpayClient client = new RazorpayClient(RazorPayConfig.Merchant_Key, RazorPayConfig.Merchant_ID);
                Payment payment = client.Payment.Fetch(paymentId);
                string method = Convert.ToString(payment["method"]);
                string status = Convert.ToString(payment["status"]);
                decimal amount = (Convert.ToDecimal(payment["amount"]) / 100);
                string jsonData = HttpContext.Session.GetString("PaymentData");
                Dictionary<string, string> data = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonData);
                data["paymentId"] = paymentId;
                data["method"] = method;
                HttpContext.Session.SetString("PaymentData", JsonConvert.SerializeObject(data));

                helpers.InsertQuery("Insert Into PaymentGetwayResponse(PaymentID,OrderId,RecieptId,UserId,Fee,Currency,Status,Request,Response,PaidDate,Signature,Paymentmethod) values('" + paymentId + "','" + OrderID + "','" + data["receipt"] + "','" + data["Id"] + "','" + amount + "','INR','" + status + "','RazorPay','Success',Getdate(),'" + Signature + "','" + method + "')");
                if (status == "captured")
                {
                    helpers.InsertQuery("Update tbl_FillForm set isSuccess=1 where Id='" + data["Id"] + "'");
                    return RedirectToAction("Recipt");
                }
            }
            catch (Exception ex) { }
            return View();
        }
        public IActionResult Recipt()
        {
            string jsonData = HttpContext.Session.GetString("PaymentData");
            Dictionary<string, string> data = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonData);
            return View(data);  
        }

    }
}
