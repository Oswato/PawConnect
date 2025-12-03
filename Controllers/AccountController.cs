using PawConnect.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using PawConnect.Data;
using System.Net;
using System.Net.Mail;

public class AccountController : Controller
{
    private PawConnectContext db = new PawConnectContext();

    // STATIC ADMIN CREDENTIALS (Change these to your secure credentials)
    private const string ADMIN_USERNAME = "ADMIN";
    private const string ADMIN_PASSWORD = "123123";

    [HttpGet]
    public ActionResult AdminLogin()
    {
        // Redirect if already logged in as admin
        if (Session["AdminId"] != null)
        {
            return RedirectToAction("Index", "AdminDashboard");
        }
        return View();
    }

    [HttpPost]
    public ActionResult AdminLogin(string adminUsername, string adminPassword)
    {
        if (string.IsNullOrEmpty(adminUsername) || string.IsNullOrEmpty(adminPassword))
        {
            ViewBag.Message = "Please enter admin credentials";
            return View();
        }

        // Verify static admin credentials
        if (adminUsername == ADMIN_USERNAME && adminPassword == ADMIN_PASSWORD)
        {
            Session["AdminId"] = "ADMIN_" + Guid.NewGuid().ToString();
            Session["AdminUsername"] = adminUsername;
            return RedirectToAction("Index", "AdminDashboard");
        }

        ViewBag.Message = "Invalid admin credentials";
        return View();
    }

    [HttpGet]
    public ActionResult Login()
    {
        // Redirect if already logged in
        if (Session["UserId"] != null && Session["Role"] != null)
        {
            string role = Session["Role"].ToString();
            if (role == "Adopter")
                return RedirectToAction("Index", "AdopterDashboard");
            else if (role == "Shelter")
                return RedirectToAction("Index", "ShelterDashboard");
        }

        if (Session["AdminId"] != null)
        {
            return RedirectToAction("Index", "AdminDashboard");
        }

        return View();
    }

    [HttpPost]
    public ActionResult Login(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ViewBag.Message = "Please enter email and password";
            return View();
        }

        // Check if credentials match admin credentials
        if (email == ADMIN_USERNAME && password == ADMIN_PASSWORD)
        {
            Session["AdminId"] = "ADMIN_" + Guid.NewGuid().ToString();
            Session["AdminUsername"] = email;
            return RedirectToAction("Index", "AdminDashboard");
        }

        // Check if credentials match regular user
        var user = db.Users.FirstOrDefault(u => u.Email == email || u.UserName == email);

        if (user != null && user.Password == password)
        {
            Session["UserId"] = user.Id;
            Session["UserName"] = user.UserName;
            Session["Email"] = user.Email;
            Session["Role"] = user.Role;

            // Redirect to appropriate dashboard based on role
            if (user.Role == "Adopter")
                return RedirectToAction("Index", "AdopterDashboard");
            else if (user.Role == "Shelter")
                return RedirectToAction("Index", "ShelterDashboard");
        }

        ViewBag.Message = "Invalid email/username or password";
        return View();
    }

    [HttpGet]
    public ActionResult Register()
    {
        // Redirect if already logged in
        if (Session["UserId"] != null || Session["AdminId"] != null)
        {
            return RedirectToAction("Login");
        }

        return View();
    }

    [HttpPost]
    public ActionResult Register(string fullName, string email, string userName, string password, string confirmPassword, string role)
    {
        if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
        {
            ViewBag.Message = "All fields are required";
            return View();
        }

        if (password.Length < 6)
        {
            ViewBag.Message = "Password must be at least 6 characters";
            return View();
        }

        if (password != confirmPassword)
        {
            ViewBag.Message = "Passwords do not match";
            return View();
        }

        if (db.Users.Any(u => u.Email == email))
        {
            ViewBag.Message = "Email already registered";
            return View();
        }

        if (db.Users.Any(u => u.UserName == userName))
        {
            ViewBag.Message = "Username already taken";
            return View();
        }

        var newUser = new User
        {
            FullName = fullName,
            Email = email,
            UserName = userName,
            Password = password,
            Role = role,
            CreatedDate = DateTime.Now
        };

        db.Users.Add(newUser);
        db.SaveChanges();

        TempData["Success"] = "Registration successful! Please log in.";
        return RedirectToAction("Login");
    }

    [HttpGet]
    public ActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    public ActionResult ForgotPassword(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            ViewBag.Message = "Please enter your email address";
            return View();
        }

        var user = db.Users.FirstOrDefault(u => u.Email == email);

        if (user == null)
        {
            ViewBag.Message = "Email not found in our system";
            return View();
        }

        string resetToken = Guid.NewGuid().ToString();

        user.ResetToken = resetToken;
        user.ResetTokenExpiry = DateTime.Now.AddHours(1);
        db.SaveChanges();

        string resetLink = Url.Action("ResetPassword", "Account", new { token = resetToken }, Request.Url.Scheme);
        SendResetEmail(email, resetLink);

        ViewBag.Message = "Password reset link has been sent to your email";
        return View();
    }

    [HttpGet]
    public ActionResult ResetPassword(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login");
        }

        var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);

        if (user == null)
        {
            ViewBag.Message = "Invalid or expired reset link";
            return View();
        }

        ViewBag.Token = token;
        return View();
    }

    [HttpPost]
    public ActionResult ResetPassword(string token, string newPassword, string confirmPassword)
    {
        if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
        {
            ViewBag.Message = "All fields are required";
            ViewBag.Token = token;
            return View();
        }

        if (newPassword.Length < 6)
        {
            ViewBag.Message = "Password must be at least 6 characters";
            ViewBag.Token = token;
            return View();
        }

        if (newPassword != confirmPassword)
        {
            ViewBag.Message = "Passwords do not match";
            ViewBag.Token = token;
            return View();
        }

        var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);

        if (user == null)
        {
            ViewBag.Message = "Invalid or expired reset link";
            return View();
        }

        user.Password = newPassword;
        user.ResetToken = null;
        user.ResetTokenExpiry = null;
        db.SaveChanges();

        TempData["Success"] = "Password reset successful! Please log in.";
        return RedirectToAction("Login");
    }

    public ActionResult Logout()
    {
        Session.Clear();
        Session.Abandon();
        return RedirectToAction("Login");
    }

    [HttpGet]
    public ActionResult ContactAdmin()
    {
        return View();
    }

    [HttpPost]
    public ActionResult SendContactMessage(string name, string email, string category, string subject, string message)
    {
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message))
        {
            ViewBag.Message = "All fields are required";
            return View("ContactAdmin");
        }

        int userId = 0;
        if (Session["UserId"] != null)
        {
            userId = (int)Session["UserId"];
        }

        var adminMsg = new AdminMessage
        {
            UserId = userId,
            UserName = name,
            UserEmail = email,
            Subject = subject,
            Message = message,
            Category = category,
            Status = "Pending",
            DateSent = DateTime.Now,
            IsRead = false
        };

        db.AdminMessages.Add(adminMsg);
        db.SaveChanges();

        TempData["Success"] = "Your message has been sent to the admin! We'll respond shortly.";
        return View("ContactAdmin");
    }

    private void SendResetEmail(string email, string resetLink)
    {
        try
        {
            using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential("gagalang.joshua.s@gmail.com", "tlfa qrrh zoiu siuu");
                client.DeliveryMethod = SmtpDeliveryMethod.Network;

                using (MailMessage mailMessage = new MailMessage("gagalang.joshua.s@gmail.com", email))
                {
                    mailMessage.Subject = "PawConnect - Password Reset";
                    mailMessage.Body = $"<h2>Password Reset Request</h2>" +
                                       $"<p>Click the link below to reset your password:</p>" +
                                       $"<p><a href='{resetLink}'>Reset Password</a></p>" +
                                       $"<p>This link expires in 1 hour.</p>";
                    mailMessage.IsBodyHtml = true;

                    client.Send(mailMessage);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Email error: " + ex.Message);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            db.Dispose();
        }
        base.Dispose(disposing);
    }
}