using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace CLDV6211_POE_EventEase.Models
{
    public class Booking
    {
        [Key] //The [Key] shows that it is the Primary Key for the table
        public int BookingId { get; set; }


        [Required]
        public DateTime BookingStartTime { get; set; }

        [Required]
        public DateTime BookingEndTime { get; set; }

        // Foreign Keys from my ERD
        [Required]
        public int VenueId { get; set; }
        [ForeignKey("VenueId")]
        public required Venue? Venue { get; set; }

        [Required]
        public int EventId { get; set; }
        [ForeignKey("EventId")]
        public required Event? Event { get; set; }
    }
}

