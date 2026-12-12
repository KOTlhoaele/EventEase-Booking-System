using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CLDV6211_POE_EventEase.Migrations
{
    /// <inheritdoc />
    public partial class CreateViewBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    CREATE VIEW ViewBookings AS
    SELECT 
        b.BookingId,
        e.EventName,
        v.VenueName,
        v.VenueLocation,
        v.VenueCapacity,
        b.BookingStartTime AS StartDate,
        b.BookingEndTime AS EndDate
    FROM 
        Bookings b
    INNER JOIN 
        Events e ON b.EventId = e.EventId
    INNER JOIN 
        Venues v ON e.VenueId = v.VenueId;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Venues_VenueId",
                table: "Bookings");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Venues_VenueId",
                table: "Bookings",
                column: "VenueId",
                principalTable: "Venues",
                principalColumn: "VenueId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
