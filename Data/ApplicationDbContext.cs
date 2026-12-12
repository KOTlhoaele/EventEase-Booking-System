using Microsoft.EntityFrameworkCore;
using CLDV6211_POE_EventEase.Models;

/*
    Reference List:
    1. Microsoft (June 8-12, 2026). Entity Framework Core. 
       [Online]. Available at: https://learn.microsoft.com/en-us/ef/core/ 
       [Accessed: 29 May 2026]

    2. Microsoft (June 8-12, 2026). DbContext Lifetime, Configuration, and Initialization. 
       [Online]. Available at: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/ 
       [Accessed: 29 May 2026]

    3. OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
       https://chat.openai.com/chat 
       [Accessed 29 May 2026]
*/

/* Code Attribution:
    The purpose of the implementation of the DbContext is to serve as the central bridge between the application models 
    and the SQL database which defines the entity mappings and relationships. The configuration 
    follows the standard Entity Framework Core and makes use of the Fluent API for 
    relationship definition as shown by Microsoft documentation and also with help from OpenAI's ChatGPT.
*/

namespace CLDV6211_POE_EventEase.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // These create the actual tables in your SQL database
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<EventType> EventTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EventType>().ToTable("EventType");

            modelBuilder.Entity<Event>()
    .HasOne(e => e.EventType)
    .WithMany()
    .HasForeignKey(e => e.EventTypeId);
        }
    }
 }
    

    
