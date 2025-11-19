using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Starbucks.Models;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;

namespace Starbucks.Controllers
{
    public class CentralController : Controller
    {
        // ============================================
        // GET: Central/Index
        // ============================================
        public ActionResult Index()
        {
            return View();
        }

        // ============================================
        // GET: Central/Home
        // ============================================
        public ActionResult Home()
        {
            return View();
        }

        // ============================================
        // GET: Central/Shop
        // Displays the Shop page with Pay Bill form.
        // ============================================
        public ActionResult Shop()
        {
            // Passing a new Bill model instance to bind the form
            // NOTE: Product list fetching logic will go here later.
            return View(new Bill());
        }

        public ActionResult Reviews()
        {
            return View();
        }
        public ActionResult About()
        {
            return View();
        }

        // ============================================
        // GET: Central/Contact
        // Displays the Contact Us form.
        // ============================================
        public ActionResult Contact()
        {
            // Pass a new, empty model for the form
            return View(new ContactMessage());
        }

        // ============================================
        // POST: Central/Contact
        // Handles the form submission and inserts data
        // into tbl_Contact_Messages table.
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                // Get connection string from Web.config
                string connectionString = ConfigurationManager.ConnectionStrings["StarbucksDB"].ConnectionString;

                // SQL query for inserting contact message data
                string query = @"INSERT INTO tbl_Contact_Messages (Name, Email, Subject, Message, DateSubmitted, IsHandled)
                                 VALUES (@Name, @Email, @Subject, @Message, @DateSubmitted, @IsHandled)";

                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            // Set parameters safely to prevent SQL Injection
                            cmd.Parameters.AddWithValue("@Name", model.Name);
                            cmd.Parameters.AddWithValue("@Email", model.Email);
                            cmd.Parameters.AddWithValue("@Subject", model.Subject);
                            cmd.Parameters.AddWithValue("@Message", model.Message);
                            cmd.Parameters.AddWithValue("@DateSubmitted", DateTime.Now);
                            cmd.Parameters.AddWithValue("@IsHandled", false); // Default status: New/Unhandled

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Show success message after saving
                    TempData["SuccessMessage"] = "✅ Thank you! Your message has been sent successfully. We will get back to you shortly.";
                    return RedirectToAction("Contact");
                }
                catch (Exception ex)
                {
                    // Handle errors and show friendly message
                    TempData["ErrorMessage"] = "⚠️ Error saving your message. Please try again later.";
                    Debug.WriteLine("Database Error (tbl_Contact_Messages): " + ex.Message);
                }
            }

            // If ModelState is not valid or an error occurred, reload the Contact page
            return View(model);
        }


        // ============================================
        // POST: Central/Shop
        // Handles the Pay Bill button click and inserts data
        // into tbl_Bills table.
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Shop(Bill model)
        {
            // Ensure BillTotal has a value before saving
            if (ModelState.IsValid)
            {
                // Get connection string from Web.config
                string connectionString = ConfigurationManager.ConnectionStrings["StarbucksDB"].ConnectionString;

                // SQL query for inserting bill data
                string query = @"INSERT INTO tbl_Bills (BillDate, BillTotal, BillStatus)
                                 VALUES (@BillDate, @BillTotal, @BillStatus)";

                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            // Add parameters safely to prevent SQL Injection
                            cmd.Parameters.AddWithValue("@BillDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@BillTotal", model.BillTotal);
                            cmd.Parameters.AddWithValue("@BillStatus", "Paid"); // Default status

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Show success message after saving bill
                    TempData["SuccessMessage"] = "✅ Payment successful! Your bill has been recorded.";
                    return RedirectToAction("Shop");
                }
                catch (Exception ex)
                {
                    // Handle errors and show friendly message
                    TempData["ErrorMessage"] = "⚠️ Error saving your bill. Please try again later.";
                    Debug.WriteLine("Database Error (tbl_Bills): " + ex.Message);
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please enter a valid bill amount before payment.";
            }

            // If something went wrong, reload the Shop page
            return View(model);
        }
    }
}
