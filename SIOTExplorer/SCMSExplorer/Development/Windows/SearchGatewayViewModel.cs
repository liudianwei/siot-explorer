using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using BaseDataBase;
using Newtonsoft.Json;
using SCMSExplorer.Common;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class SearchGatewayViewModel : AutoScreen
{
	private BindableCollection<ViewGatewayNodeViewModel> _nodeCollection;

	private SIOTGatewayUDP _udp;

	private List<GatewayInfoResult> _allDiscoverList = new List<GatewayInfoResult>();

	private object _lock = new object();

	private bool _isClosing;

	private DispatcherTimer _timer;

	public DataGridRowCollection<GatewayInfoRow> GatewayCollection { get; } = new DataGridRowCollection<GatewayInfoRow>();

	public string SeachKey
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SeachKey");
			}
		}
	}

	public bool IsSearchEmpty
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsSearchEmpty");
			}
		}
	}

	public string EmptyText
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("EmptyText");
			}
		}
	}

	public Guid FatherId { get; }

	public SearchGatewayViewModel(Guid fatherId, string searchKey, BindableCollection<ViewGatewayNodeViewModel> nodeCollection)
	{
		FatherId = fatherId;
		SeachKey = searchKey;
		_nodeCollection = nodeCollection;
		_timer = new DispatcherTimer(DispatcherPriority.Background);
		_timer.Interval = TimeSpan.FromSeconds(1.0);
		_timer.Tick += _timer_Tick;
	}

	private void _timer_Tick(object sender, EventArgs e)
	{
		try
		{
			SycIsExist();
		}
		catch
		{
		}
	}

	public override Task<bool> CanCloseAsync()
	{
		_isClosing = true;
		return base.CanCloseAsync();
	}

	protected override void OnClose()
	{
		_timer.Tick -= _timer_Tick;
		_timer.Stop();
		base.OnClose();
		_udp.Dispose();
	}

	protected override void OnInitialActivate()
	{
		try
		{
			_udp = new SIOTGatewayUDP(OnUDPReceive, int.Parse(ConfigurationManagerHelper.Read("SIOTUDPPort")), int.Parse(ConfigurationManagerHelper.Read("SIOTUDPServerPort")));
		}
		catch (Exception exception)
		{
			SYCLog.Error("初始化UPD服务器异常！", exception);
		}
		SearchGateway();
		_timer.Start();
	}

	private void OnUDPReceive(string msg)
	{
		msg = msg?.Trim();
		GatewayInfoResult rsp = JsonConvert.DeserializeObject<GatewayInfoResult>(msg);
		if (rsp == null || "discover-rsp" != rsp.cmd)
		{
			return;
		}
		lock (_lock)
		{
			GatewayInfoResult gatewayInfoResult = _allDiscoverList.FirstOrDefault((GatewayInfoResult f) => f.gateway_sn == rsp.gateway_sn);
			if (gatewayInfoResult != null)
			{
				gatewayInfoResult.gateway_ip = rsp.gateway_ip;
				return;
			}
			gatewayInfoResult = _allDiscoverList.FirstOrDefault((GatewayInfoResult f) => f.gateway_ip == rsp.gateway_ip);
			if (gatewayInfoResult != null)
			{
				gatewayInfoResult.gateway_sn = rsp.gateway_sn;
			}
			else
			{
				_allDiscoverList.Add(rsp);
			}
		}
	}

	public void SycIsExist()
	{
		foreach (GatewayInfoRow item in GatewayCollection)
		{
			item.IsExist = _nodeCollection.Any((ViewGatewayNodeViewModel a) => a.nIP == item.Data.gateway_ip && a.nSN == item.Data.gateway_sn);
		}
	}

	private string GetUniqueIP(List<string> skipIPList, string defaultIP)
	{
		int length = defaultIP.LastIndexOf(".");
		string text = defaultIP.Substring(0, length);
		string newIP = "";
		for (int i = 11; i < 256; i++)
		{
			newIP = text + "." + i;
			if (!skipIPList.Any((string a) => a != newIP))
			{
				return newIP;
			}
		}
		return defaultIP;
	}

	private void UpdateSN(BaseDbContext db, Guid id, string sn)
	{
		scmsGateway scmsGateway2 = db.scmsGateway.FirstOrDefault((scmsGateway w) => w.Id == id);
		if (scmsGateway2 != null)
		{
			scmsGateway2.SN = sn?.Trim();
			scmsGateway2.ModifyTime = DateTime.Now;
		}
	}

	public async void SearchGateway()
	{
		if (IsBusy)
		{
			return;
		}
		string seachKey = SeachKey?.Trim();
		IsBusy = true;
		List<GatewayInfoResult> allDiscoverList = new List<GatewayInfoResult>(0);
		try
		{
			_udp.SendCMD("discover");
			await Task.Delay(2000);
			lock (_lock)
			{
				if (!string.IsNullOrEmpty(seachKey))
				{
					allDiscoverList = _allDiscoverList.Where((GatewayInfoResult w) => w.gateway_ip == seachKey || w.gateway_sn == seachKey).ToList();
				}
				else
				{
					allDiscoverList = _allDiscoverList.ToList();
				}
			}
			GatewayCollection.Clear();
			foreach (GatewayInfoResult item2 in allDiscoverList)
			{
				GatewayCollection.Add(new GatewayInfoRow
				{
					Data = item2
				});
			}
			await Task.Run(() =>
			{
				List<string> list = new List<string>();
				foreach (ViewGatewayNodeViewModel item3 in _nodeCollection)
				{
					list.Add(item3.nIP);
				}
				foreach (IGrouping<string, GatewayInfoResult> item4 in from g in allDiscoverList
					orderby g.gateway_ip
					group g by g.gateway_ip)
				{
					if (_isClosing)
					{
						return;
					}
					GatewayInfoResult gatewayInfoResult = item4.FirstOrDefault();
					if (!list.Contains(gatewayInfoResult.gateway_ip))
					{
						list.Add(gatewayInfoResult.gateway_ip);
					}
				}
				using (BaseDbContext baseDbContext = new BaseDbContext())
				{
					foreach (IGrouping<string, GatewayInfoResult> item5 in from g in allDiscoverList
						orderby g.gateway_ip
						group g by g.gateway_ip)
					{
						if (_isClosing)
						{
							return;
						}
						if (item5.Count() == 1)
						{
							GatewayInfoResult firstItem = item5.FirstOrDefault();
							ViewGatewayNodeViewModel viewGatewayNodeViewModel = _nodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nIP == firstItem.gateway_ip && f.nSN != firstItem.gateway_sn);
							if (viewGatewayNodeViewModel != null && string.IsNullOrWhiteSpace(firstItem.gateway_sn))
							{
								UpdateSN(baseDbContext, viewGatewayNodeViewModel.nId, viewGatewayNodeViewModel.nSN);
								viewGatewayNodeViewModel.nSN = firstItem.gateway_sn;
							}
						}
						else
						{
							GatewayInfoResult firstItem2 = item5.FirstOrDefault();
							ViewGatewayNodeViewModel viewGatewayNodeViewModel2 = _nodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nIP == firstItem2.gateway_ip && f.nSN != firstItem2.gateway_sn);
							if (viewGatewayNodeViewModel2 != null && string.IsNullOrWhiteSpace(firstItem2.gateway_sn))
							{
								UpdateSN(baseDbContext, viewGatewayNodeViewModel2.nId, viewGatewayNodeViewModel2.nSN);
								viewGatewayNodeViewModel2.nSN = firstItem2.gateway_sn;
							}
							foreach (GatewayInfoResult item6 in item5.Skip(1))
							{
								item6.gateway_ip = GetUniqueIP(list, item6.gateway_ip);
								list.Add(item6.gateway_ip);
							}
						}
					}
					baseDbContext.SaveChanges();
				}
				List<Tuple<ViewGatewayNodeViewModel, string>> list2 = new List<Tuple<ViewGatewayNodeViewModel, string>>();
				foreach (GatewayInfoRow item in GatewayCollection)
				{
					if (_isClosing)
					{
						return;
					}
					ViewGatewayNodeViewModel viewGatewayNodeViewModel3 = _nodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nSN == item.Data.gateway_sn && f.nIP != item.Data.gateway_ip);
					if (viewGatewayNodeViewModel3 != null)
					{
						list2.Add(new Tuple<ViewGatewayNodeViewModel, string>(viewGatewayNodeViewModel3, item.Data.gateway_ip));
					}
				}
				if (list2.Count > 0 && !_isClosing && SYCMessageBox.Show("是否更新网关节点的IP地址？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
				{
					using (BaseDbContext baseDbContext2 = new BaseDbContext())
					{
						Guid[] ids = list2.Select((Tuple<ViewGatewayNodeViewModel, string> s) => s.Item1.nId).ToArray();
						scmsGateway[] array = (from w in baseDbContext2.scmsGateway.AsNoTracking()
							where ids.Contains(w.Id)
							select w).ToArray();
						foreach (scmsGateway gateway in array)
						{
							Tuple<ViewGatewayNodeViewModel, string> tuple = list2.First((Tuple<ViewGatewayNodeViewModel, string> f) => f.Item1.nId == gateway.Id);
							gateway.ModifyTime = DateTime.Now;
							gateway.IP = tuple.Item2;
							tuple.Item1.nIP = gateway.IP;
							baseDbContext2.Entry(gateway).State = EntityState.Modified;
						}
						baseDbContext2.SaveChanges();
						StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
						{
							Mark = DebugViewModel.Mark_BatchUpdateTreeNodeName,
							Value = ids
						}, DebugViewModel.MessageChannelId);
					}
				}
			});
			SycIsExist();
		}
		catch (Exception exception)
		{
			IsBusy = false;
			SYCLog.Error("网关检索失败！", exception);
			SYCMessageBox.Show("网关检索失败！");
		}
		finally
		{
			IsBusy = false;
			if (allDiscoverList.Count < 1 && string.IsNullOrEmpty(seachKey))
			{
				EmptyText = "暂时没有在局域网内发现任何网关";
				IsSearchEmpty = true;
			}
			else if (allDiscoverList.Count < 1 && !string.IsNullOrEmpty(seachKey))
			{
				EmptyText = "在局域网内未检索到该网关信息";
				IsSearchEmpty = true;
			}
			else
			{
				IsSearchEmpty = false;
			}
		}
	}

	public void AddGateway()
	{
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = GatewayManageViewModel.Mark_NewGatewayNote
		}, GatewayManageViewModel.MessageChannelId);
	}

	public GatewayTreeItemDetail NewGatewayNote(BaseDbContext db, NodeDbContext nodeDb, GatewayInfoResult item, DateTime createTime)
	{
		if (_nodeCollection.Any((ViewGatewayNodeViewModel a) => a.nIP == item.gateway_ip))
		{
			return null;
		}
		scmsGateway gateway = new scmsGateway
		{
			Id = nodeDb.NodeId,
			FatherId = FatherId,
			Name = "节点_" + nodeDb.NodeId.ToString("N"),
			IP = item.gateway_ip,
			Port = int.Parse(ConfigurationManagerHelper.Read("SIOTHttpPort")),
			SN = item.gateway_sn,
			CreateTime = createTime,
			ModifyTime = createTime
		};
		return GatewayManageHelper.NewTreeItemDetail(db, nodeDb, gateway);
	}

	public async void Save()
	{
		SycIsExist();
		GatewayInfoRow[] selectedArr = GatewayCollection.Where((GatewayInfoRow w) => w.IsSelected && !w.IsExist).ToArray();
		if (selectedArr.Length < 1)
		{
			SYCMessageBox.Show("请选择网关！");
			return;
		}
		IsBusy = true;
		_ = _nodeCollection;
		try
		{
			List<GatewayTreeItemDetail> newList = new List<GatewayTreeItemDetail>(selectedArr.Length);
			await Task.Run(() =>
			{
				using BaseDbContext baseDbContext = new BaseDbContext();
				DateTime now = DateTime.Now;
				int num = 0;
				Guid empty = Guid.Empty;
				GatewayInfoRow[] array = selectedArr;
				foreach (GatewayInfoRow gatewayInfoRow in array)
				{
					empty = Guid.NewGuid();
					try
					{
						using NodeDbContext nodeDbContext = new NodeDbContext(empty);
						using DbContextTransaction dbContextTransaction = nodeDbContext.Database.BeginTransaction();
						using DbContextTransaction dbContextTransaction2 = baseDbContext.Database.BeginTransaction();
						GatewayTreeItemDetail gatewayTreeItemDetail = NewGatewayNote(baseDbContext, nodeDbContext, gatewayInfoRow.Data, now.AddMilliseconds(num++));
						baseDbContext.SaveChanges();
						nodeDbContext.SaveChanges();
						dbContextTransaction2.Commit();
						dbContextTransaction.Commit();
						if (gatewayTreeItemDetail != null)
						{
							newList.Add(gatewayTreeItemDetail);
						}
					}
					catch (Exception exception2)
					{
						SYCLog.Error("创建网关节点失败！", exception2);
						GatewayManageHelper.DeleteNodeDbFile(empty);
					}
				}
			});
			foreach (GatewayTreeItemDetail item in newList)
			{
				_nodeCollection.Add(item.GatewayNode);
				StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
				{
					Mark = GatewayManageViewModel.Mark_NewGatewayNoteCompleted,
					Value = item
				}, GatewayManageViewModel.MessageChannelId);
			}
			RequestClose(true);
		}
		catch (Exception exception)
		{
			IsBusy = false;
			SYCLog.Error("添加网关失败！", exception);
			SYCMessageBox.Show("添加网关失败！");
		}
		finally
		{
			IsBusy = false;
		}
	}
}
