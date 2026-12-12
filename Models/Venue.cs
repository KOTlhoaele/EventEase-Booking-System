using System.ComponentModel.DataAnnotations;


//I used Data Annotations for example [Key] and [Required] to direct my C# models directly to the SQL schema I designed and
//to handle basic data validation automatically.

namespace CLDV6211_POE_EventEase.Models
{
    public class Venue
    {
        [Key] //The [Key] shows that it is the Primary Key for the table
        public int VenueId { get; set; }

        [Required] //The [Required] is to make sure that the field cannot be left empty
        [StringLength(50)]
        public required string VenueName { get; set; }

        
        [StringLength(100)] // This matches the SQL varchar limit
        public required string VenueLocation { get; set; }

        [Required]
        public int VenueCapacity { get; set; }

        public string? VenueImageUploads { get; set; }


        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public string? ImageUrl { get; internal set; }
        
    }
}