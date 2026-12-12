/* 
   This query is to add the foreign key to link the Events to the EventType lookup table.

   Reference List: 

   1.Microsoft Learn(June 8-12, 2026) Create foreign key relationships
     [Online].Available at: https://learn.microsoft.com/en-us/sql/relational-databases/tables/create-foreign-key-relationships
     [Accessed 28 May 2026]

   2.OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
     https://chat.openai.com/chat 
     [Accessed 28 May 2026]
*/

/* Code Attribution:
    This Foreignkey Link SQL query script makes use of a foreign key constraint in order to enforce referential integrity 
    between the Events table and the EventType lookup table. This query script includes 
    conditional checks in order to make sure that the execution which follows the best practices for 
    database schema management as as shown by the Microsoft documentation and also helped by OpenAI's 
    ChatGPT.
*/

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Events_EventType')
BEGIN
    ALTER TABLE [dbo].[Events]
    ADD CONSTRAINT [FK_Events_EventType] 
    FOREIGN KEY ([EventTypeId]) REFERENCES [dbo].[EventType]([EventTypeId]);
END