BACKUP DATABASE [BQData] 
	TO  DISK = N'T:\e-matematica\banco-questoes.windows\_databases\!Backup\BQData_Last.bak' 
	WITH NOFORMAT, 
		INIT,  
		NAME = N'BQData-Backup', 
		SKIP, 
		NOREWIND, 
		NOUNLOAD,  
		STATS = 10, 
		CHECKSUM
GO

declare @backupSetId as int
SELECT 
	@backupSetId = position 
FROM 
	msdb..backupset 
WHERE 
	database_name=N'BQData' 
	and backup_set_id= ( SELECT max(backup_set_id) FROM msdb..backupset WHERE database_name=N'BQData' )

IF @backupSetId IS NULL BEGIN 
	raiserror(N'Verify failed. Backup information for database ''BQData'' not found.', 16, 1) 
END

RESTORE VERIFYONLY 
	FROM  DISK = N'T:\e-matematica\banco-questoes.windows\_databases\!Backup\BQData_Last.bak' 
	WITH  FILE = @backupSetId,  NOUNLOAD,  NOREWIND
GO


BACKUP DATABASE [BQAdmin] 
	TO  DISK = N'T:\e-matematica\banco-questoes.windows\_databases\!Backup\BQAdmin_Last.bak' 
	WITH NOFORMAT, 
		INIT,  
		NAME = N'BQAdmin-Backup', 
		SKIP, 
		NOREWIND, 
		NOUNLOAD,  
		STATS = 10, 
		CHECKSUM
GO

declare @backupSetId as int
SELECT 
	@backupSetId = position 
FROM 
	msdb..backupset 
WHERE 
	database_name=N'BQAdmin' 
	and backup_set_id= ( SELECT max(backup_set_id) FROM msdb..backupset WHERE database_name=N'BQAdmin' )

IF @backupSetId IS NULL BEGIN 
	raiserror(N'Verify failed. Backup information for database ''BQAdmin'' not found.', 16, 1) 
END

RESTORE VERIFYONLY 
	FROM  DISK = N'T:\e-matematica\banco-questoes.windows\_databases\!Backup\BQAdmin_Last.bak' 
	WITH  FILE = @backupSetId,  NOUNLOAD,  NOREWIND
GO
