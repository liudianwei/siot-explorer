using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using BaseDataBase;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.SelfAdaption;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class BoardManageViewModel : Screen
{
	public class Board
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Guid ID { get; set; }

		public string Name { get; set; }

		public bool IsActive { get; set; }

		public ObservableCollection<BoardPage> Children { get; set; } = new ObservableCollection<BoardPage>();

		public SelfAdaptionComboBoxItems SelectedSelfAdaptionMode { get; set; }
	}

	public class BoardPage
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Guid ID { get; set; }

		public string Name { get; set; }

		public string Time { get; set; }

		public bool IsActive { get; set; }
	}

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private string FilePath;

	private List<string> ViewList = new List<string>();

	public DataGrid dataGridBoard;

	public DataGrid dataGridBoardPage;

	public Board CurrentBoard
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentBoard");
			}
		}
	}

	public ObservableCollection<Board> BoardList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("BoardList");
			}
		}
	}

	public ObservableCollection<BoardPage> BoardPageList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("BoardPageList");
			}
		}
	}

	public ObservableCollection<SelfAdaptionComboBoxItems> SelfAdaptionModeItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelfAdaptionModeItems");
			}
		}
	}

	public SelfAdaptionComboBoxItems SelectedSelfAdaptionMode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedSelfAdaptionMode");
			}
		}
	}

	public BoardManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, string argFilePath)
	{
		BoardList = new ObservableCollection<Board>();
		BoardPageList = new ObservableCollection<BoardPage>();
		SelfAdaptionModeItems = new ObservableCollection<SelfAdaptionComboBoxItems>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		FilePath = argFilePath;
		LoadViewList();
		InitSelfAdaptionModeItems();
		InitDataGrid();
	}

	public void dataGridBoard_Loaded(object sender, RoutedEventArgs e)
	{
		dataGridBoard = sender as DataGrid;
	}

	public void dataGridBoardCommitEdit()
	{
		if (dataGridBoard != null)
		{
			dataGridBoard.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void dataGridBoardPage_Loaded(object sender, RoutedEventArgs e)
	{
		dataGridBoardPage = sender as DataGrid;
	}

	public void dataGridBoardPageCommitEdit()
	{
		if (dataGridBoardPage != null)
		{
			dataGridBoardPage.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void LoadViewList()
	{
		ViewList.Clear();
		string[] array = FilePath.Split('\\');
		string text = "";
		for (int i = 0; i < array.Length; i++)
		{
			text = text + array[i] + "//";
		}
		text += "development//";
		FileInfo[] files = new DirectoryInfo(text).GetFiles();
		if (files.Length != 0)
		{
			FileInfo[] array2 = files;
			foreach (FileInfo fileInfo in array2)
			{
				ViewList.Add(fileInfo.Name);
			}
		}
	}

	public void InitDataGrid()
	{
		List<Board> list = new List<Board>();
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			List<scmsBoard> list2 = baseDbContext.scmsBoard.OrderBy((scmsBoard l) => l.bNO).ToList();
			List<scmsBoardPage> source = baseDbContext.scmsBoardPage.ToList();
			foreach (scmsBoard item in list2)
			{
				Board board = new Board
				{
					ID = item.bId,
					NO = item.bNO,
					Name = item.bName,
					IsActive = item.bIsActive,
					SelectedSelfAdaptionMode = SelfAdaptionModeItems?.FirstOrDefault((SelfAdaptionComboBoxItems t) => t.Value == item.bSelfAdaptionMode)
				};
				foreach (scmsBoardPage item3 in from l in source
					where l.bId == item.bId
					orderby l.pNO
					select l)
				{
					BoardPage item2 = new BoardPage
					{
						ID = item3.pId,
						NO = item3.pNO,
						Name = item3.pName,
						IsActive = item3.pIsActive,
						Time = item3.pTime
					};
					board.Children.Add(item2);
				}
				list.Add(board);
			}
		}
		BoardList = new ObservableCollection<Board>(list);
		RefreshBoardList();
	}

	public void InitSelfAdaptionModeItems()
	{
		foreach (SelfAdaptionMode value in Enum.GetValues(typeof(SelfAdaptionMode)))
		{
			SelfAdaptionModeItems.Add(new SelfAdaptionComboBoxItems
			{
				Value = value,
				Text = value.GetDescription()
			});
		}
	}

	public void dataGridBoard_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (CurrentBoard == null)
		{
			return;
		}
		ObservableCollection<BoardPage> children = CurrentBoard.Children;
		int num = children.Count();
		int num2 = 1;
		if (num > 0)
		{
			num2 = children.Max((BoardPage l) => l.NO) + 1;
		}
		foreach (string view in ViewList.OrderBy((string l) => l))
		{
			if (children.FirstOrDefault((BoardPage l) => l.Name == view) == null)
			{
				BoardPage item = new BoardPage
				{
					ID = Guid.NewGuid(),
					NO = num2,
					Name = view,
					IsActive = false,
					Time = ""
				};
				children.Add(item);
				num2++;
			}
		}
		BoardPageList = new ObservableCollection<BoardPage>(children);
		RefreshBoardPageList();
	}

	public void Add()
	{
		int num = BoardList.Count();
		int nO = 1;
		if (num > 0)
		{
			nO = BoardList.Max((Board l) => l.NO) + 1;
			num = 1;
			foreach (Board board in BoardList)
			{
				if (board.Name.StartsWith("屏幕"))
				{
					string s = board.Name.Replace("屏幕", "");
					int result = 0;
					int.TryParse(s, out result);
					if (result >= num)
					{
						num = result + 1;
					}
				}
			}
		}
		else
		{
			num = 1;
		}
		BoardList.Add(new Board
		{
			ID = Guid.NewGuid(),
			NO = nO,
			Name = "屏幕" + num,
			SelectedSelfAdaptionMode = SelfAdaptionModeItems.First((SelfAdaptionComboBoxItems t) => t.Value == SelfAdaptionMode.FitScreen)
		});
		RefreshBoardList();
	}

	public void Delete()
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		foreach (scmsBoardPage item in baseDbContext.scmsBoardPage.Where((scmsBoardPage l) => l.bId == CurrentBoard.ID).ToList())
		{
			baseDbContext.scmsBoardPage.Remove(item);
		}
		scmsBoard scmsBoard2 = baseDbContext.scmsBoard.FirstOrDefault((scmsBoard l) => l.bId == CurrentBoard.ID);
		if (scmsBoard2 != null)
		{
			baseDbContext.scmsBoard.Remove(scmsBoard2);
		}
		baseDbContext.SaveChanges();
		Board board = BoardList.FirstOrDefault((Board l) => l.ID == CurrentBoard.ID);
		if (board != null)
		{
			BoardList.Remove(board);
		}
		BoardPageList.Clear();
		dataGridBoard.Items.Refresh();
		RefreshBoardList();
	}

	public void Reset()
	{
		InitDataGrid();
	}

	public void RefreshBoardList()
	{
		if (BoardList == null || BoardList.Count <= 0)
		{
			return;
		}
		int num = BoardList.Min((Board l) => l.NO);
		int num2 = BoardList.Max((Board l) => l.NO);
		foreach (Board item in BoardList.OrderBy((Board l) => l.NO))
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
		List<Board> list = BoardList.OrderBy((Board l) => l.NO).ToList();
		BoardList = new ObservableCollection<Board>(list);
	}

	public void SetItemUp(object sender, RoutedEventArgs e)
	{
		dataGridBoardCommitEdit();
		if (!(sender is Button { DataContext: Board dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardList == null)
		{
			return;
		}
		IEnumerable<Board> enumerable = BoardList.Where((Board l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((Board l) => l.NO);
		if (exchangeIndex > 0)
		{
			Board board = BoardList.SingleOrDefault((Board l) => l.NO == index);
			Board board2 = BoardList.SingleOrDefault((Board l) => l.NO == exchangeIndex);
			if (board != null && board2 != null)
			{
				board.NO = exchangeIndex;
				board2.NO = index;
				RefreshBoardList();
			}
		}
	}

	public void SetItemDown(object sender, RoutedEventArgs e)
	{
		dataGridBoardCommitEdit();
		if (!(sender is Button { DataContext: Board dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardList == null)
		{
			return;
		}
		IEnumerable<Board> enumerable = BoardList.Where((Board l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((Board l) => l.NO);
		if (exchangeIndex > 0)
		{
			Board board = BoardList.SingleOrDefault((Board l) => l.NO == index);
			Board board2 = BoardList.SingleOrDefault((Board l) => l.NO == exchangeIndex);
			if (board != null && board2 != null)
			{
				board.NO = exchangeIndex;
				board2.NO = index;
				RefreshBoardList();
			}
		}
	}

	public void SetItemTop(object sender, RoutedEventArgs e)
	{
		dataGridBoardCommitEdit();
		if (!(sender is Button { DataContext: Board dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardList == null)
		{
			return;
		}
		Board board = BoardList.SingleOrDefault((Board l) => l.NO == index);
		if (board != null)
		{
			IEnumerable<Board> enumerable = BoardList.Where((Board l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (Board item in enumerable)
				{
					item.NO++;
				}
			}
			board.NO = 1;
		}
		RefreshBoardList();
	}

	public void SetItemBottom(object sender, RoutedEventArgs e)
	{
		dataGridBoardCommitEdit();
		if (!(sender is Button { DataContext: Board dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardList != null)
		{
			int num = BoardList.Max((Board l) => l.NO);
			Board board = BoardList.SingleOrDefault((Board l) => l.NO == index);
			if (board != null)
			{
				board.NO = num + 1;
			}
			RefreshBoardList();
		}
	}

	public void RefreshBoardPageList()
	{
		if (BoardPageList == null || BoardPageList.Count <= 0)
		{
			return;
		}
		int num = BoardPageList.Min((BoardPage l) => l.NO);
		int num2 = BoardPageList.Max((BoardPage l) => l.NO);
		foreach (BoardPage item in BoardPageList.OrderBy((BoardPage l) => l.NO))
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
		List<BoardPage> list = BoardPageList.OrderBy((BoardPage l) => l.NO).ToList();
		BoardPageList = new ObservableCollection<BoardPage>(list);
	}

	public void SetItemUp2(object sender, RoutedEventArgs e)
	{
		dataGridBoardPageCommitEdit();
		if (!(sender is Button { DataContext: BoardPage dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardPageList == null)
		{
			return;
		}
		IEnumerable<BoardPage> enumerable = BoardPageList.Where((BoardPage l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((BoardPage l) => l.NO);
		if (exchangeIndex > 0)
		{
			BoardPage boardPage = BoardPageList.SingleOrDefault((BoardPage l) => l.NO == index);
			BoardPage boardPage2 = BoardPageList.SingleOrDefault((BoardPage l) => l.NO == exchangeIndex);
			if (boardPage != null && boardPage2 != null)
			{
				boardPage.NO = exchangeIndex;
				boardPage2.NO = index;
				RefreshBoardPageList();
			}
		}
	}

	public void SetItemDown2(object sender, RoutedEventArgs e)
	{
		dataGridBoardPageCommitEdit();
		if (!(sender is Button { DataContext: BoardPage dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardPageList == null)
		{
			return;
		}
		IEnumerable<BoardPage> enumerable = BoardPageList.Where((BoardPage l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((BoardPage l) => l.NO);
		if (exchangeIndex > 0)
		{
			BoardPage boardPage = BoardPageList.SingleOrDefault((BoardPage l) => l.NO == index);
			BoardPage boardPage2 = BoardPageList.SingleOrDefault((BoardPage l) => l.NO == exchangeIndex);
			if (boardPage != null && boardPage2 != null)
			{
				boardPage.NO = exchangeIndex;
				boardPage2.NO = index;
				RefreshBoardPageList();
			}
		}
	}

	public void SetItemTop2(object sender, RoutedEventArgs e)
	{
		dataGridBoardPageCommitEdit();
		if (!(sender is Button { DataContext: BoardPage dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardPageList == null)
		{
			return;
		}
		BoardPage boardPage = BoardPageList.SingleOrDefault((BoardPage l) => l.NO == index);
		if (boardPage != null)
		{
			IEnumerable<BoardPage> enumerable = BoardPageList.Where((BoardPage l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (BoardPage item in enumerable)
				{
					item.NO++;
				}
			}
			boardPage.NO = 1;
		}
		RefreshBoardPageList();
	}

	public void SetItemBottom2(object sender, RoutedEventArgs e)
	{
		dataGridBoardPageCommitEdit();
		if (!(sender is Button { DataContext: BoardPage dataContext }))
		{
			return;
		}
		int index = dataContext.NO;
		if (BoardPageList != null)
		{
			int num = BoardPageList.Max((BoardPage l) => l.NO);
			BoardPage boardPage = BoardPageList.SingleOrDefault((BoardPage l) => l.NO == index);
			if (boardPage != null)
			{
				boardPage.NO = num + 1;
			}
			RefreshBoardPageList();
		}
	}

	public void Save()
	{
		if (BoardList.Count == 0)
		{
			return;
		}
		foreach (Board board in BoardList)
		{
			if (board.Name == null || board.Name == "")
			{
				SYCMessageBox.Show("看板名称不能为空，请输入");
				return;
			}
			int num = board.Children.Count((BoardPage l) => l.IsActive);
			if (1 == num)
			{
				BoardPage boardPage = board.Children.FirstOrDefault((BoardPage l) => l.IsActive);
				if (boardPage != null)
				{
					if (string.IsNullOrEmpty(boardPage.Time))
					{
						boardPage.Time = "10";
					}
					else if (!Regex.IsMatch(boardPage.Time, "^[1-9]\\d*$"))
					{
						SYCMessageBox.Show("选中显示的监控画面时间格式不正确，请输入正整数");
						return;
					}
				}
				continue;
			}
			foreach (BoardPage child in board.Children)
			{
				if (child.IsActive)
				{
					if (child.Time == null || child.Time == "")
					{
						SYCMessageBox.Show("选中显示的监控画面时间不能为空，请输入正整数");
						return;
					}
					if (!Regex.IsMatch(child.Time, "^[1-9]\\d*$"))
					{
						SYCMessageBox.Show("选中显示的监控画面时间格式不正确，请输入正整数");
						return;
					}
				}
			}
		}
		using BaseDbContext baseDbContext = new BaseDbContext();
		int num2 = 0;
		foreach (Board item in BoardList.OrderBy((Board l) => l.NO))
		{
			num2++;
			scmsBoard scmsBoard2 = baseDbContext.scmsBoard.FirstOrDefault((scmsBoard l) => l.bId == item.ID);
			if (scmsBoard2 != null)
			{
				scmsBoard2.bNO = num2;
				scmsBoard2.bIsActive = item.IsActive;
				scmsBoard2.bName = item.Name;
				scmsBoard2.bSelfAdaptionMode = item.SelectedSelfAdaptionMode.Value;
				int num3 = 0;
				foreach (BoardPage item2 in item.Children.OrderBy((BoardPage l) => l.NO))
				{
					num3++;
					if (item2.IsActive)
					{
						scmsBoardPage scmsBoardPage2 = baseDbContext.scmsBoardPage.FirstOrDefault((scmsBoardPage l) => l.bId == item.ID && l.pName == item2.Name);
						if (scmsBoardPage2 == null)
						{
							scmsBoardPage scmsBoardPage3 = new scmsBoardPage();
							scmsBoardPage3.pId = item2.ID;
							scmsBoardPage3.pNO = num3;
							scmsBoardPage3.bId = item.ID;
							scmsBoardPage3.pName = item2.Name;
							scmsBoardPage3.pIsActive = item2.IsActive;
							scmsBoardPage3.pTime = item2.Time;
							baseDbContext.scmsBoardPage.Add(scmsBoardPage3);
						}
						else
						{
							scmsBoardPage2.pIsActive = item2.IsActive;
							scmsBoardPage2.pNO = num3;
							scmsBoardPage2.pTime = item2.Time;
						}
					}
					else
					{
						scmsBoardPage scmsBoardPage4 = baseDbContext.scmsBoardPage.FirstOrDefault((scmsBoardPage l) => l.bId == item.ID && l.pName == item2.Name);
						if (scmsBoardPage4 != null)
						{
							baseDbContext.scmsBoardPage.Remove(scmsBoardPage4);
						}
					}
				}
				baseDbContext.SaveChanges();
				continue;
			}
			scmsBoard scmsBoard3 = new scmsBoard();
			scmsBoard3.bId = item.ID;
			scmsBoard3.bNO = num2;
			scmsBoard3.bIsActive = item.IsActive;
			scmsBoard3.bName = item.Name;
			scmsBoard3.bSelfAdaptionMode = item.SelectedSelfAdaptionMode.Value;
			baseDbContext.scmsBoard.Add(scmsBoard3);
			int num4 = 0;
			foreach (BoardPage child2 in item.Children)
			{
				num4++;
				if (child2.IsActive)
				{
					scmsBoardPage scmsBoardPage5 = new scmsBoardPage();
					scmsBoardPage5.pId = child2.ID;
					scmsBoardPage5.pNO = num4;
					scmsBoardPage5.bId = item.ID;
					scmsBoardPage5.pName = child2.Name;
					scmsBoardPage5.pIsActive = child2.IsActive;
					scmsBoardPage5.pTime = child2.Time;
					baseDbContext.scmsBoardPage.Add(scmsBoardPage5);
				}
			}
			baseDbContext.SaveChanges();
		}
		bool boardEnable = false;
		if (BoardList != null && BoardList.Count((Board l) => l.IsActive) > 0)
		{
			boardEnable = true;
		}
		SetBoardEnable(boardEnable);
		SYCMessageBox.Show("保存成功");
	}

	private void SetBoardEnable(bool argBoardEnable)
	{
		string sCMSAppConfigPath = ShellViewModel.SCMSAppConfigPath;
		if (!File.Exists(sCMSAppConfigPath))
		{
			SYCLog.Warn("设置看板服务激活配置失败，对应SCMS项目的SYC.SCMS.Host.exe.config文件不存在！");
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			using XmlReader xmlReader = XmlReader.Create(sCMSAppConfigPath, xmlReaderSettings);
			xmlDocument.Load(xmlReader);
			foreach (XmlElement childNode in xmlDocument.SelectSingleNode("configuration").SelectSingleNode("appSettings").ChildNodes)
			{
				if (childNode.GetAttribute("key") == "BoardEnable")
				{
					childNode.SetAttribute("value", argBoardEnable ? "1" : "0");
					break;
				}
			}
			xmlReader.Close();
			xmlDocument.Save(sCMSAppConfigPath);
		}
		catch (Exception exception)
		{
			SYCLog.Error("设置看板服务激活配置出现异常(SetBoardEnable())", exception);
		}
	}
}
