IF DB_ID(N'task_flow_db') IS NULL
BEGIN
    CREATE DATABASE task_flow_db;
END
GO

USE task_flow_db;
GO

IF SUSER_SID(N'taskflowuser') IS NULL
BEGIN
    CREATE LOGIN taskflowuser WITH PASSWORD = 'REPLACE_WITH_A_STRONG_PASSWORD';
END
GO

IF DATABASE_PRINCIPAL_ID(N'taskflowuser') IS NULL
BEGIN
    CREATE USER taskflowuser FOR LOGIN taskflowuser;
END
GO

IF SCHEMA_ID(N'task_flow') IS NULL
BEGIN
    EXEC(N'CREATE SCHEMA task_flow');
END
GO

ALTER AUTHORIZATION ON SCHEMA::task_flow TO taskflowuser;
GO
