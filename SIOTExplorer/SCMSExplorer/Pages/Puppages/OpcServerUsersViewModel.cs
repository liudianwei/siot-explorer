using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.Practices.ObjectBuilder2;
using SCMSExplorer.Model;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class OpcServerUsersViewModel : AutoScreen
{
	private Guid _siotId;

	private Guid _oId;

	private List<OpcuaServerUser> _listAllUsers
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("_listAllUsers");
			}
		}
	}

	public string KeyWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord");
			}
		}
	}

	public ObservableCollection<OpcuaServerUser> ListUsers
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListUsers");
			}
		}
	}

	public OpcServerUsersViewModel(Guid siotId, Guid oId)
	{
		_listAllUsers = new List<OpcuaServerUser>();
		ListUsers = new ObservableCollection<OpcuaServerUser>();
		_siotId = siotId;
		_oId = oId;
		LoadConfigs();
		Search();
	}

	private void LoadConfigs()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		foreach (ScmsOpcuaServerUser item in (IEnumerable<ScmsOpcuaServerUser>)nodeDbContext.ScmsOpcuaServerUsers.AsNoTracking())
		{
			_listAllUsers.Add(new OpcuaServerUser
			{
				ID = item.uId,
				Name = item.UserName,
				Remark = item.Note,
				Password = item.Password
			});
		}
	}

	public void Search()
	{
		ListUsers.Clear();
		int index = 0;
		IEnumerable<OpcuaServerUser> enumerable = _listAllUsers.Where((OpcuaServerUser p) =>
		{
			if (!string.IsNullOrEmpty(KeyWord))
			{
				string name = p.Name;
				if (name == null || name.IndexOf(KeyWord, StringComparison.OrdinalIgnoreCase) < 0)
				{
					string remark = p.Remark;
					if (remark == null)
					{
						return false;
					}
					return remark.IndexOf(KeyWord, StringComparison.OrdinalIgnoreCase) >= 0;
				}
				return true;
			}
			return true;
		});
		enumerable.ForEach((OpcuaServerUser p) =>
		{
			p.No = ++index;
		});
		ListUsers.AddRange(enumerable);
	}

	public void AddUser()
	{
		OpcServerAddUserViewModel opcServerAddUserViewModel = new OpcServerAddUserViewModel(_siotId);
		if (StyletEnv.Instance.WindowManager.ShowDialog(opcServerAddUserViewModel) == true)
		{
			_listAllUsers.Add(new OpcuaServerUser
			{
				ID = opcServerAddUserViewModel.UserId.Value,
				Name = opcServerAddUserViewModel.UserName,
				Remark = opcServerAddUserViewModel.Remark,
				Password = opcServerAddUserViewModel.Password
			});
			Search();
		}
	}

	public void EditUser(OpcuaServerUser user)
	{
		OpcServerAddUserViewModel opcServerAddUserViewModel = new OpcServerAddUserViewModel(_siotId, user);
		if (StyletEnv.Instance.WindowManager.ShowDialog(opcServerAddUserViewModel) == true)
		{
			user.Name = opcServerAddUserViewModel.UserName;
			user.Remark = opcServerAddUserViewModel.Remark;
			user.Password = opcServerAddUserViewModel.Password;
		}
	}

	public void DelUser(OpcuaServerUser user)
	{
		if (SYCMessageBox.Show("是否确认删除该用户？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				ScmsOpcuaServerUser scmsOpcuaServerUser = nodeDbContext.ScmsOpcuaServerUsers.FirstOrDefault((ScmsOpcuaServerUser p) => p.uId == user.ID);
				if (scmsOpcuaServerUser != null)
				{
					nodeDbContext.ScmsOpcuaServerUsers.Remove(scmsOpcuaServerUser);
					nodeDbContext.SaveChanges();
				}
			}
			_listAllUsers.Remove(user);
			if (ListUsers.Contains(user))
			{
				ListUsers.Remove(user);
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error("删除opcuaserver用户失败：", ex);
			SYCMessageBox.Show("删除失败，" + ex.Message);
		}
	}
}
