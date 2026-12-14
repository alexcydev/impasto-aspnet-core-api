USE BD_IMPASTO;
GO

CREATE OR ALTER PROCEDURE usp_ListarProductosVenta
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.IdProducto, c.Nombre AS Categoria, t.Nombre AS Tamanio,
           p.Nombre, p.Precio, p.Stock
    FROM Productos p
    INNER JOIN Categorias c ON c.IdCategoria = p.IdCategoria
    LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
    WHERE p.Estado = 1
      AND p.Stock > 0
      AND c.Nombre <> N'Promociones'
    ORDER BY p.IdCategoria, p.Nombre, p.IdTamanio;
END
GO

CREATE OR ALTER PROCEDURE usp_BuscarClientePorDni
    @Dni CHAR(8)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdCliente, Dni, Nombres, Apellidos
    FROM Clientes
    WHERE Dni = @Dni;
END
GO

CREATE OR ALTER PROCEDURE usp_RegistrarVenta
    @IdUsuario INT,
    @TipoAtencion VARCHAR(12),
    @MetodoPago VARCHAR(10),
    @MontoRecibido DECIMAL(10,2) = NULL,
    @Dni CHAR(8) = NULL,
    @Nombres NVARCHAR(60) = NULL,
    @Apellidos NVARCHAR(60) = NULL,
    @DetalleJson NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @TipoAtencion NOT IN ('En local', 'Para llevar')
        THROW 50101, N'El tipo de atención no es válido.', 1;

    IF @MetodoPago NOT IN ('Efectivo', 'Yape/Plin', 'Tarjeta')
        THROW 50102, N'El método de pago no es válido.', 1;

    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE IdUsuario = @IdUsuario AND Estado = 1)
        THROW 50103, N'El usuario no es válido.', 1;

    IF @DetalleJson IS NULL OR ISJSON(@DetalleJson) <> 1
        THROW 50104, N'El detalle de la venta no es válido.', 1;

    DECLARE @Items TABLE (IdProducto INT PRIMARY KEY, Cantidad INT NOT NULL);

    INSERT INTO @Items (IdProducto, Cantidad)
    SELECT IdProducto, SUM(Cantidad)
    FROM OPENJSON(@DetalleJson)
         WITH (IdProducto INT '$.idProducto', Cantidad INT '$.cantidad')
    GROUP BY IdProducto;

    IF NOT EXISTS (SELECT 1 FROM @Items)
        THROW 50104, N'La venta no tiene productos.', 1;

    IF EXISTS (SELECT 1 FROM @Items WHERE Cantidad < 1 OR Cantidad > 20)
        THROW 50105, N'La cantidad por producto debe estar entre 1 y 20.', 1;

    IF EXISTS (SELECT 1
               FROM @Items i
               LEFT JOIN Productos p ON p.IdProducto = i.IdProducto
               LEFT JOIN Categorias c ON c.IdCategoria = p.IdCategoria
               WHERE p.IdProducto IS NULL OR p.Estado = 0 OR c.Nombre = N'Promociones')
        THROW 50106, N'Hay productos que no están disponibles.', 1;

    -- Cliente (solo si se envía DNI)
    DECLARE @IdCliente INT = NULL;

    IF @Dni IS NOT NULL
    BEGIN
        IF LEN(@Dni) <> 8 OR @Dni LIKE '%[^0-9]%'
            THROW 50107, N'El DNI debe tener 8 dígitos.', 1;

        SELECT @IdCliente = IdCliente FROM Clientes WHERE Dni = @Dni;

        IF @IdCliente IS NULL
           AND (NULLIF(LTRIM(RTRIM(@Nombres)), N'') IS NULL OR NULLIF(LTRIM(RTRIM(@Apellidos)), N'') IS NULL)
            THROW 50108, N'El cliente no está registrado. Ingrese nombres y apellidos.', 1;
    END

    -- Importes (los precios incluyen IGV 18 %)
    DECLARE @Total DECIMAL(10,2), @Subtotal DECIMAL(10,2), @Igv DECIMAL(10,2), @Vuelto DECIMAL(10,2) = NULL;

    SELECT @Total = SUM(i.Cantidad * p.Precio)
    FROM @Items i
    INNER JOIN Productos p ON p.IdProducto = i.IdProducto;

    SET @Subtotal = ROUND(@Total / 1.18, 2);
    SET @Igv = @Total - @Subtotal;

    IF @MetodoPago = 'Efectivo'
    BEGIN
        IF @MontoRecibido IS NULL OR @MontoRecibido < @Total
            THROW 50109, N'El monto recibido es menor al total.', 1;

        SET @Vuelto = @MontoRecibido - @Total;
    END
    ELSE
        SET @MontoRecibido = NULL;

    DECLARE @IdVenta INT, @NumeroBoleta VARCHAR(15) = NULL, @Correlativo INT;

    BEGIN TRANSACTION;

    -- Descuenta stock solo si alcanza
    UPDATE p
    SET p.Stock = p.Stock - i.Cantidad
    FROM Productos p
    INNER JOIN @Items i ON i.IdProducto = p.IdProducto
    WHERE p.Stock >= i.Cantidad;

    IF @@ROWCOUNT <> (SELECT COUNT(*) FROM @Items)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50110, N'Stock insuficiente para uno o más productos.', 1;
    END

    IF @Dni IS NOT NULL
    BEGIN
        IF @IdCliente IS NULL
        BEGIN
            INSERT INTO Clientes (Dni, Nombres, Apellidos)
            VALUES (@Dni, LTRIM(RTRIM(@Nombres)), LTRIM(RTRIM(@Apellidos)));

            SET @IdCliente = SCOPE_IDENTITY();
        END

        -- Correlativo de boleta (el UPDATE bloquea la fila y evita duplicados)
        UPDATE Correlativos
        SET @Correlativo = UltimoNumero = UltimoNumero + 1
        WHERE Serie = 'B001';

        SET @NumeroBoleta = 'B001-' + RIGHT('00000000' + CAST(@Correlativo AS VARCHAR(8)), 8);
    END

    INSERT INTO Ventas (NumeroBoleta, IdCliente, IdUsuario, TipoAtencion, MetodoPago,
                        Subtotal, Igv, Total, MontoRecibido, Vuelto)
    VALUES (@NumeroBoleta, @IdCliente, @IdUsuario, @TipoAtencion, @MetodoPago,
            @Subtotal, @Igv, @Total, @MontoRecibido, @Vuelto);

    SET @IdVenta = SCOPE_IDENTITY();

    INSERT INTO DetalleVentas (IdVenta, IdProducto, Cantidad, PrecioUnitario, Subtotal)
    SELECT @IdVenta, i.IdProducto, i.Cantidad, p.Precio, i.Cantidad * p.Precio
    FROM @Items i
    INNER JOIN Productos p ON p.IdProducto = i.IdProducto;

    INSERT INTO PedidosCocina (IdVenta) VALUES (@IdVenta);

    COMMIT TRANSACTION;

    SELECT @IdVenta AS IdVenta, @NumeroBoleta AS NumeroBoleta, @Total AS Total, @Vuelto AS Vuelto;
END
GO

CREATE OR ALTER PROCEDURE usp_ObtenerBoleta
    @IdVenta INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT v.IdVenta, v.NumeroBoleta, v.FechaVenta, v.TipoAtencion, v.MetodoPago,
           v.Subtotal, v.Igv, v.Total, v.MontoRecibido, v.Vuelto,
           c.Dni, c.Nombres, c.Apellidos, u.NombreCompleto AS Cajero
    FROM Ventas v
    INNER JOIN Clientes c ON c.IdCliente = v.IdCliente
    INNER JOIN Usuarios u ON u.IdUsuario = v.IdUsuario
    WHERE v.IdVenta = @IdVenta
      AND v.NumeroBoleta IS NOT NULL;

    SELECT d.Cantidad, p.Nombre AS Producto, t.Nombre AS Tamanio,
           d.PrecioUnitario, d.Subtotal
    FROM DetalleVentas d
    INNER JOIN Productos p ON p.IdProducto = d.IdProducto
    LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
    WHERE d.IdVenta = @IdVenta
    ORDER BY d.IdDetalle;
END
GO
