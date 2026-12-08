using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using BaseDataBase;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Win32;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ProtocalManagement;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer;

public class VariableManageViewModel : AutoUCScreen, IHandle<UpdateTabPages>, IHandle
{
	private System.Windows.Controls.DataGrid DataGrid;

	private Grid AnimationGrid;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark = "UpdateIOVariable";

	private string ProtocalName;

	private string Supplier;

	private string Model;

	private Guid PLCID;

	private Guid ArrayID;

	private bool enableAutoTagBtn;

	private readonly Guid _siotId;

	private VariablesFilterViewModel variablesFilterViewModel;

	private bool isNoticeRefresh;

	private int falg_name;

	private int falg_Address;

	private int falg_StringLength;

	private int falg_Zoom;

	private int falg_Digit;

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

	public List<Guid> UnsavedGuids
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UnsavedGuids");
			}
		}
	}

	public List<string> DataTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataTypes");
			}
		}
	}

	public ObservableCollection<DataItem> DataItems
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

	private List<DataItem> _allDataItems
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

	public DataItem SelectDataItem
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

	public Visibility AnimationVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AnimationVisibility");
			}
		}
	}

	public string AnimationTips
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("AnimationTips");
			}
		}
	}

	public GlobalPointsClass CurrentPoints => GlobalPointsClass.GetInstance(_siotId);

	public bool EnableAutoTagBtn
	{
		get
		{
			return enableAutoTagBtn;
		}
		set
		{
			if (enableAutoTagBtn != value)
			{
				enableAutoTagBtn = value;
				OnPropertyChanged("EnableAutoTagBtn");
			}
		}
	}

	public Guid DeviceId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("DeviceId");
			}
		}
	}

	public static List<Tuple<int, string>> ModeDescList { get; set; } = new List<Tuple<int, string>>
	{
		new Tuple<int, string>(1, "读写"),
		new Tuple<int, string>(0, "只读"),
		new Tuple<int, string>(2, "只写")
	};

	public bool IsFilter
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsFilter");
			}
		}
	}

	public VariableManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, Guid argArrayID, Guid siotId)
	{
		UnsavedGuids = new List<Guid>();
		DataTypes = new List<string>();
		DataItems = new ObservableCollection<DataItem>();
		_allDataItems = new List<DataItem>();
		AnimationVisibility = Visibility.Collapsed;
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		argEventAggregator.Subscribe(this);
		ArrayID = argArrayID;
		_siotId = siotId;
		InitArrayInfo();
		if (variablesFilterViewModel == null)
		{
			variablesFilterViewModel = new VariablesFilterViewModel();
		}
		RefreshDataItems();
		GlobalPointsClass.GetInstance(_siotId).AddToUnsavedDic(argArrayID, UnsavedGuids);
	}

	public static List<string> GetRuleList(string vDataType)
	{
		return DataItem.GetRuleList(vDataType);
	}

	public void Handle(UpdateTabPages argMessage)
	{
		if (argMessage != null && argMessage.Mark == Mark)
		{
			isNoticeRefresh = true;
			RefreshDataItems();
			isNoticeRefresh = false;
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as System.Windows.Controls.DataGrid;
	}

	public void AnimationGrid_Loaded(object sender, RoutedEventArgs e)
	{
		AnimationGrid = sender as Grid;
	}

	public void Search()
	{
		if (IfEdited() && !isNoticeRefresh)
		{
			SYCMessageBox.Show("筛选后未保存的修改将会丢失，请先保存当前变量信息！");
			return;
		}
		List<string> list = new List<string> { "全部" };
		list.AddRange(from p in _allDataItems
			group p by p.DataType into o
			select o.Key);
		List<string> list2 = new List<string> { "全部" };
		list2.AddRange(from p in _allDataItems
			group p by p.Interval into o
			select o.Key);
		variablesFilterViewModel.Init(list, list2);
		if (WindowManager.ShowDialog(variablesFilterViewModel) == true)
		{
			if (string.IsNullOrEmpty(variablesFilterViewModel.Name) && string.IsNullOrEmpty(variablesFilterViewModel.Desc) && variablesFilterViewModel.Mode == "全部" && variablesFilterViewModel.DataType == "全部" && variablesFilterViewModel.Interval == "全部")
			{
				IsFilter = false;
			}
			else
			{
				IsFilter = true;
			}
			SetFilter();
		}
	}

	private void SetFilter()
	{
		DataItems.Clear();
		DataItems.AddRange(_allDataItems.Where((DataItem p) =>
		{
			string name = p.Name;
			if (name != null && name.IndexOf(variablesFilterViewModel.Name ?? "", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (!string.IsNullOrWhiteSpace(variablesFilterViewModel.Desc))
				{
					string desc = p.Desc;
					if (desc == null || desc.IndexOf(variablesFilterViewModel.Desc ?? "", StringComparison.OrdinalIgnoreCase) < 0)
					{
						goto IL_0131;
					}
				}
				if ((variablesFilterViewModel.Mode == "全部" || p.Mode == variablesFilterViewModel.Mode) && (variablesFilterViewModel.DataType == "全部" || p.DataType == variablesFilterViewModel.DataType))
				{
					if (!(variablesFilterViewModel.Interval == "全部"))
					{
						return p.Interval == variablesFilterViewModel.Interval;
					}
					return true;
				}
			}
			goto IL_0131;
			IL_0131:
			return false;
		}));
		int index = 1;
		DataItems.ForEach((DataItem p) =>
		{
			p.Number = index++;
		});
	}

	public void AddItems()
	{
		StartEdited();
		if (SelectDataItem == null)
		{
			SYCMessageBox.Show("请选择批量添加模板变量");
			return;
		}
		if (string.IsNullOrEmpty(AddItemsCount))
		{
			SYCMessageBox.Show("数量不能为空！");
			return;
		}
		if (string.IsNullOrEmpty(SelectDataItem.Address))
		{
			SYCMessageBox.Show("地址不能为空！");
			return;
		}
		string address = SelectDataItem.Address;
		string name = SelectDataItem.Name;
		string dataType = SelectDataItem.DataType;
		string stringLength = SelectDataItem.StringLength;
		if (!long.TryParse(AddItemsCount, out var result))
		{
			SYCMessageBox.Show("数量请输入数字");
		}
		else
		{
			if (!GlobalPointsClass.GetInstance(_siotId).ContinueConfig(result))
			{
				return;
			}
			int result2 = 0;
			if (ProtocolDataType.IsTextDataType(dataType))
			{
				if (string.IsNullOrEmpty(stringLength))
				{
					SYCMessageBox.Show("变量名 < " + name + " > 的字符长度不可为空！");
					return;
				}
				if (!int.TryParse(stringLength, out result2))
				{
					SYCMessageBox.Show("变量名 < " + name + " > 的字符长度格式错误,请输入整数！");
					return;
				}
				if (result2 <= 0 || result2 >= 256)
				{
					SYCMessageBox.Show("变量名 < " + name + " > 的字符长度格式错误，输入范围为1-255的正整数，请重新输入！");
					return;
				}
			}
			if (!ProtocolAddress.ValidateAddress(ProtocalName, dataType, address, result2, Supplier, Model))
			{
				SYCMessageBox.Show("地址格式不正确");
				return;
			}
			string text = "defalut";
			if (!string.IsNullOrWhiteSpace(name))
			{
				text = name.ToString();
			}
			bool flag = Regex.IsMatch(text.Substring(text.Length - 1, 1), "^\\d+$");
			MatchCollection matchCollection = Regex.Matches(text, "\\d+");
			ProtocalModel protocalModelByKey = ProtocalManagementHelper.Instance.GetProtocalModelByKey(ProtocalName, deepCopy: false);
			if (protocalModelByKey == null)
			{
				throw new ArgumentException("协议" + ProtocalName + "暂不支持");
			}
			List<scmsVariable> source = new List<scmsVariable>();
			List<scmsInnerVariable> source2 = new List<scmsInnerVariable>();
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				source = nodeDbContext.scmsVariable.ToList();
				source2 = nodeDbContext.scmsInnerVariable.ToList();
			}
			IEnumerable<string> enumerable = protocalModelByKey.protocalAddressConfig.GenerateAddresses(Model, dataType, address, stringLength, (int)result);
			int num = 0;
			foreach (string item2 in enumerable)
			{
				DataItem item = new DataItem
				{
					ID = Guid.NewGuid(),
					Number = DataItems.Count + 1,
					Zoom = SelectDataItem.Zoom,
					Digit = SelectDataItem.Digit,
					LastFormatDigit = SelectDataItem.Digit,
					Rule = SelectDataItem.Rule,
					Mode = SelectDataItem.Mode,
					Interval = SelectDataItem.Interval,
					Address = item2,
					DataType = dataType
				};
				if (!string.IsNullOrWhiteSpace(name))
				{
					if (flag && matchCollection.Count > 0)
					{
						item.Name = name.Substring(0, text.Length - matchCollection[matchCollection.Count - 1].Length) + (Convert.ToInt32(matchCollection[matchCollection.Count - 1].ToString()) + num + 1);
					}
					else
					{
						item.Name = name + num;
					}
				}
				else
				{
					item.Name = "variable_" + num;
				}
				IEnumerable<DataItem> source3 = _allDataItems.Where((DataItem u) => u.Name == item.Name);
				IEnumerable<scmsVariable> source4 = source.Where((scmsVariable u) => u.vName == item.Name);
				int num2 = source2.Count((scmsInnerVariable l) => l.vName == item.Name);
				if (source4.Any() || source3.Any())
				{
					SYCMessageBox.Show("变量名<" + item.Name + ">存在IO变量中重复值,停止批量新增");
					return;
				}
				if (num2 > 0)
				{
					SYCMessageBox.Show("变量名<" + item.Name + ">在内部变量中存在重复值,停止批量新增");
					return;
				}
				if (ProtocolDataType.IsTextDataType(dataType))
				{
					if (string.IsNullOrEmpty(SelectDataItem.StringLength))
					{
						item.StringLength = "1";
					}
					else
					{
						item.StringLength = SelectDataItem.StringLength;
					}
				}
				DataItems.Add(item);
				_allDataItems.Add(item);
				UnsavedGuids.Add(item.ID);
				num++;
			}
			GlobalPointsClass.GetInstance(_siotId).NowPointCount += result;
		}
	}

	private bool ValidateStringLength(string stringLength, string name, int min = 1, int max = 255)
	{
		if (string.IsNullOrEmpty(stringLength))
		{
			SYCMessageBox.Show("变量名 < " + name + " > 的字符长度不可为空！");
			return false;
		}
		if (int.TryParse(stringLength, out var result))
		{
			if (result < min || result > max)
			{
				SYCMessageBox.Show($"变量名 <{name}> 的字符长度格式错误，输入范围为{min}-{max}的正整数，请重新输入！");
				return false;
			}
			return true;
		}
		SYCMessageBox.Show("变量名 < " + name + " > 的字符长度格式错误,请输入整数！");
		return false;
	}

	public void Add()
	{
		GlobalPointsClass instance = GlobalPointsClass.GetInstance(_siotId);
		if (instance.ContinueConfig(1L))
		{
			StartEdited();
			AddDefaultDataItems();
			instance.NowPointCount++;
		}
	}

	public void Delete()
	{
		if (SelectDataItem == null)
		{
			SYCMessageBox.Show("请选择要删除的变量");
			return;
		}
		AnimationVisibility = Visibility.Visible;
		Storyboard storyboard = AnimationGrid.Resources["Storyboard_Loaded"] as Storyboard;
		AnimationGrid.BeginStoryboard(storyboard);
		IList items = DataGrid.SelectedItems;
		List<Guid> ids = new List<Guid>();
		int num = 1;
		int total = items.Count;
		Task.Factory.StartNew(() =>
		{
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				ObservableCollection<DataItem> observableCollection = new ObservableCollection<DataItem>();
				observableCollection.AddRange(DataItems);
				for (int num2 = items.Count - 1; num2 >= 0; num2--)
				{
					if (items[num2] is DataItem dataItem)
					{
						ids.Add(dataItem.ID);
						_allDataItems.Remove(dataItem);
						observableCollection.Remove(dataItem);
						if (UnsavedGuids.Contains(dataItem.ID))
						{
							UnsavedGuids.Remove(dataItem.ID);
						}
					}
					AnimationTips = $"删除{num++}/{total}";
					DoEvents();
				}
				int num3 = 1;
				foreach (DataItem item in observableCollection)
				{
					item.Number = num3;
					num3++;
				}
				DataItems = observableCollection;
				AnimationTips = "保存中";
				DoEvents();
			});
			List<scmsVariable> list = new List<scmsVariable>();
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				List<scmsVariable> source = nodeDbContext.scmsVariable.Where((scmsVariable l) => l.vArrayId == ArrayID).ToList();
				foreach (Guid id in ids)
				{
					scmsVariable scmsVariable2 = source.SingleOrDefault((scmsVariable l) => l.vId == id);
					if (scmsVariable2 != null)
					{
						list.Add(scmsVariable2);
					}
				}
				nodeDbContext.scmsVariable.RemoveRange(list);
				nodeDbContext.SaveChanges();
			}
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				FinishEdited();
				storyboard.Stop();
				AnimationVisibility = Visibility.Collapsed;
			});
			GlobalPointsClass.GetInstance(_siotId).NowPointCount -= total;
			SYCMessageBox.Show("删除成功");
		});
	}

	public void Save()
	{
		if (DataItems.Count <= 0)
		{
			return;
		}
		AnimationVisibility = Visibility.Visible;
		Storyboard storyboard = AnimationGrid.Resources["Storyboard_Loaded"] as Storyboard;
		AnimationGrid.BeginStoryboard(storyboard);
		int num = 1;
		int total = DataItems.Count;
		Task.Factory.StartNew(() =>
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
			List<scmsVariable> source = nodeDbContext.scmsVariable.ToList();
			List<scmsInnerVariable> source2 = nodeDbContext.scmsInnerVariable.ToList();
			if (ProtocalName == "CAN_BUS")
			{
				Guid? plcId = nodeDbContext.scmsVariableArray.FirstOrDefault((scmsVariableArray p) => p.vArrayId == ArrayID)?.pId;
				_ = nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo p) => p.pId == plcId && p.pParam == "FrameType")?.pParamValue;
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (DataItem item in DataItems)
			{
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					AnimationTips = $"校验{num++}/{total}";
					DoEvents();
				});
				if (string.IsNullOrEmpty(item.Name))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("【序号】为 < " + item.Number + " > 的变量名不可为空！");
					return;
				}
				if (!Regex.IsMatch(item.Name, "^[a-zA-Z_][A-Za-z0-9_.]*$"))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的变量名格式不正确，只能输入字母、数字、下划线、点，且只能以字母或下划线开头，请重新输入！");
					return;
				}
				if (hashSet.Contains(item.Name))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("【变量名】< " + item.Name + " >在表中存在重复值，请核对！");
					return;
				}
				hashSet.Add(item.Name);
				if (source.Count((scmsVariable l) => l.vName == item.Name && l.vArrayId != ArrayID) > 0)
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("【变量名】< " + item.Name + " >在IO变量中已存在，请重新输入！");
					return;
				}
				if (source2.Count((scmsInnerVariable l) => l.vName == item.Name) > 0)
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("【变量名】< " + item.Name + " >在内部变量中已存在，请重新输入！");
					return;
				}
				string text = item.DataType;
				if (string.IsNullOrEmpty(text))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【数据类型】不能为空，请重新输入！");
					return;
				}
				if (text.Contains("符号") && !text.EndsWith("整型"))
				{
					text += "整型";
				}
				if (!DataTypes.Contains(text))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【数据类型】不正确，请选择系统支持的数据类型！");
					return;
				}
				int result = 0;
				if (ProtocolDataType.IsTextDataType(item.DataType))
				{
					string stringLength = item.StringLength;
					if (string.IsNullOrEmpty(stringLength))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("【变量名】 < " + item.Name + " > 的字符长度不可为空！");
						return;
					}
					int num2 = 255;
					if (item.DataType == "ASCII字符集" && ProtocalName == "AB_Micro_TCP")
					{
						num2 = 256;
					}
					if (!int.TryParse(stringLength, out result))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("【变量名】 < " + item.Name + " > 的字符长度格式错误,请输入整数！");
						return;
					}
					if (result <= 0 || result > num2)
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show($"【变量名】 <{item.Name}> 的字符长度格式错误，输入范围为1-{num2}的正整数，请重新输入！");
						return;
					}
				}
				if (string.IsNullOrEmpty(item.Address))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【变量地址】不能为空！");
					return;
				}
				if (!ProtocolAddress.ValidateAddress(ProtocalName, item.DataType, item.Address, result, Supplier, Model))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("【变量名】 < " + item.Name + " > 的变量地址格式不正确！");
					return;
				}
				if (string.IsNullOrWhiteSpace(item.Mode))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【读写访问】不能为空，请重新选择！");
					return;
				}
				if (string.IsNullOrWhiteSpace(item.Interval))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【采集间隔】不能为空，请重新输入！");
					return;
				}
				if (!int.TryParse(item.Interval, out var result2) || result2 < 10 || result2 > 10000)
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【采集间隔】字段格式不正确，请输入10~10000之间10的倍数！");
					return;
				}
				if (ProtocolDataType.IsNmericalDataType(item.DataType))
				{
					if (string.IsNullOrEmpty(item.Zoom))
					{
						item.Zoom = "1";
					}
					else
					{
						if (!double.TryParse(item.Zoom, out var result3))
						{
							StopAnimation(storyboard);
							SYCMessageBox.Show("变量 < " + item.Name + " > 的【缩放比】字段格式不正确，请输入正确的浮点数！");
							return;
						}
						if (result3 == 0.0)
						{
							StopAnimation(storyboard);
							SYCMessageBox.Show("变量 < " + item.Name + " > 的【缩放比】不能为0！");
							return;
						}
					}
					if (!string.IsNullOrEmpty(item.Digit))
					{
						if (!uint.TryParse(item.Digit, out var result4))
						{
							StopAnimation(storyboard);
							SYCMessageBox.Show("变量 < " + item.Name + " > 的【小数位数】字段格式不正确，请输入正确的非负整数！");
							return;
						}
						item.Digit = result4.ToString();
					}
					else if (ProtocolDataType.IsRealDataType(item.DataType))
					{
						item.Digit = "";
					}
					else
					{
						item.Digit = "0";
					}
				}
				else
				{
					if (!string.IsNullOrEmpty(item.Zoom))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("变量 < " + item.Name + " > 不存在【缩放比】！");
						return;
					}
					if (!string.IsNullOrEmpty(item.Digit))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("变量 < " + item.Name + " > 不存在【小数位数】！");
						return;
					}
				}
				if (string.IsNullOrEmpty(item.Rule))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【读写规则】不能为空，请重新输入！");
					return;
				}
				if (!GetRuleList(item.DataType).Contains(item.Rule))
				{
					StopAnimation(storyboard);
					SYCMessageBox.Show("变量 < " + item.Name + " > 的【读写规则】不正确，请选择系统支持的读写规则！");
					return;
				}
			}
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				AnimationTips = "写入变量";
				DoEvents();
			});
			num = 1;
			List<scmsVariable> list = new List<scmsVariable>();
			long num3 = WholeImportHelper.GetTimeStamp();
			foreach (DataItem item2 in DataItems)
			{
				scmsVariable scmsVariable2 = source.SingleOrDefault((scmsVariable l) => l.vId == item2.ID);
				if (scmsVariable2 != null)
				{
					_ = scmsVariable2.vName;
				}
				else
				{
					scmsVariable2 = new scmsVariable
					{
						vId = item2.ID,
						vArrayId = ArrayID,
						vAddTime = num3
					};
					list.Add(scmsVariable2);
					num3++;
				}
				scmsVariable2.vName = item2.Name;
				scmsVariable2.vDesc = item2.Desc;
				scmsVariable2.vZoom = item2.Zoom;
				scmsVariable2.vDataType = item2.DataType;
				scmsVariable2.vAddress = item2.Address;
				scmsVariable2.vDigit = item2.Digit;
				scmsVariable2.vRule = GetIntRule(item2.Rule);
				scmsVariable2.vStringLength = item2.StringLength;
				scmsVariable2.vMode = GetModeFromString(item2.Mode);
				int interval = int.Parse(item2.Interval);
				scmsVariable2.vInterval = RoundUpInterval(interval);
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					AnimationTips = $"写入{num++}/{total}";
					DoEvents();
				});
			}
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				AnimationTips = "保存中";
				DoEvents();
			});
			try
			{
				nodeDbContext.scmsVariable.AddRange(list);
				nodeDbContext.SaveChanges();
				UnsavedGuids.Clear();
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					storyboard.Stop();
					AnimationVisibility = Visibility.Collapsed;
					FinishEdited();
					RefreshDataItems();
				});
				SYCMessageBox.Show("保存成功");
			}
			catch (DbEntityValidationException exception)
			{
				SYCLog.Error("保存变量信息失败", exception);
				StopAnimation(storyboard);
				SYCMessageBox.Show("保存失败");
			}
		});
	}

	public void Input()
	{
		if (IfEdited())
		{
			SYCMessageBox.Show("请先保存当前变量信息！");
			return;
		}
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
		openFileDialog.Title = "请选择文件";
		openFileDialog.Filter = "Excel(*.xls)|*.xls";
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		string info = string.Empty;
		string fileName = openFileDialog.FileName;
		try
		{
			File.OpenWrite(fileName).Close();
		}
		catch
		{
			info = $"文件<{fileName}>被占用，请先取消其它软件对文件的占用！";
			SYCMessageBox.Show(info);
			return;
		}
		string text = Path.GetExtension(fileName).ToLower();
		FileStream fileStream = File.OpenRead(fileName);
		SYCLog.Info($"读取文件<{fileName}>！");
		IWorkbook workbook = ((!text.Contains("xlsx")) ? ((IWorkbook)new HSSFWorkbook(fileStream)) : ((IWorkbook)new XSSFWorkbook((Stream)fileStream)));
		fileStream.Close();
		ISheet sheet = workbook.GetSheetAt(0);
		if (sheet == null)
		{
			info = $"读取文件<{fileName}>失败，表格可能为空！";
			SYCMessageBox.Show(info);
			return;
		}
		int Column_Name = -1;
		int Column_Desc = -1;
		int Column_DataType = -1;
		int Column_Address = -1;
		int Column_Length = -1;
		int Column_StrZoom = -1;
		int Column_StrDigit = -1;
		int Column_StrRule = -1;
		int Column_StrModel = -1;
		int Column_Interval = -1;
		IRow row = sheet.GetRow(0);
		for (int i = 0; i < 11; i++)
		{
			if (row.GetCell(i) != null)
			{
				switch (row.GetCell(i).ToString())
				{
				case "变量名":
					Column_Name = i;
					break;
				case "变量描述":
					Column_Desc = i;
					break;
				case "数据类型":
					Column_DataType = i;
					break;
				case "变量地址":
					Column_Address = i;
					break;
				case "读写访问":
					Column_StrModel = i;
					break;
				case "采集间隔(ms)":
					Column_Interval = i;
					break;
				case "字符长度":
					Column_Length = i;
					break;
				case "缩放比":
					Column_StrZoom = i;
					break;
				case "小数位数":
					Column_StrDigit = i;
					break;
				case "读写规则":
					Column_StrRule = i;
					break;
				}
			}
		}
		if (Column_Name == -1 || Column_Desc == -1 || Column_DataType == -1 || Column_Address == -1 || Column_Length == -1 || Column_StrZoom == -1 || Column_StrDigit == -1 || Column_StrRule == -1 || Column_StrModel == -1 || Column_Interval == -1)
		{
			info = $"导入表格表头格式不正确，导入失败！";
			SYCMessageBox.Show(info);
			return;
		}
		AnimationVisibility = Visibility.Visible;
		Storyboard storyboard = AnimationGrid.Resources["Storyboard_Loaded"] as Storyboard;
		AnimationGrid.BeginStoryboard(storyboard);
		Task.Factory.StartNew(() =>
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
			List<scmsVariable> source = nodeDbContext.scmsVariable.ToList();
			List<scmsInnerVariable> source2 = nodeDbContext.scmsInnerVariable.ToList();
			if (ProtocalName == "CAN_BUS")
			{
				Guid? plcId = nodeDbContext.scmsVariableArray.FirstOrDefault((scmsVariableArray p) => p.vArrayId == ArrayID)?.pId;
				_ = nodeDbContext.scmsPLCInfo.FirstOrDefault((scmsPLCInfo p) => p.pId == plcId && p.pParam == "FrameType")?.pParamValue;
			}
			HashSet<string> hashSet = new HashSet<string>();
			List<scmsVariable> list = new List<scmsVariable>();
			int numberfalut = sheet.LastRowNum;
			for (int m = 1; m <= sheet.LastRowNum; m++)
			{
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					AnimationTips = $"校验{m}/{numberfalut}";
					DoEvents();
				});
				IRow row2 = sheet.GetRow(m);
				if (row2 != null)
				{
					ICell cell = row2.GetCell(Column_Name);
					string name = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_Desc);
					string vDesc = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_DataType);
					string text2 = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_Address);
					string text3 = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_Length);
					string text4 = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_StrZoom);
					string text5 = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_StrDigit);
					string text6 = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_StrRule);
					string text7 = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_StrModel);
					string strMode = ((cell == null) ? "" : cell.ToString().Trim());
					cell = row2.GetCell(Column_Interval);
					string text8 = ((cell == null) ? "" : cell.ToString().Trim());
					if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text3) || !string.IsNullOrEmpty(text5) || !string.IsNullOrEmpty(text6) || !string.IsNullOrEmpty(text7))
					{
						if (string.IsNullOrEmpty(name))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行【变量名】字段为空，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						if (!Regex.IsMatch(name, "^[a-zA-Z_][A-Za-z0-9_.]*$"))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行【变量名】<{name}>错误，只能输入字母、数字、下划线、点，且只能以字母或下划线开头！";
							SYCMessageBox.Show(info);
							return;
						}
						if (source.SingleOrDefault((scmsVariable l) => l.vName == name && l.vArrayId != ArrayID) != null)
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行，【变量名】<{name}>在IO变量其他组中存在重复值，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						if (source2.SingleOrDefault((scmsInnerVariable l) => l.vName == name) != null)
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行，【变量名】<{name}>在内部变量中存在重复值，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						if (hashSet.Contains(name))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行，【变量名】<{name}>在导入表中存在重复值，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						hashSet.Add(name);
						if (string.IsNullOrEmpty(text2))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行【数据类型】字段为空，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						if (!DataTypes.Contains(text2))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行，【数据类型】不正确，请查询使用系统支持的数据类型！";
							SYCMessageBox.Show(info);
							return;
						}
						int result = 0;
						switch (text2)
						{
						case "文本变量16位字符集":
						case "文本变量8位字符集":
						case "字符串":
						case "宽字符串":
						case "ASCII字符集":
						{
							int num = 255;
							if (text2 == "ASCII字符集" && ProtocalName == "AB_Micro_TCP")
							{
								num = 256;
							}
							if (string.IsNullOrEmpty(text4))
							{
								StopAnimation(storyboard);
								info = string.Format("导入表格第<{0}>行，【数据类型】为<" + text2 + ">的变量，【字符长度】字段不可为空！", m + 1);
								SYCMessageBox.Show(info);
								return;
							}
							if (!int.TryParse(text4, out result) || result < 1 || result > num)
							{
								StopAnimation(storyboard);
								info = $"导入表格第<{m + 1}>行，【数据类型】为<字符集>的变量，【字符长度】字段格式错误，输入范围为1-{num}的整数，请检查！";
								SYCMessageBox.Show(info);
								return;
							}
							text4 = result.ToString();
							break;
						}
						default:
							text4 = null;
							break;
						}
						if (!ProtocolAddress.ValidateAddress(ProtocalName, text2, text3, result, Supplier, Model))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行，【变量地址】不正确！";
							SYCMessageBox.Show(info);
							return;
						}
						if (string.IsNullOrEmpty(text3))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行【变量地址】字段为空，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						if (ProtocalName == "EtherNet/IP_CIP")
						{
							string text9 = text3.Split(';').SingleOrDefault((string it) => it.Contains("字符长度"));
							if (text9 != null)
							{
								text4 = text9.Split(':')[1];
							}
						}
						if (string.IsNullOrEmpty(strMode))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行【读写访问】字段为空，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						if (ModeDescList.FirstOrDefault((Tuple<int, string> p) => p.Item2 == strMode) == null)
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行，【读写访问】不正确，请查询使用系统支持的读写访问！";
							SYCMessageBox.Show(info);
							return;
						}
						int modeFromString = GetModeFromString(strMode);
						int result2 = 1000;
						if (string.IsNullOrWhiteSpace(text8))
						{
							StopAnimation(storyboard);
							SYCMessageBox.Show($"导入表格第<{m + 1}>行【采集间隔】字段为空，导入失败！");
							return;
						}
						if (!int.TryParse(text8, out result2) || result2 < 10 || result2 > 10000)
						{
							StopAnimation(storyboard);
							SYCMessageBox.Show($"导入表格第<{m + 1}>行，【采集间隔】字段格式不正确，请输入10~10000之间10的倍数！");
							return;
						}
						if (ProtocolDataType.IsNmericalDataType(text2))
						{
							if (string.IsNullOrEmpty(text5))
							{
								text5 = "1";
							}
							else
							{
								if (!double.TryParse(text5, out var result3))
								{
									StopAnimation(storyboard);
									info = $"导入表格第<{m + 1}>行【缩放比】字段格式不正确，请输入正确的浮点数！";
									SYCMessageBox.Show(info);
									return;
								}
								if (result3 == 0.0)
								{
									StopAnimation(storyboard);
									info = $"导入表格第<{m + 1}>行【缩放比】不能为0！";
									SYCMessageBox.Show(info);
									return;
								}
							}
							if (string.IsNullOrEmpty(text6))
							{
								text6 = ((!ProtocolDataType.IsRealDataType(text2)) ? "0" : "");
							}
							else
							{
								if (!uint.TryParse(text6, out var result4))
								{
									StopAnimation(storyboard);
									info = $"导入表格第<{m + 1}>行【小数位数】字段格式不正确，请输入正确的非负整数！";
									SYCMessageBox.Show(info);
									return;
								}
								text6 = result4.ToString();
							}
						}
						else
						{
							text5 = "";
							text6 = "";
						}
						if (string.IsNullOrEmpty(text7))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行【读写规则】字段为空，导入失败！";
							SYCMessageBox.Show(info);
							return;
						}
						if (!GetRuleList(text2).Contains(text7))
						{
							StopAnimation(storyboard);
							info = $"导入表格第<{m + 1}>行，【读写规则】不正确，请查询使用系统支持的读写规则！";
							SYCMessageBox.Show(info);
							return;
						}
						int intRule = GetIntRule(text7);
						list.Add(new scmsVariable
						{
							vId = Guid.NewGuid(),
							vName = name,
							vDesc = vDesc,
							vDataType = text2,
							vAddress = text3,
							vZoom = text5,
							vDigit = text6,
							vRule = intRule,
							vArrayId = ArrayID,
							vStringLength = text4,
							vMode = modeFromString,
							vInterval = RoundUpInterval(result2)
						});
					}
				}
			}
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				AnimationTips = "写入变量";
				DoEvents();
			});
			List<scmsVariable> list2 = new List<scmsVariable>();
			List<scmsInnerVariable> addSystemVariables = new List<scmsInnerVariable>();
			List<scmsInnerVariable> removeSystemVariables = new List<scmsInnerVariable>();
			try
			{
				int total = list.Count;
				int num2 = 1;
				long num3 = WholeImportHelper.GetTimeStamp();
				foreach (scmsVariable item in list)
				{
					scmsVariable scmsVariable2 = source.SingleOrDefault((scmsVariable l) => l.vName == item.vName && l.vArrayId == item.vArrayId);
					if (scmsVariable2 != null)
					{
						_ = scmsVariable2.vName;
						scmsVariable2.vDesc = item.vDesc;
						scmsVariable2.vDataType = item.vDataType;
						scmsVariable2.vAddress = item.vAddress;
						scmsVariable2.vStringLength = item.vStringLength;
						scmsVariable2.vZoom = item.vZoom;
						scmsVariable2.vDigit = item.vDigit;
						scmsVariable2.vRule = item.vRule;
						scmsVariable2.vMode = item.vMode;
						scmsVariable2.vInterval = item.vInterval;
					}
					else
					{
						item.vAddTime = num3;
						num3++;
						list2.Add(item);
					}
					System.Windows.Application.Current.Dispatcher.Invoke(() =>
					{
						AnimationTips = $"写入{num2++}/{total}";
						DoEvents();
					});
				}
				GlobalPointsClass instance = GlobalPointsClass.GetInstance(_siotId);
				if (!instance.ContinueConfig((uint)list2.Count, "已超出点数限制，将无法启动数采及SCMS，是否继续导入"))
				{
					System.Windows.Application.Current.Dispatcher.Invoke(() =>
					{
						storyboard.Stop();
						AnimationVisibility = Visibility.Collapsed;
						FinishEdited();
					});
				}
				else
				{
					System.Windows.Application.Current.Dispatcher.Invoke(() =>
					{
						AnimationTips = "保存中";
						DoEvents();
					});
					nodeDbContext.scmsInnerVariable.RemoveRange(removeSystemVariables);
					nodeDbContext.scmsVariable.AddRange(list2);
					nodeDbContext.scmsInnerVariable.AddRange(addSystemVariables);
					nodeDbContext.SaveChanges();
					instance.RefreshNowPointCount();
					System.Windows.Application.Current.Dispatcher.Invoke(() =>
					{
						if (removeSystemVariables.Count > 0 || addSystemVariables.Count > 0)
						{
							SendMessageToSystemVariableTab();
						}
						storyboard.Stop();
						AnimationVisibility = Visibility.Collapsed;
						RefreshDataItems();
						FinishEdited();
					});
				}
			}
			catch (Exception exception)
			{
				SYCMessageBox.Show("导入数据失败，请联系管理员！");
				SYCLog.Error("导入变量表格数据失败！", exception);
			}
		});
	}

	public void Output()
	{
		new List<scmsVariable>();
		System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog();
		saveFileDialog.Filter = "Excel(*.xls)|*.xls";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string path = saveFileDialog.FileName.Substring(0, saveFileDialog.FileName.LastIndexOf("\\"));
		string fileName;
		try
		{
			fileName = saveFileDialog.FileName;
			if (File.Exists(fileName))
			{
				File.OpenWrite(fileName).Close();
			}
		}
		catch
		{
			SYCMessageBox.Show("抱歉，导出失败，该文件被占用，请检查是否已打开该文件！");
			return;
		}
		try
		{
			using (BaseDbContext baseDbContext = new BaseDbContext())
			{
				baseDbContext.scmsShifts.OrderBy((scmsShifts l) => l.sId).ToList();
			}
			HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
			ISheet sheet = hSSFWorkbook.CreateSheet("joye.net");
			IRow row = sheet.CreateRow(0);
			int num = 0;
			row.CreateCell(num++).SetCellValue("序号");
			row.CreateCell(num++).SetCellValue("变量名");
			row.CreateCell(num++).SetCellValue("变量描述");
			row.CreateCell(num++).SetCellValue("数据类型");
			row.CreateCell(num++).SetCellValue("变量地址");
			row.CreateCell(num++).SetCellValue("读写访问");
			row.CreateCell(num++).SetCellValue("采集间隔(ms)");
			row.CreateCell(num++).SetCellValue("字符长度");
			row.CreateCell(num++).SetCellValue("缩放比");
			row.CreateCell(num++).SetCellValue("小数位数");
			row.CreateCell(num++).SetCellValue("读写规则");
			int num2 = 1;
			foreach (DataItem dataItem in DataItems)
			{
				num = 0;
				IRow row2 = sheet.CreateRow(num2);
				row2.CreateCell(num++).SetCellValue(dataItem.Number);
				row2.CreateCell(num++).SetCellValue(dataItem.Name);
				row2.CreateCell(num++).SetCellValue(dataItem.Desc);
				row2.CreateCell(num++).SetCellValue(dataItem.DataType);
				row2.CreateCell(num++).SetCellValue(dataItem.Address);
				row2.CreateCell(num++).SetCellValue(dataItem.Mode);
				row2.CreateCell(num++).SetCellValue(dataItem.Interval);
				if (ProtocolDataType.IsTextDataType(dataItem.DataType))
				{
					row2.CreateCell(num++).SetCellValue(dataItem.StringLength);
				}
				else
				{
					row2.CreateCell(num++).SetCellValue("");
				}
				string cellValue;
				if (ProtocolDataType.IsNmericalDataType(dataItem.DataType))
				{
					cellValue = ((!string.IsNullOrEmpty(dataItem.Zoom)) ? dataItem.Zoom : "1");
				}
				else
				{
					cellValue = "";
				}
				row2.CreateCell(num++).SetCellValue(cellValue);
				string cellValue2;
				if (ProtocolDataType.IsIntegerDataType(dataItem.DataType))
				{
					cellValue2 = ((!string.IsNullOrEmpty(dataItem.Digit)) ? dataItem.Digit : "1");
				}
				else
				{
					cellValue2 = ((!ProtocolDataType.IsRealDataType(dataItem.DataType)) ? "" : dataItem.Digit);
				}
				row2.CreateCell(num++).SetCellValue(cellValue2);
				row2.CreateCell(num++).SetCellValue(dataItem.Rule);
				num2++;
			}
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			FileStream fileStream = File.OpenWrite(fileName);
			hSSFWorkbook.Write(fileStream);
			fileStream.Close();
			SYCMessageBox.Show("导出成功");
		}
		catch (Exception exception)
		{
			SYCLog.Error("导出IO变量出错", exception);
		}
	}

	public void AutoTags()
	{
		AutoTagsViewModel autoTagsViewModel = new AutoTagsViewModel(_siotId, ProtocalName)
		{
			DeviceId = DeviceId
		};
		if (WindowManager.ShowDialog(autoTagsViewModel) != true)
		{
			return;
		}
		int num = 0;
		foreach (AutoLabel item in autoTagsViewModel.SelectedScmsVariables)
		{
			string address = null;
			string protocalName = ProtocalName;
			if (!(protocalName == "EtherNet/IP_CIP"))
			{
				if (protocalName == "Beckhoff_ADS_Tag")
				{
					address = item.Name ?? "";
				}
			}
			else
			{
				switch (item.DataType)
				{
				case "二进制变量":
				case "有符号64位整型":
				case "F32位浮点数IEEE754":
					address = "标签名:" + item.Name + ";数据类型:" + item.DataType + ";";
					break;
				case "字符串":
					address = "标签名:" + item.Name + ";数据类型:" + item.DataType + ";字符长度:" + (item.StringLength ?? "1") + ";";
					break;
				default:
					address = "标签名:" + item.Name + ";数据类型:" + item.DataType + ";位偏移:" + item.Bit + ";";
					break;
				}
			}
			DataItem dataItem = _allDataItems.FirstOrDefault((DataItem o) => o.Name == item.ShowName);
			if (dataItem == null)
			{
				int count = DataItems.Count;
				DataItem dataItem2 = new DataItem();
				count = (dataItem2.Number = count + 1);
				dataItem2.ID = Guid.NewGuid();
				dataItem2.Name = item.ShowName;
				dataItem2.DataType = item.DataType;
				dataItem2.StringLength = item.StringLength;
				dataItem2.Address = address;
				dataItem2.Rule = GetRuleList(item.DataType)[0];
				dataItem2.Mode = ModeDescList.FirstOrDefault()?.Item2;
				DataItem item2 = dataItem2;
				num++;
				DataItems.Add(item2);
				_allDataItems.Add(item2);
			}
			else
			{
				dataItem.DataType = item.DataType;
				dataItem.StringLength = item.StringLength;
				dataItem.Address = address;
			}
		}
		if (num > 0)
		{
			StartEdited();
			GlobalPointsClass.GetInstance(_siotId).NowPointCount += num;
		}
	}

	public void EditItems()
	{
		if (SelectDataItem == null)
		{
			SYCMessageBox.Show("请选择要修改的变量");
			return;
		}
		IList selectedItems = DataGrid.SelectedItems;
		if (selectedItems == null || selectedItems.Count == 0 || !(selectedItems[0] is DataItem dataItem))
		{
			return;
		}
		List<Tuple<Tuple<string, string>, IEnumerable<string>>> listItems = new List<Tuple<Tuple<string, string>, IEnumerable<string>>>
		{
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("Address", "变量地址"), null),
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("DataType", "数据类型"), DataTypes),
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("Mode", "读写访问"), ModeDescList.Select((Tuple<int, string> p) => p.Item2)),
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("Interval", "采集间隔(ms)"), null),
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("Zoom", "缩放比"), null),
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("StringLength", "字符长度"), null),
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("Digit", "小数位数"), null),
			new Tuple<Tuple<string, string>, IEnumerable<string>>(new Tuple<string, string>("Rule", "读写规则"), GetRuleList(dataItem.Rule))
		};
		BatchEditVariablesViewModel batchEditVariablesViewModel = new BatchEditVariablesViewModel(_siotId, listItems, dataItem);
		if (WindowManager.ShowDialog(batchEditVariablesViewModel) != true)
		{
			return;
		}
		StartEdited();
		AnimationVisibility = Visibility.Visible;
		Storyboard storyboard = AnimationGrid.Resources["Storyboard_Loaded"] as Storyboard;
		AnimationGrid.BeginStoryboard(storyboard);
		for (int num = 1; num < selectedItems.Count; num++)
		{
			if (selectedItems[num] is DataItem dataItem2)
			{
				string text = batchEditVariablesViewModel.StartValue?.ToString();
				switch (batchEditVariablesViewModel.DealType)
				{
				case "递增":
					if (!string.IsNullOrEmpty(text))
					{
						double num3 = double.Parse(batchEditVariablesViewModel.Step);
						string text2 = "";
						if (text.Contains("."))
						{
							text2 = "0.0";
						}
						text = Math.Max(double.Parse(text) + (double)num * num3, 0.0).ToString(text2);
					}
					else
					{
						dataItem2.GetType().GetProperty(batchEditVariablesViewModel.SelectedItem.Item1.Item1).SetValue(dataItem2, text);
					}
					break;
				case "递减":
					if (!string.IsNullOrEmpty(text))
					{
						int totalWidth = 0;
						if (text.StartsWith("0"))
						{
							totalWidth = text.Length;
						}
						double num2 = double.Parse(batchEditVariablesViewModel.Step);
						text = Math.Max(double.Parse(text) - (double)num * num2, 0.0).ToString().PadLeft(totalWidth, '0');
					}
					break;
				}
				dataItem2.GetType().GetProperty(batchEditVariablesViewModel.SelectedItem.Item1.Item1).SetValue(dataItem2, text);
			}
			AnimationTips = $"更新中{num}/{selectedItems.Count - 1}";
			DoEvents();
		}
		storyboard.Stop();
		AnimationVisibility = Visibility.Collapsed;
	}

	public void SelectAddress()
	{
		DataGridCommitEdit();
		StartEdited();
		if (SelectDataItem == null)
		{
			return;
		}
		string dataType = SelectDataItem.DataType;
		string address = SelectDataItem.Address;
		string stringLength = SelectDataItem.StringLength;
		if (ProtocalName == "OPC_UA")
		{
			OPCUASelectViewModel oPCUASelectViewModel = new OPCUASelectViewModel(PLCID, _siotId);
			if (WindowManager.ShowDialog(oPCUASelectViewModel) == true && SelectDataItem != null && oPCUASelectViewModel.ResList.Count > 0)
			{
				if (string.IsNullOrEmpty(SelectDataItem.Name))
				{
					SelectDataItem.Name = oPCUASelectViewModel.ResList[0].Name;
				}
				SelectDataItem.Address = oPCUASelectViewModel.ResList[0].NodeID;
				string text = ((oPCUASelectViewModel.ResList[0].DataType == "Default") ? "二进制变量" : oPCUASelectViewModel.ResList[0].DataType);
				if (text != "字符串")
				{
					SelectDataItem.StringLength = "";
				}
				if (!ProtocolDataType.IsNmericalDataType(text))
				{
					SelectDataItem.Zoom = "";
				}
				SelectDataItem.DataType = text;
				int count = DataItems.Count;
				for (int i = 1; i < oPCUASelectViewModel.ResList.Count; i++)
				{
					DataItem dataItem = new DataItem();
					dataItem.ID = Guid.NewGuid();
					dataItem.Number = count + i;
					dataItem.DataType = ((oPCUASelectViewModel.ResList[i].DataType == "Default") ? "二进制变量" : oPCUASelectViewModel.ResList[i].DataType);
					dataItem.Address = oPCUASelectViewModel.ResList[i].NodeID;
					dataItem.Name = oPCUASelectViewModel.ResList[i].Name;
					dataItem.Mode = ModeDescList.FirstOrDefault()?.Item2;
					dataItem.Rule = GetRuleList(dataItem.DataType).FirstOrDefault();
					DataItems.Add(dataItem);
				}
				GlobalPointsClass.GetInstance(_siotId).NowPointCount += oPCUASelectViewModel.ResList.Count - 1;
			}
			return;
		}
		try
		{
			SelectAddressViewModel selectAddressViewModel = new SelectAddressViewModel(ProtocalName, Model, dataType, address, stringLength);
			if (WindowManager.ShowDialog(selectAddressViewModel) == true)
			{
				SelectDataItem.Address = selectAddressViewModel.DisplayAddress;
				SelectDataItem.StringLength = selectAddressViewModel.StrLength;
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error(ex);
			SYCMessageBox.Show(ex.Message);
		}
	}

	public void PreviewGotKeyboardFocus_Name(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_name = 0;
	}

	public void PreviewLostKeyboardFocus_Name(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (SelectDataItem == null || falg_name != 0)
		{
			return;
		}
		StartEdited();
		Guid id = SelectDataItem.ID;
		string lastName = SelectDataItem.LastName;
		string name = SelectDataItem.Name;
		if (string.IsNullOrEmpty(name))
		{
			SYCMessageBox.Show("变量名不可为空，请重新输入！");
			falg_name = 1;
			return;
		}
		if (!Regex.IsMatch(name, "^[a-zA-Z_][A-Za-z0-9_.]*$"))
		{
			SYCMessageBox.Show("变量名格式错误，只能输入字母、数字、下划线、点，且只能以字母或下划线开头，请重新输入！");
			(sender as System.Windows.Controls.TextBox).Text = lastName;
			falg_name = 1;
			return;
		}
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			int num = nodeDbContext.scmsVariable.ToList().Count((scmsVariable l) => name == l.vName.ToString() && l.vId != id);
			int num2 = nodeDbContext.scmsInnerVariable.ToList().Count((scmsInnerVariable l) => l.vName == name);
			int num3 = DataItems.Count((DataItem l) => l.Name == name && l.ID != id);
			if (num > 0)
			{
				SYCMessageBox.Show("【变量名】<" + name + ">在IO变量中已存在,请重新输入！");
				(sender as System.Windows.Controls.TextBox).Text = lastName;
			}
			else if (num2 > 0)
			{
				SYCMessageBox.Show("【变量名】<" + name + ">在内部变量中已存在,请重新输入！");
				(sender as System.Windows.Controls.TextBox).Text = lastName;
			}
			else if (num3 > 0)
			{
				SYCMessageBox.Show("【变量名】<" + name + ">已存在,请重新输入！");
				(sender as System.Windows.Controls.TextBox).Text = lastName;
			}
		}
		falg_name = 1;
	}

	public void PreviewGotKeyboardFocus_Address(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_Address = 0;
	}

	public void PreviewLostKeyboardFocus_Address(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (SelectDataItem == null || falg_Address != 0)
		{
			return;
		}
		StartEdited();
		int argDataLength = 0;
		string dataType = SelectDataItem.DataType;
		string stringLength = SelectDataItem.StringLength;
		switch (dataType)
		{
		case "文本变量8位字符集":
		case "文本变量16位字符集":
		case "字符串":
		case "宽字符串":
			if (string.IsNullOrEmpty(stringLength))
			{
				SYCMessageBox.Show("请先输入字段<长度>的值！");
				(sender as System.Windows.Controls.TextBox).Text = "";
				falg_Address = 1;
				return;
			}
			argDataLength = int.Parse(stringLength);
			break;
		}
		if (!string.IsNullOrEmpty(SelectDataItem.Address))
		{
			if (!ProtocolAddress.ValidateAddress(ProtocalName, dataType, SelectDataItem.Address, argDataLength, Supplier, Model))
			{
				SYCMessageBox.Show("变量地址格式不正确");
				(sender as System.Windows.Controls.TextBox).Text = "";
				falg_Address = 1;
				return;
			}
			if (ProtocalName == "EtherNet/IP_CIP")
			{
				string text = SelectDataItem.Address?.Split(';').SingleOrDefault((string it) => it.Contains("字符长度"));
				if (text != null)
				{
					string[] array = text.Split(':');
					if (array != null && array.Length == 2)
					{
						SelectDataItem.StringLength = array[1];
					}
				}
			}
		}
		falg_Address = 1;
	}

	public void SelectionChanged_DataType(object sender, SelectionChangedEventArgs e)
	{
		_ = SelectDataItem;
	}

	public void PreviewGotKeyboardFocus_StringLength(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_StringLength = 0;
	}

	public void PreviewLostKeyboardFocus_StringLength(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (SelectDataItem == null || falg_StringLength != 0)
		{
			return;
		}
		StartEdited();
		string dataType = SelectDataItem.DataType;
		string stringLength = SelectDataItem.StringLength;
		if (dataType == "ASCII字符集" && ProtocalName == "AB_Micro_TCP")
		{
			if (!ValidateStringLength(stringLength, SelectDataItem.Name, 1, 256))
			{
				(sender as System.Windows.Controls.TextBox).Text = "";
			}
		}
		else
		{
			switch (dataType)
			{
			case "文本变量8位字符集":
			case "文本变量16位字符集":
			case "字符串":
			case "宽字符串":
			{
				if (int.TryParse(stringLength, out var result))
				{
					int num = 256;
					if (result <= 0 || result >= num)
					{
						SYCMessageBox.Show($"长度格式错误，输入范围为1-{num - 1}的正整数，请重新输入！");
						(sender as System.Windows.Controls.TextBox).Text = "";
					}
				}
				else
				{
					SYCMessageBox.Show("字符长度格式错误，只能输入整数，请重新输入！");
					(sender as System.Windows.Controls.TextBox).Text = "1";
				}
				break;
			}
			default:
				if (!string.IsNullOrEmpty(stringLength))
				{
					SYCMessageBox.Show("抱歉，该数据类型无字符长度值，请检查！");
					(sender as System.Windows.Controls.TextBox).Text = "";
				}
				break;
			}
		}
		if (ProtocalName == "EtherNet/IP_CIP")
		{
			string text = SelectDataItem.Address?.Split(';').SingleOrDefault((string it) => it.Contains("字符长度"));
			if (text != null)
			{
				string[] array = text.Split(':');
				if (array != null && array.Length == 2)
				{
					array[1] = stringLength;
				}
				SelectDataItem.Address = SelectDataItem.Address.Replace(text, string.Join(":", array));
			}
		}
		if (ProtocalName == "EtherNet/IP_CIP")
		{
			string text2 = SelectDataItem.Address?.Split(';').SingleOrDefault((string it) => it.Contains("字符长度"));
			if (text2 != null)
			{
				string[] array2 = text2.Split(':');
				if (array2 != null && array2.Length == 2)
				{
					array2[1] = stringLength;
				}
				SelectDataItem.Address = SelectDataItem.Address.Replace(text2, string.Join(":", array2));
			}
		}
		falg_StringLength = 1;
	}

	public void PreviewGotKeyboardFocus_Zoom(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_Zoom = 0;
	}

	public void PreviewLostKeyboardFocus_Zoom(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (SelectDataItem == null || falg_Zoom != 0)
		{
			return;
		}
		StartEdited();
		if (!string.IsNullOrEmpty(SelectDataItem.Zoom))
		{
			if (ProtocolDataType.IsNmericalDataType(SelectDataItem.DataType))
			{
				if (!double.TryParse(SelectDataItem.Zoom, out var result))
				{
					SYCMessageBox.Show("缩放比格式不正确，请输入正确的浮点数！");
					(sender as System.Windows.Controls.TextBox).Text = "1";
				}
				if (result == 0.0)
				{
					SYCMessageBox.Show("【缩放比】不能为0！");
					(sender as System.Windows.Controls.TextBox).Text = "1";
				}
			}
			else
			{
				SYCMessageBox.Show("该变量不存在【缩放比】！");
				(sender as System.Windows.Controls.TextBox).Text = "";
			}
		}
		falg_Zoom = 1;
	}

	public void PreviewGotKeyboardFocus_Digit(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_Digit = 0;
	}

	public void PreviewLostKeyboardFocus_Digit(object sender, KeyboardFocusChangedEventArgs e)
	{
		StartEdited();
		if (SelectDataItem == null || string.IsNullOrEmpty(SelectDataItem.Digit))
		{
			return;
		}
		if (ProtocolDataType.IsNmericalDataType(SelectDataItem.DataType))
		{
			if (!uint.TryParse(SelectDataItem.Digit, out var result))
			{
				SYCMessageBox.Show("小数位数格式不正确，请输入正确的非负整数！");
				(sender as System.Windows.Controls.TextBox).Text = SelectDataItem.LastFormatDigit;
			}
			else
			{
				SelectDataItem.LastFormatDigit = result.ToString();
			}
		}
		else
		{
			SYCMessageBox.Show("该变量不存在【小数位数】！");
			(sender as System.Windows.Controls.TextBox).Text = "";
		}
	}

	public void PreviewLostKeyboardFocus_Rule(object sender, KeyboardFocusChangedEventArgs e)
	{
		StartEdited();
	}

	public void DataGridNumber_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Number
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Number descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Name
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Name descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridDescription_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Desc
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridDescription_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Desc descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.DataType
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.DataType descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridAddress_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Address
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridAddress_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Address descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridLength_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.StringLength
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridLength_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.StringLength descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridZoom_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Zoom
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridZoom_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Zoom descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridDigit_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Digit
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridDigit_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Digit descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridRule_Ascending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Rule
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	public void DataGridRule_Descending()
	{
		IOrderedEnumerable<DataItem> collection = from u in DataItems.ToList()
			orderby u.Rule descending
			select u;
		DataItems = new ObservableCollection<DataItem>(collection);
	}

	private void GetDataTypes(string argProtocalName, string argSupplier, string argModel)
	{
		if (argModel == "通用")
		{
			argModel = "*";
		}
		DataTypes = ProtocalManagementHelper.Instance.GetDataTypes(argProtocalName, argModel);
		if (DataTypes == null)
		{
			DataTypes = ProtocolDataType.Common;
		}
	}

	private void InitArrayInfo()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		scmsVariableArray array = nodeDbContext.scmsVariableArray.SingleOrDefault((scmsVariableArray l) => l.vArrayId == ArrayID);
		if (array != null)
		{
			scmsPLC scmsPLC2 = nodeDbContext.scmsPLC.SingleOrDefault((scmsPLC l) => l.pId == array.pId);
			if (scmsPLC2 != null)
			{
				Supplier = scmsPLC2.pSupplier;
				Model = scmsPLC2.pModel;
				PLCID = scmsPLC2.pId;
				ProtocalName = scmsPLC2.pProtocal;
				GetDataTypes(ProtocalName, Supplier, Model);
			}
			else
			{
				SYCMessageBox.Show("数据库信息出错，查找不到相应plc信息,请联系管理员！");
				SYCLog.Info("查找不到数据库协议下设备相应信息（scmsPLC表数据出错）！");
			}
		}
	}

	public void RefreshDataItems()
	{
		DataItems.Clear();
		_allDataItems.Clear();
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			List<scmsVariable> list = nodeDbContext.scmsVariable.Where((scmsVariable l) => l.vArrayId == ArrayID).ToList();
			if (list != null && list.Count > 0)
			{
				int num = 1;
				foreach (scmsVariable item in list.OrderBy((scmsVariable l) => l.vAddTime))
				{
					if (item.vDataType.Contains("符号") && !item.vDataType.EndsWith("整型"))
					{
						item.vDataType += "整型";
					}
					if (string.IsNullOrEmpty(item.vZoom))
					{
						item.vZoom = "";
					}
					if (string.IsNullOrEmpty(item.vDigit))
					{
						item.vDigit = "";
					}
					_allDataItems.Add(new DataItem
					{
						Number = num,
						ID = item.vId,
						Name = item.vName,
						LastName = item.vName,
						Desc = item.vDesc,
						DataType = item.vDataType,
						Address = item.vAddress,
						StringLength = item.vStringLength,
						Zoom = item.vZoom,
						Digit = item.vDigit,
						Rule = GetStringRule(item.vRule),
						Mode = GetModeToString(item.vMode),
						Interval = item.vInterval.ToString()
					});
					num++;
				}
			}
		}
		SetFilter();
	}

	private void AddDefaultDataItems()
	{
		if (DataItems != null)
		{
			string text = null;
			if (DataTypes != null)
			{
				text = DataTypes.FirstOrDefault();
			}
			int number = GetDataItemsMaxNO() + 1;
			DataItem dataItem = new DataItem
			{
				ID = Guid.NewGuid(),
				DataType = text,
				Number = number,
				Mode = ModeDescList.FirstOrDefault()?.Item2,
				Rule = GetRuleList(text)[0]
			};
			DataItems.Add(dataItem);
			UnsavedGuids.Add(dataItem.ID);
		}
	}

	public int GetDataItemsMaxNO()
	{
		if (DataItems == null)
		{
			return 0;
		}
		if (DataItems.Count == 0)
		{
			return 0;
		}
		return DataItems.Max((DataItem l) => l.Number);
	}

	public void DataGridCommitEdit()
	{
		if (DataGrid != null)
		{
			DataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void DoEvents()
	{
		DispatcherFrame dispatcherFrame = new DispatcherFrame();
		Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (DispatcherOperationCallback)((object f) =>
		{
			((DispatcherFrame)f).Continue = false;
			return (object)null;
		}), dispatcherFrame);
		Dispatcher.PushFrame(dispatcherFrame);
	}

	private void SendMessageToSystemVariableTab()
	{
		if (EventAggregator != null)
		{
			EventAggregator.Publish(new UpdateTabPages
			{
				Mark = "UpdateSystemVariable"
			});
		}
	}

	private void StopAnimation(Storyboard storyboard)
	{
		System.Windows.Application.Current.Dispatcher.Invoke(() =>
		{
			storyboard.Stop();
			AnimationVisibility = Visibility.Collapsed;
		});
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

	private bool IfEdited()
	{
		UIElement view = View;
		if (view == null)
		{
			return false;
		}
		return (((FrameworkElement)view).Parent as TabItem).Tag.ToString().EndsWith("*");
	}

	public static string GetModeToString(int mode)
	{
		return mode switch
		{
			0 => "只读", 
			2 => "只写", 
			_ => "读写", 
		};
	}

	public static int GetModeFromString(string modeDesc)
	{
		if (!(modeDesc == "只读"))
		{
			if (!(modeDesc == "只写"))
			{
				return 1;
			}
			return 2;
		}
		return 0;
	}

	public static int RoundUpInterval(int interval)
	{
		if (interval % 10 == 0)
		{
			return interval;
		}
		return interval / 10 * 10 + 10;
	}

	public static int GetIntRule(string rule)
	{
		return rule switch
		{
			"舍位取数" => 1, 
			"四舍五入" => 2, 
			"进位取数" => 3, 
			"读取时去除前后空白字符" => 4, 
			"读取时去除全部空白字符" => 5, 
			_ => 0, 
		};
	}

	public static string GetStringRule(int rule)
	{
		return rule switch
		{
			0 => "无", 
			1 => "舍位取数", 
			2 => "四舍五入", 
			3 => "进位取数", 
			4 => "读取时去除前后空白字符", 
			5 => "读取时去除全部空白字符", 
			_ => "", 
		};
	}
}
