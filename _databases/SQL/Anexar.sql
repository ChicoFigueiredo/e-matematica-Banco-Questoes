USE [master]
GO
CREATE DATABASE BQAdmin ON 
    ( FILENAME = N'T:\Dados\Banco_Questoes\BQAdmin.mdf' )
   ,( FILENAME = N'T:\Dados\Banco_Questoes\BQAdmin_log.ldf' )
-- ( FILENAME = N'T:\e-matematica\banco-questoes.windows\Questoes\Data\BQAdmin.mdf' )
--,( FILENAME = N'P:\e-matematica\banco-questoes.windows\Questoes\Data\BQAdmin_log.ldf' )
 FOR ATTACH
GO
CREATE DATABASE BQData ON 
   ( FILENAME = N'T:\Dados\Banco_Questoes\BQData.mdf' )
   ,( FILENAME = N'T:\Dados\Banco_Questoes\BQData_log.ldf' )
-- ( FILENAME = N'P:\e-matematica\banco-questoes.windows\Questoes\Data\BQData.mdf' )
--,( FILENAME = N'P:\e-matematica\banco-questoes.windows\Questoes\Data\BQData_log.ldf' )
 FOR ATTACH
GO
