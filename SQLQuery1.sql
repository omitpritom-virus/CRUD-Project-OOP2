USE PRITOM;
GO
 
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NULL,
    Password VARCHAR(50) NULL,
    FullName VARCHAR(100) NULL,
    PhoneNumber VARCHAR(20) NULL,
    Destination VARCHAR(100) NULL
);
GO
 

 
SELECT * FROM Users;