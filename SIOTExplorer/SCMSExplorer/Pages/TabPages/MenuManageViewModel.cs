using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Prism.Modularity;
using SCMSDataBase;
using SCMSExplorerData;
using SYC.AuthManager;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.SCMS.AttributeInfo;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class MenuManageViewModel : Screen
{
	protected class ChildMenuUnit
	{
		public SCMSChildMenu ChildMenu { get; set; }

		public SCMSModel Model { get; set; }
	}

	public class MainMenuDataItem
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Guid ID { get; set; }

		public string Key { get; set; }

		public string Name { get; set; }

		public int Count { get; set; }

		public bool IsActivate { get; set; }
	}

	public class ChildMenuDataItem
	{
		public bool Up { get; set; } = true;

		public bool Down { get; set; } = true;

		public int NO { get; set; }

		public Guid ID { get; set; }

		public string Key { get; set; }

		public string Name { get; set; }

		public Guid ModelID { get; set; }

		public string ModelKey { get; set; }

		public string SystemName { get; set; }

		public string Type { get; set; }

		public bool IsActivate { get; set; }
	}

	private DataGrid MainMenuDataGrid;

	private DataGrid ChildMenulDataGrid;

	private Guid MonitiringMainMenuGuid = new Guid("81B4400A-E73E-43C4-8B84-EEEF31CDDC73");

	internal static Guid MonitiringModelGuid = new Guid("AA239AE2-8B58-4404-A275-C0EC57160AA5");

	private List<ModelInfoAttribute> ModelInfoAttributes = new List<ModelInfoAttribute>();

	public static Dictionary<RightInfoAttribute, Guid> LoadRightInfoAttributeList = new Dictionary<RightInfoAttribute, Guid>();

	public static List<ModuleParaInfoAttribute> LoadModuleParaInfoAttributeList = new List<ModuleParaInfoAttribute>();

	private List<string> ViewInfos = new List<string>();

	private Dictionary<string, List<AuthorityControlClass>> AuthorityControlDic = new Dictionary<string, List<AuthorityControlClass>>();

	private MainMenuDataItem m_currentMainMenuDataItem;

	protected Dictionary<Guid, ObservableCollection<ChildMenuDataItem>> ChildMenuDictionary;

	private Visibility _menuTitleVisibility;

	public MainMenuDataItem CurrentMainMenuDataItem
	{
		get
		{
			return m_currentMainMenuDataItem;
		}
		set
		{
			if (m_currentMainMenuDataItem != value)
			{
				m_currentMainMenuDataItem = value;
				OnPropertyChanged("CurrentMainMenuDataItem");
				LoadChildMenuList();
			}
		}
	}

	public ObservableCollection<MainMenuDataItem> MainMenuList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("MainMenuList");
			}
		}
	}

	public string SelectChildMenuInfo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SelectChildMenuInfo");
			}
		}
	}

	public int SelectChildCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("SelectChildCount");
			}
		}
	}

	public int TotalChildCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("TotalChildCount");
			}
		}
	}

	public Visibility MenuVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("MenuVisibility");
			}
		}
	}

	public Visibility AppMenuVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AppMenuVisibility");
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

	public MenuDescripts MenuDescripts
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("MenuDescripts");
			}
		}
	}

	public Visibility MenuTitleVisibility
	{
		get
		{
			return _menuTitleVisibility;
		}
		set
		{
			if (_menuTitleVisibility != value)
			{
				SetAndNotify(ref _menuTitleVisibility, value, "MenuTitleVisibility");
				OnPropertyChanged("MenuTitleVisibility");
			}
		}
	}

	public ChildMenuDataItem CurrentChildMenuDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentChildMenuDataItem");
			}
		}
	}

	public ObservableCollection<ChildMenuDataItem> ChildMenuDataList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ChildMenuDataList");
			}
		}
	}

	public MenuManageViewModel()
	{
		MainMenuList = new ObservableCollection<MainMenuDataItem>();
		ChildMenuDictionary = new Dictionary<Guid, ObservableCollection<ChildMenuDataItem>>();
		SelectChildMenuInfo = "已选：0/0";
		AppMenuVisibility = Visibility.Collapsed;
		ChildMenuDataList = new ObservableCollection<ChildMenuDataItem>();
		Init();
		InitMenuDescript();
	}

	public MenuManageViewModel(bool init)
	{
		MainMenuList = new ObservableCollection<MainMenuDataItem>();
		ChildMenuDictionary = new Dictionary<Guid, ObservableCollection<ChildMenuDataItem>>();
		SelectChildMenuInfo = "已选：0/0";
		AppMenuVisibility = Visibility.Collapsed;
		ChildMenuDataList = new ObservableCollection<ChildMenuDataItem>();
		if (init)
		{
			Init();
		}
		InitMenuDescript();
	}

	private void InitMenuDescript()
	{
		MenuDescripts = new MenuDescripts
		{
			ChildMenu = "子菜单",
			ChildMenutName = "子菜单名称",
			ChildSystemName = "系统名称",
			MainMenu = "主菜单",
			MainMenuCount = "子菜单数",
			MainMenuName = "主菜单名称"
		};
	}

	private void Init()
	{
		RefreshModelInfoAttribute();
		RefreshDatabaseModelInfo();
		RefreshDevelopedViewInfo();
		LoadMainMenuList();
		LoadChildMenuDictionary();
		Task.Factory.StartNew(RefreshDatabaseModelParaInfo);
	}

	protected void RefreshModelInfoAttribute()
	{
		string text = ConfigurationManagerHelper.Read("SCMSPath");
		if (string.IsNullOrEmpty(text))
		{
			text = AppDomain.CurrentDomain.BaseDirectory + "./../SCMS/";
		}
		if (!Directory.Exists(text))
		{
			return;
		}
		string[] files = Directory.GetFiles(text, "SYC_*.dll", SearchOption.TopDirectoryOnly);
		Type type = null;
		string[] array = files;
		for (int i = 0; i < array.Length; i++)
		{
			Type[] types = Assembly.LoadFrom(array[i]).GetTypes();
			try
			{
				IEnumerable<Type> enumerable = types.Where((Type l) => l.IsClass && typeof(UserControl).IsAssignableFrom(l));
				if (enumerable == null || enumerable.Count() <= 0)
				{
					continue;
				}
				type = types.FirstOrDefault((Type l) => l.IsClass && typeof(IModule).IsAssignableFrom(l));
				if (!(type != null))
				{
					continue;
				}
				object[] customAttributes = type.GetCustomAttributes(typeof(ModelInfoAttribute), inherit: true);
				foreach (object obj in customAttributes)
				{
					ModelInfoAttribute attr = obj as ModelInfoAttribute;
					if (attr == null || enumerable.Count((Type l) => l.Name == attr.ViewName) <= 0 || !AuthorizationHelper.CheckModuleAuthorization(attr.ModelKey))
					{
						continue;
					}
					ModelInfoAttributes.Add(attr);
					foreach (Type item2 in types.Where((Type l) => l.IsClass && l.Name.Contains("ViewModel")))
					{
						PropertyInfo[] properties = item2.GetProperties(BindingFlags.Instance | BindingFlags.Public);
						foreach (PropertyInfo propertyInfo in properties)
						{
							if (!propertyInfo.Name.EndsWith("RightID"))
							{
								continue;
							}
							object[] customAttributes2 = propertyInfo.GetCustomAttributes(typeof(RightInfoAttribute), inherit: true);
							for (int num3 = 0; num3 < customAttributes2.Length; num3++)
							{
								if (customAttributes2[num3] is RightInfoAttribute key && !LoadRightInfoAttributeList.ContainsKey(key))
								{
									LoadRightInfoAttributeList[key] = attr.ModelID;
								}
							}
						}
					}
					break;
				}
				customAttributes = type.GetCustomAttributes(typeof(ModuleParaInfoAttribute), inherit: true);
				for (int num = 0; num < customAttributes.Length; num++)
				{
					ModuleParaInfoAttribute item = customAttributes[num] as ModuleParaInfoAttribute;
					LoadModuleParaInfoAttributeList.Add(item);
				}
			}
			catch
			{
			}
		}
	}

	protected virtual IEnumerable<FileInfo> GetViews()
	{
		return FileHelper.GetFile(ShellViewModel.ProjectPath + "\\development\\", ".view");
	}

	protected virtual void LoadAuthority(FileInfo file)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FullName);
		ZipHelper zipHelper = new ZipHelper();
		zipHelper.Load(file.FullName);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using Stream stream = zipHelper.GetData("authoritycontrollist");
		if (stream != null)
		{
			List<AuthorityControlClass> value = (List<AuthorityControlClass>)binaryFormatter.Deserialize(stream);
			AuthorityControlDic[fileNameWithoutExtension] = value;
		}
	}

	protected void RefreshDevelopedViewInfo()
	{
		ViewInfos.Clear();
		foreach (FileInfo view in GetViews())
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(view.FullName);
			ViewInfos.Add(fileNameWithoutExtension);
			LoadAuthority(view);
		}
	}

	protected void RefreshDatabaseModelInfo()
	{
		using ScmsDbContext scmsDbContext = new ScmsDbContext();
		foreach (ModelInfoAttribute item in ModelInfoAttributes)
		{
			SCMSModel sCMSModel = scmsDbContext.SCMSModel.FirstOrDefault((SCMSModel l) => l.SCMSModelID == item.ModelID);
			if (sCMSModel == null)
			{
				sCMSModel = new SCMSModel
				{
					SCMSModelID = item.ModelID,
					SCMSGroupID = item.GroupID,
					SCMSModelKey = item.ModelKey,
					SCMSModelName = item.ModelName,
					SCMSModelValid = true
				};
				scmsDbContext.SCMSModel.Add(sCMSModel);
			}
			else
			{
				sCMSModel.SCMSGroupID = item.GroupID;
				sCMSModel.SCMSModelKey = item.ModelKey;
				sCMSModel.SCMSModelName = item.ModelName;
				sCMSModel.SCMSModelValid = true;
			}
		}
		List<Guid> list = ModelInfoAttributes.Select((ModelInfoAttribute l) => l.ModelID).ToList();
		List<Guid> list2 = scmsDbContext.SCMSModel.Select((SCMSModel l) => l.SCMSModelID).ToList();
		List<Guid> list3 = list2;
		if (list != null && list2 != null)
		{
			list3 = list2.Except(list).ToList();
		}
		foreach (Guid m in list3)
		{
			SCMSModel sCMSModel2 = scmsDbContext.SCMSModel.FirstOrDefault((SCMSModel l) => l.SCMSModelID == m);
			if (sCMSModel2 != null)
			{
				sCMSModel2.SCMSModelValid = false;
			}
		}
		scmsDbContext.SaveChanges();
	}

	protected void RefreshDatabaseModelParaInfo()
	{
		using ScmsDbContext scmsDbContext = new ScmsDbContext();
		try
		{
			foreach (ModuleParaInfoAttribute item in LoadModuleParaInfoAttributeList)
			{
				SCMSModulePara sCMSModulePara = scmsDbContext.SCMSModulePara.FirstOrDefault((SCMSModulePara l) => l.ModuleParaId == item.ParaID);
				if (sCMSModulePara == null)
				{
					sCMSModulePara = new SCMSModulePara
					{
						ModuleParaId = item.ParaID,
						SCMSModelID = item.ModuleID,
						ParaType = item.ParaType,
						ParaName = item.ParaName,
						DefaultValue = item.DefalutValue
					};
					scmsDbContext.SCMSModulePara.Add(sCMSModulePara);
				}
				else
				{
					sCMSModulePara.SCMSModelID = item.ModuleID;
					sCMSModulePara.ParaType = item.ParaType;
					sCMSModulePara.ParaName = item.ParaName;
					sCMSModulePara.DefaultValue = item.DefalutValue;
				}
			}
			List<Guid> list = LoadModuleParaInfoAttributeList.Select((ModuleParaInfoAttribute l) => l.ParaID).ToList();
			List<Guid> list2 = scmsDbContext.SCMSModulePara.Select((SCMSModulePara l) => l.ModuleParaId).ToList();
			List<Guid> list3 = list2;
			if (list != null && list2 != null)
			{
				list3 = list2.Except(list).ToList();
			}
			foreach (Guid m in list3)
			{
				SCMSModulePara sCMSModulePara2 = scmsDbContext.SCMSModulePara.FirstOrDefault((SCMSModulePara l) => l.ModuleParaId == m);
				if (sCMSModulePara2 != null)
				{
					IQueryable<SCMSModuleParaEume> queryable = scmsDbContext.SCMSModuleParaEume.Where((SCMSModuleParaEume l) => l.ModuleParaId == m);
					if (queryable != null)
					{
						scmsDbContext.SCMSModuleParaEume.RemoveRange(queryable);
					}
					scmsDbContext.SCMSModulePara.Remove(sCMSModulePara2);
				}
			}
			scmsDbContext.SaveChanges();
		}
		catch (Exception ex)
		{
			SYCLog.Error("RefreshDatabaseModelParaInfo操作失败！" + ex.ToString());
		}
	}

	public void MainMenuDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }))
		{
			return;
		}
		if (tag?.ToString() == "app")
		{
			if (AppMenuVisibility == Visibility.Visible)
			{
				MainMenuDataGrid = sender as DataGrid;
				MainMenuDataGrid.SelectedIndex = 0;
			}
		}
		else if (MenuVisibility == Visibility.Visible)
		{
			MainMenuDataGrid = sender as DataGrid;
			MainMenuDataGrid.SelectedIndex = 0;
		}
	}

	public void MainMenuDataGridCommitEdit()
	{
		if (MainMenuDataGrid != null)
		{
			MainMenuDataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshMainMenuDataGrid()
	{
		if (MainMenuDataGrid != null)
		{
			MainMenuDataGridCommitEdit();
			MainMenuDataGrid.Items.Refresh();
		}
	}

	public void RefreshMainMenuList()
	{
		if (MainMenuList == null || MainMenuList.Count <= 0)
		{
			return;
		}
		int num = MainMenuList.Min((MainMenuDataItem l) => l.NO);
		int num2 = MainMenuList.Max((MainMenuDataItem l) => l.NO);
		foreach (MainMenuDataItem item in MainMenuList.OrderBy((MainMenuDataItem l) => l.NO))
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
		List<MainMenuDataItem> list = MainMenuList.OrderBy((MainMenuDataItem l) => l.NO).ToList();
		MainMenuList = new ObservableCollection<MainMenuDataItem>(list);
	}

	public void SetMainMenuItemUp(object sender, MouseButtonEventArgs e)
	{
		MainMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: MainMenuDataItem dataContext }))
		{
			return;
		}
		CurrentMainMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (MainMenuList == null)
		{
			return;
		}
		IEnumerable<MainMenuDataItem> enumerable = MainMenuList.Where((MainMenuDataItem l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((MainMenuDataItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			MainMenuDataItem mainMenuDataItem = MainMenuList.SingleOrDefault((MainMenuDataItem l) => l.NO == index);
			MainMenuDataItem mainMenuDataItem2 = MainMenuList.SingleOrDefault((MainMenuDataItem l) => l.NO == exchangeIndex);
			if (mainMenuDataItem != null && mainMenuDataItem2 != null)
			{
				mainMenuDataItem.NO = exchangeIndex;
				mainMenuDataItem2.NO = index;
				RefreshMainMenuList();
			}
		}
	}

	public void SetMainMenuItemDown(object sender, MouseButtonEventArgs e)
	{
		MainMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: MainMenuDataItem dataContext }))
		{
			return;
		}
		CurrentMainMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (MainMenuList == null)
		{
			return;
		}
		IEnumerable<MainMenuDataItem> enumerable = MainMenuList.Where((MainMenuDataItem l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((MainMenuDataItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			MainMenuDataItem mainMenuDataItem = MainMenuList.SingleOrDefault((MainMenuDataItem l) => l.NO == index);
			MainMenuDataItem mainMenuDataItem2 = MainMenuList.SingleOrDefault((MainMenuDataItem l) => l.NO == exchangeIndex);
			if (mainMenuDataItem != null && mainMenuDataItem2 != null)
			{
				mainMenuDataItem.NO = exchangeIndex;
				mainMenuDataItem2.NO = index;
				RefreshMainMenuList();
			}
		}
	}

	public void SetMainMenuItemTop(object sender, MouseButtonEventArgs e)
	{
		MainMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: MainMenuDataItem dataContext }))
		{
			return;
		}
		CurrentMainMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (MainMenuList == null)
		{
			return;
		}
		MainMenuDataItem mainMenuDataItem = MainMenuList.SingleOrDefault((MainMenuDataItem l) => l.NO == index);
		if (mainMenuDataItem != null)
		{
			IEnumerable<MainMenuDataItem> enumerable = MainMenuList.Where((MainMenuDataItem l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (MainMenuDataItem item in enumerable)
				{
					item.NO++;
				}
			}
			mainMenuDataItem.NO = 1;
		}
		RefreshMainMenuList();
	}

	public void SetMainMenuItemBottom(object sender, MouseButtonEventArgs e)
	{
		MainMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: MainMenuDataItem dataContext }))
		{
			return;
		}
		CurrentMainMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (MainMenuList != null)
		{
			int num = MainMenuList.Max((MainMenuDataItem l) => l.NO);
			MainMenuDataItem mainMenuDataItem = MainMenuList.SingleOrDefault((MainMenuDataItem l) => l.NO == index);
			if (mainMenuDataItem != null)
			{
				mainMenuDataItem.NO = num + 1;
			}
			RefreshMainMenuList();
		}
	}

	protected virtual IQueryable<SCMSMainMenu> QueryMainMenu(ScmsDbContext db)
	{
		return from l in db.SCMSMainMenu
			where (int)l.TargetFor == 0
			orderby l.SCMSMainMenuRank
			select l;
	}

	protected void LoadMainMenuList()
	{
		using ScmsDbContext db = new ScmsDbContext();
		int num = 1;
		foreach (SCMSMainMenu item2 in QueryMainMenu(db))
		{
			MainMenuDataItem item = new MainMenuDataItem
			{
				NO = num,
				ID = item2.SCMSMainMenuID,
				Key = item2.SCMSMainMenuKey,
				Name = item2.SCMSMainMenuName,
				IsActivate = item2.SCMSIsActivate
			};
			MainMenuList.Add(item);
			num++;
		}
		RefreshMainMenuList();
	}

	protected virtual void DecorateMainMenu(MainMenuDataItem item)
	{
	}

	public void AddMainMenu()
	{
		int nO = 1;
		if (MainMenuList.Count > 0)
		{
			nO = MainMenuList.Max((MainMenuDataItem l) => l.NO) + 1;
		}
		MainMenuDataItem mainMenuDataItem = new MainMenuDataItem
		{
			NO = nO,
			ID = Guid.NewGuid(),
			Key = nO.ToString(),
			Name = "",
			Count = 0,
			IsActivate = true
		};
		DecorateMainMenu(mainMenuDataItem);
		List<ChildMenuDataItem> list = CreateAllModelCollection();
		ChildMenuDictionary.Add(mainMenuDataItem.ID, new ObservableCollection<ChildMenuDataItem>(list));
		MainMenuList.Add(mainMenuDataItem);
		RefreshMainMenuList();
	}

	public void DeleteMainMenu()
	{
		if (CurrentMainMenuDataItem == null)
		{
			SYCMessageBox.Show("请选择要删除的主菜单");
		}
		else
		{
			if (SYCMessageBox.Show($"是否要删除<{CurrentMainMenuDataItem.Name}>！", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				using (ScmsDbContext scmsDbContext = new ScmsDbContext())
				{
					List<Guid> list = (from l in scmsDbContext.SCMSChildMenu
						where l.SCMSMainMenuID == CurrentMainMenuDataItem.ID
						select l.SCMSChildMenuID).ToList();
					if (list != null)
					{
						foreach (Guid item in list)
						{
							List<SCMSRight> list2 = scmsDbContext.SCMSRight.Where((SCMSRight l) => l.SCMSChildMenuID == item).ToList();
							if (list2 != null)
							{
								if (list2.Count > 0)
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
								}
								scmsDbContext.SCMSRight.RemoveRange(list2);
							}
							SCMSChildMenu sCMSChildMenu = scmsDbContext.SCMSChildMenu.FirstOrDefault((SCMSChildMenu l) => l.SCMSChildMenuID == item);
							if (sCMSChildMenu != null)
							{
								scmsDbContext.SCMSChildMenu.Remove(sCMSChildMenu);
							}
						}
					}
					SCMSMainMenu sCMSMainMenu = scmsDbContext.SCMSMainMenu.FirstOrDefault((SCMSMainMenu l) => l.SCMSMainMenuID == CurrentMainMenuDataItem.ID);
					if (sCMSMainMenu != null)
					{
						scmsDbContext.SCMSMainMenu.Remove(sCMSMainMenu);
					}
					scmsDbContext.SaveChanges();
				}
				if (ChildMenuDictionary.ContainsKey(CurrentMainMenuDataItem.ID))
				{
					ChildMenuDictionary.Remove(CurrentMainMenuDataItem.ID);
				}
				MainMenuList.Remove(CurrentMainMenuDataItem);
				if (MainMenuList.Count > 0)
				{
					MainMenuDataGrid.SelectedIndex = 0;
				}
				else
				{
					SelectChildMenuInfo = "已选：0/0";
					SelectChildCount = 0;
					TotalChildCount = 0;
					ChildMenuDataList.Clear();
				}
				SYCMessageBox.Show("删除操作成功！");
			}
			catch (Exception ex)
			{
				SYCLog.Error("DeleteMainMenu删除操作失败！" + ex.ToString());
				SYCMessageBox.Show("删除操作失败！");
			}
			RefreshMainMenuList();
		}
	}

	public void ChildMenuDataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }))
		{
			return;
		}
		if (tag?.ToString() == "app")
		{
			if (AppMenuVisibility == Visibility.Visible)
			{
				ChildMenulDataGrid = sender as DataGrid;
			}
		}
		else if (MenuVisibility == Visibility.Visible)
		{
			ChildMenulDataGrid = sender as DataGrid;
		}
	}

	public void ChildMenuDataGridCommitEdit()
	{
		if (ChildMenulDataGrid != null)
		{
			ChildMenulDataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		}
	}

	public void RefreshChildMenuDataGrid()
	{
		if (ChildMenulDataGrid != null)
		{
			ChildMenuDataGridCommitEdit();
			ChildMenulDataGrid.Items.Refresh();
		}
	}

	public void RefreshChildMenuDataList()
	{
		if (ChildMenuDataList == null || ChildMenuDataList.Count <= 0)
		{
			return;
		}
		int num = ChildMenuDataList.Min((ChildMenuDataItem l) => l.NO);
		int num2 = ChildMenuDataList.Max((ChildMenuDataItem l) => l.NO);
		foreach (ChildMenuDataItem item in ChildMenuDataList.OrderBy((ChildMenuDataItem l) => l.NO))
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
		List<ChildMenuDataItem> list = ChildMenuDataList.OrderBy((ChildMenuDataItem l) => l.NO).ToList();
		ChildMenuDataList = new ObservableCollection<ChildMenuDataItem>(list);
	}

	public void SetChildMenuItemUp(object sender, MouseButtonEventArgs e)
	{
		ChildMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: ChildMenuDataItem dataContext }))
		{
			return;
		}
		CurrentChildMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (ChildMenuDataList == null)
		{
			return;
		}
		IEnumerable<ChildMenuDataItem> enumerable = ChildMenuDataList.Where((ChildMenuDataItem l) => l.NO < index);
		if (enumerable == null)
		{
			return;
		}
		int exchangeIndex = enumerable.Max((ChildMenuDataItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			ChildMenuDataItem childMenuDataItem = ChildMenuDataList.SingleOrDefault((ChildMenuDataItem l) => l.NO == index);
			ChildMenuDataItem childMenuDataItem2 = ChildMenuDataList.SingleOrDefault((ChildMenuDataItem l) => l.NO == exchangeIndex);
			if (childMenuDataItem != null && childMenuDataItem2 != null)
			{
				childMenuDataItem.NO = exchangeIndex;
				childMenuDataItem2.NO = index;
				RefreshChildMenuDataList();
			}
		}
	}

	public void SetChildMenuItemDown(object sender, MouseButtonEventArgs e)
	{
		ChildMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: ChildMenuDataItem dataContext }))
		{
			return;
		}
		CurrentChildMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (ChildMenuDataList == null)
		{
			return;
		}
		IEnumerable<ChildMenuDataItem> enumerable = ChildMenuDataList.Where((ChildMenuDataItem l) => l.NO > index);
		if (enumerable == null || enumerable.ToList().Count <= 0)
		{
			return;
		}
		int exchangeIndex = enumerable.Min((ChildMenuDataItem l) => l.NO);
		if (exchangeIndex > 0)
		{
			ChildMenuDataItem childMenuDataItem = ChildMenuDataList.SingleOrDefault((ChildMenuDataItem l) => l.NO == index);
			ChildMenuDataItem childMenuDataItem2 = ChildMenuDataList.SingleOrDefault((ChildMenuDataItem l) => l.NO == exchangeIndex);
			if (childMenuDataItem != null && childMenuDataItem2 != null)
			{
				childMenuDataItem.NO = exchangeIndex;
				childMenuDataItem2.NO = index;
				RefreshChildMenuDataList();
			}
		}
	}

	public void SetChildMenuItemTop(object sender, MouseButtonEventArgs e)
	{
		ChildMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: ChildMenuDataItem dataContext }))
		{
			return;
		}
		CurrentChildMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (ChildMenuDataList == null)
		{
			return;
		}
		ChildMenuDataItem childMenuDataItem = ChildMenuDataList.SingleOrDefault((ChildMenuDataItem l) => l.NO == index);
		if (childMenuDataItem != null)
		{
			IEnumerable<ChildMenuDataItem> enumerable = ChildMenuDataList.Where((ChildMenuDataItem l) => l.NO != index);
			if (enumerable != null)
			{
				foreach (ChildMenuDataItem item in enumerable)
				{
					item.NO++;
				}
			}
			childMenuDataItem.NO = 1;
		}
		RefreshChildMenuDataList();
	}

	public void SetChildMenuItemBottom(object sender, MouseButtonEventArgs e)
	{
		ChildMenuDataGridCommitEdit();
		if (!(sender is Button { DataContext: ChildMenuDataItem dataContext }))
		{
			return;
		}
		CurrentChildMenuDataItem = dataContext;
		int index = dataContext.NO;
		if (ChildMenuDataList != null)
		{
			int num = ChildMenuDataList.Max((ChildMenuDataItem l) => l.NO);
			ChildMenuDataItem childMenuDataItem = ChildMenuDataList.SingleOrDefault((ChildMenuDataItem l) => l.NO == index);
			if (childMenuDataItem != null)
			{
				childMenuDataItem.NO = num + 1;
			}
			RefreshChildMenuDataList();
		}
	}

	private List<ChildMenuDataItem> GreateMonitoringModelCollection(int argCount = 1)
	{
		RefreshDevelopedViewInfo();
		List<ChildMenuDataItem> list = new List<ChildMenuDataItem>();
		ModelInfoAttribute modelInfoAttribute = ModelInfoAttributes.FirstOrDefault((ModelInfoAttribute l) => l.ModelID == MonitiringModelGuid);
		if (modelInfoAttribute != null)
		{
			foreach (string viewInfo in ViewInfos)
			{
				ChildMenuDataItem item = new ChildMenuDataItem
				{
					NO = argCount,
					ID = Guid.NewGuid(),
					Key = viewInfo,
					Name = viewInfo,
					ModelID = modelInfoAttribute.ModelID,
					ModelKey = modelInfoAttribute.ModelKey,
					SystemName = viewInfo,
					Type = "view",
					IsActivate = false
				};
				list.Add(item);
				argCount++;
			}
		}
		return list;
	}

	private List<ChildMenuDataItem> CreateStandardModelCollection(int argCount = 1)
	{
		List<ChildMenuDataItem> list = new List<ChildMenuDataItem>();
		foreach (ModelInfoAttribute item2 in ModelInfoAttributes.Where((ModelInfoAttribute l) => l.ModelID != MonitiringModelGuid))
		{
			ChildMenuDataItem item = new ChildMenuDataItem
			{
				NO = argCount,
				ID = Guid.NewGuid(),
				Key = item2.ModelKey,
				Name = item2.ModelName,
				ModelID = item2.ModelID,
				ModelKey = item2.ModelKey,
				SystemName = item2.ModelName,
				Type = "model",
				IsActivate = false
			};
			list.Add(item);
			argCount++;
		}
		return list;
	}

	private List<ChildMenuDataItem> CreateAllModelCollection()
	{
		List<ChildMenuDataItem> list = new List<ChildMenuDataItem>();
		List<ChildMenuDataItem> collection = GreateMonitoringModelCollection();
		list.AddRange(collection);
		int argCount = list.Count + 1;
		collection = CreateStandardModelCollection(argCount);
		list.AddRange(collection);
		return list;
	}

	protected virtual IQueryable<ChildMenuUnit> QueryChildMenu(ScmsDbContext db, Guid argMainMenuID)
	{
		return from cm in db.SCMSChildMenu
			where (int)cm.TargetFor == 0
			join mm in db.SCMSMainMenu on cm.SCMSMainMenuID equals mm.SCMSMainMenuID
			join m in db.SCMSModel on cm.SCMSModelID equals m.SCMSModelID
			where m.SCMSModelValid && mm.SCMSMainMenuID == argMainMenuID
			select new ChildMenuUnit
			{
				ChildMenu = cm,
				Model = m
			};
	}

	private List<ChildMenuDataItem> GetChildMenuCollection(Guid argMainMenuID)
	{
		List<ChildMenuDataItem> list = new List<ChildMenuDataItem>();
		using ScmsDbContext db = new ScmsDbContext();
		List<ChildMenuUnit> source = QueryChildMenu(db, argMainMenuID).ToList();
		int num = 1;
		foreach (ChildMenuUnit item5 in from l in source
			orderby l.ChildMenu.SCMSIsActivate, l.ChildMenu.SCMSChildMenuRank
			select l)
		{
			string systemName = ((item5.ChildMenu.SCMSMenuType == "view") ? item5.ChildMenu.SCMSChildMenuKey : item5.Model.SCMSModelName);
			ChildMenuDataItem item = new ChildMenuDataItem
			{
				NO = num,
				ID = item5.ChildMenu.SCMSChildMenuID,
				Key = item5.ChildMenu.SCMSChildMenuKey,
				Name = item5.ChildMenu.SCMSChildMenuName,
				ModelID = item5.Model.SCMSModelID,
				ModelKey = item5.Model.SCMSModelKey,
				SystemName = systemName,
				Type = item5.ChildMenu.SCMSMenuType,
				IsActivate = item5.ChildMenu.SCMSIsActivate
			};
			list.Add(item);
			num++;
		}
		List<string> list2 = (from l in source
			where l.ChildMenu.SCMSMenuType == "view"
			select l.ChildMenu.SCMSChildMenuKey).ToList();
		List<string> list3 = ViewInfos;
		if (ViewInfos != null && list2 != null)
		{
			list3 = ViewInfos.Except(list2).ToList();
		}
		ModelInfoAttribute modelInfoAttribute = ModelInfoAttributes.FirstOrDefault((ModelInfoAttribute l) => l.ModelID == MonitiringModelGuid);
		if (modelInfoAttribute != null)
		{
			foreach (string item6 in list3)
			{
				ChildMenuDataItem item2 = new ChildMenuDataItem
				{
					NO = num,
					ID = Guid.NewGuid(),
					Key = item6,
					Name = item6,
					ModelID = modelInfoAttribute.ModelID,
					ModelKey = modelInfoAttribute.ModelKey,
					SystemName = item6,
					Type = "view",
					IsActivate = false
				};
				list.Add(item2);
				num++;
			}
		}
		List<Guid> list4 = source.Select((ChildMenuUnit l) => l.Model.SCMSModelID).ToList();
		List<Guid> list5 = (from l in ModelInfoAttributes
			where l.ModelID != MonitiringModelGuid
			select l.ModelID).ToList();
		List<Guid> list6 = list5;
		if (list4 != null && list5 != null)
		{
			list6 = list5.Except(list4).ToList();
		}
		foreach (Guid item3 in list6)
		{
			ModelInfoAttribute modelInfoAttribute2 = ModelInfoAttributes.FirstOrDefault((ModelInfoAttribute l) => l.ModelID == item3);
			ChildMenuDataItem item4 = new ChildMenuDataItem
			{
				NO = num,
				ID = Guid.NewGuid(),
				Key = modelInfoAttribute2.ModelKey,
				Name = modelInfoAttribute2.ModelName,
				ModelID = modelInfoAttribute2.ModelID,
				ModelKey = modelInfoAttribute2.ModelKey,
				SystemName = modelInfoAttribute2.ModelName,
				Type = "model",
				IsActivate = false
			};
			list.Add(item4);
			num++;
		}
		return list;
	}

	protected virtual void OnAddChildMenuDictionary(MainMenuDataItem mainMenu, IEnumerable<ChildMenuDataItem> childMenus)
	{
		ChildMenuDictionary.Add(mainMenu.ID, new ObservableCollection<ChildMenuDataItem>(childMenus));
	}

	public void LoadChildMenuDictionary()
	{
		ChildMenuDictionary.Clear();
		if (MainMenuList == null)
		{
			return;
		}
		using (new ScmsDbContext())
		{
			foreach (MainMenuDataItem mainMenu in MainMenuList)
			{
				List<ChildMenuDataItem> childMenuCollection = GetChildMenuCollection(mainMenu.ID);
				mainMenu.Count = childMenuCollection.Count((ChildMenuDataItem l) => l.IsActivate);
				OnAddChildMenuDictionary(mainMenu, childMenuCollection);
			}
		}
	}

	public void ChildMenuClick(object sender, RoutedEventArgs e)
	{
		CheckBox checkBox = sender as CheckBox;
		if (ChildMenulDataGrid.SelectedItems.Count > 1)
		{
			foreach (ChildMenuDataItem childMenuData in ChildMenuDataList)
			{
				foreach (object selectedItem in ChildMenulDataGrid.SelectedItems)
				{
					if (childMenuData.ID == (selectedItem as ChildMenuDataItem).ID)
					{
						childMenuData.IsActivate = checkBox.IsChecked.Value;
					}
				}
			}
		}
		ChildMenulDataGrid.Items.Refresh();
		RefreshCurrentMainMenuData();
	}

	public void RefreshCurrentMainMenuData()
	{
		if (CurrentMainMenuDataItem != null)
		{
			int num = ChildMenuDataList.Count((ChildMenuDataItem l) => l.IsActivate);
			IEnumerable<ChildMenuDataItem> childMenuDataList = ChildMenuDataList;
			childMenuDataList = OnQueryChildMenu(childMenuDataList, string.Empty);
			int num2 = childMenuDataList.Count();
			CurrentMainMenuDataItem.Count = num;
			SelectChildMenuInfo = $"已选：{num}/{num2}";
			SelectChildCount = num;
			TotalChildCount = num2;
			RefreshMainMenuDataGrid();
		}
	}

	public virtual void LoadChildMenuList()
	{
		if (CurrentMainMenuDataItem == null || !ChildMenuDictionary.ContainsKey(CurrentMainMenuDataItem.ID))
		{
			return;
		}
		ObservableCollection<ChildMenuDataItem> observableCollection = ChildMenuDictionary[CurrentMainMenuDataItem.ID];
		int argCount = observableCollection.Count + 1;
		List<ChildMenuDataItem> list = GreateMonitoringModelCollection(argCount);
		foreach (ChildMenuDataItem item in list)
		{
			if (observableCollection.FirstOrDefault((ChildMenuDataItem l) => l.SystemName == item.SystemName && l.Type == "view") == null)
			{
				observableCollection.Add(item);
			}
		}
		foreach (string item2 in (from l in observableCollection
			where l.ModelID == MonitiringModelGuid
			select l.SystemName).ToList())
		{
			if (list.FirstOrDefault((ChildMenuDataItem l) => l.SystemName == item2) == null)
			{
				ChildMenuDataItem childMenuDataItem = observableCollection.FirstOrDefault((ChildMenuDataItem l) => l.SystemName == item2);
				if (childMenuDataItem != null)
				{
					observableCollection.Remove(childMenuDataItem);
				}
			}
		}
		argCount = 1;
		using (ScmsDbContext scmsDbContext = new ScmsDbContext())
		{
			List<SCMSChildMenu> source = scmsDbContext.SCMSChildMenu.Where((SCMSChildMenu l) => l.SCMSMainMenuID == CurrentMainMenuDataItem.ID).ToList();
			foreach (ChildMenuDataItem item3 in observableCollection)
			{
				SCMSChildMenu sCMSChildMenu = source.FirstOrDefault((SCMSChildMenu l) => l.SCMSChildMenuKey == item3.Key);
				if (sCMSChildMenu != null)
				{
					item3.IsActivate = sCMSChildMenu.SCMSIsActivate;
				}
				item3.NO = argCount;
				argCount++;
			}
		}
		ChildMenuDataList = observableCollection;
		RefreshCurrentMainMenuData();
		RefreshChildMenuDataList();
	}

	protected virtual IEnumerable<ChildMenuDataItem> OnQueryChildMenu(IEnumerable<ChildMenuDataItem> origins, string keyword)
	{
		return origins.Where((ChildMenuDataItem l) => l.IsActivate || l.SystemName.Contains(keyword) || l.Name.Contains(keyword));
	}

	protected virtual void QueryChildMenuWithKeyword()
	{
		if (ChildMenuDictionary.ContainsKey(CurrentMainMenuDataItem.ID))
		{
			ChildMenuDataList = ChildMenuDictionary[CurrentMainMenuDataItem.ID];
			RefreshChildMenuDataList();
		}
	}

	public void QueryChildMenu()
	{
		if (CurrentMainMenuDataItem == null)
		{
			return;
		}
		LoadChildMenuList();
		if (KeyWord != null && KeyWord.Trim() != "")
		{
			string keyword = KeyWord.Trim();
			if (ChildMenuDictionary.ContainsKey(CurrentMainMenuDataItem.ID))
			{
				ObservableCollection<ChildMenuDataItem> origins = ChildMenuDictionary[CurrentMainMenuDataItem.ID];
				IEnumerable<ChildMenuDataItem> collection = OnQueryChildMenu(origins, keyword);
				ChildMenuDataList = new ObservableCollection<ChildMenuDataItem>(collection);
				RefreshChildMenuDataList();
			}
		}
		else
		{
			QueryChildMenuWithKeyword();
		}
	}

	public void ResetChildMenu()
	{
		if (CurrentMainMenuDataItem != null && SYCMessageBox.Show($"是否要重置<{CurrentMainMenuDataItem.Name}>主菜单的子菜单项？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			List<ChildMenuDataItem> childMenuCollection = GetChildMenuCollection(CurrentMainMenuDataItem.ID);
			CurrentMainMenuDataItem.Count = childMenuCollection.Count((ChildMenuDataItem l) => l.IsActivate);
			ChildMenuDictionary[CurrentMainMenuDataItem.ID] = ResetFilter(childMenuCollection);
			ChildMenuDataList = ChildMenuDictionary[CurrentMainMenuDataItem.ID];
			RefreshCurrentMainMenuData();
			RefreshChildMenuDataList();
		}
	}

	protected virtual ObservableCollection<ChildMenuDataItem> ResetFilter(IEnumerable<ChildMenuDataItem> items)
	{
		return new ObservableCollection<ChildMenuDataItem>(items);
	}

	protected virtual void OnCreatedSCMSMainMenu(SCMSMainMenu mainMenu)
	{
		mainMenu.TargetFor = SCMSTargetFors.Local;
	}

	protected virtual void OnCreatedSCMSChildMenu(SCMSChildMenu childMenu)
	{
		childMenu.TargetFor = SCMSTargetFors.Local;
	}

	public void Save()
	{
		MainMenuDataGridCommitEdit();
		ChildMenuDataGridCommitEdit();
		try
		{
			using (ScmsDbContext scmsDbContext = new ScmsDbContext())
			{
				if (MainMenuList != null)
				{
					foreach (MainMenuDataItem mm in MainMenuList)
					{
						if (string.IsNullOrEmpty(mm.Name))
						{
							SYCMessageBox.Show($"序号<{mm.NO}>项{MenuDescripts.MainMenuName}不能为空！");
							return;
						}
						SCMSMainMenu sCMSMainMenu = scmsDbContext.SCMSMainMenu.FirstOrDefault((SCMSMainMenu l) => l.SCMSMainMenuID == mm.ID);
						if (sCMSMainMenu != null)
						{
							sCMSMainMenu.SCMSMainMenuKey = mm.Key;
							sCMSMainMenu.SCMSMainMenuName = mm.Name;
							sCMSMainMenu.SCMSMainMenuRank = mm.NO;
							sCMSMainMenu.SCMSIsActivate = mm.IsActivate;
							continue;
						}
						sCMSMainMenu = new SCMSMainMenu
						{
							SCMSMainMenuID = mm.ID,
							SCMSMainMenuKey = mm.Key,
							SCMSMainMenuName = mm.Name,
							SCMSMainMenuRank = mm.NO,
							SCMSIsActivate = mm.IsActivate
						};
						OnCreatedSCMSMainMenu(sCMSMainMenu);
						scmsDbContext.SCMSMainMenu.Add(sCMSMainMenu);
					}
					scmsDbContext.SaveChanges();
				}
				if (ChildMenuDictionary != null)
				{
					foreach (KeyValuePair<Guid, ObservableCollection<ChildMenuDataItem>> item2 in ChildMenuDictionary)
					{
						Guid key = item2.Key;
						foreach (ChildMenuDataItem item in item2.Value)
						{
							SCMSChildMenu sCMSChildMenu = scmsDbContext.SCMSChildMenu.FirstOrDefault((SCMSChildMenu l) => l.SCMSChildMenuID == item.ID);
							if (sCMSChildMenu != null)
							{
								if (string.IsNullOrEmpty(item.Name))
								{
									SYCMessageBox.Show(string.Format("序号<{0}>项不能为空！", item.NO, MenuDescripts.ChildMenu));
									return;
								}
								if (sCMSChildMenu.SCMSMenuType == "view" && !item.IsActivate)
								{
									scmsDbContext.SCMSChildMenu.Remove(sCMSChildMenu);
								}
								else
								{
									sCMSChildMenu.SCMSChildMenuKey = item.Key;
									sCMSChildMenu.SCMSChildMenuName = item.Name;
									sCMSChildMenu.SCMSChildMenuRank = item.NO;
									sCMSChildMenu.SCMSIsActivate = item.IsActivate;
								}
							}
							else if (item.IsActivate)
							{
								if (string.IsNullOrEmpty(item.Name))
								{
									SYCMessageBox.Show(string.Format("序号<{0}>项不能为空！", item.NO, MenuDescripts.ChildMenu));
									return;
								}
								sCMSChildMenu = new SCMSChildMenu
								{
									SCMSMainMenuID = key,
									SCMSChildMenuID = item.ID,
									SCMSModelID = item.ModelID,
									SCMSChildMenuKey = item.Key,
									SCMSChildMenuName = item.Name,
									SCMSChildMenuRank = item.NO,
									SCMSIsActivate = item.IsActivate,
									SCMSMenuType = item.Type
								};
								OnCreatedSCMSChildMenu(sCMSChildMenu);
								scmsDbContext.SCMSChildMenu.Add(sCMSChildMenu);
							}
							if (!item.IsActivate)
							{
								continue;
							}
							SCMSRight sCMSRight = scmsDbContext.SCMSRight.FirstOrDefault((SCMSRight l) => l.SCMSModelRightID == item.ID && l.SCMSChildMenuID == item.ID);
							if (sCMSRight != null)
							{
								sCMSRight.SCMSModelRightName = item.Name;
								sCMSRight.SCMSModelRightDescribe = item.Name;
							}
							else
							{
								sCMSRight = new SCMSRight
								{
									SCMSRightID = Guid.NewGuid(),
									SCMSModelRightID = item.ID,
									SCMSChildMenuID = item.ID,
									SCMSModelRightName = item.Name,
									SCMSModelRightDescribe = item.Name
								};
								scmsDbContext.SCMSRight.Add(sCMSRight);
							}
							if (item.Type == "model")
							{
								List<KeyValuePair<RightInfoAttribute, Guid>> list = new List<KeyValuePair<RightInfoAttribute, Guid>>();
								if (LoadRightInfoAttributeList != null && LoadRightInfoAttributeList.Count > 0)
								{
									list = LoadRightInfoAttributeList.Where((KeyValuePair<RightInfoAttribute, Guid> l) => l.Value == item.ModelID).ToList();
								}
								foreach (KeyValuePair<RightInfoAttribute, Guid> ri in list)
								{
									SCMSRight sCMSRight2 = scmsDbContext.SCMSRight.FirstOrDefault((SCMSRight l) => l.SCMSModelRightID == ri.Key.ModelRightID && l.SCMSChildMenuID == item.ID);
									if (sCMSRight2 == null)
									{
										sCMSRight2 = new SCMSRight
										{
											SCMSRightID = Guid.NewGuid(),
											SCMSModelRightID = ri.Key.ModelRightID,
											SCMSChildMenuID = item.ID,
											SCMSModelRightNo = ri.Key.ModeRightlNo,
											SCMSModelRightName = ri.Key.ModelRightName,
											SCMSModelRightDescribe = ri.Key.ModelRightDescribe
										};
										scmsDbContext.SCMSRight.Add(sCMSRight2);
									}
									else
									{
										sCMSRight2.SCMSModelRightNo = ri.Key.ModeRightlNo;
										sCMSRight2.SCMSModelRightName = ri.Key.ModelRightName;
										sCMSRight2.SCMSModelRightDescribe = ri.Key.ModelRightDescribe;
									}
								}
								List<Guid> list2 = list.Select((KeyValuePair<RightInfoAttribute, Guid> l) => l.Key.ModelRightID).ToList();
								List<Guid> list3 = (from l in scmsDbContext.SCMSRight
									where l.SCMSChildMenuID == item.ID && l.SCMSModelRightID != item.ID
									select l.SCMSModelRightID).ToList();
								List<Guid> list4 = list3;
								if (list2 != null && list3 != null)
								{
									list4 = list3.Except(list2).ToList();
								}
								foreach (Guid r in list4)
								{
									SCMSRight sCMSRight3 = scmsDbContext.SCMSRight.FirstOrDefault((SCMSRight l) => l.SCMSModelRightID == r && l.SCMSChildMenuID == item.ID);
									if (sCMSRight3 != null)
									{
										scmsDbContext.SCMSRight.Remove(sCMSRight3);
									}
								}
							}
							if (!(item.Type == "view") || !AuthorityControlDic.ContainsKey(item.Key))
							{
								continue;
							}
							List<AuthorityControlClass> list5 = AuthorityControlDic[item.Key];
							foreach (AuthorityControlClass ri2 in list5)
							{
								SCMSRight sCMSRight4 = scmsDbContext.SCMSRight.FirstOrDefault((SCMSRight l) => l.SCMSModelRightID == ri2.AuthorityID && l.SCMSChildMenuID == item.ID);
								if (sCMSRight4 == null)
								{
									sCMSRight4 = new SCMSRight
									{
										SCMSRightID = Guid.NewGuid(),
										SCMSModelRightID = ri2.AuthorityID,
										SCMSChildMenuID = item.ID,
										SCMSModelRightName = ri2.ElementName,
										SCMSModelRightDescribe = ri2.ElementName
									};
									scmsDbContext.SCMSRight.Add(sCMSRight4);
								}
								else
								{
									sCMSRight4.SCMSModelRightName = ri2.ElementName;
									sCMSRight4.SCMSModelRightDescribe = ri2.ElementName;
								}
							}
							List<Guid> list6 = list5.Select((AuthorityControlClass l) => l.AuthorityID).ToList();
							List<Guid> list7 = (from l in scmsDbContext.SCMSRight
								where l.SCMSChildMenuID == item.ID && l.SCMSModelRightID != item.ID
								select l.SCMSModelRightID).ToList();
							List<Guid> list8 = list7;
							if (list6 != null && list7 != null)
							{
								list8 = list7.Except(list6).ToList();
							}
							foreach (Guid r2 in list8)
							{
								SCMSRight sCMSRight5 = scmsDbContext.SCMSRight.FirstOrDefault((SCMSRight l) => l.SCMSModelRightID == r2 && l.SCMSChildMenuID == item.ID);
								if (sCMSRight5 != null)
								{
									scmsDbContext.SCMSRight.Remove(sCMSRight5);
								}
							}
						}
						scmsDbContext.SaveChanges();
					}
				}
			}
			SYCMessageBox.Show("保存成功！");
		}
		catch (Exception ex)
		{
			SYCLog.Error("保存操作失败！" + ex.ToString());
			SYCMessageBox.Show("保存操作失败！");
		}
	}
}
