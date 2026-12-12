/* 
   This query is to merge booking, event, and venue information for the better display.
   Reference List: 
   1.Microsoft Learn(June 8-12, 2026) Creating Views
     [Online].Available at: https://learn.microsoft.com/en-us/sql/relational-databases/views/create-views
     [Accessed 28 May 2026]

   2.Microsoft (June 8-12, 2026). Querying Data. 
     [Online] Available at: https://learn.microsoft.com/en-us/ef/core/querying/ 
     [Accessed 28 May 2026]

   3.OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
     https://chat.openai.com/chat 
     [Accessed 28 May 2026]

   */

   /* Code Attribution:
    This Better Display SQl query script was created to provide a denormalized and consolidated 
    dataset for the EventEase booking platform which also simplified front-end data consumption. The 
    query follows the standard SQL relational database for views which is shown
    by the Microsoft documentation along with assistance in SQL syntax which is provided by 
    OpenAI's ChatGPT.
*/

CREATE VIEW vw_BookingDetails AS
SELECT 
    b.BookingID, 
    e.EventName, 
    v.VenueName, 
    e.EventDate
FROM [dbo].[Bookings] b
JOIN [dbo].[Events] e ON b.EventID = e.EventID
JOIN [dbo].[Venues] v ON e.VenueID = v.VenueID;
GO