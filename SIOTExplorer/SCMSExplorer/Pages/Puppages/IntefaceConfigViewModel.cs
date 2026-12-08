using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.AvalonEdit;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class IntefaceConfigViewModel : IntefaceConfigViewModelBase
{
	private TabControl TabControlTop;

	private TabControl TabControlRequestBody;

	private TabControl TabControlResponseBody;

	private DataGrid HeaderDataGrid;

	private DataGrid ParamDataGrid;

	private DataGrid ResponseBodyDataGrid;

	private DataGrid RequestBodyDataGrid;

	private TextEditor ResponseBodyTextEditor;

	private TextEditor RequestBodyTextEditor;

	public bool IsLocal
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

	public bool IsHttpGet => ScmsIntefaceHttp.RequestType == "GET";

	public string NumOfParam
	{
		get
		{
			ObservableCollection<ScmsIntefaceHttpConfig> observableCollection = Params;
			if (observableCollection == null || observableCollection.Count <= 0)
			{
				return null;
			}
			return $"({Params?.Count})";
		}
	}

	public string NumOfHeader
	{
		get
		{
			ObservableCollection<ScmsIntefaceHttpConfig> headers = Headers;
			if (headers == null || headers.Count <= 0)
			{
				return null;
			}
			return $"({Headers?.Count})";
		}
	}

	public string NumOfRequestBody
	{
		get
		{
			ObservableCollection<ScmsIntefaceHttpConfig> requestBody = RequestBody;
			if (requestBody == null || requestBody.Count <= 0)
			{
				return null;
			}
			return $"({RequestBody?.Count((ScmsIntefaceHttpConfig e) => !e.ParentId.HasValue)})";
		}
	}

	public override ScmsIntefaceHttp ScmsIntefaceHttp
	{
		get
		{
			return _scmsIntefaceHttp;
		}
		set
		{
			if (object.Equals(ScmsIntefaceHttp, value))
			{
				return;
			}
			_scmsIntefaceHttp = value;
			if (_scmsIntefaceHttp != null)
			{
				ScmsIntefaceGroup scmsIntefaceGroup = BusinessSession.ScmsIntefaceGroupLogic.FirstOrDefault((ScmsIntefaceGroup e) => e.Id == _scmsIntefaceHttp.GroupId, simple: false);
				IsLocal = scmsIntefaceGroup.HttpConfigurationObj.IsLocal;
				_intefaceConfigHelper = new IntefaceConfigHelper(_scmsIntefaceHttp, IsLocal);
				if (ScmsIntefaceHttp.Configs == null)
				{
					ScmsIntefaceHttp.LoadConfig(SiotId);
				}
				Headers = new ObservableCollection<ScmsIntefaceHttpConfig>(from e in ScmsIntefaceHttp.Configs
					where e.Type == "header"
					orderby e.SortOrder
					select e);
				if ((!IsLocal || !IsHttpGet) && !Headers.Any((ScmsIntefaceHttpConfig e) => e.Key == "Content-Type"))
				{
					Headers.Add(new ScmsIntefaceHttpConfig
					{
						Id = Guid.NewGuid(),
						IntefaceId = _scmsIntefaceHttp.Id,
						Key = "Content-Type",
						Value = "application/json",
						IsRequired = true,
						Type = "header",
						Description = "固定的请求头部信息"
					});
				}
				Params = new ObservableCollection<ScmsIntefaceHttpConfig>(from e in ScmsIntefaceHttp.Configs
					where e.Type == "param"
					orderby e.SortOrder
					select e);
				if (IsLocal)
				{
					RequestActions = new List<string> { "read", "write" };
					ResponseActions = new List<string> { "read" };
				}
				else
				{
					RequestActions = new List<string> { "read" };
					ResponseActions = new List<string> { "write" };
				}
				CurrentResponseAction = ResponseActions.FirstOrDefault();
			}
			OnPropertyChanged("ScmsIntefaceHttp");
		}
	}

	public List<string> RequestActions
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("RequestActions");
			}
		}
	}

	public string CurrentRequestAction
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentRequestAction");
			}
		}
	}

	public List<string> ResponseActions
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ResponseActions");
			}
		}
	}

	public string CurrentResponseAction
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentResponseAction");
			}
		}
	}

	public ObservableCollection<ScmsIntefaceHttpConfig> Headers
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("NumOfHeader");
				OnPropertyChanged("Headers");
			}
		}
	}

	public ScmsIntefaceHttpConfig SelectedHeader
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedHeader");
			}
		}
	}

	public ObservableCollection<ScmsIntefaceHttpConfig> Params
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("NumOfParam");
				OnPropertyChanged("Params");
			}
		}
	}

	public ScmsIntefaceHttpConfig SelectedParam
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedParam");
			}
		}
	}

	public ObservableCollection<ScmsIntefaceHttpConfig> ResponseBody
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ResponseBody");
			}
		}
	}

	public ScmsIntefaceHttpConfig SelectedResponseBody
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedResponseBody");
			}
		}
	}

	public ObservableCollection<ScmsIntefaceHttpConfig> RequestBody
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("NumOfRequestBody");
				OnPropertyChanged("RequestBody");
			}
		}
	}

	public ScmsIntefaceHttpConfig SelectedRequestBody
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedRequestBody");
			}
		}
	}

	public IntefaceConfigViewModel(IWindowManager windowManager, Guid nodeId, Guid systemVariableGroupId)
		: base(windowManager, nodeId, systemVariableGroupId)
	{
		ToolTipsParam = "Params：GET专有配置，定义Query参数，即URL中 ?后的参数； " + Environment.NewLine + "Body：POST专有配置，定义json数据结构，默认Content-Type为 application/json； " + Environment.NewLine + "Header：通用配置，定义请求发送的头部，除Content-Type外，其他参数可自定义；";
	}

	public void HeaderDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		SetObject(ref HeaderDataGrid, sender);
		if (HeaderDataGrid.FindName("headerCB") is ComboBox comboBox)
		{
			comboBox.ItemsSource = ReadActions;
		}
	}

	public void ParamDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		SetObject(ref ParamDataGrid, sender);
	}

	public void RequestBodyDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		if (RequestBodyDataGrid == null)
		{
			RequestBodyDataGrid = sender as DataGrid;
			ObservableCollection<ScmsIntefaceHttpConfig> observableCollection = new ObservableCollection<ScmsIntefaceHttpConfig>(from f in ScmsIntefaceHttp.Configs
				where f.Type == "requestbody"
				orderby f.SortOrder
				select f);
			BuildTree(observableCollection);
			RequestBody = observableCollection;
			CurrentRequestAction = (RequestBody.Any((ScmsIntefaceHttpConfig f) => f.Action == "write") ? "write" : "read");
		}
	}

	public void RequestBodyTextEditor_Loaded(object sender, RoutedEventArgs e)
	{
		SetObject(ref RequestBodyTextEditor, sender);
	}

	public void ResponseBodyDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		if (ResponseBodyDataGrid == null)
		{
			ResponseBodyDataGrid = sender as DataGrid;
			ObservableCollection<ScmsIntefaceHttpConfig> observableCollection = new ObservableCollection<ScmsIntefaceHttpConfig>(from f in ScmsIntefaceHttp.Configs
				where f.Type == "responsebody"
				orderby f.SortOrder
				select f);
			BuildTree(observableCollection);
			ResponseBody = observableCollection;
		}
	}

	public void ResponseBodyTextEditor_Loaded(object sender, RoutedEventArgs e)
	{
		SetObject(ref ResponseBodyTextEditor, sender);
	}

	public void ResponseTabControl_Loaded(object sender, RoutedEventArgs e)
	{
		string text = ((FrameworkElement)sender).Tag?.ToString();
		if (!(text == "requestbody"))
		{
			if (text == "responsebody")
			{
				TabControlResponseBody = sender as TabControl;
			}
		}
		else
		{
			TabControlRequestBody = sender as TabControl;
		}
		(sender as TabControl).SelectionChanged += BodyTabControl_SelectionChanged;
	}

	protected override void RefreshUI()
	{
		NotifyOfPropertyChange("NumOfHeader");
		NotifyOfPropertyChange("NumOfParam");
		NotifyOfPropertyChange("NumOfRequestBody");
	}

	protected override DataGrid GetDataGrid(string type)
	{
		return type switch
		{
			"param" => ParamDataGrid, 
			"header" => HeaderDataGrid, 
			"requestbody" => RequestBodyDataGrid, 
			"responsebody" => ResponseBodyDataGrid, 
			_ => null, 
		};
	}

	protected override ScmsIntefaceHttpConfig GetSelected(string type)
	{
		ScmsIntefaceHttpConfig result = null;
		switch (type)
		{
		case "param":
			result = SelectedParam;
			break;
		case "header":
			result = SelectedHeader;
			break;
		case "requestbody":
			result = SelectedRequestBody;
			break;
		case "responsebody":
			result = SelectedResponseBody;
			break;
		}
		return result;
	}

	protected override void SetSelected(ScmsIntefaceHttpConfig entity)
	{
		switch (entity.Type)
		{
		case "param":
			SelectedParam = entity;
			break;
		case "header":
			SelectedHeader = entity;
			break;
		case "requestbody":
			SelectedRequestBody = entity;
			break;
		case "responsebody":
			SelectedResponseBody = entity;
			break;
		}
		ScrollIntoView(entity);
	}

	protected override ObservableCollection<ScmsIntefaceHttpConfig> GetDataSource(string type)
	{
		ObservableCollection<ScmsIntefaceHttpConfig> result = null;
		switch (type)
		{
		case "param":
			result = Params;
			break;
		case "header":
			result = Headers;
			break;
		case "requestbody":
			result = RequestBody;
			break;
		case "responsebody":
			result = ResponseBody;
			break;
		}
		return result;
	}

	public void TabControl_Loaded(object sender, RoutedEventArgs e)
	{
		TabControlTop = sender as TabControl;
		if (IsHttpGet)
		{
			TabControlTop.Items.RemoveAt(0);
		}
		else
		{
			TabControlTop.Items.RemoveAt(1);
		}
	}

	public void Save()
	{
		try
		{
			if (!ValidateDuplicateTag(out var scmsIntefaceHttpConfig, out var error, RequestBody, ResponseBody))
			{
				SetSelected(scmsIntefaceHttpConfig);
				string type = scmsIntefaceHttpConfig.Type;
				if (!(type == "requestbody"))
				{
					if (type == "responsebody")
					{
						TabControlResponseBody.SelectedIndex = 0;
						SYCMessageBox.Show(error, "响应结果");
					}
				}
				else
				{
					TabControlRequestBody.SelectedIndex = 0;
					SYCMessageBox.Show(error, "Body");
				}
				return;
			}
			List<ScmsIntefaceHttpConfig> list = Params.Concat(Headers).Concat(RequestBody).Concat(ResponseBody)
				.ToList();
			foreach (ScmsIntefaceHttpConfig item in list)
			{
				if (!item.Validate(ValidateTypeFn, list, out error))
				{
					SetSelected(item);
					switch (item.Type)
					{
					case "param":
						TabControlTop.SelectedIndex = 0;
						SYCMessageBox.Show(error, "Params");
						break;
					case "header":
						TabControlTop.SelectedIndex = 1;
						SYCMessageBox.Show(error, "Headers");
						break;
					case "requestbody":
						TabControlRequestBody.SelectedIndex = 0;
						SYCMessageBox.Show(error, "Body");
						break;
					case "responsebody":
						TabControlResponseBody.SelectedIndex = 0;
						SYCMessageBox.Show(error, "响应结果");
						break;
					}
					return;
				}
				if (new string[2] { "array", "object" }.Contains(item.NodeType) && item.NodeProperty == "default")
				{
					item.Action = "none";
				}
				else if (item.Type == "param" || item.Type == "header")
				{
					item.Action = "read";
				}
				else if (item.Type == "requestbody")
				{
					item.Action = CurrentRequestAction;
				}
				else if (item.Type == "responsebody")
				{
					item.Action = CurrentResponseAction;
				}
			}
			SavePreProcessing(list);
			if (Validate("requestbody", out var format) && Validate("responsebody", out format))
			{
				ScmsIntefaceHttp.Configs = list;
				RequestClose(true);
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error(ex);
			SYCMessageBox.Show(ex.Message);
		}
	}

	protected override TextEditor GetTextEditor(string type)
	{
		if (!(type == "requestbody"))
		{
			return ResponseBodyTextEditor;
		}
		return RequestBodyTextEditor;
	}
}
