DECLARE @databaseName NVARCHAR(100) = 'Visas';
--DECLARE @backupDir NVARCHAR(255) = 'D:\DeGit\SGOP-CM\bk\';--ksa
DECLARE @backupDir NVARCHAR(255) = 'D:\GitHub-Repo\SGOP-CM\bk\';--traba
DECLARE @backupFile NVARCHAR(255) = @backupDir + @databaseName + '_Backup_' + CONVERT(NVARCHAR(8), GETDATE(), 112) + '.bak';
DECLARE @sql NVARCHAR(MAX);

SET @sql = '
BACKUP DATABASE [' + @databaseName + '] 
TO DISK = N''' + @backupFile + ''' 
WITH COMPRESSION,
     NAME = ''Full Backup of ' + @databaseName + ''',
     INIT;';

EXEC(@sql);

PRINT '✅ Backup completado exitosamente: ' + @backupFile;

-- (Opcional) Registro en tabla
-- INSERT INTO dbo.BackupLogs(DatabaseName, BackupPath, BackupDate)
-- VALUES(@databaseName, @backupFile, GETDATE());
