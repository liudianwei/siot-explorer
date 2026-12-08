using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Opc.Ua;
using SIOTDriverSdk;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class OPCUASelectViewModel : AutoScreen
{
	public List<OPCUATreeItem> ResList;

	private OpcuaSdkHelper helper;

	private Guid operateId;

	public ObservableCollection<OPCUATreeItem> TreeList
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

	public ObservableCollection<OPCUATreeItem> GridList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("GridList");
			}
		}
	}

	public Visibility ProgressVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ProgressVisibility");
			}
		}
	}

	public new bool IsBusy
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

	public double ProgressValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ProgressValue");
			}
		}
	}

	public OPCUASelectViewModel(Guid PLCID, Guid siotId)
	{
		TreeList = new ObservableCollection<OPCUATreeItem>();
		GridList = new ObservableCollection<OPCUATreeItem>();
		ResList = new List<OPCUATreeItem>();
		string url = null;
		string tokenTypeStr = null;
		string username = null;
		string password = null;
		string securityModeStr = null;
		string securityPolicyStr = null;
		using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
		{
			List<scmsPLCInfo> source = nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo l) => l.pId == PLCID).ToList();
			_ = source.SingleOrDefault((scmsPLCInfo l) => l.pParam == "SessionName")?.pParamValue;
			scmsPLCInfo scmsPLCInfo2 = source.SingleOrDefault((scmsPLCInfo l) => l.pParam == "ServerName");
			if (scmsPLCInfo2 != null)
			{
				url = scmsPLCInfo2.pParamValue;
			}
			scmsPLCInfo2 = source.SingleOrDefault((scmsPLCInfo l) => l.pParam == "UserIdentity");
			if (scmsPLCInfo2 != null)
			{
				tokenTypeStr = scmsPLCInfo2.pParamValue;
			}
			scmsPLCInfo2 = source.SingleOrDefault((scmsPLCInfo l) => l.pParam == "UserName");
			if (scmsPLCInfo2 != null)
			{
				username = scmsPLCInfo2.pParamValue;
			}
			scmsPLCInfo2 = source.SingleOrDefault((scmsPLCInfo l) => l.pParam == "Password");
			if (scmsPLCInfo2 != null)
			{
				password = scmsPLCInfo2.pParamValue;
			}
			securityModeStr = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "SecurityMode").pParamValue;
			securityPolicyStr = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "SecurityPolicy").pParamValue;
		}
		helper = new OpcuaSdkHelper(url, tokenTypeStr, username, password, securityModeStr, securityPolicyStr);
		if (!helper.Open())
		{
			SYCMessageBox.Show("OPC UA服务器连接失败！");
			Cancel();
		}
		OPCUATreeItem oPCUATreeItem = new OPCUATreeItem
		{
			Name = "Objects",
			Childern = new ObservableCollection<OPCUATreeItem>(),
			ItemExpand = true,
			Inited = true,
			NodeID = ObjectIds.ObjectsFolder.ToString()
		};
		TreeList.Add(oPCUATreeItem);
		UpdateTreeNode(oPCUATreeItem);
	}

	private void UpdateTreeNode(OPCUATreeItem parent)
	{
		Guid emptyId = (operateId = Guid.NewGuid());
		StartProgressBar();
		GridList.Clear();
		Task.Factory.StartNew(() =>
		{
			AddProgressBarValue(5.0);
			List<NODE_INFO> nodeInfos = helper.GetNodeInfos(parent.NodeID);
			if (!(emptyId != operateId))
			{
				AddProgressBarValue(10.0);
				int count = nodeInfos.Count;
				double value = 85.0 / (double)count;
				List<OPCUATreeItem> list = new List<OPCUATreeItem>();
				List<OPCUATreeItem> list2 = new List<OPCUATreeItem>();
				foreach (NODE_INFO item in nodeInfos)
				{
					if (emptyId != operateId)
					{
						return;
					}
					OPCUATreeItem oPCUATreeItem = new OPCUATreeItem
					{
						Name = item.browseName.ToString(),
						Childern = new ObservableCollection<OPCUATreeItem>(),
						ItemExpand = false,
						Inited = false,
						NodeID = item.nodeId.ToString()
					};
					if (item.nodeClass == 2)
					{
						if (helper == null || emptyId != operateId)
						{
							return;
						}
						string nodeDataType = OpcuaSdkHelper.GetNodeDataType(item.dataType);
						if (nodeDataType != null)
						{
							oPCUATreeItem.DataType = nodeDataType;
							list2.Add(oPCUATreeItem);
						}
					}
					list.Add(oPCUATreeItem);
					AddProgressBarValue(value);
				}
				if (!(emptyId != operateId))
				{
					if (list.Count > 0)
					{
						AddNodeChildren(parent, list);
					}
					if (list2.Count > 0)
					{
						AddDataGridItem(list2);
					}
					AddMaxProgressBar();
				}
			}
		});
	}

	public void TreeViewItem_Selected(object sender, RoutedEventArgs e)
	{
	}

	public void TreeView_ItemRightClick(object sender, MouseButtonEventArgs e)
	{
		if (VisualUpwardSeach<TreeViewItem>(e.OriginalSource as DependencyObject) is TreeViewItem { DataContext: OPCUATreeItem dataContext })
		{
			dataContext.ItemExpand = !dataContext.ItemExpand;
		}
	}

	public void TreeView_ItemLeftClick(object sender, MouseButtonEventArgs e)
	{
		if (!(VisualUpwardSeach<TreeViewItem>(e.OriginalSource as DependencyObject) is TreeViewItem treeViewItem))
		{
			return;
		}
		if (treeViewItem.DataContext is OPCUATreeItem oPCUATreeItem)
		{
			GridList.Clear();
			if (!oPCUATreeItem.Inited)
			{
				UpdateTreeNode(oPCUATreeItem);
			}
			else
			{
				foreach (OPCUATreeItem item in oPCUATreeItem.Childern)
				{
					if (item.DataType != null)
					{
						GridList.Add(item);
					}
				}
				oPCUATreeItem.ItemExpand = !oPCUATreeItem.ItemExpand;
			}
		}
		treeViewItem.IsSelected = true;
	}

	private DependencyObject VisualUpwardSeach<T>(DependencyObject source)
	{
		while (source != null && source.GetType() != typeof(T))
		{
			source = VisualTreeHelper.GetParent(source);
		}
		return source;
	}

	public void Confirm(object parameter)
	{
		DataGrid dataGrid = (DataGrid)parameter;
		if (dataGrid.SelectedIndex == -1)
		{
			SYCMessageBox.Show("请选择OPC变量！");
			return;
		}
		foreach (OPCUATreeItem selectedItem in dataGrid.SelectedItems)
		{
			if (string.IsNullOrEmpty(selectedItem.NodeID))
			{
				SYCMessageBox.Show("选中第{0}行的节点ID不能为空！");
				return;
			}
			if (string.IsNullOrEmpty(selectedItem.DataType))
			{
				SYCMessageBox.Show("选中第{0}行的数据类型不能为空！");
				return;
			}
			ResList.Add(selectedItem);
		}
		RequestClose(true);
	}

	public void Cancel()
	{
		if (helper != null)
		{
			helper.Dispose();
			helper = null;
		}
		RequestClose(false);
	}

	public void TreeViewItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<OPCUATreeItem> collection = from u in GridList.ToList()
			orderby u.Name
			select u;
		GridList = new ObservableCollection<OPCUATreeItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<OPCUATreeItem> collection = from u in GridList.ToList()
			orderby u.Name descending
			select u;
		GridList = new ObservableCollection<OPCUATreeItem>(collection);
	}

	public void DataGridNodeID_Ascending()
	{
		IOrderedEnumerable<OPCUATreeItem> collection = from u in GridList.ToList()
			orderby u.Name
			select u;
		GridList = new ObservableCollection<OPCUATreeItem>(collection);
	}

	public void DataGridNodeID_Descending()
	{
		IOrderedEnumerable<OPCUATreeItem> collection = from u in GridList.ToList()
			orderby u.Name descending
			select u;
		GridList = new ObservableCollection<OPCUATreeItem>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<OPCUATreeItem> collection = from u in GridList.ToList()
			orderby u.DataType
			select u;
		GridList = new ObservableCollection<OPCUATreeItem>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<OPCUATreeItem> collection = from u in GridList.ToList()
			orderby u.DataType descending
			select u;
		GridList = new ObservableCollection<OPCUATreeItem>(collection);
	}

	private void StartProgressBar()
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			ProgressValue = 0.0;
			ProgressVisibility = Visibility.Visible;
			IsBusy = true;
		});
	}

	private void AddProgressBarValue(double value)
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			ProgressValue += value;
		});
	}

	private void AddMaxProgressBar()
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			ProgressValue = 100.0;
		});
		FinishProgressBar();
	}

	private void FinishProgressBar()
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			ProgressVisibility = Visibility.Hidden;
			IsBusy = false;
		});
	}

	private void AddNodeChildren(OPCUATreeItem parent, List<OPCUATreeItem> children)
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			parent.Childern.AddRange(children);
			parent.ItemExpand = true;
			parent.Inited = true;
		});
	}

	private void AddDataGridItem(List<OPCUATreeItem> children)
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			GridList.AddRange(children);
		});
	}
}
