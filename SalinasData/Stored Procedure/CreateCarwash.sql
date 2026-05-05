CREATE PROCEDURE [dbo].[CreateCarwash]
    @Customersname NVARCHAR(100),
    @Contactnumber NVARCHAR(100) = NULL,
    @Carmodel NVARCHAR(100) = NULL,
    @Carcolor NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO [dbo].[Carwash] (Customersname, Contactnumber, Carmodel, Carcolor)
    VALUES (@Customersname, @Contactnumber, @Carmodel, @Carcolor);
END;
GO
