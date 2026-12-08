using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BaseDataBase;
using Newtonsoft.Json;
using SCMSExplorer.Common;
using SCMSExplorer.Development.Windows;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.ItemUserControl;

public class ViewGatewayNodeViewModel : Screen
{
	public enum GatewayNode_State
	{
		[Description("未定义")]
		Unknown,
		[Description("离线")]
		Offline,
		[Description("在线")]
		Online
	}

	public enum SiotAuthState
	{
		[Description("未知")]
		Unknown,
		[Description("试用")]
		Trail,
		[Description("已授权")]
		Auth
	}

	private static readonly object getSNTaskLock;

	private static readonly object getStateTaskLock;

	private static readonly List<Action> getSNTaskList;

	private static readonly List<Action> getStateTaskList;

	private global::SIOTGatewayAPI.SIOTGatewayAPI _gatewayAPI;

	private global::SIOTGatewayAPI.SIOTGatewayAPI _gatewayAPI2;

	private Action _getSNTask;

	private Action _getStateTask;

	private bool _isMustCheckState;

	private bool _isLoaded;

	private bool _isFirstLoaded;

	private bool _isDisposed;

	public Guid nId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("nId");
			}
		}
	}

	public string nName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("nName");
			}
		}
	}

	public string nIP
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("nIP");
			}
		}
	}

	public int nPort
	{
		get
		{
			return int.Parse(ConfigurationManagerHelper.Read("SIOTHttpPort"));
		}
		set
		{
			if (nPort != value)
			{
				OnPropertyChanged("nPort");
			}
		}
	}

	public string nSN
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("nSN");
			}
		}
	}

	public string nVersion
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("nVersion");
			}
		}
	}

	public Guid nFatherId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("nFatherId");
			}
		}
	}

	public GatewayNode_State nState
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("nState");
			}
		}
	}

	public string nStateColor
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("nStateColor");
			}
		}
	}

	public string nStateText
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("nStateText");
			}
		}
	}

	public bool IsBusy
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsBusy");
			}
		}
	}

	public string BusyText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("BusyText");
			}
		}
	}

	public SiotAuthState nAuthState
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("nAuthState");
			}
		}
	}

	public bool nIsPermanentAuth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("nIsPermanentAuth");
			}
		}
	}

	public DateTime nAuthTime
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!DateTime.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("nAuthTime");
			}
		}
	}

	public long nAuthPoints
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("nAuthPoints");
			}
		}
	}

	public long? nAuthDevices
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("nAuthDevices");
			}
		}
	}

	public bool nAuthProbation
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("nAuthProbation");
			}
		}
	}

	private static void AddStateTask(Action action)
	{
		if (action == null)
		{
			return;
		}
		lock (getStateTaskLock)
		{
			if (!getStateTaskList.Contains(action))
			{
				getStateTaskList.Add(action);
			}
		}
	}

	private static void RemoveStateTask(Action action)
	{
		if (action == null)
		{
			return;
		}
		lock (getStateTaskLock)
		{
			getStateTaskList.Remove(action);
		}
	}

	private static void AddSNTask(Action action)
	{
		if (action == null)
		{
			return;
		}
		lock (getSNTaskLock)
		{
			if (!getSNTaskList.Contains(action))
			{
				getSNTaskList.Add(action);
			}
		}
	}

	private static void RemoveSNTask(Action action)
	{
		if (action == null)
		{
			return;
		}
		lock (getSNTaskLock)
		{
			getSNTaskList.Remove(action);
		}
	}

	static ViewGatewayNodeViewModel()
	{
		getSNTaskLock = new object();
		getStateTaskLock = new object();
		getSNTaskList = new List<Action>();
		getStateTaskList = new List<Action>();
		Task.Run(() =>
		{
			Action[] array = null;
			bool _isShowKeepGatewayNodeWithRepeatSNViewModel = false;
			while (true)
			{
				lock (getSNTaskLock)
				{
					array = getSNTaskList.ToArray();
				}
				try
				{
					if (array.Length >= 1)
					{
						Task.WaitAll(array.Select((Action t) => Task.Run(t)).ToArray());
						if (!_isShowKeepGatewayNodeWithRepeatSNViewModel)
						{
							Execute.OnUIThread(() =>
							{
								IGrouping<string, ViewGatewayNodeViewModel> grouping = (from g in GatewayManageViewModel.StaticNodeCollection.Where((ViewGatewayNodeViewModel w) => !string.IsNullOrEmpty(w.nSN)).ToArray()
									group g by g.nSN into w
									where w.Count() > 1
									select w).FirstOrDefault();
								if (grouping != null)
								{
									_isShowKeepGatewayNodeWithRepeatSNViewModel = true;
									_ = new KeepGatewayNodeWithRepeatSNViewModel(grouping.ToArray()).ShowDialog() == true;
									_isShowKeepGatewayNodeWithRepeatSNViewModel = false;
								}
							});
						}
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					Thread.Sleep(3000);
				}
			}
		});
		Task.Run(() =>
		{
			Action[] source = null;
			while (true)
			{
				lock (getStateTaskLock)
				{
					source = getStateTaskList.ToArray();
				}
				try
				{
					Task.WaitAll(source.Select((Action t) => Task.Run(t)).ToArray());
				}
				catch (Exception)
				{
				}
				finally
				{
					Thread.Sleep(2000);
				}
			}
		});
	}

	public ViewGatewayNodeViewModel()
	{
		nStateColor = "#707070";
		nStateText = nState.GetEnumDesc();
		this.Bind((ViewGatewayNodeViewModel t) => t.nState, (object s, PropertyChangedExtendedEventArgs<GatewayNode_State> e) =>
		{
			if (e.NewValue == GatewayNode_State.Online)
			{
				nStateColor = "#70B603";
			}
			else
			{
				nStateColor = "#707070";
			}
			nStateText = e.NewValue.GetEnumDesc();
		});
		this.Bind((ViewGatewayNodeViewModel t) => t.nAuthTime, (object s, PropertyChangedExtendedEventArgs<DateTime> e) =>
		{
			UpdateAuthState();
		});
		this.Bind((ViewGatewayNodeViewModel t) => t.nIsPermanentAuth, (object s, PropertyChangedExtendedEventArgs<bool> e) =>
		{
			UpdateAuthState();
		});
	}

	public void InitApiClient()
	{
		_gatewayAPI2 = _gatewayAPI2 ?? new global::SIOTGatewayAPI.SIOTGatewayAPI(nIP, nPort);
		AddSNTask(_getSNTask = GetSNTask);
		_gatewayAPI = _gatewayAPI ?? new global::SIOTGatewayAPI.SIOTGatewayAPI(nIP, nPort);
		AddStateTask(_getStateTask = GetStateTask);
	}

	private void UpdateAuthState()
	{
		if (nIsPermanentAuth)
		{
			nAuthState = SiotAuthState.Auth;
		}
		else if (nAuthTime < DateTime.Now)
		{
			nAuthState = SiotAuthState.Unknown;
		}
		else if (nAuthProbation)
		{
			nAuthState = SiotAuthState.Trail;
		}
		else
		{
			nAuthState = SiotAuthState.Auth;
		}
	}

	internal void SetIsMustCheckState(bool isMustCheckState)
	{
		_isMustCheckState = isMustCheckState;
	}

	protected override void OnActivate()
	{
		base.OnActivate();
	}

	protected override void OnViewLoaded()
	{
		if (_isDisposed)
		{
			return;
		}
		FrameworkElement obj = View as FrameworkElement;
		obj.Unloaded -= ViewGatewayNodeViewModel_Unloaded;
		obj.Unloaded += ViewGatewayNodeViewModel_Unloaded;
		_isLoaded = true;
		if (!_isFirstLoaded)
		{
			_isFirstLoaded = true;
			UpdateAuthState();
			if (!string.IsNullOrWhiteSpace(nSN))
			{
				nState = GatewayNode_State.Offline;
			}
		}
	}

	private void ViewGatewayNodeViewModel_Unloaded(object sender, RoutedEventArgs e)
	{
		(View as FrameworkElement).Unloaded -= ViewGatewayNodeViewModel_Unloaded;
		_isLoaded = false;
	}

	public void Dispose()
	{
		_isDisposed = true;
		_gatewayAPI = null;
		_gatewayAPI2 = null;
		if (_getSNTask != null)
		{
			RemoveSNTask(_getSNTask);
			_getSNTask = null;
		}
		if (_getStateTask != null)
		{
			RemoveStateTask(_getStateTask);
			_getStateTask = null;
		}
	}

	public async void ConfigDown()
	{
		if (IsBusy)
		{
			return;
		}
		if (nState != GatewayNode_State.Online)
		{
			SYCMessageBox.Show("当前网关节点处于离线状态，无法下发配置！");
		}
		else
		{
			if (SYCMessageBox.Show("下发配置将替换远程网关的全部配置，确定需要继续吗？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			if (nAuthPoints > 0)
			{
				int num = 0;
				using (NodeDbContext nodeDbContext = new NodeDbContext(nId))
				{
					num = nodeDbContext.scmsVariable.Count();
				}
				if (num > nAuthPoints)
				{
					SYCMessageBox.Show("超出点数限制，无法下发配置！");
					return;
				}
			}
			GlobalPointsClass instance = GlobalPointsClass.GetInstance(nId);
			if (!instance.AuthDevice.HasValue || !(instance.AuthDevice < instance.ExistDevices))
			{
				try
				{
					BusyText = "正在下发配置...";
					IsBusy = true;
					await Task.Run(() =>
					{
						SIOTGatewayConfigSaveResult sIOTGatewayConfigSaveResult = GatewayManageHelper.BacthDownConfigs(new ViewGatewayNodeViewModel[1] { this }).First();
						if (sIOTGatewayConfigSaveResult != null && sIOTGatewayConfigSaveResult.Code != 0)
						{
							string messageBoxText = $"下发网关配置失败！ 状态码为：{sIOTGatewayConfigSaveResult.Code}";
							if (sIOTGatewayConfigSaveResult.Code == -98)
							{
								messageBoxText = "下发操作已终止!";
							}
							SYCMessageBox.Show(messageBoxText);
						}
						else
						{
							IsBusy = false;
							SYCMessageBox.Show("下发网关配置完成！");
						}
					});
					return;
				}
				catch (Exception exception)
				{
					IsBusy = false;
					SYCLog.Error("下发网关配置失败！", exception);
					SYCMessageBox.Show("下发网关配置失败！");
					return;
				}
			}
			SYCMessageBox.Show("设备连接数已超出最大授权数，下发失败！");
		}
	}

	public async void ConfigUp()
	{
		if (IsBusy)
		{
			return;
		}
		if (nState != GatewayNode_State.Online)
		{
			SYCMessageBox.Show("当前网关节点处于离线状态，无法上载配置！");
		}
		else
		{
			if (SYCMessageBox.Show("上载配置将替换网关本地的全部配置，确定需要继续吗？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				BusyText = "正在上载配置...";
				IsBusy = true;
				await Task.Factory.StartNew((Func<Task>)(async () =>
				{
					using (BaseDbContext baseDb = new BaseDbContext())
					{
						using NodeDbContext nodeDb = new NodeDbContext(nId);
						using DbContextTransaction baseTran = baseDb.Database.BeginTransaction();
						using DbContextTransaction nodeTran = nodeDb.Database.BeginTransaction();
						GatewayTreeItemDetail detail = GatewayManageHelper.SaveConfigToDb(baseDb, nodeDb, this);
						await nodeDb.SaveChangesAsync();
						await baseDb.SaveChangesAsync();
						nodeTran.Commit();
						baseTran.Commit();
						StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
						{
							Mark = GatewayManageViewModel.Mark_UpdateGatewayNoteCompleted,
							Value = detail
						}, GatewayManageViewModel.MessageChannelId);
					}
					PluginManagerHelper.DownloadSiotPlugins(nId);
					IsBusy = false;
					SYCMessageBox.Show("上载网关配置完成！");
				}), TaskCreationOptions.LongRunning).Unwrap().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				IsBusy = false;
				SYCLog.Error("上载配置失败！", exception);
				SYCMessageBox.Show("上载配置失败！");
			}
			finally
			{
				IsBusy = false;
			}
		}
	}

	public void RenameGatewayNode(UpdateTabPages message)
	{
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = GatewayManageViewModel.Mark_RenameGatewayNode,
			Value = nId
		}, GatewayManageViewModel.MessageChannelId);
	}

	public void CloneGatewayNode(UpdateTabPages message)
	{
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = GatewayManageViewModel.Mark_CloneGatewayNote,
			Value = nId
		}, GatewayManageViewModel.MessageChannelId);
	}

	public void RemoveGatewayNode(UpdateTabPages message)
	{
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = GatewayManageViewModel.Mark_RemoveGatewayNode,
			Value = nId
		}, GatewayManageViewModel.MessageChannelId);
	}

	public void ShowQRCode()
	{
		IEventAggregator eventAggregator = StyletEnv.Instance.EventAggregator;
		UpdateTabPages updateTabPages = new UpdateTabPages
		{
			Mark = GatewayManageViewModel.Mark_ShowQRCode
		};
		string text = nVersion;
		updateTabPages.Value = JsonConvert.SerializeObject(new
		{
			codeType = "data_collect",
			edgeType = ((text != null && text.Contains("linux")) ? "SIOT_HARD" : "SIOT_SOFT"),
			serialNumber = nSN
		});
		eventAggregator.Publish(updateTabPages, GatewayManageViewModel.MessageChannelId);
	}

	public void Copy2Clipboard()
	{
		if (!string.IsNullOrEmpty(nSN))
		{
			Clipboard.SetDataObject(nSN);
			SYCMessageBox.Show("复制成功！");
		}
	}

	public void GetSN(global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI, bool isThrowException = true)
	{
		try
		{
			gatewayAPI.IP = nIP;
			gatewayAPI.Port = nPort;
			GatewayInfoResult info = gatewayAPI.GetInfo();
			if (info == null)
			{
				return;
			}
			using BaseDbContext baseDbContext = new BaseDbContext();
			nIsPermanentAuth = info.AuthPermanent == 1;
			LibHelper.TryParseDateTime(info.AuthTime, out var dateTime);
			nAuthTime = dateTime;
			nAuthPoints = ((info.AuthPoint == null) ? 0 : long.Parse(info.AuthPoint));
			nAuthDevices = getAuthDevices(info.AuthDevice);
			nAuthProbation = info.AuthProbation == 1;
			scmsGateway scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway f) => f.Id == nId);
			if (scmsGateway2 != null)
			{
				scmsGateway2.SN = info.gateway_sn;
				scmsGateway2.IsPermanentAuth = nIsPermanentAuth;
				scmsGateway2.AuthTime = nAuthTime;
				scmsGateway2.AuthPoints = nAuthPoints;
				scmsGateway2.AuthDevices = nAuthDevices;
				scmsGateway2.ModifyTime = DateTime.Now;
				scmsGateway2.Ext1 = info.software_ver;
				scmsGateway2.AuthProbation = nAuthProbation;
				baseDbContext.SaveChanges();
				nSN = info.gateway_sn;
				nVersion = info.software_ver;
			}
		}
		catch (Exception)
		{
		}
	}

	private void GetSNTask()
	{
		try
		{
			if (_isDisposed || string.IsNullOrEmpty(nIP))
			{
				return;
			}
			if (_gatewayAPI2.IP != nIP || _gatewayAPI2.Port != nPort)
			{
				_gatewayAPI2 = new global::SIOTGatewayAPI.SIOTGatewayAPI(nIP, nPort);
			}
			global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI = _gatewayAPI2;
			if (gatewayAPI == null)
			{
				return;
			}
			gatewayAPI.IP = nIP;
			gatewayAPI.Port = nPort;
			GatewayInfoResult info = gatewayAPI.GetInfo();
			if (info == null)
			{
				return;
			}
			string text = info.gateway_sn?.Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			bool flag = info.AuthPermanent == 1;
			long num = (string.IsNullOrEmpty(info.AuthPoint) ? 0 : long.Parse(info.AuthPoint));
			long? authDevices = getAuthDevices(info.AuthDevice);
			LibHelper.TryParseDateTime(info.AuthTime, out var dateTime);
			bool flag2 = info.AuthProbation == 1;
			if (!(text != nSN) && flag == nIsPermanentAuth && !(dateTime != nAuthTime) && num == nAuthPoints && !(nVersion != info.software_ver) && authDevices == nAuthDevices && nAuthProbation == flag2)
			{
				return;
			}
			nSN = text;
			nIsPermanentAuth = flag;
			nAuthPoints = num;
			nAuthDevices = authDevices;
			nAuthTime = dateTime;
			nVersion = info.software_ver;
			nAuthProbation = flag2;
			scmsGateway scmsGateway2 = null;
			using BaseDbContext baseDbContext = new BaseDbContext();
			scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway f) => f.Id == nId);
			if (scmsGateway2 != null)
			{
				scmsGateway2.SN = text;
				scmsGateway2.IsPermanentAuth = nIsPermanentAuth;
				scmsGateway2.AuthTime = nAuthTime;
				scmsGateway2.AuthPoints = nAuthPoints;
				scmsGateway2.AuthDevices = nAuthDevices;
				scmsGateway2.ModifyTime = DateTime.Now;
				scmsGateway2.Ext1 = info.software_ver;
				scmsGateway2.AuthProbation = nAuthProbation;
				baseDbContext.SaveChanges();
			}
		}
		catch (Exception)
		{
		}
	}

	private static long? getAuthDevices(string authDevices)
	{
		if (authDevices == null)
		{
			return null;
		}
		if (long.TryParse(authDevices, out var result))
		{
			return result;
		}
		return null;
	}

	private void GetStateTask()
	{
		try
		{
			if (_isDisposed || string.IsNullOrEmpty(nIP))
			{
				return;
			}
			global::SIOTGatewayAPI.SIOTGatewayAPI sIOTGatewayAPI = null;
			if (_gatewayAPI.IP != nIP || _gatewayAPI.Port != nPort)
			{
				_gatewayAPI = new global::SIOTGatewayAPI.SIOTGatewayAPI(nIP, nPort);
			}
			sIOTGatewayAPI = _gatewayAPI;
			if (sIOTGatewayAPI == null)
			{
				return;
			}
			UpdateAuthState();
			sIOTGatewayAPI.IP = nIP;
			sIOTGatewayAPI.Port = nPort;
			if (string.IsNullOrWhiteSpace(nSN))
			{
				nState = GatewayNode_State.Unknown;
			}
			else if (_isLoaded || _isMustCheckState)
			{
				GatewayHeartBeatResult gatewayHeartBeatResult = sIOTGatewayAPI.HeartBeat();
				if (gatewayHeartBeatResult != null && string.Equals("heartbeat-rsp", gatewayHeartBeatResult.cmd, StringComparison.OrdinalIgnoreCase))
				{
					nState = GatewayNode_State.Online;
				}
				else
				{
					nState = GatewayNode_State.Offline;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
