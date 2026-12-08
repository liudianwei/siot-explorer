using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Xml;
using BaseDataBase;
using Microsoft.Win32;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ProtocalManagement;
using SCMSDataBase;
using SCMSExplorer.Common;
using SCMSExplorer.Development;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorer.Pages.Puppages.Inteface;
using SCMSExplorer.Pages.TabPages;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.AuthManager;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Pages;

public class ShellViewModel : Stylet.Screen, IHandle<UpdateTabPages>, IHandle
{
	public static bool EncryptedStatus = true;

	private DispatcherTimer m_timer = new DispatcherTimer();

	public static string server = ConfigurationManagerHelper.Read("MySQLServer");

	public static string userid = ConfigurationManagerHelper.Read("MySQLUserID");

	public static string pwd = ConfigurationManagerHelper.Read("MySQLPassword");

	public static string port = ConfigurationManagerHelper.Read("MySQLPort");

	public static string mysqldumpPath;

	public static string mysqldumpFileName = "scms";

	public static string currentVersion = ConfigurationManagerHelper.Read("Version");

	private Window MainWindow;

	public System.Windows.Controls.TreeView treeView;

	private TreeItem m_currentTreeItem;

	private ObservableCollection<TabItem> m_tabItemList;

	private int m_tabItemSelectedIndex;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private const string InnerVariableMark = "UpdateInnerVariable";

	private const string IOVariableMark = "UpdateIOVariable";

	private const string AlarmVariableMark = "UpdateAlarmVariable";

	private const string SystemVariableMark = "UpdateSystemVariable";

	public List<string> UnauthorizedTreeMenus;

	public string HistoryDocPath;

	public static readonly string SCMSAppConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\SYC.SCMS.Host.exe.config";

	public static readonly string SIOTAppConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SIOT\\Local.conf";

	public static readonly string SCMSEXEPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\SYC.SCMS.Host.exe";

	internal static readonly string TDPath = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\nginx.exe";

	internal static readonly string WebServicePath = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\html\\Page";

	internal static readonly string WebApiPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMSConsoleWebApiMySql\\SCMSConsoleWebApiMySql.exe";

	internal static readonly string AppWebApiPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMSConsoleWebApiMySql\\SCMSConsoleWebApiMySql.app.exe";

	internal static readonly string WebApiAppConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMSConsoleWebApiMySql\\SCMSConsoleWebApiMySql.exe.config";

	internal static readonly string AppWebApiAppConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMSConsoleWebApiMySql\\SCMSConsoleWebApiMySql.app.exe.config";

	internal static readonly string AppApiPath = AppDomain.CurrentDomain.BaseDirectory + "..\\AppService\\AppService.exe";

	internal static readonly string AppApiConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\AppService\\appsetting.json";

	internal static readonly string WebServiceConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\conf\\nginx.conf";

	private static GatewayManageViewModel _gatewayManageViewModel = new GatewayManageViewModel();

	private DebugViewModel debugViewModel;

	private bool _isProjectStarting;

	private List<scmsTree> m_TreeList;

	public static string ProjectName { get; set; }

	public static ObservableCollection<TreeItem> TreeList { get; set; } = new ObservableCollection<TreeItem>();

	public static string ProjectPath { get; set; }

	public string ProjectPath_ToolTip
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ProjectPath_ToolTip");
			}
		}
	}

	public TreeItem CurrentTreeItem
	{
		get
		{
			return m_currentTreeItem;
		}
		set
		{
			if (!object.Equals(m_currentTreeItem, value))
			{
				m_currentTreeItem = value;
				OnPropertyChanged("CurrentTreeItem");
			}
		}
	}

	public ObservableCollection<TabItem> TabItemList
	{
		get
		{
			return m_tabItemList;
		}
		set
		{
			if (m_tabItemList != value)
			{
				m_tabItemList = value;
			}
			OnPropertyChanged("TabItemList");
		}
	}

	public int TabItemSelectedIndex
	{
		get
		{
			return m_tabItemSelectedIndex;
		}
		set
		{
			if (m_tabItemSelectedIndex != value)
			{
				m_tabItemSelectedIndex = value;
				OnPropertyChanged("TabItemSelectedIndex");
			}
		}
	}

	public static DevelopmentViewModel DevelopmentViewModel { get; set; }

	public static DevelopmentView DevelopmentView { get; set; }

	public static BoardManageViewModel BoardManageViewModel { get; set; }

	public static BoardManageView BoardManageView { get; set; }

	public ObservableCollection<HistoryItem> HistoryItemsSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HistoryItemsSource");
			}
		}
	}

	public HistoryItem HistorySelectedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HistorySelectedItem");
			}
		}
	}

	public ObservableCollection<HistoryItem> HistoryItemsSource_Top
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HistoryItemsSource_Top");
			}
		}
	}

	public HistoryItem HistorySelectedItem_Top
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HistorySelectedItem_Top");
			}
		}
	}

	public Visibility HistoryVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HistoryVisibility");
			}
		}
	}

	public Visibility LoadGridVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("LoadGridVisibility");
			}
		}
	}

	public Visibility WebPublicVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("WebPublicVisibility");
			}
		}
	}

	public Visibility AppPublicVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AppPublicVisibility");
			}
		}
	}

	private string LogoPath { get; }

	public bool HistoryPopupIsOpen
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HistoryPopupIsOpen");
			}
		}
	}

	public BitmapImage image
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("image");
			}
		}
	}

	public ShellViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator)
	{
		ProjectPath_ToolTip = string.Empty;
		m_tabItemList = new ObservableCollection<TabItem>();
		m_tabItemSelectedIndex = -1;
		HistoryItemsSource = new ObservableCollection<HistoryItem>();
		HistoryItemsSource_Top = new ObservableCollection<HistoryItem>();
		LoadGridVisibility = Visibility.Collapsed;
		WebPublicVisibility = Visibility.Collapsed;
		AppPublicVisibility = Visibility.Collapsed;
		HistoryDocPath = AppDomain.CurrentDomain.BaseDirectory + "History\\HistoryRecord.xml";
		LogoPath = AppDomain.CurrentDomain.BaseDirectory + "Logo\\";
		image = new BitmapImage(new Uri("pack://application:,,,/Image/LeftMenu/SetRunningProject_Grey.png"));
		m_TreeList = new List<scmsTree>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		Thread.CurrentThread.CurrentCulture = new CultureInfo("zh-CN");
		Thread.CurrentThread.CurrentCulture = (CultureInfo)Thread.CurrentThread.CurrentCulture.Clone();
		Thread.CurrentThread.CurrentCulture.DateTimeFormat.LongDatePattern = "yyyy-MM-dd HH:mm:ss";
		LoadHistory();
		StyletEnv.Instance.EventAggregator.Subscribe(this, GatewayManageViewModel.MessageChannelId);
	}

	public ShellViewModel()
	{
		ProjectPath_ToolTip = string.Empty;
		m_tabItemList = new ObservableCollection<TabItem>();
		m_tabItemSelectedIndex = -1;
		HistoryItemsSource = new ObservableCollection<HistoryItem>();
		HistoryItemsSource_Top = new ObservableCollection<HistoryItem>();
		LoadGridVisibility = Visibility.Collapsed;
		WebPublicVisibility = Visibility.Collapsed;
		AppPublicVisibility = Visibility.Collapsed;
		HistoryDocPath = AppDomain.CurrentDomain.BaseDirectory + "History\\HistoryRecord.xml";
		LogoPath = AppDomain.CurrentDomain.BaseDirectory + "Logo\\";
		image = new BitmapImage(new Uri("pack://application:,,,/Image/LeftMenu/SetRunningProject_Grey.png"));
		m_TreeList = new List<scmsTree>();
	}

	~ShellViewModel()
	{
		if (m_timer != null)
		{
			m_timer.Stop();
		}
	}

	private void GetAllChildScmsTree(scmsTree tree, List<scmsTree> list)
	{
		if (tree == null)
		{
			return;
		}
		list.Add(tree);
		foreach (scmsTree item in m_TreeList.Where((scmsTree w) => w.nodeFatherId == tree.nodeId))
		{
			GetAllChildScmsTree(item, list);
		}
	}

	private void OnNewGatewayNode(UpdateTabPages message, int insertIndex = -1)
	{
		GatewayTreeItemDetail detail = message.Value as GatewayTreeItemDetail;
		if (detail == null)
		{
			return;
		}
		m_TreeList.AddRange(detail.TreeList);
		scmsTree scmsTree2 = m_TreeList.First((scmsTree f) => f.nodeId == detail.Gateway.Id);
		TreeItem treeItem = new TreeItem
		{
			ID = scmsTree2.nodeId,
			ItemExpand = true,
			Name = scmsTree2.nodeName,
			ItemType = scmsTree2.nodeType,
			Parent = _gatewayManageViewModel.TreeItem
		};
		if (insertIndex > -1)
		{
			_gatewayManageViewModel.TreeItem.Childern.Insert(insertIndex, treeItem);
		}
		else
		{
			_gatewayManageViewModel.TreeItem.Childern.Add(treeItem);
		}
		LoadTreeDataBase(treeItem);
		foreach (TreeItem item in _gatewayManageViewModel.TreeItem.Childern)
		{
			item.Refresh = !item.Refresh;
		}
	}

	private void OnUpdateGatewayNode(UpdateTabPages message)
	{
		GatewayTreeItemDetail detail = message.Value as GatewayTreeItemDetail;
		if (detail == null)
		{
			return;
		}
		int insertIndex = -1;
		if (_gatewayManageViewModel.TreeItem.Childern != null)
		{
			TreeItem treeItem = _gatewayManageViewModel.TreeItem.Childern.FirstOrDefault((TreeItem f) => f.ID == detail.Gateway.Id);
			if (treeItem != null)
			{
				insertIndex = _gatewayManageViewModel.TreeItem.Childern.IndexOf(treeItem);
				_gatewayManageViewModel.TreeItem.Childern.Remove(treeItem);
				scmsTree scmsTree2 = m_TreeList.FirstOrDefault((scmsTree f) => f.nodeId == treeItem.ID);
				if (scmsTree2 != null)
				{
					List<scmsTree> list = new List<scmsTree>();
					GetAllChildScmsTree(scmsTree2, list);
					foreach (scmsTree item in list)
					{
						RemoveTabItem(item.nodeId.ToString());
						m_TreeList.Remove(item);
					}
				}
			}
		}
		OnNewGatewayNode(message, insertIndex);
		foreach (TreeItem item2 in _gatewayManageViewModel.TreeItem.Childern)
		{
			item2.Refresh = !item2.Refresh;
		}
	}

	private void HandGatewayNodeMenClick(object sender, RoutedEventArgs e)
	{
		string text = (sender as System.Windows.Controls.MenuItem).Header?.ToString();
		if (text == "删除")
		{
			StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
			{
				Mark = GatewayManageViewModel.Mark_RemoveGatewayNode,
				Value = CurrentTreeItem.ID
			}, GatewayManageViewModel.MessageChannelId);
		}
		else if (text == "导出配置")
		{
			StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
			{
				Mark = GatewayManageViewModel.Mark_ExportGatewayConfig,
				Value = CurrentTreeItem.ID
			}, GatewayManageViewModel.MessageChannelId);
		}
	}

	public void InitTreeCreate(string projectname)
	{
		TreeList.Clear();
		ObservableCollection<TreeItem> observableCollection = new ObservableCollection<TreeItem>();
		ObservableCollection<TreeItem> observableCollection2 = new ObservableCollection<TreeItem>();
		new ObservableCollection<TreeItem>();
		new ObservableCollection<TreeItem>();
		ObservableCollection<TreeItem> childern = new ObservableCollection<TreeItem>();
		new ObservableCollection<TreeItem>();
		ProjectName = projectname;
		TreeList.Add(new TreeItem
		{
			ID = Guid.NewGuid(),
			Name = projectname,
			ItemType = "ProjectName",
			Childern = observableCollection
		});
		GatewayManageViewModel gatewayManageViewModel = _gatewayManageViewModel;
		TreeItem treeItem = new TreeItem
		{
			ID = Guid.NewGuid(),
			Name = "网关管理",
			ItemType = "GatewayManage",
			Childern = new ObservableCollection<TreeItem>()
		};
		TreeItem item = treeItem;
		gatewayManageViewModel.TreeItem = treeItem;
		observableCollection.Add(item);
		observableCollection2.Add(new TreeItem
		{
			ID = Guid.NewGuid(),
			Name = "内部变量",
			ItemType = "InnerVariable",
			Childern = childern
		});
		observableCollection2.Add(new TreeItem
		{
			ID = Guid.NewGuid(),
			Name = "IO变量",
			ItemType = "protocal",
			Childern = new ObservableCollection<TreeItem>()
		});
	}

	public void TreeView_Loaded(object sender, RoutedEventArgs e)
	{
		treeView = sender as System.Windows.Controls.TreeView;
	}

	public void SetRunningProject()
	{
		try
		{
			SetRunningProject_Fun();
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("设置运行项目失败！");
			SYCLog.Error("设置当前项目为运行项目出现异常(SetRunningProject())", exception);
		}
	}

	public bool SetRunningProject_Fun()
	{
		if (TreeList == null || TreeList.Count == 0)
		{
			SYCMessageBox.Show("请先新建或打开一个工程");
			return false;
		}
		if (!File.Exists(SIOTAppConfigPath))
		{
			SYCMessageBox.Show("设置运行项目失败，对应SCMS项目的Local.conf文件不存在！");
			return false;
		}
		if (!File.Exists(SCMSAppConfigPath))
		{
			SYCMessageBox.Show("设置运行项目失败，对应SCMS项目的SYC.SCMS.Host.exe.config文件不存在！");
			return false;
		}
		SetRunningProject_SetSIOTConf();
		SetRunningProject_SetXml(SCMSAppConfigPath);
		image = new BitmapImage(new Uri("pack://application:,,,/Image/LeftMenu/SetRunningProject_Yellow.png"));
		return true;
	}

	public void SetRunningProject_SetXml(string string_Path)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			XmlReader xmlReader = XmlReader.Create(string_Path, xmlReaderSettings);
			xmlDocument.Load(xmlReader);
			foreach (XmlElement childNode in xmlDocument.SelectSingleNode("configuration").SelectSingleNode("appSettings").ChildNodes)
			{
				if (childNode.GetAttribute("key") == "ProjectPath")
				{
					childNode.SetAttribute("value", ProjectPath_ToolTip.Replace("__", "_"));
					break;
				}
			}
			xmlReader.Close();
			xmlDocument.Save(string_Path);
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("配置运行项目失败！");
			SYCLog.Error("设置当前项目为运行项目出现异常(SetRunningProject_SetXml())", exception);
		}
	}

	private void SetRunningProject_SetSIOTConf()
	{
		try
		{
			string[] array = File.ReadAllLines(SIOTAppConfigPath, Encoding.UTF8);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].TrimStart().StartsWith("PROJECT_PATH"))
				{
					string text = ProjectPath_ToolTip.Replace("__", "_").Replace("\\", "/");
					array[i] = "PROJECT_PATH = " + text;
					break;
				}
			}
			File.WriteAllLines(SIOTAppConfigPath, array, Encoding.UTF8);
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("配置运行项目失败！");
			SYCLog.Error("设置当前项目为运行项目出现异常(SetRunningProject_SetSIOTConf())", exception);
		}
	}

	public void ChangeImage()
	{
		try
		{
			if (JudgeNowIsRun() == 1)
			{
				image = new BitmapImage(new Uri("pack://application:,,,/Image/LeftMenu/SetRunningProject_Yellow.png"));
			}
			else
			{
				image = new BitmapImage(new Uri("pack://application:,,,/Image/LeftMenu/SetRunningProject_Grey.png"));
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("根据当前项目是否是配置的运行项目来改变图片颜色出现异常(ChangeImage())", exception);
		}
	}

	public int JudgeNowIsRun()
	{
		int int_flag = 0;
		if (!File.Exists(SCMSAppConfigPath))
		{
			SYCLog.Error("未找到对应SCMS项目的SYC.SCMS.Host.exe.config文件，不可设置运行项目！");
			return -1;
		}
		return ChangeImage_ReadXml(SCMSAppConfigPath, int_flag);
	}

	public int ChangeImage_ReadXml(string string_Path, int int_flag)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReader xmlReader = XmlReader.Create(string_Path, new XmlReaderSettings
			{
				IgnoreComments = true
			});
			xmlDocument.Load(xmlReader);
			foreach (XmlElement childNode in xmlDocument.SelectSingleNode("configuration").SelectSingleNode("appSettings").ChildNodes)
			{
				if (childNode.GetAttribute("key") == "ProjectPath")
				{
					if (childNode.GetAttribute("value") == ProjectPath_ToolTip.Replace("__", "_"))
					{
						int_flag++;
					}
					break;
				}
			}
			xmlReader.Close();
			return int_flag;
		}
		catch (Exception exception)
		{
			SYCLog.Error("根据当前项目是否是配置的运行项目来改变图片颜色出现异常(ChangeImage_ReadXml(" + string_Path + ", " + int_flag + ")):", exception);
			return 0;
		}
	}

	public List<HistoryItem> SelectXMLHistory()
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(HistoryDocPath);
			XmlNodeList elementsByTagName = xmlDocument.DocumentElement.GetElementsByTagName("History");
			List<HistoryItem> list = new List<HistoryItem>();
			foreach (XmlElement item in elementsByTagName)
			{
				list.Add(new HistoryItem
				{
					Name = item.GetAttribute("HistoryName"),
					Path = item.GetAttribute("HistoryPath")
				});
			}
			return list;
		}
		catch (Exception exception)
		{
			SYCLog.Error("查找xml里面所有历史记录出现异常(SelectXMLHistory())", exception);
			return null;
		}
	}

	public void LoadHistory()
	{
		HistoryItemsSource.Clear();
		HistoryItemsSource_Top.Clear();
		List<HistoryItem> list = SelectXMLHistory();
		if (list != null)
		{
			for (int num = list.Count(); num > 0; num--)
			{
				HistoryItemsSource.Add(list[num - 1]);
				HistoryItemsSource_Top.Add(list[num - 1]);
			}
		}
	}

	public bool IfDirectoryExistsRemove(HistoryItem HistorySelectedItem)
	{
		string path = HistorySelectedItem.Path;
		string path2 = HistorySelectedItem.Path + "\\scms.ini";
		if (!Directory.Exists(path) || !File.Exists(path2))
		{
			if (SYCMessageBox.Show("未能打开<" + HistorySelectedItem.Name + ">项目,是否从历史记录列表中移除对它的引用？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(HistoryDocPath);
				XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
				foreach (XmlNode childNode in xmlDocument.SelectSingleNode("root").ChildNodes)
				{
					if (((XmlElement)childNode).GetAttribute("HistoryPath") == HistorySelectedItem.Path)
					{
						xmlNode.RemoveChild(childNode);
					}
				}
				xmlDocument.Save(HistoryDocPath);
				HistoryItemsSource.Remove(HistorySelectedItem);
				HistoryItemsSource_Top.Remove(HistorySelectedItem);
			}
			return false;
		}
		return true;
	}

	public void AddHistory(HistoryItem HistorySelectedItem)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(HistoryDocPath);
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
			foreach (XmlElement childNode in xmlDocument.SelectSingleNode("root").ChildNodes)
			{
				if (childNode.GetAttribute("HistoryPath") == HistorySelectedItem.Path)
				{
					xmlNode.RemoveChild(childNode);
				}
			}
			XmlElement xmlElement2 = xmlDocument.CreateElement("History");
			xmlElement2.SetAttribute("HistoryName", HistorySelectedItem.Name);
			xmlElement2.SetAttribute("HistoryPath", HistorySelectedItem.Path);
			documentElement.AppendChild(xmlElement2);
			xmlDocument.Save(HistoryDocPath);
		}
		catch (Exception exception)
		{
			SYCLog.Error("xml文件新增历史记录出现异常(AddHistory())", exception);
		}
	}

	public void OpenOpject(HistoryItem HistorySelectedItem)
	{
		debugViewModel?.RequestClose();
		CloseAllTabItem();
		IniFile iniFile = new IniFile(HistorySelectedItem.Path + "\\scms.ini");
		string text = iniFile.IniReadValue("scms", "serialnumber");
		ProjectPath = HistorySelectedItem.Path;
		ProjectName = HistorySelectedItem.Name;
		ProjectPath_ToolTip = ProjectPath.Replace("_", "__");
		ConfigurationManagerHelper.Write("ProjectPath", HistorySelectedItem.Path);
		SetContextDatabaseString(HistorySelectedItem.Path);
		LogSerialNumberDiff(text, Auth.SerialNumber);
		if (Auth.SerialNumber != text)
		{
			UpdateProjectSerialNumber(iniFile);
		}
		LoadTreeDataBase();
		HistoryVisibility = Visibility.Collapsed;
		image = new BitmapImage(new Uri("pack://application:,,,/Image/LeftMenu/SetRunningProject_Grey.png"));
		JudgingPlugins();
	}

	private void LogSerialNumberDiff(string originalSerialNumber, string serialNumber)
	{
		if (originalSerialNumber != serialNumber)
		{
			SYCLog.Info("读取到的序列号与配置文件不相同，执行更新远程运维id，配置文件值：" + originalSerialNumber + "，本机值：" + serialNumber);
		}
		else
		{
			SYCLog.Info("读取到的序列号与配置文件相同，配置文件值：" + originalSerialNumber + "，本机值：" + serialNumber);
		}
	}

	private void UpdateProjectSerialNumber(IniFile ini)
	{
		ini?.IniWriteValue("scms", "serialnumber", Auth.SerialNumber);
		List<Guid> siotIDS = GetSiotIDS();
		if (siotIDS != null && siotIDS.Count > 0)
		{
			UpdateRemoteID(siotIDS);
			UpdateMqttClientID(siotIDS);
		}
	}

	public static List<Guid> GetSiotIDS()
	{
		try
		{
			using BaseDbContext baseDbContext = new BaseDbContext();
			return (from l in baseDbContext.scmsGateway.AsNoTracking()
				select l.Id).Distinct().ToList();
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取所有siotid出错", exception);
		}
		return null;
	}

	private void UpdateRemoteID(List<Guid> siotIDs)
	{
		foreach (Guid siotID in siotIDs)
		{
			try
			{
				using NodeDbContext nodeDbContext = new NodeDbContext(siotID);
				string text = Guid.NewGuid().ToString().ToLower();
				string sql = "UPDATE scmsRemote SET nodeid='" + text + "' limit 1";
				nodeDbContext.Database.ExecuteSqlCommand(sql);
			}
			catch (Exception exception)
			{
				Guid guid = siotID;
				SYCLog.Error("更新远程运维id出错，siotid：" + guid.ToString(), exception);
			}
		}
	}

	private void UpdateMqttClientID(List<Guid> siotIDs)
	{
		foreach (Guid siotID in siotIDs)
		{
			try
			{
				using NodeDbContext nodeDbContext = new NodeDbContext(siotID);
				scmsMqtt scmsMqtt2 = nodeDbContext.scmsMqtt.SingleOrDefault();
				if (scmsMqtt2 != null)
				{
					string clientId = $"siot_{Guid.NewGuid()}";
					scmsMqtt2.ClientId = clientId;
					nodeDbContext.SaveChanges();
				}
			}
			catch (Exception exception)
			{
				Guid guid = siotID;
				SYCLog.Error("更新mqtt clientID出错，siotid：" + guid.ToString(), exception);
			}
		}
	}

	public void ItemMouseDown()
	{
		if (HistorySelectedItem != null && IfDirectoryExistsRemove(HistorySelectedItem))
		{
			AddHistory(HistorySelectedItem);
			OpenOpject(HistorySelectedItem);
			JudgeCopyLogo(ProjectPath, LogoPath);
			ChangeImage();
		}
	}

	public void ItemMouseDown_Top()
	{
		if (HistorySelectedItem_Top != null)
		{
			if (DevelopmentViewModel != null && DevelopmentViewModel.TabItemList != null && DevelopmentViewModel.TabItemList.Count > 0)
			{
				SYCMessageBox.Show($"请关闭编辑器中的界面后进行操作！");
				HistorySelectedItem_Top = null;
			}
			else if (IfDirectoryExistsRemove(HistorySelectedItem_Top))
			{
				AddHistory(HistorySelectedItem_Top);
				OpenOpject(HistorySelectedItem_Top);
				JudgeCopyLogo(ProjectPath, LogoPath);
				ChangeImage();
				HistoryPopupIsOpen = false;
			}
		}
	}

	public void BackupDatabase()
	{
	}

	private bool RestoreDatabase(string argProjectPath, bool argIsCheckRestore = false)
	{
		return true;
	}

	public void RestoreDatabase()
	{
		string text = ProjectPath + "\\DatabaseBackup\\";
		if (string.IsNullOrEmpty(ProjectName))
		{
			SYCMessageBox.Show("请先打开要还原数据库的工程！");
		}
		else if (!File.Exists(text + mysqldumpFileName + ".sql"))
		{
			SYCMessageBox.Show($"<{ProjectName}>工程不存在备份数据库文件，无法进行还原操作！");
		}
		else
		{
			if (SYCMessageBox.Show(string.Format("主机<{1}>已存在<{0}>工程数据库文件，是否覆盖还原？", ProjectName, server), "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				if (RestoreDatabase(ProjectPath))
				{
					TreeList.Clear();
					LoadTreeDataBase();
					SYCMessageBox.Show($"还原<{ProjectName}>工程数据库成功！");
				}
				else
				{
					SYCMessageBox.Show($"还原<{ProjectName}>工程数据库失败！");
				}
			}
			catch (Exception ex)
			{
				SYCMessageBox.Show($"还原<{ProjectName}>工程数据库失败！");
				SYCLog.ErrorFormatted("还原<{0}>工程数据库失败！\r\n{1}", ProjectName, ex.ToString());
			}
		}
	}

	public void WebPublicSetting()
	{
		if (string.IsNullOrEmpty(ProjectName))
		{
			SYCMessageBox.Show("请先打开要发布的工程！");
			return;
		}
		WebPublicSettingViewModel viewModel = new WebPublicSettingViewModel(WindowManager, ViewManager, ProjectPath, WebServicePath, WebServiceConfigPath, WebApiAppConfigPath);
		if (WindowManager.ShowDialog(viewModel) == true)
		{
			StartWebApiServer();
			StartTDServer();
			WebPublicServerViewModel viewModel2 = new WebPublicServerViewModel(WindowManager, ViewManager, WebServiceConfigPath, WebApiAppConfigPath);
			WindowManager.ShowDialog(viewModel2);
		}
	}

	private void ShowGatewayManageView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			if (_gatewayManageViewModel.View == null)
			{
				GatewayManageView view = new GatewayManageView();
				ViewManager.BindViewToModel(view, _gatewayManageViewModel);
			}
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = _gatewayManageViewModel.View;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowViewManageView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			ViewManageViewModel viewModel = new ViewManageViewModel(WindowManager, ViewManager, EventAggregator);
			ViewManageView viewManageView = new ViewManageView();
			ViewManager.BindViewToModel(viewManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = viewManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowLanguageManageView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			LanguageManageViewModel viewModel = new LanguageManageViewModel();
			LanguageManageView languageManageView = new LanguageManageView();
			ViewManager.BindViewToModel(languageManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = languageManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowMenuManageView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			MenuManageViewModel viewModel = new MenuManageViewModel();
			MenuManageView menuManageView = new MenuManageView();
			ViewManager.BindViewToModel(menuManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = menuManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowDataManageView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			DataManageViewModel viewModel = new DataManageViewModel(WindowManager, ViewManager);
			DataManageView dataManageView = new DataManageView();
			ViewManager.BindViewToModel(dataManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = dataManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowBoardManageManageView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			BoardManageViewModel = new BoardManageViewModel(WindowManager, ViewManager, ProjectPath);
			BoardManageView = new BoardManageView();
			ViewManager.BindViewToModel(BoardManageView, BoardManageViewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = BoardManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
		if (BoardManageView != null)
		{
			BoardManageViewModel.LoadViewList();
			BoardManageViewModel.InitDataGrid();
		}
	}

	private void ShowLogoReplaceView(int int_Falg)
	{
		LogoReplaceViewModel viewModel = new LogoReplaceViewModel(WindowManager, ViewManager, EventAggregator, int_Falg, ProjectPath);
		WindowManager.ShowDialog(viewModel);
	}

	private void ShowInfoConfigurationView()
	{
		InfoConfigurationViewModel viewModel = new InfoConfigurationViewModel(WindowManager, ViewManager, EventAggregator, ProjectPath_ToolTip.Replace("__", "_"));
		WindowManager.ShowDialog(viewModel);
	}

	private void ShowVariableManageView(Guid siotId)
	{
		string name = CurrentTreeItem.Name;
		if (SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			return;
		}
		TreeItem deviceItem = CurrentTreeItem.Parent;
		if (CurrentTreeItem.Parent.ItemType == "site")
		{
			deviceItem = CurrentTreeItem.Parent.Parent;
		}
		VariableManageViewModel variableManageViewModel = new VariableManageViewModel(WindowManager, ViewManager, EventAggregator, CurrentTreeItem.ID, siotId)
		{
			DeviceId = deviceItem.ID
		};
		VariableManageView variableManageView = new VariableManageView();
		string text = null;
		using (NodeDbContext nodeDbContext = new NodeDbContext(FindSIoTNodeId(deviceItem.Parent)))
		{
			text = nodeDbContext.scmsPLC.FirstOrDefault((scmsPLC e) => e.pId == deviceItem.ID)?.pProtocal ?? "";
		}
		if (text == "EtherNet/IP_CIP" || text == "Beckhoff_ADS_Tag")
		{
			variableManageViewModel.EnableAutoTagBtn = true;
		}
		ViewManager.BindViewToModel(variableManageView, variableManageViewModel);
		TabItem tabItem = new TabItem();
		tabItem.Header = name;
		tabItem.Content = variableManageView;
		tabItem.Tag = CurrentTreeItem.ID.ToString();
		Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
		tabItem.Style = style;
		AddTabItem(tabItem);
	}

	private void ShowMachineVariableManageView(Guid siotId)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			MachineVariableManageViewModel viewModel = new MachineVariableManageViewModel(WindowManager, ViewManager, EventAggregator, CurrentTreeItem.ID, siotId, GetFileName(CurrentTreeItem?.Parent?.Parent?.Name));
			MachineVariableManageView machineVariableManageView = new MachineVariableManageView();
			ViewManager.BindViewToModel(machineVariableManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = machineVariableManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private string GetFileName(string name)
	{
		if (name == "Syntec_RemoteAPI")
		{
			return "Syntec.xls";
		}
		return "Focas2.xls";
	}

	private void ShowAlarmManageView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			AlarmManageViewModel viewModel = new AlarmManageViewModel(WindowManager, ViewManager, EventAggregator, CurrentTreeItem.ID, CurrentTreeItem.Name);
			AlarmManageView alarmManageView = new AlarmManageView();
			ViewManager.BindViewToModel(alarmManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = alarmManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowInnerVariableManageView(Guid siotId)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			InnerVariableManageViewModel viewModel = new InnerVariableManageViewModel(WindowManager, ViewManager, EventAggregator, CurrentTreeItem.ID, siotId);
			InnerVariableManageView innerVariableManageView = new InnerVariableManageView();
			ViewManager.BindViewToModel(innerVariableManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = innerVariableManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowCloudVariableManageView(Guid siotId)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			Guid systemVariableGroupId = FindSystemVariableGroupId(CurrentTreeItem);
			UpCloudManageViewModel viewModel = new UpCloudManageViewModel(WindowManager, ViewManager, CurrentTreeItem.ID, siotId, systemVariableGroupId);
			UpCloudManageView upCloudManageView = new UpCloudManageView();
			ViewManager.BindViewToModel(upCloudManageView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = upCloudManageView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowScriptManageView()
	{
		if (CurrentTreeItem != null)
		{
			ScriptManageViewModel scriptManageViewModel = new ScriptManageViewModel(WindowManager, ViewManager, EventAggregator, CurrentTreeItem.ID);
			if (WindowManager.ShowDialog(scriptManageViewModel) == true)
			{
				CurrentTreeItem.Name = scriptManageViewModel.ScriptName;
			}
			treeView.Items.Refresh();
		}
	}

	private void ShowAlarmTypeConfigureView()
	{
		AlarmTypeConfigureViewModel alarmTypeConfigureViewModel = new AlarmTypeConfigureViewModel();
		if (WindowManager.ShowDialog(alarmTypeConfigureViewModel) == true && EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = "UpdateAlarmType",
				Value = alarmTypeConfigureViewModel.ChangeAlarmTypeList
			});
		}
	}

	private void ShowOpcUaServerConfigControl(Guid siotId)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			GetProtocalNameByDeviceID(CurrentTreeItem.ID, siotId);
			OpcUaServerConfigViewModel viewModel = new OpcUaServerConfigViewModel(siotId);
			OpcUaServerConfigView opcUaServerConfigView = new OpcUaServerConfigView();
			ViewManager.BindViewToModel(opcUaServerConfigView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = opcUaServerConfigView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowBaseConfigurationView(Guid siotId)
	{
		BaseConfigurationViewModel viewModel = new BaseConfigurationViewModel(siotId);
		WindowManager.ShowDialog(viewModel);
	}

	private void ShowCloudDeviceView(Guid siotId)
	{
		CloudDeviceViewModel cloudDeviceViewModel = new CloudDeviceViewModel(CurrentTreeItem.ID, siotId, update: true);
		if (WindowManager.ShowDialog(cloudDeviceViewModel) != true || !(cloudDeviceViewModel.OldName != cloudDeviceViewModel.DeviceName))
		{
			return;
		}
		using BaseDbContext baseDbContext = new BaseDbContext();
		scmsTree scmsTree2 = baseDbContext.scmsTree.Single((scmsTree l) => l.nodeId == CurrentTreeItem.ID);
		if (scmsTree2 == null)
		{
			return;
		}
		scmsTree2.nodeName = cloudDeviceViewModel.DeviceName;
		baseDbContext.SaveChanges();
		CurrentTreeItem.Name = cloudDeviceViewModel.DeviceName;
		foreach (TabItem tabItem in TabItemList)
		{
			if (tabItem.Header.ToString() == cloudDeviceViewModel.OldName)
			{
				tabItem.Header = cloudDeviceViewModel.DeviceName;
				break;
			}
		}
	}

	private void UpdateParainfoByScript()
	{
		ShowScriptManageView();
	}

	private void ShowSystemVariableView(Guid siotId)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			SystemVariableViewModel viewModel = new SystemVariableViewModel(WindowManager, ViewManager, EventAggregator, CurrentTreeItem.ID, CurrentTreeItem.Name, siotId);
			SystemVariableView systemVariableView = new SystemVariableView();
			ViewManager.BindViewToModel(systemVariableView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = systemVariableView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowTimeStatsticsView()
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			TimeStatisticsViewModel viewModel = new TimeStatisticsViewModel(WindowManager, ViewManager, EventAggregator, CurrentTreeItem.ID, CurrentTreeItem.Name);
			TimeStatisticsView timeStatisticsView = new TimeStatisticsView();
			ViewManager.BindViewToModel(timeStatisticsView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = timeStatisticsView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowShiftConfigView()
	{
		ShiftConfigViewModel viewModel = new ShiftConfigViewModel();
		_ = WindowManager.ShowDialog(viewModel) == true;
	}

	private void ShowMqttConfigView(Guid id)
	{
		MqttConfigViewModel viewModel = new MqttConfigViewModel(WindowManager, id);
		_ = WindowManager.ShowDialog(viewModel) == true;
	}

	private void ShowCloudConfigView(Guid id)
	{
		CloudConfigViewModel viewModel = new CloudConfigViewModel(id);
		_ = WindowManager.ShowDialog(viewModel) == true;
	}

	private void ShowRemoteConfigView(Guid id)
	{
		RemoteConfigViewModel viewModel = new RemoteConfigViewModel(WindowManager, id);
		_ = WindowManager.ShowDialog(viewModel) == true;
	}

	private void ShowIntefaceHttpView(Guid nodeId)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			Guid systemVariableGroupId = FindSystemVariableGroupId(CurrentTreeItem);
			IntefaceHttpViewModel viewModel = new IntefaceHttpViewModel(WindowManager, EventAggregator, CurrentTreeItem.ID, nodeId, systemVariableGroupId);
			IntefaceHttpView intefaceHttpView = new IntefaceHttpView();
			ViewManager.BindViewToModel(intefaceHttpView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = intefaceHttpView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowAlarmLockConfigView(Guid id)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			Guid systemVariableGroupId = FindSystemVariableGroupId(CurrentTreeItem);
			AlarmLockViewModel viewModel = new AlarmLockViewModel(WindowManager, ViewManager, id, systemVariableGroupId);
			AlarmLockView alarmLockView = new AlarmLockView();
			ViewManager.BindViewToModel(alarmLockView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = alarmLockView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	private void ShowDeviceConfigView(Guid id)
	{
		string name = CurrentTreeItem.Name;
		if (!SetTabItemActivate(CurrentTreeItem.ID.ToString()))
		{
			Guid siotId = FindSIoTNodeId(CurrentTreeItem);
			string protocalNameByDeviceID = GetProtocalNameByDeviceID(CurrentTreeItem.ID, siotId);
			DeviceInfoViewModel viewModel = new DeviceInfoViewModel(WindowManager, ViewManager, protocalNameByDeviceID, siotId, CurrentTreeItem, UpdatePlcDeviceInfo);
			DeviceInfoView deviceInfoView = new DeviceInfoView();
			ViewManager.BindViewToModel(deviceInfoView, viewModel);
			TabItem tabItem = new TabItem();
			tabItem.Header = name;
			tabItem.Content = deviceInfoView;
			tabItem.Tag = CurrentTreeItem.ID.ToString();
			Style style = (Style)System.Windows.Application.Current.Resources["TabItem_MainTab"];
			tabItem.Style = style;
			AddTabItem(tabItem);
		}
	}

	public void TreeViewItem_Selected(object sender, RoutedEventArgs e)
	{
		if (e.OriginalSource is TreeViewItem treeViewItem)
		{
			CurrentTreeItem = treeViewItem.DataContext as TreeItem;
		}
	}

	public void TreeViewItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		TreeViewItem treeViewItem = (TreeViewItem)((Grid)sender).TemplatedParent;
		if (treeViewItem == null)
		{
			return;
		}
		CurrentTreeItem = treeViewItem.DataContext as TreeItem;
		treeViewItem.IsSelected = true;
		if (CurrentTreeItem == null)
		{
			return;
		}
		Guid guid = FindSIoTNodeId(CurrentTreeItem);
		switch (CurrentTreeItem.ItemType)
		{
		case "ViewMake":
			ShowViewManageView();
			break;
		case "GatewayManage":
			ShowGatewayManageView();
			break;
		case "SystemVariableArray":
			ShowSystemVariableView(guid);
			break;
		case "variablelist":
			if (CurrentTreeItem.Name.StartsWith(MachineVariableHelper.AutoArrayNamePrefix))
			{
				string text = null;
				using (NodeDbContext nodeDbContext = new NodeDbContext(FindSIoTNodeId(CurrentTreeItem.Parent)))
				{
					text = nodeDbContext.scmsPLC.FirstOrDefault((scmsPLC o) => o.pId == CurrentTreeItem.Parent.ID)?.pProtocal ?? "";
				}
				if (text == "Syntec_RemoteAPI" || text == "Focas2")
				{
					ShowMachineVariableManageView(guid);
					break;
				}
			}
			ShowVariableManageView(guid);
			break;
		case "arrayAlarm":
			ShowAlarmManageView();
			break;
		case "LanguageManage":
			ShowLanguageManageView();
			break;
		case "MenuManage":
			ShowMenuManageView();
			break;
		case "DataManage":
			ShowDataManageView();
			break;
		case "innerVariableList":
			ShowInnerVariableManageView(guid);
			break;
		case "boradmanage":
			ShowBoardManageManageView();
			break;
		case "LoginLeftLogo":
			ShowLogoReplaceView(1);
			treeViewItem.IsSelected = false;
			break;
		case "LoginRightLogo":
			ShowLogoReplaceView(2);
			treeViewItem.IsSelected = false;
			break;
		case "MainLeftLogo":
			ShowLogoReplaceView(3);
			treeViewItem.IsSelected = false;
			break;
		case "InfoConfiguration":
			ShowInfoConfigurationView();
			treeViewItem.IsSelected = false;
			break;
		case "TimeStatistics":
			ShowTimeStatsticsView();
			break;
		case "ShiftConfig":
			ShowShiftConfigView();
			treeViewItem.IsSelected = false;
			break;
		case "UpCloudDevice":
			ShowCloudVariableManageView(guid);
			break;
		case "Remote":
			ShowRemoteConfigView(guid);
			break;
		case "IntefaceGroup":
			ShowIntefaceHttpView(guid);
			break;
		case "AlarmLock":
			ShowAlarmLockConfigView(guid);
			break;
		case "array":
			ShowDeviceConfigView(guid);
			break;
		case "OPC UA Server":
			ShowOpcUaServerConfigControl(guid);
			break;
		}
	}

	private TreeItem FindSIoTNode(TreeItem node)
	{
		return FindNode(node, "GatewayNode");
	}

	private TreeItem FindNode(TreeItem node, string itemType)
	{
		while (true)
		{
			if (node != null && node.ItemType == itemType)
			{
				return node;
			}
			if (node?.Parent == null)
			{
				break;
			}
			node = node.Parent;
		}
		return null;
	}

	private TreeItem FindNodeByID(TreeItem node, Guid nodeId)
	{
		if (node.ID == nodeId)
		{
			return node;
		}
		foreach (TreeItem item in node.Childern)
		{
			TreeItem treeItem = FindNodeByID(item, nodeId);
			if (treeItem != null)
			{
				return treeItem;
			}
		}
		return null;
	}

	private Guid FindSIoTNodeId(TreeItem node)
	{
		return FindSIoTNode(node)?.ID ?? Guid.Empty;
	}

	private Guid FindSystemVariableGroupId(TreeItem node)
	{
		TreeItem treeItem = FindSIoTNode(node);
		if (treeItem == null || treeItem.Childern == null || treeItem.Childern.Count == 0)
		{
			return Guid.Empty;
		}
		TreeItem treeItem2 = treeItem.Childern.SingleOrDefault((TreeItem l) => l.ItemType == "Default");
		if (treeItem2 == null || treeItem2.Childern == null || treeItem2.Childern.Count == 0)
		{
			return Guid.Empty;
		}
		TreeItem treeItem3 = treeItem2.Childern.SingleOrDefault((TreeItem l) => l.ItemType == "InnerVariable");
		if (treeItem3 == null || treeItem3.Childern == null || treeItem3.Childern.Count == 0)
		{
			return Guid.Empty;
		}
		return treeItem3.Childern.SingleOrDefault((TreeItem l) => l.ItemType == "SystemVariableArray")?.ID ?? Guid.Empty;
	}

	public void Closing()
	{
		if (DevelopmentViewModel != null)
		{
			DevelopmentViewModel.Close();
		}
	}

	public void OnClosed()
	{
		if (System.Windows.Application.Current != null)
		{
			System.Windows.Application.Current.Shutdown();
		}
	}

	public void AboutCommand()
	{
		AboutViewModel viewModel = new AboutViewModel();
		WindowManager.ShowDialog(viewModel);
	}

	public void OpenCHMCommand()
	{
		try
		{
			Process.Start(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Help", "SIOT1.4.4帮助手册.chm"));
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
		}
	}

	public void CloseTabItem(object sender, RoutedEventArgs e)
	{
		string text = (sender as System.Windows.Controls.Button).Tag.ToString();
		if (text.EndsWith("*"))
		{
			if (SYCMessageBox.Show("数据未保存，是否关闭？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				RemoveTabItem(text.TrimEnd('*'));
			}
		}
		else
		{
			RemoveTabItem(text);
			TreeViewItem obj = treeView.ItemContainerGenerator.ContainerFromItem(treeView.Items[0]) as TreeViewItem;
			obj.IsSelected = true;
			obj.IsSelected = false;
		}
	}

	public void CloseAllTabItem()
	{
		if (TabItemList != null)
		{
			TabItemList.Clear();
		}
		if (!string.IsNullOrWhiteSpace(BaseDbContext.Path))
		{
			GlobalPointsClass.GlobalPoints.Clear();
		}
	}

	public void AddTabItem(TabItem argTabItem)
	{
		TabItemList.Add(argTabItem);
		TabItemSelectedIndex = TabItemList.Count - 1;
	}

	public void RemoveTabItem(string id)
	{
		foreach (TabItem tabItem in TabItemList)
		{
			if (!(tabItem.Tag.ToString().TrimEnd('*') == id))
			{
				continue;
			}
			TabItemList.Remove(tabItem);
			if (tabItem.Content is FrameworkElement { DataContext: AutoUCScreen dataContext })
			{
				dataContext.Close();
			}
			{
				foreach (GlobalPointsClass value in GlobalPointsClass.GlobalPoints.Values)
				{
					if (value.UnsavedDic.ContainsKey(id))
					{
						value.UnsavedDic.Remove(id);
						value.RefreshNowPointCount();
					}
				}
				break;
			}
		}
	}

	public bool SetTabItemActivate(string id)
	{
		int num = 0;
		bool result = false;
		foreach (TabItem tabItem in TabItemList)
		{
			if (tabItem.Tag.ToString().TrimEnd('*') == id)
			{
				TabItemSelectedIndex = num;
				result = true;
				break;
			}
			num++;
		}
		return result;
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
			treeViewItem.ContextMenu = GetItemRightContextMenu(treeItem.ItemType, treeItem);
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

	private System.Windows.Controls.ContextMenu GetItemRightContextMenu(string itemType, TreeItem treeItem)
	{
		System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu();
		Style style = (Style)System.Windows.Application.Current.Resources["ContextMenuStyle"];
		contextMenu.Style = style;
		switch (itemType)
		{
		case "GatewayManage":
			contextMenu.Items.Add(MenuItemAdd("添加网关节点"));
			break;
		case "GatewayNode":
			contextMenu.Items.Add(MenuItemAdd("导出配置"));
			contextMenu.Items.Add(MenuItemAdd("删除"));
			break;
		case "InnerVariable":
			contextMenu.Items.Add(MenuItemAdd("新建内部变量组"));
			contextMenu.Items.Add(WholeImport());
			contextMenu.Items.Add(WholeExport());
			break;
		case "innerVariableList":
			if (!DeviceModbusSerialHelper.IsAutoGenerated(FindSIoTNodeId(treeItem), treeItem.ID))
			{
				contextMenu.Items.Add(MenuItemRename());
				contextMenu.Items.Add(MenuItemDelete());
			}
			break;
		case "protocal":
			contextMenu.Items.Add(MenuItemAdd("新建设备"));
			contextMenu.Items.Add(WholeImport());
			contextMenu.Items.Add(WholeExport());
			break;
		case "array":
		{
			string protocalName2 = null;
			using (NodeDbContext nodeDbContext2 = new NodeDbContext(FindSIoTNodeId(treeItem)))
			{
				protocalName2 = nodeDbContext2.scmsPLC.FirstOrDefault((scmsPLC e) => e.pId == treeItem.ID)?.pProtocal;
			}
			if (DeviceFactoryHelper.IsShowNewDeviceArrayMenu(protocalName2))
			{
				contextMenu.Items.Add(MenuItemAdd("新建变量组"));
			}
			contextMenu.Items.Add(MenuItemSetPara());
			contextMenu.Items.Add(MenuItemDelete());
			break;
		}
		case "site":
		{
			string protocalName = null;
			using (NodeDbContext nodeDbContext = new NodeDbContext(FindSIoTNodeId(treeItem.Parent)))
			{
				protocalName = nodeDbContext.scmsPLC.FirstOrDefault((scmsPLC e) => e.pId == treeItem.Parent.ID)?.pProtocal ?? "";
			}
			if (DeviceFactoryHelper.IsShowNewDeviceArrayMenu(protocalName))
			{
				contextMenu.Items.Add(MenuItemRename());
			}
			contextMenu.Items.Add(MenuItemAdd("新建变量组"));
			contextMenu.Items.Add(MenuItemDelete());
			break;
		}
		case "variablelist":
			contextMenu.Items.Add(MenuItemRename());
			contextMenu.Items.Add(MenuItemDelete());
			break;
		case "alarm":
			contextMenu.Items.Add(MenuItemAdd("新建报警组"));
			contextMenu.Items.Add(MenuItemConfigure("配置报警类别"));
			contextMenu.Items.Add(WholeImport());
			contextMenu.Items.Add(WholeExport());
			break;
		case "arrayAlarm":
			contextMenu.Items.Add(MenuItemRename());
			contextMenu.Items.Add(MenuItemDelete());
			break;
		case "GlobalScript":
			contextMenu.Items.Add(MenuItemAdd("新建全局脚本"));
			break;
		case "script":
			contextMenu.Items.Add(MenuItemRename());
			contextMenu.Items.Add(MenuItemDelete());
			break;
		case "MqttConfig":
			contextMenu.Items.Add(NewMenuItem("MQTT标准配置"));
			break;
		case "UpCloudConfig":
			contextMenu.Items.Add(MenuItemAdd("新建上云设备"));
			break;
		case "UpCloudDevice":
			contextMenu.Items.Add(MenuItemConfigure("修改上云设备"));
			contextMenu.Items.Add(MenuItemDelete());
			break;
		case "Inteface":
			contextMenu.Items.Add(MenuItemAdd("新建分组"));
			contextMenu.Items.Add(WholeImport());
			contextMenu.Items.Add(WholeExport());
			break;
		case "IntefaceGroup":
			contextMenu.Items.Add(MenuItemConfigure("修改配置"));
			contextMenu.Items.Add(MenuItemDelete());
			break;
		case "BaseConfiguration":
			contextMenu.Items.Add(MenuItemConfigure("修改配置"));
			break;
		}
		return contextMenu;
	}

	private object NewMenuItem(string argName)
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = argName;
		menuItem.Click += menuItem_Click_ShowConfigView;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem MenuItemAdd(string argName)
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = argName;
		menuItem.Click += menuItem_Click__Add;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem MenuItemConfigure(string argName)
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = argName;
		menuItem.Click += menuItem_Click__Configure;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem MenuItemDelete()
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = "删除";
		menuItem.Click += menuItem_Click_Delete;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem MenuItemRename()
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = "修改配置";
		menuItem.Click += menuItem_Click_SetName;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem MenuItemSetPara()
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = "修改配置";
		menuItem.Click += menuItem_Click_SetPara;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem MenuItemSetHeartbeat()
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = "心跳监测配置";
		menuItem.Click += menuItem_Click_Heartbeat;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem WholeImport()
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = "整体导入";
		menuItem.Click += menuItem_Click_WholeImport;
		return menuItem;
	}

	private System.Windows.Controls.MenuItem WholeExport()
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = "整体导出";
		menuItem.Click += menuItem_Click_WholeExport;
		return menuItem;
	}

	private void menuItem_Click_ShowConfigView(object sender, RoutedEventArgs e)
	{
		Guid id = FindSIoTNodeId(CurrentTreeItem);
		string itemType = CurrentTreeItem.ItemType;
		if (!(itemType == "MqttConfig"))
		{
			if (itemType == "UpCloudConfig")
			{
				ShowCloudConfigView(id);
			}
		}
		else
		{
			ShowMqttConfigView(id);
		}
	}

	private void AddTreeItem(Guid argID, string argName, string argItemType, TreeItem argTreeItem, DateTime? dateTime = null)
	{
		TreeItem treeItem = new TreeItem
		{
			ID = argID,
			Name = argName,
			ItemType = argItemType,
			Parent = argTreeItem,
			Childern = new ObservableCollection<TreeItem>()
		};
		argTreeItem.Childern.Add(treeItem);
		argTreeItem.ItemExpand = true;
		AddTreeNodeDataBase(treeItem, argTreeItem.ID, dateTime);
		switch (argTreeItem.ItemType)
		{
		case "GatewayNode":
		case "InnerVariable":
		case "innerVariableList":
		case "array":
		case "variablelist":
			StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
			{
				Mark = DebugViewModel.Mark_AddTreeNote
			}, DebugViewModel.MessageChannelId);
			break;
		}
	}

	private void DeleteTreeItem(TreeItem argTreeItem)
	{
		TreeItem parent = argTreeItem.Parent;
		TreeItem treeItem = parent.Childern.FirstOrDefault((TreeItem l) => l.ID == argTreeItem.ID);
		if (treeItem != null)
		{
			parent.Childern.Remove(treeItem);
		}
		DeleteTreeNodeDataBase(argTreeItem.ID);
	}

	private void AddGatewayPoint()
	{
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = GatewayManageViewModel.Mark_NewGatewayNote
		}, GatewayManageViewModel.MessageChannelId);
	}

	private void ShowNewInnerVariableView(Guid siotId)
	{
		if (CurrentTreeItem != null)
		{
			NewVariableArrayViewModel newVariableArrayViewModel = new NewVariableArrayViewModel(WindowManager, ViewManager, CurrentTreeItem.ID, CurrentTreeItem.ItemType, siotId);
			if (WindowManager.ShowDialog(newVariableArrayViewModel) == true)
			{
				AddTreeItem(newVariableArrayViewModel.variablearrayid, newVariableArrayViewModel.variablearrayname, "innerVariableList", CurrentTreeItem);
			}
		}
	}

	private void UpdateDevice(Guid plcId, scmsPLC plcDevice, List<PLCParas> argPLCParas, Guid siotId, Func<string, string, string> func)
	{
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			List<scmsPLCInfo> source = nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo l) => l.pId == plcId).ToList();
			foreach (PLCParas data in argPLCParas)
			{
				scmsPLCInfo scmsPLCInfo2 = source.FirstOrDefault((scmsPLCInfo l) => l.pParam == data.Param);
				if (scmsPLCInfo2 != null)
				{
					scmsPLCInfo2.pParamValue = data.ParamValue;
				}
				else if (!(data is PLCParas_MS))
				{
					nodeDbContext.scmsPLCInfo.Add(new scmsPLCInfo
					{
						iId = Guid.NewGuid(),
						pId = plcId,
						pParam = data.Param,
						pParamValue = data.ParamValue,
						pParamSort = data.No,
						pParamChinese = data.ParamChinese
					});
				}
			}
			scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == plcId);
			if (scmsPLC2 != null)
			{
				scmsPLC2.pName = plcDevice.pName;
				scmsPLC2.pDesc = plcDevice.pDesc;
				scmsPLC2.pSupplier = plcDevice.pSupplier;
				scmsPLC2.pModel = plcDevice.pModel;
			}
			nodeDbContext.SaveChanges();
		}
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			scmsTree scmsTree2 = baseDbContext.scmsTree.SingleOrDefault((scmsTree l) => l.nodeId == plcId);
			if (scmsTree2 != null)
			{
				scmsTree2.nodeName = plcDevice.pName;
			}
			baseDbContext.SaveChanges();
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = DebugViewModel.Mark_UpdateTreeNodeName,
				Value = scmsTree2.nodeId
			}, DebugViewModel.MessageChannelId);
		}
		TreeItem treeItem = FindNodeByID(TreeList.FirstOrDefault(), plcId);
		if (treeItem != null)
		{
			treeItem.Name = plcDevice.pName;
		}
	}

	private TreeItem SaveDevice(TreeItem argTreeItem, scmsPLC plcDevice, List<PLCParas> argPLCParas, Guid siotId, Guid? plcId = null)
	{
		Guid guid = plcId ?? Guid.NewGuid();
		TreeItem treeItem = new TreeItem
		{
			ID = guid,
			Name = plcDevice.pName,
			ItemType = "array",
			Parent = argTreeItem,
			Childern = new ObservableCollection<TreeItem>()
		};
		argTreeItem.ItemExpand = true;
		argTreeItem.Childern.Add(treeItem);
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			scmsTree scmsTree2 = new scmsTree();
			scmsTree2.nodeId = treeItem.ID;
			scmsTree2.nodeName = treeItem.Name;
			scmsTree2.nodeType = treeItem.ItemType;
			scmsTree2.nodeFatherId = argTreeItem.ID;
			scmsTree2.createTime = DateTime.Now;
			baseDbContext.scmsTree.Add(scmsTree2);
			baseDbContext.SaveChanges();
		}
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			foreach (PLCParas argPLCPara in argPLCParas)
			{
				nodeDbContext.scmsPLCInfo.Add(new scmsPLCInfo
				{
					iId = Guid.NewGuid(),
					pId = guid,
					pParam = argPLCPara.Param,
					pParamValue = argPLCPara.ParamValue,
					pParamSort = argPLCPara.No,
					pParamChinese = argPLCPara.ParamChinese
				});
			}
			scmsPLC scmsPLC2 = new scmsPLC();
			scmsPLC2.pId = guid;
			scmsPLC2.pName = plcDevice.pName;
			scmsPLC2.pDesc = plcDevice.pDesc;
			scmsPLC2.pSupplier = plcDevice.pSupplier;
			scmsPLC2.pModel = plcDevice.pModel;
			scmsPLC2.pProtocal = plcDevice.pProtocal;
			nodeDbContext.scmsPLC.Add(scmsPLC2);
			Guid vArrayId = FindSystemVariableGroupId(CurrentTreeItem);
			scmsInnerVariable entity = new scmsInnerVariable
			{
				vId = guid,
				vName = "$Dev_state" + (nodeDbContext.scmsPLC.Count() + 1),
				vDesc = "当前" + plcDevice.pName + "通讯状态",
				vDataType = "二进制变量",
				vArrayId = vArrayId,
				vAddTime = WholeImportHelper.GetTimeStamp()
			};
			nodeDbContext.scmsInnerVariable.Add(entity);
			nodeDbContext.SaveChanges();
		}
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = "UpdateSystemVariable"
			});
		}
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = DebugViewModel.Mark_AddTreeNote
		}, DebugViewModel.MessageChannelId);
		return treeItem;
	}

	private void ShowNewDeviceView(Guid siotId)
	{
		if (CurrentTreeItem == null)
		{
			return;
		}
		NewPlcDeviceViewModel newPlcDeviceViewModel = new NewPlcDeviceViewModel(WindowManager, ViewManager, null, siotId);
		if (WindowManager.ShowDialog(newPlcDeviceViewModel) != true)
		{
			return;
		}
		INewDevice deviceFactory = DeviceFactoryHelper.CreateDeviceFactory(newPlcDeviceViewModel, siotId, null);
		string protocalName = deviceFactory.VmNewParams.ProtocalName;
		deviceFactory.BuildBaseInfomation();
		deviceFactory.SaveOtherInfomationToDb();
		TreeItem argTreeItem = deviceFactory.SaveDevice(CurrentTreeItem, siotId, deviceFactory.PlcId, SaveDevice);
		if (ProtocalManagementHelper.Instance.GetProtocalType(protocalName) == "COM")
		{
			DeviceModbusSerialHelper.SortTreeItem(CurrentTreeItem);
			DateTime value = DateTime.Now;
			foreach (PLCParas_MS item in deviceFactory.VmNewParams.PLCParas.OfType<PLCParas_MS>())
			{
				AddTreeItem(item.Id, item.ParamValue, "site", argTreeItem, value);
				value = value.AddSeconds(1.0);
			}
			if ((deviceFactory.VmNewParams as NewDeviceParamModbusSerialViewModel)?.AddedIVArray != null)
			{
				AddTreeItem((deviceFactory.VmNewParams as NewDeviceParamModbusSerialViewModel).AddedIVArray.vArrayId, (deviceFactory.VmNewParams as NewDeviceParamModbusSerialViewModel).AddedIVArray.vArrayName, "innerVariableList", FindInnerVarNode());
			}
			DeviceModbusSerialHelper.SortAllIOArray(CurrentTreeItem.ID);
			DeviceModbusSerialHelper.SortAllInnerArray(siotId);
			DeviceModbusSerialHelper.SortTreeItem(CurrentTreeItem);
			DeviceModbusSerialHelper.SortTreeItem(FindInnerVarNode());
		}
		else
		{
			if (!(protocalName == "Focas2") && !(protocalName == "Syntec_RemoteAPI"))
			{
				return;
			}
			using NodeDbContext nodeDbContext = new NodeDbContext(siotId);
			DateTime value2 = DateTime.Now;
			foreach (scmsVariableArray item2 in nodeDbContext.scmsVariableArray.Where((scmsVariableArray p) => p.pId == deviceFactory.PlcId))
			{
				AddTreeItem(item2.vArrayId, item2.vArrayName, "variablelist", argTreeItem, value2);
				value2 = value2.AddSeconds(1.0);
			}
		}
	}

	private void ShowNewVariableArrayView(Guid siotId)
	{
		if (CurrentTreeItem == null)
		{
			return;
		}
		NewVariableArrayViewModel newVariableArrayViewModel = new NewVariableArrayViewModel(WindowManager, ViewManager, CurrentTreeItem.ID, CurrentTreeItem.ItemType, siotId, isDeviceArray: true);
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			scmsPLCInfo scmsPLCInfo2 = nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo p) => p.pId == CurrentTreeItem.ID && p.pParam == "IsCustomRoundInterval");
			if (scmsPLCInfo2 != null)
			{
				newVariableArrayViewModel.CanUseRoundInterval = !(scmsPLCInfo2.pParamValue == "0");
			}
		}
		if (WindowManager.ShowDialog(newVariableArrayViewModel) == true)
		{
			AddTreeItem(newVariableArrayViewModel.variablearrayid, newVariableArrayViewModel.variablearrayname, "variablelist", CurrentTreeItem);
		}
	}

	private void ShowNewVariableArrayViewBySite(Guid siotId)
	{
		if (CurrentTreeItem == null)
		{
			return;
		}
		NewVariableArrayViewModel vm = new NewVariableArrayViewModel(WindowManager, ViewManager, CurrentTreeItem.Parent.ID, CurrentTreeItem.Parent.ItemType, siotId, isDeviceArray: true);
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			scmsPLCInfo scmsPLCInfo2 = nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo p) => p.pId == CurrentTreeItem.ID && p.pParam == "IsCustomRoundInterval");
			if (scmsPLCInfo2 != null)
			{
				vm.CanUseRoundInterval = !(scmsPLCInfo2.pParamValue == "0");
			}
		}
		if (WindowManager.ShowDialog(vm) != true)
		{
			return;
		}
		using (NodeDbContext nodeDbContext2 = new NodeDbContext(siotId))
		{
			nodeDbContext2.scmsVariableArray.FirstOrDefault((scmsVariableArray p) => p.vArrayId == vm.variablearrayid).pSite = CurrentTreeItem.Name;
			nodeDbContext2.SaveChanges();
		}
		AddTreeItem(vm.variablearrayid, vm.variablearrayname, "variablelist", CurrentTreeItem);
	}

	private void ShowNewAlarmArrayView()
	{
		if (CurrentTreeItem == null)
		{
			return;
		}
		NewAlarmArrayViewModel newAlarmArrayViewModel = new NewAlarmArrayViewModel(WindowManager, ViewManager);
		bool? flag = WindowManager.ShowDialog(newAlarmArrayViewModel);
		Guid guid = Guid.NewGuid();
		string arrayname = newAlarmArrayViewModel.arrayname;
		if (flag == true)
		{
			AddTreeItem(guid, arrayname, "arrayAlarm", CurrentTreeItem);
			using BaseDbContext baseDbContext = new BaseDbContext();
			scmsAlarmArray scmsAlarmArray2 = new scmsAlarmArray();
			scmsAlarmArray2.aArrayId = guid;
			scmsAlarmArray2.aArrayName = arrayname;
			baseDbContext.scmsAlarmArray.Add(scmsAlarmArray2);
			baseDbContext.SaveChanges();
		}
	}

	private void ShowNewGlobalScriptView()
	{
		if (CurrentTreeItem != null)
		{
			Guid guid = Guid.NewGuid();
			ScriptManageViewModel scriptManageViewModel = new ScriptManageViewModel(WindowManager, ViewManager, EventAggregator, guid);
			if (WindowManager.ShowDialog(scriptManageViewModel) == true)
			{
				AddTreeItem(guid, scriptManageViewModel.ScriptName, "script", CurrentTreeItem);
			}
		}
	}

	private void ShowNewCloudDeviceView(Guid siotId)
	{
		if (CurrentTreeItem != null)
		{
			Guid guid = Guid.NewGuid();
			CloudDeviceViewModel cloudDeviceViewModel = new CloudDeviceViewModel(guid, siotId);
			if (WindowManager.ShowDialog(cloudDeviceViewModel) == true)
			{
				AddTreeItem(guid, cloudDeviceViewModel.DeviceId, "UpCloudDevice", CurrentTreeItem);
			}
		}
	}

	private void ShowNewIntefaceGroup(Guid nodeId, Guid? id)
	{
		if (CurrentTreeItem == null)
		{
			return;
		}
		NewIntefaceGroupViewModel newIntefaceGroupViewModel = new NewIntefaceGroupViewModel(nodeId, id);
		if (WindowManager.ShowDialog(newIntefaceGroupViewModel) != true)
		{
			return;
		}
		if (!id.HasValue)
		{
			AddTreeItem(newIntefaceGroupViewModel.ScmsIntefaceGroup.Id, newIntefaceGroupViewModel.ScmsIntefaceGroup.Name, "IntefaceGroup", CurrentTreeItem);
			return;
		}
		CurrentTreeItem.Name = newIntefaceGroupViewModel.ScmsIntefaceGroup.Name;
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			baseDbContext.scmsTree.Single((scmsTree c) => c.nodeId == CurrentTreeItem.ID).nodeName = CurrentTreeItem.Name;
			baseDbContext.SaveChanges();
		}
		TabItem tabItem = TabItemList.FirstOrDefault((TabItem e) => e.Tag?.ToString() == CurrentTreeItem.ID.ToString());
		if (tabItem != null)
		{
			tabItem.Header = CurrentTreeItem.Name;
		}
	}

	private void menuItem_Click__Add(object sender, RoutedEventArgs e)
	{
		Guid guid = FindSIoTNodeId(CurrentTreeItem);
		switch (CurrentTreeItem.ItemType)
		{
		case "InnerVariable":
			ShowNewInnerVariableView(guid);
			break;
		case "GatewayManage":
			AddGatewayPoint();
			break;
		case "GatewayNode":
			HandGatewayNodeMenClick(sender, e);
			break;
		case "protocal":
			ShowNewDeviceView(guid);
			break;
		case "array":
			ShowNewVariableArrayView(guid);
			break;
		case "site":
			ShowNewVariableArrayViewBySite(guid);
			break;
		case "alarm":
			ShowNewAlarmArrayView();
			break;
		case "GlobalScript":
			ShowNewGlobalScriptView();
			break;
		case "UpCloudConfig":
			ShowNewCloudDeviceView(guid);
			break;
		case "Inteface":
			ShowNewIntefaceGroup(guid, null);
			break;
		}
		treeView.Items.Refresh();
	}

	private void menuItem_Click_SetRunningProject(object sender, RoutedEventArgs e)
	{
		SetRunningProject();
	}

	private void menuItem_Click__Configure(object sender, RoutedEventArgs e)
	{
		Guid guid = FindSIoTNodeId(CurrentTreeItem);
		switch (CurrentTreeItem.ItemType)
		{
		case "script":
			ShowScriptManageView();
			break;
		case "alarm":
			ShowAlarmTypeConfigureView();
			break;
		case "IntefaceGroup":
			ShowNewIntefaceGroup(guid, CurrentTreeItem.ID);
			break;
		case "UpCloudDevice":
			ShowCloudDeviceView(guid);
			break;
		case "BaseConfiguration":
			ShowBaseConfigurationView(guid);
			break;
		}
	}

	private void menuItem_Click_Delete(object sender, RoutedEventArgs e)
	{
		Guid siotId = FindSIoTNodeId(CurrentTreeItem);
		BaseDbContext baseDbContext = new BaseDbContext();
		NodeDbContext db = new NodeDbContext(siotId);
		switch (CurrentTreeItem.ItemType)
		{
		case "innerVariableList":
			if (SYCMessageBox.Show("是否确定删除该内部变量节点？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				DeleteInnerArray(db);
			}
			break;
		case "array":
		{
			if (SYCMessageBox.Show("删除该设备会删除设备以下所有节点，是否确定删除该设备？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				break;
			}
			string protocalNameByDeviceID = GetProtocalNameByDeviceID(CurrentTreeItem.ID, siotId);
			if (ProtocalManagementHelper.Instance.GetProtocalType(protocalNameByDeviceID) == "COM")
			{
				TreeItem treeItem = FindInnerVarNode();
				DeleteInnerArray(db, treeItem.Childern.FirstOrDefault((TreeItem f) => f.Name == CurrentTreeItem.Name));
			}
			scmsPLC scmsPLC2 = db.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == CurrentTreeItem.ID);
			if (scmsPLC2 != null)
			{
				db.scmsPLC.Remove(scmsPLC2);
			}
			List<scmsPLCInfo> entities2 = db.scmsPLCInfo.Where((scmsPLCInfo l) => l.pId == CurrentTreeItem.ID).ToList();
			db.scmsPLCInfo.RemoveRange(entities2);
			DeleteDeviceStatusSystemVariable(db, CurrentTreeItem.ID);
			List<scmsVariableArray> list = db.scmsVariableArray.Where((scmsVariableArray l) => l.pId == CurrentTreeItem.ID).ToList();
			List<scmsVariable> entities3 = (from a in list
				join v in db.scmsVariable on a.vArrayId equals v.vArrayId
				select v).ToList();
			db.scmsVariableArray.RemoveRange(list);
			db.scmsVariable.RemoveRange(entities3);
			baseDbContext.SaveChanges();
			db.SaveChanges();
			RemoveTabItem(CurrentTreeItem.ID.ToString());
			foreach (scmsVariableArray item in list)
			{
				RemoveTabItem(item.vArrayId.ToString());
			}
			DeleteTreeItem(CurrentTreeItem);
			SendMessageToSystemVariableTab();
			GlobalPointsClass.GetInstance(siotId).RefreshNowPointCount();
			break;
		}
		case "site":
		{
			string protocalNameByDeviceID2 = GetProtocalNameByDeviceID(CurrentTreeItem.Parent.ID, siotId);
			bool flag = ProtocalManagementHelper.Instance.GetProtocalType(protocalNameByDeviceID2) == "COM";
			if (flag && CurrentTreeItem.Parent.Childern.Count == 1)
			{
				SYCMessageBox.Show("不能删除，该设备至少保留一个站点！");
				return;
			}
			if (SYCMessageBox.Show("删除该节点会删除节点以下所有节点, 是否确定删除该节点？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				break;
			}
			bool flag2 = false;
			if (flag)
			{
				scmsPLCInfo plcInfo = db.scmsPLCInfo.FirstOrDefault((scmsPLCInfo f) => f.pId == CurrentTreeItem.Parent.ID && f.pParam.StartsWith("Addr_") && f.pParamValue == CurrentTreeItem.Name);
				if (plcInfo != null)
				{
					db.scmsPLCInfo.Remove(plcInfo);
					string text = db.scmsPLCInfo.FirstOrDefault((scmsPLCInfo f) => f.pId == plcInfo.pId && f.pParam == "Port")?.pParamValue;
					DeviceModbusSerialHelper.DeleteInnerVar(db, protocalNameByDeviceID2, text, plcInfo.pParam.Split('_')[1]);
					flag2 = true;
				}
			}
			IQueryable<scmsVariableArray> queryable = db.scmsVariableArray.Where((scmsVariableArray c) => c.vArrayId == CurrentTreeItem.ID || c.pSite == CurrentTreeItem.Name);
			if (queryable != null)
			{
				db.scmsVariableArray.RemoveRange(queryable);
			}
			IQueryable<Guid> existVAIds = db.scmsVariableArray.Where((scmsVariableArray p) => p.pId == CurrentTreeItem.Parent.ID && p.pSite == CurrentTreeItem.Name)?.Select((scmsVariableArray p) => p.vArrayId);
			if (existVAIds != null)
			{
				db.scmsVariable.RemoveRange(db.scmsVariable.Where((scmsVariable p) => existVAIds.Contains(p.vArrayId)));
			}
			db.SaveChanges();
			Guid iD = CurrentTreeItem.Parent.ID;
			RemoveTabItem(CurrentTreeItem.ID.ToString());
			foreach (scmsVariableArray item2 in queryable)
			{
				RemoveTabItem(item2.vArrayId.ToString());
			}
			DeleteTreeItem(CurrentTreeItem);
			if ((EventAggregator != null) & flag2)
			{
				EventAggregator.Publish(new UpdateTabPages
				{
					Mark = "UpdateInnerVariable"
				});
				EventAggregator.Publish(new UpdateTabPages
				{
					Mark = "Mark_Update",
					Value = iD
				});
			}
			break;
		}
		case "variablelist":
			if (SYCMessageBox.Show("是否确定删除该IO变量节点？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				bool flag3 = false;
				scmsVariableArray scmsVariableArray2 = db.scmsVariableArray.Single((scmsVariableArray c) => c.vArrayId == CurrentTreeItem.ID);
				if (scmsVariableArray2 != null)
				{
					db.scmsVariableArray.Remove(scmsVariableArray2);
				}
				List<scmsVariable> entities4 = db.scmsVariable.Where((scmsVariable l) => l.vArrayId == CurrentTreeItem.ID).ToList();
				db.scmsVariable.RemoveRange(entities4);
				db.SaveChanges();
				RemoveTabItem(CurrentTreeItem.ID.ToString());
				DeleteTreeItem(CurrentTreeItem);
				if ((EventAggregator != null) & flag3)
				{
					EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "UpdateInnerVariable"
					});
				}
			}
			break;
		case "UpCloudDevice":
		{
			if (SYCMessageBox.Show("是否确定删除该上云设备？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				break;
			}
			using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
			{
				scmsCloudDevice device = nodeDbContext.scmsCloudDevice.SingleOrDefault((scmsCloudDevice l) => l.dId == CurrentTreeItem.ID);
				if (device != null)
				{
					nodeDbContext.scmsCloudDevice.Remove(device);
				}
				List<scmsCloudVariable> entities = nodeDbContext.scmsCloudVariable.Where((scmsCloudVariable l) => l.dId == device.dId).ToList();
				nodeDbContext.scmsCloudVariable.RemoveRange(entities);
				nodeDbContext.SaveChanges();
			}
			DeleteTreeItem(CurrentTreeItem);
			break;
		}
		case "IntefaceGroup":
			if (SYCMessageBox.Show("是否确定删除该分组？", "提示", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				break;
			}
			PopupProgressWindow.ShowProgress((PopupProgressWindow window) =>
			{
				window.UpdateMessage("删除中");
				using TransactionScope transactionScope = new TransactionScope();
				db.Database.Connection.Open();
				IEnumerable<ScmsIntefaceGroup> byIds = BusinessSession.Instance(siotId).ScmsIntefaceGroupLogic.GetByIds(new Guid[1] { CurrentTreeItem.ID }, simple: true, db);
				BusinessSession.Instance(siotId).ScmsIntefaceGroupLogic.Delete(byIds, db);
				MainWindow.Dispatcher.Invoke(() =>
				{
					RemoveTabItem(CurrentTreeItem.ID.ToString());
					DeleteTreeItem(CurrentTreeItem);
				});
				transactionScope.Complete();
			});
			break;
		}
		db.Dispose();
		treeView.Items.Refresh();
	}

	private void menuItem_Click_SetName(object sender, RoutedEventArgs e)
	{
		Guid guid = FindSIoTNodeId(CurrentTreeItem);
		ResetNameViewModel resetNameViewModel = new ResetNameViewModel(WindowManager, ViewManager, null, CurrentTreeItem.ItemType, CurrentTreeItem.Name, guid);
		if (CurrentTreeItem.ItemType == "variablelist")
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(guid);
			scmsVariableArray array = nodeDbContext.scmsVariableArray.FirstOrDefault((scmsVariableArray c) => c.vArrayId == CurrentTreeItem.ID);
			if (array != null)
			{
				if (nodeDbContext.scmsPLC.FirstOrDefault((scmsPLC p) => p.pId == array.pId) != null)
				{
					scmsPLCInfo scmsPLCInfo2 = nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo p) => p.pId == array.pId && p.pParam == "IsCustomRoundInterval");
					if (scmsPLCInfo2 != null)
					{
						resetNameViewModel.CanUseRoundInterval = !(scmsPLCInfo2.pParamValue == "0");
					}
				}
				resetNameViewModel.IsUseRoundInterval = array.isUseRoundInterval;
			}
		}
		if (WindowManager.ShowDialog(resetNameViewModel) != true)
		{
			return;
		}
		string newname = resetNameViewModel.newname;
		if (newname == null || newname == "")
		{
			SYCMessageBox.Show("抱歉，新名称不可为空，请重新输入！", "提示");
			return;
		}
		CurrentTreeItem.Name = newname;
		NodeDbContext nodeDbContext2 = new NodeDbContext(guid);
		BaseDbContext baseDbContext = new BaseDbContext();
		string itemType = CurrentTreeItem.ItemType;
		if (!(itemType == "variablelist"))
		{
			if (itemType == "innerVariableList")
			{
				scmsInnerVariableArray scmsInnerVariableArray2 = nodeDbContext2.scmsInnerVariableArray.Single((scmsInnerVariableArray c) => c.vArrayId == CurrentTreeItem.ID);
				string vArrayName = scmsInnerVariableArray2.vArrayName;
				scmsInnerVariableArray2.vArrayName = newname;
				nodeDbContext2.SaveChanges();
				baseDbContext.scmsTree.Single((scmsTree c) => c.nodeId == CurrentTreeItem.ID).nodeName = newname;
				baseDbContext.SaveChanges();
				foreach (TabItem tabItem in TabItemList)
				{
					if (tabItem.Header.ToString() == vArrayName)
					{
						tabItem.Header = newname;
						break;
					}
				}
				EventAggregator.Publish(new UpdateTabPages
				{
					Mark = DebugViewModel.Mark_UpdateTreeNodeName,
					Value = scmsInnerVariableArray2.vArrayId
				}, DebugViewModel.MessageChannelId);
			}
		}
		else
		{
			scmsVariableArray scmsVariableArray2 = nodeDbContext2.scmsVariableArray.Single((scmsVariableArray c) => c.vArrayId == CurrentTreeItem.ID);
			string vArrayName2 = scmsVariableArray2.vArrayName;
			scmsVariableArray2.vArrayName = newname;
			scmsVariableArray2.isUseRoundInterval = resetNameViewModel.IsUseRoundInterval;
			nodeDbContext2.SaveChanges();
			baseDbContext.scmsTree.Single((scmsTree c) => c.nodeId == CurrentTreeItem.ID).nodeName = newname;
			baseDbContext.SaveChanges();
			foreach (TabItem tabItem2 in TabItemList)
			{
				if (tabItem2.Header.ToString() == vArrayName2)
				{
					tabItem2.Header = newname;
					break;
				}
			}
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = DebugViewModel.Mark_UpdateTreeNodeName,
				Value = scmsVariableArray2.vArrayId
			}, DebugViewModel.MessageChannelId);
		}
		nodeDbContext2.Dispose();
		baseDbContext.Dispose();
	}

	private void menuItem_Click_SetPara(object sender, RoutedEventArgs e)
	{
		Guid iD = CurrentTreeItem.ID;
		Guid siotId = FindSIoTNodeId(CurrentTreeItem);
		string protocalNameByDeviceID = GetProtocalNameByDeviceID(iD, siotId);
		NewPlcDeviceViewModel newPlcDeviceViewModel = new NewPlcDeviceViewModel(WindowManager, ViewManager, protocalNameByDeviceID, siotId, iD);
		if (WindowManager.ShowDialog(newPlcDeviceViewModel) == true)
		{
			UpdatePlcDeviceInfo(newPlcDeviceViewModel, siotId, CurrentTreeItem, protocalNameByDeviceID);
			if (StyletEnv.Instance.EventAggregator != null)
			{
				StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
				{
					Mark = "Mark_Update",
					Value = iD
				});
			}
		}
	}

	private string GetProtocalNameByDeviceID(Guid plcid, Guid siotId)
	{
		string result = null;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == plcid);
			if (scmsPLC2 != null)
			{
				result = scmsPLC2.pProtocal;
			}
		}
		return result;
	}

	private void UpdatePlcDeviceInfo(NewPlcDeviceViewModel vm, Guid siotId, TreeItem plcTree, string protocal)
	{
		INewDevice newDevice = DeviceFactoryHelper.CreateDeviceFactory(vm, siotId, plcTree.ID);
		newDevice.BuildBaseInfomation();
		newDevice.SaveOtherInfomationToDb();
		newDevice.UpdateDevice(vm.PLCID.Value, siotId, UpdateDevice);
		if (ProtocalManagementHelper.Instance.GetProtocalType(protocal) == "COM")
		{
			if (!UpdateModbusSerialDatas(plcTree, siotId, newDevice.VmNewParams as NewDeviceParamModbusSerialViewModel))
			{
				return;
			}
		}
		else if (protocal == "Focas2" || protocal == "Syntec_RemoteAPI")
		{
			UpdateFocasDatas(plcTree, siotId, newDevice.VmNewParams as NewDeviceParamFocas2ViewModel);
		}
		ModifyDeviceStatusSystemVariable(plcTree.ID, newDevice.PLCDevice.pName, siotId);
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = "UpdateSystemVariable"
			});
		}
	}

	private void menuItem_Click_Heartbeat(object sender, RoutedEventArgs e)
	{
		Guid gatewayId = FindSIoTNodeId(CurrentTreeItem);
		Guid iD = CurrentTreeItem.ID;
		HeartbeatConfigViewModel viewModel = new HeartbeatConfigViewModel(WindowManager, gatewayId, iD);
		WindowManager.ShowDialog(viewModel);
	}

	private async void menuItem_Click_WholeImport(object sender, RoutedEventArgs e)
	{
		Guid siotId = FindSIoTNodeId(CurrentTreeItem);
		switch (CurrentTreeItem.ItemType)
		{
		case "InnerVariable":
		{
			ImportProgressViewModel innerProgress = new ImportProgressViewModel(WindowManager, ViewManager, "整体导入", "变量组");
			await InnerVariableWholeImport(innerProgress, siotId);
			if (innerProgress.ScreenState == ScreenState.Active)
			{
				innerProgress.RequestClose();
			}
			break;
		}
		case "protocal":
		{
			ImportProgressViewModel protocalProgress = new ImportProgressViewModel(WindowManager, ViewManager, "整体导入");
			await VariableWholeImport(protocalProgress, siotId);
			if (protocalProgress.ScreenState == ScreenState.Active)
			{
				protocalProgress.RequestClose();
			}
			break;
		}
		case "alarm":
			AlarmWholeImoprt();
			break;
		case "Inteface":
			IntefaceImport(siotId);
			break;
		}
	}

	private void menuItem_Click_WholeExport(object sender, RoutedEventArgs e)
	{
		Guid guid = FindSIoTNodeId(CurrentTreeItem);
		switch (CurrentTreeItem.ItemType)
		{
		case "InnerVariable":
			InnerVariableWholeExport(guid);
			break;
		case "protocal":
			VariableWholeExport(guid);
			break;
		case "alarm":
			AlarmWholeExport();
			break;
		case "Inteface":
			IntefaceConfigImportExportHelper.Export(null, guid);
			break;
		}
	}

	private void InnerVariableWholeExport(Guid siotId)
	{
		try
		{
			Microsoft.Win32.SaveFileDialog sfd = new Microsoft.Win32.SaveFileDialog();
			sfd.Filter = "xls文件 | *.xls";
			if (sfd.ShowDialog() != true)
			{
				return;
			}
			Task.Factory.StartNew(() =>
			{
				string fileName = sfd.FileName;
				try
				{
					File.OpenWrite(fileName).Close();
				}
				catch
				{
					MainWindow.Dispatcher.Invoke(() =>
					{
						SYCMessageBox.Show("文件被占用！");
					});
					return;
				}
				HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
				ISheet sheet = hSSFWorkbook.CreateSheet("变量组");
				ISheet sheet2 = hSSFWorkbook.CreateSheet("内部变量");
				IRow row = sheet.CreateRow(0);
				row.CreateCell(0).SetCellValue("序号");
				row.CreateCell(1).SetCellValue("组名");
				IRow row2 = sheet2.CreateRow(0);
				row2.CreateCell(0).SetCellValue("序号");
				row2.CreateCell(1).SetCellValue("组名");
				row2.CreateCell(2).SetCellValue("变量名");
				row2.CreateCell(3).SetCellValue("变量描述");
				row2.CreateCell(4).SetCellValue("数据类型");
				row2.CreateCell(5).SetCellValue("最大值");
				row2.CreateCell(6).SetCellValue("最小值");
				row2.CreateCell(7).SetCellValue("初始加载");
				row2.CreateCell(8).SetCellValue("设定值");
				int num = 1;
				int num2 = 1;
				NodeDbContext nodeDbContext = new NodeDbContext(siotId);
				BaseDbContext baseDbContext = new BaseDbContext();
				Guid[] arr = (from x in nodeDbContext.scmsInnerVariableArray
					where x.BelongDeviceId == null
					select x.vArrayId).ToArray();
				List<scmsTree> list = (from x in baseDbContext.scmsTree
					where arr.Any((Guid y) => y == x.nodeId) && x.nodeType != "SystemVariableArray"
					orderby x.createTime
					select x).ToList();
				List<scmsInnerVariable> source = nodeDbContext.scmsInnerVariable.ToList();
				if (list.Count > 0)
				{
					foreach (scmsTree group in list)
					{
						IRow row3 = sheet.CreateRow(num);
						row3.CreateCell(0).SetCellValue(num);
						row3.CreateCell(1).SetCellValue(group.nodeName);
						foreach (scmsInnerVariable item16 in (from l in source
							where l.vArrayId == @group.nodeId
							orderby l.vAddTime
							select l).ToList())
						{
							IRow row4 = sheet2.CreateRow(num2);
							row4.CreateCell(0).SetCellValue(num2);
							row4.CreateCell(1).SetCellValue(group.nodeName);
							row4.CreateCell(2).SetCellValue(item16.vName);
							row4.CreateCell(3).SetCellValue(item16.vDesc);
							row4.CreateCell(4).SetCellValue(item16.vDataType);
							row4.CreateCell(5).SetCellValue(item16.vMax);
							row4.CreateCell(6).SetCellValue(item16.vMin);
							row4.CreateCell(7).SetCellValue(item16.vInitType);
							if (item16.vInitType == "系统默认值" || item16.vInitType == "最后记录值")
							{
								item16.vSettingValue = "";
							}
							row4.CreateCell(8).SetCellValue(item16.vSettingValue);
							num2++;
						}
						num++;
					}
				}
				else
				{
					MainWindow.Dispatcher.Invoke(() =>
					{
						SYCMessageBox.Show("无变量组和内部变量，将导出模板！");
					});
					string cellValue = "内部变量组1";
					IRow row5 = sheet.CreateRow(1);
					row5.CreateCell(0).SetCellValue(1.0);
					row5.CreateCell(1).SetCellValue(cellValue);
					List<scmsInnerVariable> list2 = new List<scmsInnerVariable>();
					scmsInnerVariable item = ProtocolDataTypeObject.InnerVariableObject("二进制变量", 1);
					list2.Add(item);
					scmsInnerVariable item2 = ProtocolDataTypeObject.InnerVariableObject("有符号8位整型", 2);
					list2.Add(item2);
					scmsInnerVariable item3 = ProtocolDataTypeObject.InnerVariableObject("无符号8位整型", 3);
					list2.Add(item3);
					scmsInnerVariable item4 = ProtocolDataTypeObject.InnerVariableObject("有符号16位整型", 4);
					list2.Add(item4);
					scmsInnerVariable item5 = ProtocolDataTypeObject.InnerVariableObject("无符号16位整型", 5);
					list2.Add(item5);
					scmsInnerVariable item6 = ProtocolDataTypeObject.InnerVariableObject("有符号32位整型", 6);
					list2.Add(item6);
					scmsInnerVariable item7 = ProtocolDataTypeObject.InnerVariableObject("无符号32位整型", 7);
					list2.Add(item7);
					scmsInnerVariable item8 = ProtocolDataTypeObject.InnerVariableObject("有符号64位整型", 8);
					list2.Add(item8);
					scmsInnerVariable item9 = ProtocolDataTypeObject.InnerVariableObject("无符号64位整型", 9);
					list2.Add(item9);
					scmsInnerVariable item10 = ProtocolDataTypeObject.InnerVariableObject("F32位浮点数IEEE754", 10);
					list2.Add(item10);
					scmsInnerVariable item11 = ProtocolDataTypeObject.InnerVariableObject("F64位浮点数IEEE754", 11);
					list2.Add(item11);
					scmsInnerVariable item12 = ProtocolDataTypeObject.InnerVariableObject("日期", 12);
					list2.Add(item12);
					scmsInnerVariable item13 = ProtocolDataTypeObject.InnerVariableObject("时间", 13);
					list2.Add(item13);
					scmsInnerVariable item14 = ProtocolDataTypeObject.InnerVariableObject("日期时间", 14);
					list2.Add(item14);
					scmsInnerVariable item15 = ProtocolDataTypeObject.InnerVariableObject("字符串", 15);
					list2.Add(item15);
					for (int num3 = 1; num3 <= 15; num3++)
					{
						IRow row6 = sheet2.CreateRow(num3);
						scmsInnerVariable scmsInnerVariable2 = list2[num3 - 1];
						row6.CreateCell(0).SetCellValue(num3);
						row6.CreateCell(1).SetCellValue(cellValue);
						row6.CreateCell(2).SetCellValue(scmsInnerVariable2.vName);
						row6.CreateCell(3).SetCellValue(scmsInnerVariable2.vDesc);
						row6.CreateCell(4).SetCellValue(scmsInnerVariable2.vDataType);
						row6.CreateCell(5).SetCellValue(scmsInnerVariable2.vMax);
						row6.CreateCell(6).SetCellValue(scmsInnerVariable2.vMin);
						row6.CreateCell(7).SetCellValue(scmsInnerVariable2.vInitType);
						row6.CreateCell(8).SetCellValue(scmsInnerVariable2.vSettingValue);
					}
				}
				FileStream fileStream = File.OpenWrite(fileName);
				hSSFWorkbook.Write(fileStream);
				fileStream.Close();
				MainWindow.Dispatcher.Invoke(() =>
				{
					SYCMessageBox.Show("导出成功！");
				});
			});
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("导出失败！");
			SYCLog.Error("内部变量整体导出出错", exception);
		}
	}

	private async Task InnerVariableWholeImport(ImportProgressViewModel progress, Guid siotId)
	{
		try
		{
			if (CurrentTreeItem == null)
			{
				return;
			}
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
			openFileDialog.Filter = "xls文件 | *.xls";
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			WindowManager.ShowWindow(progress);
			string fileName = openFileDialog.FileName;
			try
			{
				File.OpenWrite(fileName).Close();
			}
			catch
			{
				SYCMessageBox.Show("文件被占用！");
				return;
			}
			FileStream fileStream = File.OpenRead(fileName);
			IWorkbook workbook = new HSSFWorkbook(fileStream);
			fileStream.Close();
			ISheet sheet1 = workbook.GetSheet("变量组");
			if (sheet1 == null)
			{
				SYCMessageBox.Show("缺少工作表【变量组】！");
				return;
			}
			ISheet sheet2 = workbook.GetSheet("内部变量");
			if (sheet2 == null)
			{
				SYCMessageBox.Show("缺少工作表【内部变量】！");
				return;
			}
			NodeDbContext db = new NodeDbContext(siotId);
			BaseDbContext basedb = new BaseDbContext();
			List<scmsInnerVariableArray> oldGroups = db.scmsInnerVariableArray.ToList();
			List<scmsInnerVariableArray> newGroups = new List<scmsInnerVariableArray>();
			basedb.scmsTree.ToList();
			List<scmsTree> newTreeNodes = new List<scmsTree>();
			progress.TryUpdate(ProgressName.Device, 0, sheet1.LastRowNum);
			progress.TryUpdate(ProgressName.Variable, 0, sheet2.LastRowNum);
			await Task.Run(() =>
			{
				DateTime createTime = DateTime.Now;
				for (int i = 1; i <= sheet1.LastRowNum; i++)
				{
					IRow row = sheet1.GetRow(i);
					if (row != null)
					{
						string groupName = ((row.GetCell(1) == null || row.GetCell(1).ToString() == null || row.GetCell(1).ToString().Trim() == "") ? null : row.GetCell(1).ToString().Trim());
						if (groupName == null)
						{
							SYCMessageBox.Show($"请输入工作表【变量组】第<{i + 1}>行【组名】！");
							return;
						}
						if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(groupName, out var Info))
						{
							SYCMessageBox.Show($"工作表【变量组】第<{i + 1}>行【组名】<{groupName}>格式不正确，{Info}！");
							return;
						}
						if (groupName == "系统变量")
						{
							SYCMessageBox.Show(string.Format("工作表【变量组】第<{0}>行【组名】<系统变量>是SCMS的保留字，不能以该名称作为内部变量组名！", i + 1, groupName));
							return;
						}
						scmsInnerVariableArray scmsInnerVariableArray2 = oldGroups.FirstOrDefault((scmsInnerVariableArray l) => l.vArrayName == groupName);
						scmsInnerVariableArray scmsInnerVariableArray3 = newGroups.FirstOrDefault((scmsInnerVariableArray l) => l.vArrayName == groupName);
						if (scmsInnerVariableArray2 == null && scmsInnerVariableArray3 == null)
						{
							Guid guid = Guid.NewGuid();
							scmsInnerVariableArray item2 = new scmsInnerVariableArray
							{
								vArrayId = guid,
								vArrayName = groupName
							};
							newGroups.Add(item2);
							scmsTree item3 = new scmsTree
							{
								nodeId = guid,
								nodeName = groupName,
								nodeType = "innerVariableList",
								nodeFatherId = CurrentTreeItem.ID,
								createTime = createTime
							};
							createTime = createTime.AddSeconds(1.0);
							newTreeNodes.Add(item3);
						}
						else if (scmsInnerVariableArray2 != null && scmsInnerVariableArray2.BelongDeviceId.HasValue)
						{
							SYCMessageBox.Show($"【变量组】<{groupName}>已被系统使用，请重命名！");
							return;
						}
						if (!progress.TryUpdate(ProgressName.Device, i, sheet1.LastRowNum))
						{
							return;
						}
					}
				}
				List<scmsVariable> source = db.scmsVariable.ToList();
				List<scmsInnerVariable> source2 = db.scmsInnerVariable.ToList();
				List<scmsInnerVariable> list = new List<scmsInnerVariable>();
				List<string> inner = ProtocolDataType.Inner;
				long num = WholeImportHelper.GetTimeStamp();
				for (int num2 = 1; num2 <= sheet2.LastRowNum; num2++)
				{
					scmsInnerVariable newIV = new scmsInnerVariable();
					IRow row2 = sheet2.GetRow(num2);
					if (row2 != null)
					{
						ICell cell = row2.GetCell(1);
						string groupName2 = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row2.GetCell(2);
						string vName = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row2.GetCell(3);
						string text = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row2.GetCell(4);
						string text2 = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row2.GetCell(5);
						string text3 = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row2.GetCell(6);
						string text4 = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row2.GetCell(7);
						string text5 = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row2.GetCell(8);
						string text6 = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						if (groupName2 != null || vName != null || text != null || text2 != null || text3 != null || text4 != null || text5 != null || text6 != null)
						{
							if (groupName2 == null)
							{
								SYCMessageBox.Show($"请输入工作表【内部变量】第<{num2 + 1}>行【组名】！");
								return;
							}
							scmsInnerVariableArray scmsInnerVariableArray4 = oldGroups.FirstOrDefault((scmsInnerVariableArray l) => l.vArrayName == groupName2);
							if (scmsInnerVariableArray4 == null)
							{
								scmsInnerVariableArray scmsInnerVariableArray5 = newGroups.FirstOrDefault((scmsInnerVariableArray l) => l.vArrayName == groupName2);
								if (scmsInnerVariableArray5 == null)
								{
									SYCMessageBox.Show($"工作表【内部变量】第<{num2 + 1}>行【组名】<{groupName2}>不存在，请重新输入！");
									return;
								}
								newIV.vArrayId = scmsInnerVariableArray5.vArrayId;
							}
							else
							{
								newIV.vArrayId = scmsInnerVariableArray4.vArrayId;
							}
							if (vName == null)
							{
								SYCMessageBox.Show($"请输入工作表【内部变量】第<{num2 + 1}>行【变量名】！");
								return;
							}
							if (!Regex.IsMatch(vName, "^[a-zA-Z_][A-Za-z0-9_.]*$"))
							{
								SYCMessageBox.Show($"工作表【内部变量】第<{num2 + 1}>行【变量名】<{vName}>错误，只能输入字母、数字、下划线、点，且只能以字母或下划线开头！");
								return;
							}
							if (list.FirstOrDefault((scmsInnerVariable l) => l.vName == vName) != null)
							{
								SYCMessageBox.Show($"工作表【内部变量】第<{num2 + 1}>行【变量名】<{vName}>在工作表中重复存在，请删除其中一个！");
								return;
							}
							if (source.FirstOrDefault((scmsVariable l) => l.vName == vName) != null)
							{
								SYCMessageBox.Show($"工作表【内部变量】第<{num2 + 1}>行【变量名】<{vName}>在系统IO变量中已存在，不能重复添加！");
								return;
							}
							bool flag = false;
							scmsInnerVariable scmsInnerVariable2 = source2.FirstOrDefault((scmsInnerVariable l) => l.vName == vName);
							if (scmsInnerVariable2 != null)
							{
								if (scmsInnerVariable2.vArrayId != newIV.vArrayId)
								{
									SYCMessageBox.Show($"工作表【内部变量】第<{num2 + 1}>行【变量名】<{vName}>已存在系统另一变量组中，不能重复添加！");
									return;
								}
								flag = true;
								newIV.vId = scmsInnerVariable2.vId;
							}
							else
							{
								newIV.vId = Guid.NewGuid();
							}
							newIV.vName = vName;
							newIV.vDesc = text;
							if (text2 == null)
							{
								SYCMessageBox.Show($"请输入工作表【内部变量】第<{num2 + 1}>行【数据类型】！");
								return;
							}
							if (!inner.Contains(text2))
							{
								SYCMessageBox.Show(string.Format("工作表【内部变量】第<{0}>行，【数据类型】<1>不正确，请查询使用系统支持的数据类型！", num2 + 1, text2));
								return;
							}
							newIV.vDataType = text2;
							if (!WholeImportHelper.InnerMaxMinFormat(text3, text2, "最大值", vName))
							{
								SYCMessageBox.Show($"工作表【内部变量】第<{num2 + 1}>行，【变量名】为< {vName} >的 {text2} 类型变量,【最大值】字段格式错误！");
								return;
							}
							newIV.vMax = text3;
							if (!WholeImportHelper.InnerMaxMinFormat(text4, text2, "最小值", vName))
							{
								SYCMessageBox.Show($"工作表【内部变量】第<{num2 + 1}>行，【变量名】为< {vName} >的 {text2} 类型变量,【最小值】字段格式错误！");
								return;
							}
							newIV.vMin = text4;
							if (text2 == "F32位浮点数IEEE754" || text2 == "F64位浮点数IEEE754")
							{
								newIV.vDigit = "2";
							}
							if (string.IsNullOrEmpty(text5))
							{
								SYCMessageBox.Show($"导入表格第{num2 + 1}行，【初始加载】不可为空！");
								return;
							}
							if (text5 == "初始设定值" && string.IsNullOrEmpty(text6))
							{
								SYCMessageBox.Show($"导入表格第{num2 + 1}行，【初始加载】为初始设定值，【设定值】不可为空！");
								return;
							}
							if ((text5 == "系统默认值" && !string.IsNullOrEmpty(text6)) || (text5 == "最后记录值" && !string.IsNullOrEmpty(text6)))
							{
								SYCMessageBox.Show($"导入表格第{num2 + 1}行，【初始加载】为{text5}，【设定值】必须为空！");
								return;
							}
							newIV.vInitType = text5;
							if (text5 == "初始设定值" && !string.IsNullOrEmpty(text6))
							{
								if (!ProtocolDataType.DataConvert(text2, text6, out var _, out var _))
								{
									SYCMessageBox.Show($"导入表格第{num2 + 1}行，设定值与变量类型不匹配");
									return;
								}
								newIV.vSettingValue = ProtocolDataType.DataConvertToString(text2, text6);
							}
							if (flag)
							{
								_ = newIV.vName;
								scmsInnerVariable scmsInnerVariable3 = source2.SingleOrDefault((scmsInnerVariable l) => l.vId == newIV.vId);
								if (scmsInnerVariable3 != null)
								{
									scmsInnerVariable3.vDesc = newIV.vDesc;
									scmsInnerVariable3.vDataType = newIV.vDataType;
									scmsInnerVariable3.vMax = newIV.vMax;
									scmsInnerVariable3.vMin = newIV.vMin;
									scmsInnerVariable3.vDigit = newIV.vDigit;
									scmsInnerVariable3.vInitType = newIV.vInitType;
									scmsInnerVariable3.vSettingValue = newIV.vSettingValue;
								}
							}
							else
							{
								newIV.vAddTime = num;
								list.Add(newIV);
								num++;
							}
							if (!progress.TryUpdate(ProgressName.Variable, num2, sheet2.LastRowNum))
							{
								return;
							}
						}
					}
				}
				newGroups.AddRange(oldGroups);
				foreach (scmsInnerVariableArray group in newGroups)
				{
					if (!oldGroups.Contains(group))
					{
						db.scmsInnerVariableArray.Add(group);
						scmsTree scmsTree2 = newTreeNodes.SingleOrDefault((scmsTree l) => l.nodeId == group.vArrayId);
						if (scmsTree2 != null)
						{
							basedb.scmsTree.Add(scmsTree2);
						}
					}
				}
				db.scmsInnerVariable.AddRange(list);
				db.SaveChanges();
				basedb.SaveChanges();
				progress.Finish("已完成变量整体导入");
				while (progress.ScreenState != ScreenState.Closed)
				{
				}
			});
			if (!progress.IsFinish)
			{
				return;
			}
			foreach (scmsTree item4 in newTreeNodes)
			{
				TreeItem item = new TreeItem
				{
					ID = item4.nodeId,
					Name = item4.nodeName,
					ItemType = item4.nodeType,
					Parent = CurrentTreeItem,
					Childern = new ObservableCollection<TreeItem>()
				};
				CurrentTreeItem.Childern.Add(item);
			}
			try
			{
				if (EventAggregator != null)
				{
					EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "UpdateInnerVariable"
					});
					EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "UpdateSystemVariable"
					});
				}
			}
			catch (Exception)
			{
			}
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("导入失败！");
			SYCLog.Error("内部变量整体导入出错！", exception);
		}
	}

	private void VariableWholeExport(Guid siotId)
	{
		try
		{
			Microsoft.Win32.SaveFileDialog sfd = new Microsoft.Win32.SaveFileDialog();
			sfd.Filter = "xlsx文件 | *.xlsx";
			if (sfd.ShowDialog() != true)
			{
				return;
			}
			new Thread(() =>
			{
				string fileName = sfd.FileName;
				try
				{
					File.OpenWrite(fileName).Close();
				}
				catch
				{
					MainWindow.Dispatcher.Invoke(() =>
					{
						SYCMessageBox.Show("文件被占用！");
					});
					return;
				}
				XSSFWorkbook xSSFWorkbook = new XSSFWorkbook();
				ISheet sheet = xSSFWorkbook.CreateSheet("设备");
				ISheet sheet2 = xSSFWorkbook.CreateSheet("变量组");
				ISheet sheet3 = xSSFWorkbook.CreateSheet("变量");
				IRow row = sheet.CreateRow(0);
				row.CreateCell(0).SetCellValue("序号");
				row.CreateCell(1).SetCellValue("协议名");
				row.CreateCell(2).SetCellValue("设备名");
				row.CreateCell(3).SetCellValue("设备描述");
				row.CreateCell(4).SetCellValue("设备厂家");
				row.CreateCell(5).SetCellValue("设备型号");
				row.CreateCell(6).SetCellValue("设备参数");
				IRow row2 = sheet2.CreateRow(0);
				row2.CreateCell(0).SetCellValue("序号");
				row2.CreateCell(1).SetCellValue("设备名");
				row2.CreateCell(2).SetCellValue("组名");
				row2.CreateCell(3).SetCellValue("站点名称");
				IRow row3 = sheet3.CreateRow(0);
				row3.CreateCell(0).SetCellValue("序号");
				row3.CreateCell(1).SetCellValue("设备名");
				row3.CreateCell(2).SetCellValue("组名");
				row3.CreateCell(3).SetCellValue("变量名");
				row3.CreateCell(4).SetCellValue("变量描述");
				row3.CreateCell(5).SetCellValue("数据类型");
				row3.CreateCell(6).SetCellValue("变量地址");
				row3.CreateCell(7).SetCellValue("读写访问");
				row3.CreateCell(8).SetCellValue("采集间隔(ms)");
				row3.CreateCell(9).SetCellValue("字符长度");
				row3.CreateCell(10).SetCellValue("缩放比");
				row3.CreateCell(11).SetCellValue("小数位数");
				row3.CreateCell(12).SetCellValue("读写规则");
				int num = 1;
				int num2 = 1;
				int num3 = 1;
				NodeDbContext nodeDbContext = new NodeDbContext(siotId);
				List<scmsTree> list = new BaseDbContext().scmsTree.OrderBy((scmsTree l) => l.createTime).ToList();
				List<scmsPLC> plcs = nodeDbContext.scmsPLC.ToList();
				if (plcs.Count > 0)
				{
					List<scmsPLCInfo> source = nodeDbContext.scmsPLCInfo.ToList();
					List<scmsVariableArray> inner = nodeDbContext.scmsVariableArray.ToList();
					List<scmsVariable> source2 = nodeDbContext.scmsVariable.ToList();
					Guid[] devs = plcs.Select((scmsPLC x) => x.pId).ToArray();
					foreach (scmsPLC d in (from x in (from x in list
							where devs.Any((Guid y) => y == x.nodeId)
							orderby x.createTime
							select x.nodeId).ToList()
						select plcs.First((scmsPLC y) => y.pId == x)).ToList())
					{
						IRow row4 = sheet.CreateRow(num);
						row4.CreateCell(0).SetCellValue(num);
						row4.CreateCell(1).SetCellValue(d.pProtocal);
						row4.CreateCell(2).SetCellValue(d.pName);
						row4.CreateCell(3).SetCellValue(d.pDesc);
						row4.CreateCell(4).SetCellValue(d.pSupplier);
						row4.CreateCell(5).SetCellValue(d.pModel);
						string text = "";
						string text2 = "";
						foreach (scmsPLCInfo item in (from l in source
							where l.pId == d.pId
							orderby l.pParamSort
							select l).ToList())
						{
							_ = item.pParam;
							text = text + text2 + item.pParam + "=" + item.pParamValue;
							text2 = " | ";
						}
						row4.CreateCell(6).SetCellValue(text);
						text2 = "";
						string text3 = "";
						foreach (scmsVariableArray a in (from tr in list
							join g in inner on tr.nodeId equals g.vArrayId
							where g.pId == d.pId
							orderby tr.createTime
							select g).ToList())
						{
							IRow row5 = sheet2.CreateRow(num3);
							row5.CreateCell(0).SetCellValue(num3);
							row5.CreateCell(1).SetCellValue(d.pName);
							row5.CreateCell(2).SetCellValue(a.vArrayName);
							row5.CreateCell(3).SetCellValue(a.pSite);
							num3++;
							text3 = text3 + text2 + a.vArrayName;
							text2 = " | ";
							foreach (scmsVariable item2 in (from l in source2
								where l.vArrayId == a.vArrayId
								orderby l.vAddTime
								select l).ToList())
							{
								int num4 = 0;
								IRow row6 = sheet3.CreateRow(num2);
								row6.CreateCell(num4++).SetCellValue(num2);
								row6.CreateCell(num4++).SetCellValue(d.pName);
								row6.CreateCell(num4++).SetCellValue(a.vArrayName);
								row6.CreateCell(num4++).SetCellValue(item2.vName);
								row6.CreateCell(num4++).SetCellValue(item2.vDesc);
								row6.CreateCell(num4++).SetCellValue(item2.vDataType);
								row6.CreateCell(num4++).SetCellValue(item2.vAddress);
								row6.CreateCell(num4++).SetCellValue(VariableManageViewModel.GetModeToString(item2.vMode));
								row6.CreateCell(num4++).SetCellValue(item2.vInterval);
								if (ProtocolDataType.IsTextDataType(item2.vDataType))
								{
									row6.CreateCell(num4++).SetCellValue(item2.vStringLength);
								}
								else
								{
									row6.CreateCell(num4++).SetCellValue("");
								}
								string cellValue;
								string cellValue2;
								if (ProtocolDataType.IsNmericalDataType(item2.vDataType))
								{
									cellValue = item2.vZoom;
									cellValue2 = item2.vDigit;
								}
								else
								{
									cellValue = "";
									cellValue2 = "";
								}
								row6.CreateCell(num4++).SetCellValue(cellValue);
								row6.CreateCell(num4++).SetCellValue(cellValue2);
								row6.CreateCell(num4++).SetCellValue(VariableManageViewModel.GetStringRule(item2.vRule));
								num2++;
							}
						}
						num++;
					}
				}
				else
				{
					MainWindow.Dispatcher.Invoke(() =>
					{
						SYCMessageBox.Show("未建设备、变量组和变量！");
					});
				}
				FileStream fileStream = File.OpenWrite(fileName);
				xSSFWorkbook.Write(fileStream);
				fileStream.Close();
				MainWindow.Dispatcher.Invoke(() =>
				{
					SYCMessageBox.Show("导出成功！");
				});
			}).Start();
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("导出失败！");
			SYCLog.Error("IO变量整体导出出错！", exception);
		}
	}

	private async Task VariableWholeImport(ImportProgressViewModel progress, Guid siotId)
	{
		try
		{
			if (CurrentTreeItem == null)
			{
				return;
			}
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
			openFileDialog.Filter = "(*.xlsx,*.xls)|*.xlsx;*.xls";
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			WindowManager.ShowWindow(progress);
			string fileName = openFileDialog.FileName;
			try
			{
				File.OpenWrite(fileName).Close();
			}
			catch
			{
				SYCMessageBox.Show("文件被占用！");
				return;
			}
			FileStream fileStream = File.OpenRead(fileName);
			IWorkbook workbook = ((!Path.GetExtension(fileName).ToLower().Equals(".xlsx")) ? ((IWorkbook)new HSSFWorkbook(fileStream)) : ((IWorkbook)new XSSFWorkbook((Stream)fileStream)));
			fileStream.Close();
			ISheet sheet1 = workbook.GetSheet("设备");
			if (sheet1 == null)
			{
				SYCMessageBox.Show("缺少工作表【设备】！");
				return;
			}
			ISheet sheet3 = workbook.GetSheet("变量组");
			if (sheet3 == null)
			{
				SYCMessageBox.Show("缺少工作表【变量组】！");
				return;
			}
			ISheet sheet4 = workbook.GetSheet("变量");
			if (sheet4 == null)
			{
				SYCMessageBox.Show("缺少工作表【变量】！");
				return;
			}
			NodeDbContext db = new NodeDbContext(siotId);
			BaseDbContext basedb = new BaseDbContext();
			List<scmsTree> oldTreeNodes = basedb.scmsTree.ToList();
			List<scmsTree> newTreeNodes = new List<scmsTree>();
			List<scmsPLC> oldPlcs = db.scmsPLC.ToList();
			List<scmsPLCInfo> oldPlcInfos = db.scmsPLCInfo.ToList();
			List<scmsPLC> newPlcs = new List<scmsPLC>();
			List<scmsPLCInfo> newPlcInfos = new List<scmsPLCInfo>();
			List<scmsVariableArray> oldArrays = db.scmsVariableArray.ToList();
			List<scmsVariableArray> newArrays = new List<scmsVariableArray>();
			List<scmsVariableArray> updateArrays = new List<scmsVariableArray>();
			progress.TryUpdate(ProgressName.Device, 0, sheet1.LastRowNum);
			progress.TryUpdate(ProgressName.Variable, 0, sheet4.LastRowNum);
			List<scmsInnerVariable> updateInnerVars = new List<scmsInnerVariable>();
			await Task.Run(() =>
			{
				DateTime createTime = DateTime.Now;
				Dictionary<string, Dictionary<string, bool>> dictionary = new Dictionary<string, Dictionary<string, bool>>();
				for (int i = 1; i <= sheet1.LastRowNum; i++)
				{
					IRow row = sheet1.GetRow(i);
					if (row != null)
					{
						ICell cell = row.GetCell(1);
						string proName = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Replace(" ", ""));
						cell = row.GetCell(2);
						string deviceName = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row.GetCell(3);
						string text = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row.GetCell(4);
						string deviceSupplier = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row.GetCell(5);
						string deviceModel = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Trim());
						cell = row.GetCell(6);
						string text2 = ((cell == null || cell.ToString() == null || cell.ToString().Trim() == "") ? null : cell.ToString().Replace(" ", ""));
						if (proName != null || deviceName != null || text != null || deviceSupplier != null || deviceModel != null || text2 != null)
						{
							if (proName == null)
							{
								SYCMessageBox.Show($"请输入工作表【设备】第<{i + 1}>行【协议名】！");
								return;
							}
							ProtocalModel protocalModelByKey = ProtocalManagementHelper.Instance.GetProtocalModelByKey(proName);
							if (protocalModelByKey == null)
							{
								SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行【协议名】<{proName}>不正确，请先导入驱动！");
								return;
							}
							if (DeviceFactoryHelper.IsAutoDataProtocal(protocalModelByKey.protocalName))
							{
								SYCMessageBox.Show(string.Format($"工作表【设备】第<{i + 1}>行<{protocalModelByKey.protocalName}>协议类型的设备不支持导入，将跳过该设备！"));
							}
							else
							{
								if (deviceName == null)
								{
									SYCMessageBox.Show($"请输入工作表【设备】第<{i + 1}>行【设备名】！");
									return;
								}
								if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(deviceName, out var Info))
								{
									SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行【设备名】<{deviceName}>格式不正确，{Info}！");
									return;
								}
								scmsPLC scmsPLC2 = oldPlcs.FirstOrDefault((scmsPLC l) => l.pName == deviceName && l.pProtocal != proName);
								if (scmsPLC2 != null)
								{
									if (ProtocalManagementHelper.Instance.GetProtocalType(scmsPLC2.pProtocal) == "COM")
									{
										SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行【设备名】<{scmsPLC2.pName}>已占用");
									}
									else
									{
										SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行【设备名】<{scmsPLC2.pName}>已存在其他协议中");
									}
									return;
								}
								scmsPLC newPlc = newPlcs.FirstOrDefault((scmsPLC l) => l.pName == deviceName);
								if (newPlc != null)
								{
									SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行【设备名】存在重复，请在工作表中删除一个！");
									return;
								}
								bool flag = false;
								newPlc = oldPlcs.FirstOrDefault((scmsPLC l) => l.pName == deviceName);
								if (newPlc == null)
								{
									Guid guid = Guid.NewGuid();
									newPlc = new scmsPLC
									{
										pId = guid,
										pName = deviceName,
										pDesc = text,
										pSupplier = deviceSupplier,
										pModel = deviceModel,
										pProtocal = proName
									};
									scmsTree item2 = new scmsTree
									{
										nodeId = guid,
										nodeName = deviceName,
										nodeFatherId = CurrentTreeItem.ID,
										nodeType = "array",
										createTime = createTime
									};
									createTime = createTime.AddSeconds(1.0);
									newPlcs.Add(newPlc);
									newTreeNodes.Add(item2);
									flag = true;
								}
								else
								{
									newPlc.pDesc = text;
									newPlc.pSupplier = deviceSupplier;
									newPlc.pModel = deviceModel;
								}
								if (deviceSupplier == null)
								{
									SYCMessageBox.Show($"请输入工作表【设备】第<{i + 1}>行【设备厂家】！");
									return;
								}
								bool flag2 = false;
								if (protocalModelByKey.protocalSuppiler == null || protocalModelByKey.protocalSuppiler.Count == 0)
								{
									if (deviceSupplier == "通用")
									{
										flag2 = true;
									}
								}
								else
								{
									flag2 = protocalModelByKey.protocalSuppiler.FirstOrDefault((ProtocalSuppiler p) => p.key == deviceSupplier) != null;
								}
								if (!flag2)
								{
									SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行【设备厂家】<{deviceSupplier}>内容不正确！");
									return;
								}
								if (deviceModel == null)
								{
									SYCMessageBox.Show($"请输入工作表【设备】第<{i + 1}>行【设备型号】！");
									return;
								}
								bool flag3 = false;
								if (protocalModelByKey.protocalSuppiler == null || protocalModelByKey.protocalSuppiler.Count == 0 || protocalModelByKey.protocalSuppiler.Where((ProtocalSuppiler p) => p.model != null).Count() == 0)
								{
									if (deviceModel == "通用")
									{
										flag3 = true;
									}
								}
								else
								{
									List<string> list = new List<string>();
									foreach (ProtocalSuppiler item6 in protocalModelByKey.protocalSuppiler)
									{
										if (item6.model != null)
										{
											list.AddRange(item6.model.Select((SuppilerModel p) => p.key));
										}
									}
									flag3 = list.Count == 0 || list.FirstOrDefault((string p) => p == deviceModel) != null;
								}
								if (!flag3)
								{
									SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行【设备型号】<{deviceModel}>内容不正确！");
									return;
								}
								if (text2 == null)
								{
									SYCMessageBox.Show($"请输入工作表【设备】第<{i + 1}>行【设备参数】！");
									return;
								}
								List<scmsPLCInfo> scmsPLCInfoList = new List<scmsPLCInfo>();
								string text3 = null;
								Func<ProtocalParam, string, string> func = null;
								string pProtocal = newPlc.pProtocal;
								ProtocalModel protocalModelByKey2 = ProtocalManagementHelper.Instance.GetProtocalModelByKey(pProtocal, deepCopy: false);
								if (protocalModelByKey2?.protocalType == "COM")
								{
									text3 = WholeImportHelper.ModbusSerialParas(text2, ref scmsPLCInfoList, newPlc.pId, deviceName, pProtocal, protocalModelByKey2.siteParam);
								}
								text3 = WholeImportHelper.CommonDeviceParas(pProtocal, text2, ref scmsPLCInfoList, newPlc.pId, func);
								if (text3 != null)
								{
									SYCMessageBox.Show($"工作表【设备】第<{i + 1}>行{text3}！");
									return;
								}
								if (ProtocalManagementHelper.Instance.GetProtocalType(pProtocal) == "COM")
								{
									string port = scmsPLCInfoList.FirstOrDefault((scmsPLCInfo p) => p.pParam == "Port")?.pParamValue;
									if (!string.IsNullOrEmpty(newPlcInfos.FirstOrDefault((scmsPLCInfo p) =>
									{
										if (p.pParam == "Port" && port == p.pParamValue && p.pId != newPlc.pId)
										{
											scmsPLC scmsPLC5 = newPlcs.FirstOrDefault((scmsPLC o) => o.pId == p.pId);
											if (scmsPLC5 != null && ProtocalManagementHelper.Instance.GetProtocalType(scmsPLC5.pProtocal) == "COM")
											{
												return true;
											}
										}
										return false;
									})?.pParamValue))
									{
										SYCMessageBox.Show(string.Format("工作表【设备】第<{0}>行{1}！", i + 1, "端口号已在当前文档中存在"));
										return;
									}
									if (!string.IsNullOrEmpty(oldPlcInfos.FirstOrDefault((scmsPLCInfo p) =>
									{
										if (p.pParam == "Port" && port == p.pParamValue && p.pId != newPlc.pId)
										{
											scmsPLC scmsPLC5 = oldPlcs.FirstOrDefault((scmsPLC o) => o.pId == p.pId);
											if (scmsPLC5 != null && ProtocalManagementHelper.Instance.GetProtocalType(scmsPLC5.pProtocal) == "COM")
											{
												return true;
											}
										}
										return false;
									})?.pParamValue))
									{
										SYCMessageBox.Show(string.Format("工作表【设备】第<{0}>行{1}！", i + 1, "端口号已在系统中存在"));
										return;
									}
									scmsInnerVariableArray iVArray;
									if (flag)
									{
										if (db.scmsInnerVariableArray.FirstOrDefault((scmsInnerVariableArray e) => e.vArrayName == deviceName && e.BelongDeviceId == null) != null)
										{
											SYCMessageBox.Show($"【内部变量组】<{deviceName}>在系统中已存在，请先删除！");
											return;
										}
										iVArray = new scmsInnerVariableArray
										{
											vArrayId = Guid.NewGuid(),
											vArrayName = deviceName,
											BelongDeviceId = newPlc.pId
										};
										db.scmsInnerVariableArray.Add(iVArray);
										db.scmsInnerVariableArray.FirstOrDefault((scmsInnerVariableArray e) => e.vArrayId == iVArray.vArrayId);
										scmsTree item3 = new scmsTree
										{
											nodeId = iVArray.vArrayId,
											nodeName = deviceName,
											nodeFatherId = FindInnerVarNode().ID,
											nodeType = "innerVariableList",
											createTime = createTime
										};
										createTime = createTime.AddSeconds(1.0);
										newTreeNodes.Add(item3);
									}
									else
									{
										iVArray = db.scmsInnerVariableArray.FirstOrDefault((scmsInnerVariableArray e) => e.vArrayName == deviceName);
									}
									long addTime = WholeImportHelper.GetTimeStamp();
									short num = (short)((short)oldPlcInfos.Count + 1);
									int num2 = oldPlcInfos.Count((scmsPLCInfo e) => e.pId == newPlc.pId && DeviceModbusSerialHelper.IsAddr(e.pParam));
									Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
									dictionary.Add(deviceName, dictionary2);
									foreach (scmsPLCInfo info_ in scmsPLCInfoList.Where((scmsPLCInfo e) => DeviceModbusSerialHelper.IsAddr(e.pParam)))
									{
										if (num2 >= 32)
										{
											SYCMessageBox.Show($"{deviceName},最多只能添加32个站点！");
											return;
										}
										scmsPLCInfo scmsPLCInfo2 = oldPlcInfos.FirstOrDefault((scmsPLCInfo l) => l.pId == newPlc.pId && DeviceModbusSerialHelper.IsAddr(l.pParam) && l.pParamValue == info_.pParamValue);
										scmsPLCInfo oldinfo_sameid = oldPlcInfos.FirstOrDefault((scmsPLCInfo l) => l.pId == newPlc.pId && DeviceModbusSerialHelper.IsAddr(l.pParam) && l.pParam.Split('_')[1] == info_.pParam.Split('_')[1]);
										string oldPort = oldPlcInfos.FirstOrDefault((scmsPLCInfo l) => l.pId == newPlc.pId && l.pParam == "Port")?.pParamValue;
										if (scmsPLCInfo2 != null)
										{
											updateInnerVars.AddRange(DeviceModbusSerialHelper.UpdateInner(db, pProtocal, oldPort, scmsPLCInfo2.pParam.Split('_')[1], port, info_.pParam.Split('_')[1]));
											scmsPLCInfo2.pParam = info_.pParam;
										}
										else if (oldinfo_sameid != null)
										{
											scmsVariableArray scmsVariableArray2 = oldArrays.FirstOrDefault((scmsVariableArray p) => p.pSite == oldinfo_sameid.pParamValue);
											if (scmsVariableArray2 != null)
											{
												scmsVariableArray2.pSite = info_.pParamValue;
												updateArrays.Add(scmsVariableArray2);
											}
											oldinfo_sameid.pParamValue = info_.pParamValue;
										}
										else
										{
											num2++;
											info_.pParamSort = num++;
											db.scmsPLCInfo.Add(info_);
											if (iVArray != null)
											{
												updateInnerVars.AddRange(DeviceModbusSerialHelper.NewInnerVar(db, pProtocal, iVArray.vArrayId, port, info_.pParam.Split('_')[1], ref addTime));
											}
										}
										dictionary2.Add(info_.pParamValue, value: false);
									}
									scmsPLCInfoList = scmsPLCInfoList.Where((scmsPLCInfo e) => !DeviceModbusSerialHelper.IsAddr(e.pParam)).ToList();
								}
								if (flag)
								{
									newPlcInfos.AddRange(scmsPLCInfoList);
								}
								else
								{
									foreach (scmsPLCInfo info_2 in scmsPLCInfoList)
									{
										scmsPLCInfo scmsPLCInfo3 = oldPlcInfos.FirstOrDefault((scmsPLCInfo l) => l.pId == info_2.pId && l.pParam == info_2.pParam);
										if (scmsPLCInfo3 != null)
										{
											scmsPLCInfo3.pParamValue = info_2.pParamValue;
										}
									}
								}
								if (!progress.TryUpdate(ProgressName.Device, i, sheet1.LastRowNum))
								{
									return;
								}
							}
						}
					}
				}
				if (newPlcs.Count <= 0 || GlobalPointsClass.GetInstance(siotId).ContinueConfigOutofDevice(newPlcs.Count))
				{
					for (int num3 = 1; num3 <= sheet3.LastRowNum; num3++)
					{
						IRow row2 = sheet3.GetRow(num3);
						if (row2 != null)
						{
							ICell cell2 = row2.GetCell(1);
							string deviceName2 = ((cell2 == null || cell2.ToString() == null || cell2.ToString().Trim() == "") ? null : cell2.ToString().Trim());
							cell2 = row2.GetCell(2);
							string groupName = ((cell2 == null || cell2.ToString() == null || cell2.ToString().Trim() == "") ? null : cell2.ToString().Trim());
							cell2 = row2.GetCell(3);
							string text4 = ((cell2 == null || cell2.ToString() == null || cell2.ToString().Trim() == "") ? null : cell2.ToString().Trim());
							if (string.IsNullOrEmpty(deviceName2))
							{
								SYCMessageBox.Show($"请输入工作表【变量组】第<{num3 + 1}>行【设备名】！");
								return;
							}
							if (string.IsNullOrEmpty(groupName))
							{
								SYCMessageBox.Show($"请输入工作表【变量组】第<{num3 + 1}>行【组名】！");
								return;
							}
							scmsPLC scmsPLC3 = oldPlcs.FirstOrDefault((scmsPLC l) => l.pName == deviceName2);
							if (scmsPLC3 == null)
							{
								scmsPLC3 = newPlcs.FirstOrDefault((scmsPLC l) => l.pName == deviceName2);
								if (scmsPLC3 == null)
								{
									SYCMessageBox.Show($"工作表【变量组】第<{num3 + 1}>行【设备名】<{deviceName2}>不存在！");
									return;
								}
							}
							if (!(ProtocalManagementHelper.Instance.GetProtocalType(scmsPLC3.pProtocal) == "COM") && !string.IsNullOrEmpty(text4))
							{
								SYCMessageBox.Show($"工作表【变量组】第<{num3 + 1}>行变量组<{groupName}>对应的设备类型不支持【站点名称】，请删除站点名称内容！");
								return;
							}
							if (!DeviceFactoryHelper.IsAutoDataProtocal(scmsPLC3.pProtocal))
							{
								if (newArrays.FirstOrDefault((scmsVariableArray l) => l.vArrayName == groupName) != null)
								{
									SYCMessageBox.Show($"工作表【变量组】第<{num3 + 1}>行【组名】<{groupName}>已在工作表上文中存在，请只保留一个！");
									return;
								}
								if (dictionary.ContainsKey(deviceName2))
								{
									if (!dictionary[scmsPLC3.pName].ContainsKey(text4))
									{
										SYCMessageBox.Show($"工作表【变量组】第<{num3 + 1}>行【站点名】<{groupName}> 与对应设备站点名称不一致！");
										return;
									}
									dictionary[scmsPLC3.pName][groupName] = true;
								}
								scmsVariableArray scmsVariableArray3 = oldArrays.FirstOrDefault((scmsVariableArray l) => l.vArrayName == groupName);
								if (scmsVariableArray3 != null)
								{
									if (scmsPLC3.pId != scmsVariableArray3.pId)
									{
										SYCMessageBox.Show($"工作表【变量组】第<{num3 + 1}>行【组名】<{groupName}>系统中另一个设备中已存在，请删除该变量组！");
										return;
									}
								}
								else
								{
									Guid guid2 = Guid.NewGuid();
									scmsVariableArray3 = new scmsVariableArray
									{
										vArrayId = guid2,
										pId = scmsPLC3.pId,
										vArrayName = groupName,
										pSite = text4
									};
									scmsTree item4 = new scmsTree
									{
										nodeId = guid2,
										nodeName = groupName,
										nodeFatherId = scmsPLC3.pId,
										nodeType = "variablelist",
										createTime = createTime
									};
									createTime = createTime.AddSeconds(1.0);
									newArrays.Add(scmsVariableArray3);
									newTreeNodes.Add(item4);
								}
							}
						}
					}
					List<scmsVariable> source = db.scmsVariable.ToList();
					List<scmsInnerVariable> source2 = db.scmsInnerVariable.ToList();
					List<scmsVariable> list2 = new List<scmsVariable>();
					List<scmsInnerVariable> entities = new List<scmsInnerVariable>();
					long num4 = WholeImportHelper.GetTimeStamp();
					for (int num5 = 1; num5 <= sheet4.LastRowNum; num5++)
					{
						scmsVariable newV = new scmsVariable();
						IRow row3 = sheet4.GetRow(num5);
						if (row3 != null)
						{
							int num6 = 0;
							ICell cell3 = row3.GetCell(++num6);
							string deviceName3 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Trim());
							cell3 = row3.GetCell(++num6);
							string groupName2 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Trim());
							cell3 = row3.GetCell(++num6);
							string vName = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Replace(" ", ""));
							cell3 = row3.GetCell(++num6);
							string text5 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Trim());
							cell3 = row3.GetCell(++num6);
							string text6 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Replace(" ", ""));
							cell3 = row3.GetCell(++num6);
							string text7 = ((cell3 == null || cell3.ToString() == null) ? null : cell3.ToString());
							cell3 = row3.GetCell(++num6);
							string strMode = ((cell3 == null) ? "" : cell3.ToString().Trim());
							cell3 = row3.GetCell(++num6);
							string text8 = ((cell3 == null) ? "" : cell3.ToString().Trim());
							cell3 = row3.GetCell(++num6);
							string text9 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Replace(" ", ""));
							cell3 = row3.GetCell(++num6);
							string text10 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Replace(" ", ""));
							cell3 = row3.GetCell(++num6);
							string text11 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Replace(" ", ""));
							cell3 = row3.GetCell(++num6);
							string text12 = ((cell3 == null || cell3.ToString() == null || cell3.ToString().Trim() == "") ? null : cell3.ToString().Replace(" ", ""));
							if (deviceName3 != null || groupName2 != null || vName != null || text5 != null || text6 != null || text7 != null || text9 != null || text10 != null || text11 != null || text12 != null)
							{
								if (deviceName3 == null)
								{
									SYCMessageBox.Show($"请输入工作表【变量】第<{num5 + 1}>行【设备名】！");
									return;
								}
								scmsPLC scmsPLC4 = oldPlcs.FirstOrDefault((scmsPLC l) => l.pName == deviceName3);
								if (scmsPLC4 == null)
								{
									scmsPLC4 = newPlcs.FirstOrDefault((scmsPLC l) => l.pName == deviceName3);
									if (scmsPLC4 == null)
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【设备名】<{deviceName3}>不存在！");
										return;
									}
								}
								if (!DeviceFactoryHelper.IsAutoDataProtocal(scmsPLC4.pProtocal))
								{
									if (groupName2 == null)
									{
										SYCMessageBox.Show($"请输入工作表【变量】第<{num5 + 1}>行【组名】！");
										return;
									}
									scmsVariableArray scmsVariableArray4 = oldArrays.FirstOrDefault((scmsVariableArray l) => l.vArrayName == groupName2);
									if (scmsVariableArray4 == null)
									{
										scmsVariableArray4 = newArrays.FirstOrDefault((scmsVariableArray l) => l.vArrayName == groupName2);
										if (scmsVariableArray4 == null)
										{
											SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【组名】<{groupName2}>不存在！");
											return;
										}
									}
									if (scmsVariableArray4.pId != scmsPLC4.pId)
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【设备名】<{deviceName3}>中不含【组名】<{groupName2}>！");
										return;
									}
									newV.vArrayId = scmsVariableArray4.vArrayId;
									if (vName == null)
									{
										SYCMessageBox.Show($"请输入工作表【变量】第<{num5 + 1}>行【变量名】！");
										return;
									}
									if (!Regex.IsMatch(vName, "^[a-zA-Z_][A-Za-z0-9_.]*$"))
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【变量名】<{vName}>格式错误，只能输入字母、数字、下划线、点，且只能以字母或下划线开头！");
										return;
									}
									if (list2.FirstOrDefault((scmsVariable l) => l.vName == vName) != null)
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【变量名】<{vName}>在工作表中重复存在，请删除其中一个！");
										return;
									}
									if (source2.FirstOrDefault((scmsInnerVariable l) => l.vName == vName) != null)
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【变量名】<{vName}>在系统内部变量中已存在，不能重复添加！");
										return;
									}
									bool flag4 = false;
									scmsVariable scmsVariable2 = source.FirstOrDefault((scmsVariable l) => l.vName == vName);
									if (scmsVariable2 != null)
									{
										if (scmsVariable2.vArrayId != newV.vArrayId)
										{
											SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【变量名】<{vName}>已存在系统另一变量组中，不能重复添加！");
											return;
										}
										flag4 = true;
										newV.vId = scmsVariable2.vId;
									}
									else
									{
										newV.vId = Guid.NewGuid();
									}
									newV.vName = vName;
									newV.vDesc = text5;
									if (text6 == null)
									{
										SYCMessageBox.Show($"请输入工作表【变量】第<{num5 + 1}>行【数据类型】！");
										return;
									}
									List<string> list3 = new List<string>();
									string argModel = "*";
									if (scmsPLC4.pModel != "通用")
									{
										argModel = scmsPLC4.pModel;
									}
									list3 = ProtocalManagementHelper.Instance.GetDataTypes(scmsPLC4.pProtocal, argModel);
									if (list3 == null)
									{
										list3 = ProtocolDataType.Common;
									}
									bool flag5 = true;
									string pProtocal2 = scmsPLC4.pProtocal;
									if ((pProtocal2 == "Focas2" || pProtocal2 == "Syntec_RemoteAPI") && groupName2.StartsWith(MachineVariableHelper.AutoArrayNamePrefix))
									{
										list3 = MachineVariableHelper.GetMachineVariableDataTypes(GetFileName(scmsPLC4.pProtocal));
										flag5 = false;
									}
									if (!list3.Contains(text6))
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行，【协议】<{scmsPLC4.pProtocal}>无【数据类型】<{text6}>，请重新输入！");
										return;
									}
									newV.vDataType = text6;
									int result = 0;
									if (ProtocolDataType.IsTextDataType(text6) & flag5)
									{
										if (text9 == null)
										{
											SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【数据类型】为<{text6}>，字符长度不能为空！");
											return;
										}
										int num7 = 255;
										if (text6 == "ASCII字符集")
										{
											num7 = 256;
										}
										if (!int.TryParse(text9, out result) || result <= 0 || result > num7)
										{
											SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【字符长度】字段格式错误，输入范围为1-{num7}的整数！");
											return;
										}
										newV.vStringLength = result.ToString();
									}
									if (text7 == null)
									{
										SYCMessageBox.Show($"请输入工作表【变量】第<{num5 + 1}>行【变量地址】！");
										return;
									}
									bool flag6 = ProtocolAddress.ValidateAddress(scmsPLC4.pProtocal, text6, text7, result, scmsPLC4.pSupplier, scmsPLC4.pModel);
									if (scmsPLC4.pProtocal == "Syntec_RemoteAPI" && !groupName2.StartsWith(MachineVariableHelper.AutoArrayNamePrefix))
									{
										flag6 = Regex.IsMatch(text7, "^[a-zA-Z_][A-Za-z0-9_.]*$");
									}
									if (!flag6)
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【协议】<{scmsPLC4.pProtocal}>【数据类型】为<{text6}>的【变量地址】<{text7}>格式不正确！");
										return;
									}
									if (scmsPLC4.pProtocal == "EtherNet/IP_CIP")
									{
										string text13 = text7.Split(';').SingleOrDefault((string it) => it.Contains("字符长度"));
										if (text13 != null)
										{
											string[] array = text13.Split(':');
											newV.vStringLength = array[1];
										}
									}
									newV.vAddress = text7;
									if (string.IsNullOrEmpty(strMode))
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【读写访问】字段为空，导入失败！");
										return;
									}
									if (VariableManageViewModel.ModeDescList.FirstOrDefault((Tuple<int, string> p) => p.Item2 == strMode) == null)
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行，【读写访问】不正确，请查询使用系统支持的读写访问！");
										return;
									}
									newV.vMode = VariableManageViewModel.GetModeFromString(strMode);
									int result2 = 1000;
									if (string.IsNullOrWhiteSpace(text8))
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【采集间隔】字段为空，导入失败！");
										return;
									}
									if (!int.TryParse(text8, out result2) || result2 < 10 || result2 > 10000)
									{
										SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行，【采集间隔】字段格式不正确，请输入10~10000之间10的倍数！");
										return;
									}
									newV.vInterval = VariableManageViewModel.RoundUpInterval(result2);
									if (ProtocolDataType.IsNmericalDataType(text6))
									{
										double result3;
										if (string.IsNullOrEmpty(text10))
										{
											text10 = "1";
										}
										else if (!double.TryParse(text10, out result3))
										{
											SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【缩放比】格式错误，请输入正确的浮点数！");
											return;
										}
										newV.vZoom = text10;
										if (string.IsNullOrEmpty(text11))
										{
											text11 = ((!ProtocolDataType.IsRealDataType(text6)) ? "0" : "");
										}
										else
										{
											if (!uint.TryParse(text11, out var result4))
											{
												SYCMessageBox.Show($"工作表【变量】第<{num5 + 1}>行【小数位数】格式错误，请输入正确的非负整数！");
												return;
											}
											text11 = result4.ToString();
										}
										newV.vDigit = text11;
									}
									else
									{
										newV.vZoom = "";
										newV.vDigit = "";
									}
									if (string.IsNullOrEmpty(text12) & flag5)
									{
										SYCMessageBox.Show($"请输入工作表【变量】第<{num5 + 1}>行【读写规则】！");
										return;
									}
									List<string> ruleList = VariableManageViewModel.GetRuleList(text6);
									if (!ruleList.Contains(text12) & flag5)
									{
										SYCMessageBox.Show(string.Format("工作表【变量】第<{0}>行，【读写规则】<{1}>不正确，请输入系统支持的读写规则，如：{2}！", num5 + 1, text12, string.Join("、", ruleList)));
										return;
									}
									newV.vRule = VariableManageViewModel.GetIntRule(text12);
									if (flag4)
									{
										_ = newV.vName;
										scmsVariable scmsVariable3 = source.SingleOrDefault((scmsVariable l) => l.vId == newV.vId);
										if (scmsVariable3 != null)
										{
											scmsVariable3.vDesc = newV.vDesc;
											scmsVariable3.vDataType = newV.vDataType;
											scmsVariable3.vAddress = newV.vAddress;
											scmsVariable3.vStringLength = newV.vStringLength;
											scmsVariable3.vZoom = newV.vZoom;
											scmsVariable3.vDigit = newV.vDigit;
											scmsVariable3.vRule = newV.vRule;
											scmsVariable3.vMode = newV.vMode;
											scmsVariable3.vInterval = newV.vInterval;
										}
									}
									else
									{
										newV.vAddTime = num4;
										list2.Add(newV);
										num4++;
									}
									if (!progress.TryUpdate(ProgressName.Variable, num5, sheet4.LastRowNum))
									{
										return;
									}
								}
							}
						}
					}
					if (list2.Count <= 0 || GlobalPointsClass.GetInstance(siotId).ContinueConfig(list2.Count, "已超出点数限制，将无法启动数采，是否继续导入"))
					{
						if (newTreeNodes.Any((scmsTree e) => e.nodeType == "innerVariableList"))
						{
							foreach (scmsTree item7 in newTreeNodes.Where((scmsTree e) => e.nodeType == "innerVariableList"))
							{
								basedb.scmsTree.Add(item7);
							}
						}
						if (updateInnerVars.Any())
						{
							List<scmsInnerVariable> list4 = db.scmsInnerVariable.ToList();
							foreach (scmsInnerVariable item5 in updateInnerVars)
							{
								scmsInnerVariable scmsInnerVariable2 = list4.FirstOrDefault((scmsInnerVariable e) => e.vId == item5.vId);
								if (scmsInnerVariable2 != null)
								{
									scmsInnerVariable2.vName = item5.vName;
								}
								else
								{
									list4.Add(item5);
								}
							}
							IGrouping<string, scmsInnerVariable> grouping = (from e in list4
								group e by e.vName).FirstOrDefault((IGrouping<string, scmsInnerVariable> e) => e.Count() > 1);
							if (grouping != null)
							{
								SYCMessageBox.Show("【内部变量】<" + grouping.Key + ">在系统中已存在，请先删除！");
								return;
							}
						}
						newTreeNodes.AddRange(oldTreeNodes);
						newPlcs.AddRange(oldPlcs);
						newArrays.AddRange(oldArrays);
						int num8 = oldPlcs.Count;
						Guid systemVariableGroupId = FindSystemVariableGroupId(CurrentTreeItem);
						foreach (scmsPLC plc in newPlcs)
						{
							if (!oldPlcs.Contains(plc))
							{
								db.scmsPLC.Add(plc);
								num8++;
								scmsTree scmsTree2 = newTreeNodes.SingleOrDefault((scmsTree l) => l.nodeId == plc.pId);
								if (scmsTree2 != null)
								{
									basedb.scmsTree.Add(scmsTree2);
								}
								List<scmsPLCInfo> entities2 = newPlcInfos.Where((scmsPLCInfo l) => l.pId == plc.pId).ToList();
								db.scmsPLCInfo.AddRange(entities2);
								AddDeviceStatusSystemVariable(db, systemVariableGroupId, plc.pId, plc.pName, num8);
							}
							DateTime createTime2 = DateTime.Now;
							foreach (IGrouping<string, scmsVariableArray> item8 in from p in newArrays.Where((scmsVariableArray l) => l.pId == plc.pId).ToList()
								group p by p.pSite)
							{
								scmsTree scmsTree3 = null;
								if (!string.IsNullOrEmpty(item8.Key))
								{
									scmsTree3 = new scmsTree
									{
										nodeId = Guid.NewGuid(),
										nodeName = item8.Key,
										nodeType = "site",
										createTime = createTime2
									};
									createTime2 = createTime2.AddSeconds(1.0);
								}
								foreach (scmsVariableArray group in item8)
								{
									if (!oldArrays.Contains(group))
									{
										db.scmsVariableArray.Add(group);
										scmsTree scmsTree4 = newTreeNodes.SingleOrDefault((scmsTree l) => l.nodeId == group.vArrayId);
										if (scmsTree3 != null)
										{
											scmsTree3.nodeFatherId = scmsTree4.nodeFatherId;
											scmsTree4.nodeFatherId = scmsTree3.nodeId;
											newTreeNodes.Add(scmsTree3);
											basedb.scmsTree.Add(scmsTree3);
										}
										if (scmsTree4 != null)
										{
											basedb.scmsTree.Add(scmsTree4);
										}
									}
								}
							}
						}
						foreach (scmsVariableArray array2 in updateArrays)
						{
							scmsTree scmsTree5 = oldTreeNodes.SingleOrDefault((scmsTree l) => l.nodeId == array2.vArrayId);
							if (scmsTree5 != null)
							{
								scmsTree5.nodeName = array2.vArrayName;
								basedb.scmsTree.AddOrUpdate(scmsTree5);
							}
							db.scmsVariableArray.AddOrUpdate(array2);
						}
						db.SaveChanges();
						int num9 = 5000;
						double num10 = Math.Ceiling((double)list2.Count * 1.0 / (double)num9);
						for (int num11 = 0; (double)num11 < num10; num11++)
						{
							db.scmsVariable.AddRange(list2.Skip(num11 * num9).Take(num9));
							db.SaveChanges();
						}
						db.scmsInnerVariable.AddRange(entities);
						basedb.SaveChanges();
						GlobalPointsClass.GetInstance(siotId).RefreshNowPointCount();
						progress.Finish("已完成变量整体导入");
						while (progress.ScreenState != ScreenState.Closed)
						{
						}
					}
				}
			});
			if (!progress.IsFinish)
			{
				return;
			}
			TreeItem innerNode = FindInnerVarNode();
			foreach (scmsTree pn in newTreeNodes.Where((scmsTree e) => e.nodeType == "innerVariableList" && e.nodeFatherId == innerNode.ID))
			{
				TreeItem item = new TreeItem
				{
					ID = pn.nodeId,
					Name = pn.nodeName,
					ItemType = pn.nodeType,
					Parent = innerNode,
					Childern = new ObservableCollection<TreeItem>()
				};
				if (innerNode.Childern.SingleOrDefault((TreeItem l) => l.ID == pn.nodeId) == null)
				{
					innerNode.Childern.Add(item);
				}
			}
			DeviceModbusSerialHelper.SortAllInnerArray(siotId);
			DeviceModbusSerialHelper.SortTreeItem(innerNode);
			BulidDeviceTreeItems(newTreeNodes, CurrentTreeItem);
			try
			{
				if (EventAggregator != null)
				{
					EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "UpdateInnerVariable"
					});
					EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "UpdateIOVariable"
					});
					EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "UpdateSystemVariable"
					});
					EventAggregator.Publish(new UpdateTabPages
					{
						Mark = "Mark_Update",
						Value = null
					});
				}
			}
			catch (Exception)
			{
			}
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("导入失败！");
			SYCLog.Error("IO变量整体导入出错", exception);
		}
	}

	private void BulidDeviceTreeItems(List<scmsTree> newTreeNodes, TreeItem currentTreeItem)
	{
		foreach (scmsTree dn in newTreeNodes.Where((scmsTree p) => p.nodeFatherId == currentTreeItem.ID))
		{
			TreeItem treeItem = new TreeItem
			{
				ID = dn.nodeId,
				Name = dn.nodeName,
				ItemType = dn.nodeType,
				Parent = currentTreeItem,
				Childern = new ObservableCollection<TreeItem>()
			};
			TreeItem treeItem2 = currentTreeItem.Childern.SingleOrDefault((TreeItem l) => l.ID == dn.nodeId);
			if (treeItem2 == null)
			{
				currentTreeItem.Childern.Add(treeItem);
			}
			else
			{
				treeItem = treeItem2;
			}
			BulidDeviceTreeItems(newTreeNodes, treeItem);
		}
	}

	private void IntefaceImport(Guid siotId)
	{
		if (!IntefaceConfigImportExportHelper.Import(siotId, out var newGroups))
		{
			return;
		}
		TreeItem treeItem = TreeList?.FirstOrDefault()?.Childern?.FirstOrDefault().Childern.FirstOrDefault((TreeItem e) => e.ItemType == "GatewayNode" && e.ID == siotId)?.Childern.FirstOrDefault((TreeItem e) => e.ItemType == "Inteface");
		if (newGroups.Any() && treeItem != null)
		{
			foreach (ScmsIntefaceGroup item in newGroups)
			{
				AddTreeItem(item.Id, item.Name, "IntefaceGroup", treeItem);
			}
		}
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = IntefaceHttpViewModel.RefreshDatas
			});
		}
	}

	private void AlarmWholeExport()
	{
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
			saveFileDialog.Filter = "xls文件 | *.xls";
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			string fileName = saveFileDialog.FileName;
			try
			{
				File.OpenWrite(fileName).Close();
			}
			catch
			{
				MainWindow.Dispatcher.Invoke(() =>
				{
					SYCMessageBox.Show("文件被占用！");
				});
				return;
			}
			HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
			ISheet sheet = hSSFWorkbook.CreateSheet("报警组");
			ISheet sheet2 = hSSFWorkbook.CreateSheet("报警类别");
			ISheet sheet3 = hSSFWorkbook.CreateSheet("报警变量");
			IRow row = sheet.CreateRow(0);
			row.CreateCell(0).SetCellValue("序号");
			row.CreateCell(1).SetCellValue("组名");
			IRow row2 = sheet2.CreateRow(0);
			row2.CreateCell(0).SetCellValue("序号");
			row2.CreateCell(1).SetCellValue("类别名");
			IRow row3 = sheet3.CreateRow(0);
			row3.CreateCell(0).SetCellValue("序号");
			row3.CreateCell(1).SetCellValue("组名");
			row3.CreateCell(2).SetCellValue("变量名");
			row3.CreateCell(3).SetCellValue("报警类别");
			row3.CreateCell(4).SetCellValue("报警条件");
			row3.CreateCell(5).SetCellValue("限值");
			row3.CreateCell(6).SetCellValue("报警文本");
			row3.CreateCell(7).SetCellValue("报警设备");
			row3.CreateCell(8).SetCellValue("报警级别");
			BaseDbContext baseDbContext = new BaseDbContext();
			List<scmsAlarmArray> list = (from t in baseDbContext.scmsTree
				join a in baseDbContext.scmsAlarmArray on t.nodeId equals a.aArrayId
				orderby t.createTime
				select a).ToList();
			List<scmsAlarmType> list2 = baseDbContext.scmsAlarmType.ToList();
			List<scmsAlarm> source = baseDbContext.scmsAlarm.ToList();
			baseDbContext.Dispose();
			int num = 1;
			int num2 = 1;
			int num3 = 1;
			foreach (scmsAlarmArray array in list)
			{
				IRow row4 = sheet.CreateRow(num);
				row4.CreateCell(0).SetCellValue(num);
				row4.CreateCell(1).SetCellValue(array.aArrayName);
				foreach (scmsAlarm item in (from l in source
					where l.aArrayId == array.aArrayId
					orderby l.aAddTime
					select l).ToList())
				{
					IRow row5 = sheet3.CreateRow(num3);
					row5.CreateCell(0).SetCellValue(num3);
					row5.CreateCell(1).SetCellValue(array.aArrayName);
					row5.CreateCell(2).SetCellValue(item.vName);
					row5.CreateCell(3).SetCellValue(item.aType);
					row5.CreateCell(4).SetCellValue(item.aCondition);
					row5.CreateCell(5).SetCellValue(item.aLimit);
					row5.CreateCell(6).SetCellValue(item.aText);
					row5.CreateCell(7).SetCellValue(item.aDevice);
					row5.CreateCell(8).SetCellValue(item.aLevel);
					num3++;
				}
				num++;
			}
			foreach (scmsAlarmType item2 in list2)
			{
				IRow row6 = sheet2.CreateRow(num2);
				row6.CreateCell(0).SetCellValue(num2);
				row6.CreateCell(1).SetCellValue(item2.tName);
				num2++;
			}
			FileStream fileStream = File.OpenWrite(fileName);
			hSSFWorkbook.Write(fileStream);
			fileStream.Close();
			MainWindow.Dispatcher.Invoke(() =>
			{
				SYCMessageBox.Show("导出成功！");
			});
		}
		catch (Exception exception)
		{
			SYCLog.Error("报警整体导出出错", exception);
			SYCMessageBox.Show("导出失败！");
		}
	}

	private void AlarmWholeImoprt()
	{
	}

	private void SetContextDatabaseString(string path)
	{
		BaseDbContext.Path = path;
		ScmsDbContext.Path = path;
	}

	public void NewProject()
	{
		if (DevelopmentViewModel != null && DevelopmentViewModel.TabItemList != null && DevelopmentViewModel.TabItemList.Count > 0)
		{
			SYCMessageBox.Show($"请关闭编辑器中的界面后进行操作！");
			return;
		}
		newprojecttViewModel newprojecttViewModel2 = new newprojecttViewModel(WindowManager, ViewManager);
		if (WindowManager.ShowDialog(newprojecttViewModel2) == true)
		{
			LoadGridVisibility = Visibility.Visible;
			CloseAllTabItem();
			TreeList.Clear();
			InitTreeCreate(newprojecttViewModel2.projectname);
			m_TreeList.Clear();
			ProjectPath = newprojecttViewModel2.projectfullpath;
			ProjectPath_ToolTip = ProjectPath.Replace("_", "__");
			Directory.CreateDirectory(newprojecttViewModel2.projectfullpath);
			ConfigurationManagerHelper.Write("ProjectPath", newprojecttViewModel2.projectfullpath);
			ConfigurationManagerHelper.Write("ProjectName", newprojecttViewModel2.projectname);
			SetContextDatabaseString(newprojecttViewModel2.projectfullpath);
			IniFile iniFile = new IniFile(newprojecttViewModel2.projectfullpath + "\\scms.ini");
			iniFile.IniWriteValue("scms", "projectname", newprojecttViewModel2.projectname);
			iniFile.IniWriteValue("scms", "createversion", currentVersion);
			iniFile.IniWriteValue("scms", "serialnumber", Auth.SerialNumber);
			if (Directory.Exists(newprojecttViewModel2.projectfullpath))
			{
				Directory.CreateDirectory(newprojecttViewModel2.projectfullpath + "\\datasource");
			}
			JudgeCopyLogo(ProjectPath, LogoPath);
			if (SYCProgressBar.Show(() =>
			{
				try
				{
					_gatewayManageViewModel.SetArrayId(_gatewayManageViewModel.TreeItem.ID);
					using (BaseDbContext baseDbContext = new BaseDbContext())
					{
						TreeItem treeItem = TreeList.SingleOrDefault();
						if (treeItem != null)
						{
							scmsTree item = new scmsTree
							{
								nodeId = treeItem.ID,
								nodeName = treeItem.Name,
								nodeType = treeItem.ItemType,
								nodeFatherId = Guid.Empty,
								createTime = DateTime.Now
							};
							m_TreeList.Add(item);
							CreateTreeDataBase(treeItem);
						}
						baseDbContext.scmsTree.AddRange(m_TreeList);
						baseDbContext.SaveChanges();
					}
					using ScmsDbContext scmsDbContext = new ScmsDbContext();
					scmsDbContext.SCMSMainMenu.SingleOrDefault();
				}
				catch (Exception message)
				{
					SYCLog.Error(message);
					return false;
				}
				return true;
			}, "新建工程中...") != true)
			{
				SYCLog.Info("新建项目失败，将要退出!");
				SYCMessageBox.Show("新建项目失败，将要退出！", "错误", MessageBoxButton.OK, MessageBoxImage.Hand);
				System.Windows.Application.Current.Shutdown();
				return;
			}
			CreateSiotDataDir(ProjectPath);
			JudgeCopyLogo(ProjectPath, LogoPath);
			AddHistory(newprojecttViewModel2.projectname, ProjectPath);
			ChangeImage();
			LoadHistory();
			LoadTreeDataBase();
			LoadGridVisibility = Visibility.Collapsed;
		}
	}

	public void OpenProject()
	{
		if (DevelopmentViewModel != null && DevelopmentViewModel.TabItemList != null && DevelopmentViewModel.TabItemList.Count > 0)
		{
			SYCMessageBox.Show($"请关闭编辑器中的界面后进行操作！");
			return;
		}
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK && folderBrowserDialog.SelectedPath != string.Empty && IsProjectFold(folderBrowserDialog.SelectedPath))
		{
			debugViewModel?.RequestClose();
			CloseAllTabItem();
			string[] array = folderBrowserDialog.SelectedPath.Split('\\');
			string projectName = array[array.Count() - 1];
			TreeList.Clear();
			IniFile iniFile = new IniFile(folderBrowserDialog.SelectedPath + "\\scms.ini");
			string text = iniFile.IniReadValue("scms", "serialnumber");
			ProjectPath = folderBrowserDialog.SelectedPath;
			ProjectName = projectName;
			ProjectPath_ToolTip = ProjectPath.Replace("_", "__");
			ConfigurationManagerHelper.Write("ProjectPath", ProjectPath);
			ConfigurationManagerHelper.Write("ProjectName", ProjectName);
			SetContextDatabaseString(ProjectPath);
			LogSerialNumberDiff(text, Auth.SerialNumber);
			if (Auth.SerialNumber != text)
			{
				UpdateProjectSerialNumber(iniFile);
			}
			LoadTreeDataBase();
			JudgeCopyLogo(ProjectPath, LogoPath);
			AddHistory(ProjectName, ProjectPath);
			ChangeImage();
			LoadHistory();
			JudgingPlugins();
		}
	}

	private void JudgingPlugins()
	{
		PluginManagerHelper.DownloadSiotPlugins(null);
		PluginManagerHelper.LocalPluginsInstall(GetSiotIDS());
	}

	private void CreateSiotDataDir(string projectPath)
	{
		try
		{
			string path = Path.Combine(projectPath, "configuration");
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			path = Path.Combine(projectPath, "siotdata");
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("创建siot数据目录出错", exception);
		}
	}

	public void JudgeCopyLogo(string ProjectPath, string SCMSLogoPath)
	{
	}

	public void BrowseHistory()
	{
		HistoryPopupIsOpen = true;
	}

	public void DebugManagement()
	{
		bool flag = false;
		if (TreeList.Count == 0)
		{
			flag = true;
		}
		if (debugViewModel == null || debugViewModel.View == null)
		{
			debugViewModel = new DebugViewModel(WindowManager, ViewManager, flag);
			if (!flag)
			{
				debugViewModel.FatherId = TreeList[0].Childern.First().ID;
			}
			WindowManager.ShowWindow(debugViewModel);
		}
		else
		{
			(debugViewModel.View as Window)?.Activate();
		}
	}

	public void PluginManagement()
	{
		PluginManagerHelper.ShowPluginsManagement(null);
	}

	public void AddHistory(string name, string path)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(HistoryDocPath);
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
			XmlNodeList childNodes = xmlDocument.SelectSingleNode("root").ChildNodes;
			foreach (XmlElement item in childNodes)
			{
				if (item.GetAttribute("HistoryPath") == path)
				{
					xmlNode.RemoveChild(item);
				}
			}
			XmlElement xmlElement2 = xmlDocument.CreateElement("History");
			xmlElement2.SetAttribute("HistoryName", name);
			xmlElement2.SetAttribute("HistoryPath", path);
			documentElement.AppendChild(xmlElement2);
			if (childNodes.Count > 15)
			{
				XmlNodeList childNodes2 = xmlDocument.SelectSingleNode("root").ChildNodes;
				xmlNode.RemoveChild(childNodes2[0]);
			}
			xmlDocument.Save(HistoryDocPath);
			HistoryVisibility = Visibility.Collapsed;
			image = new BitmapImage(new Uri("pack://application:,,,/Image/LeftMenu/SetRunningProject_Grey.png"));
		}
		catch (Exception exception)
		{
			HistoryVisibility = Visibility.Collapsed;
			SYCMessageBox.Show("程序出现异常，历史记录功能将无法正常使用！");
			SYCLog.Error("打开或新建项目时新增历史记录出现异常(AddHistory(string name, string path))", exception);
		}
	}

	public void SaveProject()
	{
		newprojecttViewModel viewModel = new newprojecttViewModel(WindowManager, ViewManager);
		if (WindowManager.ShowDialog(viewModel) == true)
		{
			SYCMessageBox.Show("新建数据模板数据库成功");
		}
	}

	public void StartProject()
	{
		if (TreeList == null || TreeList.Count == 0)
		{
			SYCMessageBox.Show("请先新建或打开一个工程");
		}
		else
		{
			if (JudgeNowIsRun() != 1 && (SYCMessageBox.Show("是否设置当前工程为运行项目？", MessageBoxButton.YesNo) != MessageBoxResult.Yes || !SetRunningProject_Fun()))
			{
				return;
			}
			if (!File.Exists(SCMSEXEPath))
			{
				SYCMessageBox.Show("启动失败,SCMS可执行文件不存在！");
				return;
			}
			if (_isProjectStarting)
			{
				SYCMessageBox.Show("正在启动中，请勿重复点击！");
				return;
			}
			_isProjectStarting = true;
			Task.Factory.StartNew(() =>
			{
				try
				{
					CloseOrKillProcess("SYC.SCMS.Host");
					int num = 0;
					Process[] processes = Process.GetProcesses();
					foreach (Process process in processes)
					{
						if (process.ProcessName == "redis-server" || process.ProcessName == "influxd")
						{
							process.Kill();
							num++;
							if (num == 2)
							{
								break;
							}
						}
					}
					Process process2 = new Process();
					process2.StartInfo.FileName = SCMSEXEPath;
					process2.StartInfo.Arguments = "--default-auth";
					process2.Start();
				}
				catch (Exception ex)
				{
					SYCLog.Info("一键运行项目失败：" + ex);
				}
				finally
				{
					_isProjectStarting = false;
				}
			});
		}
	}

	private void CloseOrKillProcess(string processName)
	{
		Process[] processesByName = Process.GetProcessesByName(processName);
		foreach (Process pr in processesByName)
		{
			if (pr.CloseMainWindow())
			{
				Task.Factory.StartNew(() =>
				{
					while (!pr.HasExited)
					{
						Thread.Sleep(1000);
					}
				}).Wait(TimeSpan.FromSeconds(15.0));
			}
			if (!pr.HasExited)
			{
				pr.Kill();
			}
		}
	}

	public void StartTDServer()
	{
		if (!File.Exists(TDPath))
		{
			SYCLog.Info("3D服务器启动失败," + TDPath + "可执行文件不存在！");
			return;
		}
		try
		{
			int num = 0;
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				if (process.ProcessName == "nginx")
				{
					process.Kill();
				}
			}
			if (num == 0)
			{
				Process process2 = new Process();
				process2.StartInfo.FileName = TDPath;
				process2.StartInfo.WorkingDirectory = Path.GetDirectoryName(TDPath);
				process2.StartInfo.UseShellExecute = true;
				process2.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
				process2.Start();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error(TDPath + " 3D服务器启动失败", exception);
		}
	}

	public void StartWebApiServer()
	{
		if (!File.Exists(WebApiPath))
		{
			SYCLog.Info("WebApi启动失败," + WebApiPath + "可执行文件不存在！");
			return;
		}
		try
		{
			int num = 0;
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				if (process.ProcessName == "SCMSConsoleWebApiMySql")
				{
					process.Kill();
					break;
				}
			}
			if (num == 0)
			{
				if (new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator))
				{
					Process process2 = new Process();
					process2.StartInfo.FileName = WebApiPath;
					process2.StartInfo.WorkingDirectory = Path.GetDirectoryName(WebApiPath);
					process2.StartInfo.UseShellExecute = true;
					process2.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
					process2.StartInfo.Arguments = "--default-auth";
					process2.Start();
				}
				else
				{
					Process.Start(new ProcessStartInfo
					{
						UseShellExecute = true,
						WorkingDirectory = Path.GetDirectoryName(WebApiPath),
						FileName = WebApiPath,
						Verb = "runas",
						Arguments = "--default-auth"
					});
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error(WebApiPath + " WebApi服务启动失败", exception);
		}
	}

	private void AddDeviceStatusSystemVariable(NodeDbContext db, Guid systemVariableGroupId, Guid deviceID, string deviceName, int num)
	{
		scmsInnerVariable entity = new scmsInnerVariable
		{
			vId = deviceID,
			vName = "$Dev_state" + num,
			vDesc = "当前" + deviceName + "通讯状态",
			vDataType = "二进制变量",
			vArrayId = systemVariableGroupId,
			vAddTime = WholeImportHelper.GetTimeStamp()
		};
		db.scmsInnerVariable.Add(entity);
	}

	private void ModifyDeviceStatusSystemVariable(Guid deviceID, string deviceName, Guid siotId)
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(siotId);
		scmsInnerVariable scmsInnerVariable2 = nodeDbContext.scmsInnerVariable.SingleOrDefault((scmsInnerVariable l) => l.vId == deviceID);
		if (scmsInnerVariable2 != null)
		{
			scmsInnerVariable2.vDesc = "当前" + deviceName + "通讯状态";
			nodeDbContext.SaveChanges();
		}
	}

	private void DeleteDeviceStatusSystemVariable(NodeDbContext db, Guid deviceID)
	{
		scmsInnerVariable scmsInnerVariable2 = db.scmsInnerVariable.SingleOrDefault((scmsInnerVariable l) => l.vId == deviceID);
		if (scmsInnerVariable2 == null)
		{
			return;
		}
		int num = int.Parse(scmsInnerVariable2.vName.Replace("$Dev_state", ""));
		foreach (scmsInnerVariable item in db.scmsInnerVariable.Where((scmsInnerVariable l) => l.vId != deviceID && l.vName.Contains("$Dev_state")).ToList())
		{
			int num2 = int.Parse(item.vName.Replace("$Dev_state", ""));
			if (num2 > num)
			{
				item.vName = "$Dev_state" + (num2 - 1);
			}
		}
		db.scmsInnerVariable.Remove(scmsInnerVariable2);
	}

	private void SendMessageToSystemVariableTab()
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = "UpdateSystemVariable"
			});
		}
	}

	public bool IsProjectFold(string path)
	{
		if (!Directory.Exists(path))
		{
			SYCMessageBox.Show("请正确选择工程路径");
			return false;
		}
		if (!File.Exists(Path.Combine(path, "scms.ini")))
		{
			SYCMessageBox.Show("工程文件不存在");
			return false;
		}
		return true;
	}

	public void CreateTreeDataBase(TreeItem argTreeItem)
	{
		int num = 0;
		DateTime now = DateTime.Now;
		foreach (TreeItem item2 in argTreeItem.Childern)
		{
			scmsTree item = new scmsTree
			{
				nodeId = item2.ID,
				nodeName = item2.Name,
				nodeType = item2.ItemType,
				nodeFatherId = argTreeItem.ID,
				createTime = now.AddSeconds(num)
			};
			m_TreeList.Add(item);
			CreateTreeDataBase(item2);
			num++;
		}
	}

	public void AddTreeNodeDataBase(TreeItem treeItem, Guid fatherID, DateTime? createTime = null)
	{
		if (treeItem != null)
		{
			using (BaseDbContext baseDbContext = new BaseDbContext())
			{
				scmsTree scmsTree2 = new scmsTree();
				scmsTree2.nodeId = treeItem.ID;
				scmsTree2.nodeName = treeItem.Name;
				scmsTree2.nodeType = treeItem.ItemType;
				scmsTree2.nodeFatherId = fatherID;
				scmsTree2.createTime = createTime ?? DateTime.Now;
				baseDbContext.scmsTree.Add(scmsTree2);
				baseDbContext.SaveChanges();
			}
		}
	}

	private void DeleteTreeNodeDataBase(Guid argID)
	{
		BaseDbContext db = new BaseDbContext();
		try
		{
			GatewayManageHelper.GetAllTreeItemFromGatewayNode(argID).ForEach((scmsTree f) =>
			{
				db.Entry(f).State = EntityState.Deleted;
			});
			db.SaveChanges();
		}
		finally
		{
			if (db != null)
			{
				((IDisposable)db).Dispose();
			}
		}
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = DebugViewModel.Mark_DelDeviceTreeNote,
			Value = argID
		}, DebugViewModel.MessageChannelId);
	}

	public void LoadTreeDataBase()
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		TreeList.Clear();
		m_TreeList = baseDbContext.scmsTree.AsNoTracking().ToList();
		scmsTree scmsTree2 = m_TreeList.SingleOrDefault((scmsTree l) => l.nodeFatherId == Guid.Empty);
		if (scmsTree2 != null)
		{
			TreeItem treeItem = new TreeItem
			{
				ID = scmsTree2.nodeId,
				Name = scmsTree2.nodeName,
				ItemType = scmsTree2.nodeType,
				Childern = new ObservableCollection<TreeItem>()
			};
			TreeList.Add(treeItem);
			LoadTreeDataBase(treeItem);
		}
	}

	public void LoadTreeDataBase(TreeItem argTreeItem)
	{
		foreach (scmsTree item in (from l in m_TreeList
			where l.nodeFatherId == argTreeItem.ID
			orderby l.createTime
			select l).ToList())
		{
			TreeItem treeItem = new TreeItem
			{
				ID = item.nodeId,
				Name = item.nodeName,
				ItemType = item.nodeType,
				Parent = argTreeItem,
				Childern = new ObservableCollection<TreeItem>()
			};
			if (treeItem.ItemType == "GatewayManage")
			{
				_gatewayManageViewModel.TreeItem = treeItem;
				_gatewayManageViewModel.SetArrayId(item.nodeId);
			}
			argTreeItem.Childern.Add(treeItem);
			LoadTreeDataBase(treeItem);
		}
	}

	public void Window_Loaded(object sender, RoutedEventArgs e)
	{
		MainWindow = sender as Window;
	}

	public void Window_ContentRendered()
	{
	}

	public void MinWindow()
	{
		if (MainWindow != null)
		{
			MainWindow.WindowState = WindowState.Minimized;
		}
	}

	public void MaxWindow()
	{
		if (MainWindow != null)
		{
			if (MainWindow.WindowState == WindowState.Maximized)
			{
				MainWindow.WindowState = WindowState.Normal;
			}
			else
			{
				MainWindow.WindowState = WindowState.Maximized;
			}
		}
	}

	public void CloseWindow()
	{
		Close();
	}

	public void Close()
	{
		RequestClose();
	}

	public void Window_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed && MainWindow != null)
		{
			MainWindow.DragMove();
		}
	}

	public void Handle(UpdateTabPages message)
	{
		if (m_TreeList == null || m_TreeList.Count <= 0)
		{
			return;
		}
		if (message.Mark == GatewayManageViewModel.Mark_NewGatewayNoteCompleted)
		{
			Execute.OnUIThread(() =>
			{
				OnNewGatewayNode(message);
			});
		}
		else if (message.Mark == GatewayManageViewModel.Mark_UpdateGatewayNoteCompleted)
		{
			Execute.OnUIThread(() =>
			{
				OnUpdateGatewayNode(message);
			});
		}
		else if (message.Mark == GatewayManageViewModel.Mark_RemoveGatewayNodeCompleted)
		{
			List<Guid> idList = message.Value as List<Guid>;
			if (idList == null)
			{
				return;
			}
			Execute.OnUIThread(() =>
			{
				foreach (Guid item2 in idList)
				{
					RemoveTabItem(item2.ToString());
				}
				scmsTree[] array = m_TreeList.Where((scmsTree w) => idList.Contains(w.nodeId)).ToArray();
				foreach (scmsTree item in array)
				{
					m_TreeList.Remove(item);
				}
			});
		}
		else if (message?.Mark == IntefaceHttpViewModel.ImportInteface)
		{
			IntefaceImport((message.Value as Guid?).GetValueOrDefault());
		}
	}

	private void DeleteInnerArray(NodeDbContext db, TreeItem treeItem = null)
	{
		treeItem = treeItem ?? CurrentTreeItem;
		scmsInnerVariableArray scmsInnerVariableArray2 = db.scmsInnerVariableArray.Single((scmsInnerVariableArray c) => c.vArrayId == treeItem.ID);
		if (scmsInnerVariableArray2 != null)
		{
			db.scmsInnerVariableArray.Remove(scmsInnerVariableArray2);
		}
		List<scmsInnerVariable> entities = db.scmsInnerVariable.Where((scmsInnerVariable l) => l.vArrayId == treeItem.ID).ToList();
		db.scmsInnerVariable.RemoveRange(entities);
		db.SaveChanges();
		RemoveTabItem(treeItem.ID.ToString());
		DeleteTreeItem(treeItem);
	}

	private bool UpdateModbusSerialDatas(TreeItem plcTree, Guid siotId, NewDeviceParamModbusSerialViewModel vm)
	{
		DateTime now = DateTime.Now;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			if (vm.ModifiedIVArray != null)
			{
				TreeItem exist = FindInnerVarNode().Childern.FirstOrDefault((TreeItem e) => e.Name == vm.ModifiedIVArray.Item1);
				if (exist != null)
				{
					exist.Name = vm.ModifiedIVArray.Item2.vArrayName;
					using BaseDbContext baseDbContext = new BaseDbContext();
					baseDbContext.scmsTree.Single((scmsTree c) => c.nodeId == exist.ID).nodeName = vm.ModifiedIVArray.Item2.vArrayName;
					baseDbContext.SaveChanges();
				}
			}
			now = DateTime.Now;
			foreach (PLCParas_MS pLCParas_MS in vm.PLCParas.OfType<PLCParas_MS>())
			{
				if (pLCParas_MS.IsNew)
				{
					nodeDbContext.scmsPLCInfo.Add(new scmsPLCInfo
					{
						iId = Guid.NewGuid(),
						pId = plcTree.ID,
						pParam = pLCParas_MS.Param,
						pParamValue = pLCParas_MS.ParamValue,
						pParamSort = pLCParas_MS.No,
						pParamChinese = pLCParas_MS.ParamChinese
					});
					AddTreeItem(pLCParas_MS.Id, pLCParas_MS.ParamValue, "site", plcTree, now);
					now = now.AddSeconds(1.0);
					continue;
				}
				scmsPLCInfo plcInfo = nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo f) => f.pId == plcTree.ID && f.pParam.StartsWith("Addr_") && f.pParamValue == pLCParas_MS.Bak_ParamValue);
				if (plcInfo != null)
				{
					if (pLCParas_MS.IsDeleted)
					{
						nodeDbContext.scmsPLCInfo.Remove(plcInfo);
						Guid? guid = plcTree.Childern.FirstOrDefault((TreeItem e) => e.Name == plcInfo.pParamValue)?.ID;
						if (guid.HasValue)
						{
							RemoveTabItem(guid.Value.ToString());
						}
					}
					else
					{
						plcInfo.pParam = pLCParas_MS.Param;
						plcInfo.pParamValue = pLCParas_MS.ParamValue;
						plcInfo.pParamChinese = pLCParas_MS.ParamChinese;
						plcInfo.pParamSort = pLCParas_MS.No;
					}
				}
				TreeItem existTreeItem = plcTree.Childern.FirstOrDefault((TreeItem f) => f.Name == pLCParas_MS.Bak_ParamValue);
				if (existTreeItem == null)
				{
					continue;
				}
				if (pLCParas_MS.IsDeleted)
				{
					DeleteTreeItem(existTreeItem);
					continue;
				}
				using (BaseDbContext baseDbContext2 = new BaseDbContext())
				{
					scmsTree scmsTree2 = baseDbContext2.scmsTree.SingleOrDefault((scmsTree l) => l.nodeId == existTreeItem.ID);
					if (scmsTree2 != null)
					{
						scmsTree2.nodeName = pLCParas_MS.ParamValue;
					}
					existTreeItem.Name = pLCParas_MS.ParamValue;
					baseDbContext2.SaveChanges();
				}
				UpdateTabItem(pLCParas_MS.Bak_ParamValue, pLCParas_MS.ParamValue);
			}
			nodeDbContext.SaveChanges();
		}
		DeviceModbusSerialHelper.SortAllIOArray(plcTree.Parent.ID);
		DeviceModbusSerialHelper.SortAllInnerArray(siotId);
		DeviceModbusSerialHelper.SortTreeItem(plcTree.Parent, plcTree);
		DeviceModbusSerialHelper.SortTreeItem(FindInnerVarNode());
		if (vm.ModifiedIVArray != null)
		{
			UpdateTabItem(vm.ModifiedIVArray.Item1, vm.ModifiedIVArray.Item2.vArrayName);
		}
		bool result = true;
		if (EventAggregator != null && vm.UpdatedInnerVar)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = "UpdateInnerVariable"
			});
		}
		return result;
	}

	private void UpdateFocasDatas(TreeItem plcTree, Guid siotId, NewDeviceParamFocas2ViewModel vm)
	{
		_ = DateTime.Now;
		if (vm.ModifiedVariablePrefix == null)
		{
			return;
		}
		foreach (Tuple<string, string> item in vm.ModifiedVariablePrefix)
		{
			TreeItem existTreeItem = plcTree.Childern.FirstOrDefault((TreeItem f) => f.Name == item.Item1);
			if (existTreeItem == null)
			{
				continue;
			}
			using (BaseDbContext baseDbContext = new BaseDbContext())
			{
				scmsTree scmsTree2 = baseDbContext.scmsTree.SingleOrDefault((scmsTree l) => l.nodeId == existTreeItem.ID);
				if (scmsTree2 != null)
				{
					scmsTree2.nodeName = item.Item2;
				}
				existTreeItem.Name = item.Item2;
				baseDbContext.SaveChanges();
			}
			UpdateTabItem(item.Item1, item.Item2);
		}
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = MachineVariableManageViewModel.MachineVariableMark
			});
		}
	}

	private void UpdateTabItem(string oldName, string newName)
	{
		foreach (TabItem tabItem in TabItemList)
		{
			if (tabItem.Header.ToString() == oldName)
			{
				tabItem.Header = newName;
				break;
			}
		}
	}

	private TreeItem FindInnerVarNode()
	{
		return FindNode(CurrentTreeItem, "Default").Childern.FirstOrDefault((TreeItem e) => e.ItemType == "InnerVariable");
	}
}
