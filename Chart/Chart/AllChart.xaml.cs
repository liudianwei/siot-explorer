using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Ao.Core;
using CefSharp;
using CefSharp.Wpf;
using Chart.Bar;
using Chart.Bar.Data;
using Chart.Dashboard;
using Chart.Dashboard.Data;
using Chart.Line;
using Chart.Line.Data;
using Chart.LineBar;
using Chart.LineBar.Data;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pie;
using Chart.Pie.Data;
using Chart.Pip;
using HMIChart;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SYC.Common;
using SYC.LogToFile;
using SYC.MYSQl;
using StatisticsDataBase;

namespace Chart;

public partial class AllChart : UserControl, IDisposable, IComponentConnector
{
	private IChartController<BarChartElement, BarProcessingContext> barController;

	public const string ChangeMethodName = "changeallchart";

	private readonly CASLocker buttonQueryLocke = new CASLocker();

	private IDictionary<string, IList<IChangingHandler>> queryEfs = new Dictionary<string, IList<IChangingHandler>>();

	private IChartController<LineChartElement, LineProcessingContext> lineController;

	private long begin;

	private IChartController<LineBarChartElement, LineBarProcessingContext> lineBarController;

	private IChartController<PieChartElement, PieProcessingContext> pieController;

	public static readonly string AllChartHtmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "chart", "AllChart.html");

	public static readonly TimeSpan RealyDataFlushInterval = TimeSpan.FromSeconds(1.0);

	public readonly AllChartElement AllChartElement = new AllChartElement();

	private readonly LifeManager lifeManager = new LifeManager();

	private readonly AssociateTimeResetter timeResetter;

	private readonly IControlProvider controlProvider;

	private readonly IReadOnlyCollection<IControlControllable> controllableControls;

	private static readonly ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>[] EmptyDashboardHandlers = new ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>[0];

	private IReadOnlyDictionary<DataSourceTypes, ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>[]> dashboardHandlers;

	private Ticker dashboardTicker;

	public JsInvoker JsInvoker { get; } = new JsInvoker();

	public IReadOnlyDictionary<string, IChangingHandler[]> QueryHandlers { get; private set; }

	public string[] NoAuthChartNames { get; set; }

	public event Action ChartInited;

	private void InitBar()
	{
		lifeManager.Add(null, CloseBar);
	}

	private void BuildBarHandler()
	{
		barController = MakeChartController<BarChartElement, BarVariable, Guid, BarStartup, BarProcessingContext>(AllChartElement.Bars, (BarChartElement x) => new BarProcessingContext(x), "BarChart");
		barController.RealyDataFlushed = SendBarChange;
	}

	private void CloseBar()
	{
		barController.Dispose();
	}

	private void SendBarChange(IEnumerable<HandleResult<BarChartElement, BarProcessingContext>> eles)
	{
		if (barController?.Handlers != null)
		{
			JObject[] objs = eles.Select((HandleResult<BarChartElement, BarProcessingContext> x) => MakeChangeHelper.MakeChanges(x.ProcessingContext.DataView, x.Element, x.Element.AuxiliaryLines, x.Element.Variables)).ToArray();
			JObject data = new JObject();
			object[] content = objs;
			data["BarChart"] = new JArray(content);
			SendChanged(data);
		}
	}

	private void InitDefine()
	{
		try
		{
			if (!ChromBrowser.IsBrowserInitialized)
			{
				Action action = () =>
				{
				};
				CefSharpSettings.LegacyJavascriptBindingEnabled = true;
				ChromBrowser.JavascriptObjectRepository.Register("jsObj", (object)new CallbackObjectForJs(action), true, (BindingOptions)null);
			}
			ChromBrowser.FrameLoadStart += (object s, FrameLoadStartEventArgs e) =>
			{
			};
			ChromBrowser.FrameLoadEnd += (object _, FrameLoadEndEventArgs __) =>
			{
				InitChart();
			};
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
		}
		finally
		{
			ChromBrowser.Address = AllChartHtmlPath;
			KeyDown += AllChart_KeyDown;
		}
		lifeManager.Add(null, () =>
		{
			Dispose();
		});
	}

	private void AllChart_KeyDown(object sender, KeyEventArgs e)
	{
		if ((Keyboard.Modifiers & ModifierKeys.Control) != 0 && e.Key == Key.F12)
		{
			WebBrowserExtensions.ShowDevTools((IWebBrowser)(object)ChromBrowser, (IWindowInfo)null, 0, 0);
		}
	}

	public async void RunQuery(string buttonName)
	{
		await RunQueryAsync(buttonName);
	}

	public async Task<bool> RunQueryAsync(string buttonName)
	{
		if (string.IsNullOrEmpty(buttonName))
		{
			throw new ArgumentNullException("buttonName");
		}
		if (QueryHandlers == null)
		{
			return true;
		}
		ICASToken token = buttonQueryLocke.GetToken();
		if (token == null)
		{
			return false;
		}
		try
		{
			if (QueryHandlers.TryGetValue(buttonName, out var handlers))
			{
				await Task.WhenAll(handlers.Select((IChangingHandler x) => x.Handler()).ToArray());
			}
			return true;
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
		}
		finally
		{
			token.Release();
		}
		return true;
	}

	public void Dispose()
	{
		if (ChromBrowser != null)
		{
			ChromBrowser.Dispose();
			ChromBrowser = null;
		}
	}

	private JArray MakeInitChart<TVariable, TId>(IEnumerable<ChartElement<TVariable, TId>> eles) where TVariable : VariableInfoBase<TId>
	{
		JArray arr = new JArray();
		foreach (ChartElement<TVariable, TId> item in eles)
		{
			JToken obj = PackHelper.MakeJsonFrom(item, ignoreThrowupInnerChangedAttribute: true);
			if (item is IChartWithMultipleSources)
			{
				obj["IsTime"] = AnalogDataHelper.IsTime((IChartWithMultipleSources)item);
			}
			else
			{
				obj["IsTime"] = false;
			}
			if (item is IChartWithMultipleSources && AnalogDataHelper.IsOrigin((IChartWithMultipleSources)item))
			{
				obj["IsOrigin"] = true;
			}
			obj = PackHelper.PackChart(obj, item);
			arr.Add(obj);
		}
		return arr;
	}

	public async void InitChart()
	{
		if (ChromBrowser == null)
		{
			throw new InvalidOperationException("当前浏览器实例不存在, 无法进行初始化");
		}
		JObject root = new JObject();
		root["DashBoardChart"] = MakeInitChart(AllChartElement.Dashboards);
		root["LineChart"] = MakeInitChart(AllChartElement.Lines);
		root["LineBarChart"] = MakeInitChart(AllChartElement.LineBars);
		root["BarChart"] = MakeInitChart(AllChartElement.Bars);
		root["PieChart"] = MakeInitChart(AllChartElement.Pies);
		root["ZIndexs"] = JObject.FromObject(AllChartElement.ZIndexs);
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "testall", new object[1] { root.ToString() });
		await Task.Delay(0);
		if (NoAuthChartNames != null && NoAuthChartNames.Length != 0)
		{
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "auth", new object[1] { JsonConvert.SerializeObject(NoAuthChartNames) });
		}
		JsInvoker.Received += JsInvoker_Received;
		ChartInited?.Invoke();
		QueryAll();
	}

	private async void QueryAll()
	{
		try
		{
			await Task.WhenAll((from x in QueryHandlers.SelectMany((KeyValuePair<string, IChangingHandler[]> x) => x.Value)
				select x.Handler()).ToArray());
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
		}
	}

	private void AddKnowServices(IServiceCollection services)
	{
		services.AddSingleton((IDataOptions)new DataOptions
		{
			StatisticsDbName = StatisticsDbContext.databaseString,
			InfluxDbName = ConfigurationManagerHelper.Read("influx_tbname"),
			ProjectPath = ConfigurationManagerHelper.Read("ProjectPath")
		});
		services.AddSingleton((IControlPropertyNameProvider)new ControlPropertyNameProvider
		{
			ComboBoxValuePropertyName = "CBText",
			TextPropertyName = "TIText",
			TimePropertyName = "DTText",
			NumericalValue1PropertyName = "Value1",
			NumericalValue2PropertyName = "Value2",
			SelectedComparerTypePropertyName = "SelectedComparerType",
			TextMatchPropertyName = "MatchType"
		});
		services.AddSingleton(new MySqlHelper(StatisticsDbContext.databaseString));
	}

	private void Ready()
	{
		QueryHandlers = queryEfs.ToDictionary((KeyValuePair<string, IList<IChangingHandler>> x) => x.Key, (KeyValuePair<string, IList<IChangingHandler>> y) => y.Value.ToArray());
		queryEfs = null;
	}

	private async Task DefaultHandler<TElement, TVariable, Tid, TProcessingContext>(IChangingHandler<TElement, HandleResult<TElement, TProcessingContext>> item, string sendKey) where TElement : ChartElement<TVariable, Tid>, IMultipleDataStatus where TVariable : VariableInfoBase<Tid> where TProcessingContext : ProcessingContext
	{
		HandleResult<TElement, TProcessingContext> res = await item.Handler();
		VariableCollection<TVariable, Tid> variables = res.Element.GetVariableCollection();
		JObject changes = MakeChangeHelper.MakeChanges(res.ProcessingContext.DataView, res.Element, (res.Element as IAuxiliary)?.AuxiliaryLines, variables);
		JObject obj = new JObject();
		obj[sendKey] = new JArray(changes);
		SendChanged(obj);
	}

	private void AddToQueryTree<TElement, TVariable, Tid, TProcessingContext>(IEnumerable<IChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>> eles, string sendKey, Func<IChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>, string, Task> selfthandler = null) where TElement : ChartElement<TVariable, Tid>, IMultipleDataStatus where TVariable : VariableInfoBase<Tid> where TProcessingContext : ProcessingContext
	{
		foreach (IChangingHandler<TElement, HandleResult<TElement, TProcessingContext>> item in eles)
		{
			if (item.Value.DataSource == DataSourceTypes.Realy)
			{
				continue;
			}
			FilterControlPicker button = item.Value.ControlPickers.Where((FilterControlPicker p) => p.PickerType == FilterControlPickerTypes.Query && p.FilterControl != null).FirstOrDefault();
			if (button == null)
			{
				continue;
			}
			IList<IChangingHandler> handlers = null;
			if (!queryEfs.TryGetValue(button.FilterControl.ElementName, out handlers))
			{
				handlers = new List<IChangingHandler>();
				queryEfs.Add(button.FilterControl.ElementName, handlers);
			}
			if (selfthandler == null)
			{
				handlers.Add(new ActionChangingHandler
				{
					Handler = () => DefaultHandler<TElement, TVariable, Tid, TProcessingContext>(item, sendKey)
				});
			}
			else
			{
				handlers.Add(new ActionChangingHandler
				{
					Handler = () => selfthandler(item, sendKey)
				});
			}
		}
	}

	private void JsInvoker_Received(JsInvokePackage obj)
	{
		WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, obj.Method, obj.Args);
	}

	private IChartController<TElement, TProcessingContext> MakeChartController<TElement, TVariable, TId, TStartup, TProcessingContext>(IEnumerable<TElement> eles, Func<TElement, TProcessingContext> contextMaker, string sendKey, Func<IChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>, string, Task> selfthandler = null) where TElement : ChartElement<TVariable, TId>, IMultipleDataStatus where TVariable : VariableInfoBase<TId> where TStartup : ChartStartup<TProcessingContext, TElement>, new() where TProcessingContext : ProcessingContext
	{
		IReadOnlyDictionary<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[]> res = ElementHandlerBuilder<TElement, TStartup, TProcessingContext>.From(eles).ConfigurateStartup((TElement ele, TStartup startup) =>
		{
			startup.Target = ele;
			startup.SourceType = ele.DataSource;
			startup.Debug = false;
		}).ConfigurateServices((TElement ele, IServiceCollection services) =>
		{
			services.AddSingleton(ele);
			AddKnowServices(services);
		})
			.ConfigurateContextMaker((TElement ele) =>
			{
				TProcessingContext val = contextMaker(ele);
				val.ControlProvider = controlProvider;
				return val;
			})
			.Build();
		AddToQueryTree<TElement, TVariable, TId, TProcessingContext>(res.Values.SelectMany((ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[] v) => v), sendKey, selfthandler);
		ChartController<TElement, TProcessingContext> chartController = new ChartController<TElement, TProcessingContext>(res, RealyDataFlushInterval);
		if (res[DataSourceTypes.Realy].Length != 0)
		{
			chartController.Start();
		}
		return chartController;
	}

	private void SendChanged(JToken data)
	{
		data["IncFlush"] = false;
		SendChanged(data.ToString());
	}

	private void SendChanged(string data)
	{
		JsInvoker jsInvoker = JsInvoker;
		JsInvokePackage jsInvokePackage = new JsInvokePackage
		{
			Method = "changeallchart"
		};
		object[] args = new string[1] { data };
		jsInvokePackage.Args = args;
		jsInvoker.Send(jsInvokePackage);
	}

	private void InitLine()
	{
		lifeManager.Add(null, CloseLine);
	}

	private void BuildLineHandler()
	{
		lineController = MakeChartController<LineChartElement, LineVariable, Guid, LineStartup, LineProcessingContext>(AllChartElement.Lines, (LineChartElement x) => new LineProcessingContext(x), "LineChart");
		lineController.RealyDataFlushed = SendLineChange;
		lineController.FlushBegin += LineController_FlushBegin;
		lineController.FlushEnd += LineController_FlushEnd;
	}

	private void LineController_FlushEnd()
	{
		long end = Stopwatch.GetTimestamp();
		SYCLog.Info($"执行折线查询耗时：{new TimeSpan(end - begin)}");
		SYCLog.Info($"GC0:{GC.CollectionCount(0)},GC1:{GC.CollectionCount(1)},GC2:{GC.CollectionCount(2)}");
	}

	private void LineController_FlushBegin()
	{
		begin = Stopwatch.GetTimestamp();
	}

	private void CloseLine()
	{
		lineController.Dispose();
	}

	private void SendLineChange(IEnumerable<HandleResult<LineChartElement, LineProcessingContext>> ele)
	{
		if (lineController?.Handlers != null)
		{
			JObject[] objs = ele.Select((HandleResult<LineChartElement, LineProcessingContext> y) => MakeChangeHelper.MakeChanges(y.ProcessingContext.DataView, y.Element, y.Element.AuxiliaryLines, y.Element.Variables)).ToArray();
			JObject data = new JObject();
			object[] content = objs;
			data["LineChart"] = new JArray(content);
			SendChanged(data);
		}
	}

	private void InitLineBar()
	{
		lifeManager.Add(null, CloseLineBar);
	}

	private void BuildLineBarHandler()
	{
		lineBarController = MakeChartController<LineBarChartElement, LineBarVariable, Guid, LineBarStartup, LineBarProcessingContext>(AllChartElement.LineBars, (LineBarChartElement x) => new LineBarProcessingContext(x), "LineBarChart");
		lineBarController.RealyDataFlushed = SendLineBarChange;
	}

	private void CloseLineBar()
	{
		lineBarController?.Dispose();
	}

	private void SendLineBarChange(IEnumerable<HandleResult<LineBarChartElement, LineBarProcessingContext>> eles)
	{
		if (lineBarController?.Handlers != null)
		{
			JObject[] objs = eles.Select((HandleResult<LineBarChartElement, LineBarProcessingContext> y) => MakeChangeHelper.MakeChanges(y.ProcessingContext.DataView, y.Element, y.Element.AuxiliaryLines, y.Element.Variables)).ToArray();
			JObject data = new JObject();
			object[] content = objs;
			data["LineBarChart"] = new JArray(content);
			SendChanged(data);
		}
	}

	private void InitPie()
	{
		lifeManager.Add(null, ClosePie);
	}

	private void BuildPieHandler()
	{
		pieController = MakeChartController<PieChartElement, PieVariable, Guid, PieStartup, PieProcessingContext>(AllChartElement.Pies, (PieChartElement x) => new PieProcessingContext(x), "PieChart");
		pieController.RealyDataFlushed = SendLineChange;
	}

	private void ClosePie()
	{
		pieController.Dispose();
	}

	private void SendLineChange(IEnumerable<HandleResult<PieChartElement, PieProcessingContext>> ele)
	{
		if (pieController?.Handlers != null)
		{
			JObject[] objs = ele.Select((HandleResult<PieChartElement, PieProcessingContext> y) => MakeChangeHelper.MakeChanges(y.ProcessingContext.DataView, y.Element, null, y.Element.Variables)).ToArray();
			JObject data = new JObject();
			object[] content = objs;
			data["PieChart"] = new JArray(content);
			SendChanged(data);
		}
	}

	public AllChart(AllChartElement chartElements, IControlProvider controlProvider, AssociateTimeResetter timeResetter)
	{
		if (controlProvider == null)
		{
			throw new ArgumentNullException("controlProvider");
		}
		if (chartElements == null)
		{
			throw new ArgumentNullException("chartElements");
		}
		if (timeResetter == null)
		{
			throw new ArgumentNullException("chartElements");
		}
		this.timeResetter = timeResetter;
		this.controlProvider = controlProvider;
		AllChartElement = chartElements;
		controllableControls = chartElements.Dashboards.OfType<IControlControllable>().Concat(chartElements.Lines.OfType<IControlControllable>()).Concat(chartElements.Bars.OfType<IControlControllable>())
			.Concat(chartElements.LineBars.OfType<IControlControllable>())
			.Concat(chartElements.Pies.OfType<IControlControllable>())
			.ToArray();
		InitializeComponent();
		InitDefine();
		InitDashboard();
		InitLine();
		InitBar();
		InitLineBar();
		InitPie();
		BuildDashboardHandler();
		BuildLineBarHandler();
		BuildLineHandler();
		BuildPieHandler();
		BuildBarHandler();
		Ready();
		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
	}

	public void ResetRefDatetimeValue(string queryButton, bool all = false)
	{
		IEnumerable<FilterControlPickerCollection> buttons = controllableControls.Select((IControlControllable c) => c.ControlPickers);
		if (!all)
		{
			buttons = buttons.Where((FilterControlPickerCollection b) =>
			{
				FilterControlPicker filterControlPicker = b.FirstOrDefault((FilterControlPicker x) => x.PickerType == FilterControlPickerTypes.Query);
				return filterControlPicker != null && filterControlPicker.FilterControl != null && filterControlPicker.FilterControl.ElementName == queryButton;
			});
		}
		string[] dateControls = (from x in buttons.SelectMany((FilterControlPickerCollection v) => v)
			where x.ControlType == ControlTypes.AssociateDateTimePicker && x.FilterControl != null
			select x.FilterControl.ElementName).ToArray();
		timeResetter(dateControls);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		lifeManager.Init();
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		lifeManager.Dispose();
	}

	private void InitDashboard()
	{
		lifeManager.Add(null, CloseDashboard);
	}

	private void BuildDashboardHandler()
	{
		Dictionary<DataSourceTypes, ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>[]> handlers = (from g in AllChartElement.Dashboards.Select((DashboardChartElement c) =>
			{
				Func<DashboardProcessingContext, Task> runner = ChartRunner.Build((IStartup<DashboardProcessingContext>)new DashboardStartup
				{
					SourceType = c.DataSource,
					Debug = false,
					Target = c
				}, (Action<IServiceCollection>)((IServiceCollection services) =>
				{
					AddKnowServices(services);
				}));
				Func<Task<HandleResult<DashboardChartElement, DashboardProcessingContext>>> handler = async () =>
				{
					DashboardProcessingContext ctx = new DashboardProcessingContext(c)
					{
						ControlProvider = controlProvider
					};
					await runner(ctx);
					return new HandleResult<DashboardChartElement, DashboardProcessingContext>(c, ctx);
				};
				return new ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>(c, handler);
			})
			group g by g.Value.DataSource).ToDictionary((IGrouping<DataSourceTypes, ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>> g) => g.Key, (IGrouping<DataSourceTypes, ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>> g) => g.ToArray());
		if (handlers.ContainsKey(DataSourceTypes.External))
		{
			ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>[] array = handlers[DataSourceTypes.External];
			foreach (ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>> item in array)
			{
				FilterControlPicker button = item.Value.ControlPickers.Where((FilterControlPicker p) => p.PickerType == FilterControlPickerTypes.Query && p.FilterControl != null).FirstOrDefault();
				if (button?.FilterControl != null)
				{
					if (!queryEfs.ContainsKey(button.FilterControl.ElementName))
					{
						queryEfs.Add(button.FilterControl.ElementName, new List<IChangingHandler>());
					}
					queryEfs[button.FilterControl.ElementName].Add(new ActionChangingHandler
					{
						Handler = async () =>
						{
							item.Value.Variable.Value = null;
							await item.Handler();
							JObject obj = new JObject
							{
								["name"] = item.Value.ElementName,
								["data"] = new JArray(item.Value.Variable.Value)
							};
							JObject data = new JObject { ["DashBoardChart"] = new JArray(obj) };
							SendChanged(data);
						}
					});
				}
			}
		}
		foreach (DataSourceTypes item2 in KnowFilterSettings.KnowDataSourceTypes.Select((DescribableValue<DataSourceTypes> d) => d.Value))
		{
			if (!handlers.ContainsKey(item2))
			{
				handlers[item2] = EmptyDashboardHandlers;
			}
		}
		dashboardHandlers = handlers;
		if (dashboardHandlers[DataSourceTypes.Realy].Length != 0)
		{
			dashboardTicker = new Ticker(RealyDataFlushInterval, new AsyncAction
			{
				Action = FlushDashboardRealyDataAsync
			});
			dashboardTicker.Begin();
		}
	}

	private void CloseDashboard()
	{
		dashboardTicker?.Dispose();
		foreach (ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>> item in dashboardHandlers.Values.SelectMany((ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>[] v) => v))
		{
			item.Close();
		}
	}

	private void SendDashboardChange()
	{
		JObject[] objs = dashboardHandlers[DataSourceTypes.Realy].Select((ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>> y) =>
		{
			JObject jObject = new JObject { ["name"] = y.Value.ElementName };
			if (!y.Value.Variable.Value.HasValue)
			{
				jObject["data"] = new JArray(y.Value.Variable.Value);
			}
			else
			{
				jObject["data"] = new JArray(SingleHelper.DigitCut(y.Value.Variable.Value.Value, (int)y.Value.Variable.ValueDigit));
			}
			return jObject;
		}).ToArray();
		JObject data = new JObject();
		object[] content = objs;
		data["DashBoardChart"] = new JArray(content);
		SendChanged(data);
	}

	private async Task FlushDashboardRealyDataAsync()
	{
		try
		{
			ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>>[] handlers = dashboardHandlers[DataSourceTypes.Realy];
			if (handlers.Length != 0)
			{
				await Task.WhenAll(handlers.Select((ChangingHandler<DashboardChartElement, HandleResult<DashboardChartElement, DashboardProcessingContext>> d) => d.Handler()).ToArray());
				SendDashboardChange();
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error(ex.Message);
		}
	}
}
