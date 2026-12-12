using System;
using System.ComponentModel.DataAnnotations;

namespace CLDV6211_POE_EventEase.Models
{
    public class BookingViewModel
    {
        [Key]
        [Display(Name = "Booking ID")]
        public string BookingID { get; set; }

        [Display(Name = "Event Name")]
        public string EventName { get; set; }

        [Display(Name = "Venue Name")]
        public string VenueName { get; set; }

        public string Location { get; set; }

        public int Capacity { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }
    }
}