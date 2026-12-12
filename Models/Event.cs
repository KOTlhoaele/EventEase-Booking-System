using System.ComponentModel.DataAnnotations;

namespace CLDV6211_POE_EventEase.Models
{
    public class Event
    {
        [Key] //The [Key] shows that it is the Primary Key for the table
        public int EventId { get; set; }

        [Required] //The [Required] is to make sure that the field cannot be left empty
        public DateTime EventDate { get; set; }

        
        [StringLength(50)] // This matches the SQL varchar limit
        public required string EventName { get; set; }

        // Foreign Key from my ERD
        [Required]
        public int VenueId { get; set; }
        public Venue? Venue { get; set; }

        public int? EventTypeId { get; set; }
        public virtual EventType? EventType { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();


    }
}