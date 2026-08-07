USE [master]
RESTORE DATABASE [BANCO_QUESTOES] 
	FROM  DISK = N'P:\banco.questoes\bqcf.windows\_databases\BANCO_QUESTOES_2020-07-10.bak' WITH  FILE = 1,  
	MOVE N'BANCO_QUESTOES' TO N'P:\banco.questoes\bqcf.windows\_databases\Data\BANCO_QUESTOES.mdf',  
	MOVE N'BANCO_QUESTOES_log' TO N'P:\banco.questoes\bqcf.windows\_databases\Data\BANCO_QUESTOES_log.ldf',  
	NOUNLOAD,  
	STATS = 5

GO


