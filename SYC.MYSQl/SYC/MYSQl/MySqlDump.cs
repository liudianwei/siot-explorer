using System;
using System.Diagnostics;
using System.IO;

namespace SYC.MYSQl;

public static class MySqlDump
{
	private static string RunCmd(string mysqldumPath, string strCmd)
	{
		try
		{
			Process process = new Process();
			process.StartInfo.FileName = "cmd.exe";
			process.StartInfo.WorkingDirectory = mysqldumPath;
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.RedirectStandardInput = true;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.RedirectStandardError = true;
			process.StartInfo.CreateNoWindow = true;
			process.Start();
			process.StandardInput.WriteLine(strCmd);
			process.StandardInput.WriteLine("exit");
			return process.StandardError.ReadToEnd();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static void BackupMySqlDatabase(string argMySqlDumpPath, string argBackupDir, string argFileName, string argDatabase, string argServer, string argUserID, string argPWD, string argPort)
	{
		if (!Directory.Exists(argMySqlDumpPath))
		{
			throw new Exception($"备份还原工具{argMySqlDumpPath}目录不存在！");
		}
		if (string.IsNullOrEmpty(argDatabase))
		{
			return;
		}
		string backupsql = string.Format("mysqldump --host={0} --set-gtid-purged=off --default-character-set=utf8mb4 --lock-tables  --routines --force --port={3} --user={1} --password={2} --databases {4} --quick ", argServer, argUserID, argPWD, argPort, argDatabase);
		if (!Directory.Exists(argBackupDir))
		{
			Directory.CreateDirectory(argBackupDir);
		}
		try
		{
			string filePath = argBackupDir + argFileName + ".sql";
			filePath = $"\"{filePath}\"";
			string cmd = backupsql + " >" + filePath;
			string result = RunCmd(argMySqlDumpPath, cmd);
			if (result.Contains("ERROR"))
			{
				throw new Exception(result);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static void RestoreMySqlDatabase(string argMySqlDumpPath, string argBackupDir, string argFileName, string argServer, string argUserID, string argPWD, string argPort)
	{
		if (!Directory.Exists(argMySqlDumpPath))
		{
			throw new Exception($"备份还原工具{argMySqlDumpPath}目录不存在！");
		}
		try
		{
			string text = string.Format("mysql --host={0} --default-character-set=utf8mb4  --port={3} --user={1} --password={2} ", argServer, argUserID, argPWD, argPort);
			string filePath = argBackupDir + argFileName + ".sql";
			filePath = $"\"{filePath}\"";
			string cmd = text + " < " + filePath;
			string result = RunCmd(argMySqlDumpPath, cmd);
			if (result.Contains("ERROR"))
			{
				throw new Exception(result);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
