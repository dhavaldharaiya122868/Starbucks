-- ====================================================================
-- DATABASE SCHEMA: tbl_Contact_Messages (Table Definition)
-- This query must be run only ONCE to create the table structure.
-- ====================================================================

CREATE TABLE tbl_Contact_Messages (
    -- Primary Key: Matches the 'MessageID' in the C# ContactMessage Model
    MessageID INT PRIMARY KEY IDENTITY(1,1),         
    
    -- Form Fields:
    Name NVARCHAR(150) NOT NULL,                     -- Customer's Name
    Email NVARCHAR(255) NOT NULL,                    -- Customer's Email Address
    Subject NVARCHAR(255) NOT NULL,                  -- Subject line of the inquiry
    
    -- NVARCHAR(MAX) is used for large text fields like the message body
    Message NVARCHAR(MAX) NOT NULL,                  -- Full message text
    
    -- Tracking Fields:
    DateSubmitted DATETIME NOT NULL DEFAULT GETDATE(), -- Timestamp of submission (defaults to current time)
    IsHandled BIT NOT NULL DEFAULT 0                  -- Flag (0=New, 1=Addressed by Admin)
);


-- ====================================================================
-- C - CREATE (INSERT) - Example SQL for testing/manual insertion
-- ====================================================================

-- INSERT INTO tbl_Contact_Messages (Name, Email, Subject, Message)
-- VALUES (
--     'Jane Doe',
--     'jane.doe@example.com',
--     'Query about Catering Services',
--     'I am looking to book coffee services for an event next month. Can you send me a quote?'
-- );


-- ====================================================================
-- R - READ (SELECT) - Example SQL for an Admin Panel
-- ====================================================================

-- SELECT MessageID, Name, Email, Subject, DateSubmitted
-- FROM tbl_Contact_Messages
-- WHERE IsHandled = 0 -- Filter for messages that still need attention
-- ORDER BY DateSubmitted ASC;


-- ====================================================================
-- U - UPDATE - Example SQL to mark a message as handled
-- (NOTE: Replace [MessageID] with the actual ID)
-- ====================================================================

-- UPDATE tbl_Contact_Messages
-- SET IsHandled = 1
-- WHERE MessageID = [MessageID];