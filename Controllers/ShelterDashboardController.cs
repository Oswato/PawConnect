using System;
using System.Data.Entity; // Required for .Include()
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PawConnect.Data;
using PawConnect.Models;

namespace PawConnect.Controllers
{
    public class ShelterDashboardController : Controller
    {
        private PawConnectContext db = new PawConnectContext();

        // ... (Actions 1 through 9 remain unchanged) ...

        // 10. APPROVE REQUEST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApproveRequest(int requestId, string response)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Shelter")
                return RedirectToAction("Login", "Account");

            int shelterId = (int)Session["UserId"];
            // Eager load the Pet details needed for the notification message
            var request = db.AdoptionRequests.Include(r => r.Pet).FirstOrDefault(r => r.RequestId == requestId);

            if (request == null || request.ShelterId != shelterId || request.Status != "Pending")
            {
                TempData["Error"] = "Request not found or already processed.";
                return RedirectToAction("AdoptionRequests");
            }

            request.Status = "Approved";
            request.ResponseDate = DateTime.Now;
            request.ShelterResponse = response;

            // Decrease available count
            var animal = request.Pet; // Use the eager-loaded Pet
            if (animal != null)
            {
                animal.AvailableCount--;
                if (animal.AvailableCount <= 0)
                {
                    animal.Status = "Out of Stock";
                    animal.IsAdopted = true;
                }
            }

            // ============================================
            // NEW: CREATE NOTIFICATION FOR ADOPTER
            // ============================================
            string petName = animal?.PetName ?? "a pet";
            var notification = new Notification
            {
                UserId = request.AdopterId, // Targeting the Adopter
                Message = $"🎉 Your adoption request for {petName} has been **APPROVED**! View the shelter's response in your requests.",
                NotificationType = "AdoptionApproved",
                IsRead = false,
                DateCreated = DateTime.Now
            };

            db.Notifications.Add(notification);
            // ============================================

            db.SaveChanges();
            TempData["Success"] = "Adoption request approved successfully! The adopter has been notified.";
            return RedirectToAction("AdoptionRequests");
        }

        // 11. REJECT REQUEST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RejectRequest(int requestId, string response)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Shelter")
                return RedirectToAction("Login", "Account");

            int shelterId = (int)Session["UserId"];
            // Eager load the Pet details needed for the notification message
            var request = db.AdoptionRequests.Include(r => r.Pet).FirstOrDefault(r => r.RequestId == requestId);

            if (request == null || request.ShelterId != shelterId || request.Status != "Pending")
            {
                TempData["Error"] = "Request not found or already processed.";
                return RedirectToAction("AdoptionRequests");
            }

            request.Status = "Rejected";
            request.ResponseDate = DateTime.Now;
            request.ShelterResponse = response;

            // ============================================
            // NEW: CREATE NOTIFICATION FOR ADOPTER
            // ============================================
            string petName = request.Pet?.PetName ?? "a pet";
            var notification = new Notification
            {
                UserId = request.AdopterId, // Targeting the Adopter
                Message = $"❌ Your adoption request for {petName} has been **REJECTED**. View the shelter's response in your requests.",
                NotificationType = "AdoptionRejected",
                IsRead = false,
                DateCreated = DateTime.Now
            };

            db.Notifications.Add(notification);
            // ============================================

            db.SaveChanges();
            TempData["Success"] = "Adoption request rejected. The adopter has been notified.";
            return RedirectToAction("AdoptionRequests");
        }

        // 12. DISPOSE METHOD
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}