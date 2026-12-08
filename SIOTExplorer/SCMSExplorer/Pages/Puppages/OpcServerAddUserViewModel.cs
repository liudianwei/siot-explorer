using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SCMSExplorer.Model;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class OpcServerAddUserViewModel : AutoScreen
{
	private Guid _siotId;

	public Guid? UserId
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UserId");
			}
		}
	}

	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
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

	public string Remark
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Remark");
			}
		}
	}

	public OpcServerAddUserViewModel(Guid siotId, OpcuaServerUser user = null)
	{
		_siotId = siotId;
		UserId = user?.ID;
		UserName = user?.Name;
		Password = user?.Password;
		Remark = user?.Remark;
		Title = (UserId.HasValue ? "编辑用户" : "新增用户");
	}

	public void Confirm()
	{
		try
		{
			if (!UserId.HasValue)
			{
				UserId = Guid.NewGuid();
			}
			if (!ValidateConfigs())
			{
				return;
			}
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				ScmsOpcuaServerUser scmsOpcuaServerUser = nodeDbContext.ScmsOpcuaServerUsers.FirstOrDefault((ScmsOpcuaServerUser p) => p.uId == UserId.Value);
				if (scmsOpcuaServerUser == null)
				{
					scmsOpcuaServerUser = new ScmsOpcuaServerUser
					{
						uId = UserId.Value
					};
					nodeDbContext.ScmsOpcuaServerUsers.Add(scmsOpcuaServerUser);
				}
				scmsOpcuaServerUser.UserName = UserName;
				scmsOpcuaServerUser.Password = Password;
				scmsOpcuaServerUser.Note = Remark;
				nodeDbContext.SaveChanges();
			}
			RequestClose(true);
		}
		catch (Exception ex)
		{
			SYCLog.Error("保存opcuaserver用户失败：", ex);
			SYCMessageBox.Show("保存失败，" + ex.Message);
		}
	}

	private bool ValidateConfigs()
	{
		if (string.IsNullOrEmpty(UserName))
		{
			SYCMessageBox.Show("请输入用户名");
			return false;
		}
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			if (nodeDbContext.ScmsOpcuaServerUsers.FirstOrDefault((ScmsOpcuaServerUser p) => p.UserName == UserName && p.uId != UserId.Value) != null)
			{
				SYCMessageBox.Show("用户名已存在");
				return false;
			}
		}
		if (!Regex.IsMatch(UserName, "^[0-9a-zA-Z_]+$"))
		{
			SYCMessageBox.Show("用户名仅允许英文数字下划线输入");
			return false;
		}
		if (string.IsNullOrEmpty(Password))
		{
			SYCMessageBox.Show("请输入密码");
			return false;
		}
		if (!Regex.IsMatch(Password, "^[0-9a-zA-Z!@#$%~&*?\\(\\)]+$"))
		{
			SYCMessageBox.Show("密码仅允许英文数字符号输入");
			return false;
		}
		return true;
	}
}
