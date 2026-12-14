USE BD_IMPASTO;
GO

CREATE OR ALTER PROCEDURE usp_ListarHistorialVentas
    @Desde DATE = NULL,
    @Hasta DATE = NULL,
    @Busqueda NVARCHAR(100) = NULL,
    @MetodoPago VARCHAR(10) = NULL,
    @Pagina INT = 1,
    @TamanioPagina INT = 5,
    @TotalRegistros INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @TotalRegistros = COUNT(*)
    FROM Ventas v
    LEFT JOIN Clientes c ON c.IdCliente = v.IdCliente
    WHERE (@Desde IS NULL OR v.FechaVenta >= @Desde)
    AND (@Hasta IS NULL OR CONVERT(DATE, v.FechaVenta) <= @Hasta)
    AND (@MetodoPago IS NULL OR v.MetodoPago = @MetodoPago)
    AND (
        @Busqueda IS NULL
        OR CHARINDEX(@Busqueda, COALESCE(v.NumeroBoleta, '')) > 0
        OR CHARINDEX(@Busqueda, COALESCE(c.Dni, '')) > 0
        OR CHARINDEX(
            @Busqueda,
            COALESCE(c.Nombres + N' ' + c.Apellidos, N'Cliente general')
        ) > 0
    );

    SELECT
        v.IdVenta,
        v.NumeroBoleta,
        v.FechaVenta,
        COALESCE(
            c.Nombres + N' ' + c.Apellidos,
            N'Cliente general'
        ) AS Cliente,
        c.Dni,
        u.NombreCompleto AS Cajero,
        v.TipoAtencion,
        v.MetodoPago,
        v.Subtotal,
        v.Igv,
        v.Total
    FROM Ventas v
    LEFT JOIN Clientes c ON c.IdCliente = v.IdCliente
    INNER JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
    WHERE (@Desde IS NULL OR v.FechaVenta >= @Desde)
    AND (@Hasta IS NULL OR CONVERT(DATE, v.FechaVenta) <= @Hasta)
    AND (@MetodoPago IS NULL OR v.MetodoPago = @MetodoPago)
    AND (
        @Busqueda IS NULL
        OR CHARINDEX(@Busqueda, COALESCE(v.NumeroBoleta, '')) > 0
        OR CHARINDEX(@Busqueda, COALESCE(c.Dni, '')) > 0
        OR CHARINDEX(
            @Busqueda,
            COALESCE(c.Nombres + N' ' + c.Apellidos, N'Cliente general')
        ) > 0
    )
    ORDER BY v.FechaVenta DESC, v.IdVenta DESC
    OFFSET (CONVERT(BIGINT, @Pagina) - 1) * @TamanioPagina ROWS
    FETCH NEXT @TamanioPagina ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE usp_ObtenerHistorialVenta
    @IdVenta INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        v.IdVenta,
        v.NumeroBoleta,
        v.FechaVenta,
        COALESCE(
            c.Nombres + N' ' + c.Apellidos,
            N'Cliente general'
        ) AS Cliente,
        c.Dni,
        u.NombreCompleto AS Cajero,
        v.TipoAtencion,
        v.MetodoPago,
        v.Subtotal,
        v.Igv,
        v.Total
    FROM Ventas v
    LEFT JOIN Clientes c ON c.IdCliente = v.IdCliente
    INNER JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
    WHERE v.IdVenta = @IdVenta;

    SELECT
        p.Nombre AS Producto,
        t.Nombre AS Tamanio,
        d.Cantidad,
        d.PrecioUnitario,
        d.Subtotal
    FROM DetalleVentas d
    INNER JOIN Productos p ON p.IdProducto = d.IdProducto
    LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
    WHERE d.IdVenta = @IdVenta
    ORDER BY d.IdDetalle;
END;
GO

USE BD_IMPASTO;
GO

SELECT name
FROM sys.procedures
WHERE name LIKE '%Historial%';