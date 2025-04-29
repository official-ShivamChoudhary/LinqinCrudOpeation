using LinqinCrudOpeation.Data;
using LinqinCrudOpeation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;

namespace LinqinCrudOpeation.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RegistrationController(ApplicationDbContext context)
        {
            _context = context;
        }


        //Login 

        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            var reg = _context.registrations.FirstOrDefault(x => x.Email == Email && x.Password == Password);
            if (reg != null)
            {
                // Send confirmation email
                var registrationVM = new RegistrationVM
                {
                    Email = reg.Email,
                   
                };
                SendConfirmationEmail(registrationVM);

                return RedirectToAction("Index", "Student");
            }

            ModelState.AddModelError("", "Invalid Login Credentials");
            return View("Login");
        }



        // Signup

        public IActionResult Signup()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Signup(Registration registration)
        {
            if (ModelState.IsValid)
            {
                if(_context.registrations.Any(x => x.Email == registration.Email))
                {
                    return View(registration);
                }
                _context.registrations.Add(registration);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(registration);
        }




        // Email Sending using SMTP Server for Login
        private void SendConfirmationEmail(RegistrationVM registrationVM)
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

                    MailMessage mail = new MailMessage(senderEmail, recipientEmail)
                    {
                        Subject = "Users Login",
                        Body = "Login Successfully",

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
