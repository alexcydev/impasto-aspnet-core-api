USE BD_IMPASTO;
GO

CREATE OR ALTER PROCEDURE usp_ValidarLogin
    @NombreUsuario VARCHAR(30),
    @Clave NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdUsuario, NombreUsuario, NombreCompleto
    FROM Usuarios
    WHERE NombreUsuario = @NombreUsuario
      AND ClaveHash = HASHBYTES('SHA2_256', @Clave)
      AND Estado = 1;
END
GO

EXEC usp_ValidarLogin 'cajero1', N'Caja123*';
EXEC usp_ValidarLogin 'cajero1', N'incorrecta';