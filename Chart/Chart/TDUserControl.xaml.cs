using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using CefSharp;
using CefSharp.Wpf;
using Newtonsoft.Json;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace Chart;

public partial class TDUserControl : UserControl, IDisposable, IComponentConnector
{
	public class CallbackObjectForJs
	{
		public Action<string> action;

		public Action action1;

		public Action<string> action2;

		public Action<string> action3;

		public Action<string> action4;

		public Action<string, string> action5;

		public Action<string> action6;

		public Action<string> action7;

		public CallbackObjectForJs(Action<string> argAction, Action argAction1, Action<string> argAction2, Action<string> argAction3, Action<string> argAction4, Action<string, string> argAction5, Action<string> argAction6, Action<string> argAction7)
		{
			action = argAction;
			action1 = argAction1;
			action2 = argAction2;
			action3 = argAction3;
			action4 = argAction4;
			action5 = argAction5;
			action6 = argAction6;
			action7 = argAction7;
		}

		public void choseVariables(string aa)
		{
			if (action != null)
			{
				action(aa);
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

		public void setIdToBack(string aa)
		{
			if (action3 != null)
			{
				action3(aa);
			}
		}

		public void setObjIdToBack(string aa)
		{
			if (action4 != null)
			{
				action4(aa);
			}
		}

		public void setGroupIdToBack(string aa, string bb)
		{
			if (action5 != null)
			{
				action5(aa, bb);
			}
		}

		public void setPanelIdToBack(string aa)
		{
			if (action6 != null)
			{
				action6(aa);
			}
		}

		public void setFlagIdToBack(string aa)
		{
			if (action7 != null)
			{
				action7(aa);
			}
		}
	}

	public TDDesignerItem CurrentTDDesignerItem = new TDDesignerItem();

	public static readonly DependencyProperty ChangeTextIDProperty = DependencyProperty.Register("ChangeTextID", typeof(string), typeof(TDUserControl), new PropertyMetadata());

	public static readonly DependencyProperty ChangeLightIDProperty = DependencyProperty.Register("ChangeLightID", typeof(string), typeof(TDUserControl), new PropertyMetadata());

	public static readonly DependencyProperty ChangeColorProperty = DependencyProperty.Register("ChangeColor", typeof(string), typeof(TDUserControl), new PropertyMetadata());

	public static readonly DependencyProperty ChangeTextProperty = DependencyProperty.Register("ChangeText", typeof(string), typeof(TDUserControl), new PropertyMetadata());

	public static readonly DependencyProperty ColorIsChangeProperty = DependencyProperty.Register("ColorIsChange", typeof(string), typeof(TDUserControl), new PropertyMetadata(ColorIsChangePropertyChanged));

	public static readonly DependencyProperty TextIsChangeProperty = DependencyProperty.Register("TextIsChange", typeof(string), typeof(TDUserControl), new PropertyMetadata(TextIsChangePropertyChanged));

	private string oldidcolor;

	private string oldcolorcolor;

	private string oldidtext;

	private string oldtexttext;

	private int InWebChangeColor;

	private int InWebChangeText;

	private int count;

	private bool IsChartInitialized;

	private bool IsUCLoaded;

	private object obj = new object();

	private int finishFlag;

	private ObservableCollection<TDLight> AllStatusLightList { get; set; } = new ObservableCollection<TDLight>();

	private ObservableCollection<TDTextDataPanelVariable> AllDataPanelList { get; set; } = new ObservableCollection<TDTextDataPanelVariable>();

	[Browsable(true)]
	[Category("Appearance")]
	[Description("修改文本的对应id")]
	public string ChangeTextID
	{
		get
		{
			return (string)GetValue(ChangeTextIDProperty);
		}
		set
		{
			SetValue(ChangeTextIDProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("修改颜色的对应id")]
	public string ChangeLightID
	{
		get
		{
			return (string)GetValue(ChangeLightIDProperty);
		}
		set
		{
			SetValue(ChangeLightIDProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("要修改为的颜色")]
	public string ChangeColor
	{
		get
		{
			return (string)GetValue(ChangeColorProperty);
		}
		set
		{
			SetValue(ChangeColorProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("要修改为的文本")]
	public string ChangeText
	{
		get
		{
			return (string)GetValue(ChangeTextProperty);
		}
		set
		{
			SetValue(ChangeTextProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("标志是颜色的改变 ")]
	public string ColorIsChange
	{
		get
		{
			return (string)GetValue(ColorIsChangeProperty);
		}
		set
		{
			SetValue(ColorIsChangeProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("标志是文本的改变")]
	public string TextIsChange
	{
		get
		{
			return (string)GetValue(TextIsChangeProperty);
		}
		set
		{
			SetValue(TextIsChangeProperty, value);
		}
	}

	public static void ColorIsChangePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is TDUserControl { IsUCLoaded: not false, IsChartInitialized: not false, finishFlag: 1, InWebChangeColor: 0 } uc && (uc.oldcolorcolor != uc.ChangeColor || uc.oldidcolor != uc.ChangeLightID))
		{
			uc.oldcolorcolor = uc.ChangeColor;
			uc.oldidcolor = uc.ChangeLightID;
			uc.InWebChangeColor = 1;
			string tdid = uc.GetItemTDID(uc.oldidcolor);
			if (tdid != null)
			{
				uc.setColor(tdid, uc.oldcolorcolor);
				return;
			}
			SYCLog.Error("ColorIsChangePropertyChanged()修改颜色出现异常，找不到ID为" + uc.oldidcolor + "的状态灯");
			uc.InWebChangeColor = 0;
		}
	}

	public static void TextIsChangePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj == null || !(dobj is TDUserControl { IsUCLoaded: not false, IsChartInitialized: not false, finishFlag: 1 } uc))
		{
			return;
		}
		if (uc.InWebChangeText == 1)
		{
			uc.count++;
		}
		else
		{
			uc.count = 0;
		}
		if (uc.count > 100)
		{
			uc.InWebChangeText = 0;
			SYCLog.Info("TextIsChangePropertyChanged（）方法出现未知异常，导致InWebChangeText变量一直为1，已自动重置");
		}
		if (uc.InWebChangeText == 0 && (uc.oldtexttext != uc.ChangeText || uc.oldidtext != uc.ChangeTextID))
		{
			uc.InWebChangeText = 1;
			uc.oldtexttext = uc.ChangeText;
			uc.oldidtext = uc.ChangeTextID;
			string tdid = uc.GetPannelTxetTDID(uc.oldidtext);
			if (tdid != null)
			{
				uc.setText(tdid, uc.oldtexttext);
				return;
			}
			SYCLog.Error("TextIsChangePropertyChanged()修改文字出现异常，找不到ID为" + uc.oldidtext + "的文本");
			uc.InWebChangeText = 0;
		}
	}

	public void setColor(string tiid, string color)
	{
		color = ColorConvertToHexadecimal(color);
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "modifycolor", new object[2] { tiid, color });
		InWebChangeColor = 0;
	}

	public void setText(string tiid, string text)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "modiflytext", new object[2] { tiid, text });
	}

	public string GetItemTDID(string ID)
	{
		string result = null;
		TDLight item = AllStatusLightList.SingleOrDefault((TDLight l) => l.ID.ToString() == ID);
		if (item != null)
		{
			result = item.LTDID;
		}
		return result;
	}

	public string GetPannelTxetTDID(string ID)
	{
		string result = null;
		TDTextDataPanelVariable item = AllDataPanelList.SingleOrDefault((TDTextDataPanelVariable l) => l.ID == ID);
		if (item != null)
		{
			result = item.VTDID;
		}
		return result;
	}

	public string ColorConvertToHexadecimal(string color)
	{
		string color16 = color.Substring(color.Length - 6, 6);
		return "0x" + color16;
	}

	public TDUserControl(TDDesignerItem tddesigneritem)
	{
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		InitializeComponent();
		CurrentTDDesignerItem = tddesigneritem;
		AllStatusLightList.Clear();
		AllDataPanelList.Clear();
		if (CurrentTDDesignerItem != null)
		{
			TraversingStatusLight();
			TraversingPannelText();
		}
		try
		{
			if (!ChromBrowser.IsBrowserInitialized)
			{
				Action<string> action = (string a) =>
				{
					SetChartInitialized(a);
				};
				Action action2 = () =>
				{
					GetInitVariablesInfo();
				};
				Action<string> action3 = (string a) =>
				{
					ShowMessageBox(a);
				};
				Action<string> action4 = (string a) =>
				{
					GetIdFromWeb(a);
				};
				Action<string> action5 = (string a) =>
				{
					GetObjIdFromWeb(a);
				};
				Action<string, string> action6 = (string a, string b) =>
				{
					GetGroupIdFromWeb(a, b);
				};
				Action<string> action7 = (string a) =>
				{
					GetPanelIdFromWeb(a);
				};
				Action<string> action8 = (string a) =>
				{
					GetFlagIdFromWeb(a);
				};
				CefSharpSettings.LegacyJavascriptBindingEnabled = true;
				ChromBrowser.JavascriptObjectRepository.Register("jsObj", (object)new CallbackObjectForJs(action, action2, action3, action4, action5, action6, action7, action8), true, (BindingOptions)null);
				_ = AppDomain.CurrentDomain.BaseDirectory;
				ChromBrowser.Address = "http://localhost:8037/";
			}
		}
		catch (Exception)
		{
			Action<string> action9 = (string a) =>
			{
				SetChartInitialized(a);
			};
			Action action10 = () =>
			{
				GetInitVariablesInfo();
			};
			Action<string> action11 = (string a) =>
			{
				ShowMessageBox(a);
			};
			Action<string> action12 = (string a) =>
			{
				GetIdFromWeb(a);
			};
			Action<string> action13 = (string a) =>
			{
				GetObjIdFromWeb(a);
			};
			Action<string, string> action14 = (string a, string b) =>
			{
				GetGroupIdFromWeb(a, b);
			};
			Action<string> action15 = (string a) =>
			{
				GetPanelIdFromWeb(a);
			};
			Action<string> action16 = (string a) =>
			{
				GetFlagIdFromWeb(a);
			};
			ChromiumWebBrowser WebBrowser11 = new ChromiumWebBrowser();
			border.Child = (UIElement)(object)WebBrowser11;
			WebBrowser11.JavascriptObjectRepository.Register("jsObj", (object)new CallbackObjectForJs(action9, action10, action11, action12, action13, action14, action15, action16), true, (BindingOptions)null);
			_ = AppDomain.CurrentDomain.BaseDirectory;
			WebBrowser11.Address = "http://localhost:8037/";
			ChromBrowser = WebBrowser11;
		}
	}

	public void Dispose()
	{
		if (ChromBrowser != null)
		{
			ChromBrowser.Dispose();
			ChromBrowser = null;
		}
	}

	public void GetFlagIdFromWeb(string a)
	{
		IsChartInitialized = true;
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addFontHeiTiBlod()");
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		IsUCLoaded = true;
		RefreshChart();
	}

	public void RefreshChart()
	{
		lock (obj)
		{
			if (IsChartInitialized && IsUCLoaded)
			{
				((DispatcherObject)(object)ChromBrowser).Dispatcher.Invoke(OnRefreshChart);
			}
		}
	}

	public void OnRefreshChart()
	{
		string Result = "";
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "loadScene", new object[1] { Result });
	}

	public void SetChartInitialized(string a)
	{
		Action updateAction = () =>
		{
			SetChartInitialized1(a);
		};
		border.Dispatcher.BeginInvoke(updateAction);
	}

	public void SetChartInitialized1(string string_Flag)
	{
	}

	public void GetInitVariablesInfo()
	{
		Action updateAction = () =>
		{
			GetInitVariablesInfo1();
		};
		border.Dispatcher.BeginInvoke(updateAction);
	}

	public void GetInitVariablesInfo1()
	{
		if (CurrentTDDesignerItem != null)
		{
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "loadSceneElement", new object[1] { CurrentTDDesignerItem.xTDTreeJson });
		}
	}

	public void ShowMessageBox(string aa)
	{
		SYCMessageBox.Show(aa);
	}

	public void GetIdFromWeb(string string_TDID)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_TDID))
			{
				string[] list = string_TDID.Split(',');
				TDTextDataPanelVariable item = AllDataPanelList.SingleOrDefault((TDTextDataPanelVariable l) => l.VTDID == list[0]);
				if (item != null)
				{
					item.VTDID = list[1];
				}
				else
				{
					SYCLog.Error("GetIdFromWeb()返回修改文字的新旧id出现异常，找不到TDID为" + list[0] + "的文本");
				}
			}
			else
			{
				SYCLog.Error("GetIdFromWeb()返回修改文字的新旧id出现异常，返回值为空");
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("GetIdFromWeb()返回修改文字的新旧id出现异常", exception);
		}
		InWebChangeText = 0;
	}

	public void GetObjIdFromWeb(string string_TDID)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_TDID))
			{
				List<string> jsonobjre = JsonConvert.DeserializeObject<List<string>>(string_TDID);
				for (int i = 0; i < jsonobjre.Count(); i += 2)
				{
					int falg = 0;
					foreach (TDLight item in AllStatusLightList)
					{
						if (jsonobjre[i] == item.LTDID)
						{
							item.LTDID = jsonobjre[i + 1];
							falg = 1;
							break;
						}
					}
					if (falg != 0)
					{
						continue;
					}
					foreach (TDTextDataPanelVariable item2 in AllDataPanelList)
					{
						if (jsonobjre[i] == item2.VTDID)
						{
							item2.VTDID = jsonobjre[i + 1];
							break;
						}
					}
				}
				finishFlag = 1;
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "changgewidthheight", new object[2] { CurrentTDDesignerItem.PageWidth, CurrentTDDesignerItem.PageHeight });
			}
			else
			{
				SYCLog.Error("GetObjIdFromWeb()初始化返回所有元素的id出现异常，返回值为空");
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("GetObjIdFromWeb()初始化返回所有元素的id出现异常", exception);
		}
	}

	public void GetGroupIdFromWeb(string string_TDID, string string_Offset)
	{
	}

	public void GetPanelIdFromWeb(string string_TDID)
	{
	}

	public void TraversingStatusLight()
	{
		foreach (TDLight item in CurrentTDDesignerItem.xStatusLightList)
		{
			AllStatusLightList.Add(item);
		}
	}

	public void TraversingPannelText()
	{
		foreach (DataPanelItem xDataPanel in CurrentTDDesignerItem.xDataPanelList)
		{
			foreach (TDTextDataPanelVariable item in xDataPanel.VariablelList)
			{
				AllDataPanelList.Add(item);
			}
		}
	}
}
