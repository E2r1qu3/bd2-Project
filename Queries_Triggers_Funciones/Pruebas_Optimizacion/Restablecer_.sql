
USE PedidosRestaurantes;
GO
SET NOCOUNT ON;

-- Dejar los indices originales habilitados
ALTER INDEX IX_Pedido_Sede_Fecha ON ventas.Pedido REBUILD;
ALTER INDEX IX_Pedido_Cliente    ON ventas.Pedido REBUILD;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pedido_ClienteId' AND object_id = OBJECT_ID('ventas.Pedido'))
    ALTER INDEX IX_Pedido_ClienteId ON ventas.Pedido REBUILD;

BEGIN TRY
    BEGIN TRANSACTION;
    DELETE FROM ventas.Pago
     WHERE PedidoId IN (SELECT PedidoId FROM ventas.Pedido WHERE Notas = N'LAB_OPT');
    DELETE FROM ventas.DetallePedido
     WHERE PedidoId IN (SELECT PedidoId FROM ventas.Pedido WHERE Notas = N'LAB_OPT');
    DELETE FROM ventas.Pedido WHERE Notas = N'LAB_OPT';
    DELETE FROM ventas.Cliente WHERE Correo LIKE N'lab_opt_%@lab.cr';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO