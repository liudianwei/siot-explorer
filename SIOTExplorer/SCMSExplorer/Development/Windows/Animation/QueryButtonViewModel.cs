using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Quartz;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class QueryButtonViewModel : AutoScreen
{
	public class ExecuteType
	{
		public int Type { get; set; }

		public string Name { get; set; }
	}

	public class TriggerType
	{
		public int Type { get; set; }

		public string Name { get; set; }
	}

	private new Window MainWindow;

	private ListBox ColorAreaTypeListBox;

	private ListBox StrokeTypeListBox;

	private ListBox ColorTypeListBox;

	private QueryButton DemoControl;

	private QueryButton ParaQueryButton;

	private ImageSource PassImage;

	private ImageSource FailImage;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private bool IsTextChanged;

	public int CurrentExecuteType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CurrentExecuteType");
			}
		}
	}

	public List<ExecuteType> ExecuteTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ExecuteTypeList");
			}
		}
	}

	public bool IsManualTrigger
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsManualTrigger");
			}
		}
	}

	public bool IsTimedTrigger
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsTimedTrigger");
			}
		}
	}

	public string TimedMinute
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TimedMinute");
			}
		}
	}

	public string TimedHour
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TimedHour");
			}
		}
	}

	public string TimedDay
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TimedDay");
			}
		}
	}

	public string TimedMonth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TimedMonth");
			}
		}
	}

	public string TimedWeek
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TimedWeek");
			}
		}
	}

	public ImageSource TimedMinuteImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TimedMinuteImageSource");
			}
		}
	}

	public ImageSource TimedHourImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TimedHourImageSource");
			}
		}
	}

	public ImageSource TimedDayImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TimedDayImageSource");
			}
		}
	}

	public ImageSource TimedMonthImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TimedMonthImageSource");
			}
		}
	}

	public ImageSource TimedWeekImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TimedWeekImageSource");
			}
		}
	}

	public string CurrentTimedMinute
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentTimedMinute");
			}
		}
	}

	public Dictionary<string, string> DicTimedMinute
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DicTimedMinute");
			}
		}
	}

	public string CurrentTimedHour
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentTimedHour");
			}
		}
	}

	public Dictionary<string, string> DicTimedHour
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DicTimedHour");
			}
		}
	}

	public string CurrentTimedDay
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentTimedDay");
			}
		}
	}

	public Dictionary<string, string> DicTimedDay
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DicTimedDay");
			}
		}
	}

	public string CurrentTimedMonth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentTimedMonth");
			}
		}
	}

	public Dictionary<string, string> DicTimedMonth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DicTimedMonth");
			}
		}
	}

	public string CurrentTimedWeek
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentTimedWeek");
			}
		}
	}

	public Dictionary<string, string> DicTimedWeek
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DicTimedWeek");
			}
		}
	}

	public bool IsExpressionTrigger
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsExpressionTrigger");
			}
		}
	}

	public int CurrentTriggerType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CurrentTriggerType");
			}
		}
	}

	public List<TriggerType> TriggerTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TriggerTypeList");
			}
		}
	}

	public string Expression
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Expression");
			}
		}
	}

	public ObservableCollection<ColorAreaType> ColorAreaTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ColorAreaTypeList");
			}
		}
	}

	public ObservableCollection<StrokeType> StrokeTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("StrokeTypeList");
			}
		}
	}

	public ObservableCollection<ColorType> ColorTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ColorTypeList");
			}
		}
	}

	public int AllColorAreaType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllColorAreaType");
			}
		}
	}

	public int AllStrokeType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllStrokeType");
			}
		}
	}

	public double AllCornerRadius
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("AllCornerRadius");
			}
		}
	}

	public double AllBorderThickness
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("AllBorderThickness");
			}
		}
	}

	public int AllColorType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllColorType");
			}
		}
	}

	public Brush AllForeground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllForeground");
			}
		}
	}

	public Brush AllBackground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllBackground");
			}
		}
	}

	public Brush AllBorder
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllBorder");
			}
		}
	}

	public string ElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ElementName");
			}
		}
	}

	public QueryButtonViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, QueryButton argQueryButton)
	{
		CurrentExecuteType = 1;
		IsManualTrigger = true;
		PassImage = new BitmapImage(new Uri("/Image/Animation/Pass.png", UriKind.Relative));
		FailImage = new BitmapImage(new Uri("/Image/Animation/Fail.png", UriKind.Relative));
		CurrentTimedMinute = "*";
		CurrentTimedHour = "*";
		CurrentTimedDay = "*";
		CurrentTimedMonth = "*";
		CurrentTimedWeek = "*";
		CurrentTriggerType = 1;
		AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
		AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF999999"));
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ElementName = argElementName;
		TimedMinuteImageSource = PassImage;
		TimedHourImageSource = PassImage;
		TimedDayImageSource = PassImage;
		TimedMonthImageSource = PassImage;
		TimedWeekImageSource = PassImage;
		RefreshExecuteTypeList();
		RefreshTimedMinute();
		RefreshTimedHour();
		RefreshTimedDay();
		RefreshTimedMonth();
		RefreshTimedWeek();
		RefreshTriggerTypeList();
		InitColorAreaTypeList();
		InitStrokeTypeList();
		InitColorTypeList();
		ParaQueryButton = argQueryButton;
	}

	~QueryButtonViewModel()
	{
	}

	public void Grid_Loaded(object sender, RoutedEventArgs e)
	{
		if (LoadConfigure())
		{
			InitDemo(ParaQueryButton);
		}
	}

	public bool LoadConfigure()
	{
		bool result = false;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			QueryButtonItem queryButtonItem = currentDesignerViewModel.QueryButtonList.SingleOrDefault((QueryButtonItem l) => l.ElementName == ElementName);
			if (queryButtonItem != null)
			{
				result = true;
				CurrentExecuteType = queryButtonItem.ExecuteType;
				TimedMinute = queryButtonItem.TimedMinute;
				TimedHour = queryButtonItem.TimedHour;
				TimedDay = queryButtonItem.TimedDay;
				TimedMonth = queryButtonItem.TimedMonth;
				TimedWeek = queryButtonItem.TimedWeek;
				CurrentTriggerType = queryButtonItem.ExpressionTriggerType;
				Expression = queryButtonItem.Expression;
			}
		}
		return result;
	}

	private void RefreshExecuteTypeList()
	{
		List<ExecuteType> list = new List<ExecuteType>();
		list.Add(new ExecuteType
		{
			Type = 1,
			Name = "手动触发"
		});
		list.Add(new ExecuteType
		{
			Type = 2,
			Name = "定时触发"
		});
		list.Add(new ExecuteType
		{
			Type = 3,
			Name = "定时触发（可手动触发）"
		});
		ExecuteTypeList = list;
	}

	public void ExecuteTypeSelectionChanged()
	{
		IsManualTrigger = false;
		IsTimedTrigger = false;
		IsExpressionTrigger = false;
		switch (CurrentExecuteType)
		{
		case 1:
			IsManualTrigger = true;
			break;
		case 2:
		case 3:
			IsTimedTrigger = true;
			break;
		}
	}

	private bool IsValidCronExpression(string argInput)
	{
		try
		{
			new CronExpression(argInput);
		}
		catch (FormatException)
		{
			return false;
		}
		return true;
	}

	private void RefreshTimedMinute()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("自定义", "*");
		for (int i = 0; i < 60; i++)
		{
			dictionary.Add($":{i.ToString().PadLeft(2, '0')}({i})", i.ToString());
		}
		DicTimedMinute = dictionary;
	}

	private bool IsTimedMinutePass(string argInput)
	{
		if (argInput == "*" || Regex.IsMatch(argInput, "^([0-5]?\\d)$"))
		{
			return true;
		}
		if (argInput.Contains(","))
		{
			string[] array = argInput.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (!Regex.IsMatch(array[i], "^([0-5]?\\d)$"))
				{
					return false;
				}
			}
			return true;
		}
		if (argInput.Contains("-") && Regex.IsMatch(argInput, "^([0-5]?\\d)-([0-5]?\\d)$"))
		{
			string[] array2 = argInput.Split('-');
			if (array2.Length != 2)
			{
				return false;
			}
			int result = 0;
			int result2 = 0;
			if (int.TryParse(array2[0], out result) && int.TryParse(array2[1], out result2) && result2 >= result)
			{
				return true;
			}
			return false;
		}
		if (argInput.Contains("/") && (Regex.IsMatch(argInput, "^([0-5]?\\d)/([0-5]?\\d)$") || Regex.IsMatch(argInput, "^[*]/([0-5]?\\d)$")))
		{
			return true;
		}
		return false;
	}

	public void TimedMinuteTextChanged(object sender, TextChangedEventArgs e)
	{
		IsTextChanged = true;
		if (sender is TextBox textBox)
		{
			string text = textBox.Text.Trim();
			string argInput = $"* {text} * * * ? *";
			if (IsValidCronExpression(argInput))
			{
				TimedMinuteImageSource = PassImage;
				if (DicTimedMinute.ContainsValue(text))
				{
					CurrentTimedMinute = text;
				}
				else
				{
					CurrentTimedMinute = "*";
				}
			}
			else
			{
				TimedMinuteImageSource = FailImage;
				CurrentTimedMinute = "*";
			}
		}
		IsTextChanged = false;
	}

	public void TimedMinuteSelectionChanged()
	{
		if (!IsTextChanged)
		{
			if (DicTimedMinute.ContainsValue(CurrentTimedMinute))
			{
				TimedMinute = CurrentTimedMinute;
			}
			else
			{
				TimedMinute = "*";
			}
		}
	}

	private void RefreshTimedHour()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("自定义", "*");
		dictionary.Add("每1小时(*/1)", "*/1");
		dictionary.Add("每2小时(*/2)", "*/2");
		dictionary.Add("每6小时(*/6)", "*/6");
		dictionary.Add("每12小时(*/12)", "*/12");
		for (int i = 0; i < 24; i++)
		{
			dictionary.Add($":{i.ToString().PadLeft(2, '0')}({i})", i.ToString());
		}
		DicTimedHour = dictionary;
	}

	private bool IsTimedHourPass(string argInput)
	{
		if (argInput == "*" || Regex.IsMatch(argInput, "^(20|21|22|23|[0-1]?\\d)$"))
		{
			return true;
		}
		if (argInput.Contains(","))
		{
			string[] array = argInput.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (!Regex.IsMatch(array[i], "^(20|21|22|23|[0-1]?\\d)$"))
				{
					return false;
				}
			}
			return true;
		}
		if (argInput.Contains("-") && Regex.IsMatch(argInput, "^(20|21|22|23|[0-1]?\\d)-(20|21|22|23|[0-1]?\\d)$"))
		{
			string[] array2 = argInput.Split('-');
			if (array2.Length != 2)
			{
				return false;
			}
			int result = 0;
			int result2 = 0;
			if (int.TryParse(array2[0], out result) && int.TryParse(array2[1], out result2) && result2 >= result)
			{
				return true;
			}
			return false;
		}
		if (argInput.Contains("/") && (Regex.IsMatch(argInput, "^(20|21|22|23|[0-1]?\\d)/(20|21|22|23|[0-1]?\\d)$") || Regex.IsMatch(argInput, "^[*]/(20|21|22|23|[0-1]?\\d)$")))
		{
			return true;
		}
		return false;
	}

	public void TimedHourTextChanged(object sender, TextChangedEventArgs e)
	{
		IsTextChanged = true;
		if (sender is TextBox textBox)
		{
			string text = textBox.Text.Trim();
			string argInput = $"* * {text} * * ? *";
			if (IsValidCronExpression(argInput))
			{
				TimedHourImageSource = PassImage;
				if (DicTimedHour.ContainsValue(text))
				{
					CurrentTimedHour = text;
				}
				else
				{
					CurrentTimedHour = "*";
				}
			}
			else
			{
				TimedHourImageSource = FailImage;
				CurrentTimedHour = "*";
			}
		}
		IsTextChanged = false;
	}

	public void TimedHourSelectionChanged()
	{
		if (!IsTextChanged)
		{
			if (DicTimedHour.ContainsValue(CurrentTimedHour))
			{
				TimedHour = CurrentTimedHour;
			}
			else
			{
				TimedHour = "*";
			}
		}
	}

	private void RefreshTimedDay()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("自定义", "*");
		dictionary.Add("缺省(?)", "?");
		dictionary.Add("每1天(*/1)", "*/1");
		dictionary.Add("每2天(*/2)", "*/2");
		dictionary.Add("每月的1号和15号(1,15)", "1,15");
		dictionary.Add("每月的最后一天(L)", "L");
		for (int i = 1; i < 32; i++)
		{
			dictionary.Add(string.Format(":{0}号({0})", i), i.ToString());
		}
		DicTimedDay = dictionary;
	}

	private bool IsTimedDayPass(string argInput)
	{
		if (argInput == "*" || Regex.IsMatch(argInput, "^(30|31|[0-2]?\\d)$"))
		{
			return true;
		}
		if (argInput.Contains(","))
		{
			string[] array = argInput.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (!Regex.IsMatch(array[i], "^(30|31|[0-2]?\\d)$"))
				{
					return false;
				}
			}
			return true;
		}
		if (argInput.Contains("-") && Regex.IsMatch(argInput, "^(30|31|[0-2]?\\d)-(30|31|[0-2]?\\d)$"))
		{
			string[] array2 = argInput.Split('-');
			if (array2.Length != 2)
			{
				return false;
			}
			int result = 0;
			int result2 = 0;
			if (int.TryParse(array2[0], out result) && int.TryParse(array2[1], out result2) && result2 >= result)
			{
				return true;
			}
			return false;
		}
		if (argInput.Contains("/") && (Regex.IsMatch(argInput, "^(30|31|[0-2]?\\d)/(30|31|[0-2]?\\d)$") || Regex.IsMatch(argInput, "^[*]/(30|31|[0-2]?\\d)$")))
		{
			return true;
		}
		return false;
	}

	public void TimedDayTextChanged(object sender, TextChangedEventArgs e)
	{
		IsTextChanged = true;
		if (sender is TextBox textBox)
		{
			string text = textBox.Text.Trim();
			if (text == "？")
			{
				TimedDay = "?";
				return;
			}
			string argInput = $"* * * {text} * ? *";
			if (text == "?")
			{
				argInput = $"* * * {text} * * *";
			}
			if (IsValidCronExpression(argInput))
			{
				TimedDayImageSource = PassImage;
				if (DicTimedDay.ContainsValue(text))
				{
					CurrentTimedDay = text;
				}
				else
				{
					CurrentTimedDay = "*";
				}
			}
			else
			{
				TimedDayImageSource = FailImage;
				CurrentTimedDay = "*";
			}
		}
		if (CurrentTimedDay != "?")
		{
			TimedWeek = "?";
		}
		else if (CurrentTimedWeek == "?")
		{
			TimedWeek = "*";
		}
		IsTextChanged = false;
	}

	public void TimedDaySelectionChanged()
	{
		if (!IsTextChanged)
		{
			if (DicTimedDay.ContainsValue(CurrentTimedDay))
			{
				TimedDay = CurrentTimedDay;
			}
			else
			{
				TimedDay = "*";
			}
		}
	}

	private void RefreshTimedMonth()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("自定义", "*");
		dictionary.Add("每1月(*/1)", "*/1");
		dictionary.Add("每2月(*/2)", "*/2");
		dictionary.Add("每3月(*/3)", "*/3");
		dictionary.Add("每年的1月和6月(1,6)", "1,6");
		dictionary.Add("一月(1)", "1");
		dictionary.Add("二月(2)", "2");
		dictionary.Add("三月(3)", "3");
		dictionary.Add("四月(4)", "4");
		dictionary.Add("五月(5)", "5");
		dictionary.Add("六月(6)", "6");
		dictionary.Add("七月(7)", "7");
		dictionary.Add("八月(8)", "8");
		dictionary.Add("九月(9)", "9");
		dictionary.Add("十月(10)", "10");
		dictionary.Add("十一月(11)", "11");
		dictionary.Add("十二月(12)", "12");
		DicTimedMonth = dictionary;
	}

	public void TimedMonthTextChanged(object sender, TextChangedEventArgs e)
	{
		IsTextChanged = true;
		if (sender is TextBox textBox)
		{
			string text = textBox.Text.Trim();
			string argInput = $"* * * * {text} ? *";
			if (IsValidCronExpression(argInput))
			{
				TimedMonthImageSource = PassImage;
				if (DicTimedMonth.ContainsValue(text))
				{
					CurrentTimedMonth = text;
				}
				else
				{
					CurrentTimedMonth = "*";
				}
			}
			else
			{
				TimedMonthImageSource = FailImage;
				CurrentTimedMonth = "*";
			}
		}
		IsTextChanged = false;
	}

	public void TimedMonthSelectionChanged()
	{
		if (!IsTextChanged)
		{
			if (DicTimedMonth.ContainsValue(CurrentTimedMonth))
			{
				TimedMonth = CurrentTimedMonth;
			}
			else
			{
				TimedMonth = "*";
			}
		}
	}

	private void RefreshTimedWeek()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("自定义", "*");
		dictionary.Add("缺省(?)", "?");
		dictionary.Add("一周的任意天(*/1)", "*/1");
		dictionary.Add("每个工作日(2-6)", "2-6");
		dictionary.Add("每个休息日(1,7)", "1,7");
		dictionary.Add("星期日(1)", "1");
		dictionary.Add("星期一(2)", "2");
		dictionary.Add("星期二(3)", "3");
		dictionary.Add("星期三(4)", "4");
		dictionary.Add("星期四(5)", "5");
		dictionary.Add("星期五(6)", "6");
		dictionary.Add("星期六(7)", "7");
		DicTimedWeek = dictionary;
	}

	public void TimedWeekTextChanged(object sender, TextChangedEventArgs e)
	{
		IsTextChanged = true;
		if (sender is TextBox textBox)
		{
			string text = textBox.Text.Trim();
			if (text == "？")
			{
				TimedWeek = "?";
				return;
			}
			string argInput = $"* * * {text} * ? *";
			if (text == "?")
			{
				argInput = $"* * * {text} * * *";
			}
			if (IsValidCronExpression(argInput))
			{
				int result = 0;
				if (int.TryParse(text, out result) && (result < 1 || result > 7))
				{
					TimedWeekImageSource = FailImage;
					CurrentTimedWeek = "*";
				}
				else
				{
					TimedWeekImageSource = PassImage;
					if (DicTimedWeek.ContainsValue(text))
					{
						CurrentTimedWeek = text;
					}
					else
					{
						CurrentTimedWeek = "*";
					}
				}
			}
			else
			{
				TimedWeekImageSource = FailImage;
				CurrentTimedWeek = "*";
			}
		}
		if (CurrentTimedWeek != "?")
		{
			TimedDay = "?";
		}
		else if (CurrentTimedDay == "?")
		{
			TimedDay = "*";
		}
		IsTextChanged = false;
	}

	public void TimedWeekSelectionChanged()
	{
		if (!IsTextChanged)
		{
			if (DicTimedWeek.ContainsValue(CurrentTimedWeek))
			{
				TimedWeek = CurrentTimedWeek;
			}
			else
			{
				TimedWeek = "*";
			}
		}
	}

	private void RefreshTriggerTypeList()
	{
		List<TriggerType> list = new List<TriggerType>();
		list.Add(new TriggerType
		{
			Type = 1,
			Name = "结果变真时"
		});
		list.Add(new TriggerType
		{
			Type = 2,
			Name = "结果变假时"
		});
		list.Add(new TriggerType
		{
			Type = 3,
			Name = "结果变化时"
		});
		TriggerTypeList = list;
	}

	private void InitDemo(QueryButton argButton)
	{
		if (argButton != null)
		{
			if (argButton.Foreground != null)
			{
				AllForeground = argButton.Foreground;
			}
			if (argButton.Background != null)
			{
				AllBackground = argButton.Background;
			}
			if (argButton.BorderBrush != null)
			{
				AllBorder = argButton.BorderBrush;
			}
			AllCornerRadius = argButton.CornerRadius.TopLeft;
			AllBorderThickness = argButton.BorderThickness.Left;
		}
	}

	public void DemoControl_Loaded(object sender, RoutedEventArgs e)
	{
		DemoControl = sender as QueryButton;
		RefreshDemoControl();
	}

	public void RefreshDemoControl()
	{
		if (DemoControl == null)
		{
			return;
		}
		try
		{
			DemoControl.CornerRadius = new CornerRadius(AllCornerRadius);
			DemoControl.BorderThickness = new Thickness(AllBorderThickness);
			if (AllColorAreaType == 1)
			{
				AllBackground = AllBorder;
				AllForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
			}
			else if (AllColorAreaType == 2)
			{
				AllForeground = AllBorder;
				AllBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
			}
			if (AllForeground != null)
			{
				DemoControl.Foreground = AllForeground;
			}
			if (AllBackground != null)
			{
				DemoControl.Background = AllBackground;
			}
			if (AllBorder != null)
			{
				DemoControl.BorderBrush = AllBorder;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("设置示例控件样式失败", exception);
		}
	}

	public void InitColorAreaTypeList()
	{
		ColorAreaTypeList = new ObservableCollection<ColorAreaType>();
		ColorAreaTypeList.Add(new ColorAreaType
		{
			NO = 1,
			ColorAreaText = "背景"
		});
		ColorAreaTypeList.Add(new ColorAreaType
		{
			NO = 2,
			ColorAreaText = "边线"
		});
	}

	public void ColorAreaTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorAreaTypeListBox = sender as ListBox;
		RefreshColorAreaTypeList();
	}

	public void SetColorAreaType(int argColorAreaType)
	{
		if (ColorAreaTypeList != null)
		{
			ColorAreaType colorAreaType = ColorAreaTypeList.SingleOrDefault((ColorAreaType l) => l.NO == argColorAreaType);
			if (colorAreaType != null)
			{
				AllColorAreaType = colorAreaType.NO;
			}
		}
		RefreshColorAreaTypeList();
	}

	public void RefreshColorAreaTypeList()
	{
		try
		{
			if (ColorAreaTypeList == null)
			{
				return;
			}
			foreach (ColorAreaType colorAreaType in ColorAreaTypeList)
			{
				if (colorAreaType.NO == AllColorAreaType)
				{
					colorAreaType.IsSelected = true;
				}
				else
				{
					colorAreaType.IsSelected = false;
				}
			}
			if (ColorAreaTypeListBox != null)
			{
				ColorAreaTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮颜色范围选中列表失败", exception);
		}
	}

	public void ColorAreaTypeChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorAreaType dataContext })
		{
			AllColorAreaType = dataContext.NO;
			RefreshDemoControl();
		}
	}

	public void InitStrokeTypeList()
	{
		StrokeTypeList = new ObservableCollection<StrokeType>();
		StrokeTypeList.Add(new StrokeType
		{
			NO = 1,
			StrokeText = "直角",
			CornerRadius = 0.0,
			BorderThickness = 2.0
		});
		StrokeTypeList.Add(new StrokeType
		{
			NO = 2,
			StrokeText = "圆角",
			CornerRadius = 4.0,
			BorderThickness = 2.0
		});
		StrokeTypeList.Add(new StrokeType
		{
			NO = 3,
			StrokeText = "胶囊",
			CornerRadius = 10.0,
			BorderThickness = 2.0
		});
	}

	public void StrokeTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		StrokeTypeListBox = sender as ListBox;
		RefreshStrokeTypeList();
	}

	public void RefreshStrokeTypeList()
	{
		try
		{
			if (StrokeTypeList == null)
			{
				return;
			}
			foreach (StrokeType strokeType in StrokeTypeList)
			{
				if (strokeType.NO == AllStrokeType)
				{
					strokeType.IsSelected = true;
				}
				else
				{
					strokeType.IsSelected = false;
				}
			}
			if (StrokeTypeListBox != null)
			{
				StrokeTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮边框选中列表失败", exception);
		}
	}

	public void SetStrokeType(double argCornerRadius, double argBorderThickness)
	{
		if (StrokeTypeList != null)
		{
			StrokeType strokeType = StrokeTypeList.SingleOrDefault((StrokeType l) => l.CornerRadius == argCornerRadius);
			if (strokeType != null)
			{
				AllStrokeType = strokeType.NO;
				AllCornerRadius = strokeType.CornerRadius;
				AllBorderThickness = strokeType.BorderThickness;
			}
		}
		RefreshStrokeTypeList();
	}

	public void StrokeTypeChecked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: StrokeType dataContext })
		{
			AllStrokeType = dataContext.NO;
			AllCornerRadius = dataContext.CornerRadius;
			AllBorderThickness = dataContext.BorderThickness;
			RefreshDemoControl();
		}
	}

	public void InitColorTypeList()
	{
		ColorTypeList = new ObservableCollection<ColorType>();
		ColorTypeList.Add(new ColorType
		{
			NO = 1,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4270E4"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 2,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4BBF0B"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 3,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FFFFA12E"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 4,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF4ABFCD"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 5,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FFE5004F"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 6,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF3E3E3E"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 7,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF7E92A2"
		});
		ColorTypeList.Add(new ColorType
		{
			NO = 8,
			Foreground = "#FFFFFF",
			Background = "#FFFFFF",
			Border = "#FF999999"
		});
	}

	public void SetColor(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { DataContext: ColorType dataContext })
		{
			AllColorType = dataContext.NO;
			AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dataContext.Border));
			RefreshDemoControl();
		}
	}

	public void ColorTypeListBox_Loaded(object sender, RoutedEventArgs e)
	{
		ColorTypeListBox = sender as ListBox;
		RefreshColorTypeList();
	}

	public void SetColorType(string argForeground, string argBackground, string argBorder)
	{
		if (ColorTypeList != null)
		{
			ColorType colorType = ColorTypeList.SingleOrDefault((ColorType l) => l.Border == argBorder);
			if (colorType != null)
			{
				AllColorType = colorType.NO;
				AllBorder = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorType.Border));
			}
		}
		RefreshColorTypeList();
	}

	public void RefreshColorTypeList()
	{
		try
		{
			if (ColorTypeList == null)
			{
				return;
			}
			foreach (ColorType colorType in ColorTypeList)
			{
				if (colorType.NO == AllColorType)
				{
					colorType.IsSelected = true;
				}
				else
				{
					colorType.IsSelected = false;
				}
			}
			if (ColorTypeListBox != null)
			{
				ColorTypeListBox.Items.Refresh();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新普通按钮颜色选中列表失败", exception);
		}
	}

	public void Confirm()
	{
		if (CurrentExecuteType == 2 || CurrentExecuteType == 3)
		{
			string argInput = $"* {TimedMinute} {TimedHour} {TimedDay} {TimedMonth} {TimedWeek} *";
			if (!IsValidCronExpression(argInput))
			{
				SYCMessageBox.Show("定时触发配置参数有误！");
				return;
			}
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			QueryButtonItem queryButtonItem = currentDesignerViewModel.QueryButtonList.SingleOrDefault((QueryButtonItem l) => l.ElementName == ElementName);
			if (queryButtonItem == null)
			{
				queryButtonItem = new QueryButtonItem
				{
					ID = Guid.NewGuid().ToString(),
					ElementName = ElementName,
					ExecuteType = CurrentExecuteType,
					TimedMinute = TimedMinute,
					TimedHour = TimedHour,
					TimedDay = TimedDay,
					TimedMonth = TimedMonth,
					TimedWeek = TimedWeek,
					ExpressionTriggerType = CurrentTriggerType,
					Expression = Expression
				};
				currentDesignerViewModel.QueryButtonList.Add(queryButtonItem);
			}
			else
			{
				queryButtonItem.ExecuteType = CurrentExecuteType;
				queryButtonItem.TimedMinute = TimedMinute;
				queryButtonItem.TimedHour = TimedHour;
				queryButtonItem.TimedDay = TimedDay;
				queryButtonItem.TimedMonth = TimedMonth;
				queryButtonItem.TimedWeek = TimedWeek;
				queryButtonItem.ExpressionTriggerType = CurrentTriggerType;
				queryButtonItem.Expression = Expression;
			}
		}
		RequestClose(true);
	}
}
