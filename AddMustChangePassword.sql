BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [MustChangePassword] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261115120122_AddMustChangePassword', N'8.0.31');
GO

COMMIT;
GO

