CREATE PROCEDURE [dbo].[UpdateCarwash]
    @CarID INT,
    @Customersname NVARCHAR(100),
    @Contactnumber NVARCHAR(100) = NULL,
    @Carmodel NVARCHAR(100) = NULL,
    @Carcolor NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE [dbo].[Carwash]
    SET Customersname = @Customersname,
        Contactnumber = @Contactnumber,
        Carmodel = @Carmodel,
        Carcolor = @Carcolor
    WHERE CarID = @CarID;
END;
GO
