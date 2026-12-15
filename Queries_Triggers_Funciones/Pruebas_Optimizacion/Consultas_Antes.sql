-- ============================================================
-- R4 Optimización - Paso 2: medición ANTES de intervenir
-- 1) Se deshabilitan los índices de Pedido que ya existían, para
--    medir el estado sin índices útiles.
-- 2) Se ejecutan las 3 consultas críticas con IO/TIME activados.
-- Activar "Include Actual Execution Plan" (Ctrl+M) o usar Ctrl+L.
-- Anote en la tabla del documento: logical reads, elapsed ms y
-- Estimated Subtree Cost (nodo SELECT del plan).
-- ============================================================
USE PedidosRestaurantes;
GO
ALTER INDEX IX_Pedido_Sede_Fecha ON ventas.Pedido DISABLE;
ALTER INDEX IX_Pedido_Cliente    ON ventas.Pedido DISABLE;
-- Tambien baja los de la Optimización anterior de R4 si existen
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pedido_ClienteId' AND object_id = OBJECT_ID('ventas.Pedido'))
    ALTER INDEX IX_Pedido_ClienteId ON ventas.Pedido DISABLE;
GO

CHECKPOINT; DBCC DROPCLEANBUFFERS; DBCC FREEPROCCACHE;
GO
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

-- ---------- Q1: total de ventas de una sede en un rango ----------
DECLARE @Sede1 INT = (SELECT MIN(SedeId) FROM core.Sede);
SELECT SUM(Total) AS TotalVentas
FROM ventas.Pedido
WHERE SedeId = @Sede1
  AND EstadoId <> 7
  AND FechaPedido >= DATEADD(MONTH, -3, SYSDATETIME());
GO

-- ---------- Q2: pedidos de un cliente, mas recientes primero ----------
DECLARE @Cli INT = (SELECT MIN(ClienteId) FROM ventas.Cliente WHERE Correo LIKE N'lab_opt_%@lab.cr');
SELECT PedidoId, FechaPedido, SedeId, EstadoId, Total
FROM ventas.Pedido
WHERE ClienteId = @Cli
ORDER BY FechaPedido DESC;
GO

-- ---------- Q3: pedidos activos de una sede (cocina) ----------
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