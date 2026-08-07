USE [master]
GO
EXEC master.dbo.sp_detach_db @dbname = N'BQAdmin'
GO
EXEC master.dbo.sp_detach_db @dbname = N'BQData'
GO
