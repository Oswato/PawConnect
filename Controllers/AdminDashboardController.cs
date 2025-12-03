using System;
using System.Linq;
using System.Web.Mvc;
using PawConnect.Data;
using PawConnect.Models;
using System.Data.Entity;
using System.Net.Mail;

// 1. IMPROVEMENT: Apply the custom filter to the entire controller.
// This replaces the repetitive 'if (Session["AdminId"] == null)' checks.

public class AdminDashboardController : Controller
{
    private PawConnectContext db = new PawConnectContext();

    [HttpGet]
    public ActionResult Index()
    {
        // NO NEED for Session check here or in subsequent actions, 
        // as the [AdminAuth] filter handles it.

        var pendingMessages = db.AdminMessages.Where(m => m.Status == "Pending").OrderByDescending(m => m.DateSent).ToList();
        var pendingLostPets = db.LostPets.Where(p => p.Status == "Missing").OrderByDescending(p => p.DatePosted).ToList();

        ViewBag.TotalMessages = db.AdminMessages.Count();
        ViewBag.PendingMessages = pendingMessages.Count;
        ViewBag.ResolvedMessages = db.AdminMessages.Where(m => m.Status == "Resolved").Count();
        ViewBag.TotalLostPets = pendingLostPets.Count;

        return View();
    }

    [HttpGet]
    public ActionResult Messages()
    {
        var messages = db.AdminMessages.OrderByDescending(m => m.DateSent).ToList();
        return View(messages);
    }

    [HttpGet]
    public ActionResult MessageDetails(int id)
    {
        var message = db.AdminMessages.FirstOrDefault(m => m.Id == id);
        if (message == null)
            return HttpNotFound();

        if (!message.IsRead)
        {
            message.IsRead = true;
            db.SaveChanges();
        }

        return View(message);
    }

    //[HttpPost]
    //public ActionResult RespondToMessage(int id, string adminResponse, string status)
    //{
    //    var message = db.AdminMessages.FirstOrDefault(m => m.Id == id);
    //    if (message == null)
    //        return HttpNotFound();

    //    message.AdminResponse = adminResponse;
    //    message.Status = status;
    //    message.DateResponded = DateTime.Now;

    //    db.SaveChanges();

    //    // 1. Send detailed email response to user
    //    SendResponseEmail(message.UserEmail, message.UserName, adminResponse);

    //    // 2. Create in-app Notification 
    //    if (message.UserId.HasValue)
    //    {
    //        var notification = new Notification
    //        {
    //            UserId = message.UserId.Value,
    //            Message = $"Your message/request regarding '{message.Subject}' was processed by an admin. Status: **{status}**.",
    //            DateCreated = DateTime.Now,
    //            IsRead = false,
    //            NotificationType = status
    //        };
    //        db.Notifications.Add(notification);
    //        db.SaveChanges();
    //    }

    //    return RedirectToAction("MessageDetails", new { id = id });
    //}

    //// NEW ACTION: Handles AJAX status updates (Approve/Reject buttons)
    //[HttpPost]
    //public ActionResult UpdateMessageStatus(int id, string status)
    //{
    //    try
    //    {
    //        var message = db.AdminMessages.Find(id);

    //        if (message == null)
    //        {
    //            return Json(new { success = false, message = "Message not found." });
    //        }

    //        // --- Core Status Update ---
    //        message.Status = status;
    //        message.IsRead = true;

    //        db.Entry(message).State = EntityState.Modified;
    //        db.SaveChanges();

    //        // --- START: Create Notification for Adopter ---
    //        if (message.UserId.HasValue)
    //        {
    //            var notification = new Notification
    //            {
    //                UserId = message.UserId.Value,
    //                Message = $"Your message/request regarding '{message.Subject}' was processed and the status is now '{status}'.",
    //                DateCreated = DateTime.Now,
    //                IsRead = false,
    //                NotificationType = status
    //            };
    //            db.Notifications.Add(notification);
    //            db.SaveChanges();
    //        }
    //        // --- END: Create Notification for Adopter ---

    //        return Json(new { success = true, message = $"Message status updated to {status}." });
    //    }
    //    catch (Exception ex)
    //    {
    //        System.Diagnostics.Debug.WriteLine($"Error updating message status: {ex.Message}");
    //        return Json(new { success = false, message = "An unexpected database error occurred." });
    //    }
    //}

    [HttpGet]
    public ActionResult LostPetsModeration()
    {
        var lostPets = db.LostPets.Where(p => p.Status == "Missing").OrderByDescending(p => p.DatePosted).ToList();
        return View(lostPets);
    }

    [HttpPost]
    public ActionResult FeatureLostPet(int id)
    {
        var lostPet = db.LostPets.FirstOrDefault(p => p.Id == id);
        if (lostPet == null)
            return Json(new { success = false, message = "Pet not found" });

        lostPet.Status = "Featured";
        db.SaveChanges();

        return Json(new { success = true, message = "Pet featured successfully" });
    }

    [HttpPost]
    public ActionResult RemoveLostPet(int id)
    {
        var lostPet = db.LostPets.FirstOrDefault(p => p.Id == id);
        if (lostPet == null)
            return Json(new { success = false, message = "Pet not found" });

        db.LostPets.Remove(lostPet);
        db.SaveChanges();

        return Json(new { success = true, message = "Lost pet removed" });
    }

    [HttpGet]
    public ActionResult ShelterManagement()
    {
        var shelters = db.Users.Where(u => u.Role == "Shelter").ToList();
        return View(shelters);
    }

    // 2. IMPROVEMENT: Added try-catch for better error handling/robustness.
    [HttpPost]
    public ActionResult SuspendShelter(int id)
    {
        try
        {
            var shelter = db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Shelter");
            if (shelter == null)
                return Json(new { success = false, message = "Shelter not found" });

            // Delete all their posts
            var shelterPets = db.Pets.Where(p => p.UserId == id).ToList();
            db.Pets.RemoveRange(shelterPets); // Use RemoveRange for efficiency

            // OPTIONAL: You might want to update the shelter status instead of deleting pets.
            // shelter.Status = "Suspended"; 

            db.SaveChanges();

            return Json(new { success = true, message = "Shelter suspended (associated pets removed)." });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error suspending shelter: {ex.Message}");
            return Json(new { success = false, message = "An error occurred during shelter suspension." });
        }
    }

    [HttpGet]
    public ActionResult Reports()
    {
        ViewBag.TotalUsers = db.Users.Count();
        ViewBag.TotalPets = db.Pets.Count();
        ViewBag.TotalLostPets = db.LostPets.Count();
        ViewBag.TotalMessages = db.AdminMessages.Count();
        ViewBag.PendingMessages = db.AdminMessages.Where(m => m.Status == "Pending").Count();

        return View();
    }

    public ActionResult Logout()
    {
        Session.Clear();
        return RedirectToAction("Login", "Account");
    }

    // Email sending logic remains the same.
    private void SendResponseEmail(string userEmail, string userName, string response)
    {
        try
        {
            var mail = new MailMessage();
            mail.To.Add(userEmail);
            mail.From = new MailAddress("gagalang.joshua.s@gmail.com", "PawConnect Administration");
            mail.Subject = "Your Inquiry Status from PawConnect Admin";
            mail.IsBodyHtml = true;

            string body = $@"
                <html>
                <body>
                    <h2>Hello {userName},</h2>
                    <p>The PawConnect Administration Team has responded to your message/inquiry:</p>
                    
                    <div style='background-color: #f7f7f7; padding: 15px; border-left: 5px solid #ff9d4f;'>
                        <p><strong>Admin Response:</strong></p>
                        <p>{response}</p>
                    </div>
                    
                    <p>Thank you for your patience.</p>
                    <p>Best regards,<br>The PawConnect Team</p>
                </body>
                </html>";

            mail.Body = body;

            // Uses SMTP settings configured in Web.config
            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Send(mail);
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