using PawConnect.Data;
using PawConnect.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Net.Mail; // Added for consistency

namespace PawConnect.Controllers
{
    public class AdoptionController : Controller
    {
        private PawConnectContext db = new PawConnectContext();

        // GET: Adoption
        public ActionResult Index(string petType = "")
        {
            IQueryable<Pet> query = db.Pets.Where(p => p.Status == "Available");

            if (!string.IsNullOrEmpty(petType))
            {
                query = query.Where(p => p.PetType == petType);
            }

            var adoptablePets = query.ToList();
            return View(adoptablePets);
        }

        // GET: Adoption/Details/8
        public ActionResult Details(int? id)
        {
            if (id == null || id == 0)
            {
                return RedirectToAction("Index");
            }

            // Using .Include("User") is generally better practice to load owner details,
            // but Find(id.Value) works here if User is fetched separately later.
            var pet = db.Pets.Find(id.Value);

            if (pet == null)
            {
                return HttpNotFound();
            }

            // Fetch Owner details for ViewBag
            var owner = db.Users.Find(pet.UserId);
            if (owner != null)
            {
                ViewBag.OwnerName = owner.FullName;
                ViewBag.OwnerEmail = owner.Email;
            }

            return View(pet);
        }

        // In PawConnect.Controllers.AdoptionController:

        // POST: Adoption/RequestAdoption
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RequestAdoption(int petId, string message)
        {
            if (Session["UserId"] == null)
                return Json(new { success = false, message = "Please login first" });

            int userId = (int)Session["UserId"];
            var user = db.Users.Find(userId);
            var pet = db.Pets.Find(petId);

            if (user == null || pet == null)
                return Json(new { success = false, message = "User or Pet not found" });

            // 🚨 POTENTIAL FIX: Ensure the pet owner's ID is valid (must be a valid Shelter/User ID)
            if (pet.UserId <= 0)
                return Json(new { success = false, message = "Pet listing is invalid: Missing owner information." });

            // Check for pending duplicate request
            var existingRequest = db.AdoptionRequests.FirstOrDefault(r =>
                r.AnimalId == petId &&
                r.AdopterId == userId &&
                r.Status == "Pending");

            if (existingRequest != null)
                return Json(new { success = false, message = "You already have a pending adoption request for this pet" });

            // Create new Adoption Request
            var adoptionRequest = new AdoptionRequest
            {
                AnimalId = petId,
                AdopterId = userId,
                ShelterId = pet.UserId, // The pet's owner is the shelter
                Message = message,
                RequestDate = DateTime.Now,
                Status = "Pending"
            };

            db.AdoptionRequests.Add(adoptionRequest);

            // Create a notification for the shelter owner
            var notification = new Notification
            {
                UserId = pet.UserId, // Notify the shelter
                Message = $"New adoption request for {pet.PetName} from {user.FullName}",
                IsRead = false,
                DateCreated = DateTime.Now
            };
            db.Notifications.Add(notification);

            // 🚨 THE CRITICAL ERROR DIAGNOSTIC BLOCK
            try
            {
                db.SaveChanges(); // <-- The failure happens here
                return Json(new { success = true, message = "Adoption request submitted! The shelter will review it shortly." });
            }
            catch (Exception ex)
            {
                // THIS IS WHERE THE ERROR MESSAGE IS PRINTED TO VISUAL STUDIO OUTPUT
                System.Diagnostics.Debug.WriteLine("--- ADOPTION SUBMISSION ERROR ---");
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                System.Diagnostics.Debug.WriteLine("---------------------------------");

                // Return a less generic error message to the client
                return Json(new { success = false, message = "Submission failed due to a system error. Please check logs." });
            }
        }


        public ActionResult FilterByType(string petType)
        {

            IQueryable<Pet> petsQuery = db.Pets.Where(p => p.Status == "Available"); // <-- CORRECTED



            if (!string.IsNullOrEmpty(petType) && petType != "All Pets")
            {

                petsQuery = petsQuery.Where(p => p.PetType.Equals(petType, StringComparison.OrdinalIgnoreCase));
            }


            List<Pet> filteredPets = petsQuery.ToList();


            ViewBag.Title = $"Adoption - {petType}s";


            return View("Index", filteredPets);
        }



        // Implemented Dispose method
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