using Azure.Storage.Blobs;
using CLDV6211_POE_EventEase.Data;
using CLDV6211_POE_EventEase.Models;
using CLDV6211_POE_EventEase.StorageService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

/*
 Reference List:

1.Microsoft (June 8-12, 2026) Azure Storage Blobs client library for .NET - version 12.28.0. [Online].Available at: https://learn.microsoft.com/en-us/dotnet/api/overview/azure/storage.blobs-readme 
  [Accessed: 02 June 2026]

2.Microsoft (June 8-12, 2026) Entity Framework Core. [Online].Available at: https://learn.microsoft.com/en-us/ef/core/ 
  [Accessed: 02 June 2026]
  
3.Microsoft (June 8-12, 2026) Overview of ASP.NET Core MVC. [Online].Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview 
  [Accessed: 02 June 2026]

4.Microsoft (June 8-12, 2026) Upload files in ASP.NET Core. [Online].Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads 
  [Accessed: 02 June 2026]

5.OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
  https://chat.openai.com/chat 
  [Accessed 02 June. 2026]

 */

/* Code Attribution:
    For the VenuesController implementation there was an intergration of Azure Blob Storage 
    for the management of images and the business logic for preventing any deletion of venues that have
    active/existing bookings. It was coded using standard ASP.NET Core MVC, and also there was a use for Azure SDK 
    documentation and the refinement and debugging was issued by OpenAI's ChatGPT.
*/
namespace CLDV6211_POE_EventEase.Controllers
{

    public class VenuesController : Controller

    {
        private readonly IBlobStorageService _blobStorage;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        public VenuesController(ApplicationDbContext context, IBlobStorageService blobStorage)
        {
            _context = context;
            _blobStorage = blobStorage;
        }


        // GET: Venues

        public async Task<IActionResult> Index()
        {
            return View(await _context.Venues.ToListAsync());
        }

        // GET: Venues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueId,VenueName,VenueLocation,VenueCapacity")] Venue venue, IFormFile imageFile)
        {
            ModelState.Remove("VenueImageUploads");
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string fileName = await _blobStorage.UploadFileAsync(imageFile);
                    venue.VenueImageUploads = fileName;
                    venue.ImageUrl = fileName;
                }

                _context.Add(venue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null)
            {
                return NotFound();
            }
            return View(venue);
        }

        // POST: Venues/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueId,VenueName,VenueLocation,VenueCapacity,VenueImageUploads,ImageUrl")] Venue venue, IFormFile? imageFile)
        {
            if (id != venue.VenueId) return NotFound();

            ModelState.Remove("VenueImageUploads");
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                try
                {
                    //This fetches the existing record from DB first
                    var existingVenue = await _context.Venues.AsNoTracking().FirstOrDefaultAsync(v => v.VenueId == id);
                    if (existingVenue == null) return NotFound();

                    if (imageFile != null && imageFile.Length > 0)
                    {
                        //This is for if a new image is uploaded that you should use the service
                        string fullUrl = await _blobStorage.UploadFileAsync(imageFile);
                        venue.VenueImageUploads = fullUrl;
                        venue.ImageUrl = fullUrl;
                    }
                    else
                    {
                        //This is for if there is no new image that you should preserve the old URLs
                        venue.VenueImageUploads = existingVenue.VenueImageUploads;
                        venue.ImageUrl = existingVenue.ImageUrl;
                    }

                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.VenueId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.VenueId == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // POST: Venues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // This manually check if any booking exists
            var bookingCount = _context.Bookings.Where(b => b.VenueId == id).Count();

            // If the count is more than 0 it means it's booked
            if (bookingCount > 0)
            {
                TempData["ErrorMessage"] = "You cannot delete this venue because it has an active booking.";
                return RedirectToAction(nameof(Index));
            }

            //This is so if it's 0 we delete as normal
            var venue = await _context.Venues.FindAsync(id);
            if (venue != null)
            {
                _context.Venues.Remove(venue);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.VenueId == id);
        }
    }
}
