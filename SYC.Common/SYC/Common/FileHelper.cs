using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace SYC.Common;

public static class FileHelper
{
	private static List<FileInfo> lst;

	public static void ResetName(string argSourceFullName, string argNewName)
	{
		if (File.Exists(argSourceFullName))
		{
			try
			{
				string directoryName = Path.GetDirectoryName(argSourceFullName);
				string ext = Path.GetExtension(argSourceFullName);
				string savePath = directoryName + "\\" + argNewName + ext;
				GetFileInfo(argSourceFullName)?.MoveTo(savePath);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}

	public static string OpenFileDialog(string argFilter)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "选择文件";
		openFileDialog.Filter = argFilter;
		openFileDialog.FileName = string.Empty;
		openFileDialog.FilterIndex = 1;
		openFileDialog.RestoreDirectory = true;
		openFileDialog.Multiselect = false;
		if (openFileDialog.ShowDialog() != true)
		{
			return null;
		}
		return openFileDialog.FileName;
	}

	public static string[] OpenMultiFileDialog(string argFilter)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "选择文件";
		openFileDialog.Filter = argFilter;
		openFileDialog.FileName = string.Empty;
		openFileDialog.FilterIndex = 1;
		openFileDialog.RestoreDirectory = true;
		openFileDialog.Multiselect = true;
		if (openFileDialog.ShowDialog() != true)
		{
			return null;
		}
		return openFileDialog.FileNames;
	}

	public static string SaveFileDialog(string argFilter)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Title = "保存文件";
		saveFileDialog.Filter = argFilter;
		saveFileDialog.RestoreDirectory = true;
		if (saveFileDialog.ShowDialog() != true)
		{
			return null;
		}
		return saveFileDialog.FileName;
	}

	public static List<FileInfo> GetAllFile(string path, string extName)
	{
		lst = new List<FileInfo>();
		GetDir(path, extName);
		return lst;
	}

	private static void GetDir(string path, string extName)
	{
		try
		{
			string[] dir = Directory.GetDirectories(path);
			FileInfo[] file = new DirectoryInfo(path).GetFiles();
			if (file.Length == 0 && dir.Length == 0)
			{
				return;
			}
			FileInfo[] array = file;
			foreach (FileInfo f in array)
			{
				if (extName == ".*" || extName.ToLower().IndexOf(f.Extension.ToLower()) >= 0)
				{
					lst.Add(f);
				}
			}
			string[] array2 = dir;
			for (int i = 0; i < array2.Length; i++)
			{
				GetDir(array2[i], extName);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static List<FileInfo> GetFile(string path, string extName)
	{
		try
		{
			List<FileInfo> lst = new List<FileInfo>();
			string[] dir = Directory.GetDirectories(path);
			FileInfo[] file = new DirectoryInfo(path).GetFiles();
			if (file.Length != 0 || dir.Length != 0)
			{
				FileInfo[] array = file;
				foreach (FileInfo f in array)
				{
					if (extName == ".*" || extName.ToLower().IndexOf(f.Extension.ToLower()) >= 0)
					{
						lst.Add(f);
					}
				}
			}
			return lst.OrderBy((FileInfo l) => l.CreationTime).ToList();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static FileInfo GetFileInfo(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return new FileInfo(path);
			}
			return null;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static DateTime GetFileUpdateTime(string argPath)
	{
		DateTime result = DateTime.Now;
		if (File.Exists(argPath))
		{
			result = new FileInfo(argPath).LastWriteTime;
		}
		return result;
	}

	public static void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs)
	{
		DirectoryInfo dir = new DirectoryInfo(sourceDirName);
		if (!dir.Exists)
		{
			throw new DirectoryNotFoundException("未找到源目录或不存在该目录: " + sourceDirName);
		}
		if (!Directory.Exists(destDirName))
		{
			Directory.CreateDirectory(destDirName);
		}
		FileInfo[] files = dir.GetFiles();
		foreach (FileInfo file in files)
		{
			string temppath = Path.Combine(destDirName, file.Name);
			file.CopyTo(temppath, overwrite: true);
		}
		DirectoryInfo[] dirs = dir.GetDirectories();
		if (copySubDirs)
		{
			DirectoryInfo[] array = dirs;
			foreach (DirectoryInfo subdir in array)
			{
				string temppath2 = Path.Combine(destDirName, subdir.Name);
				DirectoryCopy(subdir.FullName, temppath2, copySubDirs);
			}
		}
	}
}
