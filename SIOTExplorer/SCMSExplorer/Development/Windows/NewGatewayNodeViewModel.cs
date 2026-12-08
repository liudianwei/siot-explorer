using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using BaseDataBase;
using SCMSExplorer.Common;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Model;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class NewGatewayNodeViewModel : AutoScreen
{
	private bool _isModify;

	private bool _isClone;

	private bool _isImportConfig;

	private Guid _gatewayId;

	private ViewGatewayNodeViewModel _oldGateNode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("_oldGateNode");
			}
		}
	}

	public ViewGatewayNodeViewModel GatewayNode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("GatewayNode");
			}
		}
	}

	public GatewayTreeItemDetail GatewayTreeDetail
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("GatewayTreeDetail");
			}
		}
	}

	public string GatewayName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("GatewayName");
			}
		}
	}

	public string GatewayIP
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("GatewayIP");
			}
		}
	}

	public Guid FatherId
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("FatherId");
			}
		}
	}

	public NewGatewayNodeViewModel(Guid fatherId)
	{
		FatherId = fatherId;
	}

	public NewGatewayNodeViewModel(ViewGatewayNodeViewModel node, bool isClone = false)
	{
		if (isClone)
		{
			_oldGateNode = node;
		}
		else
		{
			GatewayNode = node;
		}
		FatherId = node.nFatherId;
		_isClone = isClone;
	}

	public NewGatewayNodeViewModel(string name, string ip, Guid gatewayId)
	{
		GatewayName = name;
		GatewayIP = ip;
		_gatewayId = gatewayId;
		_isImportConfig = true;
	}

	protected override void OnInitialActivate()
	{
		if (_isClone)
		{
			DisplayName = "创建副本";
			return;
		}
		if (_isImportConfig)
		{
			DisplayName = "修改网关信息";
			return;
		}
		_isModify = GatewayNode != null;
		if (!_isModify)
		{
			DisplayName = "添加网关";
			return;
		}
		DisplayName = "修改网关信息";
		GatewayName = GatewayNode.nName;
		GatewayIP = GatewayNode.nIP;
	}

	public override Task<bool> CanCloseAsync()
	{
		if (_isModify)
		{
			if (SYCMessageBox.Show("确定需要取消继续导入网关配置吗？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return Task.FromResult(result: false);
			}
			return Task.FromResult(result: true);
		}
		return Task.FromResult(result: true);
	}

	public async void Save()
	{
		if (IsBusy)
		{
			return;
		}
		IsBusy = true;
		Guid newGatewayId = Guid.NewGuid();
		try
		{
			await Task.Run(() =>
			{
				GatewayName = GatewayName?.Trim();
				GatewayIP = GatewayIP?.Trim();
				IPAddress address;
				if (string.IsNullOrEmpty(GatewayName))
				{
					IsBusy = false;
					SYCMessageBox.Show("请输入网关名称！");
				}
				else if (GatewayName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
				{
					IsBusy = false;
					SYCMessageBox.Show("网关名称中不能包含下列任何字符：\n\\/:*?\"<>|");
				}
				else if (string.IsNullOrEmpty(GatewayIP))
				{
					IsBusy = false;
					SYCMessageBox.Show("请输入网关的IP地址！");
				}
				else if (!IPAddress.TryParse(GatewayIP, out address))
				{
					IsBusy = false;
					SYCMessageBox.Show("网关的IP地址格式不正确，请输入有效的地址！");
				}
				else
				{
					IsHiddenCloseButton = true;
					using (BaseDbContext baseDbContext = new BaseDbContext())
					{
						if (_isImportConfig)
						{
							if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.Name == GatewayName && w.Id != _gatewayId))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关名称：【" + GatewayName + "】已经存在，请重新输入！");
							}
							else if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.IP == GatewayIP && w.Id != _gatewayId))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关的IP地址：【" + GatewayIP + "】已经存在，请重新输入！");
							}
							else
							{
								RequestClose(true);
							}
							return;
						}
						if (_isModify)
						{
							scmsGateway scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway w) => w.Id == GatewayNode.nId);
							if (scmsGateway2 == null)
							{
								IsBusy = false;
								SYCMessageBox.Show("网关已经不存在！");
								RequestClose(false);
								return;
							}
							if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.Name == GatewayName && w.Id != GatewayNode.nId))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关名称：【" + GatewayName + "】已经存在，请重新输入！");
								return;
							}
							if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.IP == GatewayIP && w.Id != GatewayNode.nId))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关的IP地址：【" + GatewayIP + "】已经存在，请重新输入！");
								return;
							}
							scmsGateway2.Name = GatewayName;
							scmsGateway2.IP = GatewayIP;
							scmsGateway2.ModifyTime = DateTime.Now;
							baseDbContext.scmsTree.First((scmsTree w) => w.nodeId == GatewayNode.nId).nodeName = scmsGateway2.Name;
							baseDbContext.SaveChanges();
							GatewayNode.nName = scmsGateway2.Name;
							GatewayNode.nIP = scmsGateway2.IP;
						}
						else if (_isClone)
						{
							if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.Name == GatewayName))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关名称：【" + GatewayName + "】已经存在，请重新输入！");
								return;
							}
							if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.IP == GatewayIP))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关的IP地址：【" + GatewayIP + "】已经存在，请重新输入！");
								return;
							}
							_oldGateNode.IsBusy = true;
							_oldGateNode.BusyText = "正在创建副本...";
							newGatewayId = Guid.NewGuid();
							using (NodeDbContext nodeDbContext = new NodeDbContext(newGatewayId))
							{
								nodeDbContext.SaveChanges();
							}
							using NodeDbContext oldDb = new NodeDbContext(_oldGateNode.nId);
							using NodeDbContext nodeDbContext2 = new NodeDbContext(newGatewayId);
							using DbContextTransaction dbContextTransaction = nodeDbContext2.Database.BeginTransaction();
							using DbContextTransaction dbContextTransaction2 = baseDbContext.Database.BeginTransaction();
							scmsGateway gateway = new scmsGateway
							{
								Id = newGatewayId,
								FatherId = FatherId,
								Name = GatewayName,
								IP = GatewayIP,
								Port = int.Parse(ConfigurationManagerHelper.Read("SIOTHttpPort")),
								CreateTime = DateTime.Now,
								ModifyTime = DateTime.Now
							};
							GatewayTreeDetail = GatewayManageHelper.CloneGatewayNode(baseDbContext, oldDb, nodeDbContext2, gateway, null, isSaveRemoteConfig: false);
							_ = GatewayTreeDetail.GatewayNode;
							nodeDbContext2.SaveChanges();
							baseDbContext.SaveChanges();
							dbContextTransaction.Commit();
							dbContextTransaction2.Commit();
							GatewayNode = GatewayTreeDetail.GatewayNode;
						}
						else
						{
							if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.Name == GatewayName))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关名称：【" + GatewayName + "】已经存在，请重新输入！");
								return;
							}
							if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.IP == GatewayIP))
							{
								IsBusy = false;
								SYCMessageBox.Show("网关的IP地址：【" + GatewayIP + "】已经存在，请重新输入！");
								return;
							}
							newGatewayId = Guid.NewGuid();
							using (NodeDbContext nodeDbContext3 = new NodeDbContext(newGatewayId))
							{
								nodeDbContext3.SaveChanges();
							}
							using NodeDbContext nodeDbContext4 = new NodeDbContext(newGatewayId);
							using DbContextTransaction dbContextTransaction3 = nodeDbContext4.Database.BeginTransaction();
							using DbContextTransaction dbContextTransaction4 = baseDbContext.Database.BeginTransaction();
							scmsGateway gateway2 = new scmsGateway
							{
								Id = newGatewayId,
								FatherId = FatherId,
								Name = GatewayName,
								IP = GatewayIP,
								Port = int.Parse(ConfigurationManagerHelper.Read("SIOTHttpPort")),
								CreateTime = DateTime.Now,
								ModifyTime = DateTime.Now
							};
							GatewayTreeDetail = GatewayManageHelper.NewTreeItemDetail(baseDbContext, nodeDbContext4, gateway2);
							nodeDbContext4.SaveChanges();
							baseDbContext.SaveChanges();
							dbContextTransaction3.Commit();
							dbContextTransaction4.Commit();
							GatewayNode = GatewayTreeDetail.GatewayNode;
						}
					}
					RequestClose(true);
				}
			});
		}
		catch (Exception exception)
		{
			IsBusy = false;
			if (_oldGateNode != null)
			{
				_oldGateNode.IsBusy = false;
			}
			SYCMessageBox.Show(DisplayName + "失败！");
			SYCLog.Error(DisplayName + "失败！", exception);
			if (newGatewayId != Guid.Empty)
			{
				GatewayManageHelper.DeleteNodeDbFile(newGatewayId);
			}
		}
		finally
		{
			IsBusy = false;
			IsHiddenCloseButton = false;
			if (_oldGateNode != null)
			{
				_oldGateNode.IsBusy = false;
			}
		}
	}
}
