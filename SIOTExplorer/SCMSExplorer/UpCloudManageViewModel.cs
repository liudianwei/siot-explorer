using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Microsoft.Win32;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SCMSExplorer.Pages.Puppages;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer;

public class UpCloudManageViewModel : Stylet.Screen
{
	public class UpCloudVariableDataItem
	{
		public int Number { get; set; }

		public Guid ID { get; set; }

		public string CouldName { get; set; }

		public string VariableName { get; set; }

		public string Desc { get; set; }

		public string DataType { get; set; }

		public string LastName { get; set; }
	}

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public System.Windows.Controls.DataGrid dataGrid;

	public Grid grid;

	private readonly Guid _siotId;

	private readonly Guid _systemVariableGroupId;

	private int falg_CouldName;

	private int falg_VariableName;

	public Guid CloudDeviceID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("CloudDeviceID");
			}
		}
	}

	public UpCloudVariableDataItem CurrentUpCloudDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentUpCloudDataItem");
			}
		}
	}

	public ObservableCollection<UpCloudVariableDataItem> DataItems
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

	public Visibility GridLoad_Visibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("GridLoad_Visibility");
			}
		}
	}

	public string tips
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("tips");
			}
		}
	}

	public UpCloudManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, Guid CloudDeviceID, Guid siotId, Guid systemVariableGroupId)
	{
		DataItems = new ObservableCollection<UpCloudVariableDataItem>();
		GridLoad_Visibility = Visibility.Collapsed;
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		this.CloudDeviceID = CloudDeviceID;
		_siotId = siotId;
		_systemVariableGroupId = systemVariableGroupId;
		InitSheetSource();
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as System.Windows.Controls.DataGrid;
	}

	public void Grid_Loaded(object sender, RoutedEventArgs e)
	{
		grid = sender as Grid;
	}

	public void Add()
	{
		StartEdited();
		int number = DataItems.Count() + 1;
		DataItems.Add(new UpCloudVariableDataItem
		{
			Number = number
		});
	}

	public void Delete()
	{
		int indexselect = dataGrid.SelectedIndex;
		if (indexselect == -1)
		{
			SYCMessageBox.Show("请选择要删除的变量");
			return;
		}
		GridLoad_Visibility = Visibility.Visible;
		Storyboard storyboard = grid.Resources["Storyboard_Loaded"] as Storyboard;
		grid.BeginStoryboard(storyboard);
		IList selectItems = dataGrid.SelectedItems;
		Task.Factory.StartNew(() =>
		{
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				tips = $"获取数据";
				DoEvents();
			});
			List<UpCloudVariableDataItem> list = new List<UpCloudVariableDataItem>();
			foreach (object item2 in selectItems)
			{
				list.Add(item2 as UpCloudVariableDataItem);
			}
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				Dictionary<Guid, scmsCloudVariable> dictionary = nodeDbContext.scmsCloudVariable.Where((scmsCloudVariable l) => l.dId == CloudDeviceID).ToDictionary((scmsCloudVariable l) => l.vId);
				int num = 1;
				List<scmsCloudVariable> list2 = new List<scmsCloudVariable>();
				foreach (UpCloudVariableDataItem item3 in list)
				{
					System.Windows.Application.Current.Dispatcher.Invoke(() =>
					{
						tips = $"删除{num++}/{list.Count}";
						DoEvents();
					});
					if (dictionary.ContainsKey(item3.ID))
					{
						list2.Add(dictionary[item3.ID]);
					}
				}
				nodeDbContext.scmsCloudVariable.RemoveRange(list2);
				nodeDbContext.SaveChanges();
			}
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				tips = $"更新中";
				DoEvents();
				if (indexselect >= 0 && indexselect < DataItems.Count)
				{
					foreach (UpCloudVariableDataItem item in list)
					{
						UpCloudVariableDataItem upCloudVariableDataItem = DataItems.SingleOrDefault((UpCloudVariableDataItem l) => l.Number == item.Number);
						if (upCloudVariableDataItem != null)
						{
							DataItems.Remove(upCloudVariableDataItem);
						}
					}
				}
				tips = $"保存中";
				DoEvents();
				int num2 = 1;
				foreach (UpCloudVariableDataItem dataItem in DataItems)
				{
					dataItem.Number = num2;
					num2++;
				}
				RefreshDataGrid();
				FinishEdited();
				storyboard.Stop();
				GridLoad_Visibility = Visibility.Collapsed;
				SYCMessageBox.Show("删除成功");
			});
		});
	}

	public void Save()
	{
		if (DataItems.Count == 0)
		{
			return;
		}
		GridLoad_Visibility = Visibility.Visible;
		Storyboard storyboard = grid.Resources["Storyboard_Loaded"] as Storyboard;
		grid.BeginStoryboard(storyboard);
		Task.Factory.StartNew(() =>
		{
			try
			{
				HashSet<string> hashSet = new HashSet<string>();
				int num = 1;
				using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
				List<scmsCloudVariable> source = nodeDbContext.scmsCloudVariable.ToList();
				Dictionary<string, scmsVariable> dictionary = nodeDbContext.scmsVariable.AsNoTracking().ToDictionary((scmsVariable l) => l.vName);
				Dictionary<string, scmsInnerVariable> dictionary2 = nodeDbContext.scmsInnerVariable.AsNoTracking().ToDictionary((scmsInnerVariable l) => l.vName);
				for (int num2 = 0; num2 < DataItems.Count; num2++)
				{
					int number = DataItems[num2].Number;
					string name = DataItems[num2].CouldName;
					System.Windows.Application.Current.Dispatcher.Invoke(() =>
					{
						tips = $"校验{num++}/{DataItems.Count}";
						DoEvents();
					});
					if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(DataItems[num2].VariableName))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("【序号】为<" + number + ">的云变量< " + name + " > 缺少配置信息！");
						return;
					}
					if (!StringCheckHelper.JudgeUpCloudVariableNameFormat(name, out var Info))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("【序号】为<" + number + ">的云变量<" + name + " >云变量名格式错误，" + Info + "！");
						return;
					}
					if (hashSet.Contains(name))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("云变量名< " + name + " >在表中存在重复值，请核对！");
						return;
					}
					hashSet.Add(name);
					if (source.Any((scmsCloudVariable l) => l.CloudVariableName == name && l.dId != CloudDeviceID))
					{
						storyboard.Stop();
						GridLoad_Visibility = Visibility.Collapsed;
						SYCMessageBox.Show("【序号】为<" + number + ">的云变量<" + name + " >在其它设备中已存在重复值，请核对！");
						return;
					}
					if (!dictionary.ContainsKey(DataItems[num2].VariableName) && !dictionary2.ContainsKey(DataItems[num2].VariableName))
					{
						StopAnimation(storyboard);
						SYCMessageBox.Show("【序号】为<" + number + ">的变量名<" + DataItems[num2].VariableName + " >不存在，请重新输入！");
						return;
					}
				}
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					tips = "写入变量";
					DoEvents();
				});
				long num3 = WholeImportHelper.GetTimeStamp();
				num = 1;
				int i;
				for (i = 0; i < DataItems.Count; i++)
				{
					System.Windows.Application.Current.Dispatcher.Invoke(() =>
					{
						tips = $"写入{num++}/{DataItems.Count}";
						DoEvents();
					});
					scmsCloudVariable scmsCloudVariable2 = source.SingleOrDefault((scmsCloudVariable l) => l.vId == DataItems[i].ID);
					if (scmsCloudVariable2 != null)
					{
						scmsCloudVariable2.CloudVariableName = DataItems[i].CouldName;
						scmsCloudVariable2.VariableName = DataItems[i].VariableName;
					}
					else
					{
						scmsCloudVariable entity = new scmsCloudVariable
						{
							vId = Guid.NewGuid(),
							dId = CloudDeviceID,
							CloudVariableName = DataItems[i].CouldName,
							VariableName = DataItems[i].VariableName,
							AddTime = num3
						};
						nodeDbContext.scmsCloudVariable.Add(entity);
						num3++;
					}
				}
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					tips = "保存中";
					DoEvents();
				});
				nodeDbContext.SaveChanges();
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					FinishEdited();
					InitSheetSource();
					storyboard.Stop();
					GridLoad_Visibility = Visibility.Collapsed;
					SYCMessageBox.Show("保存成功");
				});
			}
			catch (Exception exception)
			{
				SYCLog.Error("保存变量信息失败", exception);
				StopAnimation(storyboard);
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
		new List<scmsVariable>();
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
		openFileDialog.Multiselect = true;
		openFileDialog.Title = "请选择文件";
		openFileDialog.Filter = "Excel(*.xls)|*.xls";
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		GridLoad_Visibility = Visibility.Visible;
		Storyboard storyboard = grid.Resources["Storyboard_Loaded"] as Storyboard;
		grid.BeginStoryboard(storyboard);
		string fileName = openFileDialog.FileName;
		_ = openFileDialog.SafeFileName;
		try
		{
			File.OpenWrite(fileName).Close();
		}
		catch
		{
			storyboard.Stop();
			GridLoad_Visibility = Visibility.Collapsed;
			SYCMessageBox.Show("文件被占用！");
			return;
		}
		string text = Path.GetExtension(fileName).ToLower();
		FileStream fileStream = File.OpenRead(fileName);
		IWorkbook workbook = ((!text.Contains("xlsx")) ? ((IWorkbook)new HSSFWorkbook(fileStream)) : ((IWorkbook)new XSSFWorkbook((Stream)fileStream)));
		fileStream.Close();
		ISheet sheetAt = workbook.GetSheetAt(0);
		int lastRowNum = sheetAt.LastRowNum;
		HashSet<string> hashSet = new HashSet<string>();
		List<scmsCloudVariable> list = new List<scmsCloudVariable>();
		int num = -1;
		int num2 = -1;
		IRow row = sheetAt.GetRow(0);
		for (int i = 0; i < 5; i++)
		{
			if (row.GetCell(i) != null)
			{
				if (row.GetCell(i).ToString() == "云变量名")
				{
					num = i;
				}
				else if (row.GetCell(i).ToString() == "变量名")
				{
					num2 = i;
				}
			}
		}
		if (num == -1 || num2 == -1)
		{
			System.Windows.Application.Current.Dispatcher.Invoke(() =>
			{
				storyboard.Stop();
				GridLoad_Visibility = Visibility.Collapsed;
			});
			string text2 = $"导入表格表头格式不正确，导入失败！";
			SYCMessageBox.Show(text2);
			SYCLog.Info(text2);
			return;
		}
		try
		{
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				List<scmsCloudVariable> source = nodeDbContext.scmsCloudVariable.ToList();
				Dictionary<string, scmsVariable> dictionary = nodeDbContext.scmsVariable.AsNoTracking().ToDictionary((scmsVariable l) => l.vName);
				Dictionary<string, scmsInnerVariable> dictionary2 = nodeDbContext.scmsInnerVariable.AsNoTracking().ToDictionary((scmsInnerVariable l) => l.vName);
				for (int num3 = 1; num3 <= sheetAt.LastRowNum; num3++)
				{
					tips = "读入" + num3 + "/" + lastRowNum;
					DoEvents();
					IRow row2 = sheetAt.GetRow(num3);
					if (row2 == null)
					{
						continue;
					}
					ICell cell = row2.GetCell(num);
					string cloudName = ((cell == null) ? "" : cell.ToString().Trim());
					ICell cell2 = row2.GetCell(num2);
					string text3 = ((cell2 == null) ? "" : cell2.ToString().Trim());
					DoEvents();
					tips = "检查字段";
					if (!string.IsNullOrEmpty(cloudName) || !string.IsNullOrEmpty(text3))
					{
						if (string.IsNullOrEmpty(cloudName) || string.IsNullOrEmpty(text3))
						{
							storyboard.Stop();
							GridLoad_Visibility = Visibility.Collapsed;
							SYCMessageBox.Show("导入表格第<" + num3 + ">行字段【云变量名】或【变量名】不可为空！");
							return;
						}
						if (!StringCheckHelper.JudgeUpCloudVariableNameFormat(cloudName, out var Info))
						{
							storyboard.Stop();
							GridLoad_Visibility = Visibility.Collapsed;
							SYCMessageBox.Show("导入表格第<" + num3 + ">行【云变量名】格式错误，" + Info + "！");
							return;
						}
						if (hashSet.Contains(cloudName))
						{
							storyboard.Stop();
							GridLoad_Visibility = Visibility.Collapsed;
							SYCMessageBox.Show("导入表格第<" + num3 + ">行【云变量名】< " + cloudName + " >在导入表中存在重复值，请核对！");
							return;
						}
						hashSet.Add(cloudName);
						if (source.Any((scmsCloudVariable l) => l.CloudVariableName == cloudName && l.dId != CloudDeviceID))
						{
							storyboard.Stop();
							GridLoad_Visibility = Visibility.Collapsed;
							SYCMessageBox.Show("导入表格第<" + num3 + ">行【云变量名】< " + cloudName + " >在其它设备中已存在重复值，请核对！");
							return;
						}
						if (!dictionary.ContainsKey(text3) && !dictionary2.ContainsKey(text3))
						{
							storyboard.Stop();
							GridLoad_Visibility = Visibility.Collapsed;
							SYCMessageBox.Show("导入表格第<" + num3 + ">行【云变量名】<" + cloudName + "> 的【上云变量】<" + text3 + "> 不存在，请核对!");
							return;
						}
						scmsCloudVariable scmsCloudVariable2 = new scmsCloudVariable();
						scmsCloudVariable2.vId = Guid.NewGuid();
						scmsCloudVariable2.dId = CloudDeviceID;
						scmsCloudVariable2.CloudVariableName = cloudName;
						scmsCloudVariable2.VariableName = text3;
						list.Add(scmsCloudVariable2);
					}
				}
				_ = string.Empty;
				tips = "写入变量";
				DoEvents();
				long num4 = WholeImportHelper.GetTimeStamp();
				foreach (scmsCloudVariable item in list)
				{
					scmsCloudVariable scmsCloudVariable3 = source.SingleOrDefault((scmsCloudVariable l) => l.dId == CloudDeviceID && l.CloudVariableName == item.CloudVariableName);
					if (scmsCloudVariable3 != null)
					{
						scmsCloudVariable3.VariableName = item.VariableName;
						continue;
					}
					item.AddTime = num4;
					nodeDbContext.scmsCloudVariable.Add(item);
					num4++;
				}
				nodeDbContext.SaveChanges();
			}
			InitSheetSource();
			storyboard.Stop();
			GridLoad_Visibility = Visibility.Collapsed;
		}
		catch (Exception exception)
		{
			storyboard.Stop();
			GridLoad_Visibility = Visibility.Collapsed;
			SYCMessageBox.Show("导入数据失败，请联系管理员！");
			SYCLog.Error("导入变量表格数据失败！", exception);
		}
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
			HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
			ISheet sheet = hSSFWorkbook.CreateSheet("joye.net");
			IRow row = sheet.CreateRow(0);
			row.CreateCell(0).SetCellValue("序号");
			row.CreateCell(1).SetCellValue("云变量名");
			row.CreateCell(2).SetCellValue("变量名");
			row.CreateCell(3).SetCellValue("数据类型");
			row.CreateCell(4).SetCellValue("变量描述");
			int num = 1;
			foreach (UpCloudVariableDataItem dataItem in DataItems)
			{
				IRow row2 = sheet.CreateRow(num);
				row2.CreateCell(0).SetCellValue(dataItem.Number);
				row2.CreateCell(1).SetCellValue(dataItem.CouldName);
				row2.CreateCell(2).SetCellValue(dataItem.VariableName);
				row2.CreateCell(3).SetCellValue(dataItem.DataType);
				row2.CreateCell(4).SetCellValue(dataItem.Desc);
				num++;
			}
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			FileStream fileStream = File.OpenWrite(fileName);
			hSSFWorkbook.Write(fileStream);
			fileStream.Close();
			SYCMessageBox.Show("导出成功！");
		}
		catch (Exception exception)
		{
			SYCLog.Error("导出上云点表出错", exception);
			SYCMessageBox.Show("导出失败！");
		}
	}

	public void SelectVariable()
	{
		DataGridCommitEdit();
		StartEdited();
		CommonVariableChoseViewModel commonVariableChoseViewModel = new CommonVariableChoseViewModel(new List<string>(), _siotId, _systemVariableGroupId);
		if (WindowManager.ShowDialog(commonVariableChoseViewModel) != true)
		{
			return;
		}
		if (string.IsNullOrEmpty(CurrentUpCloudDataItem.CouldName))
		{
			string string_name = commonVariableChoseViewModel.SelectedItems[0].VariableName;
			List<UpCloudVariableDataItem> list = DataItems.Where((UpCloudVariableDataItem u) => u.CouldName == string_name).ToList();
			List<scmsCloudVariable> list2 = new List<scmsCloudVariable>();
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
			{
				list2 = nodeDbContext.scmsCloudVariable.Where((scmsCloudVariable u) => u.VariableName == string_name && u.dId == CloudDeviceID).ToList();
			}
			if ((list2.Count > 0 || list.Count > 0) && string_name != CurrentUpCloudDataItem.CouldName)
			{
				SYCMessageBox.Show("云变量名 <" + string_name + "> 已存在,停止批量新增!");
				return;
			}
			CurrentUpCloudDataItem.CouldName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
		}
		CurrentUpCloudDataItem.VariableName = commonVariableChoseViewModel.SelectedItems[0].VariableName;
		CurrentUpCloudDataItem.DataType = commonVariableChoseViewModel.SelectedItems[0].VariableDataType;
		CurrentUpCloudDataItem.Desc = commonVariableChoseViewModel.SelectedItems[0].VariableDesc;
		if (commonVariableChoseViewModel.SelectedItems.Count > 1)
		{
			for (int num = 1; num < commonVariableChoseViewModel.SelectedItems.Count; num++)
			{
				int count = DataItems.Count;
				string string_name2 = commonVariableChoseViewModel.SelectedItems[num].VariableName;
				List<UpCloudVariableDataItem> list3 = DataItems.Where((UpCloudVariableDataItem u) => u.CouldName == string_name2).ToList();
				List<scmsCloudVariable> list4 = new List<scmsCloudVariable>();
				using (NodeDbContext nodeDbContext2 = new NodeDbContext(_siotId))
				{
					list4 = nodeDbContext2.scmsCloudVariable.Where((scmsCloudVariable u) => u.VariableName == string_name2 && u.dId == CloudDeviceID).ToList();
				}
				if (list4.Count > 0 || list3.Count > 0)
				{
					SYCMessageBox.Show("云变量名 <" + string_name2 + "> 已存在,停止批量新增!");
					return;
				}
				DataItems.Add(new UpCloudVariableDataItem
				{
					Number = count + 1
				});
				DataItems[count].VariableName = commonVariableChoseViewModel.SelectedItems[num].VariableName;
				DataItems[count].DataType = commonVariableChoseViewModel.SelectedItems[num].VariableDataType;
				DataItems[count].Desc = commonVariableChoseViewModel.SelectedItems[num].VariableDesc;
				DataItems[count].CouldName = string_name2;
			}
		}
		RefreshDataGrid();
	}

	public void PreviewGotKeyboardFocus_CouldName(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_CouldName = 0;
	}

	public void PreviewLostKeyboardFocus_CouldName(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (CurrentUpCloudDataItem == null || falg_CouldName != 0)
		{
			return;
		}
		StartEdited();
		string string_TextBox = CurrentUpCloudDataItem.CouldName;
		if (string.IsNullOrEmpty(string_TextBox))
		{
			SYCMessageBox.Show("云变量名不可为空，请重新输入！");
			falg_CouldName = 1;
			return;
		}
		if (!StringCheckHelper.JudgeUpCloudVariableNameFormat(string_TextBox, out var Info))
		{
			SYCMessageBox.Show(Info);
			(sender as System.Windows.Controls.TextBox).Text = CurrentUpCloudDataItem.LastName;
			falg_CouldName = 1;
			return;
		}
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			List<UpCloudVariableDataItem> list = DataItems.Where((UpCloudVariableDataItem u) => u.CouldName == string_TextBox).ToList();
			List<scmsCloudVariable> list2 = nodeDbContext.scmsCloudVariable.Where((scmsCloudVariable u) => u.CloudVariableName == string_TextBox && u.dId == CloudDeviceID).ToList();
			if (list.Count > 1)
			{
				SYCMessageBox.Show("云变量名<" + string_TextBox + ">已存在在表中,请重新输入！");
				(sender as System.Windows.Controls.TextBox).Text = CurrentUpCloudDataItem.LastName;
			}
			else if (list2.Count > 0 && CurrentUpCloudDataItem.LastName != string_TextBox)
			{
				SYCMessageBox.Show("云变量名<" + string_TextBox + ">已存在,请重新输入！");
				(sender as System.Windows.Controls.TextBox).Text = CurrentUpCloudDataItem.LastName;
			}
		}
		falg_CouldName = 1;
	}

	public void PreviewGotKeyboardFocus_VariableName(object sender, KeyboardFocusChangedEventArgs e)
	{
		falg_VariableName = 0;
	}

	public void PreviewLostKeyboardFocus_VariableName(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (CurrentUpCloudDataItem == null || falg_VariableName != 0)
		{
			return;
		}
		StartEdited();
		string string_TextBox2 = CurrentUpCloudDataItem.VariableName;
		if (string.IsNullOrEmpty(string_TextBox2))
		{
			SYCMessageBox.Show("变量名不可为空，请重新输入！");
			falg_VariableName = 1;
			return;
		}
		NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		List<scmsVariable> list = nodeDbContext.scmsVariable.Where((scmsVariable u) => u.vName == string_TextBox2).ToList();
		List<scmsInnerVariable> list2 = nodeDbContext.scmsInnerVariable.Where((scmsInnerVariable u) => u.vName == string_TextBox2).ToList();
		if (list.Count > 0)
		{
			if (CurrentUpCloudDataItem.DataType != list[0].vDataType || CurrentUpCloudDataItem.Desc != list[0].vDesc)
			{
				CurrentUpCloudDataItem.DataType = list[0].vDataType;
				CurrentUpCloudDataItem.Desc = list[0].vDesc;
				RefreshDataGrid();
			}
		}
		else if (list2.Count > 0)
		{
			if (CurrentUpCloudDataItem.DataType != list2[0].vDataType || CurrentUpCloudDataItem.Desc != list2[0].vDesc)
			{
				CurrentUpCloudDataItem.DataType = list2[0].vDataType;
				CurrentUpCloudDataItem.Desc = list2[0].vDesc;
				RefreshDataGrid();
			}
		}
		else
		{
			SYCMessageBox.Show("该变量不存在，请重新输入");
			if ((sender as System.Windows.Controls.TextBox).Text != "" || CurrentUpCloudDataItem.DataType != "" || CurrentUpCloudDataItem.Desc != "")
			{
				(sender as System.Windows.Controls.TextBox).Text = "";
				CurrentUpCloudDataItem.DataType = "";
				CurrentUpCloudDataItem.Desc = "";
				RefreshDataGrid();
			}
		}
		falg_VariableName = 1;
	}

	public void DataGridNumber_Ascending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.Number
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.Number descending
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.CouldName
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.CouldName descending
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridCouldName_Ascending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableName
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridCouldName_Descending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.VariableName descending
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.DataType
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.DataType descending
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridDescription_Ascending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.Desc
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridDescription_Descending()
	{
		IOrderedEnumerable<UpCloudVariableDataItem> collection = from u in DataItems.ToList()
			orderby u.Desc descending
			select u;
		DataItems = new ObservableCollection<UpCloudVariableDataItem>(collection);
	}

	public void DataGridCommitEdit()
	{
		if (dataGrid != null)
		{
			dataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshDataGrid()
	{
		if (dataGrid != null)
		{
			DataGridCommitEdit();
			dataGrid.Items.Refresh();
		}
	}

	public void InitSheetSource()
	{
		DataItems.Clear();
		NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		List<scmsVariable> source = nodeDbContext.scmsVariable.ToList();
		List<scmsInnerVariable> source2 = nodeDbContext.scmsInnerVariable.ToList();
		List<scmsCloudVariable> list = (from l in nodeDbContext.scmsCloudVariable
			where l.dId == CloudDeviceID
			orderby l.AddTime
			select l).ToList();
		int num = 0;
		if (list.Count() <= 0)
		{
			return;
		}
		int num2 = 1;
		foreach (scmsCloudVariable item in list)
		{
			_ = Guid.Empty;
			string dataType = "";
			string variableName = "";
			string desc = "";
			scmsVariable scmsVariable2 = source.SingleOrDefault((scmsVariable l) => l.vName == item.VariableName);
			if (scmsVariable2 == null)
			{
				scmsInnerVariable scmsInnerVariable2 = source2.SingleOrDefault((scmsInnerVariable l) => l.vName == item.VariableName);
				if (scmsInnerVariable2 != null)
				{
					_ = scmsInnerVariable2.vId;
					dataType = scmsInnerVariable2.vDataType;
					variableName = scmsInnerVariable2.vName;
					desc = scmsInnerVariable2.vDesc;
				}
				else
				{
					num = 1;
				}
			}
			else
			{
				_ = scmsVariable2.vId;
				dataType = scmsVariable2.vDataType;
				variableName = scmsVariable2.vName;
				desc = scmsVariable2.vDesc;
			}
			DataItems.Add(new UpCloudVariableDataItem
			{
				Number = num2,
				ID = item.vId,
				CouldName = item.CloudVariableName,
				VariableName = variableName,
				Desc = desc,
				DataType = dataType,
				LastName = item.CloudVariableName
			});
			num2++;
		}
		if (num == 1)
		{
			SYCMessageBox.Show("某些变量已被修改或删除，请检查并重新选择上云变量！");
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
		return (((FrameworkElement)View).Parent as TabItem).Tag.ToString().EndsWith("*");
	}

	private void StopAnimation(Storyboard storyboard)
	{
		System.Windows.Application.Current.Dispatcher.Invoke(() =>
		{
			storyboard.Stop();
			GridLoad_Visibility = Visibility.Collapsed;
		});
	}
}
