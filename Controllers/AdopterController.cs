using System;
using System.Linq;
using System.Web.Mvc;
using PawConnect.Data;
using PawConnect.Models;

namespace PawConnect.Controllers
{
    public class AdopterController : Controller
    {
        private PawConnectContext db = new PawConnectContext();

        // Browse available animals WITH FILTERING
        [HttpGet]
        public ActionResult BrowseAnimals(string petType, string breed, int? minAge, int? maxAge, string location, string searchTerm)
        {
            // Start with all available pets
            var query = db.Pets.Where(p => p.Status == "Available" && p.AvailableCount > 0);

            // Filter by pet type (Dog, Cat, Bird, etc.)
            if (!string.IsNullOrEmpty(petType) && petType != "All")
            {
                query = query.Where(p => p.PetType == petType);
            }

            // Filter by breed
            if (!string.IsNullOrEmpty(breed))
            {
                query = query.Where(p => p.Breed.Contains(breed));
            }

            // Filter by minimum age
            if (minAge.HasValue)
            {
                query = query.Where(p => p.Age >= minAge.Value);
            }

            // Filter by maximum age
            if (maxAge.HasValue)
            {
                query = query.Where(p => p.Age <= maxAge.Value);
            }

            // Filter by location
            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(p => p.Location.Contains(location));
            }

            // Search by name or description
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.PetName.Contains(searchTerm) ||
                                        p.Description.Contains(searchTerm) ||
                                        p.Breed.Contains(searchTerm));
            }

            // Execute query and order results
            var animals = query.OrderByDescending(p => p.DatePosted).ToList();

            // Pass filter values to view for maintaining state in form
            ViewBag.PetType = petType;
            ViewBag.Breed = breed;
            ViewBag.MinAge = minAge;
            ViewBag.MaxAge = maxAge;
            ViewBag.Location = location;
            ViewBag.SearchTerm = searchTerm;

            // Get distinct pet types for dropdown
            ViewBag.AvailablePetTypes = db.Pets
                .Where(p => p.Status == "Available")
                .Select(p => p.PetType)
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            return View(animals);
        }

        // View animal details and send adoption request
        [HttpGet]
        public ActionResult AnimalDetails(int id)
        {
            var animal = db.Pets.Find(id);
            if (animal == null)
            {
                TempData["Error"] = "Animal not found.";
                return RedirectToAction("BrowseAnimals");
            }

            // Check if user already has a pending request for this animal
            if (Session["UserId"] != null)
            {
                int adopterId = (int)Session["UserId"];
                ViewBag.AlreadyRequested = db.AdoptionRequests.Any(r =>
                    r.AnimalId == id &&
                    r.AdopterId == adopterId &&
                    r.Status == "Pending");
            }
            else
            {
                ViewBag.AlreadyRequested = false;
            }

            return View(animal);
        }

        // Send adoption request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendAdoptionRequest(int animalId, string message)
        {
            if (Session["UserId"] == null)
            {
                TempData["Error"] = "Please login to send adoption requests.";
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(message) || message.Length < 20)
            {
                TempData["Error"] = "Please provide a detailed message (at least 20 characters).";
                return RedirectToAction("AnimalDetails", new { id = animalId });
            }

            int adopterId = (int)Session["UserId"];
            var animal = db.Pets.Find(animalId);

            if (animal == null)
            {
                TempData["Error"] = "Animal not found.";
               
            }

            if (animal.Status != "Available" || animal.AvailableCount <= 0)
            {
                TempData["Error"] = "This pet is no longer available for adoption.";
                return RedirectToAction("AnimalDetails", new { id = animalId });
            }

            // Check if already requested
            var existingRequest = db.AdoptionRequests.FirstOrDefault(r =>
                r.AnimalId == animalId &&
                r.AdopterId == adopterId &&
                r.Status == "Pending");

            if (existingRequest != null)
            {
                TempData["Error"] = "You already have a pending request for this animal.";
                return RedirectToAction("AnimalDetails", new { id = animalId });
            }

            var request = new AdoptionRequest
            {
                AnimalId = animalId,
                AdopterId = adopterId,
                ShelterId = animal.UserId,
                Message = message,
                Status = "Pending",
                RequestDate = DateTime.Now
            };

            db.AdoptionRequests.Add(request);
            db.SaveChanges();

            TempData["Success"] = "Adoption request sent successfully! The shelter will review your request.";
            return RedirectToAction("MyRequests");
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
}