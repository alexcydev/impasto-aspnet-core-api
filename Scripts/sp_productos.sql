USE BD_IMPASTO;
GO

CREATE OR ALTER PROCEDURE usp_ListarCategoriasProducto
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdCategoria, Nombre, TieneTamanio
    FROM Categorias
    WHERE Nombre <> N'Promociones'
    ORDER BY IdCategoria;
END
GO

CREATE OR ALTER PROCEDURE usp_ListarTamanios
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdTamanio, Nombre
    FROM Tamanios
    ORDER BY IdTamanio;
END
GO

CREATE OR ALTER PROCEDURE usp_ListarProductos
    @Nombre NVARCHAR(100) = NULL,
    @IdCategoria INT = NULL,
    @Estado BIT = NULL,
    @Pagina INT = 1,
    @TamanioPagina INT = 5,
    @TotalRegistros INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @TotalRegistros = COUNT(*)
    FROM Productos p
    INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
    WHERE c.Nombre <> N'Promociones'
      AND (@Nombre IS NULL OR p.Nombre LIKE N'%' + @Nombre + N'%')
      AND (@IdCategoria IS NULL OR p.IdCategoria = @IdCategoria)
      AND (@Estado IS NULL OR p.Estado = @Estado);

    SELECT p.IdProducto, p.IdCategoria, c.Nombre AS Categoria,
           p.IdTamanio, t.Nombre AS Tamanio, p.Nombre, p.Descripcion,
           p.Precio, p.Stock, p.Estado
    FROM Productos p
    INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
    LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
    WHERE c.Nombre <> N'Promociones'
      AND (@Nombre IS NULL OR p.Nombre LIKE N'%' + @Nombre + N'%')
      AND (@IdCategoria IS NULL OR p.IdCategoria = @IdCategoria)
      AND (@Estado IS NULL OR p.Estado = @Estado)
    ORDER BY p.IdCategoria, p.Nombre, p.IdTamanio
    OFFSET (@Pagina - 1) * @TamanioPagina ROWS
    FETCH NEXT @TamanioPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE usp_ObtenerProducto
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.IdProducto, p.IdCategoria, c.Nombre AS Categoria,
           p.IdTamanio, t.Nombre AS Tamanio, p.Nombre, p.Descripcion,
           p.Precio, p.Stock, p.Estado
    FROM Productos p
    INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
    LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
    WHERE p.IdProducto = @IdProducto
      AND c.Nombre <> N'Promociones';
END
GO

CREATE OR ALTER PROCEDURE usp_InsertarProducto
    @IdCategoria INT,
    @IdTamanio INT = NULL,
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @Precio DECIMAL(10,2),
    @Stock INT,
    @Estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TieneTamanio BIT;

    SELECT @TieneTamanio = TieneTamanio
    FROM Categorias
    WHERE IdCategoria = @IdCategoria
      AND Nombre <> N'Promociones';

    IF @TieneTamanio IS NULL
        THROW 50001, N'La categoría seleccionada no es válida.', 1;

    IF @TieneTamanio = 1 AND @IdTamanio IS NULL
        THROW 50002, N'La categoría seleccionada requiere un tamaño.', 1;

    IF @TieneTamanio = 0 AND @IdTamanio IS NOT NULL
        THROW 50003, N'La categoría seleccionada no admite tamaño.', 1;

    IF EXISTS (SELECT 1 FROM Productos
               WHERE Nombre = @Nombre
                 AND ((IdTamanio = @IdTamanio) OR (IdTamanio IS NULL AND @IdTamanio IS NULL)))
        THROW 50004, N'Ya existe un producto con ese nombre y tamaño.', 1;

    INSERT INTO Productos (IdCategoria, IdTamanio, Nombre, Descripcion, Precio, Stock, Estado)
    VALUES (@IdCategoria, @IdTamanio, @Nombre, @Descripcion, @Precio, @Stock, @Estado);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdProducto;
END
GO

CREATE OR ALTER PROCEDURE usp_ActualizarProducto
    @IdProducto INT,
    @IdCategoria INT,
    @IdTamanio INT = NULL,
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @Precio DECIMAL(10,2),
    @Stock INT,
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TieneTamanio BIT;

    IF NOT EXISTS (SELECT 1
                   FROM Productos p
                   INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
                   WHERE p.IdProducto = @IdProducto
                     AND c.Nombre <> N'Promociones')
        THROW 50005, N'El producto no existe.', 1;

    SELECT @TieneTamanio = TieneTamanio
    FROM Categorias
    WHERE IdCategoria = @IdCategoria
      AND Nombre <> N'Promociones';

    IF @TieneTamanio IS NULL
        THROW 50001, N'La categoría seleccionada no es válida.', 1;

    IF @TieneTamanio = 1 AND @IdTamanio IS NULL
        THROW 50002, N'La categoría seleccionada requiere un tamaño.', 1;

    IF @TieneTamanio = 0 AND @IdTamanio IS NOT NULL
        THROW 50003, N'La categoría seleccionada no admite tamaño.', 1;

    IF EXISTS (SELECT 1 FROM Productos
               WHERE Nombre = @Nombre
                 AND IdProducto <> @IdProducto
                 AND ((IdTamanio = @IdTamanio) OR (IdTamanio IS NULL AND @IdTamanio IS NULL)))
        THROW 50004, N'Ya existe un producto con ese nombre y tamaño.', 1;

    UPDATE Productos
    SET IdCategoria = @IdCategoria,
        IdTamanio = @IdTamanio,
        Nombre = @Nombre,
        Descripcion = @Descripcion,
        Precio = @Precio,
        Stock = @Stock,
        Estado = @Estado
    WHERE IdProducto = @IdProducto;
END
GO

CREATE OR ALTER PROCEDURE usp_CambiarEstadoProducto
    @IdProducto INT,
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1
                   FROM Productos p
                   INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
                   WHERE p.IdProducto = @IdProducto
                     AND c.Nombre <> N'Promociones')
        THROW 50005, N'El producto no existe.', 1;

    UPDATE Productos
    SET Estado = @Estado
    WHERE IdProducto = @IdProducto;
END
GO

DECLARE @total INT;
GO

EXEC usp_ListarProductos @Pagina = 1, @TamanioPagina = 5, @TotalRegistros = @total OUTPUT;
SELECT @total AS Total;
GO

EXEC usp_ObtenerProducto 1;
EXEC usp_InsertarProducto 1, NULL, N'Pizza Test', NULL, 10, 5;