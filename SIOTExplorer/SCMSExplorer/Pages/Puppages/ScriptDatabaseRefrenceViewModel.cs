using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using Microsoft.Win32;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class ScriptDatabaseRefrenceViewModel : AutoScreen
{
	private DataType currentType;

	public List<DataType> Types
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Types");
			}
		}
	}

	public DataType CurrentType
	{
		get
		{
			return currentType;
		}
		set
		{
			if (!object.Equals(currentType, value))
			{
				currentType = value;
				OnPropertyChanged("CurrentType");
				CurrentTypeChange();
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

	public Visibility V1
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("V1");
			}
		}
	}

	public Visibility V2
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("V2");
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

	public string User
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("User");
			}
		}
	}

	public string Password
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Password");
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

	public Visibility V3
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("V3");
			}
		}
	}

	public Visibility V4
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("V4");
			}
		}
	}

	public Visibility V5
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("V5");
			}
		}
	}

	public Visibility V6
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("V6");
			}
		}
	}

	public ScriptDatabaseRefrenceViewModel(int argFlag)
	{
		Types = new List<DataType>
		{
			new DataType
			{
				Type = "Sqlite"
			},
			new DataType
			{
				Type = "MySQL"
			}
		};
		if (argFlag == 1)
		{
			CurrentType = Types[0];
		}
		else
		{
			CurrentType = Types[1];
		}
	}

	private void CurrentTypeChange()
	{
		if (CurrentType != null)
		{
			switch (CurrentType.Type)
			{
			case "Sqlite":
				V1 = Visibility.Visible;
				V2 = Visibility.Collapsed;
				V3 = Visibility.Collapsed;
				break;
			case "MySQL":
				V1 = Visibility.Collapsed;
				V2 = Visibility.Visible;
				V3 = Visibility.Collapsed;
				break;
			case "SQL Server":
			case "Oracle":
			case "Access":
			case "Excel":
				V1 = Visibility.Collapsed;
				V2 = Visibility.Collapsed;
				V3 = Visibility.Visible;
				break;
			}
		}
	}

	public void Comfirm()
	{
		if (CurrentType == null)
		{
			return;
		}
		switch (CurrentType.Type)
		{
		case "Sqlite":
			if (FilePath == null || FilePath.Trim() == "")
			{
				SYCMessageBox.Show("请选择文件路径！");
			}
			else
			{
				RequestClose(true);
			}
			break;
		case "MySQL":
			if (Server == null || Server.Trim() == "")
			{
				SYCMessageBox.Show("请输入服务器名！");
				break;
			}
			Server = Server.Replace(" ", "");
			if (Server != "localhost" && !IsIP(Server))
			{
				SYCMessageBox.Show("请输入服务器名，格式为localhost或IP地址！");
				break;
			}
			if (User == null || User.Trim() == "")
			{
				SYCMessageBox.Show("请输入用户名！");
				break;
			}
			User = User.Replace(" ", "");
			if (Password == null || Password.Trim() == "")
			{
				SYCMessageBox.Show("请输入密码！");
				break;
			}
			Password = Password.Replace(" ", "");
			if (DataBase == null || DataBase.Trim() == "")
			{
				SYCMessageBox.Show("请输入数据库！");
				break;
			}
			DataBase = DataBase.Replace(" ", "");
			if (string.IsNullOrEmpty(DataBase))
			{
				SYCMessageBox.Show("数据库名不能为空，请重新输入！");
			}
			else
			{
				RequestClose(true);
			}
			break;
		case "SQL Server":
		case "Oracle":
		case "Access":
		case "Excel":
			SYCMessageBox.Show("暂不支持该类型！");
			break;
		}
	}

	public void Skim()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "db文件|*.db";
		if (openFileDialog.ShowDialog() == true)
		{
			FilePath = openFileDialog.FileName;
		}
	}

	public static bool IsIP(string ip)
	{
		return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
	}

	public static bool NameRegex(string input)
	{
		return Regex.IsMatch(input, "^[a-zA-Z_][A-Za-z0-9_]*$");
	}
}
