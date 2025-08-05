IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Gastos] (
    [Id] int NOT NULL IDENTITY,
    [Fecha] datetime2 NOT NULL,
    [Descripcion] nvarchar(255) NOT NULL,
    [Monto] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Gastos] PRIMARY KEY ([Id])
);

CREATE TABLE [Productos] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [Precio] decimal(18,2) NOT NULL,
    [Stock] int NOT NULL,
    [Descripcion] nvarchar(255) NOT NULL,
    CONSTRAINT [PK_Productos] PRIMARY KEY ([Id])
);

CREATE TABLE [Ventas] (
    [Id] int NOT NULL IDENTITY,
    [Fecha] datetime2 NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Ventas] PRIMARY KEY ([Id])
);

CREATE TABLE [DetalleVentas] (
    [Id] int NOT NULL IDENTITY,
    [VentaId] int NOT NULL,
    [ProductoId] int NOT NULL,
    [Cantidad] int NOT NULL,
    [PrecioUnitario] decimal(18,2) NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_DetalleVentas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DetalleVentas_Productos_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [Productos] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_DetalleVentas_Ventas_VentaId] FOREIGN KEY ([VentaId]) REFERENCES [Ventas] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_DetalleVentas_ProductoId] ON [DetalleVentas] ([ProductoId]);

CREATE INDEX [IX_DetalleVentas_VentaId] ON [DetalleVentas] ([VentaId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250225031254_init', N'9.0.2');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250425184813_inicial', N'9.0.2');

DROP TABLE [DetalleVentas];

EXEC sp_rename N'[Ventas].[Id]', N'VentaId', 'COLUMN';

ALTER TABLE [Ventas] ADD [Turno] nvarchar(max) NOT NULL DEFAULT N'';

CREATE TABLE [VentaDetalle] (
    [VentaDetalleId] int NOT NULL IDENTITY,
    [VentaId] int NOT NULL,
    [ProductoId] int NOT NULL,
    [Cantidad] int NOT NULL,
    [PrecioUnitario] decimal(18,2) NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_VentaDetalle] PRIMARY KEY ([VentaDetalleId]),
    CONSTRAINT [FK_VentaDetalle_Productos_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [Productos] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_VentaDetalle_Ventas_VentaId] FOREIGN KEY ([VentaId]) REFERENCES [Ventas] ([VentaId]) ON DELETE CASCADE
);

CREATE INDEX [IX_VentaDetalle_ProductoId] ON [VentaDetalle] ([ProductoId]);

CREATE INDEX [IX_VentaDetalle_VentaId] ON [VentaDetalle] ([VentaId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428014025_actualizacion_1', N'9.0.2');

EXEC sp_rename N'[Productos].[Id]', N'ProductoId', 'COLUMN';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250428034116_actualizacion_3', N'9.0.2');

EXEC sp_rename N'[Gastos].[Id]', N'GastoId', 'COLUMN';

ALTER TABLE [Gastos] ADD [TipoGastoId] int NOT NULL DEFAULT 0;

CREATE TABLE [tipoGastos] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_tipoGastos] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_Gastos_TipoGastoId] ON [Gastos] ([TipoGastoId]);

ALTER TABLE [Gastos] ADD CONSTRAINT [FK_Gastos_tipoGastos_TipoGastoId] FOREIGN KEY ([TipoGastoId]) REFERENCES [tipoGastos] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250430011039_actualizacion_4', N'9.0.2');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250805002306_v.01', N'9.0.2');

COMMIT;
GO

