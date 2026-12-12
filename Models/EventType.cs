namespace CLDV6211_POE_EventEase.Models
{
    using System.ComponentModel.DataAnnotations;

    public class EventType
    {
        [Key]
        public int EventTypeId { get; set; }
        [Required]
        public string TypeName { get; set; }
    }
}