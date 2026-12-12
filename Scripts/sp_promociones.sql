USE BD_IMPASTO;
GO

CREATE OR ALTER PROCEDURE usp_ListarPromociones
    @Nombre NVARCHAR(100) = NULL,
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
    WHERE c.Nombre = N'Promociones'
      AND (@Nombre IS NULL OR p.Nombre LIKE N'%' + @Nombre + N'%')
      AND (@Estado IS NULL OR p.Estado = @Estado);

    SELECT p.IdProducto AS IdPromocion, p.Nombre, p.Descripcion, p.Precio, p.Estado,
           ISNULL(r.PrecioReferencial, 0) AS PrecioReferencial,
           ISNULL(r.StockCalculado, 0) AS Stock
    FROM Productos p
    INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
    OUTER APPLY (
        SELECT SUM(comp.Precio * d.Cantidad) AS PrecioReferencial,
               MIN(CASE WHEN comp.Estado = 1 THEN comp.Stock / d.Cantidad ELSE 0 END) AS StockCalculado
        FROM PromocionDetalle d
        INNER JOIN Productos comp ON comp.IdProducto = d.IdProducto
        WHERE d.IdPromocion = p.IdProducto
    ) r
    WHERE c.Nombre = N'Promociones'
      AND (@Nombre IS NULL OR p.Nombre LIKE N'%' + @Nombre + N'%')
      AND (@Estado IS NULL OR p.Estado = @Estado)
    ORDER BY p.Nombre
    OFFSET (@Pagina - 1) * @TamanioPagina ROWS
    FETCH NEXT @TamanioPagina ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE usp_ObtenerPromocion
    @IdPromocion INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.IdProducto AS IdPromocion, p.Nombre, p.Descripcion, p.Precio, p.Estado,
           ISNULL(r.PrecioReferencial, 0) AS PrecioReferencial,
           ISNULL(r.StockCalculado, 0) AS Stock
    FROM Productos p
    INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
    OUTER APPLY (
        SELECT SUM(comp.Precio * d.Cantidad) AS PrecioReferencial,
               MIN(CASE WHEN comp.Estado = 1 THEN comp.Stock / d.Cantidad ELSE 0 END) AS StockCalculado
        FROM PromocionDetalle d
        INNER JOIN Productos comp ON comp.IdProducto = d.IdProducto
        WHERE d.IdPromocion = p.IdProducto
    ) r
    WHERE p.IdProducto = @IdPromocion
      AND c.Nombre = N'Promociones';

    SELECT d.IdProducto, p.Nombre, t.Nombre AS Tamanio, c.Nombre AS Categoria,
           d.Cantidad, p.Precio AS PrecioUnitario, p.Stock, p.Estado
    FROM PromocionDetalle d
    INNER JOIN Productos p ON p.IdProducto = d.IdProducto
    INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
    LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
    WHERE d.IdPromocion = @IdPromocion
    ORDER BY c.IdCategoria, p.Nombre;
END
GO

CREATE OR ALTER PROCEDURE usp_CambiarEstadoPromocion
    @IdPromocion INT,
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1
                   FROM Productos p
                   INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
                   WHERE p.IdProducto = @IdPromocion
                     AND c.Nombre = N'Promociones')
        THROW 50011, N'La promoción no existe.', 1;

    UPDATE Productos
    SET Estado = @Estado
    WHERE IdProducto = @IdPromocion;
END
GO

CREATE OR ALTER PROCEDURE usp_InsertarPromocion
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @Precio DECIMAL(10,2),
    @Componentes NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdCategoriaPromo INT;
    DECLARE @PrecioReferencial DECIMAL(10,2);
    DECLARE @Mensaje NVARCHAR(250);
    DECLARE @IdPromocion INT;
    DECLARE @Detalle TABLE (IdProducto INT NULL, Cantidad INT NULL);

    SELECT @IdCategoriaPromo = IdCategoria
    FROM Categorias
    WHERE Nombre = N'Promociones';

    IF @Componentes IS NULL OR ISJSON(@Componentes) <> 1
        THROW 50014, N'La lista de componentes no es válida.', 1;

    INSERT INTO @Detalle (IdProducto, Cantidad)
    SELECT IdProducto, Cantidad
    FROM OPENJSON(@Componentes)
    WITH (IdProducto INT '$.idProducto', Cantidad INT '$.cantidad');

    IF NOT EXISTS (SELECT 1 FROM @Detalle)
        THROW 50013, N'La promoción debe incluir al menos una pizza, una bebida y un acompañamiento.', 1;

    IF EXISTS (SELECT 1 FROM @Detalle
               WHERE IdProducto IS NULL OR Cantidad IS NULL OR Cantidad NOT BETWEEN 1 AND 10)
        THROW 50016, N'Cada componente debe tener un producto y una cantidad entre 1 y 10.', 1;

    IF EXISTS (SELECT IdProducto FROM @Detalle GROUP BY IdProducto HAVING COUNT(*) > 1)
        THROW 50017, N'No se puede repetir un producto en la promoción.', 1;

    IF EXISTS (SELECT 1
               FROM @Detalle d
               LEFT JOIN Productos p ON p.IdProducto = d.IdProducto
               WHERE p.IdProducto IS NULL OR p.Estado = 0 OR p.IdCategoria = @IdCategoriaPromo)
        THROW 50014, N'Todos los componentes deben ser productos activos y no pueden ser promociones.', 1;

    IF (SELECT COUNT(DISTINCT c.Nombre)
        FROM @Detalle d
        INNER JOIN Productos p ON p.IdProducto = d.IdProducto
        INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
        WHERE c.Nombre IN (N'Pizzas', N'Bebidas', N'Acompañamientos')) < 3
        THROW 50013, N'La promoción debe incluir al menos una pizza, una bebida y un acompañamiento.', 1;

    IF EXISTS (SELECT 1 FROM Productos WHERE Nombre = @Nombre AND IdCategoria = @IdCategoriaPromo)
        THROW 50012, N'Ya existe una promoción con ese nombre.', 1;

    SELECT @PrecioReferencial = SUM(p.Precio * d.Cantidad)
    FROM @Detalle d
    INNER JOIN Productos p ON p.IdProducto = d.IdProducto;

    IF @Precio >= @PrecioReferencial OR @Precio < @PrecioReferencial * 0.80
    BEGIN
        SET @Mensaje = CONCAT(N'El precio debe estar entre S/ ',
            CONVERT(VARCHAR(20), CAST(@PrecioReferencial * 0.80 AS DECIMAL(10,2))),
            N' y S/ ',
            CONVERT(VARCHAR(20), CAST(@PrecioReferencial - 0.01 AS DECIMAL(10,2))),
            N' (la suma de los componentes es S/ ',
            CONVERT(VARCHAR(20), @PrecioReferencial),
            N').');
        THROW 50015, @Mensaje, 1;
    END

    BEGIN TRANSACTION;

    INSERT INTO Productos (IdCategoria, IdTamanio, Nombre, Descripcion, Precio, Stock, Estado)
    VALUES (@IdCategoriaPromo, NULL, @Nombre, @Descripcion, @Precio, 0, 1);

    SET @IdPromocion = SCOPE_IDENTITY();

    INSERT INTO PromocionDetalle (IdPromocion, IdProducto, Cantidad)
    SELECT @IdPromocion, IdProducto, Cantidad
    FROM @Detalle;

    COMMIT TRANSACTION;

    SELECT @IdPromocion AS IdPromocion;
END
GO