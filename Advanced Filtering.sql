/*
   This query handles advanced filtering for the EventEase booking system.
   Reference List: 
   1.Microsoft Learn(June 8-12, 2026) Create a stored procedure
     [Online].Available at: https://learn.microsoft.com/en-us/sql/relational-databases/stored-procedures/create-a-stored-procedure
     [Accessed: 28 May 2026]

    2.Microsoft (June 8-12, 2026). Querying Data. 
      [Online] Available at: https://learn.microsoft.com/en-us/ef/core/querying/ 
      [Accessed 28 May 2026]

    3.OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
      https://chat.openai.com/chat 
      [Accessed 28 May 2026]
*/

/* Code Attribution:
    This advanced filtering query script was created to make use of the advanced filtering logic for the 
    EventEase booking system also making sure of efficient data retrieval across related tables. 
    The implementation of the query follows the standard SQL Server stored procedure which is shown
    in Microsoft documentation along with help from OpenAI's ChatGPT.
*/

ALTER PROCEDURE sp_SearchEvents
    @EventTypeId INT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL,
    @VenueId INT = NULL
AS
BEGIN
    SELECT e.EventName, e.EventDate, v.VenueName, et.TypeName
    FROM [dbo].[Events] e
    JOIN [dbo].[Venues] v ON e.VenueId = v.VenueId
    JOIN [dbo].[EventType] et ON e.EventTypeId = et.EventTypeId
    WHERE 
        (@EventTypeId IS NULL OR e.EventTypeId = @EventTypeId)
        AND (@StartDate IS NULL OR e.EventDate >= @StartDate)
        AND (@EndDate IS NULL OR e.EventDate <= @EndDate)
        AND (@VenueId IS NULL OR e.VenueId = @VenueId);
END