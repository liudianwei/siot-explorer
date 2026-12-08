using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using BaseDataBase;
using SCMSExplorer.Model;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class OpcServerAddRoleViewModel : AutoScreen
{
	private Guid _siotId;

	private Guid _opcuaId;

	private bool isCheckedAllRead;

	private bool isCheckedAllWrite;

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

	public ObservableCollection<VariableMode> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataItems");
			}
		}
	}

	private List<VariableMode> _allDataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("_allDataItems");
			}
		}
	}

	public TreeItem SelectedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedItem");
			}
		}
	}

	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public bool IsCheckedAllRead
	{
		get
		{
			return isCheckedAllRead;
		}
		set
		{
			if (isCheckedAllRead != value)
			{
				isCheckedAllRead = value;
				OnPropertyChanged("IsCheckedAllRead");
			}
		}
	}

	public bool IsCheckedAllWrite
	{
		get
		{
			return isCheckedAllWrite;
		}
		set
		{
			if (isCheckedAllWrite != value)
			{
				isCheckedAllWrite = value;
				OnPropertyChanged("IsCheckedAllWrite");
			}
		}
	}

	public OpcServerAddRoleViewModel(Guid siotId, Guid opcuaId)
	{
		TreeList = new ObservableCollection<TreeItem>();
		DataItems = new ObservableCollection<VariableMode>();
		_allDataItems = new List<VariableMode>();
		Title = "可访问变量";
		_siotId = siotId;
		_opcuaId = opcuaId;
		LoadConfig();
	}

	private void LoadConfig()
	{
		LoadTreeDataBase();
		InitVariables();
	}

	public void LoadTreeDataBase()
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		TreeList.Clear();
		List<scmsTree> list = baseDbContext.scmsTree.AsNoTracking().ToList();
		scmsTree scmsTree2 = list.SingleOrDefault((scmsTree l) => l.nodeFatherId == _siotId && l.nodeType == "Default");
		if (scmsTree2 != null)
		{
			TreeItem argTreeItem = new TreeItem
			{
				ID = scmsTree2.nodeId,
				Name = scmsTree2.nodeName,
				ItemType = scmsTree2.nodeType,
				Childern = new ObservableCollection<TreeItem>()
			};
			LoadTreeDataBase(list, argTreeItem);
		}
	}

	public void LoadTreeDataBase(List<scmsTree> m_TreeList, TreeItem argTreeItem)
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
			if (argTreeItem.ItemType == "protocal" || treeItem.ItemType == "InnerVariable")
			{
				TreeList.Add(treeItem);
			}
			else
			{
				argTreeItem.Childern.Add(treeItem);
			}
			LoadTreeDataBase(m_TreeList, treeItem);
		}
	}

	public void InitVariables()
	{
		DataItems.Clear();
		_allDataItems.Clear();
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		List<scmsInnerVariable> source = nodeDbContext.scmsInnerVariable.AsNoTracking().ToList();
		List<scmsVariable> source2 = nodeDbContext.scmsVariable.AsNoTracking().ToList();
		List<ScmsOpcuaServerVariable> exsitvariables = nodeDbContext.ScmsOpcuaServerVariables.AsNoTracking().ToList();
		ConcurrentBag<VariableMode> concurrentBag = new ConcurrentBag<VariableMode>();
		Parallel.ForEach(source, (scmsInnerVariable item) =>
		{
			ScmsOpcuaServerVariable scmsOpcuaServerVariable = exsitvariables.FirstOrDefault((ScmsOpcuaServerVariable p) => p.vName == item.vName);
			concurrentBag.Add(new VariableMode
			{
				ID = item.vId,
				Name = item.vName,
				Desc = item.vDesc,
				DataType = item.vDataType,
				ArrayId = item.vArrayId,
				ReadEnable = (scmsOpcuaServerVariable == null || scmsOpcuaServerVariable.vReadEnable != 0),
				WriteEnable = (scmsOpcuaServerVariable == null || scmsOpcuaServerVariable.vWriteEnable != 0),
				AddTime = item.vAddTime
			});
		});
		Parallel.ForEach(source2, (scmsVariable item) =>
		{
			ScmsOpcuaServerVariable scmsOpcuaServerVariable = exsitvariables.FirstOrDefault((ScmsOpcuaServerVariable p) => p.vName == item.vName);
			concurrentBag.Add(new VariableMode
			{
				ID = item.vId,
				Name = item.vName,
				Desc = item.vDesc,
				DataType = item.vDataType,
				ArrayId = item.vArrayId,
				ReadEnable = (scmsOpcuaServerVariable == null || scmsOpcuaServerVariable.vReadEnable != 0),
				WriteEnable = (scmsOpcuaServerVariable == null || scmsOpcuaServerVariable.vWriteEnable != 0),
				AddTime = item.vAddTime
			});
		});
		_allDataItems.AddRange(concurrentBag.OrderBy((VariableMode l) => l.AddTime));
	}

	public void RefreshDataItems()
	{
		DataItems.Clear();
		List<VariableMode> list = _allDataItems.Where((VariableMode l) => l.ArrayId == SelectedItem.ID).ToList();
		int count = 1;
		list.ForEach((VariableMode p) =>
		{
			p.Number = count++;
		});
		IsCheckedAllRead = list.FirstOrDefault((VariableMode p) => !p.ReadEnable) == null;
		IsCheckedAllWrite = list.FirstOrDefault((VariableMode p) => !p.WriteEnable) == null;
		DataItems.AddRange(list);
	}

	public void SetAllRead()
	{
		foreach (VariableMode dataItem in DataItems)
		{
			dataItem.ReadEnable = isCheckedAllRead;
		}
	}

	public void SetAllWrite()
	{
		foreach (VariableMode dataItem in DataItems)
		{
			dataItem.WriteEnable = isCheckedAllWrite;
		}
	}

	public void SelectedTreeItemChanged(object sender, RoutedEventArgs e)
	{
		if (e.OriginalSource is TreeViewItem treeViewItem)
		{
			treeViewItem.BringIntoView();
		}
		if ((sender as TreeView)?.SelectedItem is TreeItem treeItem && treeItem != null)
		{
			SelectedItem = treeItem;
			if (SelectedItem.ItemType == "innerVariableList" || SelectedItem.ItemType == "SystemVariableArray" || SelectedItem.ItemType == "variablelist")
			{
				RefreshDataItems();
			}
		}
	}

	public void Confirm()
	{
		try
		{
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				using DbContextTransaction dbContextTransaction = nodeDbContext.Database.BeginTransaction();
				ConcurrentBag<ScmsOpcuaServerVariable> concurrentBag = new ConcurrentBag<ScmsOpcuaServerVariable>();
				Parallel.ForEach(_allDataItems, (VariableMode v) =>
				{
					concurrentBag.Add(new ScmsOpcuaServerVariable
					{
						vName = v.Name,
						vReadEnable = (v.ReadEnable ? 1 : 0),
						vWriteEnable = (v.WriteEnable ? 1 : 0)
					});
				});
				nodeDbContext.ScmsOpcuaServerVariables.RemoveRange(nodeDbContext.ScmsOpcuaServerVariables.ToArray());
				nodeDbContext.ScmsOpcuaServerVariables.AddRange(concurrentBag.ToArray());
				nodeDbContext.SaveChanges();
				dbContextTransaction.Commit();
			}
			RequestClose(true);
		}
		catch (Exception ex)
		{
			SYCLog.Error("保存opcuaserver角色失败： ", ex);
			SYCMessageBox.Show("保存失败，" + ex.Message);
		}
	}
}
