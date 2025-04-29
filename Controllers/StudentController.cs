using LinqinCrudOpeation.Data;
using LinqinCrudOpeation.Models;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.Composition.Convention;
using System.Net.Mail;
using System.Net;

namespace LinqinCrudOpeation.Controllers
{
    public class StudentController : Controller
    {

        private readonly ApplicationDbContext _context;
        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }


        //Read List of All Student


        public IActionResult Index()
        {
            try
            {
                var student = _context.students.ToList();
                return View(student);

            }
            catch (Exception)
            {

                return RedirectToAction("Privacy", "Home");
            }

        }




        // Create Show Form

        public IActionResult Create()
        {
            return View();
        }



        // Create Student
        [HttpPost]

        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {


                try
                {
                    _context.students.Add(student);
                    await _context.SaveChangesAsync();
                    SendConfirmationEmail(student);
                    return RedirectToAction("Index");
                   
                }
                catch (Exception)
                {

                    return RedirectToAction("Privacy", "Home");
                }
            }
            return View(student);
        }



        // Edit Show Form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var student = _context.students.FirstOrDefault(p => p.StudentId == id);
                if (student == null) return NotFound();
                return View(student);
            }
            catch (Exception)
            {
                return RedirectToAction("Privacy", "Home");
            }
        }


        // Edit Student

        [HttpPost]

        public async Task<IActionResult> Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.students.Update(student);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {

                    return RedirectToAction("Privacy", "Home");
                }
            }
            return View(student);

        }



        //Delete Show Form

        [HttpGet]

        public IActionResult Delete(int id)
        {
            try
            {
                var student = _context.students.FirstOrDefault(p => p.StudentId == id);
                if (student == null) return NotFound();
                return View(student);
            }
            catch (Exception)
            {

                return RedirectToAction("Privacy", "Home");
            }
        }


        // Delete Student

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var student = _context.students.FirstOrDefault(p => p.StudentId == id);

                if (student != null) 
                {
                    _context.students.Remove(student);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction("Index");

            }
            catch (Exception)
            {

                return RedirectToAction("Privacy", "Home");
            }
        }


        // Email Sending using SMTP

        private void SendConfirmationEmail(Student student)
        {
            try
            {
                string Email = "shivamkumar11062@gmail.com";
                string smtpServer = "smtp.gmail.com";
                int smtpPort = 587;
                string smtpUsername = "abhimanyusingh01322000@gmail.com";
                string smtpPassword = "bgcxvirgjrjshyba";
                string senderEmail = "abhimanyusingh01322000@gmail.com";
                string recipientEmail = Email;

                using (SmtpClient client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                    client.EnableSsl = true;

                    string body = $"Student Registration Successful!\n\n" +
                         $"First Name: {student.FirstName}\n" +
                         $"Last Name: {student.LastName}\n" +
                         $"Address: {student.Address}\n" +
                         $"Mobile No: {student.MobileNo}\n" +
                         $"Age: {student.Age}";

                    MailMessage mail = new MailMessage(senderEmail, recipientEmail)
                    {
                        Subject = "New Student registration Details ",
                        Body = body,
                        IsBodyHtml = false
                    };

                    client.Send(mail);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending confirmation email: " + ex.Message);
            }
        }

    }
}
