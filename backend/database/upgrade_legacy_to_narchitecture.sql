/*
  Eski AkmCRM veritabanını (EF6) nArchitecture.Core düzenine dönüştürür. TEK SEFERLİKTİR ve GERİ ALINAMAZ; önce yedek alın.
  Silinenler: Cars, CarTrackings, Notifications, __MigrationHistory, Districts.CityId, düz metin Users.Password.
  Dönüşümden sonra eski ASP.NET MVC uygulaması bu veritabanıyla çalışmaz.
  Boş veritabanı için bu betik değil "dotnet ef database update" kullanılır.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

IF COL_LENGTH('dbo.Users', 'Password') IS NULL OR OBJECT_ID('dbo.UserRoles') IS NULL
BEGIN
    RAISERROR('Bu veritabanı eski AkmCRM şemasında değil ya da zaten dönüştürülmüş.', 16, 1);
    RETURN;
END;
IF EXISTS (SELECT 1 FROM dbo.Users GROUP BY Email HAVING COUNT(*) > 1) OR EXISTS (SELECT 1 FROM dbo.UserRoles GROUP BY UserId, RoleId HAVING COUNT(*) > 1)
    OR EXISTS (SELECT 1 FROM dbo.CollectionDatas GROUP BY DataType, [Year], [Month] HAVING COUNT(*) > 1) OR EXISTS (SELECT 1 FROM dbo.Announcements WHERE LEN([Image]) > 250)
BEGIN
    RAISERROR('Mükerrer email, kullanıcı rolü veya tahsilat dönemi ya da çok uzun görsel adı var. Önce düzeltin.', 16, 1);
    RETURN;
END;

DECLARE @sql nvarchar(max);
BEGIN TRANSACTION;

-- 1. Kaldırılan modüller: Araçlar ve Notifications
DROP TABLE IF EXISTS dbo.CarTrackings, dbo.Cars, dbo.Notifications;
DROP TABLE IF EXISTS dbo.__MigrationHistory; -- EF6 geçmişi

-- 2. Eski varsayılan değer kısıtları ve kullanılmayan Districts.CityId
SET @sql = N'';
SELECT @sql += N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id)) + N'.' + QUOTENAME(OBJECT_NAME(parent_object_id)) + N' DROP CONSTRAINT ' + QUOTENAME(name) + N';' FROM sys.default_constraints;
EXEC(@sql);
IF COL_LENGTH('dbo.Districts', 'CityId') IS NOT NULL
BEGIN
    SET @sql = N'';
    SELECT @sql += N'ALTER TABLE dbo.Districts DROP CONSTRAINT ' + QUOTENAME(OBJECT_NAME(constraint_object_id)) + N';' FROM sys.foreign_key_columns
    WHERE parent_object_id = OBJECT_ID('dbo.Districts') AND COL_NAME(parent_object_id, parent_column_id) = 'CityId';
    EXEC(@sql);
    EXEC(N'ALTER TABLE dbo.Districts DROP COLUMN CityId;');
END;

-- 3. nArchitecture kolon adları
EXEC sp_rename 'dbo.Announcements.CreateDate', 'CreatedDate', 'COLUMN';
EXEC sp_rename 'dbo.CollectionDatas.CreateDate', 'CreatedDate', 'COLUMN';
EXEC sp_rename 'dbo.EmployeeOfTheMonths.CreateDate', 'CreatedDate', 'COLUMN';
EXEC sp_rename 'dbo.ScanDatas.CreateDate', 'CreatedDate', 'COLUMN';
EXEC sp_rename 'dbo.Users.CreateDate', 'CreatedDate', 'COLUMN';
EXEC sp_rename 'dbo.Announcements.UpdateDate', 'UpdatedDate', 'COLUMN';
EXEC sp_rename 'dbo.ScanDatas.UpdateDate', 'UpdatedDate', 'COLUMN';
EXEC sp_rename 'dbo.UserDetails.UpdateDate', 'UpdatedDate', 'COLUMN';
EXEC sp_rename 'dbo.Users.UpdateDate', 'UpdatedDate', 'COLUMN';
EXEC sp_rename 'dbo.Roles.RoleName', 'Name', 'COLUMN';

-- 4. datetime -> datetime2, varchar -> nvarchar
SET @sql = N'';
SELECT @sql += N'ALTER TABLE dbo.' + QUOTENAME(t.name) + N' ALTER COLUMN ' + QUOTENAME(c.name) + N' '
    + CASE ty.name WHEN 'datetime' THEN N'datetime2' ELSE N'nvarchar(' + CASE c.max_length WHEN -1 THEN N'max' ELSE CAST(c.max_length AS nvarchar(10)) END + N')' END
    + CASE c.is_nullable WHEN 1 THEN N' NULL' ELSE N' NOT NULL' END + N';'
FROM sys.tables t JOIN sys.columns c ON c.object_id = t.object_id JOIN sys.types ty ON ty.user_type_id = c.user_type_id
WHERE ty.name IN ('datetime', 'varchar') AND t.name <> 'RefreshTokens';
EXEC(@sql);
EXEC(N'ALTER TABLE dbo.Announcements ALTER COLUMN Image nvarchar(250) NULL;');
EXEC(N'ALTER TABLE dbo.ScanDatas ALTER COLUMN UpdatedDate datetime2 NULL;');

-- 5. Zaman damgaları (CreatedDate, UpdatedDate, DeletedDate)

EXEC(N'ALTER TABLE dbo.Advances ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Advances SET CreatedDate = RequestDate;');
EXEC(N'ALTER TABLE dbo.Advances ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Advances ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Announcements ADD DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Cities ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Cities SET CreatedDate = SYSDATETIME();');
EXEC(N'ALTER TABLE dbo.Cities ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Cities ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.CollectionDatas ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Costs ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Costs SET CreatedDate = RequestDate;');
EXEC(N'ALTER TABLE dbo.Costs ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Costs ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Demands ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Demands SET CreatedDate = RequestDate;');
EXEC(N'ALTER TABLE dbo.Demands ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Demands ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Districts ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Districts SET CreatedDate = SYSDATETIME();');
EXEC(N'ALTER TABLE dbo.Districts ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Districts ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.EmployeeOfTheMonths ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Logs ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Logs SET CreatedDate = [Date];');
EXEC(N'ALTER TABLE dbo.Logs ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Logs ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Permits ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Permits SET CreatedDate = RequestDate;');
EXEC(N'ALTER TABLE dbo.Permits ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Permits ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Products ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Products SET CreatedDate = SYSDATETIME();');
EXEC(N'ALTER TABLE dbo.Products ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Products ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Roles ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Roles SET CreatedDate = SYSDATETIME();');
EXEC(N'ALTER TABLE dbo.Roles ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Roles ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.ScanDatas ADD DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.TicketMessages ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.TicketMessages SET CreatedDate = MessageDate;');
EXEC(N'ALTER TABLE dbo.TicketMessages ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.TicketMessages ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Tickets ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Tickets SET CreatedDate = TicketDate;');
EXEC(N'ALTER TABLE dbo.Tickets ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Tickets ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Towns ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.Towns SET CreatedDate = SYSDATETIME();');
EXEC(N'ALTER TABLE dbo.Towns ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.Towns ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.UserDetails ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE d SET CreatedDate = u.CreatedDate FROM dbo.UserDetails d JOIN dbo.Users u ON u.Id = d.UserId;');
EXEC(N'ALTER TABLE dbo.UserDetails ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.UserDetails ADD DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.UserRoles ADD CreatedDate datetime2 NULL;');
EXEC(N'UPDATE dbo.UserRoles SET CreatedDate = SYSDATETIME();');
EXEC(N'ALTER TABLE dbo.UserRoles ALTER COLUMN CreatedDate datetime2 NOT NULL;');
EXEC(N'ALTER TABLE dbo.UserRoles ADD UpdatedDate datetime2 NULL, DeletedDate datetime2 NULL;');
EXEC(N'ALTER TABLE dbo.Users ADD DeletedDate datetime2 NULL;');

-- 6. Parolalar: düz metin -> nArchitecture HashingHelper (HMACSHA512, 128 bayt tuz)
IF COL_LENGTH('dbo.Users', 'PasswordHash') IS NULL EXEC(N'ALTER TABLE dbo.Users ADD PasswordHash varbinary(64) NULL, PasswordSalt varbinary(128) NULL;');
EXEC(N'DECLARE @id int, @pw nvarchar(30);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT Id, [Password] FROM dbo.Users WHERE PasswordHash IS NULL;
OPEN c; FETCH NEXT FROM c INTO @id, @pw;
WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @msg varbinary(200) = 0x, @i int = 1, @code int;
    WHILE @i <= DATALENGTH(@pw) / 2 -- UTF-8
    BEGIN
        SET @code = UNICODE(SUBSTRING(@pw COLLATE Latin1_General_BIN2, @i, 1));
        SET @msg += CASE
            WHEN @code < 128 THEN CAST(@code AS varbinary(1))
            WHEN @code < 2048 THEN CAST(192 | (@code / 64) AS varbinary(1)) + CAST(128 | (@code & 63) AS varbinary(1))
            ELSE CAST(224 | (@code / 4096) AS varbinary(1)) + CAST(128 | ((@code / 64) & 63) AS varbinary(1)) + CAST(128 | (@code & 63) AS varbinary(1)) END;
        SET @i += 1;
    END;
    DECLARE @salt varbinary(128) = CRYPT_GEN_RANDOM(128), @ipad varbinary(128) = 0x, @opad varbinary(128) = 0x;
    SET @i = 1;
    WHILE @i <= 128
    BEGIN
        SET @ipad += CAST(CAST(SUBSTRING(@salt, @i, 1) AS int) ^ 54 AS varbinary(1));
        SET @opad += CAST(CAST(SUBSTRING(@salt, @i, 1) AS int) ^ 92 AS varbinary(1));
        SET @i += 1;
    END;
    UPDATE dbo.Users SET PasswordSalt = @salt, PasswordHash = HASHBYTES(''SHA2_512'', @opad + HASHBYTES(''SHA2_512'', @ipad + @msg)) WHERE Id = @id;
    FETCH NEXT FROM c INTO @id, @pw;
END;
CLOSE c; DEALLOCATE c;');
EXEC(N'ALTER TABLE dbo.Users ALTER COLUMN PasswordHash varbinary(64) NOT NULL;');
EXEC(N'ALTER TABLE dbo.Users ALTER COLUMN PasswordSalt varbinary(128) NOT NULL;');
EXEC(N'ALTER TABLE dbo.Users DROP COLUMN [Password];');
EXEC(N'ALTER TABLE dbo.Users ADD AuthenticatorType int NOT NULL CONSTRAINT DF_tmp_auth DEFAULT 0; ALTER TABLE dbo.Users DROP CONSTRAINT DF_tmp_auth;');

-- 7. Kısıt adları EF Core düzenine çevrilir
SET @sql = N'';
SELECT @sql += N'EXEC sp_rename ''dbo.' + QUOTENAME(name) + N''', ''' + REPLACE(name, 'dbo.', '') + N''', ''OBJECT'';' FROM sys.objects WHERE type IN ('PK', 'F') AND name LIKE '%dbo.%';
SELECT @sql += N'EXEC sp_rename ''dbo.' + QUOTENAME(o.name) + N''', ''PK_' + t.name + N''', ''OBJECT'';' FROM sys.objects o JOIN sys.tables t ON t.object_id = o.parent_object_id WHERE o.type = 'PK' AND o.name NOT LIKE '%dbo.%' AND o.name <> 'PK_' + t.name;
SELECT @sql += N'EXEC sp_rename ''dbo.' + QUOTENAME(f.name) + N''', ''FK_' + OBJECT_NAME(f.parent_object_id) + N'_' + OBJECT_NAME(f.referenced_object_id) + N'_' + COL_NAME(k.parent_object_id, k.parent_column_id) + N''', ''OBJECT'';'
FROM sys.foreign_keys f JOIN sys.foreign_key_columns k ON k.constraint_object_id = f.object_id WHERE f.name IN ('FK_Districts_Towns', 'FK_Towns_Cities');
EXEC(@sql);

--    Mesajlar destek talebiyle birlikte kalıcı silinmez (soft delete)
EXEC(N'ALTER TABLE dbo.TicketMessages DROP CONSTRAINT FK_TicketMessages_Tickets_TicketId;');
EXEC(N'ALTER TABLE dbo.TicketMessages ADD CONSTRAINT FK_TicketMessages_Tickets_TicketId FOREIGN KEY (TicketId) REFERENCES dbo.Tickets (Id);');

-- 8. Yetki tabloları (Role = şablon, UserOperationClaims = kullanıcıya özel fark)
DROP TABLE IF EXISTS dbo.RefreshTokens;
EXEC(N'CREATE TABLE [OperationClaims] (
    [Id] int NOT NULL IDENTITY,
    [CreatedDate] datetime2 NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [DeletedDate] datetime2 NULL,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_OperationClaims] PRIMARY KEY ([Id])
);');
EXEC(N'CREATE TABLE [RoleOperationClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] int NOT NULL,
    [OperationClaimId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [DeletedDate] datetime2 NULL,
    CONSTRAINT [PK_RoleOperationClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RoleOperationClaims_OperationClaims_OperationClaimId] FOREIGN KEY ([OperationClaimId]) REFERENCES [OperationClaims] ([Id]),
    CONSTRAINT [FK_RoleOperationClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id])
);');
EXEC(N'CREATE TABLE [UserOperationClaims] (
    [Id] int NOT NULL IDENTITY,
    [IsGranted] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [DeletedDate] datetime2 NULL,
    [UserId] int NOT NULL,
    [OperationClaimId] int NOT NULL,
    CONSTRAINT [PK_UserOperationClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserOperationClaims_OperationClaims_OperationClaimId] FOREIGN KEY ([OperationClaimId]) REFERENCES [OperationClaims] ([Id]),
    CONSTRAINT [FK_UserOperationClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id])
);');
EXEC(N'CREATE TABLE [RefreshTokens] (
    [Id] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [DeletedDate] datetime2 NULL,
    [UserId] int NOT NULL,
    [Token] nvarchar(64) NOT NULL,
    [ExpirationDate] datetime2 NOT NULL,
    [CreatedByIp] nvarchar(64) NOT NULL,
    [RevokedDate] datetime2 NULL,
    [RevokedByIp] nvarchar(64) NULL,
    [ReplacedByToken] nvarchar(64) NULL,
    [ReasonRevoked] nvarchar(100) NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id])
);');
EXEC(N'SET IDENTITY_INSERT OperationClaims ON; INSERT INTO [OperationClaims] ([Id], [CreatedDate], [DeletedDate], [Name], [UpdatedDate])
VALUES (1, ''2026-11-30T00:00:00.0000000'', NULL, N''DashboardTotals.Read'', NULL),
(2, ''2026-11-30T00:00:00.0000000'', NULL, N''Tickets.Read'', NULL),
(3, ''2026-11-30T00:00:00.0000000'', NULL, N''Tickets.Create'', NULL),
(4, ''2026-11-30T00:00:00.0000000'', NULL, N''Tickets.Update'', NULL),
(5, ''2026-11-30T00:00:00.0000000'', NULL, N''Tickets.Delete'', NULL),
(6, ''2026-11-30T00:00:00.0000000'', NULL, N''AllTickets.Read'', NULL),
(7, ''2026-11-30T00:00:00.0000000'', NULL, N''AllTickets.Update'', NULL),
(8, ''2026-11-30T00:00:00.0000000'', NULL, N''AllTickets.Delete'', NULL),
(9, ''2026-11-30T00:00:00.0000000'', NULL, N''MyPermits.Read'', NULL),
(10, ''2026-11-30T00:00:00.0000000'', NULL, N''MyPermits.Create'', NULL),
(11, ''2026-11-30T00:00:00.0000000'', NULL, N''MyPermits.Delete'', NULL),
(12, ''2026-11-30T00:00:00.0000000'', NULL, N''MyCosts.Read'', NULL),
(13, ''2026-11-30T00:00:00.0000000'', NULL, N''MyCosts.Create'', NULL),
(14, ''2026-11-30T00:00:00.0000000'', NULL, N''MyCosts.Delete'', NULL),
(15, ''2026-11-30T00:00:00.0000000'', NULL, N''MyAdvances.Read'', NULL),
(16, ''2026-11-30T00:00:00.0000000'', NULL, N''MyAdvances.Create'', NULL),
(17, ''2026-11-30T00:00:00.0000000'', NULL, N''MyAdvances.Delete'', NULL),
(18, ''2026-11-30T00:00:00.0000000'', NULL, N''MyDemands.Read'', NULL),
(19, ''2026-11-30T00:00:00.0000000'', NULL, N''MyDemands.Create'', NULL),
(20, ''2026-11-30T00:00:00.0000000'', NULL, N''MyDemands.Delete'', NULL),
(21, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelPermits.Read'', NULL),
(22, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelPermits.Update'', NULL),
(23, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelPermits.Delete'', NULL),
(24, ''2026-11-30T00:00:00.0000000'', NULL, N''PermitTable.Read'', NULL),
(25, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelCosts.Read'', NULL),
(26, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelCosts.Update'', NULL),
(27, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelCosts.Delete'', NULL),
(28, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelAdvances.Read'', NULL),
(29, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelAdvances.Update'', NULL),
(30, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelAdvances.Delete'', NULL),
(31, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelDemands.Read'', NULL),
(32, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelDemands.Update'', NULL),
(33, ''2026-11-30T00:00:00.0000000'', NULL, N''PersonnelDemands.Delete'', NULL),
(34, ''2026-11-30T00:00:00.0000000'', NULL, N''ScanDatas.Read'', NULL),
(35, ''2026-11-30T00:00:00.0000000'', NULL, N''ScanDatas.Create'', NULL),
(36, ''2026-11-30T00:00:00.0000000'', NULL, N''ScanDatas.Update'', NULL),
(37, ''2026-11-30T00:00:00.0000000'', NULL, N''ScanDatas.Delete'', NULL),
(38, ''2026-11-30T00:00:00.0000000'', NULL, N''AllScanDatas.Read'', NULL),
(39, ''2026-11-30T00:00:00.0000000'', NULL, N''AllScanDatas.Update'', NULL),
(40, ''2026-11-30T00:00:00.0000000'', NULL, N''AllScanDatas.Delete'', NULL),
(41, ''2026-11-30T00:00:00.0000000'', NULL, N''Users.Read'', NULL),
(42, ''2026-11-30T00:00:00.0000000'', NULL, N''Users.Create'', NULL);
INSERT INTO [OperationClaims] ([Id], [CreatedDate], [DeletedDate], [Name], [UpdatedDate])
VALUES (43, ''2026-11-30T00:00:00.0000000'', NULL, N''Users.Update'', NULL),
(44, ''2026-11-30T00:00:00.0000000'', NULL, N''UserDetails.Read'', NULL),
(45, ''2026-11-30T00:00:00.0000000'', NULL, N''UserDetails.Update'', NULL),
(46, ''2026-11-30T00:00:00.0000000'', NULL, N''Products.Read'', NULL),
(47, ''2026-11-30T00:00:00.0000000'', NULL, N''Products.Create'', NULL),
(48, ''2026-11-30T00:00:00.0000000'', NULL, N''Products.Update'', NULL),
(49, ''2026-11-30T00:00:00.0000000'', NULL, N''Announcements.Read'', NULL),
(50, ''2026-11-30T00:00:00.0000000'', NULL, N''Announcements.Create'', NULL),
(51, ''2026-11-30T00:00:00.0000000'', NULL, N''Announcements.Update'', NULL),
(52, ''2026-11-30T00:00:00.0000000'', NULL, N''Announcements.Delete'', NULL),
(53, ''2026-11-30T00:00:00.0000000'', NULL, N''EmployeesOfTheMonth.Read'', NULL),
(54, ''2026-11-30T00:00:00.0000000'', NULL, N''EmployeesOfTheMonth.Create'', NULL),
(55, ''2026-11-30T00:00:00.0000000'', NULL, N''EmployeesOfTheMonth.Delete'', NULL),
(56, ''2026-11-30T00:00:00.0000000'', NULL, N''CollectionDatas.Read'', NULL),
(57, ''2026-11-30T00:00:00.0000000'', NULL, N''CollectionDatas.Create'', NULL),
(58, ''2026-11-30T00:00:00.0000000'', NULL, N''CollectionDatas.Delete'', NULL),
(59, ''2026-11-30T00:00:00.0000000'', NULL, N''AuditLogs.Read'', NULL); SET IDENTITY_INSERT OperationClaims OFF;');

--    Varsayılan roller ve şablonları
EXEC(N'INSERT dbo.Roles (Name, CreatedDate) SELECT v.Name, SYSDATETIME() FROM (VALUES (N''Admin''), (N''Yönetici''), (N''Tarama Elemani''), (N''Insan Kaynaklari''), (N''Mühendis''), (N''Muhasebe''), (N''Planlama Uzmani'')) v(Name) WHERE NOT EXISTS (SELECT 1 FROM dbo.Roles r WHERE r.Name = v.Name);');
EXEC(N'CREATE TABLE #roleMap (SeedId int, Name nvarchar(30)); INSERT #roleMap VALUES (1, N''Admin''), (2, N''Yönetici''), (3, N''Tarama Elemani''), (4, N''Insan Kaynaklari''), (5, N''Mühendis''), (6, N''Muhasebe''), (7, N''Planlama Uzmani'');
CREATE TABLE #seed (RoleId int, ClaimId int);
INSERT #seed VALUES (2,9),(2,10),(2,11),(2,12),(2,13),(2,14),(2,15),(2,16),(2,17),(2,18),(2,19),(2,20),(2,2),(2,3),(2,4),(2,5),(2,41),(2,42),(2,43),(2,44),(2,45),(2,46),(2,47),(2,48),(2,49),(2,50),(2,51),(2,52),(2,53),(2,54),(2,55),(2,56),(2,57),(2,58),(2,31),(2,32),(2,21),(2,22),(2,24),(2,25),(2,26),(2,28);
INSERT #seed VALUES (2,29),(2,34),(2,35),(2,36),(2,38),(2,39),(2,1),(2,37),(2,40),(3,9),(3,10),(3,11),(3,12),(3,13),(3,14),(3,15),(3,16),(3,17),(3,18),(3,19),(3,20),(3,2),(3,3),(3,4),(3,5),(3,34),(3,35),(3,36),(4,9),(4,10),(4,11),(4,12),(4,13),(4,14),(4,15),(4,16),(4,17),(4,18),(4,19),(4,20),(4,2),(4,3);
INSERT #seed VALUES (4,4),(4,5),(4,41),(4,42),(4,43),(4,44),(4,45),(4,46),(4,47),(4,48),(4,49),(4,50),(4,51),(4,52),(4,53),(4,54),(4,55),(4,56),(4,57),(4,58),(4,31),(4,32),(4,21),(4,22),(4,24),(5,9),(5,10),(5,11),(5,12),(5,13),(5,14),(5,15),(5,16),(5,17),(5,18),(5,19),(5,20),(5,2),(5,3),(5,4),(5,5),(5,34);
INSERT #seed VALUES (5,35),(5,36),(6,9),(6,10),(6,11),(6,12),(6,13),(6,14),(6,15),(6,16),(6,17),(6,18),(6,19),(6,20),(6,2),(6,3),(6,4),(6,5),(6,25),(6,26),(6,28),(6,29),(6,21),(7,9),(7,10),(7,11),(7,12),(7,13),(7,14),(7,15),(7,16),(7,17),(7,18),(7,19),(7,20),(7,2),(7,3),(7,4),(7,5),(7,34),(7,35),(7,36);
INSERT #seed VALUES (7,38),(7,39),(7,21);
INSERT dbo.RoleOperationClaims (RoleId, OperationClaimId, CreatedDate) SELECT r.Id, s.ClaimId, SYSDATETIME() FROM #seed s JOIN #roleMap m ON m.SeedId = s.RoleId JOIN dbo.Roles r ON r.Name = m.Name COLLATE DATABASE_DEFAULT;');

-- 9. İndeksler (yabancı anahtarlar, tekillik, sık filtrelenen tarihler)
EXEC(N'CREATE INDEX [IX_Advances_RequestDate] ON [Advances] ([RequestDate]);');
EXEC(N'CREATE INDEX [IX_Advances_RequestUserId] ON [Advances] ([RequestUserId]);');
EXEC(N'CREATE INDEX [IX_Advances_ResponseUserId] ON [Advances] ([ResponseUserId]);');
EXEC(N'CREATE INDEX [IX_Announcements_CreateUserId] ON [Announcements] ([CreateUserId]);');
EXEC(N'CREATE INDEX [IX_Announcements_UpdateUserId] ON [Announcements] ([UpdateUserId]);');
EXEC(N'CREATE INDEX [IX_CollectionDatas_CreateUserId] ON [CollectionDatas] ([CreateUserId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_CollectionDatas_DataType_Year_Month] ON [CollectionDatas] ([DataType], [Year], [Month]) WHERE [DeletedDate] IS NULL;');
EXEC(N'CREATE INDEX [IX_Costs_RequestDate] ON [Costs] ([RequestDate]);');
EXEC(N'CREATE INDEX [IX_Costs_RequestUserId] ON [Costs] ([RequestUserId]);');
EXEC(N'CREATE INDEX [IX_Costs_ResponseUserId] ON [Costs] ([ResponseUserId]);');
EXEC(N'CREATE INDEX [IX_Demands_ProductId] ON [Demands] ([ProductId]);');
EXEC(N'CREATE INDEX [IX_Demands_RequestDate] ON [Demands] ([RequestDate]);');
EXEC(N'CREATE INDEX [IX_Demands_RequestUserId] ON [Demands] ([RequestUserId]);');
EXEC(N'CREATE INDEX [IX_Demands_ResponseUserId] ON [Demands] ([ResponseUserId]);');
EXEC(N'CREATE INDEX [IX_Districts_TownId] ON [Districts] ([TownId]);');
EXEC(N'CREATE INDEX [IX_EmployeeOfTheMonths_CreateUserId] ON [EmployeeOfTheMonths] ([CreateUserId]);');
EXEC(N'CREATE INDEX [IX_EmployeeOfTheMonths_UserId] ON [EmployeeOfTheMonths] ([UserId]);');
EXEC(N'CREATE INDEX [IX_EmployeeOfTheMonths_Year_Month] ON [EmployeeOfTheMonths] ([Year], [Month]);');
EXEC(N'CREATE INDEX [IX_Logs_Date] ON [Logs] ([Date]);');
EXEC(N'CREATE INDEX [IX_Logs_UserId] ON [Logs] ([UserId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_OperationClaims_Name] ON [OperationClaims] ([Name]);');
EXEC(N'CREATE INDEX [IX_Permits_EndDate] ON [Permits] ([EndDate]);');
EXEC(N'CREATE INDEX [IX_Permits_RequestDate] ON [Permits] ([RequestDate]);');
EXEC(N'CREATE INDEX [IX_Permits_RequestUserId] ON [Permits] ([RequestUserId]);');
EXEC(N'CREATE INDEX [IX_Permits_ResponseUserId] ON [Permits] ([ResponseUserId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_RefreshTokens_Token] ON [RefreshTokens] ([Token]);');
EXEC(N'CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens] ([UserId]);');
EXEC(N'CREATE INDEX [IX_RoleOperationClaims_OperationClaimId] ON [RoleOperationClaims] ([OperationClaimId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_RoleOperationClaims_RoleId_OperationClaimId] ON [RoleOperationClaims] ([RoleId], [OperationClaimId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_Roles_Name] ON [Roles] ([Name]) WHERE [DeletedDate] IS NULL;');
EXEC(N'CREATE INDEX [IX_ScanDatas_CityId] ON [ScanDatas] ([CityId]);');
EXEC(N'CREATE INDEX [IX_ScanDatas_CreatedDate] ON [ScanDatas] ([CreatedDate]);');
EXEC(N'CREATE INDEX [IX_ScanDatas_CreateUserId] ON [ScanDatas] ([CreateUserId]);');
EXEC(N'CREATE INDEX [IX_ScanDatas_DistrictId] ON [ScanDatas] ([DistrictId]);');
EXEC(N'CREATE INDEX [IX_ScanDatas_TownId] ON [ScanDatas] ([TownId]);');
EXEC(N'CREATE INDEX [IX_ScanDatas_UpdateUserId] ON [ScanDatas] ([UpdateUserId]);');
EXEC(N'CREATE INDEX [IX_TicketMessages_TicketId] ON [TicketMessages] ([TicketId]);');
EXEC(N'CREATE INDEX [IX_TicketMessages_UserId] ON [TicketMessages] ([UserId]);');
EXEC(N'CREATE INDEX [IX_Tickets_AppointedUserId] ON [Tickets] ([AppointedUserId]);');
EXEC(N'CREATE INDEX [IX_Tickets_RequestUserId] ON [Tickets] ([RequestUserId]);');
EXEC(N'CREATE INDEX [IX_Tickets_RoleId] ON [Tickets] ([RoleId]);');
EXEC(N'CREATE INDEX [IX_Towns_CityId] ON [Towns] ([CityId]);');
EXEC(N'CREATE INDEX [IX_UserDetails_UpdateUserId] ON [UserDetails] ([UpdateUserId]);');
EXEC(N'CREATE INDEX [IX_UserOperationClaims_OperationClaimId] ON [UserOperationClaims] ([OperationClaimId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_UserOperationClaims_UserId_OperationClaimId] ON [UserOperationClaims] ([UserId], [OperationClaimId]);');
EXEC(N'CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_UserRoles_UserId_RoleId] ON [UserRoles] ([UserId], [RoleId]);');
EXEC(N'CREATE INDEX [IX_Users_CreateUserId] ON [Users] ([CreateUserId]);');
EXEC(N'CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]) WHERE [DeletedDate] IS NULL;');
EXEC(N'CREATE INDEX [IX_Users_UpdateUserId] ON [Users] ([UpdateUserId]);');

-- 10. EF Core migration geçmişi
EXEC(N'CREATE TABLE dbo.__EFMigrationsHistory (MigrationId nvarchar(150) NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY, ProductVersion nvarchar(32) NOT NULL);');
EXEC(N'INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261129230849_Initial'', N''10.0.13'');');

COMMIT;
PRINT 'Dönüşüm tamamlandı.';
