using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SYCDateAndTimePicker;

public partial class SYCCalendar : UserControl, IComponentConnector
{
	public static readonly DependencyProperty SYCLanguageProperty = DependencyProperty.Register("SYCLanguage", typeof(SYCLanguageEnum), typeof(SYCCalendar), new PropertyMetadata(SYCLanguageEnum.CN, SYCLanguagePropertyChange));

	public static readonly DependencyProperty SYCShowTypeProperty = DependencyProperty.Register("SYCShowModel", typeof(SYCShowModelEnum), typeof(SYCCalendar), new PropertyMetadata(SYCShowModelEnum.All, SYCShowTypePropertyChanged));

	public static readonly DependencyProperty SelectedDateTimeProperty = DependencyProperty.Register("SelectedDateTime", typeof(string), typeof(SYCCalendar), new PropertyMetadata(SelectedDateTimePropertyChange));

	public ObservableCollection<CalendarItemInfo> daylist = new ObservableCollection<CalendarItemInfo>();

	public ObservableCollection<CalendarItemInfo> mouthlist = new ObservableCollection<CalendarItemInfo>();

	public ObservableCollection<CalendarItemInfo> yearlist = new ObservableCollection<CalendarItemInfo>();

	private readonly List<string> mouthENList = new List<string>
	{
		"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sept", "Oct",
		"Nov", "Dec"
	};

	private int initializationFlag;

	private DateTime selectDateTime;

	private int level = 1;

	private int updaycount;

	private int upyearcount;

	public SYCLanguageEnum SYCLanguage
	{
		get
		{
			return (SYCLanguageEnum)GetValue(SYCLanguageProperty);
		}
		set
		{
			SetValue(SYCLanguageProperty, value);
		}
	}

	public SYCShowModelEnum SYCShowModel
	{
		get
		{
			return (SYCShowModelEnum)GetValue(SYCShowTypeProperty);
		}
		set
		{
			SetValue(SYCShowTypeProperty, value);
		}
	}

	public string SelectedDateTime
	{
		get
		{
			return (string)GetValue(SelectedDateTimeProperty);
		}
		set
		{
			SetValue(SelectedDateTimeProperty, value);
		}
	}

	private static void SYCLanguagePropertyChange(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj == null || !(dobj is SYCCalendar { initializationFlag: 1 } uc))
		{
			return;
		}
		try
		{
			if (uc.level == 1)
			{
				uc.SetVisibilityTo(1);
			}
			uc.changeMonth();
		}
		catch (Exception)
		{
		}
	}

	private static void SYCShowTypePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is SYCCalendar uc)
		{
			if (uc.SYCShowModel == SYCShowModelEnum.All)
			{
				uc.SetVisibilityTo(1);
			}
			else if (uc.SYCShowModel == SYCShowModelEnum.MonthYear)
			{
				uc.SetVisibilityTo(2);
			}
			else if (uc.SYCShowModel == SYCShowModelEnum.Year)
			{
				uc.SetVisibilityTo(3);
			}
		}
	}

	private static void SelectedDateTimePropertyChange(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj == null || !(dobj is SYCCalendar uc))
		{
			return;
		}
		try
		{
			if (!DateTime.TryParse(uc.SelectedDateTime, out var dt) || dt < DateTime.Parse("1000-01-01 00:00:00") || dt >= DateTime.Parse("9990-01-01 00:00:00"))
			{
				return;
			}
			if (uc.level == 1)
			{
				if (dt.Date < DateTime.Parse("1000-02-01 00:00:00"))
				{
					uc.upButton.IsEnabled = false;
				}
				else if (dt.Date >= DateTime.Parse("9989-12-01 00:00:00"))
				{
					uc.downButton.IsEnabled = false;
				}
			}
			else if (uc.level == 3)
			{
				if (dt.Year < 1010)
				{
					uc.upButton.IsEnabled = false;
				}
				else if (dt.Year >= 9980)
				{
					uc.downButton.IsEnabled = false;
				}
			}
			uc.selectDateTime = dt;
			if (uc.initializationFlag == 0)
			{
				if (Path.GetFileNameWithoutExtension(Application.Current.Resources.MergedDictionaries[0].Source?.ToString()) == "Main_Language_EN")
				{
					uc.SYCLanguage = SYCLanguageEnum.EN;
					uc.cnWeekGrid.Visibility = Visibility.Collapsed;
					uc.enWeekGrid.Visibility = Visibility.Visible;
				}
				else
				{
					uc.SYCLanguage = SYCLanguageEnum.CN;
					uc.cnWeekGrid.Visibility = Visibility.Visible;
					uc.enWeekGrid.Visibility = Visibility.Collapsed;
				}
				uc.button.Content = dt.ToString("yyyy-MM");
				uc.creatDay();
				uc.creatMonth();
				uc.creatYear();
				uc.initializationFlag = 1;
			}
			else if (uc.level == 1)
			{
				uc.button.Content = dt.ToString("yyyy-MM");
				uc.changeDay(dt);
			}
			else if (uc.level == 2)
			{
				uc.button.Content = dt.ToString("yyyy");
				uc.changeMonth();
			}
			else if (uc.level == 3)
			{
				string a = dt.ToString("yyyy").Substring(0, 3);
				uc.button.Content = a + "0 - " + a + "9";
				uc.changeYear(dt);
			}
		}
		catch (Exception)
		{
		}
	}

	public SYCCalendar()
	{
		InitializeComponent();
	}

	private void RadioButton_CheckedChanged(object sender, RoutedEventArgs e)
	{
		try
		{
			RadioButton rb = sender as RadioButton;
			if (rb.IsChecked != true)
			{
				return;
			}
			if (level == 1)
			{
				CalendarItemInfo calendarItemInfo = daylist.SingleOrDefault((CalendarItemInfo l) => l.cName == rb.Name);
				DateTime dt = calendarItemInfo.cDate;
				int dtIsWhichDate = calendarItemInfo.cIsWhichDate;
				if (dt.Date < DateTime.Parse("1000-01-01 00:00:00"))
				{
					rb.IsChecked = false;
					return;
				}
				if (dt.Date >= DateTime.Parse("9990-01-01 00:00:00"))
				{
					rb.IsChecked = false;
					return;
				}
				updaycount = 0;
				selectDateTime = dt;
				SelectedDateTime = dt.Date.ToString("yyyy-MM-dd");
				switch (dtIsWhichDate)
				{
				case -1:
					changeDay(selectDateTime);
					button.Content = selectDateTime.Date.ToString("yyyy-MM");
					downButton.IsEnabled = true;
					break;
				case 1:
					changeDay(selectDateTime);
					button.Content = selectDateTime.Date.ToString("yyyy-MM");
					upButton.IsEnabled = true;
					break;
				}
			}
			else if (level == 2)
			{
				CalendarItemInfo mitem = mouthlist.SingleOrDefault((CalendarItemInfo l) => l.cName == rb.Name);
				if (!DateTime.TryParse(selectDateTime.Year + " " + mitem.cDate.Month + " " + selectDateTime.Day, out var dt2) && !DateTime.TryParse(selectDateTime.Year + " " + mitem.cDate.Month + " 01", out dt2))
				{
					dt2 = DateTime.Now;
				}
				SelectedDateTime = dt2.ToString("yyyy-MM-dd");
				selectDateTime = dt2;
				if (SYCShowModel == SYCShowModelEnum.All)
				{
					SetVisibilityTo(1);
					changeDay(selectDateTime);
				}
			}
			else
			{
				if (level != 3)
				{
					return;
				}
				CalendarItemInfo yitem = yearlist.SingleOrDefault((CalendarItemInfo l) => l.cName == rb.Name);
				if (yitem.cDate.Date < DateTime.Parse("1000-01-01 00:00:00"))
				{
					rb.IsChecked = false;
					return;
				}
				if (yitem.cDate.Date >= DateTime.Parse("9990-01-01 00:00:00"))
				{
					rb.IsChecked = false;
					return;
				}
				if (!DateTime.TryParse(yitem.cDate.Year + " " + selectDateTime.Month + " " + selectDateTime.Day, out var dt3) && !DateTime.TryParse(selectDateTime.Year + " " + yitem.cDate.Month + " 01", out dt3))
				{
					dt3 = DateTime.Now;
				}
				SelectedDateTime = dt3.ToString("yyyy-MM-dd");
				upyearcount = 0;
				selectDateTime = dt3;
				if (yitem.cIsWhichDate == -1)
				{
					changeYear(selectDateTime);
					downButton.IsEnabled = true;
					string a = selectDateTime.ToString("yyyy").Substring(0, 3);
					button.Content = a + "0 - " + a + "9";
				}
				else if (yitem.cIsWhichDate == 1)
				{
					changeYear(selectDateTime);
					upButton.IsEnabled = true;
					string a2 = selectDateTime.ToString("yyyy").Substring(0, 3);
					button.Content = a2 + "0 - " + a2 + "9";
				}
				else if (SYCShowModel == SYCShowModelEnum.All || SYCShowModel == SYCShowModelEnum.MonthYear)
				{
					SetVisibilityTo(2);
					changeMonth();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void TopButton_Click(object sender, RoutedEventArgs e)
	{
		DateTime dt = selectDateTime;
		if (level == 1)
		{
			SetVisibilityTo(2);
			ReflashMouthSeletedStyle();
		}
		else if (level == 2)
		{
			SetVisibilityTo(3);
			changeYear(dt);
		}
	}

	private void UpClick(object sender, RoutedEventArgs e)
	{
		if (level == 1)
		{
			if (daylist[0].cDate.AddMonths(-1) <= DateTime.Parse("1000-01-01 00:00:00"))
			{
				upButton.IsEnabled = false;
			}
			updaycount--;
		}
		else if (level == 3)
		{
			if (yearlist[0].cDate.AddYears(-10) <= DateTime.Parse("1000-01-01 00:00:00"))
			{
				upButton.IsEnabled = false;
			}
			upyearcount--;
		}
		downButton.IsEnabled = true;
		PageTurn();
	}

	private void DownClick(object sender, RoutedEventArgs e)
	{
		if (level == 1)
		{
			if (daylist[41].cDate.AddMonths(1) >= DateTime.Parse("9990-01-01 00:00:00"))
			{
				downButton.IsEnabled = false;
			}
			updaycount++;
		}
		else if (level == 3)
		{
			if (yearlist[10].cDate.AddYears(10) >= DateTime.Parse("9980-01-01 00:00:00"))
			{
				downButton.IsEnabled = false;
			}
			upyearcount++;
		}
		upButton.IsEnabled = true;
		PageTurn();
	}

	public void creatDay()
	{
		daylist.Clear();
		Style NoThisMonthStyle = (Style)FindResource("NoThisMonthStyle");
		Style ThisMonthStyle = (Style)FindResource("ThisMonthStyle");
		Style TodayStyle = (Style)FindResource("TodayStyle");
		DateTime nowDateTime = selectDateTime;
		DateTime mouthFirstDay = nowDateTime.AddDays(1 - nowDateTime.Day).Date;
		int days = DateTime.DaysInMonth(nowDateTime.Year, nowDateTime.Month);
		int nowColumn = DayInWeek(mouthFirstDay);
		int AllColumn = 7;
		int AllRow = 6;
		int countRow = 0;
		int countColumn = nowColumn;
		int intcount = 1;
		int count = 0;
		int namecount = 1;
		DateTime lastMonthFirstDay = mouthFirstDay.AddMonths(-1);
		int lmd = DateTime.DaysInMonth(lastMonthFirstDay.Year, lastMonthFirstDay.Month);
		for (int i = nowColumn - 1; i >= 0; i--)
		{
			string name = "day" + namecount;
			RadioButton tb = new RadioButton();
			tb.Style = NoThisMonthStyle;
			tb.GroupName = "day";
			dayGrid.RegisterName(name, tb);
			tb.Name = name;
			tb.Content = (lmd - i).ToString();
			tb.Click += RadioButton_CheckedChanged;
			tb.SetValue(Grid.ColumnProperty, count);
			tb.SetValue(Grid.RowProperty, countRow);
			dayGrid.Children.Add(tb);
			DateTime lastMonth = DateTime.Parse(lastMonthFirstDay.Year + " " + lastMonthFirstDay.Month + " " + tb.Content);
			daylist.Add(new CalendarItemInfo
			{
				cDate = lastMonth,
				cName = name,
				cIsWhichDate = -1
			});
			count++;
			namecount++;
		}
		count = 1;
		for (int j = nowColumn; j < AllColumn * AllRow; j++)
		{
			RadioButton tb2 = new RadioButton();
			string name2 = "day" + namecount;
			if (days + nowColumn > j)
			{
				if (intcount == selectDateTime.Day && nowDateTime.Month == selectDateTime.Month && nowDateTime.Year == selectDateTime.Year)
				{
					tb2.Style = ThisMonthStyle;
					tb2.IsChecked = true;
				}
				else if (intcount == DateTime.Now.Day && nowDateTime.Month == DateTime.Now.Month && nowDateTime.Year == DateTime.Now.Year)
				{
					tb2.Style = TodayStyle;
				}
				else
				{
					tb2.Style = ThisMonthStyle;
				}
				tb2.GroupName = "day";
				tb2.Click += RadioButton_CheckedChanged;
				tb2.Content = intcount.ToString();
				DateTime lastMonth2 = DateTime.Parse(nowDateTime.Year + " " + nowDateTime.Month + " " + tb2.Content);
				daylist.Add(new CalendarItemInfo
				{
					cDate = lastMonth2,
					cName = name2
				});
				intcount++;
			}
			else
			{
				tb2.Style = NoThisMonthStyle;
				tb2.GroupName = "day";
				tb2.Content = count.ToString();
				tb2.Click += RadioButton_CheckedChanged;
				DateTime lastMonth3 = DateTime.Parse(nowDateTime.AddMonths(1).Year + " " + nowDateTime.AddMonths(1).Month + " " + tb2.Content);
				daylist.Add(new CalendarItemInfo
				{
					cDate = lastMonth3,
					cName = name2,
					cIsWhichDate = 1
				});
				count++;
			}
			dayGrid.RegisterName(name2, tb2);
			tb2.Name = name2;
			tb2.SetValue(Grid.ColumnProperty, countColumn);
			tb2.SetValue(Grid.RowProperty, countRow);
			if (countColumn == 6)
			{
				countColumn = 0;
				countRow++;
			}
			else
			{
				countColumn++;
			}
			dayGrid.Children.Add(tb2);
			namecount++;
		}
	}

	public void creatMonth()
	{
		mouthlist.Clear();
		Style ThisMonthStyle = (Style)FindResource("ThisMonthStyle");
		Style TodayStyle = (Style)FindResource("TodayStyle");
		DateTime nowDateTime = selectDateTime;
		int AllColumn = 4;
		int AllRow = 3;
		int countRow = 0;
		int countColumn = 0;
		for (int i = 1; i <= AllColumn * AllRow; i++)
		{
			string name = "mouth" + i;
			RadioButton tb = new RadioButton();
			if (DateTime.Now.Month == i)
			{
				tb.Style = TodayStyle;
				tb.GroupName = "mouth";
			}
			else
			{
				tb.Style = ThisMonthStyle;
				tb.GroupName = "mouth";
			}
			mouthGrid.RegisterName(name, tb);
			tb.Name = name;
			if (SYCLanguage == SYCLanguageEnum.CN)
			{
				tb.Content = i + "月";
			}
			else if (SYCLanguage == SYCLanguageEnum.EN)
			{
				tb.Content = mouthENList[i - 1];
			}
			else
			{
				tb.Content = i + "月";
			}
			tb.Click += RadioButton_CheckedChanged;
			tb.SetValue(Grid.ColumnProperty, countColumn);
			tb.SetValue(Grid.RowProperty, countRow);
			mouthGrid.Children.Add(tb);
			DateTime lastMonth = DateTime.Parse(nowDateTime.Year + " " + i);
			mouthlist.Add(new CalendarItemInfo
			{
				cDate = lastMonth,
				cName = name
			});
			if (countColumn == 3)
			{
				countColumn = 0;
				countRow++;
			}
			else
			{
				countColumn++;
			}
		}
		CalendarItemInfo item = mouthlist.SingleOrDefault((CalendarItemInfo l) => l.cDate.Month == selectDateTime.Month);
		if (item != null)
		{
			(mouthGrid.FindName(item.cName) as RadioButton).IsChecked = true;
		}
	}

	public void creatYear()
	{
		yearlist.Clear();
		Style NoThisMonthStyle = (Style)FindResource("NoThisMonthStyle");
		Style ThisMonthStyle = (Style)FindResource("ThisMonthStyle");
		Style TodayStyle = (Style)FindResource("TodayStyle");
		DateTime nowDateTime = selectDateTime;
		int AllColumn = 4;
		int AllRow = 3;
		int countRow = 0;
		int countColumn = 0;
		int intlastyear = int.Parse((int.Parse(nowDateTime.Year.ToString().Substring(0, 3)) - 1 + "9").ToString());
		for (int i = 1; i <= AllColumn * AllRow; i++)
		{
			string name = "year" + i;
			RadioButton tb = new RadioButton();
			yearGrid.RegisterName(name, tb);
			tb.Name = name;
			tb.Content = intlastyear.ToString();
			tb.Click += RadioButton_CheckedChanged;
			tb.SetValue(Grid.ColumnProperty, countColumn);
			tb.SetValue(Grid.RowProperty, countRow);
			DateTime lastMonth = DateTime.Parse(tb.Content.ToString() + " 01 01");
			if (i == 1)
			{
				tb.Style = NoThisMonthStyle;
				tb.GroupName = "year";
				yearlist.Add(new CalendarItemInfo
				{
					cDate = lastMonth,
					cName = name,
					cIsWhichDate = -1
				});
			}
			else if (i == AllColumn * AllRow)
			{
				tb.Style = NoThisMonthStyle;
				tb.GroupName = "year";
				yearlist.Add(new CalendarItemInfo
				{
					cDate = lastMonth,
					cName = name,
					cIsWhichDate = 1
				});
			}
			else if (lastMonth.Year == DateTime.Now.Year)
			{
				tb.Style = TodayStyle;
				tb.GroupName = "year";
				yearlist.Add(new CalendarItemInfo
				{
					cDate = lastMonth,
					cName = name
				});
			}
			else
			{
				tb.Style = ThisMonthStyle;
				tb.GroupName = "year";
				yearlist.Add(new CalendarItemInfo
				{
					cDate = lastMonth,
					cName = name
				});
			}
			yearGrid.Children.Add(tb);
			if (countColumn == 3)
			{
				countColumn = 0;
				countRow++;
			}
			else
			{
				countColumn++;
			}
			intlastyear++;
		}
		CalendarItemInfo item = yearlist.SingleOrDefault((CalendarItemInfo l) => l.cDate.Year == selectDateTime.Year);
		if (item != null)
		{
			(yearGrid.FindName(item.cName) as RadioButton).IsChecked = true;
		}
	}

	public void changeDay(DateTime nowDateTime)
	{
		foreach (CalendarItemInfo dayitem in daylist)
		{
			(dayGrid.FindName(dayitem.cName) as RadioButton).IsChecked = false;
		}
		Style NoThisMonthStyle = (Style)FindResource("NoThisMonthStyle");
		Style ThisMonthStyle = (Style)FindResource("ThisMonthStyle");
		Style TodayStyle = (Style)FindResource("TodayStyle");
		DateTime mouthFirstDay = nowDateTime.AddDays(1 - nowDateTime.Day).Date;
		int days = DateTime.DaysInMonth(nowDateTime.Year, nowDateTime.Month);
		int AllColumn = 7;
		int AllRow = 6;
		int intcount = 1;
		int count = 1;
		int nowColumn = DayInWeek(mouthFirstDay);
		int namecount = 1;
		DateTime lastMonthFirstDay = mouthFirstDay.AddMonths(-1);
		int lmd = DateTime.DaysInMonth(lastMonthFirstDay.Year, lastMonthFirstDay.Month);
		for (int i = nowColumn - 1; i >= 0; i--)
		{
			string tbname = "day" + namecount;
			RadioButton tb = dayGrid.FindName(tbname) as RadioButton;
			tb.Style = NoThisMonthStyle;
			tb.Content = (lmd - i).ToString();
			DateTime lastMonth = DateTime.Parse(lastMonthFirstDay.Year + " " + lastMonthFirstDay.Month + " " + tb.Content);
			CalendarItemInfo calendarItemInfo = daylist.SingleOrDefault((CalendarItemInfo l) => l.cName == tbname);
			calendarItemInfo.cDate = lastMonth;
			calendarItemInfo.cIsWhichDate = -1;
			namecount++;
		}
		for (int i2 = nowColumn; i2 < AllColumn * AllRow; i2++)
		{
			string tbname2 = "day" + namecount;
			RadioButton tb2 = dayGrid.FindName(tbname2) as RadioButton;
			if (days + nowColumn > i2)
			{
				if (intcount == selectDateTime.Day && selectDateTime.Month == nowDateTime.Month && selectDateTime.Year == nowDateTime.Year)
				{
					tb2.Style = ThisMonthStyle;
					tb2.IsChecked = true;
				}
				else if (intcount == DateTime.Now.Day && nowDateTime.Month == DateTime.Now.Month && nowDateTime.Year == DateTime.Now.Year)
				{
					tb2.Style = TodayStyle;
				}
				else
				{
					tb2.Style = ThisMonthStyle;
				}
				tb2.Content = intcount.ToString();
				DateTime lastMonth2 = DateTime.Parse(nowDateTime.Year + " " + nowDateTime.Month + " " + tb2.Content);
				CalendarItemInfo calendarItemInfo2 = daylist.SingleOrDefault((CalendarItemInfo l) => l.cName == tbname2);
				calendarItemInfo2.cDate = lastMonth2;
				calendarItemInfo2.cIsWhichDate = 0;
				intcount++;
			}
			else
			{
				tb2.Style = NoThisMonthStyle;
				tb2.Content = count.ToString();
				DateTime lastMonth3 = DateTime.Parse(nowDateTime.AddMonths(1).Year + " " + nowDateTime.AddMonths(1).Month + " " + tb2.Content);
				CalendarItemInfo calendarItemInfo3 = daylist.SingleOrDefault((CalendarItemInfo l) => l.cName == tbname2);
				calendarItemInfo3.cDate = lastMonth3;
				calendarItemInfo3.cIsWhichDate = 1;
				count++;
			}
			namecount++;
		}
	}

	public void changeMonth()
	{
		Style ThisMonthStyle = (Style)FindResource("ThisMonthStyle");
		Style TodayStyle = (Style)FindResource("TodayStyle");
		DateTime nowDateTime = selectDateTime;
		int AllColumn = 4;
		int AllRow = 3;
		for (int i = 1; i <= AllColumn * AllRow; i++)
		{
			string tbname = "mouth" + i;
			RadioButton tb = dayGrid.FindName(tbname) as RadioButton;
			if (nowDateTime.Month == i)
			{
				tb.Style = ThisMonthStyle;
				tb.IsChecked = true;
			}
			else if (DateTime.Now.Month == i)
			{
				tb.Style = TodayStyle;
			}
			else
			{
				tb.Style = ThisMonthStyle;
			}
			if (SYCLanguage == SYCLanguageEnum.CN)
			{
				tb.Content = i + "月";
			}
			else if (SYCLanguage == SYCLanguageEnum.EN)
			{
				tb.Content = mouthENList[i - 1];
			}
			else
			{
				tb.Content = i + "月";
			}
			DateTime lastMonth = DateTime.Parse(selectDateTime.Year + " " + i);
			mouthlist.SingleOrDefault((CalendarItemInfo l) => l.cName == tbname).cDate = lastMonth;
		}
	}

	public void changeYear(DateTime nowDateTime)
	{
		foreach (CalendarItemInfo yearitem in yearlist)
		{
			(yearGrid.FindName(yearitem.cName) as RadioButton).IsChecked = false;
		}
		Style NoThisMonthStyle = (Style)FindResource("NoThisMonthStyle");
		Style ThisMonthStyle = (Style)FindResource("ThisMonthStyle");
		Style TodayStyle = (Style)FindResource("TodayStyle");
		int AllColumn = 4;
		int AllRow = 3;
		string text = nowDateTime.Year.ToString();
		int.Parse(text.Substring(3, 1));
		int intlastyear = int.Parse(int.Parse(text.Substring(0, 3)) - 1 + "9");
		for (int i = 1; i <= AllColumn * AllRow; i++)
		{
			string tbname = "year" + i;
			RadioButton tb = dayGrid.FindName(tbname) as RadioButton;
			tb.Content = intlastyear.ToString();
			DateTime lastMonth = DateTime.Parse(tb.Content.ToString() + " 01 01");
			CalendarItemInfo aa = yearlist.SingleOrDefault((CalendarItemInfo l) => l.cName == tbname);
			if (i == 1)
			{
				tb.Style = NoThisMonthStyle;
				aa.cIsWhichDate = -1;
			}
			else if (i == AllColumn * AllRow)
			{
				tb.Style = NoThisMonthStyle;
				aa.cIsWhichDate = 1;
			}
			else if (intlastyear == selectDateTime.Year)
			{
				tb.Style = ThisMonthStyle;
				tb.IsChecked = true;
			}
			else if (intlastyear == DateTime.Now.Year)
			{
				tb.Style = TodayStyle;
			}
			else
			{
				tb.Style = ThisMonthStyle;
			}
			aa.cDate = lastMonth;
			intlastyear++;
		}
	}

	public void PageTurn()
	{
		try
		{
			if (level == 1)
			{
				DateTime dt = selectDateTime.AddMonths(updaycount);
				changeDay(dt);
				button.Content = dt.Date.ToString("yyyy-MM");
			}
			else if (level == 3)
			{
				DateTime dt2 = selectDateTime.AddYears(upyearcount * 10);
				changeYear(dt2);
				string a = dt2.ToString("yyyy").Substring(0, 3);
				button.Content = a + "0 - " + a + "9";
			}
		}
		catch (Exception)
		{
		}
	}

	public int DayInWeek(DateTime dt)
	{
		int w = -1;
		switch (dt.DayOfWeek)
		{
		case DayOfWeek.Monday:
			w = 0;
			break;
		case DayOfWeek.Tuesday:
			w = 1;
			break;
		case DayOfWeek.Wednesday:
			w = 2;
			break;
		case DayOfWeek.Thursday:
			w = 3;
			break;
		case DayOfWeek.Friday:
			w = 4;
			break;
		case DayOfWeek.Saturday:
			w = 5;
			break;
		case DayOfWeek.Sunday:
			w = 6;
			break;
		}
		return w;
	}

	public void SetVisibilityTo(int arg)
	{
		upButton.IsEnabled = true;
		downButton.IsEnabled = true;
		switch (arg)
		{
		case 1:
			if (SYCLanguage == SYCLanguageEnum.CN)
			{
				cnWeekGrid.Visibility = Visibility.Visible;
				enWeekGrid.Visibility = Visibility.Collapsed;
			}
			else if (SYCLanguage == SYCLanguageEnum.EN)
			{
				enWeekGrid.Visibility = Visibility.Visible;
				cnWeekGrid.Visibility = Visibility.Collapsed;
			}
			else
			{
				cnWeekGrid.Visibility = Visibility.Visible;
				enWeekGrid.Visibility = Visibility.Collapsed;
			}
			dayGrid.Visibility = Visibility.Visible;
			mouthGrid.Visibility = Visibility.Collapsed;
			yearGrid.Visibility = Visibility.Collapsed;
			button.Content = selectDateTime.ToString("yyyy-MM");
			level = 1;
			break;
		case 2:
			cnWeekGrid.Visibility = Visibility.Collapsed;
			enWeekGrid.Visibility = Visibility.Collapsed;
			dayGrid.Visibility = Visibility.Collapsed;
			mouthGrid.Visibility = Visibility.Visible;
			yearGrid.Visibility = Visibility.Collapsed;
			button.Content = selectDateTime.ToString("yyyy");
			level = 2;
			upButton.IsEnabled = false;
			downButton.IsEnabled = false;
			break;
		case 3:
		{
			cnWeekGrid.Visibility = Visibility.Collapsed;
			enWeekGrid.Visibility = Visibility.Collapsed;
			dayGrid.Visibility = Visibility.Collapsed;
			mouthGrid.Visibility = Visibility.Collapsed;
			yearGrid.Visibility = Visibility.Visible;
			string a = selectDateTime.ToString("yyyy").Substring(0, 3);
			button.Content = a + "0 - " + a + "9";
			level = 3;
			break;
		}
		}
	}

	public void ReflashMouthSeletedStyle()
	{
		CalendarItemInfo mouth = mouthlist.SingleOrDefault((CalendarItemInfo l) => l.cDate.Month == selectDateTime.Month);
		(dayGrid.FindName(mouth.cName) as RadioButton).IsChecked = true;
	}
}
