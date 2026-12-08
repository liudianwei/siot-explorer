using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using OPCAutomation;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class OPCSelectViewModel : AutoScreen
{
	public TreeView treeView;

	public DataGrid dataGrid;

	private OPCServer KepServer;

	private OPCGroups KepGroups;

	private OPCGroup KepGroup;

	private OPCBrowser OPCBrowser;

	private string strHostIP = "127.0.0.1";

	public string strHostName;

	public string groupName;

	private bool opc_conn_state;

	public List<dataSource> list;

	private Dictionary<string, OPCGroup> DicOPCGroup;

	public Guid PId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("PId");
			}
		}
	}

	public static ObservableCollection<OPCTreeItem> TreeList { get; set; } = new ObservableCollection<OPCTreeItem>();

	public ObservableCollection<dataSource> JSList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("JSList");
			}
		}
	}

	public OPCSelectViewModel(Guid pId, Guid siotId)
	{
		JSList = new ObservableCollection<dataSource>();
		list = new List<dataSource>();
		DicOPCGroup = new Dictionary<string, OPCGroup>();
		PId = pId;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			scmsPLCInfo scmsPLCInfo2 = nodeDbContext.scmsPLCInfo.SingleOrDefault((scmsPLCInfo l) => l.pId == PId && l.pParam == "GroupName");
			if (scmsPLCInfo2 != null)
			{
				groupName = scmsPLCInfo2.pParamValue;
			}
			scmsPLCInfo2 = nodeDbContext.scmsPLCInfo.SingleOrDefault((scmsPLCInfo l) => l.pId == PId && l.pParam == "ServerName");
			if (scmsPLCInfo2 != null)
			{
				strHostIP = scmsPLCInfo2.pParamValue;
			}
			scmsPLCInfo2 = nodeDbContext.scmsPLCInfo.SingleOrDefault((scmsPLCInfo l) => l.pId == PId && l.pParam == "TypeID");
			if (scmsPLCInfo2 != null)
			{
				strHostName = scmsPLCInfo2.pParamValue;
			}
		}
		conn_OPC_Server();
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
	}

	public void TreeView_Loaded(object sender, RoutedEventArgs e)
	{
		treeView = sender as TreeView;
	}

	public void conn_OPC_Server()
	{
		try
		{
			KepServer = (OPCServer)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("28E68F9A-8D75-11D1-8DC3-3C302A000000")));
			KepServer.Connect(strHostName, strHostIP);
			if (KepServer.ServerState != 1)
			{
				SYCLog.Info("状态：" + KepServer.ServerState);
				Console.WriteLine("状态：" + KepServer.ServerState);
				return;
			}
			SYCLog.Info("已连接到-" + KepServer.ServerName);
			Console.WriteLine("已连接到-" + KepServer.ServerName);
			opc_conn_state = true;
		}
		catch (Exception)
		{
			SYCLog.Error("连接OPC服务器出现错误，请查看服务器是否开启或者查看服务器的配置连接信息是否有误！");
			return;
		}
		new ComAwareEventInfo(typeof(DIOPCServerEvent_Event), "ServerShutDown").RemoveEventHandler(KepServer, new DIOPCServerEvent_ServerShutDownEventHandler(disconn_OPC_Server));
		KepGroups = KepServer.OPCGroups;
		KepGroup = KepGroups.Add(groupName);
		KepServer.OPCGroups.DefaultGroupDeadband = 0f;
		KepGroup.UpdateRate = 100;
		KepGroup.IsActive = true;
		KepGroup.IsSubscribed = false;
		TreeList.Clear();
		OPCTreeItem oPCTreeItem = new OPCTreeItem
		{
			Name = strHostName,
			Children = new ObservableCollection<OPCTreeItem>()
		};
		TreeList.Add(oPCTreeItem);
		OPCBrowser = KepServer.CreateBrowser();
		CreateTree(oPCTreeItem, "");
	}

	private void CreateTree(OPCTreeItem lastNode, string nodeName)
	{
		try
		{
			OPCBrowser.ShowBranches();
			int count = OPCBrowser.Count;
			OPCGroup oPCGroup = null;
			if (count == 0)
			{
				OPCBrowser.ShowLeafs(true);
				oPCGroup = KepServer.OPCGroups.Add(nodeName);
				DicOPCGroup[nodeName] = oPCGroup;
			}
			foreach (object item in OPCBrowser)
			{
				string text = item.ToString();
				if (count > 0)
				{
					OPCTreeItem oPCTreeItem = new OPCTreeItem
					{
						Name = text,
						Children = new ObservableCollection<OPCTreeItem>()
					};
					lastNode.Children.Add(oPCTreeItem);
					OPCBrowser.MoveDown(text);
					CreateTree(oPCTreeItem, text);
					OPCBrowser.MoveUp();
				}
				else
				{
					oPCGroup.OPCItems.AddItem(text, 0);
				}
			}
			OPCBrowser.ShowLeafs(false);
		}
		catch (Exception ex)
		{
			SYCLog.Info("CreateTree(" + lastNode?.ToString() + ", " + nodeName + ")方法存在异常：" + ex);
		}
	}

	public void TreeView_Selected(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!(e.OriginalSource is TreeViewItem { DataContext: OPCTreeItem dataContext }) || dataContext.Children.Count > 0)
			{
				return;
			}
			string name = dataContext.Name;
			List<dataSource> list = new List<dataSource>();
			if (DicOPCGroup.ContainsKey(name))
			{
				OPCItems oPCItems = DicOPCGroup[name].OPCItems;
				if (oPCItems != null)
				{
					foreach (OPCItem item in oPCItems)
					{
						string itemID = item.ItemID;
						string value = Convert.ToString((dynamic)item.Value);
						if (item.CanonicalDataType == 11)
						{
							value = Convert.ToInt32(Convert.ToBoolean(value)).ToString();
						}
						dataSource dataSource2 = new dataSource();
						dataSource2.ItemID = itemID;
						switch (item.CanonicalDataType)
						{
						case 8:
							dataSource2.DataType = "字符串";
							break;
						case 5:
							dataSource2.DataType = "F64位浮点数IEEE754";
							break;
						case 4:
							dataSource2.DataType = "F32位浮点数IEEE754";
							break;
						case 19:
							dataSource2.DataType = "无符号32位整型";
							break;
						case 3:
							dataSource2.DataType = "有符号32位整型";
							break;
						case 2:
							dataSource2.DataType = "有符号16位整型";
							break;
						case 18:
							dataSource2.DataType = "无符号16位整型";
							break;
						case 17:
							dataSource2.DataType = "无符号8位整型";
							break;
						case 16:
							dataSource2.DataType = "有符号8位整型";
							break;
						case 11:
							dataSource2.DataType = "二进制变量";
							break;
						case 7:
							dataSource2.DataType = "日期时间";
							break;
						default:
							dataSource2.DataType = "二进制变量";
							break;
						}
						dataSource2.Value = value;
						dataSource2.TimeStamp = item.TimeStamp.ToString();
						list.Add(dataSource2);
					}
				}
			}
			JSList = new ObservableCollection<dataSource>(list);
		}
		catch (Exception ex)
		{
			SYCLog.Info("TreeView_Selected(" + sender?.ToString() + ", " + e?.ToString() + ")方法存在异常：" + ex);
		}
	}

	public void disconn_OPC_Server(string reason)
	{
		if (opc_conn_state)
		{
			if (KepServer != null)
			{
				KepServer.Disconnect();
				KepServer = null;
			}
			Console.WriteLine("与OPC服务器连接已关闭！");
			SYCLog.Info("已关闭！");
			opc_conn_state = false;
		}
	}

	public void Comfirm()
	{
		if (dataGrid.SelectedIndex == -1)
		{
			SYCMessageBox.Show("请选择OPC变量!");
			return;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			list.Add(selectedItem as dataSource);
		}
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<dataSource> collection = from u in JSList.ToList()
			orderby u.ItemID
			select u;
		JSList = new ObservableCollection<dataSource>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<dataSource> collection = from u in JSList.ToList()
			orderby u.ItemID descending
			select u;
		JSList = new ObservableCollection<dataSource>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<dataSource> collection = from u in JSList.ToList()
			orderby u.DataType
			select u;
		JSList = new ObservableCollection<dataSource>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<dataSource> collection = from u in JSList.ToList()
			orderby u.DataType descending
			select u;
		JSList = new ObservableCollection<dataSource>(collection);
	}
}
