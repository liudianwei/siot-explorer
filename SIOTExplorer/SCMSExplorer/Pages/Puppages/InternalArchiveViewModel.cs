using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using SYC.AuthManager;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class InternalArchiveViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private int shiftsCount;

	public string ResultArchiving;

	private string Expression;

	private Guid ArrayId;

	private List<string> ArrayVariables = new List<string>();

	private string DataType;

	private bool instantaneous;

	private bool cumulative;

	public bool HistoricalArchive
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HistoricalArchive");
			}
		}
	}

	public string RecordingFrequencyMinute
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("RecordingFrequencyMinute");
			}
		}
	}

	public string RecordingFrequencySecond
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("RecordingFrequencySecond");
			}
		}
	}

	public bool StatisticalArchive
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("EnableStatisticalArchive");
				OnPropertyChanged("StatisticalArchive");
			}
		}
	}

	public bool CanEditStatisticalArchive
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("EnableStatisticalArchive");
				OnPropertyChanged("CanEditStatisticalArchive");
			}
		}
	}

	public bool EnableStatisticalArchive
	{
		get
		{
			if (StatisticalArchive)
			{
				return CanEditStatisticalArchive;
			}
			return false;
		}
	}

	public bool Instantaneous
	{
		get
		{
			return instantaneous;
		}
		set
		{
			if (instantaneous != value)
			{
				instantaneous = value;
				OnPropertyChanged("Instantaneous");
				if (value)
				{
					CheckBoxContent = "平均";
				}
			}
		}
	}

	public bool Cumulative
	{
		get
		{
			return cumulative;
		}
		set
		{
			if (cumulative != value)
			{
				cumulative = value;
				OnPropertyChanged("Cumulative");
				if (value)
				{
					CheckBoxContent = "合计";
				}
			}
		}
	}

	public string RangeLowerLimit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("RangeLowerLimit");
			}
		}
	}

	public string RangeUpperLimit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("RangeUpperLimit");
			}
		}
	}

	public bool AverageOrSum
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AverageOrSum");
			}
		}
	}

	public bool Max
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Max");
			}
		}
	}

	public bool Min
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Min");
			}
		}
	}

	public string CheckBoxContent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CheckBoxContent");
			}
		}
	}

	public string TimeRange
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TimeRange");
			}
		}
	}

	public string NormalLowRang
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("NormalLowRang");
			}
		}
	}

	public string NormalHighRang
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("NormalHighRang");
			}
		}
	}

	public bool HourSystemVariable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HourSystemVariable");
			}
		}
	}

	public bool DaySystemVariable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DaySystemVariable");
			}
		}
	}

	public bool WeekSystemVariable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("WeekSystemVariable");
			}
		}
	}

	public bool MonthSystemVariable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("MonthSystemVariable");
			}
		}
	}

	public bool QuarterSystemVariable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("QuarterSystemVariable");
			}
		}
	}

	public bool YearSystemVariable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("YearSystemVariable");
			}
		}
	}

	public Visibility ShiftVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ShiftVisibility");
			}
		}
	}

	public bool IsShift
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsShift");
			}
		}
	}

	public bool Shift1
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift1");
			}
		}
	}

	public string Shift1Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Shift1Name");
			}
		}
	}

	public Visibility Shift1Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift1Visibility");
			}
		}
	}

	public bool Shift2
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift2");
			}
		}
	}

	public string Shift2Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Shift2Name");
			}
		}
	}

	public Visibility Shift2Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift2Visibility");
			}
		}
	}

	public bool Shift3
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift3");
			}
		}
	}

	public string Shift3Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Shift3Name");
			}
		}
	}

	public Visibility Shift3Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift3Visibility");
			}
		}
	}

	public bool Shift4
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift4");
			}
		}
	}

	public string Shift4Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Shift4Name");
			}
		}
	}

	public Visibility Shift4Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift4Visibility");
			}
		}
	}

	public bool Shift5
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift5");
			}
		}
	}

	public string Shift5Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Shift5Name");
			}
		}
	}

	public Visibility Shift5Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift5Visibility");
			}
		}
	}

	public bool Shift6
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift6");
			}
		}
	}

	public string Shift6Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Shift6Name");
			}
		}
	}

	public Visibility Shift6Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Shift6Visibility");
			}
		}
	}

	public void SaveAndCloseWindow()
	{
		if (HistoricalArchive)
		{
			if (!int.TryParse(RecordingFrequencyMinute, out var result) || result < 0)
			{
				SYCMessageBox.Show("历史归档记录频率分钟格式错误，只能输入正整数！");
				return;
			}
			if (!int.TryParse(RecordingFrequencySecond, out var result2) || result2 < 0 || result2 > 60)
			{
				SYCMessageBox.Show("历史归档记录频率秒格式错误，只能输入范围不大于60的正整数！");
				return;
			}
			if (result == 0 && result2 == 0)
			{
				SYCMessageBox.Show("历史归档记录频率不能为0！");
				return;
			}
		}
		int num = 1;
		string text = null;
		string text2 = null;
		int num2 = 1;
		int result3 = 5;
		string text3 = null;
		string text4 = null;
		if (StatisticalArchive)
		{
			if (!HistoricalArchive)
			{
				SYCMessageBox.Show("请先勾选历史归档！");
				return;
			}
			if (DataType == "二进制变量" || DataType == "日期" || DataType == "时间" || DataType == "日期时间" || DataType == "字符串" || DataType == "宽字符串" || DataType == "文本变量8位字符集" || DataType == "文本变量16位字符集" || DataType == "定时器")
			{
				StatisticalArchive = false;
				Instantaneous = true;
				RangeLowerLimit = "";
				RangeUpperLimit = "";
				AverageOrSum = true;
				HourSystemVariable = false;
				DaySystemVariable = false;
				WeekSystemVariable = false;
				MonthSystemVariable = false;
				QuarterSystemVariable = false;
				YearSystemVariable = false;
				IsShift = false;
				Shift1 = true;
				SYCMessageBox.Show("非数值类型不支持统计归档！");
				return;
			}
			List<string> list = new List<string>();
			if (list.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("公式中存在未配置统计归档的变量：");
				stringBuilder.Append($"【{list[0]}】");
				for (int i = 1; i < list.Count; i++)
				{
					stringBuilder.Append($"、【{list[i]}】");
				}
				stringBuilder.Append("，请先配置统计归档！");
				SYCMessageBox.Show(stringBuilder.ToString());
				return;
			}
			if (!Instantaneous && !Cumulative)
			{
				SYCMessageBox.Show("请选择一个统计类型！");
				return;
			}
			num = (Instantaneous ? 1 : 2);
			if (!string.IsNullOrEmpty(RangeLowerLimit) && !string.IsNullOrEmpty(RangeUpperLimit))
			{
				if (!double.TryParse(RangeLowerLimit, out var result4))
				{
					SYCMessageBox.Show("量程下限格式错误！");
					return;
				}
				text = result4.ToString();
				if (!double.TryParse(RangeUpperLimit, out result4))
				{
					SYCMessageBox.Show("量程上限格式错误！");
					return;
				}
				text2 = result4.ToString();
				if (double.Parse(text) >= double.Parse(text2))
				{
					SYCMessageBox.Show("量程下限必须小于上限，请重新输入！");
					return;
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(RangeLowerLimit) && string.IsNullOrEmpty(RangeUpperLimit))
				{
					SYCMessageBox.Show("请输入量程上限！");
					return;
				}
				if (string.IsNullOrEmpty(RangeLowerLimit) && !string.IsNullOrEmpty(RangeUpperLimit))
				{
					SYCMessageBox.Show("请输入量程下限！");
					return;
				}
			}
			if (!AverageOrSum && !Max && !Min)
			{
				SYCMessageBox.Show("请选择一个统计维度！");
				return;
			}
			if (AverageOrSum)
			{
				num2 = num;
			}
			else if (Max)
			{
				num2 = 3;
			}
			else
			{
				num2 = 4;
			}
			if (string.IsNullOrEmpty(TimeRange))
			{
				SYCMessageBox.Show("请输入误差时间范围！");
				return;
			}
			if (!int.TryParse(TimeRange, out result3) || result3 < 0)
			{
				SYCMessageBox.Show("请正确输入误差时间范围，输入一个不小于0的整数！");
				return;
			}
			if (!string.IsNullOrEmpty(NormalLowRang) && !string.IsNullOrEmpty(NormalHighRang))
			{
				if (!double.TryParse(NormalLowRang, out var result5))
				{
					SYCMessageBox.Show("正常数据范围下限格式错误！");
					return;
				}
				text3 = result5.ToString();
				if (!double.TryParse(NormalHighRang, out result5))
				{
					SYCMessageBox.Show("正常数据范围上限格式错误！");
					return;
				}
				text4 = result5.ToString();
				if (double.Parse(text3) >= double.Parse(text4))
				{
					SYCMessageBox.Show("正常数据范围下限必须小于上限，请重新输入！");
					return;
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(NormalLowRang) && string.IsNullOrEmpty(NormalHighRang))
				{
					SYCMessageBox.Show("请输入正常数据范围上限！");
					return;
				}
				if (string.IsNullOrEmpty(NormalLowRang) && !string.IsNullOrEmpty(NormalHighRang))
				{
					SYCMessageBox.Show("请输入正常数据范围下限！");
					return;
				}
			}
			if (IsShift)
			{
				if (!StatisticalArchive)
				{
					SYCMessageBox.Show("请先勾选配置统计归档！");
					return;
				}
				if (Shift1)
				{
					if (shiftsCount < 1)
					{
						SYCMessageBox.Show("请选择班次！");
						return;
					}
				}
				else if (Shift2)
				{
					if (shiftsCount < 2)
					{
						SYCMessageBox.Show("请选择班次！");
						return;
					}
				}
				else if (Shift3)
				{
					if (shiftsCount < 3)
					{
						SYCMessageBox.Show("请选择班次！");
						return;
					}
				}
				else if (Shift4)
				{
					if (shiftsCount < 4)
					{
						SYCMessageBox.Show("请选择班次！");
						return;
					}
				}
				else if (Shift5)
				{
					if (shiftsCount < 5)
					{
						SYCMessageBox.Show("请选择班次！");
						return;
					}
				}
				else
				{
					if (!Shift6)
					{
						SYCMessageBox.Show("请选择班次！");
						return;
					}
					if (shiftsCount < 6)
					{
						SYCMessageBox.Show("请选择班次！");
						return;
					}
				}
			}
		}
		if (HistoricalArchive && !StatisticalArchive)
		{
			ResultArchiving = "历史归档";
		}
		else if (!HistoricalArchive && StatisticalArchive)
		{
			ResultArchiving = "统计归档";
		}
		else if (HistoricalArchive && StatisticalArchive)
		{
			ResultArchiving = "历史归档、统计归档";
		}
		else
		{
			ResultArchiving = "无";
		}
		RequestClose(true);
	}

	public void InitArchive()
	{
		if (AuthorizationHelper.CheckModuleAuthorization(AuthorizationRequiredModelKey.ScheduleManage.ToString()))
		{
			ShiftVisibility = Visibility.Visible;
		}
		else
		{
			ShiftVisibility = Visibility.Collapsed;
		}
	}

	public void AddHistoryMinute()
	{
		if (!int.TryParse(RecordingFrequencyMinute, out var result))
		{
			RecordingFrequencyMinute = "1";
		}
		else
		{
			RecordingFrequencyMinute = (result + 1).ToString();
		}
	}

	public void ReduceHistoryMinute()
	{
		if (!int.TryParse(RecordingFrequencyMinute, out var result))
		{
			RecordingFrequencyMinute = "0";
		}
		else if (result > 0)
		{
			RecordingFrequencyMinute = (result - 1).ToString();
		}
	}

	public void AddHistorySecond()
	{
		if (!int.TryParse(RecordingFrequencySecond, out var result))
		{
			RecordingFrequencySecond = "1";
		}
		else if (result == 59)
		{
			if (!int.TryParse(RecordingFrequencyMinute, out var result2))
			{
				RecordingFrequencyMinute = "1";
			}
			else
			{
				RecordingFrequencyMinute = (result2 + 1).ToString();
			}
			RecordingFrequencySecond = "0";
		}
		else
		{
			RecordingFrequencySecond = (result + 1).ToString();
		}
	}

	public void ReduceHistorySecond()
	{
		if (!int.TryParse(RecordingFrequencySecond, out var result))
		{
			RecordingFrequencySecond = "0";
		}
		else if (result > 0)
		{
			RecordingFrequencySecond = (result - 1).ToString();
		}
	}

	public void AddRangeMinute()
	{
		if (!int.TryParse(TimeRange, out var result))
		{
			TimeRange = "1";
		}
		else
		{
			TimeRange = (result + 1).ToString();
		}
	}

	public void ReduceRangeMinute()
	{
		if (!int.TryParse(TimeRange, out var result))
		{
			TimeRange = "0";
		}
		else if (result > 0)
		{
			TimeRange = (result - 1).ToString();
		}
	}

	public InternalArchiveViewModel()
	{
		RecordingFrequencyMinute = "1";
		RecordingFrequencySecond = "0";
		CanEditStatisticalArchive = true;
		Shift1Visibility = Visibility.Collapsed;
		Shift2Visibility = Visibility.Collapsed;
		Shift3Visibility = Visibility.Collapsed;
		Shift4Visibility = Visibility.Collapsed;
		Shift5Visibility = Visibility.Collapsed;
		Shift6Visibility = Visibility.Collapsed;
	}
}
