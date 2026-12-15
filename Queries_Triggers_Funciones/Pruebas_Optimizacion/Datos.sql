-- ============================================================
-- R4 Optimización - Paso 1: datos de volumen para el laboratorio
-- Crea ~5,000 clientes y ~100,000 pedidos marcados para poder borrarlos.
-- Marcas: Cliente.Correo LIKE 'lab_opt_%@lab.cr' y Pedido.Notas = 'LAB_OPT'
-- Usar SOLO en la base de pruebas. Tarda unos segundos.
-- ============================================================
USE PedidosRestaurantes;
GO
SET NOCOUNT ON;

IF EXISTS (SELECT 1 FROM ventas.Pedido WHERE Notas = N'LAB_OPT')
BEGIN
    PRINT 'Los datos del laboratorio ya existen. Ejecute R4_Lab_04_Limpiar.sql primero si quiere regenerarlos.';
    RETURN;
END;

DECLARE @Producto INT = (SELECT MIN(ProductoId) FROM menu.Producto);
IF @Producto IS NULL
BEGIN
    RAISERROR('No hay productos. Ejecute primero Datos_Prueba.sql', 16, 1);
    RETURN;
END;

-- Numeros 1..N
;WITH N AS (
    SELECT TOP (5000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT INTO ventas.Cliente (Nombre, Apellidos, Correo)
SELECT N'Lab', N'Opt' + CAST(n AS NVARCHAR(10)), N'lab_opt_' + CAST(n AS NVARCHAR(10)) + N'@lab.cr'
FROM N;

-- Sedes existentes y clientes del laboratorio
SELECT ROW_NUMBER() OVER (ORDER BY SedeId) AS rn, SedeId INTO #Sedes FROM core.Sede;
SELECT ROW_NUMBER() OVER (ORDER BY ClienteId) AS rn, ClienteId INTO #Clientes
FROM ventas.Cliente WHERE Correo LIKE N'lab_opt_%@lab.cr';

DECLARE @nSedes INT = (SELECT COUNT(*) FROM #Sedes);
DECLARE @nCli   INT = (SELECT COUNT(*) FROM #Clientes);

-- 100,000 pedidos: modalidad 1 o 2 (no exigen direccion)
-- ~95% en estado final (6 o 7), ~5% activos (1 a 5). Fechas en los ultimos 3 anios.
;WITH N AS (
    SELECT TOP (100000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT INTO ventas.Pedido (ClienteId, SedeId, ModalidadId, EstadoId, FechaPedido, Subtotal, Impuesto, CostoEnvio, Notas)
SELECT c.ClienteId,
       s.SedeId,
       CAST(1 + (n % 2) AS TINYINT),
       CAST(CASE WHEN n % 20 = 0 THEN 1 + (n % 5)      -- 5% activos
                 WHEN n % 10 = 1 THEN 7                  -- cancelados
                 ELSE 6 END AS TINYINT),                 -- entregados
       DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (3 * 365 * 24 * 60)), SYSDATETIME()),
       CAST(5000 + (n % 40) * 500 AS DECIMAL(12,2)),
       CAST((5000 + (n % 40) * 500) * 0.13 AS DECIMAL(12,2)),
       0,
       N'LAB_OPT'
FROM N
JOIN #Sedes    s ON s.rn = (n % @nSedes) + 1
JOIN #Clientes c ON c.rn = (n % @nCli) + 1;

-- 2 lineas por pedido
INSERT INTO ventas.DetallePedido (PedidoId, Linea, ProductoId, Cantidad, PrecioUnitario)
SELECT p.PedidoId, l.Linea, @Producto, 1, 2500
FROM ventas.Pedido p
CROSS JOIN (VALUES (1),(2)) AS l(Linea)
WHERE p.Notas = N'LAB_OPT';

-- Un pago por cada pedido ya cerrado
INSERT INTO ventas.Pago (PedidoId, MetodoPagoId, Monto, Estado)
SELECT PedidoId, 1, Total, N'Aprobado'
FROM ventas.Pedido
WHERE Notas = N'LAB_OPT' AND EstadoId IN (6, 7) AND Total > 0;

DROP TABLE #Sedes, #Clientes;

UPDATE STATISTICS ventas.Pedido;
UPDATE STATISTICS ventas.Cliente;
UPDATE STATISTICS ventas.DetallePedido;
UPDATE STATISTICS ventas.Pago;

SELECT (SELECT COUNT(*) FROM ventas.Pedido)        AS Pedidos,
       (SELECT COUNT(*) FROM ventas.Cliente)       AS Clientes,
       (SELECT COUNT(*) FROM ventas.DetallePedido) AS Detalles,
       (SELECT COUNT(*) FROM ventas.Pago)          AS Pagos;
GO