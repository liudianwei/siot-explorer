using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using BaseDataBase;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class ShiftConfigViewModel : AutoScreen
{
	private new Window MainWindow;

	private DataGrid DataGrid;

	public Shift CurrentShift
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentShift");
			}
		}
	}

	public ObservableCollection<Shift> ShiftList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ShiftList");
			}
		}
	}

	public List<string> Types
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Types");
			}
		}
	}

	public ShiftConfigViewModel()
	{
		ShiftList = new ObservableCollection<Shift>();
		Types = new List<string> { "当天", "跨天", "隔天" };
		ShowShifts();
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	private void ShowShifts()
	{
		try
		{
			List<scmsShifts> list = new BaseDbContext().scmsShifts.OrderBy((scmsShifts l) => l.sId).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				scmsShifts scmsShifts2 = list[num];
				Shift shift = new Shift();
				shift.ID = num + 1;
				shift.Name = scmsShifts2.sName;
				shift.StartMinute = scmsShifts2.sStartMinute.ToString("00");
				shift.EndMinute = scmsShifts2.sEndMinute.ToString("00");
				if (num == 0)
				{
					shift.StartHour = scmsShifts2.sStartHour.ToString("00");
					if (scmsShifts2.sEndHour > 23)
					{
						shift.Type = "跨天";
						shift.EndHour = (scmsShifts2.sEndHour - 24).ToString("00");
					}
					else
					{
						shift.Type = "当天";
						shift.EndHour = scmsShifts2.sEndHour.ToString("00");
					}
				}
				else if (scmsShifts2.sStartHour > 23)
				{
					shift.Type = "隔天";
					shift.StartHour = (scmsShifts2.sStartHour - 24).ToString("00");
					shift.EndHour = (scmsShifts2.sEndHour - 24).ToString("00");
				}
				else if (scmsShifts2.sEndHour > 23)
				{
					shift.Type = "跨天";
					shift.StartHour = scmsShifts2.sStartHour.ToString("00");
					shift.EndHour = (scmsShifts2.sEndHour - 24).ToString("00");
				}
				else
				{
					shift.Type = "当天";
					shift.StartHour = scmsShifts2.sStartHour.ToString("00");
					shift.EndHour = scmsShifts2.sEndHour.ToString("00");
				}
				ShiftList.Add(shift);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取班次配置出错", exception);
		}
	}

	public void AddDefaultItem()
	{
		int count = ShiftList.Count;
		if (count == 6)
		{
			SYCMessageBox.Show("最多只能配置6个班次！");
			return;
		}
		Shift s = new Shift();
		s.ID = count + 1;
		s.StartHour = "00";
		s.StartMinute = "00";
		s.EndHour = "00";
		s.EndMinute = "00";
		if (ShiftList.FirstOrDefault((Shift l) => l.ID < s.ID && (l.Type == "跨天" || l.Type == "隔天")) == null)
		{
			s.Type = "当天";
		}
		else
		{
			s.Type = "隔天";
		}
		ShiftList.Add(s);
	}

	public void Delete()
	{
		if (CurrentShift == null)
		{
			return;
		}
		int iD = CurrentShift.ID;
		for (int num = ShiftList.Count - 1; num >= 0; num--)
		{
			if (ShiftList[num].ID > iD)
			{
				ShiftList[num].ID--;
			}
			else if (ShiftList[num].ID == iD)
			{
				ShiftList.RemoveAt(num);
				break;
			}
		}
		RefreshDataGrid();
	}

	public void SaveAndCloseWindow()
	{
		int num = 0;
		int num2 = 0;
		List<scmsShifts> list = new List<scmsShifts>();
		int i = 0;
		while (i < ShiftList.Count)
		{
			Shift shift = ShiftList[i];
			if (shift.Name == null || shift.Name.Trim() == "")
			{
				SYCMessageBox.Show($"请输入序号<{i + 1}>班次的班次名称！");
				return;
			}
			if (shift.Name.Contains("|"))
			{
				SYCMessageBox.Show($"序号<{i + 1}>班次的班次名称不能含有字符“|”！");
				return;
			}
			if (ShiftList.FirstOrDefault((Shift l) => l.ID < i + 1 && l.Name == shift.Name.Trim()) != null)
			{
				SYCMessageBox.Show($"序号<{i + 1}>班次名<{shift.Name.Trim()}>已存在，请重新输入！");
				return;
			}
			if (shift.Type == null)
			{
				SYCMessageBox.Show($"请选择序号<{i + 1}>班次的时间分布！");
				return;
			}
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			int result4 = 0;
			if (i == 0)
			{
				if (!(shift.Type == "当天") && !(shift.Type == "跨天"))
				{
					SYCMessageBox.Show($"序号为<{i + 1}>的班次时间分布不能选择隔天！");
					return;
				}
				if (!int.TryParse(shift.StartHour, out result) || result < 0 || result > 23)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的开始小时！");
					return;
				}
				if (!int.TryParse(shift.StartMinute, out result2) || result2 < 0 || result2 > 59)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的开始分钟！");
					return;
				}
				if (!int.TryParse(shift.EndHour, out result3) || result3 < 0 || result3 > 23)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的结束小时！");
					return;
				}
				if (!int.TryParse(shift.EndMinute, out result4) || result4 < 0 || result4 > 59)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的结束分钟！");
					return;
				}
				if (shift.Type == "当天")
				{
					if (result3 <= result && (result3 != result || result4 <= result2))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次时间分布为当天，结束时间必须大于开始时间！");
						return;
					}
				}
				else if (result3 > result || (result3 == result && result4 > result2))
				{
					SYCMessageBox.Show($"序号<{i + 1}>的班次时间分布为跨天，结束时间必须小于等于开始时间！");
					return;
				}
				num = result;
				num2 = result2;
			}
			else
			{
				Shift shift2 = ShiftList.FirstOrDefault((Shift l) => l.ID < i + 1 && (l.Type == "跨天" || l.Type == "隔天"));
				if (shift2 != null && shift.Type != "隔天")
				{
					SYCMessageBox.Show($"序号为<{shift2.ID}>的班次的时间分布为<{shift2.Type}>，之后的班次时间分布只能选择隔天！");
					return;
				}
				Shift shift3 = ShiftList[i - 1];
				int.Parse(shift3.StartHour);
				int.Parse(shift3.StartMinute);
				int num3 = int.Parse(shift3.EndHour);
				int num4 = int.Parse(shift3.EndMinute);
				if (!int.TryParse(shift.StartHour, out result) || result < 0 || result > 23)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的开始小时！");
					return;
				}
				if (!int.TryParse(shift.StartMinute, out result2) || result2 < 0 || result2 > 59)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的开始分钟！");
					return;
				}
				if (!int.TryParse(shift.EndHour, out result3) || result3 < 0 || result3 > 23)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的结束小时！");
					return;
				}
				if (!int.TryParse(shift.EndMinute, out result4) || result4 < 0 || result4 > 59)
				{
					SYCMessageBox.Show($"请正确输入序号<{i + 1}>班次的结束分钟！");
					return;
				}
				if (shift.Type == "当天")
				{
					if (result < num3 || (result == num3 && result2 < num4))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次的时间分布为当天，开始时间必须大于等于上一个班次的结束时间！");
						return;
					}
					if (result3 <= result && (result3 != result || result4 <= result2))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次的时间分布为当天，结束时间必须大于开始时间！");
						return;
					}
				}
				else if (shift.Type == "跨天")
				{
					if (result < num3 || (result == num3 && result2 < num4))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次的时间分布为跨天，开始时间必须大于等于上一个班次的结束时间！");
						return;
					}
					if (result3 > num || (result3 == num && result4 > num2))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次的时间分布为跨天，结束时间必须小于等于第一个班次的开始时间！");
						return;
					}
				}
				else
				{
					if (result > num || (result == num && result2 > num2) || result3 > num || (result3 == num && result4 > num2))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次的时间分布为隔天，开始时间和结束时间都必须小于等于第一个班次的开始时间！");
						return;
					}
					if (shift3.Type != "当天" && (result < num3 || (result == num3 && result2 < num4)))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次的时间分布为隔天，开始时间必须大于等于上一个班次的结束时间！");
						return;
					}
					if (result3 <= result && (result3 != result || result4 <= result2))
					{
						SYCMessageBox.Show($"序号<{i + 1}>的班次的时间分布为隔天，结束时间必须大于开始时间！");
						return;
					}
				}
			}
			scmsShifts scmsShifts2 = new scmsShifts();
			scmsShifts2.sId = i + 1;
			scmsShifts2.sName = shift.Name.Trim();
			scmsShifts2.sStartMinute = result2;
			scmsShifts2.sEndMinute = result4;
			if (shift.Type == "当天")
			{
				scmsShifts2.sStartHour = result;
				scmsShifts2.sEndHour = result3;
			}
			else if (shift.Type == "跨天")
			{
				scmsShifts2.sStartHour = result;
				scmsShifts2.sEndHour = result3 + 24;
			}
			else
			{
				scmsShifts2.sStartHour = result + 24;
				scmsShifts2.sEndHour = result3 + 24;
			}
			list.Add(scmsShifts2);
			int num5 = i + 1;
			i = num5;
		}
		BaseDbContext baseDbContext = new BaseDbContext();
		List<scmsShifts> list2 = baseDbContext.scmsShifts.ToList();
		foreach (scmsShifts s in list)
		{
			scmsShifts scmsShifts3 = list2.SingleOrDefault((scmsShifts l) => l.sId == s.sId);
			if (scmsShifts3 != null)
			{
				scmsShifts3.sName = s.sName;
				scmsShifts3.sStartHour = s.sStartHour;
				scmsShifts3.sStartMinute = s.sStartMinute;
				scmsShifts3.sEndHour = s.sEndHour;
				scmsShifts3.sEndMinute = s.sEndMinute;
				scmsShifts3.sName = s.sName;
			}
			else
			{
				baseDbContext.scmsShifts.Add(s);
			}
		}
		foreach (scmsShifts s2 in list2)
		{
			if (list.SingleOrDefault((scmsShifts l) => l.sId == s2.sId) == null)
			{
				baseDbContext.scmsShifts.Remove(s2);
			}
		}
		try
		{
			baseDbContext.SaveChanges();
			SYCMessageBox.Show("保存成功！");
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error("保存班次配置出错", exception);
			SYCMessageBox.Show("保存失败！");
		}
	}

	public void RefreshDataGrid()
	{
		if (DataGrid != null)
		{
			DataGrid.Items.Refresh();
		}
	}
}
