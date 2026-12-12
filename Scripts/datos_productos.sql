USE BD_IMPASTO;
GO

UPDATE Productos
SET Nombre = N'Pizza Carnívora'
WHERE Nombre = N'Pizza Camívora';
GO

INSERT INTO Productos (IdCategoria, IdTamanio, Nombre, Descripcion, Precio, Stock)
SELECT c.IdCategoria, t.IdTamanio, v.Nombre, v.Descripcion, v.Precio, v.Stock
FROM (VALUES
    (N'Acompañamientos', NULL, N'Alitas BBQ x12', N'Doce alitas con salsa BBQ', 31.90, 30),
    (N'Acompañamientos', NULL, N'Nuggets de pollo', NULL, 19.90, 30),
    (N'Bebidas', NULL, N'Chicha morada 1 L', NULL, 5.50, 60),
    (N'Pizzas', N'Personal', N'Pizza Americana', NULL, 17.90, 50),
    (N'Pizzas', N'Mediana', N'Pizza Americana', NULL, 29.90, 50),
    (N'Pizzas', N'Familiar', N'Pizza Americana', NULL, 41.90, 50),
    (N'Pizzas', N'Personal', N'Pizza Suprema', NULL, 21.90, 50),
    (N'Pizzas', N'Mediana', N'Pizza Suprema', NULL, 36.90, 50),
    (N'Pizzas', N'Familiar', N'Pizza Suprema', NULL, 49.90, 50),
    (N'Pizzas', N'Personal', N'Pizza Carnívora', NULL, 20.90, 50),
    (N'Pizzas', N'Mediana', N'Pizza Carnívora', NULL, 35.90, 50),
    (N'Pizzas', N'Familiar', N'Pizza Carnívora', NULL, 47.90, 50),
    (N'Pizzas', N'Personal', N'Pizza Vegetariana', NULL, 18.90, 50),
    (N'Pizzas', N'Mediana', N'Pizza Vegetariana', NULL, 31.90, 50),
    (N'Pizzas', N'Familiar', N'Pizza Vegetariana', NULL, 43.90, 50)
) AS v(Categoria, Tamanio, Nombre, Descripcion, Precio, Stock)
INNER JOIN Categorias c ON c.Nombre = v.Categoria
LEFT JOIN Tamanios t ON t.Nombre = v.Tamanio
WHERE NOT EXISTS (
    SELECT 1
    FROM Productos p
    WHERE p.Nombre = v.Nombre
      AND ISNULL(p.IdTamanio, 0) = ISNULL(t.IdTamanio, 0)
);
GO