using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Xml;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Folding;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using Newtonsoft.Json;
using SCMSExplorer.Common;
using SCMSExplorer.Pages.Puppages.Inteface;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public abstract class IntefaceConfigViewModelBase : AutoScreenNode
{
	private bool IsNodeTypeSelectionChanging;

	private bool NodePropertySelectionChanging;

	protected IWindowManager WindowManager;

	protected ScmsIntefaceHttp _scmsIntefaceHttp;

	protected IntefaceConfigHelper _intefaceConfigHelper;

	private Dictionary<TextEditor, Tuple<FoldingStrategyCharBase, FoldingManager>> FoldingDic = new Dictionary<TextEditor, Tuple<FoldingStrategyCharBase, FoldingManager>>();

	private Lazy<Dictionary<string, string>> AllTags;

	public List<string> ReadActions
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ReadActions");
			}
		}
	}

	public bool CanAddChild
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanAddChild");
			}
		}
	}

	public bool CanAddBrother
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanAddBrother");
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

	public string ToolTipsParam
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ToolTipsParam");
			}
		}
	}

	public string ToolTipsValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ToolTipsValue");
			}
		}
	}

	public virtual ScmsIntefaceHttp ScmsIntefaceHttp
	{
		get
		{
			return _scmsIntefaceHttp;
		}
		set
		{
			if (!object.Equals(_scmsIntefaceHttp, value))
			{
				_scmsIntefaceHttp = value;
				OnPropertyChanged("ScmsIntefaceHttp");
			}
		}
	}

	public IntefaceConfigViewModelBase(IWindowManager windowManager, Guid nodeId, Guid systemVariableGroupId)
		: base(nodeId, systemVariableGroupId)
	{
		ReadActions = new List<string> { "read" };
		Title = "接口数据配置";
		ToolTipsValue = "可输入固定值，或关联变量； 如果属性设置了tag、code、result_code、time、query_time类型，该处不用配置，为系统自动赋值；";
		WindowManager = windowManager;
		AllTags = new Lazy<Dictionary<string, string>>(() =>
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			using NodeDbContext nodeDbContext = new NodeDbContext(SiotId);
			foreach (scmsInnerVariable item in (IEnumerable<scmsInnerVariable>)nodeDbContext.scmsInnerVariable)
			{
				dictionary.Add(item.vName, item.vDataType);
			}
			foreach (scmsVariable item2 in (IEnumerable<scmsVariable>)nodeDbContext.scmsVariable)
			{
				dictionary.Add(item2.vName, item2.vDataType);
			}
			return dictionary;
		});
	}

	public void NodeTypeSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (IsNodeTypeSelectionChanging)
		{
			return;
		}
		IsNodeTypeSelectionChanging = true;
		string type = ((FrameworkElement)sender).Tag.ToString();
		ObservableCollection<ScmsIntefaceHttpConfig> observableCollection = GetDataSource(type);
		if (e != null && e.RemovedItems.Count > 0 && e.AddedItems.Count > 0 && e.RemovedItems[0].ToString() == "object" && e.AddedItems[0].ToString() == "array")
		{
			foreach (ScmsIntefaceHttpConfig selectedIncludeChild in _intefaceConfigHelper.GetSelectedIncludeChildren(GetSelected(type), observableCollection, includeSelf: false))
			{
				selectedIncludeChild.Parent = null;
				observableCollection.Remove(selectedIncludeChild);
			}
		}
		_intefaceConfigHelper.CorrectData(observableCollection, type, ValidateTypeFn);
		_intefaceConfigHelper.CorrectData(observableCollection, type, ValidateTypeFn);
		IsNodeTypeSelectionChanging = false;
	}

	public void NodePropertySelectionChanged(object sender, EventArgs e)
	{
		if (!NodePropertySelectionChanging)
		{
			NodePropertySelectionChanging = true;
			string type = ((FrameworkElement)sender).Tag.ToString();
			ObservableCollection<ScmsIntefaceHttpConfig> list = GetDataSource(type);
			_intefaceConfigHelper.CorrectData(list, type, ValidateTypeFn);
			NodePropertySelectionChanging = false;
		}
	}

	public void ConfigDataGrid_Fold(object sender, RoutedEventArgs e)
	{
		string type = ((FrameworkElement)sender).Tag?.ToString();
		ScmsIntefaceHttpConfig selected = GetSelected(type);
		FoldTreeNode(selected, "▶" != selected.TreeIcon, GetDataSource(type));
	}

	public void SelectVariable(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			frameworkElement.Tag.ToString();
			ScmsIntefaceHttpConfig scmsIntefaceHttpConfig = frameworkElement.DataContext as ScmsIntefaceHttpConfig;
			CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(new List<string>(), SiotId, SystemVariableGroupId);
			if (WindowManager.ShowDialog(commonVariableChoseViewModel) == true)
			{
				scmsIntefaceHttpConfig.Value = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			}
		}
	}

	public void AddItemHeader(object sender, RoutedEventArgs e)
	{
		string type = ((FrameworkElement)sender).Tag.ToString();
		SetSelected(_intefaceConfigHelper.AddItem(GetSelected(type), GetDataSource(type), type, isHeader: true));
		RefreshUI();
	}

	public void AddItem(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: var tag } frameworkElement)
		{
			string type = tag?.ToString();
			ScmsIntefaceHttpConfig selected = frameworkElement.DataContext as ScmsIntefaceHttpConfig;
			ObservableCollection<ScmsIntefaceHttpConfig> list = GetDataSource(type);
			if (!((frameworkElement.Parent as StackPanel).FindName("menuPop") is Popup popup))
			{
				SetSelected(_intefaceConfigHelper.AddItem(selected, list, type));
			}
			else if (sender is Button)
			{
				_intefaceConfigHelper.UpdateCanAdd(selected, out var canAddBrother, out var canAddChild);
				CanAddBrother = canAddBrother;
				CanAddChild = canAddChild;
				popup.IsOpen = true;
			}
			else if (sender is MenuItem menuItem)
			{
				popup.IsOpen = false;
				SetSelected(_intefaceConfigHelper.AddItem(selected, list, type, isHeader: false, menuItem.Header?.ToString() == "添加子节点"));
			}
			RefreshUI();
		}
	}

	public void DeleteItem(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: var tag } frameworkElement)
		{
			string type = tag?.ToString();
			ScmsIntefaceHttpConfig scmsIntefaceHttpConfig = frameworkElement.DataContext as ScmsIntefaceHttpConfig;
			string messageBoxText = "是否确认删除该节点？";
			if (scmsIntefaceHttpConfig.HasChildren)
			{
				messageBoxText = "是否确认删除该节点及其所有子节点？";
			}
			if (SYCMessageBox.Show(messageBoxText, "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				ObservableCollection<ScmsIntefaceHttpConfig> list = GetDataSource(type);
				_intefaceConfigHelper.DeleteItem(list, scmsIntefaceHttpConfig);
			}
			RefreshUI();
		}
	}

	public void TagConfiguration(object sender, RoutedEventArgs e)
	{
		if (ScmsIntefaceHttp.ScmsIntefaceTag == null)
		{
			ScmsIntefaceHttp.LoadTagConfig(SiotId);
			if (ScmsIntefaceHttp.ScmsIntefaceTag == null)
			{
				ScmsIntefaceHttp.ScmsIntefaceTag = new ScmsIntefaceTag
				{
					Id = Guid.NewGuid(),
					IntefaceId = ScmsIntefaceHttp.Id
				};
			}
		}
		CommonMultiVariableChoseViewModel commonMultiVariableChoseViewModel = new CommonMultiVariableChoseViewModel(ScmsIntefaceHttp.ScmsIntefaceTag?.Tags, SiotId, SystemVariableGroupId, 0, ',', canEmpty: true);
		if (WindowManager.ShowDialog(commonMultiVariableChoseViewModel) == true)
		{
			ScmsIntefaceHttp.ScmsIntefaceTag.Tags = string.Join(",", commonMultiVariableChoseViewModel.VariableSelectedItems.Select((VariableDataItem f) => f.VariableName));
		}
	}

	public bool JsonFormat(object sender, RoutedEventArgs e)
	{
		TextEditor textEditor = GetTextEditor((sender as Button).Tag?.ToString());
		if (ConvertJsonString(textEditor.Text, out var format))
		{
			textEditor.Text = format;
			PopupWindow.ShowMessage(MainWindow, "格式化完成", success: true);
			return true;
		}
		return false;
	}

	public void ConvertJson(object sender, RoutedEventArgs e)
	{
		if (!JsonFormat(sender, e))
		{
			return;
		}
		string type = (sender as Button).Tag?.ToString();
		TextEditor textEditor = GetTextEditor(type);
		try
		{
			List<ScmsIntefaceHttpConfig> list = _intefaceConfigHelper.JsonToList(textEditor.Text, type);
			ObservableCollection<ScmsIntefaceHttpConfig> observableCollection = GetDataSource(type);
			observableCollection.Clear();
			observableCollection.AddRange(list);
			foreach (ScmsIntefaceHttpConfig item in list)
			{
				_intefaceConfigHelper.RefreshNode(item);
			}
			RefreshUI();
			PopupWindow.ShowMessage(MainWindow, "解析完成", success: true);
		}
		catch (Exception ex)
		{
			SYCLog.Error(ex);
			PopupWindow.ShowMessage(MainWindow, ex.Message);
		}
	}

	protected virtual void RefreshUI()
	{
	}

	protected void BodyTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 1 })
		{
			string type = ((FrameworkElement)sender).Tag?.ToString();
			if (Validate(type, out var format))
			{
				GetTextEditor(type).Text = format;
				PopupWindow.ShowMessage(MainWindow, "已同步示例值", success: true);
			}
		}
	}

	protected bool Validate(string type, out string format)
	{
		format = null;
		try
		{
			string str = JsonConvert.SerializeObject(_intefaceConfigHelper.ToJson(null, GetDataSource(type)));
			if (ConvertJsonString(str, out format))
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			PopupWindow.ShowMessage(MainWindow, "数据结构配置错误，同步示例值失败：" + Environment.NewLine + ex.Message);
		}
		return false;
	}

	protected void SetObject<T>(ref T obj, object value) where T : class
	{
		obj = value as T;
		if (obj is TextEditor editor)
		{
			UpdateEditor(editor);
		}
	}

	protected abstract ScmsIntefaceHttpConfig GetSelected(string type);

	protected abstract void SetSelected(ScmsIntefaceHttpConfig entity);

	protected abstract DataGrid GetDataGrid(string type);

	protected abstract ObservableCollection<ScmsIntefaceHttpConfig> GetDataSource(string type);

	protected abstract TextEditor GetTextEditor(string type);

	protected void UpdateEditor(TextEditor editor)
	{
		if (!(editor.SyntaxHighlighting?.Name != "Json"))
		{
			return;
		}
		using (Stream input = Assembly.GetAssembly(typeof(EntityBase)).GetManifestResourceStream("SYC.Common.Json.xshd"))
		{
			using XmlTextReader reader = new XmlTextReader(input);
			editor.SyntaxHighlighting = HighlightingLoader.Load(reader, HighlightingManager.Instance);
		}
		editor.TextChanged += (object sender, EventArgs e) =>
		{
			if (!FoldingDic.ContainsKey(editor))
			{
				FoldingDic[editor] = new Tuple<FoldingStrategyCharBase, FoldingManager>(new MixedFoldingStrategy(), FoldingManager.Install(editor.TextArea));
			}
			FoldingDic[editor].Item1.UpdateFoldings(FoldingDic[editor].Item2, editor.Document);
		};
	}

	protected void BuildTree(IEnumerable<ScmsIntefaceHttpConfig> entities)
	{
		foreach (ScmsIntefaceHttpConfig entity in entities)
		{
			int num = 1;
			ScmsIntefaceHttpConfig parent = entity;
			do
			{
				parent = entities.FirstOrDefault((ScmsIntefaceHttpConfig e) =>
				{
					Guid id = e.Id;
					Guid? parentId = parent.ParentId;
					return id == parentId;
				});
				if (parent != null)
				{
					num++;
				}
				if (entity.Parent == null)
				{
					entity.Parent = parent;
				}
			}
			while (parent != null);
			entity.Depth = num;
			_intefaceConfigHelper.RefreshNode(entity);
		}
	}

	protected void FoldTreeNode(ScmsIntefaceHttpConfig entity, bool value, ObservableCollection<ScmsIntefaceHttpConfig> list)
	{
		if (entity == null)
		{
			return;
		}
		entity.TreeIcon = (value ? "▶" : "▼");
		foreach (ScmsIntefaceHttpConfig item in list)
		{
			if (item.ParentId == entity.Id)
			{
				item.Hide = value;
				if (item.HasChildren)
				{
					FoldTreeNode(item, value, list);
				}
			}
		}
	}

	protected void ScrollIntoView(ScmsIntefaceHttpConfig newItem)
	{
		DataGrid dataGrid = GetDataGrid(newItem.Type);
		if (dataGrid != null)
		{
			dataGrid.ScrollIntoView(newItem);
			dataGrid.TryFocus(newItem);
		}
	}

	protected bool ConvertJsonString(string str, out string format)
	{
		format = str;
		try
		{
			JsonSerializer jsonSerializer = new JsonSerializer();
			JsonTextReader reader = new JsonTextReader(new StringReader(str));
			object obj = jsonSerializer.Deserialize(reader);
			if (obj != null)
			{
				StringWriter stringWriter = new StringWriter();
				JsonTextWriter jsonWriter = new JsonTextWriter(stringWriter)
				{
					Formatting = Newtonsoft.Json.Formatting.Indented,
					Indentation = 4,
					IndentChar = ' '
				};
				jsonSerializer.Serialize(jsonWriter, obj);
				format = stringWriter.ToString();
			}
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
			PopupWindow.ShowMessage(MainWindow, "JSON语法错误，格式化失败");
			return false;
		}
		return true;
	}

	public void CopyURL()
	{
		try
		{
			Clipboard.SetDataObject(ScmsIntefaceHttp.URL);
		}
		catch
		{
			PopupWindow.ShowMessage(MainWindow, "复制失败");
		}
		PopupWindow.ShowMessage(MainWindow, "已复制到剪贴板", success: true);
	}

	protected void SavePreProcessing(IEnumerable<ScmsIntefaceHttpConfig> entities)
	{
		int num = 1;
		foreach (ScmsIntefaceHttpConfig entity in entities)
		{
			entity.SortOrder = num++;
			if (!entity.ValueDisable)
			{
				if (AllTags.Value.ContainsKey(entity.Value ?? string.Empty))
				{
					entity.ValueType = ValueTypes.Tag.GetHashCode();
				}
				else
				{
					entity.ValueType = ValueTypes.Fixed.GetHashCode();
				}
			}
			else
			{
				entity.ValueType = null;
				entity.Value = null;
			}
		}
	}

	protected bool ValidateDuplicateTag(out ScmsIntefaceHttpConfig scmsIntefaceHttpConfig, out string error, params IEnumerable<ScmsIntefaceHttpConfig>[] entitiesArray)
	{
		scmsIntefaceHttpConfig = null;
		error = null;
		foreach (IEnumerable<ScmsIntefaceHttpConfig> source in entitiesArray)
		{
			ScmsIntefaceHttpConfig scmsIntefaceHttpConfig2 = source.FirstOrDefault((ScmsIntefaceHttpConfig e) => e.SystemType == "@Tag");
			foreach (ScmsIntefaceHttpConfig item in source.Where((ScmsIntefaceHttpConfig e) => e.SystemType == "@Tag"))
			{
				if (item != scmsIntefaceHttpConfig2 && !item.IsParent(scmsIntefaceHttpConfig2) && !scmsIntefaceHttpConfig2.IsParent(item))
				{
					scmsIntefaceHttpConfig = item;
					error = "tag属性设置成功后，其他节点的属性不能设置";
					return false;
				}
			}
		}
		return true;
	}

	protected bool ValidateTypeFn(ScmsIntefaceHttpConfig entity)
	{
		if (NodePropertys.IsTag(entity.NodeProperty) || NodePropertys.IsStatic(entity.NodeProperty))
		{
			return true;
		}
		if (!AllTags.Value.TryGetValue(entity.Value ?? string.Empty, out var value))
		{
			int result;
			if (entity.NodeType == "boolean")
			{
				if (!new string[2] { "true", "false" }.Contains(entity.Value))
				{
					return false;
				}
			}
			else if (entity.NodeType == "integer" && !int.TryParse(entity.Value ?? string.Empty, out result))
			{
				return false;
			}
		}
		else if (entity.NodeType == "boolean")
		{
			if (!ProtocolDataType.IsBoolDataType(value))
			{
				return false;
			}
		}
		else if (entity.NodeType == "integer" && !ProtocolDataType.IsIntDataType(value))
		{
			return false;
		}
		return true;
	}
}
