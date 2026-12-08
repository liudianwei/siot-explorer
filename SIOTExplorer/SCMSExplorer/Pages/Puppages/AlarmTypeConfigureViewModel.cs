using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BaseDataBase;
using SYC.Common;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class AlarmTypeConfigureViewModel : AutoScreen
{
	public class AlarmTypeItem
	{
		public int NO { get; set; }

		public Guid ID { get; set; }

		public string AlarmType { get; set; }

		public string OldAlarmType { get; set; }
	}

	private DataGrid DataGrid;

	public ChangeAlarmType ChangeAlarmTypeList = new ChangeAlarmType();

	private AlarmTypeItem m_currentAlarmType;

	private int falg_AlarmType;

	public AlarmTypeItem CurrentAlarmType
	{
		get
		{
			return m_currentAlarmType;
		}
		set
		{
			if (m_currentAlarmType != value)
			{
				m_currentAlarmType = value;
				OnPropertyChanged("CurrentAlarmType");
			}
		}
	}

	public ObservableCollection<AlarmTypeItem> AlarmTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AlarmTypeList");
			}
		}
	}

	public AlarmTypeConfigureViewModel()
	{
		InitDataList();
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	public void AddDefaultItem()
	{
		int listMaxNO = GetListMaxNO();
		AlarmTypeItem item = new AlarmTypeItem
		{
			NO = listMaxNO + 1,
			ID = Guid.NewGuid()
		};
		AlarmTypeList.Add(item);
	}

	public void Delete()
	{
		if (CurrentAlarmType == null || SYCMessageBox.Show($"确定删除<{CurrentAlarmType.AlarmType}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		int num;
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			num = baseDbContext.scmsAlarm.Count();
		}
		if (AlarmTypeList.Count < 2 && num > 0)
		{
			SYCMessageBox.Show("删除失败，报警类别不可为空！");
			return;
		}
		AlarmTypeItem alarmTypeItem = AlarmTypeList.SingleOrDefault((AlarmTypeItem l) => l.ID == CurrentAlarmType.ID);
		if (alarmTypeItem != null)
		{
			AlarmTypeList.Remove(alarmTypeItem);
		}
		int num2 = 1;
		foreach (AlarmTypeItem alarmType in AlarmTypeList)
		{
			alarmType.NO = num2;
			num2++;
		}
		RefreshDataGrid();
	}

	public void PreviewGotKeyboardFocus_AlarmType(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_AlarmType = 0;
	}

	public void PreviewLostKeyboardFocus_AlarmType(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (CurrentAlarmType == null || falg_AlarmType != 0)
		{
			return;
		}
		string string_TextBox = CurrentAlarmType.AlarmType;
		if (string.IsNullOrEmpty(string_TextBox))
		{
			return;
		}
		if (!StringCheckHelper.ChineseNoLengthSpecialEmptyCharacter(string_TextBox, out var Info))
		{
			SYCMessageBox.Show("类型格式错误，" + Info);
			(sender as TextBox).Text = "";
			return;
		}
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			if ((from l in baseDbContext.scmsAlarmType
				where l.tName == string_TextBox
				select l.tName).ToList().Count() > 0 && string_TextBox != CurrentAlarmType.OldAlarmType)
			{
				SYCMessageBox.Show("数据库中已存在类型< " + string_TextBox + " >，请重新输入！");
				(sender as TextBox).Text = "";
				return;
			}
			if ((from l in AlarmTypeList
				where l.AlarmType == string_TextBox
				select l.AlarmType).ToList().Count() > 1)
			{
				SYCMessageBox.Show("表格中类型< " + string_TextBox + " >存在重复值，请重新输入！");
				(sender as TextBox).Text = "";
				return;
			}
		}
		falg_AlarmType = 1;
	}

	public void DataGridNumber_Ascending()
	{
		IOrderedEnumerable<AlarmTypeItem> collection = from u in AlarmTypeList.ToList()
			orderby u.NO
			select u;
		AlarmTypeList = new ObservableCollection<AlarmTypeItem>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<AlarmTypeItem> collection = from u in AlarmTypeList.ToList()
			orderby u.NO descending
			select u;
		AlarmTypeList = new ObservableCollection<AlarmTypeItem>(collection);
	}

	public void DataGridAlarmType_Ascending()
	{
		IOrderedEnumerable<AlarmTypeItem> collection = from u in AlarmTypeList.ToList()
			orderby u.AlarmType
			select u;
		AlarmTypeList = new ObservableCollection<AlarmTypeItem>(collection);
	}

	public void DataGridAlarmType_Descending()
	{
		IOrderedEnumerable<AlarmTypeItem> collection = from u in AlarmTypeList.ToList()
			orderby u.AlarmType descending
			select u;
		AlarmTypeList = new ObservableCollection<AlarmTypeItem>(collection);
	}

	public void InitDataList()
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		List<AlarmTypeItem> list = new List<AlarmTypeItem>();
		List<scmsAlarmType> list2 = baseDbContext.scmsAlarmType.OrderBy((scmsAlarmType l) => l.tNO).ToList();
		if (list2 != null)
		{
			int num = 1;
			foreach (scmsAlarmType item in list2)
			{
				list.Add(new AlarmTypeItem
				{
					NO = num,
					ID = item.tId,
					AlarmType = item.tName,
					OldAlarmType = item.tName
				});
				num++;
			}
		}
		if (list.Count == 0)
		{
			list.Add(new AlarmTypeItem
			{
				NO = 1,
				ID = Guid.NewGuid()
			});
		}
		AlarmTypeList = new ObservableCollection<AlarmTypeItem>(list);
	}

	public void DataGridCommitEdit()
	{
		if (DataGrid != null)
		{
			DataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshDataGrid()
	{
		if (DataGrid != null)
		{
			DataGridCommitEdit();
			DataGrid.Items.Refresh();
		}
	}

	public int GetListMaxNO()
	{
		if (AlarmTypeList == null)
		{
			return 0;
		}
		if (AlarmTypeList.Count == 0)
		{
			return 0;
		}
		return AlarmTypeList.Max((AlarmTypeItem l) => l.NO);
	}

	public void SaveAndCloseWindow()
	{
		DataGridCommitEdit();
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			List<Guid> list = AlarmTypeList.Select((AlarmTypeItem l) => l.ID).ToList();
			List<Guid> list2 = baseDbContext.scmsAlarmType.Select((scmsAlarmType l) => l.tId).ToList();
			List<Guid> list3 = list2;
			if (list != null && list2 != null)
			{
				list3 = list2.Except(list).ToList();
			}
			foreach (Guid item in list3)
			{
				scmsAlarmType scmsAlarmType2 = baseDbContext.scmsAlarmType.SingleOrDefault((scmsAlarmType l) => l.tId == item);
				if (scmsAlarmType2 != null)
				{
					ChangeAlarmTypeList.DeleteList.Add(new scmsAlarmType
					{
						tId = scmsAlarmType2.tId,
						tName = scmsAlarmType2.tName
					});
					baseDbContext.scmsAlarmType.Remove(scmsAlarmType2);
				}
			}
			if (AlarmTypeList != null)
			{
				foreach (AlarmTypeItem type in AlarmTypeList)
				{
					if (type.AlarmType == null)
					{
						continue;
					}
					string text = type.AlarmType.Trim();
					if (string.IsNullOrEmpty(text))
					{
						continue;
					}
					scmsAlarmType scmsAlarmType3 = baseDbContext.scmsAlarmType.SingleOrDefault((scmsAlarmType l) => l.tId == type.ID);
					if (scmsAlarmType3 != null)
					{
						if (scmsAlarmType3.tName != type.AlarmType)
						{
							ChangeAlarmTypeList.ModifyList.Add(new scmsAlarmType
							{
								tId = scmsAlarmType3.tId,
								tName = scmsAlarmType3.tName
							});
						}
						scmsAlarmType3.tName = type.AlarmType;
					}
					else
					{
						scmsAlarmType3 = new scmsAlarmType
						{
							tId = type.ID,
							tNO = type.NO,
							tName = text
						};
						baseDbContext.scmsAlarmType.Add(scmsAlarmType3);
					}
				}
			}
			baseDbContext.SaveChanges();
		}
		RequestClose(true);
	}
}
