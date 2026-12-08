using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SCMSExplorer.Common;
using SCMSExplorer.Pages.Puppages.Inteface;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class IntefaceHttpViewModel : AutoUCScreenNode, IHandle<UpdateTabPages>, IHandle
{
	private DataGrid DataGrid;

	private IWindowManager WindowManager;

	private IEventAggregator EventAggregator;

	private ScmsIntefaceGroup _scmsIntefaceGroup;

	private bool _isUserInteraction;

	public static readonly string RefreshDatas = "RefreshDatas";

	public static readonly string ImportInteface = "ImportInteface";

	private bool IsLocal
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsLocal");
			}
		}
	}

	public string AddItemsCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("AddItemsCount");
			}
		}
	}

	public ObservableCollection<ScmsIntefaceHttp> DataItems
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

	public List<string> IntefaceHttpTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("IntefaceHttpTypes");
			}
		}
	}

	public ScmsIntefaceHttp SelectDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectDataItem");
			}
		}
	}

	public string URLColumnToolTips
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("URLColumnToolTips");
			}
		}
	}

	public string TriggerColumnToolTips
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TriggerColumnToolTips");
			}
		}
	}

	private void Update2LatestEntity(Guid? groupId = null)
	{
		groupId = groupId ?? _scmsIntefaceGroup?.Id;
		_scmsIntefaceGroup = BusinessSession.ScmsIntefaceGroupLogic.FirstOrDefault((ScmsIntefaceGroup e) => e.Id == groupId, simple: false);
	}

	public IntefaceHttpViewModel(IWindowManager argVindowManager, IEventAggregator argEventAggregator, Guid groupId, Guid nodeId, Guid systemVariableGroupId)
		: base(nodeId, systemVariableGroupId)
	{
		DataItems = new ObservableCollection<ScmsIntefaceHttp>();
		EventAggregator = argEventAggregator;
		WindowManager = argVindowManager;
		EventAggregator.Subscribe(this);
		LoadData(groupId);
	}

	public override void Close()
	{
		base.Close();
		EventAggregator.Unsubscribe(this);
	}

	protected override void OnViewLoaded()
	{
		base.OnViewLoaded();
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (DataItems == null)
		{
			return;
		}
		foreach (ScmsIntefaceHttp dataItem in DataItems)
		{
			AddMonitor(dataItem, cancel: true);
			dataItem.Refresh();
			AddMonitor(dataItem);
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	private void LoadData(Guid? groupId = null)
	{
		PopupProgressWindow.ShowProgress((PopupProgressWindow window) =>
		{
			window.UpdateMessage("加载中");
			Update2LatestEntity(groupId);
			if (_scmsIntefaceGroup != null)
			{
				IEnumerable<ScmsIntefaceHttp> enumerable = BusinessSession.ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => e.GroupId == _scmsIntefaceGroup.Id, simple: false);
				if (_scmsIntefaceGroup.IsMQTT)
				{
					IntefaceHttpTypes = new List<string> { "Subscribe", "Publish" };
					URLColumnToolTips = "以斜杠/起始的接口path 部分，待办不同的主题内容；接口调用时，自动加上分组服务环境配置作为前置URL";
					TriggerColumnToolTips = "Subscribe类型，无须配置触发条件，服务自动监听对应的主题，该主题发布时自动订阅";
				}
				else
				{
					IntefaceHttpTypes = new List<string> { "GET", "POST" };
					IsLocal = _scmsIntefaceGroup.HttpConfigurationObj.IsLocal;
					foreach (ScmsIntefaceHttp item in enumerable)
					{
						item.IsDisabledTrigger = IsLocal;
					}
					URLColumnToolTips = "以斜杠/起始的接口path 部分，不包含HTTP协议及域名；接口调用时，自动加上分组服务环境配置作为前置URL";
					TriggerColumnToolTips = "本地发布接口，无须配置触发条件，由外部服务资源调用触发";
				}
				DataItems = new ObservableCollection<ScmsIntefaceHttp>(enumerable);
				foreach (ScmsIntefaceHttp item2 in enumerable)
				{
					item2.SiotId = SiotId;
					item2.ScmsIntefaceHttps = DataItems;
				}
				DataItems.CollectionChanged += DataItems_CollectionChanged;
				RefreshSequence();
			}
		});
	}

	private void DataItems_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (ScmsIntefaceHttp newItem in e.NewItems)
			{
				AddMonitor(newItem);
			}
		}
		if (e.OldItems == null)
		{
			return;
		}
		foreach (ScmsIntefaceHttp oldItem in e.OldItems)
		{
			AddMonitor(oldItem, cancel: true);
		}
	}

	private void AddMonitor(ScmsIntefaceHttp entity, bool cancel = false)
	{
		entity.PropertyChanged -= Entity_PropertyChanged;
		if (!cancel)
		{
			entity.PropertyChanged += Entity_PropertyChanged;
		}
	}

	private void Entity_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		StartEdited();
	}

	private void RefreshSequence()
	{
		int num = 1;
		foreach (ScmsIntefaceHttp dataItem in DataItems)
		{
			AddMonitor(dataItem, cancel: true);
			dataItem.Sequence = num++;
			AddMonitor(dataItem);
		}
	}

	public void Add()
	{
		StartEdited();
		int num = 1;
		string defaultName;
		do
		{
			defaultName = "接口方法" + num;
			num++;
		}
		while (DataItems.Any((ScmsIntefaceHttp e) => e.Name == defaultName));
		ScmsIntefaceHttp scmsIntefaceHttp = new ScmsIntefaceHttp
		{
			Id = Guid.NewGuid(),
			GroupId = _scmsIntefaceGroup.Id,
			Name = defaultName,
			IsLive = true,
			IsNew = true,
			InsertTime = WholeImportHelper.GetTimeStamp(),
			IsDirty = true,
			SiotId = SiotId,
			ScmsIntefaceHttps = DataItems
		};
		if (_scmsIntefaceGroup.IsMQTT)
		{
			scmsIntefaceHttp.RequestType = "Subscribe";
			scmsIntefaceHttp.URL = "/Service/Topic";
		}
		else
		{
			scmsIntefaceHttp.RequestType = "GET";
			scmsIntefaceHttp.URL = "/HTTPMethod";
			scmsIntefaceHttp.IsDisabledTrigger = IsLocal;
		}
		DataItems.Add(scmsIntefaceHttp);
		SelectDataItem = scmsIntefaceHttp;
		DataGrid.ScrollIntoView(SelectDataItem);
		DataGrid.TryFocus(SelectDataItem);
		RefreshSequence();
	}

	public void AddItems()
	{
		if (string.IsNullOrWhiteSpace(AddItemsCount))
		{
			SYCMessageBox.Show("批量添加的数量不能为空！");
			return;
		}
		if (!Regex.IsMatch(AddItemsCount, "^[1-9]+\\d*$"))
		{
			SYCMessageBox.Show("批量添加的数量格式不正确，请重新输入一个正整数！");
			return;
		}
		if (SelectDataItem == null)
		{
			SYCMessageBox.Show("请选择批量添加模板接口！");
			return;
		}
		if (string.IsNullOrWhiteSpace(SelectDataItem.Name))
		{
			SYCMessageBox.Show("模板接口名称不能为空！");
			return;
		}
		if (string.IsNullOrWhiteSpace(SelectDataItem.URL))
		{
			SYCMessageBox.Show("模板URL不能为空！");
			return;
		}
		List<ScmsIntefaceHttp> batchItems = new List<ScmsIntefaceHttp>();
		if (SelectDataItem.Configs == null)
		{
			SelectDataItem.LoadConfig(SiotId);
		}
		if (SelectDataItem.ScmsIntefaceTag == null)
		{
			SelectDataItem.LoadTagConfig(SiotId);
		}
		StartEdited();
		if (PopupProgressWindow.ShowProgress((PopupProgressWindow window) =>
		{
			long num = NextNum(SelectDataItem.Name, out var strPart);
			long num2 = NextNum(SelectDataItem.URL, out var strPart2);
			int num3 = int.Parse(AddItemsCount);
			Dictionary<string, List<ScmsIntefaceHttp>> dictionary = (from e in DataItems
				group e by e.Name?.Trim()).ToDictionary((IGrouping<string, ScmsIntefaceHttp> key) => key.Key, (IGrouping<string, ScmsIntefaceHttp> value) => value.ToList());
			Dictionary<string, List<ScmsIntefaceHttp>> dictionary2 = (from e in DataItems
				group e by e.URL?.Trim()).ToDictionary((IGrouping<string, ScmsIntefaceHttp> key) => key.Key, (IGrouping<string, ScmsIntefaceHttp> value) => value.ToList());
			long timeStamp = WholeImportHelper.GetTimeStamp();
			for (int num4 = 0; num4 < num3; num4++)
			{
				window.UpdateMessage($"{num4}/{num3}");
				ScmsIntefaceHttp scmsIntefaceHttp = SelectDataItem.DeepCopy() as ScmsIntefaceHttp;
				scmsIntefaceHttp.Id = Guid.NewGuid();
				scmsIntefaceHttp.IsNew = true;
				scmsIntefaceHttp.InsertTime = timeStamp++;
				scmsIntefaceHttp.IsDisabledTrigger = IsLocal;
				scmsIntefaceHttp.SiotId = SiotId;
				scmsIntefaceHttp.ScmsIntefaceHttps = DataItems;
				foreach (ScmsIntefaceHttpConfig item in scmsIntefaceHttp.Configs)
				{
					List<ScmsIntefaceHttpConfig> list = scmsIntefaceHttp.Configs.Where((ScmsIntefaceHttpConfig e) =>
					{
						Guid? parentId = e.ParentId;
						Guid id = item.Id;
						if (!parentId.HasValue)
						{
							return false;
						}
						return !parentId.HasValue || parentId.GetValueOrDefault() == id;
					}).ToList();
					item.Id = Guid.NewGuid();
					item.IsNew = true;
					item.IntefaceId = scmsIntefaceHttp.Id;
					foreach (ScmsIntefaceHttpConfig item2 in list)
					{
						item2.ParentId = item.Id;
					}
				}
				if (scmsIntefaceHttp.ScmsIntefaceTag != null)
				{
					scmsIntefaceHttp.ScmsIntefaceTag.Id = Guid.NewGuid();
					scmsIntefaceHttp.ScmsIntefaceTag.IsNew = true;
					scmsIntefaceHttp.ScmsIntefaceTag.IntefaceId = scmsIntefaceHttp.Id;
				}
				string text;
				do
				{
					text = strPart + num;
					num++;
				}
				while (dictionary.ContainsKey(text));
				scmsIntefaceHttp.Name = text;
				if (IsLocal || scmsIntefaceHttp.RequestType == "Subscribe")
				{
					string text2;
					do
					{
						text2 = strPart2 + num2;
						num2++;
					}
					while (dictionary2.ContainsKey(text2));
					scmsIntefaceHttp.URL = text2;
				}
				batchItems.Add(scmsIntefaceHttp);
			}
			BusinessSession.ScmsIntefaceHttpLogic.PostProcessing(batchItems);
		}))
		{
			DataItems.AddRange(batchItems);
			SelectDataItem = batchItems.First();
			DataGrid.ScrollIntoView(SelectDataItem);
			DataGrid.TryFocus(SelectDataItem);
			RefreshSequence();
		}
	}

	private long NextNum(string name, out string strPart)
	{
		string text = Regex.Replace(name, "[^0-9]+", "*").Split('*').Last();
		long result = 1L;
		if (!string.IsNullOrEmpty(text))
		{
			result = long.Parse(text);
			strPart = name.Substring(0, name.Length - text.Length);
		}
		else
		{
			strPart = name;
		}
		return result;
	}

	public void Delete()
	{
		if (DataGrid.SelectedItems == null || DataGrid.SelectedItems.Count == 0)
		{
			SYCMessageBox.Show("请选择要删除的接口");
		}
		else
		{
			if (SYCMessageBox.Show($"是否确认删除选中的【{DataGrid.SelectedItems.Count}】个接口？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			List<ScmsIntefaceHttp> deleteItems = DataGrid.SelectedItems.OfType<ScmsIntefaceHttp>().ToList();
			if (!PopupProgressWindow.ShowProgress((PopupProgressWindow window) =>
			{
				window.UpdateMessage("删除中");
				BusinessSession.ScmsIntefaceHttpLogic.Delete(deleteItems.Where((ScmsIntefaceHttp e) => !e.IsNew));
			}))
			{
				return;
			}
			foreach (ScmsIntefaceHttp item in deleteItems)
			{
				DataItems.Remove(item);
			}
			RefreshSequence();
			RefreshUI();
		}
	}

	public void Save()
	{
		try
		{
			List<ScmsIntefaceHttp> dirtys = DataItems.Where((ScmsIntefaceHttp e) => e.IsDirty || e.IsNew).ToList();
			if (!dirtys.Any())
			{
				return;
			}
			Update2LatestEntity();
			Lazy<Dictionary<string, string>> otherUrls = _scmsIntefaceGroup.GetOtherUrls(SiotId);
			foreach (ScmsIntefaceHttp item in dirtys)
			{
				if (!item.Validate(out var error, _scmsIntefaceGroup, DataItems, otherUrls))
				{
					SelectDataItem = item;
					DataGrid.ScrollIntoView(SelectDataItem);
					SYCMessageBox.Show(error);
					return;
				}
			}
			foreach (ScmsIntefaceHttp item2 in dirtys)
			{
				AddMonitor(item2, cancel: true);
			}
			if (!PopupProgressWindow.ShowProgress((PopupProgressWindow window) =>
			{
				window.UpdateMessage("保存中");
				BusinessSession.ScmsIntefaceHttpLogic.Save(dirtys);
			}))
			{
				return;
			}
			foreach (ScmsIntefaceHttp item3 in dirtys)
			{
				AddMonitor(item3);
			}
			RefreshUI();
			FinishEdited();
			SYCMessageBox.Show("保存成功");
		}
		catch (Exception ex)
		{
			SYCLog.Error(ex);
			SYCMessageBox.Show(ex.Message);
		}
	}

	public void EditTriggerType(ScmsIntefaceHttp current)
	{
		if (current != null)
		{
			IntefaceTriggerConfigViewModel intefaceTriggerConfigViewModel = new IntefaceTriggerConfigViewModel(WindowManager, SiotId)
			{
				ScmsIntefaceHttp = (current.DeepCopy() as ScmsIntefaceHttp),
				ScmsIntefaceHttps = DataItems
			};
			BusinessSession.ScmsIntefaceHttpLogic.PostProcessing(new ScmsIntefaceHttp[1] { intefaceTriggerConfigViewModel.ScmsIntefaceHttp });
			if (WindowManager.ShowDialog(intefaceTriggerConfigViewModel) == true)
			{
				current.TriggerConfiguration = intefaceTriggerConfigViewModel.ScmsIntefaceHttp.TriggerConfiguration;
				current.TriggerType = intefaceTriggerConfigViewModel.ScmsIntefaceHttp.TriggerType;
				BusinessSession.ScmsIntefaceHttpLogic.PostProcessing(new ScmsIntefaceHttp[1] { current });
				current.OnPropertyChanged("DisplayTxtTriggerConfiguration");
			}
		}
	}

	public void EditIntefaceConfig(ScmsIntefaceHttp current)
	{
		if (current != null)
		{
			ScmsIntefaceHttp scmsIntefaceHttp = current.DeepCopy() as ScmsIntefaceHttp;
			IntefaceConfigViewModelBase intefaceConfigViewModelBase = null;
			intefaceConfigViewModelBase = ((!_scmsIntefaceGroup.IsMQTT) ? ((IntefaceConfigViewModelBase)new IntefaceConfigViewModel(WindowManager, SiotId, SystemVariableGroupId)
			{
				ScmsIntefaceHttp = scmsIntefaceHttp
			}) : ((IntefaceConfigViewModelBase)new IntefaceMQTTConfigViewModel(WindowManager, SiotId, SystemVariableGroupId)
			{
				ScmsIntefaceHttp = scmsIntefaceHttp
			}));
			if (WindowManager.ShowDialog(intefaceConfigViewModelBase) == true)
			{
				current.Configs = intefaceConfigViewModelBase.ScmsIntefaceHttp.Configs;
				current.ScmsIntefaceTag = intefaceConfigViewModelBase.ScmsIntefaceHttp.ScmsIntefaceTag;
				current.IsDirty = true;
			}
		}
	}

	public void RequestTypeDropDownOpened()
	{
		_isUserInteraction = true;
	}

	public void RequestTypeDropDownClosed()
	{
		_isUserInteraction = false;
	}

	public void RequestTypeSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_isUserInteraction)
		{
			return;
		}
		ComboBox comboBox = sender as ComboBox;
		if (!(comboBox.DataContext is ScmsIntefaceHttp scmsIntefaceHttp) || SelectDataItem != scmsIntefaceHttp)
		{
			return;
		}
		if (scmsIntefaceHttp.Configs == null)
		{
			scmsIntefaceHttp.LoadConfig(SiotId);
		}
		if (scmsIntefaceHttp.ScmsIntefaceTag == null)
		{
			scmsIntefaceHttp.LoadTagConfig(SiotId);
		}
		if (!scmsIntefaceHttp.Configs.Any() && string.IsNullOrEmpty(scmsIntefaceHttp.ScmsIntefaceTag?.Tags))
		{
			return;
		}
		if (SYCMessageBox.Show("确认修改请求类型，以及删除相关配置信息？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.Yes)
		{
			scmsIntefaceHttp.Configs = new List<ScmsIntefaceHttpConfig>();
			if (scmsIntefaceHttp.ScmsIntefaceTag != null)
			{
				scmsIntefaceHttp.ScmsIntefaceTag.Tags = null;
			}
		}
		else
		{
			IList removedItems = e.RemovedItems;
			if (removedItems != null && removedItems.Count > 0)
			{
				comboBox.SelectedItem = e.RemovedItems[0];
			}
		}
	}

	public void Export()
	{
		Update2LatestEntity();
		IntefaceConfigImportExportHelper.Export(new ScmsIntefaceGroup[1] { _scmsIntefaceGroup }, SiotId);
	}

	public void Import()
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = ImportInteface,
				Value = SiotId
			}, GatewayManageViewModel.MessageChannelId);
		}
	}

	private void StartEdited()
	{
		TabItem tabItem = ((FrameworkElement)View).Parent as TabItem;
		string text = tabItem.Tag.ToString();
		if (!text.EndsWith("*"))
		{
			tabItem.Tag = text + "*";
		}
	}

	private void FinishEdited()
	{
		TabItem tabItem = ((FrameworkElement)View).Parent as TabItem;
		string text = tabItem.Tag.ToString();
		if (text.EndsWith("*"))
		{
			tabItem.Tag = text.TrimEnd('*');
		}
	}

	public void DataGrid_Ascending(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: not null } frameworkElement && DataGrid != null && DataGrid.Items != null)
		{
			DataGrid.Items.SortDescriptions.Clear();
			DataGrid.Items.SortDescriptions.Add(new SortDescription(frameworkElement.Tag.ToString(), ListSortDirection.Ascending));
		}
	}

	public void DataGrid_Descending(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: not null } frameworkElement && DataGrid != null && DataGrid.Items != null)
		{
			DataGrid.Items.SortDescriptions.Clear();
			DataGrid.Items.SortDescriptions.Add(new SortDescription(frameworkElement.Tag.ToString(), ListSortDirection.Descending));
		}
	}

	public void Handle(UpdateTabPages message)
	{
		if (message?.Mark == RefreshDatas)
		{
			LoadData();
		}
	}
}
