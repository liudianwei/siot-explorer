using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SCMSDataBase;
using SCMSExplorer.Development;
using SCMSExplorer.Development.Windows;
using SCMSExplorer.Pages;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer;

public class ViewManageViewModel : Screen
{
	private delegate void OnRefreshViews(bool argRefreshMark);

	private static string SaveFolder;

	private ItemsControl MainItemsControl;

	private string CurrentSelectViewName;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	public static List<View> ViewList { get; set; } = new List<View>();

	public static ObservableCollection<ViewItemViewModel> ItemList { get; set; } = new ObservableCollection<ViewItemViewModel>();

	public ViewManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator)
	{
		SaveFolder = ShellViewModel.ProjectPath + "\\development\\";
		if (!Directory.Exists(SaveFolder))
		{
			Directory.CreateDirectory(SaveFolder);
		}
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		RefreshViews(argRefreshFolderMark: true);
	}

	public void ItemsControl_Loaded(object sender, RoutedEventArgs e)
	{
		MainItemsControl = sender as ItemsControl;
	}

	public static void RefreshViews(bool argRefreshFolderMark = false)
	{
		if (argRefreshFolderMark)
		{
			ViewList.Clear();
			foreach (FileInfo item3 in FileHelper.GetFile(SaveFolder, ".view"))
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item3.FullName);
				ViewList.Add(new View
				{
					Name = fileNameWithoutExtension,
					UpdateTime = item3.LastWriteTime
				});
			}
		}
		ItemList.Clear();
		foreach (View view in ViewList)
		{
			ViewItemViewModel item = new ViewItemViewModel(view);
			ItemList.Add(item);
		}
		ViewItemViewModel item2 = new ViewItemViewModel(new View
		{
			Name = "新建",
			IsNewView = true
		});
		ItemList.Add(item2);
	}

	public void AsynRefreshViews()
	{
		if (MainItemsControl != null)
		{
			MainItemsControl.Dispatcher.Invoke(new OnRefreshViews(RefreshViews));
		}
	}

	public void ShowDevelopmentView(string argViewName, int argHeight, int argWidth, Brush argBrush)
	{
		if (ShellViewModel.DevelopmentViewModel == null)
		{
			ShellViewModel.DevelopmentViewModel = new DevelopmentViewModel(WindowManager, ViewManager, EventAggregator, SaveFolder);
			WindowManager.ShowWindow(ShellViewModel.DevelopmentViewModel);
		}
		else
		{
			ShellViewModel.DevelopmentViewModel.SetTopmost();
		}
		if (!string.IsNullOrEmpty(argViewName))
		{
			string argSaveFilePath = SaveFolder + argViewName + ".view";
			ShellViewModel.DevelopmentViewModel.AddView(argSaveFilePath, argHeight, argWidth, argBrush);
		}
	}

	public void ShowDevelopmentView(string argViewName)
	{
		if (ShellViewModel.DevelopmentViewModel == null)
		{
			ShellViewModel.DevelopmentViewModel = new DevelopmentViewModel(WindowManager, ViewManager, EventAggregator, SaveFolder);
			WindowManager.ShowWindow(ShellViewModel.DevelopmentViewModel);
		}
		else
		{
			ShellViewModel.DevelopmentViewModel.SetTopmost();
		}
		if (!string.IsNullOrEmpty(argViewName) && !ShellViewModel.DevelopmentViewModel.SetTabItemActivate(argViewName))
		{
			string argSaveFilePath = SaveFolder + argViewName + ".view";
			ShellViewModel.DevelopmentViewModel.AddView(argSaveFilePath, null, argHasModified: false);
		}
	}

	public void ViewItemClick(object sender, RoutedEventArgs e)
	{
		string argViewName = ((sender as Button).DataContext as ViewItemViewModel).ViewName;
		if (argViewName == "新建")
		{
			int argHeight = 0;
			int argWidth = 0;
			Brush argBrush = null;
			if (GetViewName(out argViewName, out argHeight, out argWidth, out argBrush))
			{
				ShowDevelopmentView(argViewName, argHeight, argWidth, argBrush);
			}
		}
		else
		{
			ShowDevelopmentView(argViewName);
		}
	}

	public void ViewItemMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		ViewItemViewModel viewItemViewModel = (sender as Button).DataContext as ViewItemViewModel;
		CurrentSelectViewName = viewItemViewModel.ViewName;
	}

	public bool GetViewName(out string argViewName, out int argHeight, out int argWidth, out Brush argBrush)
	{
		argViewName = null;
		argHeight = 0;
		argWidth = 0;
		argBrush = Brushes.White;
		ViewViewModel viewViewModel = new ViewViewModel(SaveFolder, 1);
		if (WindowManager.ShowDialog(viewViewModel) ?? true)
		{
			argViewName = viewViewModel.CurrentViewName;
			argHeight = viewViewModel.GetHeight();
			argWidth = viewViewModel.GetWidth();
			argBrush = viewViewModel.BackgroundColor;
			ViewList.Add(new View
			{
				Name = argViewName
			});
			Task.Factory.StartNew(AsynRefreshViews);
			return true;
		}
		return false;
	}

	public void AddView()
	{
		ViewViewModel viewViewModel = new ViewViewModel(SaveFolder, 1);
		if (WindowManager.ShowDialog(viewViewModel) ?? true)
		{
			string currentViewName = viewViewModel.CurrentViewName;
			int height = viewViewModel.GetHeight();
			int width = viewViewModel.GetWidth();
			Brush backgroundColor = viewViewModel.BackgroundColor;
			ViewList.Add(new View
			{
				Name = currentViewName
			});
			Task.Factory.StartNew(AsynRefreshViews);
			ShowDevelopmentView(currentViewName, height, width, backgroundColor);
		}
	}

	public void DeleteView()
	{
		if (string.IsNullOrEmpty(CurrentSelectViewName))
		{
			return;
		}
		if (ShellViewModel.DevelopmentViewModel != null && ShellViewModel.DevelopmentViewModel.HasTabItem(CurrentSelectViewName))
		{
			SYCMessageBox.Show($"请关闭编辑器中的界面<{CurrentSelectViewName}>后进行删除操作！");
		}
		else
		{
			if (SYCMessageBox.Show($"是否确定删除界面【{CurrentSelectViewName}】？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
			{
				return;
			}
			string text = SaveFolder + CurrentSelectViewName + ".view";
			if (File.Exists(text))
			{
				try
				{
					File.Delete(text);
				}
				catch (Exception exception)
				{
					SYCLog.Error($"删除<{text}>文件失败", exception);
					SYCMessageBox.Show($"删除<{text}>文件失败！");
					return;
				}
			}
			using (ScmsDbContext scmsDbContext = new ScmsDbContext())
			{
				List<SCMSChildMenu> list = scmsDbContext.SCMSChildMenu.Where((SCMSChildMenu l) => l.SCMSChildMenuKey == CurrentSelectViewName && l.SCMSMenuType == "view").ToList();
				if (list != null && list.Count > 0)
				{
					scmsDbContext.SCMSChildMenu.RemoveRange(list);
					scmsDbContext.SaveChanges();
				}
				List<SCMSRight> list2 = (from r in scmsDbContext.SCMSRight
					join cm in scmsDbContext.SCMSChildMenu on r.SCMSChildMenuID equals cm.SCMSChildMenuID
					where cm.SCMSChildMenuKey == CurrentSelectViewName
					select r).ToList();
				if (list2 != null && list2.Count > 0)
				{
					foreach (SCMSRight aaa in list2)
					{
						List<SCMSUserRight> list3 = scmsDbContext.SCMSUserRight.Where((SCMSUserRight l) => l.SCMSRightID == aaa.SCMSRightID).ToList();
						if (list3.Count > 0)
						{
							scmsDbContext.SCMSUserRight.RemoveRange(list3);
						}
					}
					foreach (SCMSRight aaa2 in list2)
					{
						List<SCMSRoleRight> list4 = scmsDbContext.SCMSRoleRight.Where((SCMSRoleRight l) => l.SCMSRightID == aaa2.SCMSRightID).ToList();
						if (list4.Count > 0)
						{
							scmsDbContext.SCMSRoleRight.RemoveRange(list4);
						}
					}
					scmsDbContext.SCMSRight.RemoveRange(list2);
					scmsDbContext.SaveChanges();
				}
			}
			RefreshViews(argRefreshFolderMark: true);
		}
	}

	public bool CheckCanSaveViewName(string argViewName)
	{
		if (!string.IsNullOrEmpty(argViewName))
		{
			if (ViewList.SingleOrDefault((View l) => l.Name == argViewName) != null)
			{
				SYCMessageBox.Show($"界面<{argViewName}>已存在，请重新命名！");
				return false;
			}
			return true;
		}
		SYCMessageBox.Show($"界面名称不能为空！");
		return false;
	}

	public void RenameView()
	{
	}

	public void RefreshFolderView()
	{
		foreach (FileInfo item in FileHelper.GetFile(SaveFolder, ".view"))
		{
			string name = Path.GetFileNameWithoutExtension(item.FullName);
			if (ViewList.SingleOrDefault((View l) => l.Name == name) == null)
			{
				ViewList.Add(new View
				{
					Name = name,
					UpdateTime = item.LastWriteTime
				});
			}
		}
	}

	public void CreateReplicaView()
	{
		if (string.IsNullOrEmpty(CurrentSelectViewName))
		{
			return;
		}
		string text = CurrentSelectViewName;
		if (text.EndsWith(")"))
		{
			string pattern = "[(][\\d]+[)]";
			MatchCollection matchCollection = Regex.Matches(text, pattern);
			int count = matchCollection.Count;
			if (count > 0)
			{
				Match match = matchCollection[count - 1];
				if (int.TryParse(match.Value.Remove(match.Value.Count() - 1, 1).Remove(0, 1), out var _))
				{
					text = text.Replace(match.Value, "");
				}
			}
		}
		int num = 0;
		foreach (View view in ViewList)
		{
			string name = view.Name;
			if (!name.StartsWith(text) || !name.EndsWith(")"))
			{
				continue;
			}
			name = name.Remove(name.Count() - 1, 1);
			name = name.Remove(0, text.Count());
			if (name.StartsWith("("))
			{
				name = name.Remove(0, 1);
				if (int.TryParse(name, out var result2) && result2 > num)
				{
					num = result2;
				}
			}
		}
		string text2 = $"{text}({num + 1})";
		string destFileName = SaveFolder + text2 + ".view";
		string sourceFileName = SaveFolder + CurrentSelectViewName + ".view";
		try
		{
			File.Copy(sourceFileName, destFileName);
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show($"创建副本【{text2}】失败！");
			SYCLog.Error("创建副本失败", exception);
		}
		RefreshViews(argRefreshFolderMark: true);
	}
}
