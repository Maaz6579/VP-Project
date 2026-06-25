using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AirbnbBookingApp.Models;
using AirbnbBookingApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System;

namespace AirbnbBookingApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index(string location, string category)
    {
        var query = _context.Properties.AsQueryable();

        if (!string.IsNullOrEmpty(location))
        {
            query = query.Where(p => 
                (p.Location != null && p.Location.ToLower().Contains(location.ToLower())) ||
                (p.Title != null && p.Title.ToLower().Contains(location.ToLower())));
        }

        if (!string.IsNullOrEmpty(category) && category != "All")
        {
            query = query.Where(p => p.Category == category);
        }

        ViewData["Location"] = location;
        ViewData["Category"] = string.IsNullOrEmpty(category) ? "All" : category;

        return View(query.ToList());
    }

    public IActionResult Details(int id)
    {
        var property = _context.Properties
            .Include(p => p.Images)
            .FirstOrDefault(p => p.Id == id);
        if (property == null) return NotFound();
        return View(property);
    }

    [HttpPost]
    public IActionResult Book(int id, DateTime checkin, DateTime checkout, string guests, string cardNumber, string cardExpiry, string cardCvv)
    {
        // Preserve values for the view
        ViewData["CheckIn"] = checkin;
        ViewData["CheckOut"] = checkout;
        ViewData["Guests"] = guests;
        ViewData["CardNumber"] = cardNumber;
        ViewData["CardExpiry"] = cardExpiry;
        ViewData["CardCvv"] = cardCvv;

        // 1. Verify User Session
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (userIdStr == null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", "Home", new { id = id }) });
        }
        int userId = int.Parse(userIdStr);

        var property = _context.Properties.FirstOrDefault(p => p.Id == id);
        if (property == null) return NotFound();

        // 2. Date Input Validations
        if (checkin.Date < DateTime.Today)
        {
            ModelState.AddModelError("", "Check-in date cannot be in the past.");
            return View("Details", property);
        }

        if (checkout.Date <= checkin.Date)
        {
            ModelState.AddModelError("", "Check-out date must be after check-in date.");
            return View("Details", property);
        }

        // 3. Prevent Host Self-Booking
        if (property.HostId == userId)
        {
            ModelState.AddModelError("", "You cannot reserve your own property.");
            return View("Details", property);
        }

        // 4. Payment Card Validations
        var cleanCardNumber = (cardNumber ?? "").Replace(" ", "").Replace("-", "");
        if (string.IsNullOrWhiteSpace(cleanCardNumber) || cleanCardNumber.Length != 16 || !cleanCardNumber.All(char.IsDigit))
        {
            ModelState.AddModelError("", "Card number must be exactly 16 digits.");
        }

        var cleanExpiry = (cardExpiry ?? "").Trim();
        if (string.IsNullOrWhiteSpace(cleanExpiry) || !System.Text.RegularExpressions.Regex.IsMatch(cleanExpiry, @"^\d{2}/\d{2}$"))
        {
            ModelState.AddModelError("", "Expiry date must be in MM/YY format.");
        }
        else
        {
            var parts = cleanExpiry.Split('/');
            if (int.TryParse(parts[0], out int month) && int.TryParse(parts[1], out int yearSuffix))
            {
                if (month < 1 || month > 12)
                {
                    ModelState.AddModelError("", "Expiry month must be between 01 and 12.");
                }
                else
                {
                    var expiryYear = 2000 + yearSuffix;
                    var today = DateTime.Today;
                    var expiryDate = new DateTime(expiryYear, month, 1).AddMonths(1).AddDays(-1);

                    if (expiryDate < today)
                    {
                        ModelState.AddModelError("", "The credit card is expired.");
                    }
                }
            }
            else
            {
                ModelState.AddModelError("", "Expiry date has invalid format.");
            }
        }

        var cleanCvv = (cardCvv ?? "").Trim();
        if (string.IsNullOrWhiteSpace(cleanCvv) || (cleanCvv.Length != 3 && cleanCvv.Length != 4) || !cleanCvv.All(char.IsDigit))
        {
            ModelState.AddModelError("", "CVV must be exactly 3 or 4 digits.");
        }

        if (!ModelState.IsValid)
        {
            return View("Details", property);
        }

        // 5. Overlapping Booking Validations (Availability Block)
        bool overlaps = _context.Bookings.Any(b => 
            b.PropertyId == id && 
            b.CheckIn < checkout && 
            checkin < b.CheckOut);

        if (overlaps)
        {
            ModelState.AddModelError("", "This property is already booked for the selected dates. Please choose another date range.");
            return View("Details", property);
        }

        var nights = (checkout.Date - checkin.Date).Days;
        
        var newBooking = new Booking
        {
            PropertyId = id,
            UserId = userId,
            CheckIn = checkin,
            CheckOut = checkout,
            Guests = int.TryParse(guests?.Split(' ')[0], out int g) ? g : 1,
            TotalPrice = (property.PricePerNight * nights) + 50 + Math.Round(property.PricePerNight * nights * 0.15m, 0),
            BookedAt = DateTime.Now
        };

        _context.Bookings.Add(newBooking);
        _context.SaveChanges();

        return RedirectToAction("BookingSuccess", new { bookingId = newBooking.Id });
    }

    public IActionResult BookingSuccess(int bookingId)
    {
        var booking = _context.Bookings
            .Include(b => b.Property)
            .FirstOrDefault(b => b.Id == bookingId);

        if (booking == null) return NotFound();

        // Confirm session matches booking user for security
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (userIdStr == null || int.Parse(userIdStr) != booking.UserId)
        {
            return RedirectToAction("Index");
        }

        return View(booking);
    }

    public IActionResult MyBookings()
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (userIdStr == null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("MyBookings", "Home") });
        }
        int userId = int.Parse(userIdStr);

        var userBookings = _context.Bookings
            .Include(b => b.Property)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookedAt)
            .ToList();

        return View(userBookings);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult ListProperty()
    {
        if (HttpContext.Session.GetString("UserId") == null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("ListProperty", "Home") });
        }
        return View();
    }

    [HttpPost]
    public IActionResult ListProperty(Property property,
        IFormFile bedroomImage, IFormFile bathroomImage, IFormFile livingRoomImage,
        IFormFile kitchenImage, IFormFile commonImage, IFormFile balconyImage,
        IFormFile exteriorImage, IFormFile extra1, IFormFile extra2, IFormFile extra3)
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (userIdStr == null)
        {
            return RedirectToAction("Login", "Account");
        }
        int userId = int.Parse(userIdStr);

        var essentialUploaded = bedroomImage != null && bathroomImage != null && 
                                livingRoomImage != null && kitchenImage != null && 
                                commonImage != null;

        int totalUploads = 0;
        if (bedroomImage != null) totalUploads++;
        if (bathroomImage != null) totalUploads++;
        if (livingRoomImage != null) totalUploads++;
        if (kitchenImage != null) totalUploads++;
        if (commonImage != null) totalUploads++;
        if (balconyImage != null) totalUploads++;
        if (exteriorImage != null) totalUploads++;
        if (extra1 != null) totalUploads++;
        if (extra2 != null) totalUploads++;
        if (extra3 != null) totalUploads++;

        if (!essentialUploaded)
        {
            ModelState.AddModelError("", "Please upload files for all 5 required categories (Bedroom, Bathroom, Living Room, Kitchen, Common Area).");
        }

        if (totalUploads < 7)
        {
            ModelState.AddModelError("", $"You must upload at least 7 photos in total. Currently selected: {totalUploads}.");
        }

        if (ModelState.IsValid)
        {
            property.Rating = 5.0; 
            property.HostId = userId;
            property.ImageUrl = ""; // Placeholder to be updated after images are saved
            
            _context.Properties.Add(property);
            _context.SaveChanges();

            var savedImages = new List<PropertyImage>();

            void SaveImage(IFormFile file, string category, int index)
            {
                if (file != null && file.Length > 0)
                {
                    var path = SaveUploadedFile(file, category, property.Id, index);
                    if (path != null)
                    {
                        var img = new PropertyImage
                        {
                            PropertyId = property.Id,
                            ImagePath = path,
                            Category = category
                        };
                        _context.PropertyImages.Add(img);
                        savedImages.Add(img);
                    }
                }
            }

            SaveImage(bedroomImage, "Bedroom", 1);
            SaveImage(bathroomImage, "Bathroom", 1);
            SaveImage(livingRoomImage, "LivingRoom", 1);
            SaveImage(kitchenImage, "Kitchen", 1);
            SaveImage(commonImage, "CommonArea", 1);
            SaveImage(balconyImage, "Balcony", 1);
            SaveImage(exteriorImage, "Exterior", 1);
            SaveImage(extra1, "Extra", 1);
            SaveImage(extra2, "Extra", 2);
            SaveImage(extra3, "Extra", 3);

            _context.SaveChanges();

            // Set primary thumbnail image
            var primaryImg = savedImages.FirstOrDefault(img => img.Category == "LivingRoom") ?? savedImages.FirstOrDefault();
            if (primaryImg != null)
            {
                property.ImageUrl = primaryImg.ImagePath;
                _context.SaveChanges();
            }

            return RedirectToAction("MyListings");
        }

        return View(property);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult MyListings()
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (userIdStr == null) return RedirectToAction("Login", "Account");
        int userId = int.Parse(userIdStr);

        var myListings = _context.Properties.Where(p => p.HostId == userId).ToList();
        return View(myListings);
    }

    [HttpPost]
    public IActionResult DeleteProperty(int id)
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (userIdStr == null) return RedirectToAction("Login", "Account");
        int userId = int.Parse(userIdStr);

        var property = _context.Properties.FirstOrDefault(p => p.Id == id && p.HostId == userId);
        if (property != null)
        {
            // Delete associated file uploads
            var images = _context.PropertyImages.Where(pi => pi.PropertyId == id).ToList();
            foreach (var img in images)
            {
                if (!string.IsNullOrEmpty(img.ImagePath) && img.ImagePath.StartsWith("/uploads/"))
                {
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        try { System.IO.File.Delete(fullPath); } catch { }
                    }
                }
            }

            _context.Properties.Remove(property);
            _context.SaveChanges();
        }

        return RedirectToAction("MyListings");
    }

    private string SaveUploadedFile(IFormFile file, string category, int propertyId, int index)
    {
        if (file == null || file.Length == 0) return null;

        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        if (!Directory.Exists(uploadsDir))
        {
            Directory.CreateDirectory(uploadsDir);
        }

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"prop_{propertyId}_{category}_{index}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            file.CopyTo(stream);
        }

        return $"/uploads/{fileName}";
    }
}
