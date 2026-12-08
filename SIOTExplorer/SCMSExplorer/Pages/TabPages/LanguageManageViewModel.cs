using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using Chart.Bar.Data;
using Chart.Dashboard.Data;
using Chart.Line.Data;
using Chart.LineBar.Data;
using Chart.Pie.Data;
using CommonLanguageHelper;
using Microsoft.Win32;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using ProductFlow;
using SCMSExplorerData;
using SYC.AuthManager;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class LanguageManageViewModel : AutoUCScreen
{
	public class DataItem : ValidatingModelBase
	{
		public int No
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("No");
				}
			}
		}

		public string Module
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("Module");
				}
			}
		}

		public string Field
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("Field");
				}
			}
		}

		public string FieldType
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("FieldType");
				}
			}
		}

		public string Origin
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("Origin");
				}
			}
		}

		public string Chinese
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("Chinese");
				}
			}
		}

		public string MultiLanguage
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("MultiLanguage");
				}
			}
		}
	}

	private Dictionary<string, TreeData> TreeDataDic = new Dictionary<string, TreeData>();

	private List<DataItemJson> DataList;

	public ObservableCollection<TreeData> TreeDatas
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TreeDatas");
			}
		}
	}

	public string FilePath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FilePath");
			}
		}
	}

	public string CurrentFieldType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentFieldType");
			}
		}
	}

	public List<string> FieldTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("FieldTypeList");
			}
		}
	}

	public string KeyWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord");
			}
		}
	}

	public ObservableCollection<DataItem> Datas
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Datas");
			}
		}
	}

	public LanguageManageViewModel()
	{
		Datas = new ObservableCollection<DataItem>();
		DataList = new List<DataItemJson>();
		FilePath = ShellViewModel.ProjectPath + "\\Language\\MultiLanguage.json";
		Init();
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

	private void UpdateTreeData(TreeData argTreeData, bool argIsChecked)
	{
		foreach (TreeData child in argTreeData.Children)
		{
			child.IsChecked = argIsChecked;
			UpdateTreeData(child, argIsChecked);
		}
	}

	public void TreeViewItemPreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
	}

	public void TreeViewItemChecked(object sender, RoutedEventArgs e)
	{
	}

	public void TreeViewItemCheckedClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.CheckBox checkBox))
		{
			return;
		}
		TreeData treeData = checkBox.DataContext as TreeData;
		bool flag = treeData.IsChecked;
		foreach (TreeData child in treeData.Children)
		{
			child.IsChecked = flag;
			UpdateTreeData(child, flag);
		}
		for (TreeData parent = treeData.Parent; parent != null; parent = parent.Parent)
		{
			if (!flag)
			{
				parent.IsChecked = flag;
			}
			else
			{
				foreach (TreeData child2 in parent.Children)
				{
					if (!child2.IsChecked)
					{
						flag = false;
					}
				}
				parent.IsChecked = flag;
			}
		}
		Query();
	}

	private void Init()
	{
		RefreshTreeDatas();
		DataList = LanguageHelper.ReadJson(FilePath);
		RefreshDataList();
		RefreshFieldTypeList();
		NotSelect();
	}

	private bool GetAuthorization(string argName, AuthorizationRequiredModelKey argKey)
	{
		if (AuthorizationHelper.CheckModuleAuthorization(argKey.ToString()))
		{
			return true;
		}
		SYCLog.Info($"【{argName}】未授权！");
		return false;
	}

	private void RefreshTreeDatas()
	{
		List<TreeData> list = new List<TreeData>();
		TreeData treeData = new TreeData
		{
			ID = Guid.NewGuid(),
			Name = "画面制作",
			Children = new List<TreeData>()
		};
		list.Add(treeData);
		TreeDataDic[treeData.Name] = treeData;
		TreeData treeData2 = new TreeData
		{
			ID = Guid.NewGuid(),
			Name = "变量管理",
			Children = new List<TreeData>()
		};
		list.Add(treeData2);
		TreeDataDic[treeData2.Name] = treeData2;
		TreeData treeData3 = new TreeData
		{
			ID = Guid.NewGuid(),
			Name = "报警管理",
			Children = new List<TreeData>()
		};
		list.Add(treeData3);
		TreeDataDic[treeData3.Name] = treeData3;
		TreeData treeData4 = new TreeData
		{
			ID = Guid.NewGuid(),
			Name = "菜单管理",
			Children = new List<TreeData>()
		};
		list.Add(treeData4);
		TreeDataDic[treeData4.Name] = treeData4;
		if (GetAuthorization("配方管理", AuthorizationRequiredModelKey.Formula))
		{
			TreeData treeData5 = new TreeData
			{
				ID = Guid.NewGuid(),
				Name = "配方管理",
				Children = new List<TreeData>()
			};
			list.Add(treeData5);
			TreeDataDic[treeData5.Name] = treeData5;
		}
		if (GetAuthorization("参数配置", AuthorizationRequiredModelKey.ProcessConfigure))
		{
			TreeData treeData6 = new TreeData
			{
				ID = Guid.NewGuid(),
				Name = "参数配置",
				Children = new List<TreeData>()
			};
			list.Add(treeData6);
			TreeDataDic[treeData6.Name] = treeData6;
		}
		if (GetAuthorization("趋势曲线", AuthorizationRequiredModelKey.NewTrendChart))
		{
			TreeData treeData7 = new TreeData
			{
				ID = Guid.NewGuid(),
				Name = "趋势曲线",
				Children = new List<TreeData>()
			};
			list.Add(treeData7);
			TreeDataDic[treeData7.Name] = treeData7;
		}
		if (GetAuthorization("质量管理", AuthorizationRequiredModelKey.QualityMain))
		{
			TreeData treeData8 = new TreeData
			{
				ID = Guid.NewGuid(),
				Name = "质量管理",
				Children = new List<TreeData>()
			};
			list.Add(treeData8);
			TreeDataDic[treeData8.Name] = treeData8;
		}
		TreeDatas = new ObservableCollection<TreeData>(list);
	}

	private void AddTreeData(string argTreeDataName, string argChildName)
	{
		if (TreeDataDic.ContainsKey(argTreeDataName))
		{
			TreeData treeData = TreeDataDic[argTreeDataName];
			if (treeData.Children.FirstOrDefault((TreeData l) => l.Name == argChildName) == null)
			{
				TreeData treeData2 = new TreeData
				{
					ID = Guid.NewGuid(),
					Name = argChildName,
					Parent = treeData,
					Children = new List<TreeData>()
				};
				treeData.Children.Add(treeData2);
				TreeDataDic[treeData2.Name] = treeData2;
			}
		}
	}

	private void RefreshFieldTypeList()
	{
		List<string> list = new List<string>();
		list.Add("不限");
		if (DataList != null)
		{
			List<string> collection = (from l in DataList.Select((DataItemJson l) => l.FieldType).Distinct()
				orderby l
				select l).ToList();
			list.AddRange(collection);
		}
		FieldTypeList = list;
		CurrentFieldType = FieldTypeList.FirstOrDefault();
	}

	public void RefreshDataList()
	{
		List<DataItemJson> first = UpdateDataFromtView();
		List<DataItemJson> second = UpdateDataFromDB();
		IEnumerable<DataItemJson> enumerable = first.Concat(second);
		foreach (DataItemJson item in enumerable)
		{
			DataItemJson dataItemJson = DataList.FirstOrDefault((DataItemJson l) => l.Module == item.Module && l.Field == item.Field && l.FieldType == item.FieldType && l.Origin == item.Origin);
			if (dataItemJson != null)
			{
				item.Chinese = dataItemJson.Chinese;
				item.MultiLanguage = dataItemJson.MultiLanguage;
			}
			else
			{
				item.Chinese = item.Origin;
				item.MultiLanguage = "";
			}
		}
		DataList = enumerable.ToList();
	}

	public void SelectAll()
	{
		if (TreeDatas != null)
		{
			foreach (TreeData treeData in TreeDatas)
			{
				treeData.IsChecked = true;
				UpdateTreeData(treeData, argIsChecked: true);
			}
		}
		Query();
	}

	public void NotSelect()
	{
		if (TreeDatas != null)
		{
			foreach (TreeData treeData in TreeDatas)
			{
				treeData.IsChecked = false;
				UpdateTreeData(treeData, argIsChecked: false);
			}
		}
		Query();
	}

	public void Query()
	{
		List<DataItemJson> source = new List<DataItemJson>(DataList);
		List<string> moduleList = new List<string>();
		foreach (TreeData treeData in TreeDatas)
		{
			if (treeData.IsChecked)
			{
				moduleList.Add(treeData.Name);
			}
			foreach (TreeData child in treeData.Children)
			{
				if (child.IsChecked)
				{
					moduleList.Add(child.Name);
				}
			}
		}
		source = source.Where((DataItemJson l) => moduleList.Contains(l.Module)).ToList();
		if (!string.IsNullOrEmpty(CurrentFieldType) && CurrentFieldType != "不限")
		{
			source = source.Where((DataItemJson l) => l.FieldType == CurrentFieldType).ToList();
		}
		if (!string.IsNullOrEmpty(KeyWord))
		{
			source = source.Where((DataItemJson l) => (l.Module != null && l.Module.Contains(KeyWord)) || (l.Field != null && l.Field.Contains(KeyWord)) || (l.FieldType != null && l.FieldType.Contains(KeyWord)) || (l.Chinese != null && l.Chinese.Contains(KeyWord)) || (l.MultiLanguage != null && l.MultiLanguage.Contains(KeyWord))).ToList();
		}
		IEnumerable<DataItem> collection = source.Where((DataItemJson it) => !string.IsNullOrEmpty(it.Origin)).Select((DataItemJson x, int i) => new DataItem
		{
			No = ++i,
			Module = x.Module,
			Field = x.Field,
			FieldType = x.FieldType,
			Origin = x.Origin,
			Chinese = x.Chinese,
			MultiLanguage = x.MultiLanguage
		});
		Datas = new ObservableCollection<DataItem>(collection);
	}

	public void Input()
	{
		try
		{
			StartEdited();
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
			openFileDialog.Title = "请选择文件";
			openFileDialog.Filter = "Excel(*.xls)|*.xls";
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			string fileName = openFileDialog.FileName;
			try
			{
				File.OpenWrite(fileName).Close();
			}
			catch
			{
				SYCMessageBox.Show($"文件<{fileName}>被占用，请先取消其它软件对文件的占用！");
				return;
			}
			string text = Path.GetExtension(fileName).ToLower();
			FileStream fileStream = File.OpenRead(fileName);
			IWorkbook workbook = ((!text.Contains("xlsx")) ? ((IWorkbook)new HSSFWorkbook(fileStream)) : ((IWorkbook)new XSSFWorkbook((Stream)fileStream)));
			fileStream.Close();
			ISheet sheetAt = workbook.GetSheetAt(0);
			if (sheetAt == null)
			{
				SYCMessageBox.Show(string.Format("读取文件<{0}>失败，表格可能为空！\n Failed to read file <{0}>, the table may be empty!", fileName));
				return;
			}
			int num = 0;
			int num2 = 0;
			string module = string.Empty;
			string field = string.Empty;
			string fieldType = string.Empty;
			string origin = string.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			for (int i = 2; i <= sheetAt.LastRowNum; i++)
			{
				IRow row = sheetAt.GetRow(i);
				if (row != null)
				{
					module = string.Empty;
					ICell cell = row.GetCell(1);
					if (cell == null)
					{
						SYCMessageBox.Show($"第【{i}】行【模块名称】为空，请输入模块中存在的内容！");
						return;
					}
					if (string.IsNullOrEmpty(cell.ToString()))
					{
						SYCMessageBox.Show($"第【{i}】行【模块名称】为空，请输入模块中存在的内容！");
						return;
					}
					module = cell.ToString().Trim();
					field = string.Empty;
					ICell cell2 = row.GetCell(2);
					if (cell2 == null)
					{
						SYCMessageBox.Show($"第【{i}】行【翻译位置】为空，请输入模块中存在的内容！");
						return;
					}
					if (string.IsNullOrEmpty(cell2.ToString()))
					{
						SYCMessageBox.Show($"第【{i}】行【翻译位置】为空，请输入模块中存在的内容！");
						return;
					}
					field = cell2.ToString().Trim();
					fieldType = string.Empty;
					ICell cell3 = row.GetCell(3);
					if (cell3 == null)
					{
						SYCMessageBox.Show($"第【{i}】行【字段类型】为空，请输入模块中存在的内容！");
						return;
					}
					if (string.IsNullOrEmpty(cell3.ToString()))
					{
						SYCMessageBox.Show($"第【{i}】行【字段类型】为空，请输入模块中存在的内容！");
						return;
					}
					fieldType = cell3.ToString().Trim();
					origin = string.Empty;
					if (DataList.FirstOrDefault((DataItemJson l) => l.Module == module && l.Field == field && l.FieldType == fieldType) == null)
					{
						SYCMessageBox.Show($"第【{i}】行模块名称/翻译位置/字段类型/原始值文本不存在此项多语言翻译，请输入模块中存在的内容！");
						return;
					}
				}
			}
			for (int num3 = 2; num3 <= sheetAt.LastRowNum; num3++)
			{
				IRow row2 = sheetAt.GetRow(num3);
				if (row2 != null)
				{
					module = row2.GetCell(1).ToString().Trim();
					field = row2.GetCell(2).ToString().Trim();
					fieldType = row2.GetCell(3).ToString().Trim();
					origin = row2.GetCell(4).ToString().Trim();
					if (string.IsNullOrEmpty(origin))
					{
						continue;
					}
					empty = string.Empty;
					ICell cell4 = row2.GetCell(5);
					if (cell4 != null && !string.IsNullOrEmpty(cell4.ToString()))
					{
						empty = cell4.ToString().Trim();
					}
					empty2 = string.Empty;
					ICell cell5 = row2.GetCell(6);
					if (cell5 != null && !string.IsNullOrEmpty(cell5.ToString()))
					{
						empty2 = cell5.ToString().Trim();
					}
					DataItemJson dataItemJson = DataList.FirstOrDefault((DataItemJson l) => l.Module == module && l.Field == field && l.FieldType == fieldType && l.Origin == origin);
					if (dataItemJson != null)
					{
						num2++;
						dataItemJson.Chinese = empty;
						dataItemJson.MultiLanguage = empty2;
					}
				}
				num++;
			}
			SYCMessageBox.Show($"导入成功！共{num}行。");
			Query();
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("导入失败，请尝试重新操作！");
			SYCLog.Error("Input()导入失败", exception);
		}
	}

	public void Output()
	{
		System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog();
		saveFileDialog.Filter = "Excel(*.xls)|*.xls";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string text = saveFileDialog.FileName.Substring(0, saveFileDialog.FileName.LastIndexOf("\\"));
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
			SYCMessageBox.Show($"文件<{text}>被占用，请先取消其它软件对文件的占用！");
			return;
		}
		try
		{
			HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
			ISheet sheet = hSSFWorkbook.CreateSheet("多语言导出表 Export table");
			IRow row = sheet.CreateRow(0);
			row.Height = 1000;
			row.CreateCell(0).SetCellValue("填写须知：\n原始值：不能对该列内容进行增加、删除、修改");
			HSSFCellStyle hSSFCellStyle = (HSSFCellStyle)hSSFWorkbook.CreateCellStyle();
			HSSFFont hSSFFont = (HSSFFont)hSSFWorkbook.CreateFont();
			hSSFFont.IsBold = true;
			hSSFFont.FontHeight = 300.0;
			hSSFFont.Boldweight = 700;
			hSSFCellStyle.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
			hSSFCellStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Left;
			hSSFCellStyle.SetFont(hSSFFont);
			hSSFCellStyle.WrapText = true;
			row.Cells[0].CellStyle = hSSFCellStyle;
			IRow row2 = sheet.CreateRow(1);
			row2.CreateCell(0).SetCellValue("序号 / No");
			row2.CreateCell(1).SetCellValue("模块名称 / Module Name");
			row2.CreateCell(2).SetCellValue("翻译位置 / Field Name");
			row2.CreateCell(3).SetCellValue("字段类型 / Field Type");
			row2.CreateCell(4).SetCellValue("原始值文本 / Text");
			row2.CreateCell(5).SetCellValue("中文描述 / Chinese");
			row2.CreateCell(6).SetCellValue("多语言描述 / Multi-Language");
			int num = 2;
			int num2 = 0;
			foreach (DataItem item in Datas.ToList())
			{
				if (!string.IsNullOrEmpty(item.Origin.Trim()))
				{
					num2++;
					IRow row3 = sheet.CreateRow(num++);
					row3.CreateCell(0).SetCellValue(num2);
					row3.CreateCell(1).SetCellValue(item.Module);
					row3.CreateCell(2).SetCellValue(item.Field);
					row3.CreateCell(3).SetCellValue(item.FieldType);
					row3.CreateCell(4).SetCellValue(item.Origin);
					row3.CreateCell(5).SetCellValue(item.Chinese);
					row3.CreateCell(6).SetCellValue(item.MultiLanguage);
				}
			}
			sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 6));
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			FileStream fileStream = File.OpenWrite(fileName);
			hSSFWorkbook.Write(fileStream);
			fileStream.Close();
			SYCMessageBox.Show("导出成功！");
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("导出失败，请尝试重新操作！");
			SYCLog.Error("Output()导出失败", exception);
		}
	}

	public void Save()
	{
		try
		{
			LanguageHelper.WriteJson(DataList, FilePath);
			SYCMessageBox.Show("保存成功！");
			FinishEdited();
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("保存失败，请尝试重新操作！");
			SYCLog.Error("保存出现异常", exception);
		}
	}

	public void ChineseTextBoxLostFocus(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.TextBox textBox))
		{
			return;
		}
		DataItem dt = textBox.DataContext as DataItem;
		if (dt != null)
		{
			DataItemJson dataItemJson = DataList.FirstOrDefault((DataItemJson l) => l.Module == dt.Module && l.Field == dt.Field && l.FieldType == dt.FieldType && l.Origin == dt.Origin);
			if (dataItemJson != null)
			{
				dataItemJson.Chinese = dt.Chinese;
			}
			StartEdited();
		}
	}

	public void MultiLanguageTextBoxLostFocus(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.TextBox textBox))
		{
			return;
		}
		DataItem dt = textBox.DataContext as DataItem;
		if (dt != null)
		{
			DataItemJson dataItemJson = DataList.FirstOrDefault((DataItemJson l) => l.Module == dt.Module && l.Field == dt.Field && l.FieldType == dt.FieldType && l.Origin == dt.Origin);
			if (dataItemJson != null)
			{
				dataItemJson.MultiLanguage = dt.MultiLanguage;
			}
			StartEdited();
		}
	}

	private DataItemJson CreateDataItem(string argModule, string argField, string argFieldType, string argOrigin, string argChinese, string argMultiLanguage)
	{
		return new DataItemJson
		{
			Module = argModule,
			Field = argField,
			FieldType = argFieldType,
			Origin = argOrigin,
			Chinese = argChinese,
			MultiLanguage = argMultiLanguage
		};
	}

	private List<DataItemJson> UpdateDataFromDB()
	{
		return new List<DataItemJson>();
	}

	private List<DataItemJson> UpdateDataFromtView()
	{
		List<DataItemJson> list = new List<DataItemJson>();
		foreach (FileInfo item in FileHelper.GetFile(ShellViewModel.ProjectPath + "\\development\\", ".view"))
		{
			List<DataItemJson> collection = LoadView(item.FullName);
			list.AddRange(collection);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.FullName);
			AddTreeData("画面制作", fileNameWithoutExtension);
		}
		return list;
	}

	private List<DataItemJson> LoadView(string argFilePath)
	{
		List<DataItemJson> list = new List<DataItemJson>();
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(argFilePath);
		ZipHelper zipHelper = new ZipHelper();
		zipHelper.Load(argFilePath);
		string path = AppDomain.CurrentDomain.BaseDirectory + "/Images";
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using (Stream stream = zipHelper.GetData("image"))
		{
			if (stream != null)
			{
				foreach (ImageItem item24 in (List<ImageItem>)binaryFormatter.Deserialize(stream))
				{
					string path2 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + item24.FileName;
					try
					{
						File.WriteAllBytes(path2, item24.DataByte);
					}
					catch (Exception exception)
					{
						if (!File.Exists(path2))
						{
							SYCLog.Error($"复制{item24.FileName}图片到Images目录出错", exception);
						}
					}
				}
			}
		}
		using (Stream stream2 = zipHelper.GetData("imagelist"))
		{
			if (stream2 != null)
			{
				foreach (string item25 in (List<string>)binaryFormatter.Deserialize(stream2))
				{
					using Stream stream3 = zipHelper.GetData(item25);
					if (stream3 == null)
					{
						continue;
					}
					ImageItem imageItem = (ImageItem)binaryFormatter.Deserialize(stream3);
					string path3 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + imageItem.FileName;
					try
					{
						File.WriteAllBytes(path3, imageItem.DataByte);
					}
					catch (Exception exception2)
					{
						if (!File.Exists(path3))
						{
							SYCLog.Error($"复制{imageItem.FileName}图片到Images目录出错", exception2);
						}
					}
				}
			}
		}
		List<TextAnimationItem> source = new List<TextAnimationItem>();
		BinaryFormatter binaryFormatter2 = new BinaryFormatter();
		using (Stream stream4 = zipHelper.GetData("textanimation"))
		{
			if (stream4 != null)
			{
				source = (List<TextAnimationItem>)binaryFormatter2.Deserialize(stream4);
			}
		}
		List<PieChartElement> source2 = new List<PieChartElement>();
		BinaryFormatter binaryFormatter3 = new BinaryFormatter();
		using (Stream stream5 = zipHelper.GetData("piechart"))
		{
			if (stream5 != null)
			{
				source2 = (List<PieChartElement>)binaryFormatter3.Deserialize(stream5);
			}
		}
		List<DashboardChartElement> source3 = new List<DashboardChartElement>();
		BinaryFormatter binaryFormatter4 = new BinaryFormatter();
		using (Stream stream6 = zipHelper.GetData("dashboard"))
		{
			if (stream6 != null)
			{
				source3 = (List<DashboardChartElement>)binaryFormatter4.Deserialize(stream6);
			}
		}
		List<LineChartElement> source4 = new List<LineChartElement>();
		BinaryFormatter binaryFormatter5 = new BinaryFormatter();
		using (Stream stream7 = zipHelper.GetData("linechart"))
		{
			if (stream7 != null)
			{
				source4 = (List<LineChartElement>)binaryFormatter5.Deserialize(stream7);
			}
		}
		List<BarChartElement> source5 = new List<BarChartElement>();
		BinaryFormatter binaryFormatter6 = new BinaryFormatter();
		using (Stream stream8 = zipHelper.GetData("barchart"))
		{
			if (stream8 != null)
			{
				source5 = (List<BarChartElement>)binaryFormatter6.Deserialize(stream8);
			}
		}
		List<LineBarChartElement> source6 = new List<LineBarChartElement>();
		BinaryFormatter binaryFormatter7 = new BinaryFormatter();
		using (Stream stream9 = zipHelper.GetData("linebarchart"))
		{
			if (stream9 != null)
			{
				source6 = (List<LineBarChartElement>)binaryFormatter7.Deserialize(stream9);
			}
		}
		new BinaryFormatter();
		using (Stream stream10 = zipHelper.GetData("view"))
		{
			if (stream10 != null)
			{
				try
				{
					new ProductFlowView();
					ParserContext parserContext = new ParserContext();
					parserContext.XmlnsDictionary.Add("gif", "http://wpfanimatedgif.codeplex.com");
					parserContext.XamlTypeMapper = new XamlTypeMapper(new string[0]);
					parserContext.XamlTypeMapper.AddMappingProcessingInstruction("http://wpfanimatedgif.codeplex.com", "WpfAnimatedGif", "WpfAnimatedGif");
					if (XamlReader.Load(stream10, parserContext) is Canvas canvas)
					{
						foreach (ContentControl child in canvas.Children)
						{
							if (child == null)
							{
								continue;
							}
							UIElement uIElement = (child.Content as Grid).Children[0];
							if (uIElement.GetType() == typeof(StaticText))
							{
								StaticText staticText = uIElement as StaticText;
								DataItemJson item = CreateDataItem(fileNameWithoutExtension, staticText.Name, "静态文本", staticText.Text, "", "");
								list.Add(item);
							}
							else if (uIElement.GetType() == typeof(CornerButton))
							{
								CornerButton cornerButton = uIElement as CornerButton;
								DataItemJson item2 = CreateDataItem(fileNameWithoutExtension, cornerButton.Name, "控制按钮", cornerButton.Content?.ToString(), "", "");
								list.Add(item2);
							}
							else if (uIElement.GetType() == typeof(PressButton))
							{
								PressButton pressButton = uIElement as PressButton;
								DataItemJson item3 = CreateDataItem(fileNameWithoutExtension, pressButton.Name, "点动按钮", pressButton.Content?.ToString(), "", "");
								list.Add(item3);
							}
							else if (uIElement.GetType() == typeof(TabModuleButton))
							{
								TabModuleButton tabModuleButton = uIElement as TabModuleButton;
								DataItemJson item4 = CreateDataItem(fileNameWithoutExtension, tabModuleButton.Name, "跳转按钮", tabModuleButton.Content?.ToString(), "", "");
								list.Add(item4);
							}
							else if (uIElement.GetType() == typeof(PopupButton))
							{
								PopupButton popupButton = uIElement as PopupButton;
								DataItemJson item5 = CreateDataItem(fileNameWithoutExtension, popupButton.Name, "弹窗按钮", popupButton.Content?.ToString(), "", "");
								list.Add(item5);
							}
							else if (uIElement.GetType() == typeof(QueryButton))
							{
								QueryButton queryButton = uIElement as QueryButton;
								DataItemJson item6 = CreateDataItem(fileNameWithoutExtension, queryButton.Name, "查询", queryButton.Content?.ToString(), "", "");
								list.Add(item6);
							}
							else if (uIElement.GetType() == typeof(OutputButton))
							{
								OutputButton outputButton = uIElement as OutputButton;
								DataItemJson item7 = CreateDataItem(fileNameWithoutExtension, outputButton.Name, "导出", outputButton.Content?.ToString(), "", "");
								list.Add(item7);
							}
							else if (uIElement.GetType() == typeof(SwitchButton))
							{
								SwitchButton switchButton = uIElement as SwitchButton;
								string argOrigin = "";
								if (!string.IsNullOrWhiteSpace(switchButton.OnText) || !string.IsNullOrWhiteSpace(switchButton.OffText))
								{
									argOrigin = switchButton.OnText + "|" + switchButton.OffText;
								}
								DataItemJson item8 = CreateDataItem(fileNameWithoutExtension, switchButton.Name, "开关", argOrigin, "", "");
								list.Add(item8);
							}
							else if (uIElement.GetType() == typeof(SwitchInSlide))
							{
								SwitchInSlide switchInSlide = uIElement as SwitchInSlide;
								string argOrigin2 = "";
								if (!string.IsNullOrWhiteSpace(switchInSlide.OnText) || !string.IsNullOrWhiteSpace(switchInSlide.OffText))
								{
									argOrigin2 = switchInSlide.OnText + "|" + switchInSlide.OffText;
								}
								DataItemJson item9 = CreateDataItem(fileNameWithoutExtension, switchInSlide.Name, "开关", argOrigin2, "", "");
								list.Add(item9);
							}
							else if (uIElement.GetType() == typeof(SwitchOutSlide))
							{
								SwitchOutSlide switchOutSlide = uIElement as SwitchOutSlide;
								string argOrigin3 = "";
								if (!string.IsNullOrWhiteSpace(switchOutSlide.OnText) || !string.IsNullOrWhiteSpace(switchOutSlide.OffText))
								{
									argOrigin3 = switchOutSlide.OnText + "|" + switchOutSlide.OffText;
								}
								DataItemJson item10 = CreateDataItem(fileNameWithoutExtension, switchOutSlide.Name, "开关", argOrigin3, "", "");
								list.Add(item10);
							}
							else if (uIElement.GetType() == typeof(SwitchText))
							{
								SwitchText switchText = uIElement as SwitchText;
								string argOrigin4 = "";
								if (!string.IsNullOrWhiteSpace(switchText.OnText) || !string.IsNullOrWhiteSpace(switchText.OffText))
								{
									argOrigin4 = switchText.OnText + "|" + switchText.OffText;
								}
								DataItemJson item11 = CreateDataItem(fileNameWithoutExtension, switchText.Name, "开关", argOrigin4, "", "");
								list.Add(item11);
							}
							else if (uIElement.GetType() == typeof(DynamicText))
							{
								DynamicText item12 = uIElement as DynamicText;
								string text = string.Empty;
								foreach (TextAnimationItem item26 in source.Where((TextAnimationItem l) => l.ElementName == item12.Name).ToList())
								{
									text = ((!string.IsNullOrEmpty(text)) ? (text + "|" + item26.Text) : item26.Text);
								}
								if (string.IsNullOrEmpty(text))
								{
									text = "动态文本";
								}
								DataItemJson item13 = CreateDataItem(fileNameWithoutExtension, item12.Name, "动态文本", text, "", "");
								list.Add(item13);
							}
							else if (uIElement.GetType() == typeof(PieChart))
							{
								PieChart item14 = uIElement as PieChart;
								PieChartElement pieChartElement = source2.FirstOrDefault((PieChartElement l) => l.ElementName == item14.Name);
								if (pieChartElement == null)
								{
									continue;
								}
								string text2 = pieChartElement.Title.Title;
								foreach (PieVariable variable in pieChartElement.Variables)
								{
									text2 = ((!string.IsNullOrEmpty(text2)) ? (text2 + "|" + variable.DimensionName) : variable.DimensionName);
								}
								DataItemJson item15 = CreateDataItem(fileNameWithoutExtension, item14.Name, "饼图", text2, "", "");
								list.Add(item15);
							}
							else if (uIElement.GetType() == typeof(DashBoardChart))
							{
								DashBoardChart item16 = uIElement as DashBoardChart;
								DashboardChartElement dashboardChartElement = source3.FirstOrDefault((DashboardChartElement l) => l.ElementName == item16.Name);
								if (dashboardChartElement == null)
								{
									continue;
								}
								string text3 = dashboardChartElement.Title.Title;
								foreach (DashboardVariable variable2 in dashboardChartElement.Variables)
								{
									text3 = ((!string.IsNullOrEmpty(text3)) ? (text3 + "|" + variable2.DimensionName) : variable2.DimensionName);
								}
								DataItemJson item17 = CreateDataItem(fileNameWithoutExtension, item16.Name, "仪表盘", text3, "", "");
								list.Add(item17);
							}
							else if (uIElement.GetType() == typeof(LineChart))
							{
								LineChart item18 = uIElement as LineChart;
								LineChartElement lineChartElement = source4.FirstOrDefault((LineChartElement l) => l.ElementName == item18.Name);
								if (lineChartElement == null)
								{
									continue;
								}
								string text4 = lineChartElement.Title.Title;
								foreach (LineVariable variable3 in lineChartElement.Variables)
								{
									text4 = ((!string.IsNullOrEmpty(text4)) ? (text4 + "|" + variable3.DimensionName) : variable3.DimensionName);
								}
								DataItemJson item19 = CreateDataItem(fileNameWithoutExtension, item18.Name, "折线图", text4, "", "");
								list.Add(item19);
							}
							else if (uIElement.GetType() == typeof(BarChart))
							{
								BarChart item20 = uIElement as BarChart;
								BarChartElement barChartElement = source5.FirstOrDefault((BarChartElement l) => l.ElementName == item20.Name);
								if (barChartElement == null)
								{
									continue;
								}
								string text5 = barChartElement.Title.Title;
								foreach (BarVariable variable4 in barChartElement.Variables)
								{
									text5 = ((!string.IsNullOrEmpty(text5)) ? (text5 + "|" + variable4.DimensionName) : variable4.DimensionName);
								}
								DataItemJson item21 = CreateDataItem(fileNameWithoutExtension, item20.Name, "柱形图", text5, "", "");
								list.Add(item21);
							}
							else
							{
								if (!(uIElement.GetType() == typeof(LineBarChart)))
								{
									continue;
								}
								LineBarChart item22 = uIElement as LineBarChart;
								LineBarChartElement lineBarChartElement = source6.FirstOrDefault((LineBarChartElement l) => l.ElementName == item22.Name);
								if (lineBarChartElement == null)
								{
									continue;
								}
								string text6 = lineBarChartElement.Title.Title;
								foreach (LineBarVariable variable5 in lineBarChartElement.Variables)
								{
									text6 = ((!string.IsNullOrEmpty(text6)) ? (text6 + "|" + variable5.DimensionName) : variable5.DimensionName);
								}
								DataItemJson item23 = CreateDataItem(fileNameWithoutExtension, item22.Name, "折线柱形图", text6, "", "");
								list.Add(item23);
							}
						}
					}
				}
				catch (Exception exception3)
				{
					SYCLog.Error($"加载界面文件<{argFilePath}>界面失败", exception3);
				}
			}
		}
		return list;
	}
}
