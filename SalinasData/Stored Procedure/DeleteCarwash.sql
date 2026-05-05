CREATE PROCEDURE [dbo].[DeleteCarwash]
    @CarID INT
AS
BEGIN
    DELETE FROM [dbo].[Carwash]
    WHERE CarID = @CarID;
END;
GO
