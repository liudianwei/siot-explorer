using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BaseDataBase;
using SCMSDataBase;
using SCMSExplorer.Common;
using SCMSExplorer.DebugManagement;
using SCMSExplorer.Development.Windows;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer;

public class DebugViewModel : AutoScreen, IHandle<UpdateTabPages>, IHandle
{
	private readonly string ProjectName = "临时工程1";

	private readonly string GatewayManagementName = "网关管理";

	private List<scmsTree> m_TreeList = new List<scmsTree>();

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public Guid FatherId = Guid.NewGuid();

	private Guid _projectId = Guid.NewGuid();

	private string tempProjectPath = AppDomain.CurrentDomain.BaseDirectory + "TempProject";

	private bool _isNewProject;

	private static object _lockInitTree = new object();

	private bool _isReloadTree = true;

	private bool _refreshDeviceStatusThreadFlag = true;

	private Thread _refreshDeviceStatusThread;

	private List<TreeItemExtend> _allTreeNodeList = new List<TreeItemExtend>();

	private Thread _itemCheckedChangedThread;

	private Stack<string> task1 = new Stack<string>();

	private static object @lock = new object();

	private Dictionary<int, IComponent> _dicComponents = new Dictionary<int, IComponent>();

	private List<string> listShowTreeNodeType = new List<string> { "GatewayNode", "InnerVariable", "SystemVariableArray", "innerVariableList", "array", "variablelist" };

	public static readonly string MessageChannelId = Guid.NewGuid().ToString();

	public static readonly string Mark_UpdateTreeNote = "Mark_UpdateTreeNote";

	public static readonly string Mark_AddTreeNote = "Mark_AddTreeNote";

	public static readonly string Mark_DelDeviceTreeNote = "Mark_DelDeviceTreeNote";

	public static readonly string Mark_BatchUpdateTreeNodeName = "Mark_BatchUpdateTreeNodeName";

	public static readonly string Mark_UploadGatewayCompleted = "Mark_UploadGatewayCompleted";

	public static readonly string Mark_UpdateTreeNodeName = "Mark_UpdateTreeNodeName";

	public static string DateTimeStringFormat = "yyyy/MM/dd HH:mm:ss.fff";

	public static string InnerDeviceID = "virtualDevice";

	public static Dictionary<Guid, global::SIOTGatewayAPI.SIOTGatewayAPI> DicSIOTGatewayAPI = new Dictionary<Guid, global::SIOTGatewayAPI.SIOTGatewayAPI>();

	public static Dictionary<Guid, List<TreeItemExtend>> DicSelectedTreeNodeList = new Dictionary<Guid, List<TreeItemExtend>>();

	private int selectedPage = -1;

	private VariablesDebugViewModel uCVariablesDebugVM;

	private DebugMessageViewModel uCDebugMessageVM;

	private DateTime dt;

	public static int SelectedPageStatic { get; set; }

	public int SelectedPage
	{
		get
		{
			return selectedPage;
		}
		set
		{
			if (selectedPage != value)
			{
				selectedPage = value;
				OnPropertyChanged("SelectedPage");
				SelectedPageStatic = selectedPage;
			}
		}
	}

	public ObservableCollection<TreeItemExtend> TreeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TreeList");
			}
		}
	}

	public VariablesDebugViewModel UCVariablesDebugVM
	{
		get
		{
			return uCVariablesDebugVM;
		}
		set
		{
			if (!object.Equals(uCVariablesDebugVM, value))
			{
				uCVariablesDebugVM = value;
				OnPropertyChanged("UCVariablesDebugVM");
			}
		}
	}

	public DebugMessageViewModel UCDebugMessageVM
	{
		get
		{
			return uCDebugMessageVM;
		}
		set
		{
			if (!object.Equals(uCDebugMessageVM, value))
			{
				uCDebugMessageVM = value;
				OnPropertyChanged("UCDebugMessageVM");
			}
		}
	}

	public LogMonitorViewModel UCLogMonitorViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UCLogMonitorViewModel");
			}
		}
	}

	public DataAcquisitionViewModel UCDataAcquisitionViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UCDataAcquisitionViewModel");
			}
		}
	}

	public ControlMonitorViewModel UCControlMonitorViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UCControlMonitorViewModel");
			}
		}
	}

	public DebugViewModel(IWindowManager windowManager, IViewManager viewManager, bool isNew = false)
	{
		TreeList = new ObservableCollection<TreeItemExtend>();
		dt = DateTime.Now;
		_isNewProject = isNew;
		WindowManager = windowManager;
		ViewManager = viewManager;
		SetContextDatabaseString(isNew);
		UCVariablesDebugVM = new VariablesDebugViewModel(windowManager, viewManager)
		{
			CurrentPageIndex = 0
		};
		UCDebugMessageVM = new DebugMessageViewModel(windowManager, viewManager)
		{
			CurrentPageIndex = 1
		};
		UCLogMonitorViewModel = new LogMonitorViewModel(windowManager, viewManager)
		{
			CurrentPageIndex = 2
		};
		UCDataAcquisitionViewModel = new DataAcquisitionViewModel(windowManager, viewManager)
		{
			CurrentPageIndex = 3
		};
		UCControlMonitorViewModel = new ControlMonitorViewModel(windowManager, viewManager)
		{
			CurrentPageIndex = 4
		};
		_dicComponents.Add(UCVariablesDebugVM.CurrentPageIndex, UCVariablesDebugVM);
		_dicComponents.Add(UCDebugMessageVM.CurrentPageIndex, UCDebugMessageVM);
		_dicComponents.Add(UCLogMonitorViewModel.CurrentPageIndex, UCLogMonitorViewModel);
		_dicComponents.Add(UCDataAcquisitionViewModel.CurrentPageIndex, UCDataAcquisitionViewModel);
		_dicComponents.Add(UCControlMonitorViewModel.CurrentPageIndex, UCControlMonitorViewModel);
		LoadTreeDataBase(isReload: true);
		StartDeviceStatusThread();
		StyletEnv.Instance.EventAggregator.Subscribe(this, MessageChannelId, GatewayManageViewModel.MessageChannelId);
	}

	private void SetContextDatabaseString(bool isNew)
	{
		if (!isNew)
		{
			return;
		}
		BaseDbContext.Path = tempProjectPath;
		NodeDbContext.Path = tempProjectPath;
		ScmsDbContext.Path = tempProjectPath;
		BaseDbContext baseDb = new BaseDbContext();
		try
		{
			baseDb.scmsTree.ToList().ForEach((scmsTree f) =>
			{
				baseDb.Entry(f).State = EntityState.Deleted;
			});
			baseDb.SaveChanges();
		}
		finally
		{
			if (baseDb != null)
			{
				((IDisposable)baseDb).Dispose();
			}
		}
	}

	public void Handle(UpdateTabPages message)
	{
		if (message == null)
		{
			return;
		}
		if (message.Mark == Mark_AddTreeNote || message.Mark == Mark_UploadGatewayCompleted || message.Mark == GatewayManageViewModel.Mark_UpdateGatewayNoteCompleted || message.Mark == GatewayManageViewModel.Mark_NewGatewayNoteCompleted)
		{
			Execute.OnUIThread(() =>
			{
				InsertTempProject();
				if (_isNewProject)
				{
					AsyncDownloadTreeData();
				}
				else
				{
					AddUpdateTreeNode();
				}
			});
		}
		else if (message.Mark == Mark_UpdateTreeNodeName)
		{
			UpdateTreeNodeName((Guid)message.Value);
		}
		else if (message.Mark == Mark_BatchUpdateTreeNodeName)
		{
			if (message.Value is Guid[] array)
			{
				Guid[] array2 = array;
				foreach (Guid id in array2)
				{
					UpdateTreeNodeName(id);
				}
			}
		}
		else if (message.Mark == Mark_DelDeviceTreeNote)
		{
			TreeItemExtend treeItemExtend = _allTreeNodeList.FirstOrDefault((TreeItemExtend p) => p.ID == (Guid)message.Value);
			if (treeItemExtend != null)
			{
				DelTreeNode(treeItemExtend);
			}
		}
		else
		{
			if (!(message.Mark == GatewayManageViewModel.Mark_RemoveGatewayNodeCompleted))
			{
				return;
			}
			if (TreeList.Count != 0)
			{
				List<Guid> idList = message.Value as List<Guid>;
				TreeItem treeItem = TreeList[0].Childern.FirstOrDefault((TreeItem p) => idList.Contains(p.ID) && p.ItemType == "GatewayNode");
				if (treeItem != null)
				{
					DelTreeNode(treeItem as TreeItemExtend);
				}
			}
		}
	}

	private void UpdateTreeNodeName(Guid id)
	{
		TreeItemExtend treeItemExtend = _allTreeNodeList.FirstOrDefault((TreeItemExtend p) => p.ID == id);
		if (treeItemExtend == null)
		{
			return;
		}
		using BaseDbContext baseDbContext = new BaseDbContext();
		scmsTree scmsTree2 = baseDbContext.scmsTree.FirstOrDefault((scmsTree c) => c.nodeId == id);
		treeItemExtend.Name = InitNodeName(scmsTree2, isLoading: false);
		if (treeItemExtend.ItemType == "GatewayNode")
		{
			treeItemExtend.Tag = scmsTree2.nodeName;
		}
	}

	protected override void OnClose()
	{
		DeleteTempProject();
		lock (_lockInitTree)
		{
			DicSIOTGatewayAPI.Clear();
		}
		DicSelectedTreeNodeList.Clear();
		Task.Run(() =>
		{
			DisposeDeviceStatusThread();
			DisposeSearchThread();
			foreach (KeyValuePair<int, IComponent> dicComponent in _dicComponents)
			{
				dicComponent.Value?.Dispose();
			}
			UCDebugMessageVM = null;
			UCVariablesDebugVM = null;
			UCLogMonitorViewModel = null;
			UCDataAcquisitionViewModel = null;
			UCControlMonitorViewModel = null;
			_dicComponents.Clear();
		});
		StyletEnv.Instance.EventAggregator.Unsubscribe(this);
		base.OnClose();
	}

	private void GetDeviceStatusProcess()
	{
		while (_refreshDeviceStatusThreadFlag)
		{
			try
			{
				if (TreeList.Count == 0)
				{
					break;
				}
				List<Action> list = new List<Action>();
				foreach (TreeItemExtend siotNode in TreeList[0].Childern)
				{
					list.Add(() =>
					{
						try
						{
							Guid iD = siotNode.ID;
							global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI = null;
							GetSIOTGatewayApi(siotNode, ref gatewayAPI);
							if (gatewayAPI != null)
							{
								if (GetSiotState(gatewayAPI))
								{
									siotNode.State = ViewGatewayNodeViewModel.GatewayNode_State.Online;
									GetDeviceState(gatewayAPI, iD, siotNode.Childern.Where((TreeItem p) => p.ItemType != "InnerVariable"));
								}
								else
								{
									siotNode.State = ViewGatewayNodeViewModel.GatewayNode_State.Offline;
									siotNode.Childern.ToList().ForEach((TreeItem p) =>
									{
										(p as TreeItemExtend).State = ViewGatewayNodeViewModel.GatewayNode_State.Unknown;
									});
								}
							}
						}
						catch (Exception ex2)
						{
							SYCLog.Error("GetDeviceStatusProcess task error: " + ex2);
						}
					});
				}
				Task.WhenAll(list.Select(Task.Factory.StartNew).ToArray()).GetAwaiter().GetResult();
			}
			catch (Exception ex)
			{
				SYCLog.Error("GetDeviceStatusProcess error: " + ex);
			}
			finally
			{
				Thread.Sleep(2000);
			}
		}
	}

	private bool GetDeviceState(global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI, Guid siotNodeId, IEnumerable<TreeItem> items)
	{
		if (items.Count() == 0)
		{
			return true;
		}
		Dictionary<string, TreeItemExtend> dictionary = new Dictionary<string, TreeItemExtend>();
		foreach (TreeItemExtend item in items)
		{
			SystemVariable statusTagFromDB = GetStatusTagFromDB(siotNodeId, item.ID);
			if (statusTagFromDB != null)
			{
				dictionary.Add(statusTagFromDB.Name, item);
			}
		}
		ReadTagResults readTagResults = gatewayAPI.ReadTag(dictionary.Select((KeyValuePair<string, TreeItemExtend> p) => p.Key));
		if (readTagResults != null && (readTagResults.code != EnumCodeType.AllFailed || readTagResults.code != EnumCodeType.Other))
		{
			foreach (KeyValuePair<string, TreeItemExtend> item2 in dictionary)
			{
				if (!readTagResults.tagDatas.TryGetValue(item2.Key, out var value))
				{
					continue;
				}
				if (value != null && value.quality == EnumTagResultType.Successed)
				{
					if (value.data == "1")
					{
						item2.Value.State = ViewGatewayNodeViewModel.GatewayNode_State.Online;
					}
					else
					{
						item2.Value.State = ViewGatewayNodeViewModel.GatewayNode_State.Offline;
					}
				}
				else
				{
					item2.Value.State = ViewGatewayNodeViewModel.GatewayNode_State.Offline;
				}
			}
		}
		else
		{
			foreach (TreeItemExtend item3 in items)
			{
				item3.State = ViewGatewayNodeViewModel.GatewayNode_State.Offline;
			}
		}
		return true;
	}

	private bool GetSiotState(global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI)
	{
		try
		{
			if (gatewayAPI == null)
			{
				return false;
			}
			GatewayHeartBeatResult gatewayHeartBeatResult = gatewayAPI.HeartBeat();
			if (gatewayHeartBeatResult != null && string.Equals("heartbeat-rsp", gatewayHeartBeatResult.cmd, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private SystemVariable GetStatusTagFromDB(Guid siotNodeId, Guid deviceId)
	{
		SystemVariable systemVariable = null;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotNodeId))
		{
			scmsInnerVariable scmsInnerVariable2 = nodeDbContext.scmsInnerVariable.AsNoTracking().FirstOrDefault((scmsInnerVariable p) => p.vId == deviceId);
			if (scmsInnerVariable2 != null)
			{
				systemVariable = new SystemVariable();
				systemVariable.vId = scmsInnerVariable2.vId;
				systemVariable.Name = scmsInnerVariable2.vName;
				systemVariable.DataType = scmsInnerVariable2.vDataType;
				systemVariable.Describe = scmsInnerVariable2.vDesc;
			}
		}
		return systemVariable;
	}

	public void SearchGateway()
	{
		if (_isNewProject)
		{
			GatewayManageViewModel.StaticInstence.SetArrayId(FatherId);
		}
		SearchGatewayViewModel viewModel = new SearchGatewayViewModel(FatherId, "", GatewayManageViewModel.StaticInstence.NodeCollection);
		if (StyletEnv.Instance.WindowManager.ShowDialog(viewModel) == true)
		{
			InsertTempProject();
			if (_isNewProject)
			{
				AsyncDownloadTreeData();
			}
		}
	}

	private async void AsyncDownloadTreeData()
	{
		IsBusy = true;
		await Task.Run(() =>
		{
			if (GatewayManageViewModel.StaticInstence == null)
			{
				return;
			}
			foreach (ViewGatewayNodeViewModel item in GatewayManageViewModel.StaticInstence.NodeCollection)
			{
				try
				{
					using BaseDbContext baseDbContext = new BaseDbContext();
					using NodeDbContext nodeDbContext = new NodeDbContext(item.nId);
					using DbContextTransaction dbContextTransaction = baseDbContext.Database.BeginTransaction();
					using DbContextTransaction dbContextTransaction2 = nodeDbContext.Database.BeginTransaction();
					GatewayManageHelper.SaveConfigToDb(baseDbContext, nodeDbContext, item);
					nodeDbContext.SaveChanges();
					baseDbContext.SaveChanges();
					dbContextTransaction2.Commit();
					dbContextTransaction.Commit();
				}
				catch (Exception ex)
				{
					SYCLog.Error("AsyncDownloadTreeData error : " + ex);
				}
			}
		});
		LoadTreeDataBase(isReload: true);
		StartDeviceStatusThread();
		IsBusy = false;
	}

	public void ItemCheckedChanged(TreeItemExtend treeItem)
	{
		if (_itemCheckedChangedThread == null)
		{
			_itemCheckedChangedThread = new Thread(CheckedChanged);
			_itemCheckedChangedThread.IsBackground = true;
			_itemCheckedChangedThread.Start();
		}
		lock (@lock)
		{
			task1.Push("");
		}
		dt = DateTime.Now;
	}

	private void CheckedChanged()
	{
		while (true)
		{
			try
			{
				if (task1.Any() && (DateTime.Now - dt).TotalSeconds > 2.0)
				{
					lock (@lock)
					{
						task1.Clear();
					}
					TaskCheckedChanged();
				}
			}
			catch
			{
			}
			finally
			{
				Thread.Sleep(500);
			}
		}
	}

	private void TaskCheckedChanged()
	{
		DicSelectedTreeNodeList.Clear();
		GetCheckedDeviceNode(Guid.Empty, TreeList.FirstOrDefault());
		foreach (KeyValuePair<int, IComponent> dicComponent in _dicComponents)
		{
			dicComponent.Value.TreeNodeCheckedAll();
		}
	}

	public static List<T> GetCheckedDevicesDatas<T>(Func<string, global::SIOTGatewayAPI.SIOTGatewayAPI, List<string>, List<T>> action)
	{
		List<T> searchDebugDatas = new List<T>();
		KeyValuePair<Guid, List<TreeItemExtend>>[] array = DicSelectedTreeNodeList.ToArray();
		List<Task> list = new List<Task>();
		List<string> listDelGroup = new List<string>();
		KeyValuePair<Guid, List<TreeItemExtend>>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			KeyValuePair<Guid, List<TreeItemExtend>> keyValuePair = array2[i];
			global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI = null;
			DicSIOTGatewayAPI.TryGetValue(keyValuePair.Key, out gatewayAPI);
			if (gatewayAPI == null)
			{
				continue;
			}
			List<string> devices = new List<string>();
			foreach (TreeItemExtend item2 in keyValuePair.Value)
			{
				if (item2.ItemType == "InnerVariable")
				{
					devices.Add(InnerDeviceID);
				}
				else
				{
					devices.Add(item2.ID.ToString());
				}
				if (!item2.IsChecked.HasValue)
				{
					listDelGroup.AddRange(from l in item2.Childern.Where((TreeItem p) =>
						{
							TreeItemExtend obj = p as TreeItemExtend;
							return obj != null && obj.IsChecked == false;
						})
						select (l as TreeItemExtend)?.ID.ToString());
				}
			}
			string siotName = (keyValuePair.Value?.FirstOrDefault()?.Parent as TreeItemExtend)?.Tag;
			Task item = Task.Factory.StartNew(() =>
			{
				List<T> collection = action(siotName, gatewayAPI, devices);
				searchDebugDatas.AddRange(collection);
			});
			list.Add(item);
		}
		_ = DateTime.Now;
		Task.WhenAll(list).GetAwaiter().GetResult();
		if (typeof(IGroup).IsAssignableFrom(typeof(T)))
		{
			searchDebugDatas.RemoveAll((T p) => listDelGroup.Contains((p as IGroup).arrayId));
		}
		return searchDebugDatas;
	}

	public static List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> GetCheckedGateway()
	{
		List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> list = new List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>>();
		KeyValuePair<Guid, List<TreeItemExtend>>[] array = DicSelectedTreeNodeList.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<Guid, List<TreeItemExtend>> keyValuePair = array[i];
			global::SIOTGatewayAPI.SIOTGatewayAPI value = null;
			DicSIOTGatewayAPI.TryGetValue(keyValuePair.Key, out value);
			if (value != null)
			{
				list.Add(new Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>(value, keyValuePair.Value?.FirstOrDefault()?.Parent));
			}
		}
		return list;
	}

	public static List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> GetCheckedDevices()
	{
		List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> list = new List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>>();
		KeyValuePair<Guid, List<TreeItemExtend>>[] array = DicSelectedTreeNodeList.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<Guid, List<TreeItemExtend>> keyValuePair = array[i];
			global::SIOTGatewayAPI.SIOTGatewayAPI value = null;
			DicSIOTGatewayAPI.TryGetValue(keyValuePair.Key, out value);
			if (value == null || keyValuePair.Value == null)
			{
				continue;
			}
			foreach (TreeItemExtend item in keyValuePair.Value)
			{
				if (item.ItemType != "InnerVariable")
				{
					list.Add(new Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>(value, item));
				}
			}
		}
		return list;
	}

	public static void GetSIOTGatewayApi(TreeItemExtend treeItem, ref global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI)
	{
		if (treeItem != null)
		{
			if (treeItem.ItemType == "GatewayNode")
			{
				DicSIOTGatewayAPI.TryGetValue(treeItem.ID, out gatewayAPI);
			}
			else
			{
				GetSIOTGatewayApi(treeItem.Parent as TreeItemExtend, ref gatewayAPI);
			}
		}
	}

	public static void GetCheckedDeviceNode(Guid parenId, TreeItemExtend treeItem)
	{
		if (treeItem != null && treeItem.IsChecked == false)
		{
			return;
		}
		string itemType = treeItem.ItemType;
		if (itemType == "array" || itemType == "InnerVariable")
		{
			DicSelectedTreeNodeList[parenId].Add(treeItem);
			return;
		}
		if (parenId != Guid.Empty && !DicSelectedTreeNodeList.ContainsKey(treeItem.ID))
		{
			DicSelectedTreeNodeList.Add(treeItem.ID, new List<TreeItemExtend>());
		}
		foreach (TreeItem item in treeItem.Childern)
		{
			GetCheckedDeviceNode(treeItem.ID, item as TreeItemExtend);
		}
	}

	public void TreeView_ItemRightClick(object sender, MouseButtonEventArgs e)
	{
		if (!(VisualUpwardSeach<TreeViewItem>(e.OriginalSource as DependencyObject) is TreeViewItem treeViewItem))
		{
			return;
		}
		TreeItem treeItem = (TreeItem)treeViewItem.DataContext;
		if (treeItem != null)
		{
			treeViewItem.ContextMenu = GetItemRightContextMenu((treeItem as TreeItemExtend).State, treeItem.ItemType);
			if (treeViewItem.ContextMenu.Items.Count > 0)
			{
				treeViewItem.ContextMenu.Visibility = Visibility.Visible;
			}
			else
			{
				treeViewItem.ContextMenu.Visibility = Visibility.Collapsed;
			}
			treeViewItem.Focus();
			e.Handled = true;
		}
	}

	private static DependencyObject VisualUpwardSeach<T>(DependencyObject source)
	{
		while (source != null && source.GetType() != typeof(T))
		{
			source = VisualTreeHelper.GetParent(source);
		}
		return source;
	}

	private ContextMenu GetItemRightContextMenu(ViewGatewayNodeViewModel.GatewayNode_State state, string itemType)
	{
		ContextMenu contextMenu = new ContextMenu();
		Style style = (Style)Application.Current.Resources["ContextMenuStyle"];
		contextMenu.Style = style;
		switch (itemType)
		{
		case "ProjectName":
			contextMenu.Items.Add(MenuItemStartAll("启用所有"));
			contextMenu.Items.Add(MenuItemStopAll("停用所有"));
			if (_isNewProject)
			{
				contextMenu.Items.Add(MenuItemDelete("删除"));
			}
			break;
		case "GatewayNode":
			if (state == ViewGatewayNodeViewModel.GatewayNode_State.Online)
			{
				contextMenu.Items.Add(MenuItemStart("启用"));
				contextMenu.Items.Add(MenuItemStop("停用"));
			}
			break;
		case "array":
			switch (state)
			{
			case ViewGatewayNodeViewModel.GatewayNode_State.Offline:
				contextMenu.Items.Add(MenuItemStart("启用"));
				break;
			case ViewGatewayNodeViewModel.GatewayNode_State.Online:
				contextMenu.Items.Add(MenuItemStop("停用"));
				break;
			}
			break;
		}
		return contextMenu;
	}

	private MenuItem MenuItemStartAll(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Header = argName;
		menuItem.Click += StartAll;
		return menuItem;
	}

	private MenuItem MenuItemStopAll(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Header = argName;
		menuItem.Click += StopAll;
		return menuItem;
	}

	private MenuItem MenuItemDelete(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Header = argName;
		menuItem.Click += DeleteProject;
		return menuItem;
	}

	private MenuItem MenuItemStart(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Header = argName;
		menuItem.Click += Start;
		return menuItem;
	}

	private MenuItem MenuItemStop(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Header = argName;
		menuItem.Click += Stop;
		return menuItem;
	}

	private object MenuItem(string argName, RoutedEventHandler routedEventHandler)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Header = argName;
		menuItem.Click += routedEventHandler;
		return menuItem;
	}

	private void LogMonitor(object sender, RoutedEventArgs e)
	{
		if (sender is MenuItem { DataContext: TreeItemExtend dataContext } && UCLogMonitorViewModel != null)
		{
			SelectedPage = UCLogMonitorViewModel.CurrentPageIndex;
			UCLogMonitorViewModel.SIOTName = dataContext.Name;
			DicSIOTGatewayAPI.TryGetValue(dataContext.ID, out var value);
			UCLogMonitorViewModel.TreeNodeChecked(value);
		}
	}

	private void ControlMonitor(object sender, RoutedEventArgs e)
	{
		if (sender is MenuItem { DataContext: TreeItemExtend dataContext } && UCControlMonitorViewModel != null)
		{
			SelectedPage = UCControlMonitorViewModel.CurrentPageIndex;
			UCControlMonitorViewModel.SIOTName = dataContext.Name;
			DicSIOTGatewayAPI.TryGetValue(dataContext.ID, out var value);
			UCControlMonitorViewModel.TreeNodeChecked(value);
		}
	}

	private void DataCollect(object sender, RoutedEventArgs e)
	{
		if (sender is MenuItem { DataContext: TreeItemExtend dataContext } && UCDataAcquisitionViewModel != null)
		{
			SelectedPage = UCDataAcquisitionViewModel.CurrentPageIndex;
			DicSIOTGatewayAPI.TryGetValue(dataContext.Parent.ID, out var value);
			UCDataAcquisitionViewModel.TreeNodeChecked(value, dataContext);
		}
	}

	private void StartAll(object sender, RoutedEventArgs e)
	{
		SetDeviceConnect(sender, 1);
	}

	private void StopAll(object sender, RoutedEventArgs e)
	{
		SetDeviceConnect(sender);
	}

	private void Start(object sender, RoutedEventArgs e)
	{
		SetDeviceConnect(sender, 1);
	}

	private void Stop(object sender, RoutedEventArgs e)
	{
		SetDeviceConnect(sender);
	}

	private void SetDeviceConnect(object sender, int status = 0)
	{
		if (!(sender is MenuItem { DataContext: TreeItemExtend dataContext }))
		{
			return;
		}
		string text = null;
		switch (dataContext.ItemType)
		{
		case "ProjectName":
			foreach (TreeItemExtend item in dataContext.Childern.Where((TreeItem p) => p.ItemType != "InnerVariable"))
			{
				if (item.State == ViewGatewayNodeViewModel.GatewayNode_State.Online)
				{
					text += SetDeviceConnectFromGateway(status, item.ID, item.Childern);
				}
			}
			break;
		case "GatewayNode":
			text += SetDeviceConnectFromGateway(status, dataContext.ID, dataContext.Childern);
			break;
		case "array":
			text += SetDeviceConnectFromGateway(status, dataContext.Parent.ID, new TreeItem[1] { dataContext });
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			SYCMessageBox.Show(((status == 0) ? "停用" : "启用") + "失败");
		}
	}

	private string SetDeviceConnectFromGateway(int status, Guid iD, IEnumerable<TreeItem> deviceNodes)
	{
		string text = "";
		DicSIOTGatewayAPI.TryGetValue(iD, out var value);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (TreeItemExtend deviceNode in deviceNodes)
		{
			if ((status != 0 || deviceNode.State == ViewGatewayNodeViewModel.GatewayNode_State.Online) && deviceNode.ItemType != "InnerVariable")
			{
				dictionary.Add(deviceNode.ID.ToString(), status);
			}
		}
		try
		{
			if (dictionary.Count > 0)
			{
				ResponseDeviceConnect responseDeviceConnect = value?.SetDeviceConnect(dictionary);
				if (responseDeviceConnect != null && responseDeviceConnect.results != null)
				{
					foreach (KeyValuePair<string, int> item in responseDeviceConnect.results.Where((KeyValuePair<string, int> p) => p.Value == 1))
					{
						text += item.Key.ToString();
						text += ",";
					}
					text.TrimEnd(',');
				}
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error("停用设备失败，error：" + ex);
			SYCMessageBox.Show(((status == 0) ? "停用" : "启用") + "设备失败，" + ex.Message);
		}
		return text;
	}

	private void DeleteProject(object sender, RoutedEventArgs e)
	{
		if (SYCMessageBox.Show("确定删除该工程？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			DeleteTempProject();
		}
	}

	private void DeleteTempProject()
	{
		try
		{
			if (!_isNewProject)
			{
				return;
			}
			lock (_lockInitTree)
			{
				TreeList.Clear();
				DicSIOTGatewayAPI.Clear();
			}
			foreach (KeyValuePair<int, IComponent> dicComponent in _dicComponents)
			{
				dicComponent.Value?.Clear();
			}
			DicSelectedTreeNodeList.Clear();
			if (GatewayManageViewModel.StaticInstence != null)
			{
				GatewayManageViewModel.StaticInstence.NodeCollection.Clear();
			}
			BaseDbContext baseDb = new BaseDbContext();
			try
			{
				baseDb.scmsTree.ToList().ForEach((scmsTree f) =>
				{
					baseDb.Entry(f).State = EntityState.Deleted;
				});
				foreach (scmsGateway item in baseDb.scmsGateway.Where((scmsGateway p) => p.FatherId == FatherId))
				{
					if (item != null)
					{
						baseDb.scmsGateway.Remove(item);
					}
					GatewayManageHelper.DeleteNodeDbFile(item.Id);
				}
				baseDb.SaveChanges();
			}
			finally
			{
				if (baseDb != null)
				{
					((IDisposable)baseDb).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error("DeleteTempProject error: " + ex);
		}
	}

	private void InsertTempProject()
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		if (_isNewProject && baseDbContext.scmsTree.FirstOrDefault((scmsTree p) => p.nodeId == _projectId) == null)
		{
			scmsTree entity = new scmsTree
			{
				nodeFatherId = Guid.Empty,
				nodeId = _projectId,
				createTime = DateTime.Now,
				nodeName = ProjectName,
				nodeType = "ProjectName"
			};
			baseDbContext.scmsTree.Add(entity);
			scmsTree entity2 = new scmsTree
			{
				nodeFatherId = _projectId,
				nodeId = FatherId,
				createTime = DateTime.Now,
				nodeName = GatewayManagementName,
				nodeType = "GatewayManage"
			};
			baseDbContext.scmsTree.Add(entity2);
			baseDbContext.SaveChanges();
		}
	}

	private void LoadTreeDataBase(bool isReload)
	{
		lock (_lockInitTree)
		{
			_isReloadTree = isReload;
			LoadTreeDataBase();
		}
	}

	private void DelTreeNode(TreeItemExtend treeNode)
	{
		DisposeDeviceStatusThread();
		if (DicSIOTGatewayAPI.ContainsKey(treeNode.ID))
		{
			DicSIOTGatewayAPI.Remove(treeNode.ID);
		}
		bool flag = false;
		if (treeNode != null)
		{
			if (treeNode.IsChecked != false)
			{
				flag = true;
			}
			Execute.OnUIThread(() =>
			{
				treeNode.Parent.Childern.Remove(treeNode);
			});
		}
		if (flag)
		{
			ItemCheckedChanged(null);
		}
		StartDeviceStatusThread();
	}

	private void AddUpdateTreeNode()
	{
		DisposeDeviceStatusThread();
		LoadTreeDataBase(isReload: false);
		StartDeviceStatusThread();
	}

	private void LoadTreeDataBase()
	{
		DisposeDeviceStatusThread();
		if (_isReloadTree)
		{
			_allTreeNodeList.Clear();
		}
		DicSIOTGatewayAPI.Clear();
		TreeList.Clear();
		using BaseDbContext baseDbContext = new BaseDbContext();
		m_TreeList = baseDbContext.scmsTree.AsNoTracking().ToList();
		scmsTree item = m_TreeList.FirstOrDefault((scmsTree l) => l.nodeFatherId == Guid.Empty);
		if (item == null)
		{
			return;
		}
		scmsTree scmsTree2 = m_TreeList.FirstOrDefault((scmsTree l) => l.nodeFatherId == item.nodeId);
		TreeItemExtend tt = new TreeItemExtend
		{
			ID = item.nodeId,
			Name = item.nodeName,
			ItemType = item.nodeType,
			IsShowCheckedControl = false,
			IsShowIcon = true,
			Childern = new ObservableCollection<TreeItem>()
		};
		if (_isReloadTree)
		{
			_allTreeNodeList.Add(tt);
		}
		else
		{
			TreeItemExtend treeItemExtend = _allTreeNodeList.FirstOrDefault((TreeItemExtend p) => p.ID == tt.ID);
			if (treeItemExtend != null)
			{
				tt.IsChecked = treeItemExtend.IsChecked;
			}
			else
			{
				_allTreeNodeList.Add(tt);
				tt.IsChecked = false;
			}
		}
		TreeList.Add(tt);
		LoadTreeDataBase(tt, scmsTree2.nodeId, scmsTree2.nodeType);
	}

	private void StartDeviceStatusThread()
	{
		_refreshDeviceStatusThreadFlag = true;
		_refreshDeviceStatusThread = new Thread(GetDeviceStatusProcess);
		_refreshDeviceStatusThread.IsBackground = true;
		_refreshDeviceStatusThread?.Start();
	}

	private void DisposeDeviceStatusThread()
	{
		if (_refreshDeviceStatusThread == null)
		{
			return;
		}
		try
		{
			_refreshDeviceStatusThreadFlag = false;
			_refreshDeviceStatusThread.Abort();
		}
		catch
		{
		}
		finally
		{
			_refreshDeviceStatusThread = null;
		}
	}

	private void DisposeSearchThread()
	{
		try
		{
			_itemCheckedChangedThread?.Abort();
		}
		catch
		{
		}
		finally
		{
			_itemCheckedChangedThread = null;
		}
	}

	private void LoadTreeDataBase(TreeItemExtend argTreeItem, Guid parentId, string parentNodeType)
	{
		List<scmsTree> list = new List<scmsTree>();
		list = ((!(parentNodeType == "GatewayNode")) ? (from l in m_TreeList
			where l.nodeFatherId == parentId
			orderby l.createTime
			select l).ToList() : (from l in m_TreeList
			where l.nodeFatherId == parentId && l.nodeType == "Default" && l.nodeName == "变量管理"
			orderby l.createTime
			select l).ToList());
		foreach (scmsTree item in list)
		{
			if (listShowTreeNodeType.FirstOrDefault((string p) => p == item.nodeType) == null)
			{
				LoadTreeDataBase(argTreeItem, item.nodeId, item.nodeType);
			}
			else
			{
				LoadRealTreeData(argTreeItem, item);
			}
		}
	}

	private void LoadRealTreeData(TreeItemExtend argTreeItem, scmsTree item)
	{
		TreeItemExtend tt = new TreeItemExtend
		{
			ID = item.nodeId,
			Name = item.nodeName,
			Tag = item.nodeName,
			ItemType = item.nodeType,
			Parent = argTreeItem,
			IsShowCheckedControl = (item.nodeType != "GatewayNode"),
			IsShowStatusControl = (item.nodeType == "GatewayNode" || item.nodeType == "array"),
			IsSingle = (item.nodeType == "array"),
			Childern = new ObservableCollection<TreeItem>()
		};
		switch (item.nodeType)
		{
		case "GatewayNode":
			tt.Name = InitNodeName(item);
			break;
		case "array":
			FindSiotNodeId(tt);
			break;
		case "variablelist":
		case "SystemVariableArray":
		case "innerVariableList":
			FindSiotNodeId(tt);
			break;
		}
		if (_isReloadTree)
		{
			_allTreeNodeList.Add(tt);
		}
		else
		{
			TreeItemExtend treeItemExtend = _allTreeNodeList.FirstOrDefault((TreeItemExtend p) => p.ID == tt.ID);
			if (treeItemExtend != null)
			{
				tt.IsChecked = treeItemExtend.IsChecked;
			}
			else
			{
				_allTreeNodeList.Add(tt);
				tt.IsChecked = false;
			}
		}
		argTreeItem.Childern.Add(tt);
		LoadTreeDataBase(tt, tt.ID, item.nodeType);
	}

	private string InitNodeName(scmsTree node, bool isLoading = true)
	{
		if (node.nodeType == "GatewayNode")
		{
			using (BaseDbContext baseDbContext = new BaseDbContext())
			{
				scmsGateway scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway f) => f.Id == node.nodeId);
				if (scmsGateway2 != null)
				{
					if (isLoading)
					{
						DicSIOTGatewayAPI.Add(scmsGateway2.Id, new global::SIOTGatewayAPI.SIOTGatewayAPI(scmsGateway2.IP, scmsGateway2.Port));
					}
					else if (DicSIOTGatewayAPI.ContainsKey(scmsGateway2.Id))
					{
						DicSIOTGatewayAPI[scmsGateway2.Id] = new global::SIOTGatewayAPI.SIOTGatewayAPI(scmsGateway2.IP, scmsGateway2.Port);
					}
				}
				return node.nodeName + "(" + scmsGateway2?.IP + ")";
			}
		}
		return node.nodeName;
	}

	private Guid FindSiotNodeId(TreeItem treeItem)
	{
		if (treeItem.ItemType == "GatewayNode")
		{
			return treeItem.ID;
		}
		return FindSiotNodeId(treeItem.Parent as TreeItemExtend);
	}

	private void ChangedTreeChecked()
	{
		if (selectedPage > 1)
		{
			foreach (TreeItemExtend allTreeNode in _allTreeNodeList)
			{
				allTreeNode.IsShowCheckedControl = false;
			}
			return;
		}
		foreach (TreeItemExtend allTreeNode2 in _allTreeNodeList)
		{
			if (allTreeNode2.ItemType != "GatewayNode" && allTreeNode2.ItemType != "ProjectName")
			{
				allTreeNode2.IsShowCheckedControl = true;
			}
		}
	}
}
