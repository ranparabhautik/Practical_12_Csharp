using Practical_12.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Practical_12.Controllers
{
    public class Task_2Controller : Controller
    {
        // GET: Task_2
        string connstr = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        public ActionResult Index()
        {
            List<Employee> employeeList = new List<Employee>();
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                conn.Open();
                string query = "select * from employee_T2";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee employee = new Employee()
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        FirstName = reader["first_name"].ToString(),
                        LastName = reader["last_name"].ToString(),
                        MiddleName = reader["middle_name"].ToString(),
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Address = reader["address"].ToString(),
                        MobileNumber = reader["mobile_number"].ToString(),
                        Salary = Convert.ToDecimal(reader["salary"])
                    };
                    employeeList.Add(employee);

                }
            }
            return View(employeeList);
        }

        public ActionResult Insert()
        {
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string qry = "INSERT INTO employee_T2(first_name,middle_name,last_name,DOB,mobile_number,address,salary)  VALUES " +
                "('ted','evans','mosby','1990-04-12','8887776661','NYC',100000)," +
                "('robin','charles','scherbatsky','1992-07-23','7776665552','Brooklyn',95000)," +
                "('lily','marie','aldrin','2005-03-15','6665554443','Queens',120000)," +
                "('marshall','erik','eriksen','1989-11-30','5554443334','Manhattan',60000)";

                SqlCommand cmd = new SqlCommand(qry, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public ActionResult Total_salary()
        {
            decimal result = 0;

            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string qry = "select sum(salary) from employee_T2";
                SqlCommand cmd = new SqlCommand(qry, conn);

                conn.Open();
                object value = cmd.ExecuteScalar();


                    result = Convert.ToDecimal(value);
                
            }

            return Content(result.ToString());
        }

        public ActionResult DOB_lt_2000()
        {
            List<Employee> employeelist = new List<Employee>();
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string qry = "SELECT * FROM employee_T2 WHERE dob < '2000-01-01'";
                SqlCommand cmd = new SqlCommand(qry, conn);
                conn.Open();
               SqlDataReader reader =cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee emp = new Employee()
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        FirstName = reader["first_name"].ToString(),
                        LastName = reader["last_name"].ToString(),
                        MiddleName = reader["middle_name"].ToString(),
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Address = reader["address"].ToString(),
                        MobileNumber = reader["mobile_number"].ToString(),
                        Salary = Convert.ToDecimal(reader["salary"])
                    };
                    employeelist.Add(emp);
                }
            }
            return View(employeelist);

        }

        public ActionResult CountNull()
        {
            int count = 0;
            List<Employee> employeelist = new List<Employee>();
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string qry = "select count(*) from employee_T2 where middle_name is null;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                conn.Open();
                count = (int)cmd.ExecuteScalar();
                                
            }
            return Content(count.ToString());
        }


    }
}