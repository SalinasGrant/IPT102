CREATE PROCEDURE [dbo].[GetCarwash]
    @CarID INT
AS
BEGIN
    SELECT * 
    FROM [dbo].[Carwash]
    WHERE CarID = @CarID;
END;
GO
