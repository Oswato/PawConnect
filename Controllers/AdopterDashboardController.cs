using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PawConnect.Data;
using PawConnect.Models;

public class AdopterDashboardController : Controller
{
    private PawConnectContext db = new PawConnectContext();

    [HttpGet]
    public ActionResult Index()
    {
        // Check if user is logged in and is an Adopter
        if (Session["UserId"] == null || Session["Role"].ToString() != "Adopter")
        {
            return RedirectToAction("Login", "Account");
        }

        ViewBag.UserName = Session["UserName"];
        ViewBag.Email = Session["Email"];

        return View();
    }

    [HttpGet]
    public ActionResult PostPet()
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        return View();
    }

    [HttpPost]
    public ActionResult PostPet(string petName, string petType, string breed, int age, string description, string location, int availableCount, HttpPostedFileBase imageFile)
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        if (string.IsNullOrEmpty(petName) || string.IsNullOrEmpty(petType) || string.IsNullOrEmpty(description) || availableCount <= 0)
        {
            ViewBag.Message = "All required fields must be filled";
            return View();
        }

        int userId = (int)Session["UserId"];
        string imageUrl = "/Images/default-pet.jpg";

        // Handle image upload
        if (imageFile != null && imageFile.ContentLength > 0)
        {
            try
            {
                string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
                string fileExtension = Path.GetExtension(imageFile.FileName);
                string uniqueFileName = fileName + "_" + DateTime.Now.Ticks + fileExtension;
                string uploadPath = Path.Combine(Server.MapPath("~/Images/Pets"), uniqueFileName);

                // Create directory if it doesn't exist
                Directory.CreateDirectory(Path.GetDirectoryName(uploadPath));

                imageFile.SaveAs(uploadPath);
                imageUrl = "/Images/Pets/" + uniqueFileName;
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error uploading image: " + ex.Message;
                return View();
            }
        }

        var pet = new Pet
        {
            UserId = userId,
            PetName = petName,
            PetType = petType,
            Breed = breed,
            Age = age,
            Description = description,
            Location = location,
            ImageUrl = imageUrl,
            DatePosted = DateTime.Now,
            IsAdopted = false,
            Status = "Available",
            AvailableCount = availableCount
        };

        db.Pets.Add(pet);
        db.SaveChanges();

        ViewBag.Message = "Pet posted successfully!";
        return RedirectToAction("MyPets");
    }

    [HttpGet]
    public ActionResult MyPets()
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        int userId = (int)Session["UserId"];
        var myPets = db.Pets.Where(p => p.UserId == userId).ToList();

        return View(myPets);
    }

    [HttpGet]
    public ActionResult BrowsePets()
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        var availablePets = db.Pets.Where(p => p.Status == "Available").ToList();

        return View(availablePets);
    }

    [HttpGet]
    public ActionResult PetDetails(int? id)
    {
        if (id == null)
        {
            return RedirectToAction("BrowsePets");
        }

        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        var pet = db.Pets.FirstOrDefault(p => p.Id == id);

        if (pet == null)
        {
            return HttpNotFound();
        }

        var owner = db.Users.FirstOrDefault(u => u.Id == pet.UserId);
        if (owner != null)
        {
            ViewBag.OwnerName = owner.FullName;
            ViewBag.OwnerEmail = owner.Email;
        }

        return View(pet);
    }

    [HttpGet]
    public ActionResult EditPet(int id)
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        int userId = (int)Session["UserId"];
        var pet = db.Pets.FirstOrDefault(p => p.Id == id && p.UserId == userId);

        if (pet == null)
        {
            return HttpNotFound();
        }

        return View(pet);
    }

    [HttpPost]
    public ActionResult EditPet(int id, string petName, string petType, string breed, int age, string description, string location, int availableCount)
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        int userId = (int)Session["UserId"];
        var pet = db.Pets.FirstOrDefault(p => p.Id == id && p.UserId == userId);

        if (pet == null)
        {
            return HttpNotFound();
        }

        pet.PetName = petName;
        pet.PetType = petType;
        pet.Breed = breed;
        pet.Age = age;
        pet.Description = description;
        pet.Location = location;
        pet.AvailableCount = availableCount;

        // Update status based on available count
        if (availableCount <= 0)
            pet.Status = "Out of Stock";
        else
            pet.Status = "Available";

        db.SaveChanges();

        return RedirectToAction("MyPets");
    }

    [HttpPost]
    public ActionResult DeletePet(int id)
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        int userId = (int)Session["UserId"];
        var pet = db.Pets.FirstOrDefault(p => p.Id == id && p.UserId == userId);

        if (pet == null)
        {
            return HttpNotFound();
        }

        db.Pets.Remove(pet);
        db.SaveChanges();

        return RedirectToAction("MyPets");
    }
}