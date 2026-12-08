using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BaseDataBase;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class OpcUaServerConfigViewModel : AutoUCScreen
{
	private Guid sId;

	private Guid? _oId;

	public string ServerName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ServerName");
			}
		}
	}

	public string IP
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("IP");
			}
		}
	}

	public string Port
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Port");
			}
		}
	}

	public bool IsEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsEnable");
			}
		}
	}

	public bool EnableNone
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("EnableNone");
			}
		}
	}

	public bool EnableBasic128Rsa15
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("EnableBasic128Rsa15");
			}
		}
	}

	public string Basic128Rsa15Mode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Basic128Rsa15Mode");
			}
		}
	}

	public bool EnableBasic256
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("EnableBasic256");
			}
		}
	}

	public string Basic256Mode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Basic256Mode");
			}
		}
	}

	public bool EnableBasic256Sha256
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("EnableBasic256Sha256");
			}
		}
	}

	public string Basic256Sha256Mode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Basic256Sha256Mode");
			}
		}
	}

	public bool AnonymousIsEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AnonymousIsEnable");
			}
		}
	}

	public List<string> ModeTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModeTypes");
			}
		}
	}

	public List<string> ModeNone
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModeNone");
			}
		}
	}

	public OpcUaServerConfigViewModel(Guid sId)
	{
		Port = "6900";
		EnableNone = true;
		AnonymousIsEnable = true;
		ModeTypes = new List<string> { "Sign", "SignAndEncrypt" };
		ModeNone = new List<string> { "None" };
		this.sId = sId;
		LoadConfig();
	}

	private void LoadConfig()
	{
		try
		{
			using BaseDbContext baseDbContext = new BaseDbContext();
			using NodeDbContext nodeDbContext = new NodeDbContext(sId);
			scmsOpcUaConfig scmsOpcUaConfig2 = nodeDbContext.ScmsOpcUaConfigs.AsNoTracking().FirstOrDefault();
			if (scmsOpcUaConfig2 != null)
			{
				_oId = scmsOpcUaConfig2.oId;
				ServerName = scmsOpcUaConfig2.Name;
				Port = scmsOpcUaConfig2.Port.ToString();
				IsEnable = scmsOpcUaConfig2.IsEnable == 1;
				EnableNone = scmsOpcUaConfig2.None == 1;
				EnableBasic128Rsa15 = scmsOpcUaConfig2.Basic128Rsa15 == 1;
				EnableBasic256 = scmsOpcUaConfig2.Basic256 == 1;
				EnableBasic256Sha256 = scmsOpcUaConfig2.Basic256Sha256 == 1;
				Basic128Rsa15Mode = (EnableBasic128Rsa15 ? scmsOpcUaConfig2.Basic128Rsa15Mode : ModeTypes.FirstOrDefault());
				Basic256Mode = (EnableBasic256 ? scmsOpcUaConfig2.Basic256Mode : ModeTypes.FirstOrDefault());
				Basic256Sha256Mode = (EnableBasic256Sha256 ? scmsOpcUaConfig2.Basic256Sha256Mode : ModeTypes.FirstOrDefault());
				AnonymousIsEnable = scmsOpcUaConfig2.AnonymousIsEnable == 1;
			}
			else
			{
				Basic128Rsa15Mode = ModeTypes.FirstOrDefault();
				Basic256Mode = ModeTypes.FirstOrDefault();
				Basic256Sha256Mode = ModeTypes.FirstOrDefault();
			}
			scmsGateway scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway p) => p.Id == sId);
			if (scmsGateway2 != null)
			{
				IP = scmsGateway2.IP;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取opc ua server配置失败： ", exception);
			SYCMessageBox.Show("获取配置失败");
		}
	}

	public void Save()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(ServerName))
			{
				SYCMessageBox.Show("服务名称不允许为空！");
				return;
			}
			if (!int.TryParse(Port, out var result) || result < 0 || result > 65535)
			{
				SYCMessageBox.Show("请输入正确的端口号，允许输入数值0~65535！");
				return;
			}
			if (!EnableNone && !EnableBasic128Rsa15 && !EnableBasic256 && !EnableBasic256Sha256)
			{
				SYCMessageBox.Show("至少选择一项安全策略！");
				return;
			}
			using (NodeDbContext nodeDbContext = new NodeDbContext(sId))
			{
				using DbContextTransaction dbContextTransaction = nodeDbContext.Database.BeginTransaction();
				scmsOpcUaConfig scmsOpcUaConfig2 = nodeDbContext.ScmsOpcUaConfigs.FirstOrDefault();
				if (scmsOpcUaConfig2 == null)
				{
					scmsOpcUaConfig2 = new scmsOpcUaConfig
					{
						oId = Guid.NewGuid()
					};
				}
				scmsOpcUaConfig2.Port = result;
				scmsOpcUaConfig2.Name = ServerName;
				scmsOpcUaConfig2.IsEnable = (IsEnable ? 1 : 0);
				scmsOpcUaConfig2.None = (EnableNone ? 1 : 0);
				scmsOpcUaConfig2.Basic128Rsa15 = (EnableBasic128Rsa15 ? 1 : 0);
				scmsOpcUaConfig2.Basic256 = (EnableBasic256 ? 1 : 0);
				scmsOpcUaConfig2.Basic256Sha256 = (EnableBasic256Sha256 ? 1 : 0);
				scmsOpcUaConfig2.Basic128Rsa15Mode = (EnableBasic128Rsa15 ? Basic128Rsa15Mode : ModeNone.FirstOrDefault());
				scmsOpcUaConfig2.Basic256Mode = (EnableBasic256 ? Basic256Mode : ModeNone.FirstOrDefault());
				scmsOpcUaConfig2.Basic256Sha256Mode = (EnableBasic256Sha256 ? Basic256Sha256Mode : ModeNone.FirstOrDefault());
				scmsOpcUaConfig2.AnonymousIsEnable = (AnonymousIsEnable ? 1 : 0);
				nodeDbContext.ScmsOpcUaConfigs.AddOrUpdate(scmsOpcUaConfig2);
				if (!_oId.HasValue)
				{
					_oId = scmsOpcUaConfig2.oId;
					AddDefaultVariableConfigs(nodeDbContext);
				}
				nodeDbContext.SaveChanges();
				dbContextTransaction.Commit();
			}
			SYCMessageBox.Show("保存配置成功！");
		}
		catch (Exception exception)
		{
			SYCLog.Error("保存opc ua server配置失败： ", exception);
			SYCMessageBox.Show("保存配置失败");
		}
	}

	private void AddDefaultVariableConfigs(NodeDbContext db)
	{
		ScmsOpcuaServerUser entity = new ScmsOpcuaServerUser
		{
			uId = Guid.NewGuid(),
			UserName = "admin",
			Note = "超管",
			Password = "123456"
		};
		db.ScmsOpcuaServerUsers.Add(entity);
		DbQuery<scmsInnerVariable> source = db.scmsInnerVariable.AsNoTracking();
		DbQuery<scmsVariable> source2 = db.scmsVariable.AsNoTracking();
		ConcurrentBag<ScmsOpcuaServerVariable> concurrentBag = new ConcurrentBag<ScmsOpcuaServerVariable>();
		Parallel.ForEach(source, (scmsInnerVariable variable) =>
		{
			concurrentBag.Add(new ScmsOpcuaServerVariable
			{
				vName = variable.vName,
				vReadEnable = 1,
				vWriteEnable = 1
			});
		});
		Parallel.ForEach(source2, (scmsVariable variable) =>
		{
			concurrentBag.Add(new ScmsOpcuaServerVariable
			{
				vName = variable.vName,
				vReadEnable = 1,
				vWriteEnable = 1
			});
		});
		db.ScmsOpcuaServerVariables.AddRange(concurrentBag);
	}

	public void UserManagement()
	{
		if (!_oId.HasValue)
		{
			SYCMessageBox.Show("请先应用当前配置！");
			return;
		}
		OpcServerUsersViewModel viewModel = new OpcServerUsersViewModel(sId, _oId.Value);
		StyletEnv.Instance.WindowManager.ShowDialog(viewModel);
	}

	public void VariableAuthManagement()
	{
		if (!_oId.HasValue)
		{
			SYCMessageBox.Show("请先应用当前配置！");
			return;
		}
		OpcServerAddRoleViewModel viewModel = new OpcServerAddRoleViewModel(sId, _oId.Value);
		StyletEnv.Instance.WindowManager.ShowDialog(viewModel);
	}
}
