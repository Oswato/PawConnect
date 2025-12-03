using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PawConnect.Data;
using PawConnect.Models;

public class LostPetsController : Controller
{
    private PawConnectContext db = new PawConnectContext();

    [HttpGet]
    public ActionResult Index()
    {
        var lostPets = db.LostPets.Where(p => p.Status == "Missing").OrderByDescending(p => p.DatePosted).ToList();
        return View(lostPets);
    }

    [HttpGet]
    public ActionResult ReportLostPet()
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        return View();
    }

    [HttpPost]
    public ActionResult ReportLostPet(string petName, string petType, string breed, string description, string location, string dateLost, HttpPostedFileBase imageFile)
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        if (string.IsNullOrEmpty(petName) || string.IsNullOrEmpty(petType) || string.IsNullOrEmpty(description))
        {
            ViewBag.Message = "All required fields must be filled";
            return View();
        }

        int userId = (int)Session["UserId"];
        var user = db.Users.FirstOrDefault(u => u.Id == userId);

        string imageUrl = "/Images/default-pet.jpg";

        // Handle image upload
        if (imageFile != null && imageFile.ContentLength > 0)
        {
            try
            {
                string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
                string fileExtension = Path.GetExtension(imageFile.FileName);
                string uniqueFileName = fileName + "_" + DateTime.Now.Ticks + fileExtension;
                string uploadPath = Path.Combine(Server.MapPath("~/Images/LostPets"), uniqueFileName);

                Directory.CreateDirectory(Path.GetDirectoryName(uploadPath));

                imageFile.SaveAs(uploadPath);
                imageUrl = "/Images/LostPets/" + uniqueFileName;
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error uploading image: " + ex.Message;
                return View();
            }
        }

        DateTime lostDate = DateTime.Now;
        if (!string.IsNullOrEmpty(dateLost))
        {
            DateTime.TryParse(dateLost, out lostDate);
        }

        var lostPet = new LostPet
        {
            UserId = userId,
            PetName = petName,
            PetType = petType,
            Breed = breed,
            Description = description,
            LastSeenLocation = location,
            DateLost = lostDate,
            DatePosted = DateTime.Now,
            ImageUrl = imageUrl,
            Status = "Missing",
            FounderName = user.FullName,
            FounderEmail = user.Email,
            FounderPhone = ""
        };

        db.LostPets.Add(lostPet);
        db.SaveChanges();

        ViewBag.Message = "Lost pet report posted successfully!";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public ActionResult Details(int id)
    {
        var lostPet = db.LostPets.FirstOrDefault(p => p.Id == id);
        if (lostPet == null)
            return HttpNotFound();

        return View(lostPet);
    }

    [HttpGet]
    public ActionResult Search(string location, string petType)
    {
        var query = db.LostPets.Where(p => p.Status == "Missing");

        if (!string.IsNullOrEmpty(location))
        {
            query = query.Where(p => p.LastSeenLocation.Contains(location));
        }

        if (!string.IsNullOrEmpty(petType) && petType != "All")
        {
            query = query.Where(p => p.PetType == petType);
        }

        var results = query.OrderByDescending(p => p.DatePosted).ToList();
        return View("Index", results);
    }
} 