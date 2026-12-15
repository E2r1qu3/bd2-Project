-- ============================================================
-- R4 Optimización - Paso 3: intervenciones y medición DESPUÉS
-- I1 compuesto con INCLUDE (cubre Q1)
-- I2 compuesto con INCLUDE (cubre Q2)
-- I3 filtrado, solo pedidos activos (cubre Q3)
-- Idempotente: se puede ejecutar varias veces.
-- ============================================================
USE PedidosRestaurantes;
GO

-- I1: Q1  (SedeId, FechaPedido) + EstadoId y Total para no ir a la tabla
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pedido_Sede_Fecha_Cubre' AND object_id = OBJECT_ID('ventas.Pedido'))
    DROP INDEX IX_Pedido_Sede_Fecha_Cubre ON ventas.Pedido;
CREATE NONCLUSTERED INDEX IX_Pedido_Sede_Fecha_Cubre
    ON ventas.Pedido (SedeId, FechaPedido)
    INCLUDE (EstadoId, Total);

-- I2: Q2  (ClienteId, FechaPedido) ya viene ordenado por fecha
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pedido_Cliente_Cubre' AND object_id = OBJECT_ID('ventas.Pedido'))
    DROP INDEX IX_Pedido_Cliente_Cubre ON ventas.Pedido;
CREATE NONCLUSTERED INDEX IX_Pedido_Cliente_Cubre
    ON ventas.Pedido (ClienteId, FechaPedido DESC)
    INCLUDE (SedeId, EstadoId, Total);

-- I3: Q3  solo indexa los pedidos activos (~5% de la tabla)
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pedido_Activos' AND object_id = OBJECT_ID('ventas.Pedido'))
    DROP INDEX IX_Pedido_Activos ON ventas.Pedido;
CREATE NONCLUSTERED INDEX IX_Pedido_Activos
    ON ventas.Pedido (SedeId, FechaPedido)
    INCLUDE (ClienteId, EstadoId)
    WHERE EstadoId < 6;
GO

UPDATE STATISTICS ventas.Pedido;
GO
CHECKPOINT; DBCC DROPCLEANBUFFERS; DBCC FREEPROCCACHE;
GO
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

-- ---------- Q1 ----------
DECLARE @Sede1 INT = (SELECT MIN(SedeId) FROM core.Sede);
SELECT SUM(Total) AS TotalVentas
FROM ventas.Pedido
WHERE SedeId = @Sede1
  AND EstadoId <> 7
  AND FechaPedido >= DATEADD(MONTH, -3, SYSDATETIME());
GO

-- ---------- Q2 ----------
DECLARE @Cli INT = (SELECT MIN(ClienteId) FROM ventas.Cliente WHERE Correo LIKE N'lab_opt_%@lab.cr');
SELECT PedidoId, FechaPedido, SedeId, EstadoId, Total
FROM ventas.Pedido
WHERE ClienteId = @Cli
ORDER BY FechaPedido DESC;
GO

-- ---------- Q3 ----------
DECLARE @Sede3 INT = (SELECT MIN(SedeId) FROM core.Sede);
SELECT PedidoId, ClienteId, EstadoId, FechaPedido
FROM ventas.Pedido
WHERE SedeId = @Sede3
  AND EstadoId < 6
ORDER BY FechaPedido;
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-- Al terminar, dejar los índices originales funcionando de nuevo:
-- ALTER INDEX IX_Pedido_Sede_Fecha ON ventas.Pedido REBUILD;
-- ALTER INDEX IX_Pedido_Cliente    ON ventas.Pedido REBUILD;