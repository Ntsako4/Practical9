using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Tutorial14.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection myConnection = new SqlConnection(Globals.ConnectionString);
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Insert()
        {
            return View();
        }

        public ActionResult DoInsert(string name, string clubname, int age, int fee)
        {
            try
            {
                string insertSql = "INSERT INTO Name (Name, Club, Age, Membership_fee) VALUES (@name, @clubname, @age, @fee)";
                SqlCommand myInsertCommand = new SqlCommand(insertSql, myConnection);

                myInsertCommand.Parameters.AddWithValue("@name", name);
                myInsertCommand.Parameters.AddWithValue("@clubname", clubname);
                myInsertCommand.Parameters.AddWithValue("@age", age);
                myInsertCommand.Parameters.AddWithValue("@fee", fee);

                myConnection.Open();
                int rowsAffected = myInsertCommand.ExecuteNonQuery();

                ViewBag.Message = "Success: " + rowsAffected + " rows added.";

            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult Update()
        {
            return View();
        }

        public ActionResult DoUpdate(int id, string name, string clubname, int age, int fee)
        {
            try
            {
                string updateSql = "UPDATE Name SET Name=@name, Club=@clubname, Age=@age, Membership_fee=@fee WHERE ID=@id";
                SqlCommand myUpdateCommand = new SqlCommand(updateSql, myConnection);
                myUpdateCommand.Parameters.AddWithValue("@id", id);
                myUpdateCommand.Parameters.AddWithValue("@name", name);
                myUpdateCommand.Parameters.AddWithValue("@clubname", clubname);
                myUpdateCommand.Parameters.AddWithValue("@age", age);
                myUpdateCommand.Parameters.AddWithValue("@fee", fee);

                myConnection.Open();
                int rowsAffected = myUpdateCommand.ExecuteNonQuery();

                ViewBag.Message = "Success: " + rowsAffected + " rows updated.";
            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult Delete()
        {
            return View();
        }

        public ActionResult DoDelete(int id)
        {
            try
            {                
                SqlCommand myDeleteCommand = new SqlCommand("Delete from Name where ID=" + id, myConnection);
                myDeleteCommand.Parameters.AddWithValue("@id", id);
                myConnection.Open();
                int rowsAffected = myDeleteCommand.ExecuteNonQuery();

                ViewBag.Message = "Success: "+ rowsAffected + " rows deleted.";

            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}