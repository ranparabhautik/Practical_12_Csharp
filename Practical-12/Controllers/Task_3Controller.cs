using Practical_12.Models;
using Practical_12.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_12.Controllers
{
    public class Task_3Controller : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

       
        public ActionResult Index()
        {
            List<EmployeeV3> list = new List<EmployeeV3>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_GetEmployees", con);

                cmd.CommandType =CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmployeeV3 emp = new EmployeeV3();

                    emp.Id =
                        Convert.ToInt32(dr["EmployeeId"]);



                    emp.FirstName =
                        dr["FirstName"].ToString();

                    emp.MiddleName =
                        dr["MiddleName"].ToString();

                    emp.LastName =
                        dr["LastName"].ToString();


                    emp.DOB =
                        Convert.ToDateTime(dr["DOB"]);

                    emp.MobileNumber =
                        dr["MobileNumber"].ToString();

                    emp.Address =
                        dr["Address"].ToString();

                    emp.Salary =
                        Convert.ToDecimal(dr["Salary"]);

                    list.Add(emp);
                }
            }

            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            List<DesignationV3> designations = new List<DesignationV3>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Designation";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DesignationV3 d = new DesignationV3();

                    d.Id =  Convert.ToInt32(dr["Id"]);

                    d.DesignationName =
                        dr["Designation"].ToString();

                    designations.Add(d);
                }
            }

            ViewBag.Designations = new SelectList(designations,"Id","DesignationName");

            return View();
        }

       

        [HttpPost]
        public ActionResult Create(Employee emp)
        {
            using (SqlConnection con =
                new SqlConnection(cs))
            {
                SqlCommand cmd =  new SqlCommand("sp_InsertEmployee",con);

                cmd.CommandType =CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FirstName",emp.FirstName);

                cmd.Parameters.AddWithValue("@MiddleName",(object)emp.MiddleName?? DBNull.Value);

                cmd.Parameters.AddWithValue("@LastName",emp.LastName);

                cmd.Parameters.AddWithValue("@DOB",emp.DOB);

                cmd.Parameters.AddWithValue("@MobileNumber",emp.MobileNumber);

                cmd.Parameters.AddWithValue("@Address",(object)emp.Address?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@Salary",
                    emp.Salary);


                con.Open();

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

    }
}