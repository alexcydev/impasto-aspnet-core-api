USE BD_IMPASTO;
GO

DECLARE @Json NVARCHAR(MAX);

IF NOT EXISTS (SELECT 1 FROM Productos WHERE Nombre = N'Promo Personal')
BEGIN
    SET @Json = (
        SELECT p.IdProducto AS idProducto, v.Cantidad AS cantidad
        FROM (VALUES
            (N'Pizza Americana', N'Personal', 1),
            (N'Gaseosa 500 ml', NULL, 1),
            (N'Papas fritas', NULL, 1)
        ) AS v(Nombre, Tamanio, Cantidad)
        INNER JOIN Productos p ON p.Nombre = v.Nombre
        LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
        WHERE ISNULL(t.Nombre, N'') = ISNULL(v.Tamanio, N'')
        FOR JSON PATH
    );

    EXEC usp_InsertarPromocion
        @Nombre = N'Promo Personal',
        @Descripcion = N'Pizza americana personal, gaseosa de 500 ml y papas fritas',
        @Precio = 29.90,
        @Componentes = @Json;
END

IF NOT EXISTS (SELECT 1 FROM Productos WHERE Nombre = N'Promo Suprema Dúo')
BEGIN
    SET @Json = (
        SELECT p.IdProducto AS idProducto, v.Cantidad AS cantidad
        FROM (VALUES
            (N'Pizza Suprema', N'Mediana', 1),
            (N'Chicha morada 1 L', NULL, 1),
            (N'Rollos de pepperoni', NULL, 1)
        ) AS v(Nombre, Tamanio, Cantidad)
        INNER JOIN Productos p ON p.Nombre = v.Nombre
        LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
        WHERE ISNULL(t.Nombre, N'') = ISNULL(v.Tamanio, N'')
        FOR JSON PATH
    );

    EXEC usp_InsertarPromocion
        @Nombre = N'Promo Suprema Dúo',
        @Descripcion = N'Pizza suprema mediana, chicha morada de 1 L y rollos de pepperoni',
        @Precio = 51.90,
        @Componentes = @Json;
END

IF NOT EXISTS (SELECT 1 FROM Productos WHERE Nombre = N'Promo Carnívora')
BEGIN
    SET @Json = (
        SELECT p.IdProducto AS idProducto, v.Cantidad AS cantidad
        FROM (VALUES
            (N'Pizza Carnívora', N'Familiar', 1),
            (N'Gaseosa 1.5 L', NULL, 1),
            (N'Alitas BBQ', NULL, 1)
        ) AS v(Nombre, Tamanio, Cantidad)
        INNER JOIN Productos p ON p.Nombre = v.Nombre
        LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
        WHERE ISNULL(t.Nombre, N'') = ISNULL(v.Tamanio, N'')
        FOR JSON PATH
    );

    EXEC usp_InsertarPromocion
        @Nombre = N'Promo Carnívora',
        @Descripcion = N'Pizza carnívora familiar, gaseosa de 1.5 L y alitas BBQ',
        @Precio = 66.90,
        @Componentes = @Json;
END

IF NOT EXISTS (SELECT 1 FROM Productos WHERE Nombre = N'Promo Amigos')
BEGIN
    SET @Json = (
        SELECT p.IdProducto AS idProducto, v.Cantidad AS cantidad
        FROM (VALUES
            (N'Pizza Vegetariana', N'Mediana', 2),
            (N'Gaseosa 1.5 L', NULL, 2),
            (N'Nuggets de pollo', NULL, 1)
        ) AS v(Nombre, Tamanio, Cantidad)
        INNER JOIN Productos p ON p.Nombre = v.Nombre
        LEFT JOIN Tamanios t ON t.IdTamanio = p.IdTamanio
        WHERE ISNULL(t.Nombre, N'') = ISNULL(v.Tamanio, N'')
        FOR JSON PATH
    );

    EXEC usp_InsertarPromocion
        @Nombre = N'Promo Amigos',
        @Descripcion = N'Dos pizzas vegetarianas medianas, dos gaseosas de 1.5 L y nuggets de pollo',
        @Precio = 91.90,
        @Componentes = @Json;
END
GO