using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class ImageAnimationViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	public class ImageTriggerItem
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Brush ConfigureColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));

		public List<string> ComboBoxList { get; set; }

		public string ID { get; set; }

		public string ElementName { get; set; }

		public string ImageName { get; set; } = "配置图片";

		public string ComboBoxSelectItem { get; set; }

		public string Compare { get; set; }

		public string TagID { get; set; }

		public string TagName { get; set; }

		public string TagDataType { get; set; }
	}

	private new Window MainWindow;

	private DataGrid TextDataGrid;

	private ImageTriggerItem m_currentTrigger;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark;

	public SelectVariableUCViewModel CurrentSelectVariableUCViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSelectVariableUCViewModel");
			}
		}
	}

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

	public ImageTriggerItem CurrentTrigger
	{
		get
		{
			return m_currentTrigger;
		}
		set
		{
			if (m_currentTrigger != value)
			{
				m_currentTrigger = value;
				OnPropertyChanged("CurrentTrigger");
				ClearTriggerListSelected();
			}
		}
	}

	public ObservableCollection<ImageTriggerItem> TriggerList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TriggerList");
			}
		}
	}

	public string DefaultImageAnimationItemImageName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DefaultImageAnimationItemImageName");
			}
		}
	}

	public ImageAnimationItem DefaultImageAnimationItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DefaultImageAnimationItem");
			}
		}
	}

	public ImageAnimationViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName)
	{
		DefaultImageAnimationItemImageName = "";
		Mark = "ImageAnimation";
		SYCLog.Info($"【{argElementName}】动态图控件进行动画配置");
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		LoadTriggerList();
		Mark = "ImageAnimation" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>());
	}

	~ImageAnimationViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	protected override void OnClose()
	{
		base.OnClose();
		SYCLog.Info($"【{CurrentElementName}】动态图控件退出动画配置");
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage == null || !(argMessage.Mark == Mark))
		{
			return;
		}
		if (CurrentTrigger != null)
		{
			if (CurrentTrigger.TagName != argMessage.TagName)
			{
				CurrentTrigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#a1f85a"));
			}
			CurrentTrigger.TagID = argMessage.TagID;
			CurrentTrigger.TagDataType = argMessage.TagDataType;
			CurrentTrigger.TagName = argMessage.TagName;
			CurrentTrigger.ComboBoxList = ConditionHelper.GetConditionList(argMessage.TagDataType);
			RefreshTextDataGrid();
		}
		else
		{
			SYCMessageBox.Show("请选择修改变量点的配置项！");
		}
	}

	public void TextDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		TextDataGrid = sender as DataGrid;
		TextDataGrid.SelectedIndex = 0;
	}

	public void SelectImage()
	{
		if (CurrentTrigger != null)
		{
			CurrentTrigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
			RefreshTextDataGrid();
			ImageManageViewModel imageManageViewModel = new ImageManageViewModel();
			if ((WindowManager.ShowDialog(imageManageViewModel) ?? true) && imageManageViewModel.CurrentImage != null)
			{
				CurrentTrigger.ImageName = imageManageViewModel.CurrentImage.ImageName;
				RefreshTextDataGrid();
			}
		}
	}

	public void DataGridCommitEdit()
	{
		if (TextDataGrid != null)
		{
			TextDataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshTextDataGrid()
	{
		if (TextDataGrid != null)
		{
			DataGridCommitEdit();
			TextDataGrid.Items.Refresh();
		}
	}

	public void LoadTriggerList()
	{
		TriggerList = new ObservableCollection<ImageTriggerItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		List<ImageAnimationItem> list = currentDesignerViewModel.ImageAnimationList.Where((ImageAnimationItem l) => l.ElementName == CurrentElementName && !l.IsDefault).ToList();
		if (list != null && list.Count > 0)
		{
			int num = TriggerList.Count;
			foreach (ImageAnimationItem item in list.OrderBy((ImageAnimationItem l) => l.NO))
			{
				num++;
				List<string> conditionList = ConditionHelper.GetConditionList(item.TagDataType);
				ImageTriggerItem imageTriggerItem = new ImageTriggerItem
				{
					NO = num,
					ComboBoxList = conditionList,
					ComboBoxSelectItem = item.Condition,
					ID = item.ID,
					ElementName = item.ElementName,
					ImageName = item.ImageName,
					Compare = item.Compare,
					TagID = item.TagID,
					TagName = item.TagName,
					TagDataType = item.TagDataType
				};
				if (imageTriggerItem.NO == 1)
				{
					imageTriggerItem.Up = false;
				}
				else if (imageTriggerItem.NO == list.Count)
				{
					imageTriggerItem.Down = false;
				}
				TriggerList.Add(imageTriggerItem);
			}
		}
		else
		{
			LoadDefaultTriggerList();
		}
		RefreshTriggerList();
		DefaultImageAnimationItem = currentDesignerViewModel.ImageAnimationList.SingleOrDefault((ImageAnimationItem l) => l.ElementName == CurrentElementName && l.IsDefault);
		if (DefaultImageAnimationItem != null)
		{
			DefaultImageAnimationItemImageName = DefaultImageAnimationItem.ImageName;
			return;
		}
		DefaultImageAnimationItemImageName = "DynamicPicture";
		DefaultImageAnimationItem = new ImageAnimationItem
		{
			IsDefault = true,
			ID = Guid.NewGuid().ToString(),
			ElementName = CurrentElementName,
			ImageName = DefaultImageAnimationItemImageName
		};
	}

	public void LoadDefaultTriggerList()
	{
		if (TriggerList != null)
		{
			ImageTriggerItem item = new ImageTriggerItem
			{
				NO = TriggerList.Count + 1,
				ComboBoxList = ConditionHelper.GetConditionList(),
				ComboBoxSelectItem = "==",
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				Compare = "1",
				TagName = "配置变量"
			};
			TriggerList.Add(item);
			item = new ImageTriggerItem
			{
				NO = TriggerList.Count + 1,
				ComboBoxList = ConditionHelper.GetConditionList(),
				ComboBoxSelectItem = "==",
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				Compare = "0",
				TagName = "配置变量"
			};
			TriggerList.Add(item);
			item = new ImageTriggerItem
			{
				NO = TriggerList.Count + 1,
				ComboBoxList = ConditionHelper.GetConditionList(),
				ComboBoxSelectItem = "==",
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName,
				Compare = "1",
				TagName = "配置变量"
			};
			TriggerList.Add(item);
		}
	}

	public int GetTriggerListMaxNO()
	{
		if (TriggerList == null)
		{
			return 0;
		}
		if (TriggerList.Count == 0)
		{
			return 0;
		}
		return TriggerList.Max((ImageTriggerItem l) => l.NO);
	}

	public void AddDefaultTriggerItem()
	{
		if (TriggerList != null)
		{
			int triggerListMaxNO = GetTriggerListMaxNO();
			List<string> conditionList = ConditionHelper.GetConditionList();
			ImageTriggerItem imageTriggerItem = new ImageTriggerItem
			{
				NO = triggerListMaxNO + 1,
				ComboBoxList = conditionList,
				ID = Guid.NewGuid().ToString(),
				ElementName = CurrentElementName
			};
			if (conditionList != null && conditionList.Count > 0)
			{
				imageTriggerItem.ComboBoxSelectItem = conditionList.FirstOrDefault();
			}
			TriggerList.Add(imageTriggerItem);
		}
	}

	public void DataGridAdd()
	{
		AddDefaultTriggerItem();
		RefreshTriggerList();
		int selectedIndex = -1;
		if (TriggerList != null)
		{
			int count = TriggerList.Count;
			if (count > 1)
			{
				selectedIndex = count - 1;
			}
		}
		TextDataGrid.SelectedIndex = selectedIndex;
	}

	public void RefreshTriggerList()
	{
		if (TriggerList == null || TriggerList.Count <= 0)
		{
			return;
		}
		int num = TriggerList.Min((ImageTriggerItem l) => l.NO);
		int num2 = TriggerList.Max((ImageTriggerItem l) => l.NO);
		foreach (ImageTriggerItem item in TriggerList.OrderBy((ImageTriggerItem l) => l.NO))
		{
			if (item.NO == num)
			{
				item.Up = false;
			}
			else
			{
				item.Up = true;
			}
			if (item.NO == num2)
			{
				item.Down = false;
			}
			else
			{
				item.Down = true;
			}
		}
		List<ImageTriggerItem> list = TriggerList.OrderBy((ImageTriggerItem l) => l.NO).ToList();
		TriggerList = new ObservableCollection<ImageTriggerItem>(list);
	}

	public void SetItemUp(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: ImageTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<ImageTriggerItem> enumerable = TriggerList.Where((ImageTriggerItem l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((ImageTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			ImageTriggerItem imageTriggerItem = TriggerList.SingleOrDefault((ImageTriggerItem l) => l.NO == index);
			ImageTriggerItem imageTriggerItem2 = TriggerList.SingleOrDefault((ImageTriggerItem l) => l.NO == exchangeIndex);
			if (imageTriggerItem != null && imageTriggerItem2 != null)
			{
				imageTriggerItem.NO = exchangeIndex;
				imageTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemDown(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: ImageTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		IEnumerable<ImageTriggerItem> enumerable = TriggerList.Where((ImageTriggerItem l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((ImageTriggerItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			ImageTriggerItem imageTriggerItem = TriggerList.SingleOrDefault((ImageTriggerItem l) => l.NO == index);
			ImageTriggerItem imageTriggerItem2 = TriggerList.SingleOrDefault((ImageTriggerItem l) => l.NO == exchangeIndex);
			if (imageTriggerItem != null && imageTriggerItem2 != null)
			{
				imageTriggerItem.NO = exchangeIndex;
				imageTriggerItem2.NO = index;
				RefreshTriggerList();
			}
		}
	}

	public void SetItemTop(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: ImageTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList == null)
		{
			return;
		}
		ImageTriggerItem imageTriggerItem = TriggerList.SingleOrDefault((ImageTriggerItem l) => l.NO == index);
		if (imageTriggerItem != null)
		{
			IEnumerable<ImageTriggerItem> enumerable = TriggerList.Where((ImageTriggerItem l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (ImageTriggerItem item in enumerable)
				{
					item.NO++;
				}
			}
			imageTriggerItem.NO = 1;
		}
		RefreshTriggerList();
	}

	public void SetItemBottom(object sender, RoutedEventArgs e)
	{
		DataGridCommitEdit();
		if (!(sender is Button { DataContext: ImageTriggerItem dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (TriggerList != null)
		{
			int num = TriggerList.Max((ImageTriggerItem l) => l.NO);
			ImageTriggerItem imageTriggerItem = TriggerList.SingleOrDefault((ImageTriggerItem l) => l.NO == index);
			if (imageTriggerItem != null)
			{
				imageTriggerItem.NO = num + 1;
			}
			RefreshTriggerList();
		}
	}

	public void Delete()
	{
		if (CurrentTrigger == null || SYCMessageBox.Show($"确定删除【{CurrentTrigger.ImageName}】<{CurrentTrigger.TagName}{CurrentTrigger.ComboBoxSelectItem}{CurrentTrigger.Compare}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		ImageTriggerItem imageTriggerItem = TriggerList.SingleOrDefault((ImageTriggerItem l) => l.ID == CurrentTrigger.ID);
		if (imageTriggerItem != null)
		{
			TriggerList.Remove(imageTriggerItem);
			RefreshTriggerList();
		}
		int num = 1;
		foreach (ImageTriggerItem trigger in TriggerList)
		{
			trigger.NO = num;
			num++;
		}
		RefreshTextDataGrid();
		if (TriggerList.Count == 0)
		{
			AddDefaultTriggerItem();
			TextDataGrid.SelectedIndex = 0;
		}
	}

	public void SelectDefaultImage()
	{
		CurrentTrigger = null;
		ImageManageViewModel imageManageViewModel = new ImageManageViewModel();
		if ((WindowManager.ShowDialog(imageManageViewModel) ?? true) && imageManageViewModel.CurrentImage != null)
		{
			DefaultImageAnimationItemImageName = imageManageViewModel.CurrentImage.ImageName;
		}
	}

	public void TagName_TextChanged()
	{
	}

	public void Confirm()
	{
		DataGridCommitEdit();
		if (TriggerList != null && TriggerList.Count > 0)
		{
			object argResult = null;
			string argInfoMessage = null;
			foreach (ImageTriggerItem trigger in TriggerList)
			{
				if (!string.IsNullOrEmpty(trigger.TagID) || !string.IsNullOrEmpty(trigger.Compare))
				{
					if (string.IsNullOrEmpty(trigger.TagID))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">不存在（注意区分大小写），请重新输入！");
						return;
					}
					if (string.IsNullOrEmpty(trigger.Compare))
					{
						SYCMessageBox.Show("第" + trigger.NO + "行变量<" + trigger.TagName + ">数值不能为空，请重新输入！");
						return;
					}
					if (!ProtocolDataType.DataConvert(trigger.TagDataType, trigger.Compare, out argResult, out argInfoMessage))
					{
						argInfoMessage = ((argInfoMessage != null) ? $"【序号】<{trigger.NO}>的行比较值与变量类型不匹配！{argInfoMessage}" : $"【序号】<{trigger.NO}>的行比较值与变量类型不匹配！");
						SYCMessageBox.Show(argInfoMessage);
						return;
					}
					if (argResult != null)
					{
						trigger.Compare = argResult.ToString();
					}
				}
			}
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			if (TriggerList != null)
			{
				List<string> list = TriggerList.Select((ImageTriggerItem l) => l.ID).ToList();
				List<string> list2 = (from l in currentDesignerViewModel.ImageAnimationList
					where l.ElementName == CurrentElementName && !l.IsDefault
					select l.ID).ToList();
				List<string> list3 = list2;
				if (list != null && list2 != null)
				{
					list3 = list2.Except(list).ToList();
				}
				foreach (string item in list3)
				{
					ImageAnimationItem imageAnimationItem = currentDesignerViewModel.ImageAnimationList.SingleOrDefault((ImageAnimationItem l) => l.ID == item);
					if (imageAnimationItem != null)
					{
						currentDesignerViewModel.ImageAnimationList.Remove(imageAnimationItem);
					}
				}
				foreach (ImageTriggerItem item2 in TriggerList)
				{
					if (!string.IsNullOrEmpty(item2.ImageName) && !string.IsNullOrEmpty(item2.ComboBoxSelectItem) && !string.IsNullOrEmpty(item2.Compare) && !string.IsNullOrEmpty(item2.TagID))
					{
						ImageAnimationItem imageAnimationItem2 = currentDesignerViewModel.ImageAnimationList.SingleOrDefault((ImageAnimationItem l) => l.ID == item2.ID);
						if (imageAnimationItem2 == null)
						{
							imageAnimationItem2 = new ImageAnimationItem
							{
								ID = item2.ID,
								NO = item2.NO,
								ElementName = item2.ElementName,
								ImageName = item2.ImageName,
								Condition = item2.ComboBoxSelectItem,
								Compare = item2.Compare,
								TagID = item2.TagID,
								TagDataType = item2.TagDataType,
								TagName = item2.TagName
							};
							currentDesignerViewModel.ImageAnimationList.Add(imageAnimationItem2);
						}
						else
						{
							imageAnimationItem2.NO = item2.NO;
							imageAnimationItem2.ImageName = item2.ImageName;
							imageAnimationItem2.Condition = item2.ComboBoxSelectItem;
							imageAnimationItem2.Compare = item2.Compare;
							imageAnimationItem2.TagID = item2.TagID;
							imageAnimationItem2.TagDataType = item2.TagDataType;
							imageAnimationItem2.TagName = item2.TagName;
						}
					}
				}
			}
			ImageAnimationItem imageAnimationItem3 = currentDesignerViewModel.ImageAnimationList.SingleOrDefault((ImageAnimationItem l) => l.ElementName == CurrentElementName && l.IsDefault);
			if (imageAnimationItem3 != null)
			{
				imageAnimationItem3.ImageName = DefaultImageAnimationItemImageName;
			}
			else
			{
				DefaultImageAnimationItem.ImageName = DefaultImageAnimationItemImageName;
				currentDesignerViewModel.ImageAnimationList.Add(DefaultImageAnimationItem);
			}
		}
		RequestClose(true);
	}

	public void ClearTriggerListSelected()
	{
		if (TriggerList == null)
		{
			return;
		}
		foreach (ImageTriggerItem trigger in TriggerList)
		{
			trigger.ConfigureColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#46c4ff"));
		}
	}
}
