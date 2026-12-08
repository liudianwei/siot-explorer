using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BaseDataBase;
using CefSharp;
using CefSharp.Wpf;
using Newtonsoft.Json;
using SCMSExplorer.Pages;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.DataSetHelper;
using SYC.PopUpControls.Tools;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class ParameterReportViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class CallbackObjectForJs
	{
		public Action<string, string> action;

		public Action action1;

		public Action<string> action2;

		public Action<string> action3;

		public Action<string> action4;

		public CallbackObjectForJs(Action<string, string> argAction, Action argAction1, Action<string> argAction2, Action<string> argAction3, Action<string> argAction4)
		{
			action = argAction;
			action1 = argAction1;
			action2 = argAction2;
			action3 = argAction3;
			action4 = argAction4;
		}

		public string getCursorPosColor()
		{
			Color colorAtCursorPos = ColorDropper.GetColorAtCursorPos();
			return $"{colorAtCursorPos.R},{colorAtCursorPos.G},{colorAtCursorPos.B}";
		}

		public void choseVariables(string aa, string bb)
		{
			if (action != null)
			{
				action(aa, bb);
			}
		}

		public void getInitVariablesInfo()
		{
			if (action1 != null)
			{
				action1();
			}
		}

		public void showMessageBox(string aa)
		{
			if (action2 != null)
			{
				action2(aa);
			}
		}

		public void saveParaObj(string aa)
		{
			if (action3 != null)
			{
				action3(aa);
			}
		}

		public void closepage(string aa)
		{
			if (action4 != null)
			{
				action4(aa);
			}
		}
	}

	private new Window MainWindow;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private Border ChromBrowserBorder;

	private ChromiumWebBrowser ChromBrowser;

	private int vartype;

	private string dd;

	public string wwidth;

	public string hheight;

	public string elemid;

	public string kzreid;

	public string cellreid;

	private List<DataSetItem> DataSets = new List<DataSetItem>();

	public Border wborder;

	public string ChartOption = "";

	private int SaveFlag;

	public string CurrentElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentElementName");
			}
		}
	}

	public string CurrentViewName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentViewName");
			}
		}
	}

	public ParameterReportViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string ViewName, string argElementName, double ww, double hh)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		CurrentViewName = ViewName;
		wwidth = ww.ToString();
		hheight = hh.ToString();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			ParameterReportItem parameterReportItem = currentDesignerViewModel.ParameterReportItemtList.SingleOrDefault((ParameterReportItem l) => l.ElementName == CurrentElementName);
			if (parameterReportItem != null)
			{
				dd = parameterReportItem.dd;
			}
		}
	}

	~ParameterReportViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage != null)
		{
			_ = argMessage.Mark == "xxx";
		}
	}

	public void WBorder_Loaded(object sender, RoutedEventArgs e)
	{
		wborder = sender as Border;
	}

	public override void CloseWindow()
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "close()");
	}

	public void CloseWindow1()
	{
		Close();
	}

	public void CloseWindow2()
	{
		if (SYCMessageBox.Show("数据未保存,是否关闭窗口？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			Close();
		}
	}

	public void ChromBrowserBorder_Loaded(object sender, RoutedEventArgs e)
	{
		ChromBrowserBorder = sender as Border;
	}

	public void Cefsharp_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		ChromBrowser = (ChromiumWebBrowser)((sender is ChromiumWebBrowser) ? sender : null);
		try
		{
			if (!ChromBrowser.IsBrowserInitialized)
			{
				Action<string, string> argAction = (string a, string b) =>
				{
					SetChartInitialized(a, b);
				};
				Action argAction2 = () =>
				{
					GetInitVariablesInfo();
				};
				Action<string> argAction3 = (string a) =>
				{
					ShowMessageBox(a);
				};
				Action<string> argAction4 = (string a) =>
				{
					SaveParaObj(a);
				};
				Action<string> argAction5 = (string a) =>
				{
					CloseChartWindow(a);
				};
				CefSharpSettings.LegacyJavascriptBindingEnabled = true;
				Convert.ToDateTime("ssss");
				ChromBrowser.JavascriptObjectRepository.Register("jsObj", (object)new CallbackObjectForJs(argAction, argAction2, argAction3, argAction4, argAction5), true, BindingOptions.DefaultBinder);
				string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
				ChromBrowser.Address = baseDirectory + "\\customreports\\workasside.html";
			}
		}
		catch (Exception)
		{
			Action<string, string> argAction6 = (string a, string b) =>
			{
				SetChartInitialized(a, b);
			};
			Action argAction7 = () =>
			{
				GetInitVariablesInfo();
			};
			Action<string> argAction8 = (string a) =>
			{
				ShowMessageBox(a);
			};
			Action<string> argAction9 = (string a) =>
			{
				SaveParaObj(a);
			};
			Action<string> argAction10 = (string a) =>
			{
				CloseChartWindow(a);
			};
			ChromiumWebBrowser val = new ChromiumWebBrowser();
			ChromBrowserBorder.Child = (UIElement)(object)val;
			val.JavascriptObjectRepository.Register("jsObj", (object)new CallbackObjectForJs(argAction6, argAction7, argAction8, argAction9, argAction10), true, (BindingOptions)null);
			string baseDirectory2 = AppDomain.CurrentDomain.BaseDirectory;
			val.Address = baseDirectory2 + "\\customreports\\workasside.html";
			ChromBrowser = val;
		}
	}

	public void SetChartInitialized(string a, string b)
	{
		switch (a)
		{
		case "1":
		{
			if (b == "1")
			{
				vartype = 1;
			}
			else
			{
				vartype = 2;
			}
			Action method5 = () =>
			{
				SetChartInitialized1();
			};
			ChromBrowserBorder.Dispatcher.BeginInvoke(method5);
			break;
		}
		case "2":
		{
			kzreid = b;
			Action method4 = () =>
			{
				SetChartInitialized2();
			};
			ChromBrowserBorder.Dispatcher.BeginInvoke(method4);
			break;
		}
		case "3":
		{
			if (b == "1")
			{
				vartype = 1;
			}
			else
			{
				vartype = 2;
			}
			Action method3 = () =>
			{
				SetChartInitialized3();
			};
			ChromBrowserBorder.Dispatcher.BeginInvoke(method3);
			break;
		}
		case "4":
		{
			cellreid = b;
			Action method2 = () =>
			{
				SetChartInitialized4();
			};
			ChromBrowserBorder.Dispatcher.BeginInvoke(method2);
			break;
		}
		default:
		{
			elemid = a;
			kzreid = b;
			Action method = () =>
			{
				SetChartInitialized5();
			};
			ChromBrowserBorder.Dispatcher.BeginInvoke(method);
			break;
		}
		}
	}

	public void SetChartInitialized1()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType());
		commonVariableChoseViewModel.EnableFilterPanel(vartype);
		bool? flag = WindowManager.ShowDialog(commonVariableChoseViewModel);
		string text = "";
		if (!(flag ?? true))
		{
			return;
		}
		foreach (VariableDataItem selectedItem in commonVariableChoseViewModel.SelectedItems)
		{
			text = text + selectedItem.VariableName + ",";
		}
		text = text.Substring(0, text.Length - 1);
		setVariable(text, null);
	}

	public void SetChartInitialized2()
	{
		AssociateComboBoxSouceItem associateComboBoxSouceItem = new AssociateComboBoxSouceItem();
		associateComboBoxSouceItem.Childern = new List<AssociateComboBoxSouceItem>();
		Guid gukzid = new Guid(kzreid);
		DataSetItem dataSetItem = DataSets.SingleOrDefault((DataSetItem l) => l.ID == gukzid);
		if (dataSetItem != null)
		{
			associateComboBoxSouceItem.Id = dataSetItem.ID;
			associateComboBoxSouceItem.Name = dataSetItem.Name;
			foreach (Column column in dataSetItem.Columns)
			{
				AssociateComboBoxSouceItem associateComboBoxSouceItem2 = new AssociateComboBoxSouceItem();
				associateComboBoxSouceItem2.Name = column.Name;
				associateComboBoxSouceItem.Childern.Add(associateComboBoxSouceItem2);
			}
		}
		AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = new AssociateComboboxSelectDataSetViewModel(WindowManager, ViewManager, associateComboBoxSouceItem, "选择数据集字段", AssociateDataType.All, argIsOneFlag: true);
		bool? flag = WindowManager.ShowDialog(associateComboboxSelectDataSetViewModel);
		string text = "";
		if (flag ?? true)
		{
			text = associateComboboxSelectDataSetViewModel.SelectedItem.Name;
			setVariable(text, kzreid);
		}
	}

	public void SetChartInitialized3()
	{
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(ProtocolDataType.GetNmericalDataType());
		commonVariableChoseViewModel.EnableFilterPanel(vartype);
		bool? flag = WindowManager.ShowDialog(commonVariableChoseViewModel);
		string text = "";
		if (!(flag ?? true))
		{
			return;
		}
		foreach (VariableDataItem selectedItem in commonVariableChoseViewModel.SelectedItems)
		{
			text = text + selectedItem.VariableName + ",";
		}
		text = text.Substring(0, text.Length - 1);
		setVariableitem(text, null);
	}

	public void SetChartInitialized4()
	{
		AssociateComboBoxSouceItem associateComboBoxSouceItem = new AssociateComboBoxSouceItem();
		associateComboBoxSouceItem.Childern = new List<AssociateComboBoxSouceItem>();
		Guid gukzid = new Guid(cellreid);
		DataSetItem dataSetItem = DataSets.SingleOrDefault((DataSetItem l) => l.ID == gukzid);
		if (dataSetItem != null)
		{
			associateComboBoxSouceItem.Id = dataSetItem.ID;
			associateComboBoxSouceItem.Name = dataSetItem.Name;
			foreach (Column column in dataSetItem.Columns)
			{
				AssociateComboBoxSouceItem associateComboBoxSouceItem2 = new AssociateComboBoxSouceItem();
				associateComboBoxSouceItem2.Name = column.Name;
				associateComboBoxSouceItem.Childern.Add(associateComboBoxSouceItem2);
			}
		}
		AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = new AssociateComboboxSelectDataSetViewModel(WindowManager, ViewManager, associateComboBoxSouceItem, "选择数据集字段", AssociateDataType.All, argIsOneFlag: true);
		bool? flag = WindowManager.ShowDialog(associateComboboxSelectDataSetViewModel);
		string text = "";
		if (flag ?? true)
		{
			text = associateComboboxSelectDataSetViewModel.SelectedItem.Name;
			setVariableitem(text, cellreid);
		}
	}

	public void SetChartInitialized5()
	{
		AssociateComboBoxSouceItem associateComboBoxSouceItem = new AssociateComboBoxSouceItem();
		associateComboBoxSouceItem.Childern = new List<AssociateComboBoxSouceItem>();
		Guid gukzid = new Guid(kzreid);
		DataSetItem dataSetItem = DataSets.SingleOrDefault((DataSetItem l) => l.ID == gukzid);
		if (dataSetItem != null)
		{
			associateComboBoxSouceItem.Id = dataSetItem.ID;
			associateComboBoxSouceItem.Name = dataSetItem.Name;
			foreach (Column column in dataSetItem.Columns)
			{
				AssociateComboBoxSouceItem associateComboBoxSouceItem2 = new AssociateComboBoxSouceItem();
				associateComboBoxSouceItem2.Name = column.Name;
				associateComboBoxSouceItem.Childern.Add(associateComboBoxSouceItem2);
			}
		}
		AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = new AssociateComboboxSelectDataSetViewModel(WindowManager, ViewManager, associateComboBoxSouceItem, "选择数据集字段", AssociateDataType.All, argIsOneFlag: true);
		bool? flag = WindowManager.ShowDialog(associateComboboxSelectDataSetViewModel);
		string text = "";
		if (flag ?? true)
		{
			text = associateComboboxSelectDataSetViewModel.SelectedItem.Name;
			setVariableitemSelf(text, kzreid, elemid);
		}
	}

	public void CloseChartWindow(string a)
	{
		if (a == "1")
		{
			Action method = () =>
			{
				CloseWindow2();
			};
			ChromBrowserBorder.Dispatcher.BeginInvoke(method);
		}
		else
		{
			Action method2 = () =>
			{
				CloseWindow1();
			};
			ChromBrowserBorder.Dispatcher.BeginInvoke(method2);
		}
	}

	public void GetInitVariablesInfo()
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "initreportbypara", new object[3] { hheight, wwidth, dd });
		List<ElementItem> elementList = DevelopmentViewModel.CurrentDesignerViewModel.ElementList;
		List<ElementItem> list = new List<ElementItem>();
		foreach (ElementItem item in elementList)
		{
			if (item.EleType == "QueryButton" || item.EleType == "PrintingButton" || item.EleType == "TextImport" || item.EleType == "ShadowComboxBox" || item.EleType == "AssociateDateTimePicker" || item.EleType == "OutputButton" || item.EleType == "AssociateNumerical" || item.EleType == "ComboBox")
			{
				list.Add(item);
			}
		}
		string text = JsonConvert.SerializeObject(list);
		string text2 = "";
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			text2 = JsonConvert.SerializeObject(baseDbContext.scmsShifts.Select((scmsShifts p) => p).ToList());
		}
		string text3 = "";
		ZipHelper zipHelper = new ZipHelper();
		List<DataSetItem> list2 = new List<DataSetItem>();
		string text4 = ShellViewModel.ProjectPath + "\\datasource\\data.ds";
		if (File.Exists(text4))
		{
			zipHelper.Load(text4);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using Stream stream = zipHelper.GetData("dataset");
			if (stream != null)
			{
				list2 = (List<DataSetItem>)binaryFormatter.Deserialize(stream);
				new List<TreeItem>();
				if (list2.Count > 0)
				{
					DataSets = new List<DataSetItem>();
					DataSets = list2.Where((DataSetItem d) => d.SourceID != Guid.Parse("11111111-1111-1111-1111-111111111111") && d.SourceID != Guid.Parse("22222222-2222-2222-2222-222222222222") && d.SourceID != DataSourceItem.sysId).ToList();
					text3 = JsonConvert.SerializeObject(DataSets);
				}
			}
		}
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "inichoseitem", new object[3] { text, text2, text3 });
	}

	public void ShowMessageBox(string aa)
	{
		SYCMessageBox.Show(aa);
	}

	public void SaveParaObj(string aa)
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			ParameterReportItem parameterReportItem = currentDesignerViewModel.ParameterReportItemtList.SingleOrDefault((ParameterReportItem l) => l.ElementName == CurrentElementName);
			if (parameterReportItem == null)
			{
				ParameterReportItem item = new ParameterReportItem
				{
					ParameterReportID = Guid.NewGuid().ToString(),
					ElementName = CurrentElementName,
					dd = aa
				};
				currentDesignerViewModel.ParameterReportItemtList.Add(item);
			}
			else
			{
				parameterReportItem.dd = aa;
			}
			SYCMessageBox.Show("保存成功！");
			SaveFlag = 1;
		}
	}

	public void setVariable(string sds, string dataid)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addvariable", new object[2] { sds, dataid });
	}

	public void setVariableitem(string sds, string dataid)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addvariableitem", new object[2] { sds, dataid });
	}

	public void setVariableitemSelf(string sds, string dataid, string eleid)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addvariablekongjian", new object[3] { sds, dataid, eleid });
	}

	public void Confirm()
	{
	}
}
