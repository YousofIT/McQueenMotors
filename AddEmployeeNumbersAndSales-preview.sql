BEGIN TRANSACTION;
GO

ALTER TABLE [Sales] DROP CONSTRAINT [FK_Sales_Cars_CarId];
GO

CREATE SEQUENCE [dbo].[EmployeeNumberSequence] AS int START WITH 1001 INCREMENT BY 1 NO MINVALUE NO MAXVALUE NO CYCLE;
GO

ALTER TABLE [Sales] ADD [EmployeeId] nvarchar(450) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [EmployeeNumber] int NULL;
GO

ALTER TABLE [AspNetUsers] ADD [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit);
GO

UPDATE u
SET u.EmployeeNumber =
    NEXT VALUE FOR dbo.EmployeeNumberSequence
FROM dbo.AspNetUsers AS u
INNER JOIN dbo.AspNetUserRoles AS ur
    ON ur.UserId = u.Id
INNER JOIN dbo.AspNetRoles AS r
    ON r.Id = ur.RoleId
WHERE r.NormalizedName = N'EMPLOYEE'
  AND u.EmployeeNumber IS NULL;
GO

CREATE INDEX [IX_Sales_EmployeeId] ON [Sales] ([EmployeeId]);
GO

CREATE UNIQUE INDEX [IX_AspNetUsers_EmployeeNumber] ON [AspNetUsers] ([EmployeeNumber]) WHERE [EmployeeNumber] IS NOT NULL;
GO

ALTER TABLE [Sales] ADD CONSTRAINT [FK_Sales_AspNetUsers_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
GO

ALTER TABLE [Sales] ADD CONSTRAINT [FK_Sales_Cars_CarId] FOREIGN KEY ([CarId]) REFERENCES [Cars] ([Id]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261114132442_AddEmployeeNumbersAndSales', N'8.0.31');
GO

COMMIT;
GO

