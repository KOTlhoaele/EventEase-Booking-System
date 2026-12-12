using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CLDV6211_POE_EventEase.Data;
using CLDV6211_POE_EventEase.Models;

/*The changes made to the events controller is it now filters events based on type, date range, and also checks venue availability.
 
Also for the events controller the way it was changed to implement filtering and validation it made use of
IQueryable for better data retrieval and custom model state validation to make sure of things like as venue availability 
throughout the CRUD operations.

Reference List: 
1.Microsoft (June 8-12, 2026).Tutorial: Implement basic CRUD functionality - ASP.NET MVC with EF Core. 
  [Online] Available at: https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/crud 
  [Accessed 29 May 2026]

2.OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
  https://chat.openai.com/chat 
  [Accessed 29 May. 2026]

 */

/* Code Attribution:
    The changes that were made to this controller is that there is an implementation of advanced filtering 
    using IQueryable and a custom venue availability validation for the CRUD operations. It was also coded using
     ASP.NET Core MVC and there was documentation provided by Microsoft, 
    and help from OpenAI's ChatGPT for the debugging and for any touch ups.
*/

namespace CLDV6211_POE_EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Events
        // GET: Events
        public async Task<IActionResult> Index(int? eventTypeId, DateTime? startDate, DateTime? endDate)
        {
            //I used IQueryable for proper database filtering
            var eventsQuery = _context.Events
                .Include(e => e.Venue)
                .Include(e => e.EventType)
                .AsQueryable();

            //This is for the advanced filtering
            if (eventTypeId.HasValue)
                eventsQuery = eventsQuery.Where(e => e.EventTypeId == eventTypeId.Value);

            if (startDate.HasValue)
                eventsQuery = eventsQuery.Where(e => e.EventDate >= startDate.Value);

            if (endDate.HasValue)
                eventsQuery = eventsQuery.Where(e => e.EventDate <= endDate.Value);

            //This is to restore the filtering data and for the filter dropdown
            var viewModel = new EventListViewModel
            {
                Events = await eventsQuery.ToListAsync(),
                EventTypes = await _context.EventTypes.ToListAsync(),
                SelectedEventTypeId = eventTypeId
            };

            return View(viewModel);
        }
        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // GET: Events/Create
        
        public IActionResult Create()
        {
            // This fetches all venues
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName");

            //This fetches all event types from the database
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "TypeName");
            ViewData["EventTypes"] = _context.EventTypes.ToList();
            return View();
        }


        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventId,EventDate,EventName,VenueId,EventTypeId")] Event @event)
        {

            if (!IsVenueAvailable(@event.VenueId, @event.EventDate, null))
            {
                ModelState.AddModelError("VenueId", "This venue is already booked for the selected date.");
            }

            if (ModelState.IsValid)
            {

                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "TypeName", @event.EventTypeId);
            return View(@event);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events.FindAsync(id);
            if (@event == null) return NotFound();

            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "TypeName", @event.EventTypeId);

            return View(@event);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,EventDate,EventName,VenueId,EventTypeId")] Event @event)
        {
            if (id != @event.EventId) return NotFound();

            if (!IsVenueAvailable(@event.VenueId, @event.EventDate, @event.EventId))
            {
                ModelState.AddModelError("VenueId", "This venue is already booked for the selected date.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "TypeName", @event.EventTypeId);

            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event != null)
            {
                _context.Events.Remove(@event);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.EventId == id);
        }
        public class EventListViewModel
        {
            public IEnumerable<Event> Events { get; set; } = new List<Event>();
            public IEnumerable<EventType> EventTypes { get; set; } = new List<EventType>();
            public int? SelectedEventTypeId { get; set; }
        }

        private bool IsVenueAvailable(int venueId, DateTime eventDate, int? currentEventId)
        {
            //This checks if there are any other events booked at this venue on the same date
            return !_context.Events.Any(e =>
                e.VenueId == venueId &&
                e.EventDate.Date == eventDate.Date &&
                e.EventId != currentEventId);
        }
    }
}
