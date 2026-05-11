using Practical_12.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_12.Controllers
{
    public class Task_1Controller : Controller
    {
        // GET: Task_1
        string connstr = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        public ActionResult Index()
        {
            List<Employee> employeeList = new List<Employee>();
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                conn.Open();
                string query = "select * from employee";
                SqlCommand cmd = new SqlCommand(query,conn);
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
                        MobileNumber = reader["mobile_number"].ToString()
                    };
                    employeeList.Add(employee);

                }
            }
                return View(employeeList);
        }

        // insert record --- task 1
        public ActionResult Insert()
        {
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string qry = "insert into employee(first_name,middle_name,last_name,DOB,mobile_number,address) values('barney','john','stinson','2000-10-25','9998887771','NYC')";
                SqlCommand cmd = new SqlCommand(qry, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Insert_More()
        {
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string qry = "INSERT INTO employee(first_name,middle_name,last_name,DOB,mobile_number,address,salary)  VALUES " +
                "('ted','evans','mosby','1990-04-12','8887776661','NYC',100000)," +
                "('robin','charles','scherbatsky','1992-07-23','7776665552','Brooklyn',95000)," +
                "('lily','marie','aldrin','1991-03-15','6665554443','Queens',120000)," +
                "('marshall','erik','eriksen','1989-11-30','5554443334','Manhattan',60000)";

                SqlCommand cmd = new SqlCommand(qry, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            
            return RedirectToAction("Index");
        }

        public ActionResult Update_FNAME()
        {
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string query = "update employee set first_name = 'SQLPerson' where Id = (select min(id) from employee)";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Change_M_NameTo_I()
        {
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string query = "update employee set middle_name = 'I'";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index") ;
        }

        public ActionResult Del_lt_2()
        {
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                //string query = "delete from employee where Id < (select id from employee order by id offset 2 rows fetch next 1 row only)";
                string query = "delete from employee where Id < 2";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete_All()
        {
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                string query = "delete from employee";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
    }
}