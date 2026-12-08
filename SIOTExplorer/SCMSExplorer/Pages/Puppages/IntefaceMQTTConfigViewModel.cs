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

public class IntefaceMQTTConfigViewModel : IntefaceConfigViewModelBase
{
	private TabControl TabControlMQTT;

	private DataGrid ConfigDataGrid;

	private TextEditor MQTTTextEditor;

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
				BusinessSession.ScmsIntefaceGroupLogic.FirstOrDefault((ScmsIntefaceGroup e) => e.Id == _scmsIntefaceHttp.GroupId, simple: false);
				_intefaceConfigHelper = new IntefaceConfigHelper(_scmsIntefaceHttp, isLocal: false);
				if (ScmsIntefaceHttp.Configs == null)
				{
					ScmsIntefaceHttp.LoadConfig(SiotId);
				}
				if (ScmsIntefaceHttp.RequestType == "Subscribe")
				{
					Actions = new List<string> { "read", "write" };
				}
				else
				{
					Actions = new List<string> { "read" };
				}
				CurrentAction = Actions.FirstOrDefault();
			}
			OnPropertyChanged("ScmsIntefaceHttp");
		}
	}

	public List<string> Actions
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Actions");
			}
		}
	}

	public string CurrentAction
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentAction");
			}
		}
	}

	public ObservableCollection<ScmsIntefaceHttpConfig> Configs
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Configs");
			}
		}
	}

	public ScmsIntefaceHttpConfig SelectedConfig
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedConfig");
			}
		}
	}

	public IntefaceMQTTConfigViewModel(IWindowManager windowManager, Guid nodeId, Guid systemVariableGroupId)
		: base(windowManager, nodeId, systemVariableGroupId)
	{
		ToolTipsParam = "Subscribe类型，相当于请求参数配置，订阅主题的请求内容；" + Environment.NewLine + "Publish类型，相当于响应结果配置，发布主题的响应内容 ";
	}

	public void ConfigDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		if (ConfigDataGrid == null)
		{
			ConfigDataGrid = sender as DataGrid;
			ObservableCollection<ScmsIntefaceHttpConfig> observableCollection = new ObservableCollection<ScmsIntefaceHttpConfig>(ScmsIntefaceHttp.Configs.OrderBy((ScmsIntefaceHttpConfig f) => f.SortOrder));
			BuildTree(observableCollection);
			Configs = observableCollection;
			CurrentAction = (observableCollection.Any((ScmsIntefaceHttpConfig f) => f.Action == "write") ? "write" : "read");
		}
	}

	public void ConfigTextEditor_Loaded(object sender, RoutedEventArgs e)
	{
		SetObject(ref MQTTTextEditor, sender);
	}

	public void ResponseTabControl_Loaded(object sender, RoutedEventArgs e)
	{
		TabControlMQTT = sender as TabControl;
		TabControlMQTT.SelectionChanged += BodyTabControl_SelectionChanged;
	}

	protected override TextEditor GetTextEditor(string type)
	{
		return MQTTTextEditor;
	}

	protected override DataGrid GetDataGrid(string type)
	{
		return ConfigDataGrid;
	}

	protected override ScmsIntefaceHttpConfig GetSelected(string type)
	{
		return SelectedConfig;
	}

	protected override void SetSelected(ScmsIntefaceHttpConfig entity)
	{
		SelectedConfig = entity;
		ScrollIntoView(entity);
	}

	protected override ObservableCollection<ScmsIntefaceHttpConfig> GetDataSource(string type)
	{
		return Configs;
	}

	public void Save()
	{
		try
		{
			List<ScmsIntefaceHttpConfig> list = Configs.ToList();
			if (!ValidateDuplicateTag(out var scmsIntefaceHttpConfig, out var error, list))
			{
				SetSelected(scmsIntefaceHttpConfig);
				TabControlMQTT.SelectedIndex = 0;
				SYCMessageBox.Show(error, "数据结构");
				return;
			}
			foreach (ScmsIntefaceHttpConfig item in list)
			{
				if (!item.Validate(ValidateTypeFn, list, out error))
				{
					SetSelected(item);
					TabControlMQTT.SelectedIndex = 0;
					SYCMessageBox.Show(error, "数据结构");
					return;
				}
				item.Action = CurrentAction;
			}
			SavePreProcessing(list);
			if (Validate("mqtt", out var format) && Validate("responsebody", out format))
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
}
