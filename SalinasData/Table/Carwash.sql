CREATE TABLE [dbo].[Carwash]
(
	[CarID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Customersname] NCHAR(100) NULL, 
    [Contactnumber] NCHAR(100) NULL, 
    [Carmodel] NCHAR(100) NULL, 
    [Carcolor] NCHAR(10) NULL
)
