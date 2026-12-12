using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CLDV6211_POE_EventEase.Data;
using CLDV6211_POE_EventEase.Models;

/*
    Reference List:
    1. Microsoft (June 8-12, 2026). Adding search to an ASP.NET Core MVC app. 
       [Online].Available at: https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/search 
       [Accessed 29 May. 2026]

    2. Microsoft (June 8-12, 2026). Controllers and Actions in ASP.NET Core. 
       [Online].Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/actions 
       [Accessed 29  May. 2026]

    3. OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
       https://chat.openai.com/chat 
       [Accessed 29  May. 2026]
*/

/* Code Attribution: 
   The logic behind the BookingController folder is that it includes filtering, validation
   and concurrency handling. It was coded using the standard ASP.NET Core MVC 
   scaffolding patterns and guidance which was provided by Microsoft's official documentation 
   and was also helped by OpenAI's ChatGPT for any structural refinement and debugging.
*/

namespace CLDV6211_POE_EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index(string searchString, int? eventTypeFilter)
        {
            //This is to pass the search string back to the view so it stays in the input box
            ViewData["CurrentFilter"] = searchString;
            ViewData["EventTypeFilter"] = eventTypeFilter;

            //This is to query the data which includes related tables like event and venue
            var bookingsQuery = _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .ThenInclude(e => e.EventType)
                .AsQueryable();

            //This is to apply the filter if a search string was provided
            if (!string.IsNullOrEmpty(searchString))
            {
                bookingsQuery = bookingsQuery.Where(b =>
                    b.Venue.VenueName.Contains(searchString) ||
                    b.Event.EventName.Contains(searchString) ||
                    b.BookingId.ToString().Contains(searchString));
            }
            if (eventTypeFilter.HasValue && eventTypeFilter.Value > 0)
            {
                bookingsQuery = bookingsQuery.Where(b => b.Event.EventTypeId == eventTypeFilter.Value);
            }

            //This is to return the filtered list to the view
            return View(await bookingsQuery.ToListAsync());
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName");
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName");
            ViewData["EventTypes"] = _context.EventTypes.ToList();
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,BookingStartTime,BookingEndTime,VenueId,EventId")] Booking booking)
        {
            // This stops validation from failing because of empty navigation objects
            ModelState.Remove("Venue");
            ModelState.Remove("Event");

            if (ModelState.IsValid)
            {
                // This is for double booking
                //It checks if any existing booking has the same venue and the same start time
                bool isBooked = await _context.Bookings.AnyAsync(existing =>
    existing.VenueId == booking.VenueId &&
    booking.BookingStartTime < existing.BookingEndTime &&
    booking.BookingEndTime > existing.BookingStartTime);

                if (isBooked)
                {
                    ModelState.AddModelError("", "This venue is already booked for this specific start time!");
                }
                else
                {
                    _context.Bookings.Add(booking);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);

            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,BookingStartTime,BookingEndTime,VenueId,EventId")] Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            ModelState.Remove("Venue");
            ModelState.Remove("Event");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            return View(booking);
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }
        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        //GET: Bookings/Delete/
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
    }
    
