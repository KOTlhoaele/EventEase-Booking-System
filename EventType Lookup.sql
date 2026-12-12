/* 
This query is to add a new EventType lookup to the database with specific categories.

Reference List:
1. Microsoft Learn(June 8-12, 2026). CREATE TABLE (Transact-SQL)
   [Online].Available at: https://learn.microsoft.com/en-us/sql/t-sql/statements/create-table-transact-sql
   [Accessed 28 May 2026]

2. GeeksforGeeks (1 May 2026). Introduction to Database Normalization
   [Online].Available at: https://www.geeksforgeeks.org/dbms/introduction-of-database-normalization/
   [Accessed 28 May 2026]

3. OpenAI (2023). ChatGPT (Mar 14 version) [Large language model]. 
   https://chat.openai.com/chat 
   [Accessed 28 May 2026]

 */

 /* Code Attribution:
    This EventType Lookup SQL query script to implement a normalized lookup table for 
    EventTypes which also ensures data integrity across the EventEase application. The 
    implementation also follows the standard relational database normalization principles 
    which is shown the by Microsoft documentation and also the syntax refinement was provided by 
    OpenAI's ChatGPT.
*/

CREATE TABLE EventType (
    EventTypeID INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL
);

INSERT INTO EventType (TypeName) VALUES 
('Wedding'),
('Birthday Party'),
('Weekend Getaway'),
('Graduation Party'),
('Concert');