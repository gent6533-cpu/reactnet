using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace crudoperation.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult select()
        {
            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=crudoperation;Integrated Security=True;Encrypt=False;");
            SqlCommand cmd = new SqlCommand("SelectUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            conn.Open();
            da.Fill(ds);
            string List = JsonConvert.SerializeObject(ds, Formatting.Indented);
            return Json(List, JsonRequestBehavior.AllowGet);
        }
        public JsonResult insert(string UserName,string FatherName)
        {
            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=crudoperation;Integrated Security=True;Encrypt=False;");
            SqlCommand cmd = new SqlCommand("InsertUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar) { Value = UserName });
            cmd.Parameters.Add(new SqlParameter("@FatherName", SqlDbType.NVarChar) { Value = FatherName });
            conn.Open();
            int Result = cmd.ExecuteNonQuery();
            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult update(string UserName,string FatherName,string UserId)
        {
            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=crudoperation;Integrated Security=True;Encrypt=False;");
            SqlCommand cmd = new SqlCommand("UpdateUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar) { Value = UserName });
            cmd.Parameters.Add(new SqlParameter("@FatherName", SqlDbType.NVarChar) { Value = FatherName });
            cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.NVarChar) { Value = UserId });
            conn.Open();
            int Result = cmd.ExecuteNonQuery();
            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult delete(string UserId)
        {
            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=crudoperation;Integrated Security=True;Encrypt=False;");
            SqlCommand cmd = new SqlCommand("DeleteUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.NVarChar) { Value = UserId });
            conn.Open();
            int Result = cmd.ExecuteNonQuery();
            return Json(Result, JsonRequestBehavior.AllowGet);
        }
    }
}