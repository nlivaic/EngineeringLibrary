USE master
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'EngineeringLibraryDb')
BEGIN
  CREATE DATABASE EngineeringLibraryDb;
END;
GO

USE EngineeringLibraryDb;
GO

IF NOT EXISTS (SELECT 1
                 FROM sys.server_principals
                WHERE [name] = N'EngineeringLibraryDb_Login' 
                  AND [type] IN ('C','E', 'G', 'K', 'S', 'U'))
BEGIN
    CREATE LOGIN EngineeringLibraryDb_Login
        WITH PASSWORD = '<DB_PASSWORD>';
END;
GO  

IF NOT EXISTS (select * from sys.database_principals where name = 'EngineeringLibraryDb_User')
BEGIN
    CREATE USER EngineeringLibraryDb_User FOR LOGIN EngineeringLibraryDb_Login;
END;
GO  


EXEC sp_addrolemember N'db_datareader', N'EngineeringLibraryDb_User';
GO

EXEC sp_addrolemember N'db_datawriter', N'EngineeringLibraryDb_User';
GO

EXEC sp_addrolemember N'db_ddladmin', N'EngineeringLibraryDb_User';
GO
