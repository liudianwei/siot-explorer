using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ProtocalManagement;
using SYC.CustomMessageBox;
using SYCUserControl;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewPlcDeviceViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	protected readonly Guid _siotId;

	private SearchModel _selectedSearchModel;

	private ObservableCollection<SearchModel> _searchItemsSourceCollection;

	public bool IsShowDeviceLimit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsShowDeviceLimit");
			}
		}
	}

	public bool IsEdited
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsEdited");
			}
		}
	}

	public Guid? PLCID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PLCID");
			}
		}
	}

	public string TitleName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TitleName");
			}
		}
	}

	public string ProtocalName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ProtocalName");
			}
		}
	}

	public SearchModel SelectedSearchModel
	{
		get
		{
			return _selectedSearchModel;
		}
		set
		{
			if (!object.Equals(_selectedSearchModel, value))
			{
				_selectedSearchModel = value;
				OnPropertyChanged("SelectedSearchModel");
				if (_selectedSearchModel != null)
				{
					ExpandTreeNode(TreeList);
				}
				_selectedSearchModel = null;
				OnPropertyChanged("SelectedSearchModel");
			}
		}
	}

	public ObservableCollection<SearchModel> SearchItemsSourceCollection
	{
		get
		{
			return _searchItemsSourceCollection;
		}
		set
		{
			if (!object.Equals(_searchItemsSourceCollection, value))
			{
				_searchItemsSourceCollection = value;
				OnPropertyChanged("SearchItemsSourceCollection");
			}
		}
	}

	public ObservableCollection<TreeItem> TreeList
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

	public NewDeviceViewModel VmNewDevice
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("VmNewDevice");
			}
		}
	}

	public NewDeviceParamViewModel DeviceParamContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DeviceParamContext");
			}
		}
	}

	public GlobalPointsClass CurrentPoints => GlobalPointsClass.GetInstance(_siotId);

	public NewPlcDeviceViewModel(IWindowManager windowManager, IViewManager viewManager, string argProtocalName, Guid siotId, Guid? PLCID = null)
	{
		IsShowDeviceLimit = true;
		_searchItemsSourceCollection = new ObservableCollection<SearchModel>();
		TreeList = new ObservableCollection<TreeItem>();
		WindowManager = windowManager;
		ViewManager = viewManager;
		ProtocalName = argProtocalName;
		_siotId = siotId;
		this.PLCID = PLCID;
		if (!PLCID.HasValue)
		{
			CheckedDeviceCount();
		}
		Init();
		InitProtocalTree();
	}

	private void CheckedDeviceCount()
	{
		Task.Run(() =>
		{
			if (!CurrentPoints.ContinueConfigOutofDevice(1, "设备连接数已超出最大授权数，将无法启动数采及SCMS，是否确认新建设备?"))
			{
				Execute.OnUIThread(() =>
				{
					RequestClose(false);
				});
			}
		});
	}

	protected void Init()
	{
		if (PLCID.HasValue)
		{
			IsEdited = true;
			TitleName = "修改设备配置";
			VmNewDevice = new NewDeviceViewModel(WindowManager, ViewManager, PLCID.Value, _siotId);
			ProtocalContextChanged();
		}
		else
		{
			VmNewDevice = new NewDeviceViewModel(WindowManager, ViewManager, _siotId);
			TitleName = "新建设备";
		}
	}

	public virtual void Save()
	{
		if (ValiteData())
		{
			RequestClose(true);
		}
	}

	public bool ValiteData()
	{
		if (DeviceParamContext == null)
		{
			SYCMessageBox.Show("请选择驱动协议");
			return false;
		}
		if (DeviceParamContext.ProtocalDataContext == null)
		{
			SYCMessageBox.Show(DeviceParamContext.ProtocalName + "驱动缺失，请安装驱动后重试");
			return false;
		}
		string text = VmNewDevice.ValiteData();
		if (!string.IsNullOrEmpty(text))
		{
			SYCMessageBox.Show(text);
			return false;
		}
		text = DeviceParamContext.CheckConfig();
		if (!string.IsNullOrEmpty(text))
		{
			SYCMessageBox.Show(text);
			DeviceParamContext.PLCParas.Clear();
			return false;
		}
		return true;
	}

	public void TreeViewItem_Selected(object sender, RoutedEventArgs e)
	{
		if (e.OriginalSource is TreeViewItem treeViewItem)
		{
			treeViewItem.BringIntoView();
		}
		if (!((sender as TreeView)?.SelectedItem is TreeItem treeItem) || treeItem == null)
		{
			return;
		}
		ObservableCollection<TreeItem> childern = treeItem.Childern;
		if (childern == null || childern.Count != 0)
		{
			return;
		}
		string supplier = null;
		string mode = null;
		if (Enum.Parse(typeof(ProtocalNodeType), treeItem.ItemType) is ProtocalNodeType protocalNodeType)
		{
			switch (protocalNodeType)
			{
			case ProtocalNodeType.Model:
				supplier = treeItem.Parent.Tag?.ToString();
				mode = treeItem.Tag?.ToString();
				break;
			case ProtocalNodeType.Protocal:
				supplier = treeItem.Parent.Parent.Tag?.ToString();
				mode = treeItem.Parent.Tag?.ToString();
				break;
			}
		}
		ProtocalName = treeItem.Tag.ToString();
		ProtocalContextChanged(supplier, mode);
	}

	private void ProtocalContextChanged(string supplier = null, string mode = null)
	{
		NewDeviceParamViewModel newDeviceParamViewModel = null;
		newDeviceParamViewModel = ((ProtocalManagementHelper.Instance.GetProtocalType(ProtocalName) == "COM") ? new NewDeviceParamModbusSerialViewModel(ProtocalName, _siotId, PLCID, GetDeviceName) : (ProtocalName switch
		{
			"CAN_BUS" => new NewDeviceParamCanBusViewModel(ProtocalName, _siotId, PLCID), 
			"OPC_UA" => new NewDevieParamOPCUAViewModel(ProtocalName, _siotId, PLCID), 
			"Focas2" => new NewDeviceParamFocas2ViewModel(ProtocalName, _siotId, PLCID), 
			"Syntec_RemoteAPI" => new NewDeviceParamFocas2ViewModel(ProtocalName, _siotId, PLCID), 
			"EtherNet/IP_CIP" => new NewDevieParamAbcipViewModel(ProtocalName, _siotId, PLCID), 
			"Beckhoff_ADS_Tag" => new NewDevieParamBeckhoffADSTagViewModel(ProtocalName, _siotId, PLCID), 
			_ => new NewDeviceParamViewModel(ProtocalName, _siotId, PLCID), 
		}));
		if (!string.IsNullOrEmpty(supplier))
		{
			newDeviceParamViewModel.Supplier = newDeviceParamViewModel.SupplierList.FirstOrDefault((ProtocalSuppiler p) => p.key == supplier);
			if (!string.IsNullOrEmpty(mode))
			{
				newDeviceParamViewModel.Model = newDeviceParamViewModel.Supplier?.model?.FirstOrDefault((SuppilerModel p) => p.key == mode);
			}
		}
		DeviceParamContext = newDeviceParamViewModel;
	}

	private Tuple<string, string> GetDeviceName()
	{
		return new Tuple<string, string>(VmNewDevice.devname, VmNewDevice.olddevname);
	}

	private bool ExpandTreeNode(ObservableCollection<TreeItem> treeList)
	{
		foreach (TreeItem tree in treeList)
		{
			if (tree.ID.ToString() == SelectedSearchModel.Id)
			{
				tree.IsSelected = true;
				return true;
			}
			if (ExpandTreeNode(tree.Childern))
			{
				tree.ItemExpand = true;
				return true;
			}
		}
		return false;
	}

	private void InitProtocalTree()
	{
		List<ViewTreeItem> protocalTree = ProtocalManagementHelper.Instance.GetProtocalTree();
		List<TreeItem> list = new List<TreeItem>();
		list = FindHierarchicalChildNode(null, protocalTree);
		TreeList.AddRange(list);
		BuildSearchItems(TreeList);
	}

	private void BuildSearchItems(ObservableCollection<TreeItem> treeList)
	{
		foreach (TreeItem tree in treeList)
		{
			ObservableCollection<TreeItem> childern = tree.Childern;
			if (childern != null && childern.Count > 0)
			{
				BuildSearchItems(tree.Childern);
				continue;
			}
			TreeItem treeItem = tree;
			List<string> list = new List<string> { treeItem.Name };
			while (treeItem?.Parent != null)
			{
				list.Add(treeItem.Parent.Name);
				treeItem = treeItem.Parent;
			}
			list.Reverse();
			SearchModel searchModel = new SearchModel
			{
				Id = tree.ID.ToString(),
				Name = string.Join("->", list),
				Tag = tree
			};
			list.RemoveAt(0);
			searchModel.SearchField = string.Join("->", list);
			SearchItemsSourceCollection.Add(searchModel);
		}
	}

	private List<TreeItem> FindHierarchicalChildNode(TreeItem parentVim, List<ViewTreeItem> originalViewItemList)
	{
		string text = parentVim?.Tag?.ToString() ?? "root";
		List<TreeItem> list = new List<TreeItem>();
		for (int num = originalViewItemList.Count - 1; num >= 0; num--)
		{
			if (originalViewItemList[num].ParentID == text)
			{
				TreeItem childVim = new TreeItem
				{
					ID = Guid.NewGuid(),
					Tag = originalViewItemList[num].ID,
					Name = originalViewItemList[num].Name,
					ItemExpand = false,
					ItemType = originalViewItemList[num].ItemType.ToString(),
					Parent = parentVim
				};
				childVim.Parent = parentVim;
				ViewTreeItem viewTreeItem = originalViewItemList[num];
				if ((viewTreeItem == null || viewTreeItem.IsShow) && list.FirstOrDefault((TreeItem p) => p.Tag.ToString() == childVim.Tag?.ToString()) == null)
				{
					list.Add(childVim);
				}
				originalViewItemList.RemoveAt(num);
			}
		}
		foreach (TreeItem item in list)
		{
			item.Childern.AddRange(FindHierarchicalChildNode(item, originalViewItemList));
		}
		return list;
	}
}
