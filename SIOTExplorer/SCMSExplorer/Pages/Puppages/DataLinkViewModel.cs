using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SYC.CustomMessageBox;
using SYC.DBConnectionHelper;
using SYC.DataSetHelper;
using SYC.LogToFile;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class DataLinkViewModel : AutoScreen
{
	public ZipHelper zip = new ZipHelper();

	private string passwordOld = string.Empty;

	private bool passwordChanged;

	private static string DataPath = string.Empty;

	private bool IsAdd;

	private List<DataSourceItem> DataSourceList = new List<DataSourceItem>();

	private DataSourceItem CurrentDataSource = new DataSourceItem();

	private string password;

	public string DataSourceName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataSourceName");
			}
		}
	}

	public List<DataBaseType> DataBaseTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataBaseTypeList");
			}
		}
	}

	public DataBaseType DataBaseTypeSelected
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataBaseTypeSelected");
			}
		}
	}

	public string FilePath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FilePath");
			}
		}
	}

	public Visibility PathVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("PathVisibility");
			}
		}
	}

	public Visibility AccountVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AccountVisibility");
			}
		}
	}

	public string Server
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Server");
			}
		}
	}

	public string DataBase
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataBase");
			}
		}
	}

	public string UserName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("UserName");
			}
		}
	}

	public string Password
	{
		get
		{
			return password;
		}
		set
		{
			if (!string.Equals(password, value, StringComparison.Ordinal))
			{
				if (password != null)
				{
					passwordChanged = true;
				}
				password = value;
				OnPropertyChanged("Password");
			}
		}
	}

	public string BtnContent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("BtnContent");
			}
		}
	}

	public DataLinkViewModel(ZipHelper argZip, List<DataSourceItem> argList, DataSourceItem argDataSource, bool argIsAdd)
	{
		DataBaseTypeList = new List<DataBaseType>();
		DataPath = ShellViewModel.ProjectPath + "\\datasource\\data.ds";
		zip = argZip;
		DataSourceList = argList;
		CurrentDataSource = argDataSource;
		IsAdd = argIsAdd;
		LoadDataBaseType();
		LoadCurrentData();
	}

	private void LoadDataBaseType()
	{
		DataBaseTypeList.Add(new DataBaseType
		{
			Type = DatabaseType.MySQL,
			Name = "MySQL"
		});
		DataBaseTypeList.Add(new DataBaseType
		{
			Type = DatabaseType.MSSQL,
			Name = "SQL Server"
		});
		DataBaseTypeList.Add(new DataBaseType
		{
			Type = DatabaseType.SQLite,
			Name = "SQLite"
		});
		DataBaseTypeSelected = DataBaseTypeList[0];
	}

	private void LoadCurrentData()
	{
		if (IsAdd)
		{
			BtnContent = "确定";
			return;
		}
		BtnContent = "保存";
		DataSourceName = CurrentDataSource.Name;
		DataBaseTypeSelected = DataBaseTypeList.FirstOrDefault((DataBaseType d) => d.Type == CurrentDataSource.Type);
		Server = CurrentDataSource.Server;
		DataBase = CurrentDataSource.DataBase;
		UserName = CurrentDataSource.UserName;
		passwordOld = CurrentDataSource.Password;
		Password = "********";
		FilePath = CurrentDataSource.FilePath;
	}

	public void DataBaseType_SelectionChanged()
	{
		if (DataBaseTypeSelected != null)
		{
			switch (DataBaseTypeSelected.Type)
			{
			case DatabaseType.MySQL:
			case DatabaseType.MSSQL:
				PathVisibility = Visibility.Collapsed;
				AccountVisibility = Visibility.Visible;
				break;
			case DatabaseType.SQLite:
				PathVisibility = Visibility.Visible;
				AccountVisibility = Visibility.Collapsed;
				break;
			}
		}
	}

	public void SelectPath()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "db文件|*.db";
		if (openFileDialog.ShowDialog() == true)
		{
			FilePath = openFileDialog.FileName;
		}
	}

	public void TestLink()
	{
		if (CheckData())
		{
			string passWord;
			if (IsAdd)
			{
				passWord = Password;
			}
			else
			{
				passWord = (passwordChanged ? Password : passwordOld);
			}
			if (SYCProgressBar.Show(() =>
			{
				if (DataBaseTypeSelected.Type == DatabaseType.MySQL)
				{
					return new MySqlHelper(Server, DataBase, UserName, passWord).IsConnect();
				}
				if (DataBaseTypeSelected.Type == DatabaseType.MSSQL)
				{
					return new MsSqlHelper(Server, DataBase, UserName, passWord).IsConnect();
				}
				return DataBaseTypeSelected.Type != DatabaseType.SQLite || new SqliteHelper(FilePath).IsConnect();
			}, "测试连接数据库中...") == true)
			{
				SYCMessageBox.Show("测试连接数据库成功！");
			}
			else
			{
				SYCMessageBox.Show("测试连接数据库失败！");
			}
		}
	}

	public void CreateLink()
	{
		try
		{
			if (!CheckData())
			{
				return;
			}
			string messageBoxText = (IsAdd ? "数据库连接不成功，创建失败！" : "数据库连接不成功，保存失败！");
			string messageBoxText2 = (IsAdd ? "创建成功！" : "保存成功！");
			string passWord;
			if (IsAdd)
			{
				passWord = Password;
			}
			else
			{
				passWord = (passwordChanged ? Password : passwordOld);
			}
			if (SYCProgressBar.Show(() =>
			{
				if (DataBaseTypeSelected.Type == DatabaseType.MySQL)
				{
					return new MySqlHelper(Server, DataBase, UserName, passWord).IsConnect();
				}
				if (DataBaseTypeSelected.Type == DatabaseType.MSSQL)
				{
					return new MsSqlHelper(Server, DataBase, UserName, passWord).IsConnect();
				}
				return DataBaseTypeSelected.Type != DatabaseType.SQLite || new SqliteHelper(FilePath).IsConnect();
			}, "测试连接数据库中...") == false)
			{
				SYCMessageBox.Show(messageBoxText);
				return;
			}
			if (IsAdd)
			{
				LoadDataFile();
				DataSourceItem dataSourceItem = new DataSourceItem();
				dataSourceItem.ID = Guid.NewGuid();
				dataSourceItem.Name = DataSourceName;
				dataSourceItem.Type = DataBaseTypeSelected.Type;
				if (DataBaseTypeSelected.Type == DatabaseType.MySQL || DataBaseTypeSelected.Type == DatabaseType.MSSQL)
				{
					dataSourceItem.Server = Server;
					dataSourceItem.DataBase = DataBase;
					dataSourceItem.UserName = UserName;
					dataSourceItem.Password = Password;
				}
				else if (DataBaseTypeSelected.Type == DatabaseType.SQLite)
				{
					dataSourceItem.FilePath = FilePath;
				}
				DataSourceList.Add(dataSourceItem);
			}
			else
			{
				DataSourceItem dataSourceItem2 = DataSourceList.FirstOrDefault((DataSourceItem d) => d.ID == CurrentDataSource.ID);
				if (dataSourceItem2 != null)
				{
					dataSourceItem2.Name = DataSourceName;
					dataSourceItem2.Type = DataBaseTypeSelected.Type;
					if (DataBaseTypeSelected.Type == DatabaseType.MySQL || DataBaseTypeSelected.Type == DatabaseType.MSSQL)
					{
						dataSourceItem2.Server = Server;
						dataSourceItem2.DataBase = DataBase;
						dataSourceItem2.UserName = UserName;
						dataSourceItem2.Password = passWord;
					}
					else if (DataBaseTypeSelected.Type == DatabaseType.SQLite)
					{
						dataSourceItem2.FilePath = FilePath;
					}
				}
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (Stream stream = new MemoryStream())
			{
				binaryFormatter.Serialize(stream, DataSourceList);
				zip.SetData("datasource", stream);
				zip.Save(DataPath);
			}
			SYCMessageBox.Show(messageBoxText2);
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error($"保存数据管理数据{DataPath}失败", exception);
		}
	}

	public bool CheckData()
	{
		if (string.IsNullOrEmpty(DataSourceName))
		{
			SYCMessageBox.Show("请输入数据连接名称！");
			return false;
		}
		if (IsAdd)
		{
			if (DataSourceList.FirstOrDefault((DataSourceItem d) => d.Name == DataSourceName) != null)
			{
				SYCMessageBox.Show("名称已存在！");
				return false;
			}
		}
		else if (DataSourceList.FirstOrDefault((DataSourceItem d) => d.Name == DataSourceName && d.ID != CurrentDataSource.ID) != null)
		{
			SYCMessageBox.Show("名称已存在！");
			return false;
		}
		if (DataBaseTypeSelected != null)
		{
			switch (DataBaseTypeSelected.Type)
			{
			case DatabaseType.MySQL:
			case DatabaseType.MSSQL:
				if (string.IsNullOrEmpty(Server))
				{
					SYCMessageBox.Show("请输入服务器地址！");
					return false;
				}
				if (!IsIP(Server))
				{
					SYCMessageBox.Show("服务器地址不是正确的IP地址格式！");
					return false;
				}
				if (string.IsNullOrEmpty(UserName))
				{
					SYCMessageBox.Show("请输入用户名！");
					return false;
				}
				if (string.IsNullOrEmpty(DataBase))
				{
					SYCMessageBox.Show("请输入输入数据库名称！");
					return false;
				}
				break;
			case DatabaseType.SQLite:
				if (string.IsNullOrEmpty(FilePath))
				{
					SYCMessageBox.Show("请输入路径！");
					return false;
				}
				break;
			}
		}
		return true;
	}

	public bool IsIP(string ip)
	{
		return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
	}

	private void LoadDataFile()
	{
		string path = ShellViewModel.ProjectPath + "\\datasource";
		if (!File.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		new FileStream(DataPath, FileMode.Create).Close();
	}

	public void LostFocusAction(object sender, RoutedEventArgs e)
	{
		if (sender is PasswordBox passwordBox)
		{
			IntPtr ptr = Marshal.SecureStringToBSTR(passwordBox.SecurePassword);
			Password = Marshal.PtrToStringBSTR(ptr);
		}
	}
}
