using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BaseDataBase;
using SCMSExplorerData;
using SYC.Common;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation.Alarm;

public class AlarmControlViewModel : AutoScreen
{
	public class AlarmFormatInfo : BaseNotifyPropertyChanged
	{
		private bool m_isChecked;

		public int NO
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("NO");
				}
			}
		}

		public string FormatItem
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("FormatItem");
				}
			}
		}

		public bool IsChecked
		{
			get
			{
				return m_isChecked;
			}
			set
			{
				if (m_isChecked != value)
				{
					m_isChecked = value;
					OnPropertyChanged("IsChecked");
				}
			}
		}
	}

	private new Window MainWindow;

	private string m_alarmFormat;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	public AlarmFormatInfo CurrentAlarmFormat
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentAlarmFormat");
			}
		}
	}

	public List<AlarmFormatInfo> AlarmFormatList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AlarmFormatList");
			}
		}
	}

	public string GroupID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("GroupID");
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

	public bool IsAlarmDataGridHeadersVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsAlarmDataGridHeadersVisibility");
			}
		}
	}

	public bool IsAlarmAmountVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsAlarmAmountVisibility");
			}
		}
	}

	public bool IsOrderByAsc
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsOrderByAsc");
			}
		}
	}

	public string AlarmFormat
	{
		get
		{
			return m_alarmFormat;
		}
		set
		{
			if (m_alarmFormat != value)
			{
				m_alarmFormat = value;
				OnPropertyChanged("AlarmFormat");
				RefreshAlarmFormatListIsChecked();
			}
		}
	}

	public AlarmTagInfo CurrentAlarmTag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentAlarmTag");
			}
		}
	}

	public List<AlarmTagInfo> AlarmTagList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AlarmTagList");
			}
		}
	}

	public AlarmControlViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		AlarmFormatList = new List<AlarmFormatInfo>();
		IsAlarmDataGridHeadersVisibility = true;
		IsAlarmAmountVisibility = true;
		AlarmTagList = new List<AlarmTagInfo>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ElementName = argElementName;
		InitAlarmFormatList();
		InitData();
	}

	private void InitAlarmFormatList()
	{
		AlarmFormatList = new List<AlarmFormatInfo>
		{
			new AlarmFormatInfo
			{
				NO = 1,
				FormatItem = "报警时间"
			},
			new AlarmFormatInfo
			{
				NO = 2,
				FormatItem = "报警变量"
			},
			new AlarmFormatInfo
			{
				NO = 3,
				FormatItem = "报警地址"
			},
			new AlarmFormatInfo
			{
				NO = 4,
				FormatItem = "报警类别"
			},
			new AlarmFormatInfo
			{
				NO = 5,
				FormatItem = "报警组"
			},
			new AlarmFormatInfo
			{
				NO = 6,
				FormatItem = "报警设备"
			},
			new AlarmFormatInfo
			{
				NO = 7,
				FormatItem = "报警文本"
			},
			new AlarmFormatInfo
			{
				NO = 8,
				FormatItem = "报警值"
			}
		};
	}

	private void RefreshAlarmFormatListIsChecked()
	{
		if (AlarmFormatList == null)
		{
			return;
		}
		foreach (AlarmFormatInfo alarmFormat in AlarmFormatList)
		{
			if (string.IsNullOrEmpty(AlarmFormat))
			{
				alarmFormat.IsChecked = false;
			}
			else if (AlarmFormat.Contains($"【{alarmFormat.FormatItem}】"))
			{
				alarmFormat.IsChecked = true;
			}
			else
			{
				alarmFormat.IsChecked = false;
			}
		}
	}

	private void InitData()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		AlarmGroupItem group = currentDesignerViewModel.AlarmGroupItemList.SingleOrDefault((AlarmGroupItem l) => l.ElementName == ElementName);
		if (group == null)
		{
			return;
		}
		GroupID = group.GroupID;
		AlarmFormat = group.AlarmFormat;
		RefreshAlarmFormatListIsChecked();
		IsAlarmDataGridHeadersVisibility = group.IsAlarmDataGridHeadersVisibility;
		IsAlarmAmountVisibility = group.IsAlarmAmountVisibility;
		IsOrderByAsc = group.IsOrderByAsc;
		IEnumerable<string> enumerable = (from l in currentDesignerViewModel.AlarmTagItemList
			where l.GroupID == @group.GroupID
			select l.TagName).Distinct();
		if (enumerable == null)
		{
			return;
		}
		using BaseDbContext baseDbContext = new BaseDbContext();
		List<AlarmTagInfo> source = (from l in enumerable
			join a in baseDbContext.scmsAlarm on l equals a.vName
			select new AlarmTagInfo
			{
				TagID = a.aId,
				TagName = a.vName,
				AlarmType = a.aType,
				AlarmDevice = a.aDevice,
				AlarmText = a.aText,
				AlarmLevel = a.aLevel
			}).ToList();
		AlarmTagList = source.OrderBy((AlarmTagInfo l) => l.TagName).Select((AlarmTagInfo item, int index) => new AlarmTagInfo
		{
			NO = index + 1,
			TagID = item.TagID,
			TagName = item.TagName,
			AlarmType = item.AlarmType,
			AlarmDevice = item.AlarmDevice,
			AlarmText = item.AlarmText,
			AlarmLevel = item.AlarmLevel
		}).ToList();
	}

	public void FormatItemClick(object sender, RoutedEventArgs e)
	{
		if (CurrentAlarmFormat == null)
		{
			return;
		}
		string text = $"【{CurrentAlarmFormat.FormatItem}】";
		if (CurrentAlarmFormat.IsChecked)
		{
			if (string.IsNullOrEmpty(AlarmFormat))
			{
				AlarmFormat = text;
				return;
			}
			List<AlarmFormatInfo> list = (from l in AlarmFormatList
				where l.NO < CurrentAlarmFormat.NO
				orderby l.NO descending
				select l).ToList();
			if (list != null)
			{
				foreach (AlarmFormatInfo item in list)
				{
					string text2 = $"【{item.FormatItem}】";
					if (AlarmFormat.Contains(text2))
					{
						AlarmFormat = AlarmFormat.Replace(text2, $"{text2}{text}");
						return;
					}
				}
			}
			AlarmFormat += text;
		}
		else if (!string.IsNullOrEmpty(AlarmFormat))
		{
			AlarmFormat = AlarmFormat.Replace(text, "");
		}
	}

	public void AddAlarmTag()
	{
		SelectAlarmTagsViewModel selectAlarmTagsViewModel = new SelectAlarmTagsViewModel(AlarmTagList);
		if (!(WindowManager.ShowDialog(selectAlarmTagsViewModel) ?? true))
		{
			return;
		}
		using BaseDbContext baseDbContext = new BaseDbContext();
		List<AlarmTagInfo> source = (from l in selectAlarmTagsViewModel.SelectAlarmTagList.Select((AlarmTagInfo l) => l.TagName).Distinct().ToList()
			join a in baseDbContext.scmsAlarm on l equals a.vName
			select new AlarmTagInfo
			{
				TagID = a.aId,
				TagName = a.vName,
				AlarmType = a.aType,
				AlarmDevice = a.aDevice,
				AlarmText = a.aText,
				AlarmLevel = a.aLevel
			}).ToList();
		AlarmTagList = source.OrderBy((AlarmTagInfo l) => l.TagName).Select((AlarmTagInfo item, int index) => new AlarmTagInfo
		{
			NO = index + 1,
			TagID = item.TagID,
			TagName = item.TagName,
			AlarmType = item.AlarmType,
			AlarmDevice = item.AlarmDevice,
			AlarmText = item.AlarmText,
			AlarmLevel = item.AlarmLevel
		}).ToList();
	}

	public void Confirm()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			AlarmGroupItem alarmGroupItem = currentDesignerViewModel.AlarmGroupItemList.SingleOrDefault((AlarmGroupItem l) => l.ElementName == ElementName);
			if (alarmGroupItem == null)
			{
				GroupID = Guid.NewGuid().ToString();
				alarmGroupItem = new AlarmGroupItem
				{
					GroupID = GroupID,
					ElementName = ElementName,
					IsAlarmDataGridHeadersVisibility = IsAlarmDataGridHeadersVisibility,
					IsAlarmAmountVisibility = IsAlarmAmountVisibility,
					IsOrderByAsc = IsOrderByAsc,
					AlarmFormat = AlarmFormat
				};
				currentDesignerViewModel.AlarmGroupItemList.Add(alarmGroupItem);
			}
			else
			{
				alarmGroupItem.IsAlarmDataGridHeadersVisibility = IsAlarmDataGridHeadersVisibility;
				alarmGroupItem.IsAlarmAmountVisibility = IsAlarmAmountVisibility;
				alarmGroupItem.IsOrderByAsc = IsOrderByAsc;
				alarmGroupItem.AlarmFormat = AlarmFormat;
			}
			if (AlarmTagList != null)
			{
				List<string> list = AlarmTagList.Select((AlarmTagInfo l) => l.TagID.ToString()).ToList();
				List<string> list3;
				List<string> list2 = (list3 = (from l in currentDesignerViewModel.AlarmTagItemList
					where l.GroupID == GroupID
					select l.TagID).ToList());
				if (list != null && list2 != null)
				{
					list3 = list2.Except(list).ToList();
				}
				currentDesignerViewModel.AlarmTagItemList.RemoveAll((AlarmTagItem l) => l.GroupID == GroupID && list3.Contains(l.TagID));
				foreach (AlarmTagInfo item in AlarmTagList)
				{
					AlarmTagItem alarmTagItem = currentDesignerViewModel.AlarmTagItemList.FirstOrDefault((AlarmTagItem l) => l.GroupID == GroupID && l.TagName == item.TagName);
					if (alarmTagItem == null)
					{
						alarmTagItem = new AlarmTagItem
						{
							GroupID = GroupID,
							TagID = item.TagID.ToString(),
							TagName = item.TagName
						};
						currentDesignerViewModel.AlarmTagItemList.Add(alarmTagItem);
					}
					else
					{
						alarmTagItem.TagID = item.TagID.ToString();
						alarmTagItem.TagName = item.TagName;
					}
				}
			}
		}
		RequestClose(true);
	}
}
