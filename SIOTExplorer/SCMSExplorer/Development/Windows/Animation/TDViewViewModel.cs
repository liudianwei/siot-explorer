using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using CefSharp;
using CefSharp.Wpf;
using Newtonsoft.Json;
using SCMSExplorerData;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class TDViewViewModel : AutoScreen, IHandle<UpdateTabPages>, IHandle
{
	public class TDTreeItem : INotifyPropertyChanged
	{
		private string name;

		private string bi = "/Image/TDToolMenu/groupitem.png";

		private bool itemExpand = true;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				if (!string.Equals(name, value, StringComparison.Ordinal))
				{
					name = value;
					OnPropertyChanged("Name");
				}
			}
		}

		public string ItemType
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("ItemType");
				}
			}
		}

		public string Path
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("Path");
				}
			}
		}

		public string BI
		{
			get
			{
				return bi;
			}
			set
			{
				if (!string.Equals(bi, value, StringComparison.Ordinal))
				{
					bi = value;
					OnPropertyChanged("BI");
				}
			}
		}

		public bool ItemExpand
		{
			get
			{
				return itemExpand;
			}
			set
			{
				if (itemExpand != value)
				{
					itemExpand = value;
					OnPropertyChanged("ItemExpand");
				}
			}
		}

		public ObservableCollection<TDTreeItem> Childern
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("Childern");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged(string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public class ModelTreeItem : INotifyPropertyChanged
	{
		private string bi;

		private string name;

		private TypeAndNo itemType;

		private string signtype = "";

		private ModelTreeItem parent;

		private string remarks;

		private string bgcolor;

		private bool itemExpand = true;

		private bool itemSelected;

		private bool m_isAdd;

		private bool m_isAddin;

		public Guid Id
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!(field == value))
				{
					field = value;
					OnPropertyChanged("Id");
				}
			}
		}

		public string TDID
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("TDID");
				}
			}
		}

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

		public string BI
		{
			get
			{
				return bi;
			}
			set
			{
				if (!string.Equals(bi, value, StringComparison.Ordinal))
				{
					bi = value;
					OnPropertyChanged("BI");
				}
			}
		}

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				if (!string.Equals(name, value, StringComparison.Ordinal))
				{
					name = value;
					OnPropertyChanged("Name");
				}
			}
		}

		public TypeAndNo ItemType
		{
			get
			{
				return itemType;
			}
			set
			{
				if (!object.Equals(itemType, value))
				{
					itemType = value;
					OnPropertyChanged("ItemType");
				}
			}
		}

		public string SignType
		{
			get
			{
				return signtype;
			}
			set
			{
				if (!string.Equals(signtype, value, StringComparison.Ordinal))
				{
					signtype = value;
					OnPropertyChanged("SignType");
				}
			}
		}

		public ModelTreeItem Parent
		{
			get
			{
				return parent;
			}
			set
			{
				if (!object.Equals(parent, value))
				{
					parent = value;
					OnPropertyChanged("Parent");
				}
			}
		}

		public ObservableCollection<ModelTreeItem> Childern
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("Childern");
				}
			}
		}

		public string Remarks
		{
			get
			{
				return remarks;
			}
			set
			{
				if (!string.Equals(remarks, value, StringComparison.Ordinal))
				{
					remarks = value;
					OnPropertyChanged("Remarks");
				}
			}
		}

		public string BGColor
		{
			get
			{
				return bgcolor;
			}
			set
			{
				if (!string.Equals(bgcolor, value, StringComparison.Ordinal))
				{
					bgcolor = value;
					OnPropertyChanged("BGColor");
				}
			}
		}

		public bool ItemExpand
		{
			get
			{
				return itemExpand;
			}
			set
			{
				if (itemExpand != value)
				{
					itemExpand = value;
					OnPropertyChanged("ItemExpand");
				}
			}
		}

		public bool ItemSelected
		{
			get
			{
				return itemSelected;
			}
			set
			{
				if (itemSelected != value)
				{
					itemSelected = value;
					OnPropertyChanged("ItemSelected");
				}
			}
		}

		public bool IsAdd
		{
			get
			{
				return m_isAdd;
			}
			set
			{
				if (m_isAdd != value)
				{
					m_isAdd = value;
					OnPropertyChanged("IsAdd");
					if (m_isAdd)
					{
						IsAddIn = false;
					}
					if (PropertyChanged != null)
					{
						PropertyChanged(this, new PropertyChangedEventArgs("IsAdd"));
					}
					Console.WriteLine("111");
				}
			}
		}

		public bool IsAddIn
		{
			get
			{
				return m_isAddin;
			}
			set
			{
				if (m_isAddin != value)
				{
					m_isAddin = value;
					OnPropertyChanged("IsAddIn");
					if (m_isAddin)
					{
						m_isAdd = false;
					}
					if (PropertyChanged != null)
					{
						PropertyChanged(this, new PropertyChangedEventArgs("IsAddIn"));
					}
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged(string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public class CallbackObjectForJs
	{
		public Action<string> action;

		public Action action1;

		public Action<string> action2;

		public Action<string> action3;

		public Action<string> action4;

		public Action<string, string> action5;

		public Action<string> action6;

		public Action<string> action7;

		public Action<string> action8;

		public Action<string> action9;

		public CallbackObjectForJs(Action<string> argAction, Action argAction1, Action<string> argAction2, Action<string> argAction3, Action<string> argAction4, Action<string, string> argAction5, Action<string> argAction6, Action<string> argAction7, Action<string> argAction8, Action<string> argaction9)
		{
			action = argAction;
			action1 = argAction1;
			action2 = argAction2;
			action3 = argAction3;
			action4 = argAction4;
			action5 = argAction5;
			action6 = argAction6;
			action7 = argAction7;
			action8 = argAction8;
			action9 = argaction9;
		}

		public void choseVariables(string aa)
		{
			if (action != null)
			{
				action(aa);
			}
		}

		public void getInitVariablesInfo()
		{
			if (action1 != null)
			{
				action1();
			}
		}

		public void showMessageBox(string aa)
		{
			if (action2 != null)
			{
				action2(aa);
			}
		}

		public void setIdToBack(string aa)
		{
			if (action3 != null)
			{
				action3(aa);
			}
		}

		public void setObjIdToBack(string aa)
		{
			if (action4 != null)
			{
				action4(aa);
			}
		}

		public void setGroupIdToBack(string aa, string bb)
		{
			if (action5 != null)
			{
				action5(aa, bb);
			}
		}

		public void setPanelIdToBack(string aa)
		{
			if (action6 != null)
			{
				action6(aa);
			}
		}

		public void setFlagIdToBack(string aa)
		{
			if (action7 != null)
			{
				action7(aa);
			}
		}

		public void setLoadIdToBack(string aa)
		{
			if (action8 != null)
			{
				action8(aa);
			}
		}

		public void setTextIdToBack(string aa)
		{
			if (action9 != null)
			{
				action9(aa);
			}
		}
	}

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private Border border;

	private ChromiumWebBrowser ChromBrowser;

	private Grid AnimationGrid;

	public Storyboard storyBoard;

	private RadioButton ObserverRadioButton;

	private List<string> bb = new List<string>();

	private List<List<string>> cc = new List<List<string>>();

	public string wwidth;

	public string hheight;

	private string ScenePath;

	private readonly Style ContextMenuStyle = (Style)Application.Current.Resources["BlackContextMenuStyle"];

	private readonly Style ContextMenuItemStyle = (Style)Application.Current.Resources["BlackContextMenuItemStyle"];

	private List<object> DataPannelFlagList;

	private int InTreeFlag;

	private int InClickFlag;

	private int IsSaveFlag;

	private int IsEditFlag;

	private ScrollViewer ModelScrollViewer;

	private TreeView ModelTreeView;

	private bool IsDrop;

	private Point _lastMouseDown;

	private ModelTreeItem moveTreeItem;

	private readonly Guid RootId;

	private readonly string TDServerTemporaryDirectory;

	private readonly string RelativelyTDServerTemporaryDirectory;

	private readonly string ModelTree_FileBI;

	private readonly string ModelTree_GroupBI;

	private readonly string ModelTree_ItemBI;

	private const string ModelTree_FileType = "Folder";

	private const string ModelTree_GroupType = "Group";

	private const string ModelTree_ItemType = "Item";

	private const string ModelTree_TextItemType = "TextItem";

	private const string ModelTree_InputItemType = "InputItem";

	private const string SignType_StatusLight = "StatusLight";

	private const string SignType_TextGroup = "TextGroup";

	private const string SignType_DataPanel = "DataPanel";

	private const string SignType_TextLabel = "TextLabel";

	private const string SignType_ImportedObj = "ImportedObj";

	private const string SignType_ProjectObj = "ProjectObj";

	private List<object> InputFlagList;

	private ModelTreeItem RecursivelyGetTreeNodesItem;

	private ModelTreeItem RecursivelyGetTreeNodesItemFromRemark;

	private int keyDownFlag;

	private readonly string DefaultColor;

	private readonly string SelectedColor;

	private ListBox ComponentTreeView;

	private readonly string ComponentLamp;

	private readonly string ComponentDataPanel;

	private readonly string ComponentLabel;

	private bool ComponentMoveFlag;

	private int ComponentFirstSelectItemIndexFlag;

	private int ComponentFirstChangeFlag;

	private TDTreeItem SystemResource;

	private TDTreeItem ProjectResource;

	private const string ResourceSystemType = "systemresource";

	private const string ResourceSystemItemType = "systemitem";

	private const string ResourceProjectType = "projectresource";

	private const string ResourceProjectItemType = "projectitem";

	private readonly string TDServerMaterialDirectory;

	private readonly string RelativelyTDServerMaterialDirectory;

	private bool ResourceMoveFlag;

	private int IsFatherFlag;

	private ScrollViewer resourceScrollViewer;

	private TreeView resourceTreeView;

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

	public string CurrentViewName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentViewName");
			}
		}
	}

	public Visibility AnimationVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AnimationVisibility");
			}
		}
	}

	public string AnimationTips
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("AnimationTips");
			}
		}
	}

	public List<TDLight> StatusLightList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("StatusLightList");
			}
		}
	}

	public List<DataPanelItem> DataPanelList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataPanelList");
			}
		}
	}

	public bool SaveSceneIsEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("SaveSceneIsEnabled");
			}
		}
	}

	public bool ComposeIsEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ComposeIsEnabled");
			}
		}
	}

	public bool SplitIsEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("SplitIsEnabled");
			}
		}
	}

	public ObservableCollection<ModelTreeItem> ModelTreeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ModelTreeList");
			}
		}
	}

	public ModelTreeItem CurrentModelTreeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentModelTreeItem");
			}
		}
	}

	private ObservableCollection<ModelTreeItem> AllModelTreeItemList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AllModelTreeItemList");
			}
		}
	}

	private string CurrentOpenPath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentOpenPath");
			}
		}
	}

	public ModelTreeItem PreviousModelItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PreviousModelItem");
			}
		}
	}

	public ObservableCollection<ModelTreeItem> MulSelectedList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("MulSelectedList");
			}
		}
	}

	public List<ToolItem> ComponentList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ComponentList");
			}
		}
	}

	public ToolItem ComponentListItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ComponentListItem");
			}
		}
	}

	public ObservableCollection<TDTreeItem> ResourceTreeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ResourceTreeList");
			}
		}
	}

	public TDTreeItem CurrentResourceTreeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentResourceTreeItem");
			}
		}
	}

	public TDViewViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string ViewName, string argElementName, double ww, double hh)
	{
		AnimationVisibility = Visibility.Collapsed;
		AnimationTips = "加载中";
		StatusLightList = new List<TDLight>();
		DataPanelList = new List<DataPanelItem>();
		DataPannelFlagList = new List<object> { 0 };
		RootId = new Guid("11111111-1111-1111-1111-111111111111");
		TDServerTemporaryDirectory = AppDomain.CurrentDomain.BaseDirectory + ".\\..\\nginx-1.17.3\\html\\assets\\obj\\Temporary\\";
		RelativelyTDServerTemporaryDirectory = "obj/Temporary/";
		ModelTree_FileBI = "/Image/TDToolMenu/file.png";
		ModelTree_GroupBI = "/Image/TDToolMenu/group.png";
		ModelTree_ItemBI = "/Image/TDToolMenu/groupitem.png";
		ModelTreeList = new ObservableCollection<ModelTreeItem>();
		AllModelTreeItemList = new ObservableCollection<ModelTreeItem>();
		InputFlagList = new List<object> { 0 };
		MulSelectedList = new ObservableCollection<ModelTreeItem>();
		DefaultColor = "#545454";
		SelectedColor = "#484848";
		ComponentList = new List<ToolItem>();
		ComponentLamp = "lamp";
		ComponentDataPanel = "datapanel";
		ComponentLabel = "label";
		ComponentFirstSelectItemIndexFlag = -1;
		ComponentFirstChangeFlag = 1;
		ResourceTreeList = new ObservableCollection<TDTreeItem>();
		TDServerMaterialDirectory = AppDomain.CurrentDomain.BaseDirectory + ".\\..\\nginx-1.17.3\\html\\assets\\obj\\ProjectMaterial\\";
		RelativelyTDServerMaterialDirectory = "obj/ProjectMaterial/";
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		argEventAggregator.Subscribe(this);
		CurrentElementName = argElementName;
		CurrentViewName = ViewName;
		wwidth = ww.ToString();
		hheight = hh.ToString();
		InitElementToolBoxElementList();
		RefreshResourceTreeList();
		InitTree();
	}

	~TDViewViewModel()
	{
	}

	public void Handle(UpdateTabPages argMessage)
	{
	}

	public void AnimationGrid_Loaded(object sender, RoutedEventArgs e)
	{
		AnimationGrid = sender as Grid;
		storyBoard = AnimationGrid.Resources["Storyboard_Loaded"] as Storyboard;
	}

	public void Confirm()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		string text = null;
		List<xModelTreeItem> list = new List<xModelTreeItem>();
		Task<JavascriptResponse> task = ChromBrowser.GetBrowser().MainFrame.EvaluateScriptAsync("saveSceneElement()", "about:blank", 1, (TimeSpan?)null);
		task.Wait();
		if (task.Result.Result != null)
		{
			text = task.Result.Result.ToString();
			xModelTreeItem xModelTreeItem2 = new xModelTreeItem
			{
				Id = RootId,
				TDID = RootId.ToString(),
				No = 0,
				BI = ModelTree_FileBI,
				Name = "Root",
				ItemType = new TypeAndNo
				{
					No = 0,
					Type = "Folder"
				},
				Parent = new xModelTreeItem
				{
					Id = Guid.Empty,
					TDID = RootId.ToString(),
					No = 0,
					ItemType = new TypeAndNo
					{
						No = 0,
						Type = "Folder"
					}
				},
				Childern = new List<xModelTreeItem>()
			};
			TreeListToSerializableList(ModelTreeList[0], xModelTreeItem2);
			list.Add(xModelTreeItem2);
			TDDesignerItem tDDesignerItem = currentDesignerViewModel.TDDesignerItemList.SingleOrDefault((TDDesignerItem l) => l.ElementName == CurrentElementName);
			if (tDDesignerItem == null)
			{
				TDDesignerItem item = new TDDesignerItem
				{
					TDDesignerID = Guid.NewGuid().ToString(),
					ElementName = CurrentElementName,
					xStatusLightList = StatusLightList,
					xDataPanelList = DataPanelList,
					xModelTreeList = list,
					xTDTreeJson = text
				};
				currentDesignerViewModel.TDDesignerItemList.Add(item);
			}
			else
			{
				tDDesignerItem.xStatusLightList = StatusLightList;
				tDDesignerItem.xDataPanelList = DataPanelList;
				tDDesignerItem.xModelTreeList = list;
				tDDesignerItem.xTDTreeJson = text;
			}
			SYCMessageBox.Show("保存成功！");
			IsSaveFlag = 2;
		}
		else
		{
			SYCLog.Error("Confirm()保存方法中调用3D界面saveSceneElement()方法出现异常");
			SYCMessageBox.Show("保存失败,3D界面出现异常，请重新尝试！");
		}
	}

	public void Observer_Loaded(object sender, RoutedEventArgs e)
	{
		ObserverRadioButton = sender as RadioButton;
	}

	public void OpenScene()
	{
		try
		{
			string text = FileHelper.OpenFileDialog("*.sce|*.sce");
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			SetIsSaveFlag();
			Path.GetFileNameWithoutExtension(text);
			Path.GetFileName(text);
			if (!(Path.GetExtension(text) == ".sce"))
			{
				return;
			}
			CurrentOpenPath = text;
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "clearScene()");
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "redrawNewScene()");
			string text2 = null;
			ZipHelper zipHelper = new ZipHelper();
			zipHelper.Load(text);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (Stream stream = zipHelper.GetData("SerializeModelTreeList"))
			{
				if (stream != null)
				{
					ObservableCollection<xModelTreeItem> observableCollection = (ObservableCollection<xModelTreeItem>)binaryFormatter.Deserialize(stream);
					ModelTreeItem modelTreeItem = new ModelTreeItem
					{
						Id = RootId,
						TDID = RootId.ToString(),
						No = 0,
						BI = ModelTree_FileBI,
						Name = "Root",
						ItemType = new TypeAndNo
						{
							No = 0,
							Type = "Folder"
						},
						Parent = new ModelTreeItem
						{
							Id = Guid.Empty,
							No = 0,
							ItemType = new TypeAndNo
							{
								No = 0,
								Type = "Folder"
							}
						},
						Childern = new ObservableCollection<ModelTreeItem>()
					};
					SerializableListToTreeList(observableCollection[0], modelTreeItem);
					ModelTreeList.Clear();
					ModelTreeList.Add(modelTreeItem);
					ModelTreeView.Items.Refresh();
				}
			}
			using (Stream stream2 = zipHelper.GetData("TDResult"))
			{
				if (stream2 != null)
				{
					text2 = (string)binaryFormatter.Deserialize(stream2);
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "loadSceneElement1", new object[1] { text2 });
				SaveSceneIsEnabled = true;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("OpenScene()打开场景出现异常", exception);
		}
	}

	public void SaveScene()
	{
		if (!string.IsNullOrEmpty(CurrentOpenPath) && SYCMessageBox.Show("是否保存对当前打开场景的修改？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			if (SaveSceneFun(CurrentOpenPath))
			{
				SYCMessageBox.Show(CurrentOpenPath + "保存成功！");
			}
			else
			{
				SYCMessageBox.Show(CurrentOpenPath + "保存失败！");
			}
		}
	}

	public void SaveAsScene()
	{
		try
		{
			string text = FileHelper.SaveFileDialog("sce|*.sce");
			if (!string.IsNullOrEmpty(text))
			{
				Path.GetFileNameWithoutExtension(text);
				Path.GetFileName(text);
				Path.GetExtension(text);
				if (SaveSceneFun(text))
				{
					SYCMessageBox.Show(text + "保存成功！");
				}
				else
				{
					SYCMessageBox.Show(text + "保存失败！");
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("SaveAsScene()另存场景出现异常", exception);
		}
	}

	public void Observer()
	{
		IsEditFlag = 0;
		if (CurrentModelTreeItem != null)
		{
			if (CurrentModelTreeItem.ItemType.Type == "TextItem" || CurrentModelTreeItem.ItemType.Type == "Group")
			{
				MenuPassMethod("decombineedito");
			}
			else
			{
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "viewModel()");
			}
		}
	}

	public void GetPosition()
	{
		IsEditFlag = 1;
		SetIsSaveFlag();
		MenuPassMethod("translateTool");
	}

	public void GetSize()
	{
		IsEditFlag = 1;
		SetIsSaveFlag();
		if (CurrentModelTreeItem != null)
		{
			if (CurrentModelTreeItem.ItemType.Type == "TextItem" || CurrentModelTreeItem.ItemType.Type == "Group")
			{
				MenuPassMethod("combineedito");
				MenuPassMethod("scaleTool");
			}
			else
			{
				MenuPassMethod("scaleTool");
			}
		}
	}

	public void Rotate()
	{
		IsEditFlag = 1;
		SetIsSaveFlag();
		MenuPassMethod("rotateTool");
	}

	public void Compose()
	{
		try
		{
			SetIsSaveFlag();
			if (MulSelectedList.Count() <= 1)
			{
				return;
			}
			StartStoryboard();
			ModelTreeItem parent = MulSelectedList[0].Parent;
			int num = 0;
			foreach (ModelTreeItem mulSelected in MulSelectedList)
			{
				if (mulSelected.Parent != parent)
				{
					SYCMessageBox.Show("只能组合同一父节点下的素材，请重新选择！");
					return;
				}
				if (mulSelected.ItemType.Type != "Item" && mulSelected.ItemType.Type != "TextItem")
				{
					SYCMessageBox.Show("不是元件不可组合，请重新选择！");
					return;
				}
				if (mulSelected.Parent.ItemType.Type != "Folder")
				{
					SYCMessageBox.Show("父节点不是文件夹，请重新选择！");
					return;
				}
			}
			if (num != 0)
			{
				return;
			}
			string text = "";
			foreach (ModelTreeItem mulSelected2 in MulSelectedList)
			{
				text = text + mulSelected2.TDID + ",";
			}
			text = text.Substring(0, text.Length - 1);
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "combine", new object[1] { text });
		}
		catch (Exception exception)
		{
			StopStoryboard();
			SYCMessageBox.Show("组合失败！");
			SYCLog.Error("Compose()组合出现未知错误", exception);
		}
	}

	public void Split()
	{
		try
		{
			if (CurrentModelTreeItem == null)
			{
				return;
			}
			if (CurrentModelTreeItem.ItemType.Type != "Group")
			{
				SYCMessageBox.Show("请选择组对象！");
				return;
			}
			SetIsSaveFlag();
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "decombine", new object[2] { CurrentModelTreeItem.TDID, CurrentModelTreeItem.Remarks });
			foreach (ModelTreeItem item in CurrentModelTreeItem.Childern)
			{
				item.Parent = CurrentModelTreeItem.Parent;
				CurrentModelTreeItem.Parent.Childern.Add(item);
			}
			Guid id = CurrentModelTreeItem.Parent.Id;
			CurrentModelTreeItem.Parent.Childern.Remove(CurrentModelTreeItem);
			ReflashModelTreeNO(id);
		}
		catch (Exception)
		{
			SYCLog.Error("Split()拆分出现异常");
		}
	}

	public void ScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		ModelScrollViewer = sender as ScrollViewer;
	}

	public void ModelTreeView_Loaded(object sender, RoutedEventArgs e)
	{
		ModelTreeView = sender as TreeView;
	}

	public void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
		e2.RoutedEvent = UIElement.MouseWheelEvent;
		e2.Source = sender;
		ModelScrollViewer.RaiseEvent(e2);
	}

	public void ModelTreeViewItem_Selected(object sender, RoutedEventArgs e)
	{
		if (!(e.OriginalSource is FrameworkElement frameworkElement))
		{
			return;
		}
		CurrentModelTreeItem = frameworkElement.DataContext as ModelTreeItem;
		if (CurrentModelTreeItem == null)
		{
			SYCLog.Info("ModelTreeViewItem_Selected(" + sender?.ToString() + "," + e?.ToString() + ")切换选中节点时事件当前选中项为空");
			return;
		}
		AllModelTreeItemList.Clear();
		TraversingTreeName(ModelTreeList);
		if (keyDownFlag == 0)
		{
			if (InClickFlag == 0)
			{
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "chosebyid", new object[1] { CurrentModelTreeItem.TDID });
				InTreeFlag = 1;
			}
			InClickFlag = 0;
			PreviousModelItem = CurrentModelTreeItem;
			ModelTreeItem modelTreeItem = AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.Id == PreviousModelItem.Id);
			if (modelTreeItem != null)
			{
				modelTreeItem.BGColor = SelectedColor;
			}
			RecursivelySetColor(ModelTreeList, PreviousModelItem.Id);
			MulSelectedList.Clear();
			MulSelectedList.Add(CurrentModelTreeItem);
		}
		else if (keyDownFlag == 1)
		{
			if (PreviousModelItem.Id == CurrentModelTreeItem.Id)
			{
				RecursivelySetColor(ModelTreeList, CurrentModelTreeItem.Id);
				return;
			}
			if (PreviousModelItem.Parent.Id == CurrentModelTreeItem.Parent.Id)
			{
				MulSelectedList.Clear();
				RecursivelyClearColor(ModelTreeList);
				Guid id = PreviousModelItem.Id;
				Guid id2 = CurrentModelTreeItem.Id;
				if (PreviousModelItem.No > CurrentModelTreeItem.No)
				{
					id = CurrentModelTreeItem.Id;
					id2 = PreviousModelItem.Id;
				}
				int num = 0;
				foreach (ModelTreeItem item in CurrentModelTreeItem.Parent.Childern)
				{
					if (item.Id == id)
					{
						num = 1;
					}
					else if (item.Id == id2)
					{
						ModelTreeItem modelTreeItem2 = AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.Id == item.Id);
						if (modelTreeItem2 != null)
						{
							modelTreeItem2.BGColor = SelectedColor;
							MulSelectedList.Add(item);
						}
						num = 0;
					}
					if (num == 1)
					{
						ModelTreeItem modelTreeItem3 = AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.Id == item.Id);
						if (modelTreeItem3 != null)
						{
							modelTreeItem3.BGColor = SelectedColor;
							MulSelectedList.Add(item);
						}
					}
				}
			}
		}
		else if (keyDownFlag == 2 && PreviousModelItem.Parent.Id == CurrentModelTreeItem.Parent.Id)
		{
			ModelTreeItem modelTreeItem4 = AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.Id == CurrentModelTreeItem.Id);
			if (modelTreeItem4 != null)
			{
				modelTreeItem4.BGColor = SelectedColor;
				MulSelectedList.Add(CurrentModelTreeItem);
			}
		}
		JudgeCanCombination(CurrentModelTreeItem.ItemType.Type);
	}

	public void ModelTree_Input()
	{
		try
		{
			string text = FileHelper.OpenFileDialog("obj|*.obj");
			if (!string.IsNullOrEmpty(text))
			{
				SetIsSaveFlag();
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				string extension = Path.GetExtension(text);
				StartStoryboard();
				if (!Directory.Exists(TDServerTemporaryDirectory))
				{
					Directory.CreateDirectory(TDServerTemporaryDirectory);
					SYCLog.Info("未找到文件夹" + TDServerTemporaryDirectory + ",已重新创建");
				}
				fileNameWithoutExtension = GetItemName(fileNameWithoutExtension);
				string text2 = GetItemName(fileNameWithoutExtension) + extension;
				string destFileName = TDServerTemporaryDirectory + text2;
				File.Copy(text, destFileName, overwrite: true);
				InputFlagList.Clear();
				InputFlagList.Add(1);
				InputFlagList.Add(fileNameWithoutExtension);
				string text3 = RelativelyTDServerTemporaryDirectory + text2;
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addObj", new object[1] { text3 });
			}
		}
		catch (Exception exception)
		{
			ClearInputFlagList();
			StopStoryboard();
			SYCMessageBox.Show("导入失败！");
			SYCLog.Error("ModelTree_Input()导入素材出现异常", exception);
		}
	}

	public void ModelTree_Delete()
	{
		try
		{
			if (CurrentModelTreeItem == null || CurrentModelTreeItem.Id == RootId)
			{
				return;
			}
			if (CurrentModelTreeItem.Parent.ItemType.Type == "Group")
			{
				SYCMessageBox.Show("删除失败，请先解组！");
				return;
			}
			SetIsSaveFlag();
			if (IsEditFlag != 0)
			{
				Observer();
				ObserverRadioButton.IsChecked = true;
			}
			if (CurrentModelTreeItem.ItemType.Type == "Item" || CurrentModelTreeItem.ItemType.Type == "TextItem" || CurrentModelTreeItem.ItemType.Type == "InputItem")
			{
				if (SYCMessageBox.Show("是否删除当前选中项？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
				{
					return;
				}
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "deltemodel", new object[1] { CurrentModelTreeItem.TDID });
				CurrentModelTreeItem.Parent.Childern.Remove(CurrentModelTreeItem);
			}
			else
			{
				if (SYCMessageBox.Show("删除文件夹或组会删除其所有子节点，是否确定删除？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
				{
					return;
				}
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "deltemodel", new object[1] { CurrentModelTreeItem.TDID });
				CurrentModelTreeItem.Parent.Childern.Remove(CurrentModelTreeItem);
			}
			TDLight tDLight = StatusLightList.SingleOrDefault((TDLight l) => l.ID == CurrentModelTreeItem.TDID);
			if (tDLight != null)
			{
				StatusLightList.Remove(tDLight);
				return;
			}
			DataPanelItem dataPanelItem = DataPanelList.SingleOrDefault((DataPanelItem l) => l.ID == CurrentModelTreeItem.TDID);
			if (dataPanelItem != null)
			{
				DataPanelList.Remove(dataPanelItem);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("SaveAsScene()删除节点出现异常", exception);
		}
	}

	public void ModelTreeView_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		try
		{
			SetIsSaveFlag();
			if (CurrentModelTreeItem == null)
			{
				ModelTreeView.ContextMenu = GetModelTreeMenu("在根节点下添加一个文件夹");
				return;
			}
			if (CurrentModelTreeItem.Id == RootId)
			{
				ModelTreeView.ContextMenu = GetModelTreeMenu("在根节点下添加一个文件夹");
				return;
			}
			ModelTreeView.ContextMenu = GetModelTreeMenu(CurrentModelTreeItem.ItemType.Type);
			if (ModelTreeView.ContextMenu.Items.Count > 0)
			{
				ModelTreeView.ContextMenu.Visibility = Visibility.Visible;
			}
			else
			{
				ModelTreeView.ContextMenu.Visibility = Visibility.Collapsed;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeView_PreviewMouseRightButtonDown(" + sender?.ToString() + "," + e?.ToString() + ")模型树右击菜单出现异常", exception);
		}
	}

	private ContextMenu GetModelTreeMenu(string itemType)
	{
		ContextMenu contextMenu = new ContextMenu();
		contextMenu.Style = ContextMenuStyle;
		switch (itemType)
		{
		case "Folder":
		case "Group":
		case "Item":
		case "TextItem":
		case "InputItem":
			contextMenu.Items.Add(ModelTreeMenuItemAdd("添加文件夹"));
			contextMenu.Items.Add(ModelTreeMenuItemMove("移动"));
			contextMenu.Items.Add(ModelTreeMenuItemReName("重命名"));
			contextMenu.Items.Add(ModelTreeMenuItemDelete("删除"));
			break;
		default:
			contextMenu.Items.Add(ModelTreeMenuItemAdd("添加文件夹"));
			break;
		}
		return contextMenu;
	}

	private MenuItem ModelTreeMenuItemAdd(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		if (CurrentModelTreeItem != null && CurrentModelTreeItem.Parent.ItemType.Type == "Group")
		{
			menuItem.IsEnabled = false;
		}
		menuItem.Click += ModelTreeMenuItemAddFun;
		return menuItem;
	}

	private MenuItem ModelTreeMenuItemMove(string argName)
	{
		return new MenuItem
		{
			Style = ContextMenuItemStyle,
			Header = argName,
			Items = 
			{
				(object)ModelTreeMenuItem_MoveUp("上移"),
				(object)ModelTreeMenuItem_MoveDown("下移"),
				(object)ModelTreeMenuItem_MoveTop("升级"),
				(object)ModelTreeMenuItem_MoveLow("降级")
			}
		};
	}

	private MenuItem ModelTreeMenuItem_MoveUp(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		if (CurrentModelTreeItem != null && CurrentModelTreeItem.No == 1)
		{
			menuItem.IsEnabled = false;
		}
		menuItem.Click += ModelTreeMenuItem_MoveUpFun;
		return menuItem;
	}

	private MenuItem ModelTreeMenuItem_MoveDown(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		if (CurrentModelTreeItem != null)
		{
			int num = CurrentModelTreeItem.Parent.Childern.Max((ModelTreeItem l) => l.No);
			if (CurrentModelTreeItem.No == num)
			{
				menuItem.IsEnabled = false;
			}
		}
		menuItem.Click += ModelTreeMenuItem_MoveDownFun;
		return menuItem;
	}

	private MenuItem ModelTreeMenuItem_MoveTop(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		if (CurrentModelTreeItem != null && CurrentModelTreeItem.Parent.Id == RootId)
		{
			menuItem.IsEnabled = false;
		}
		menuItem.Click += ModelTreeMenuItem_MoveTopFun;
		return menuItem;
	}

	private MenuItem ModelTreeMenuItem_MoveLow(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ModelTreeMenuItem_MoveLowFun;
		if (CurrentModelTreeItem != null)
		{
			ModelTreeItem modelTreeItem = CurrentModelTreeItem.Parent.Childern.SingleOrDefault((ModelTreeItem l) => l.No == CurrentModelTreeItem.No - 1);
			if (CurrentModelTreeItem.No == 1)
			{
				menuItem.IsEnabled = false;
			}
			else if (modelTreeItem.ItemType.Type == "Item" || modelTreeItem.ItemType.Type == "TextItem" || modelTreeItem.ItemType.Type == "InputItem")
			{
				menuItem.IsEnabled = false;
			}
			else if ((modelTreeItem.ItemType.Type == "Item" || modelTreeItem.ItemType.Type == "Group" || modelTreeItem.ItemType.Type == "TextItem" || modelTreeItem.ItemType.Type == "InputItem") && CurrentModelTreeItem.ItemType.Type == "Folder")
			{
				menuItem.IsEnabled = false;
			}
		}
		return menuItem;
	}

	private MenuItem ModelTreeMenuItemDelete(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ModelTreeMenuItemDeleteFun;
		return menuItem;
	}

	private MenuItem ModelTreeMenuItemReName(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ModelTreeMenuItemReNameFun;
		return menuItem;
	}

	public void ModelTreeMenuItemAddFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ModelTreeView == null)
			{
				return;
			}
			if (ModelTreeView.SelectedItem != null)
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)ModelTreeView.SelectedItem;
				if (modelTreeItem.Id == RootId)
				{
					ModelTreeList[0].Childern.Add(NewModelTreeItem(RootId, "Folder", "", ""));
				}
				else
				{
					modelTreeItem.Parent.Childern.Add(NewModelTreeItem(modelTreeItem.Parent.Id, "Folder", "", ""));
				}
			}
			else
			{
				ModelTreeList[0].Childern.Add(NewModelTreeItem(RootId, "Folder", "", ""));
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeView_PreviewMouseRightButtonDown(" + sender?.ToString() + "," + e?.ToString() + ")模型树右击菜单出现异常", exception);
		}
	}

	public void ModelTreeMenuItem_MoveUpFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ModelTreeView != null && ModelTreeView.SelectedItem != null)
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)ModelTreeView.SelectedItem;
				if (!(modelTreeItem.Id == RootId) && !(modelTreeItem.Parent.Childern.FirstOrDefault().Id == modelTreeItem.Id) && modelTreeItem.No != 1)
				{
					SelectedItemMoveUp(modelTreeItem.Parent, modelTreeItem);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeMenuItem_MoveUpFun(" + sender?.ToString() + "," + e?.ToString() + ") 模型树移动方法:上移出现异常", exception);
		}
	}

	public void ModelTreeMenuItem_MoveDownFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ModelTreeView != null && ModelTreeView.SelectedItem != null)
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)ModelTreeView.SelectedItem;
				if (!(modelTreeItem.Id == RootId) && !(modelTreeItem.Parent.Childern.LastOrDefault().Id == modelTreeItem.Id) && modelTreeItem.No != modelTreeItem.Parent.Childern.Max((ModelTreeItem l) => l.No))
				{
					SelectedItemMoveDown(modelTreeItem.Parent, modelTreeItem);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeMenuItem_MoveDownFun(" + sender?.ToString() + "," + e?.ToString() + ") 模型树移动方法:下移出现异常", exception);
		}
	}

	public void ModelTreeMenuItem_MoveTopFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ModelTreeView != null && ModelTreeView.SelectedItem != null)
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)ModelTreeView.SelectedItem;
				if (!(modelTreeItem.Id == RootId) && !(modelTreeItem.Parent.Id == RootId))
				{
					SelectedItemMoveTop(modelTreeItem.Parent, modelTreeItem);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeMenuItem_MoveTopFun(" + sender?.ToString() + "," + e?.ToString() + ") 模型树移动方法:升级出现异常", exception);
		}
	}

	public void ModelTreeMenuItem_MoveLowFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ModelTreeView != null && ModelTreeView.SelectedItem != null)
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)ModelTreeView.SelectedItem;
				if (!(modelTreeItem.Id == RootId) && modelTreeItem.No != 1)
				{
					SelectedItemMoveLow(modelTreeItem.Parent, modelTreeItem);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeMenuItem_MoveLowFun(" + sender?.ToString() + "," + e?.ToString() + ") 模型树移动方法:降级出现异常", exception);
		}
	}

	public void ModelTreeMenuItemDeleteFun(object sender, RoutedEventArgs e)
	{
		ModelTree_Delete();
	}

	public void ModelTreeMenuItemReNameFun(object sender, RoutedEventArgs e)
	{
	}

	public int GetMaxTypeNo(string string_type, string string_name)
	{
		try
		{
			AllModelTreeItemList.Clear();
			TraversingTreeName(ModelTreeList);
			int maxNo = 1;
			IEnumerable<ModelTreeItem> source = AllModelTreeItemList.Where((ModelTreeItem l) => l.ItemType.Type == string_type);
			if (source.Count() > 0)
			{
				maxNo = source.Max((ModelTreeItem l) => l.ItemType.No) + 1;
			}
			while (AllModelTreeItemList.FirstOrDefault((ModelTreeItem l) => l.Name == string_name + maxNo) != null)
			{
				maxNo++;
			}
			return maxNo;
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public ModelTreeItem NewModelTreeItem(Guid Guid_ParentId, string string_type, string string_TDID, string string_Remarks)
	{
		string text = null;
		string bI = null;
		if (string_type == "Folder")
		{
			text = "文件夹";
			bI = ModelTree_FileBI;
		}
		else if (string_type == "Group")
		{
			text = "组";
			bI = ModelTree_GroupBI;
		}
		int maxNo = GetMaxNo(Guid_ParentId);
		int maxTypeNo = GetMaxTypeNo(string_type, text);
		ModelTreeItem parent = AllModelTreeItemList.FirstOrDefault((ModelTreeItem l) => l.Id == Guid_ParentId);
		return new ModelTreeItem
		{
			Id = Guid.NewGuid(),
			No = maxNo + 1,
			TDID = string_TDID,
			BI = bI,
			Remarks = string_Remarks,
			Name = text + maxTypeNo,
			ItemType = new TypeAndNo
			{
				No = maxTypeNo,
				Type = string_type
			},
			Parent = parent,
			Childern = new ObservableCollection<ModelTreeItem>()
		};
	}

	public int GetMaxNo(Guid Guid_ParentId)
	{
		AllModelTreeItemList.Clear();
		TraversingTreeName(ModelTreeList);
		List<ModelTreeItem> list = AllModelTreeItemList.Where((ModelTreeItem l) => l.Parent.Id == Guid_ParentId).ToList();
		int result = 0;
		if (list != null && list.Count > 0)
		{
			result = list.Max((ModelTreeItem l) => l.No);
		}
		return result;
	}

	public void TraversingTreeName(ObservableCollection<ModelTreeItem> list)
	{
		try
		{
			foreach (ModelTreeItem item in list)
			{
				AllModelTreeItemList.Add(item);
				if (item.Childern != null)
				{
					TraversingTreeName(item.Childern);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("TraversingTree()遍历树所有节点出错", exception);
		}
	}

	public void SelectedItemMoveUp(ModelTreeItem father, ModelTreeItem selectedItem)
	{
		List<ModelTreeItem> list = new List<ModelTreeItem>();
		father.Childern.Remove(selectedItem);
		int num = selectedItem.No - 1;
		foreach (ModelTreeItem item in father.Childern)
		{
			if (item.No == num)
			{
				item.No = selectedItem.No;
				selectedItem.No--;
				list.Add(selectedItem);
			}
			list.Add(item);
		}
		father.Childern.Clear();
		foreach (ModelTreeItem item2 in list)
		{
			father.Childern.Add(item2);
		}
	}

	public void SelectedItemMoveDown(ModelTreeItem father, ModelTreeItem selectedItem)
	{
		List<ModelTreeItem> list = new List<ModelTreeItem>();
		father.Childern.Remove(selectedItem);
		int num = selectedItem.No + 1;
		foreach (ModelTreeItem item in father.Childern)
		{
			if (item.No == num)
			{
				item.No = selectedItem.No;
				list.Add(item);
				selectedItem.No++;
				list.Add(selectedItem);
			}
			else
			{
				list.Add(item);
			}
		}
		father.Childern.Clear();
		foreach (ModelTreeItem item2 in list)
		{
			father.Childern.Add(item2);
		}
	}

	public void SelectedItemMoveTop(ModelTreeItem father, ModelTreeItem selectedItem)
	{
		List<ModelTreeItem> list = new List<ModelTreeItem>();
		father.Childern.Remove(selectedItem);
		int num = 0;
		foreach (ModelTreeItem item in father.Childern)
		{
			num = (item.No = num + 1);
		}
		foreach (ModelTreeItem item2 in father.Parent.Childern)
		{
			list.Add(item2);
			if (item2.Id == father.Id)
			{
				selectedItem.Parent = father.Parent;
				list.Add(selectedItem);
			}
		}
		father.Parent.Childern.Clear();
		int num3 = 0;
		foreach (ModelTreeItem item3 in list)
		{
			num3 = (item3.No = num3 + 1);
			father.Parent.Childern.Add(item3);
		}
	}

	public void SelectedItemMoveLow(ModelTreeItem father, ModelTreeItem selectedItem)
	{
		List<ModelTreeItem> list = new List<ModelTreeItem>();
		father.Childern.Remove(selectedItem);
		int num = 0;
		foreach (ModelTreeItem item in father.Childern)
		{
			num = (item.No = num + 1);
		}
		ModelTreeItem modelTreeItem = father.Childern.SingleOrDefault((ModelTreeItem l) => l.No == selectedItem.No - 1);
		selectedItem.Parent = modelTreeItem;
		list.Add(selectedItem);
		foreach (ModelTreeItem item2 in modelTreeItem.Childern)
		{
			list.Add(item2);
		}
		modelTreeItem.Childern.Clear();
		int num3 = 0;
		foreach (ModelTreeItem item3 in list)
		{
			num3 = (item3.No = num3 + 1);
			modelTreeItem.Childern.Add(item3);
		}
	}

	public bool CheckModelTreeNameRepeat(string NewName)
	{
		AllModelTreeItemList.Clear();
		TraversingTreeName(ModelTreeList);
		if (AllModelTreeItemList.FirstOrDefault((ModelTreeItem l) => l.Name == NewName) == null)
		{
			return false;
		}
		return true;
	}

	public void ClearInputFlagList()
	{
		InputFlagList.Clear();
		InputFlagList.Add(0);
	}

	public void ModelTreeView_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (e.ChangedButton == MouseButton.Left && e.OriginalSource is FrameworkElement frameworkElement)
			{
				_lastMouseDown = e.GetPosition(ModelTreeView);
				if (frameworkElement.DataContext.ToString().Contains("TreeItem"))
				{
					moveTreeItem = (ModelTreeItem)frameworkElement.DataContext;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeView_PreviewMouseDown()出现异常", exception);
		}
	}

	public void ModelTreeView_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			Point position = e.GetPosition(ModelTreeView);
			if ((Math.Abs(position.X - _lastMouseDown.X) > 0.0 || Math.Abs(position.Y - _lastMouseDown.Y) > 0.0) && !IsDrop && moveTreeItem != null)
			{
				IsDrop = true;
				ModelTreeView.Cursor = Cursors.Hand;
			}
		}
	}

	public void ModelTreeView_MouseUp(object sender, MouseEventArgs e)
	{
		try
		{
			if (moveTreeItem == null)
			{
				return;
			}
			SetIsSaveFlag();
			if (e.OriginalSource is FrameworkElement frameworkElement)
			{
				if (!frameworkElement.DataContext.ToString().Contains("TreeItem"))
				{
					ClearTreeDrop();
					return;
				}
				ModelTreeItem modelTreeItem = (ModelTreeItem)frameworkElement.DataContext;
				if (modelTreeItem == null)
				{
					ClearTreeDrop();
					return;
				}
				if (moveTreeItem.Parent.ItemType.Type == "Group")
				{
					SYCMessageBox.Show("不能操作组内元素，请先解组!");
					ClearTreeDrop();
					return;
				}
				IsFatherFlag = 0;
				RecursiveFatherID(modelTreeItem, moveTreeItem.Id);
				if (IsFatherFlag == 1)
				{
					SYCMessageBox.Show("移动节点不能是目标节点的父节点!");
					ClearTreeDrop();
					return;
				}
				if (modelTreeItem.Name != moveTreeItem.Name)
				{
					if (modelTreeItem.IsAddIn)
					{
						if (modelTreeItem.ItemType.Type != "Folder")
						{
							SYCMessageBox.Show("拖动失败，只能拖动到文件夹下级!");
							ClearTreeDrop();
							return;
						}
						if (modelTreeItem.Childern.SingleOrDefault((ModelTreeItem l) => l.Name == moveTreeItem.Name) == null)
						{
							moveTreeItem.Parent.Childern.Remove(moveTreeItem);
							int num = 1;
							foreach (ModelTreeItem item in moveTreeItem.Parent.Childern)
							{
								item.No = num;
								num++;
							}
							moveTreeItem.Parent = modelTreeItem;
							AddIn(modelTreeItem, moveTreeItem);
						}
						modelTreeItem.IsAddIn = false;
					}
					else if (modelTreeItem.IsAdd)
					{
						if (modelTreeItem.Parent.Id != moveTreeItem.Parent.Id && modelTreeItem.Parent.ItemType.Type != "Folder")
						{
							SYCMessageBox.Show("拖动失败，只能拖动到文件夹下级!");
							ClearTreeDrop();
							return;
						}
						moveTreeItem.Parent.Childern.Remove(moveTreeItem);
						int num2 = 1;
						foreach (ModelTreeItem item2 in moveTreeItem.Parent.Childern)
						{
							item2.No = num2;
							num2++;
						}
						Add(modelTreeItem.Parent, modelTreeItem, moveTreeItem);
						modelTreeItem.IsAdd = false;
					}
				}
			}
			ClearTreeDrop();
		}
		catch (Exception exception)
		{
			SYCLog.Error("ModelTreeView_MouseUp()出现异常", exception);
			ClearTreeDrop();
		}
	}

	public void AddIn(ModelTreeItem argTarget, ModelTreeItem argMove)
	{
		if (argTarget == null)
		{
			return;
		}
		List<ModelTreeItem> list = new List<ModelTreeItem>();
		int num = (argMove.No = 1);
		list.Add(argMove);
		foreach (ModelTreeItem item in argTarget.Childern)
		{
			num = (item.No = num + 1);
			list.Add(item);
		}
		argTarget.Childern.Clear();
		foreach (ModelTreeItem item2 in list)
		{
			argTarget.Childern.Add(item2);
		}
	}

	public void Add(ModelTreeItem argParent, ModelTreeItem argTarget, ModelTreeItem argMove)
	{
		if (argParent == null)
		{
			return;
		}
		List<ModelTreeItem> list = new List<ModelTreeItem>();
		int num = 0;
		foreach (ModelTreeItem item in argParent.Childern)
		{
			num = (item.No = num + 1);
			list.Add(item);
			if (item.Name == argTarget.Name)
			{
				num++;
				argMove.Parent = item.Parent;
				argMove.No = num;
				list.Add(argMove);
			}
		}
		argParent.Childern.Clear();
		foreach (ModelTreeItem item2 in list)
		{
			argParent.Childern.Add(item2);
		}
	}

	public void ModelTreeView_MouseLeave(object sender, MouseEventArgs e)
	{
		ClearTreeDrop();
	}

	public void ClearTreeDrop()
	{
		moveTreeItem = null;
		IsDrop = false;
		ModelTreeView.Cursor = Cursors.Arrow;
	}

	public void Image_MouseEnter(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.OriginalSource is Image image && image.DataContext.ToString().Contains("TreeItem"))
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)image.DataContext;
				if (modelTreeItem != null && IsDrop)
				{
					modelTreeItem.IsAdd = true;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("Image_MouseEnter()出现异常", exception);
		}
	}

	public void Image_MouseLeave(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.OriginalSource is Image image && image.DataContext.ToString().Contains("TreeItem") && image.DataContext is ModelTreeItem modelTreeItem)
			{
				modelTreeItem.IsAdd = false;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("Image_MouseLeave()出现异常", exception);
		}
	}

	public void TextBlock_MouseEnter(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.OriginalSource is Border border && border.DataContext.ToString().Contains("TreeItem"))
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)border.DataContext;
				if (modelTreeItem != null && IsDrop)
				{
					modelTreeItem.IsAddIn = true;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("TextBlock_MouseEnter()出现异常", exception);
		}
	}

	public void TextBlock_MouseLeave(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.OriginalSource is Border border && border.DataContext.ToString().Contains("TreeItem"))
			{
				ModelTreeItem modelTreeItem = (ModelTreeItem)border.DataContext;
				if (modelTreeItem != null)
				{
					modelTreeItem.IsAddIn = false;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("TextBlock_MouseLeave()出现异常", exception);
		}
	}

	public void RecursiveFatherID(ModelTreeItem item, Guid id)
	{
		if (item != null && item.Parent != null)
		{
			if (item.Parent.Id == id)
			{
				IsFatherFlag = 1;
			}
			else
			{
				RecursiveFatherID(item.Parent, id);
			}
		}
	}

	public void ModelTreeView_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyStates == Keyboard.GetKeyStates(Key.LeftShift) || e.KeyStates == Keyboard.GetKeyStates(Key.RightShift))
		{
			keyDownFlag = 1;
		}
		else if (e.KeyStates == Keyboard.GetKeyStates(Key.LeftCtrl) || e.KeyStates == Keyboard.GetKeyStates(Key.RightCtrl))
		{
			keyDownFlag = 2;
		}
	}

	public void ModelTreeView_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		keyDownFlag = 0;
	}

	public void InitTree()
	{
		try
		{
			ObservableCollection<ModelTreeItem> observableCollection = new ObservableCollection<ModelTreeItem>();
			ModelTreeItem item = new ModelTreeItem
			{
				Id = RootId,
				No = 0,
				BI = ModelTree_FileBI,
				Name = "Root",
				ItemType = new TypeAndNo
				{
					No = 0,
					Type = "Folder"
				},
				Parent = new ModelTreeItem
				{
					Id = Guid.Empty,
					No = 0,
					ItemType = new TypeAndNo
					{
						No = 0,
						Type = "Folder"
					}
				},
				Childern = new ObservableCollection<ModelTreeItem>()
			};
			observableCollection.Add(item);
			ModelTreeList = observableCollection;
		}
		catch (Exception exception)
		{
			SYCLog.Error("InitTree()出错", exception);
		}
	}

	public void TreeListToSerializableList(ModelTreeItem FatherNode, xModelTreeItem SerializableFatherNode)
	{
		try
		{
			foreach (ModelTreeItem item in FatherNode.Childern)
			{
				xModelTreeItem xModelTreeItem2 = new xModelTreeItem
				{
					Id = item.Id,
					TDID = item.TDID,
					Childern = new List<xModelTreeItem>(),
					BI = item.BI,
					Remarks = item.Remarks,
					ItemType = item.ItemType,
					SignType = item.SignType,
					Name = item.Name,
					No = item.No,
					Parent = SerializableFatherNode
				};
				SerializableFatherNode.Childern.Add(xModelTreeItem2);
				TreeListToSerializableList(item, xModelTreeItem2);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("TreeListToSerializableList(" + FatherNode?.ToString() + "," + SerializableFatherNode?.ToString() + ")将对象模型树转化为序列化的树出现异常", exception);
		}
	}

	public void SerializableListToTreeList(xModelTreeItem SerializableFatherNode, ModelTreeItem FatherNode)
	{
		try
		{
			foreach (xModelTreeItem item in SerializableFatherNode.Childern)
			{
				ModelTreeItem modelTreeItem = new ModelTreeItem
				{
					Id = item.Id,
					TDID = item.TDID,
					Childern = new ObservableCollection<ModelTreeItem>(),
					BI = item.BI,
					Remarks = item.Remarks,
					ItemType = item.ItemType,
					SignType = item.SignType,
					Name = item.Name,
					No = item.No,
					Parent = FatherNode
				};
				FatherNode.Childern.Add(modelTreeItem);
				SerializableListToTreeList(item, modelTreeItem);
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("SerializableListToTreeList(" + SerializableFatherNode?.ToString() + "," + FatherNode?.ToString() + ")将对象模型树转化为序列化的树出现异常", exception);
		}
	}

	public string GetItemName(string name)
	{
		AllModelTreeItemList.Clear();
		TraversingTreeName(ModelTreeList);
		if (AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.Name == name) != null)
		{
			int conut = 0;
			do
			{
				conut++;
			}
			while (AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.Name == name + conut) != null);
			return name + conut;
		}
		return name;
	}

	public void RecursivelyDeleteTreeNodes(ObservableCollection<ModelTreeItem> list, Guid id)
	{
		foreach (ModelTreeItem item in list)
		{
			if (item.Id == id)
			{
				list.Remove(item);
				break;
			}
			if (item.Childern.Count > 0)
			{
				RecursivelyDeleteTreeNodes(item.Childern, id);
			}
		}
	}

	public void MenuPassMethod(string funName)
	{
		if (CurrentModelTreeItem != null && MulSelectedList.Count < 2)
		{
			if (CurrentModelTreeItem.ItemType.Type == "Group")
			{
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, funName, new object[1] { CurrentModelTreeItem.TDID });
			}
			else if (CurrentModelTreeItem.ItemType.Type == "Item" || CurrentModelTreeItem.ItemType.Type == "TextItem" || CurrentModelTreeItem.ItemType.Type == "InputItem")
			{
				if (CurrentModelTreeItem.Parent.ItemType.Type == "Group")
				{
					SYCMessageBox.Show("无法单独操作组内素材，请选择组进行操作或解组后再操作！");
					ObserverRadioButton.IsChecked = true;
				}
				else
				{
					WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, funName, new object[1] { CurrentModelTreeItem.TDID });
				}
			}
			else if (CurrentModelTreeItem.Id == RootId)
			{
				SYCMessageBox.Show("请选择一个模型节点！");
				ObserverRadioButton.IsChecked = true;
			}
			else
			{
				SYCMessageBox.Show("无法操作文件夹，请重新选择！");
				ObserverRadioButton.IsChecked = true;
			}
		}
		else
		{
			SYCMessageBox.Show("如果希望对多项操作，请先将其组合！");
			ObserverRadioButton.IsChecked = true;
		}
	}

	public void FolderExistsOrNew(string path)
	{
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
	}

	public void ClearFolder(string path)
	{
		try
		{
			string[] files = Directory.GetFiles(path);
			foreach (string path2 in files)
			{
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ClearFolder(" + path + ")清空文件夹下的子文件出现异常", exception);
		}
	}

	public bool SaveSceneFun(string filePath)
	{
		try
		{
			ObservableCollection<xModelTreeItem> observableCollection = new ObservableCollection<xModelTreeItem>();
			xModelTreeItem xModelTreeItem2 = new xModelTreeItem
			{
				Id = RootId,
				TDID = RootId.ToString(),
				No = 0,
				BI = ModelTree_FileBI,
				Name = "Root",
				ItemType = new TypeAndNo
				{
					No = 0,
					Type = "Folder"
				},
				Parent = new xModelTreeItem
				{
					Id = Guid.Empty,
					TDID = RootId.ToString(),
					No = 0,
					ItemType = new TypeAndNo
					{
						No = 0,
						Type = "Folder"
					}
				},
				Childern = new List<xModelTreeItem>()
			};
			TreeListToSerializableList(ModelTreeList[0], xModelTreeItem2);
			observableCollection.Add(xModelTreeItem2);
			Task<JavascriptResponse> task = ChromBrowser.GetBrowser().MainFrame.EvaluateScriptAsync("saveSceneElement()", "about:blank", 1, (TimeSpan?)null);
			task.Wait();
			if (task.Result.Result != null)
			{
				ZipHelper zipHelper = new ZipHelper();
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				Stream stream = new MemoryStream();
				binaryFormatter.Serialize(stream, observableCollection);
				zipHelper.SetData("SerializeModelTreeList", stream);
				BinaryFormatter binaryFormatter2 = new BinaryFormatter();
				Stream stream2 = new MemoryStream();
				binaryFormatter2.Serialize(stream2, task.Result.Result);
				zipHelper.SetData("TDResult", stream2);
				if (!string.IsNullOrEmpty(filePath))
				{
					zipHelper.Save(filePath);
				}
				return true;
			}
			SYCLog.Error("saveSceneElement()方法t.Result.Result返回结果为空，另存为失败");
			return false;
		}
		catch (Exception exception)
		{
			SYCLog.Error("SaveSceneFun(" + filePath + ")根据目的路径保存当前场景为文件现异常", exception);
			return false;
		}
	}

	public void SstSelectedNode(ObservableCollection<ModelTreeItem> list, string string_TDID)
	{
		try
		{
			if (string.IsNullOrEmpty(string_TDID))
			{
				return;
			}
			foreach (ModelTreeItem item in list)
			{
				item.ItemSelected = false;
				item.BGColor = DefaultColor;
				if (item.TDID == string_TDID)
				{
					item.ItemSelected = true;
					item.BGColor = SelectedColor;
					MulSelectedList.Clear();
					MulSelectedList.Add(item);
				}
				if (item.Childern != null)
				{
					SstSelectedNode(item.Childern, string_TDID);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("SstSelectedNode(" + list?.ToString() + "," + string_TDID + ")递归设置选中节点", exception);
		}
	}

	public void RecursivelyGetTreeNodes(ObservableCollection<ModelTreeItem> list, Guid id)
	{
		foreach (ModelTreeItem item in list)
		{
			if (item.Id == id)
			{
				RecursivelyGetTreeNodesItem = item;
				break;
			}
			if (item.Childern.Count > 0)
			{
				RecursivelyGetTreeNodes(item.Childern, id);
			}
		}
	}

	public void RecursivelyGetTreeNodesFromRemark(ObservableCollection<ModelTreeItem> list, string remark)
	{
		foreach (ModelTreeItem item in list)
		{
			if (item.Remarks == remark)
			{
				RecursivelyGetTreeNodesItemFromRemark = item;
				break;
			}
			if (item.Childern.Count > 0)
			{
				RecursivelyGetTreeNodesFromRemark(item.Childern, remark);
			}
		}
	}

	public void AddModelTreeItem(string string_TDID, string string_Name, string string_ItemType, string string_SignType)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_TDID))
			{
				string itemName = GetItemName(string_Name);
				int maxNo = GetMaxNo(ModelTreeList[0].Id);
				int maxTypeNo = GetMaxTypeNo(string_ItemType, string_Name);
				ModelTreeList[0].Childern.Add(new ModelTreeItem
				{
					Id = Guid.NewGuid(),
					TDID = string_TDID,
					Childern = new ObservableCollection<ModelTreeItem>(),
					BI = ModelTree_ItemBI,
					No = maxNo + 1,
					Name = itemName,
					ItemType = new TypeAndNo
					{
						No = maxTypeNo,
						Type = string_ItemType
					},
					SignType = string_SignType,
					Parent = ModelTreeList[0]
				});
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("AddModelTreeitem(" + string_TDID + ")添加一个素材节点出现异常", exception);
		}
	}

	public void ReflashModelTreeNO(Guid fatherID)
	{
		try
		{
			RecursivelyGetTreeNodes(ModelTreeList, fatherID);
			int num = 1;
			foreach (ModelTreeItem item in RecursivelyGetTreeNodesItem.Childern)
			{
				item.No = num;
				num++;
			}
		}
		catch (Exception)
		{
			Guid guid = fatherID;
			SYCLog.Error("ReflashModelTreeNO(" + guid.ToString() + ")对象模型树刷新节点下的子节点同级排序No序号出现异常");
		}
	}

	public void JudgeCanCombination(string string_type)
	{
		if (string_type == "Group")
		{
			SplitIsEnabled = true;
		}
		else
		{
			SplitIsEnabled = false;
		}
		if (MulSelectedList.Count() > 1)
		{
			ModelTreeItem parent = MulSelectedList[0].Parent;
			foreach (ModelTreeItem mulSelected in MulSelectedList)
			{
				if (mulSelected.Parent != parent)
				{
					ComposeIsEnabled = false;
					return;
				}
				if (mulSelected.ItemType.Type != "Item" && mulSelected.ItemType.Type != "TextItem")
				{
					ComposeIsEnabled = false;
					return;
				}
				if (mulSelected.Parent.ItemType.Type != "Folder")
				{
					ComposeIsEnabled = false;
					return;
				}
			}
			ComposeIsEnabled = true;
		}
		else
		{
			ComposeIsEnabled = false;
		}
	}

	public void RecursivelySetColor(ObservableCollection<ModelTreeItem> list, Guid id)
	{
		foreach (ModelTreeItem item in list)
		{
			item.BGColor = DefaultColor;
			if (item.Id == id)
			{
				item.BGColor = SelectedColor;
			}
			if (item.Childern.Count > 0)
			{
				RecursivelySetColor(item.Childern, id);
			}
		}
	}

	public void RecursivelyClearColor(ObservableCollection<ModelTreeItem> list)
	{
		foreach (ModelTreeItem item in list)
		{
			item.BGColor = DefaultColor;
			if (item.Childern.Count > 0)
			{
				RecursivelyClearColor(item.Childern);
			}
		}
	}

	public void Component_Loaded(object sender, RoutedEventArgs e)
	{
		ComponentTreeView = sender as ListBox;
	}

	public void InitElementToolBoxElementList()
	{
		string componentLamp = ComponentLamp;
		BitmapImage bitmapImage = AuxiliaryClass.GetBitmapImage("Lamp.png", "ComponentBox");
		ToolItem item = new ToolItem
		{
			Key = componentLamp,
			BI = bitmapImage,
			Name = "状态灯"
		};
		ComponentList.Add(item);
		componentLamp = ComponentDataPanel;
		bitmapImage = AuxiliaryClass.GetBitmapImage("DataPanel.png", "ComponentBox");
		item = new ToolItem
		{
			Key = componentLamp,
			BI = bitmapImage,
			Name = "数据面板"
		};
		ComponentList.Add(item);
		componentLamp = ComponentLabel;
		bitmapImage = AuxiliaryClass.GetBitmapImage("Label.png", "ComponentBox");
		item = new ToolItem
		{
			Key = componentLamp,
			BI = bitmapImage,
			Name = "文本标签"
		};
		ComponentList.Add(item);
	}

	public void Component_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		ComponentMoveFlag = true;
		ComponentFirstChangeFlag = 1;
	}

	public void Component_PreviewMouseUp(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (ComponentListItem != null)
			{
				Point position = e.GetPosition((IInputElement)ChromBrowser);
				if (ComponentMoveFlag && position.X > 0.0 && position.Y > 0.0)
				{
					string text = null;
					string text2 = "";
					if (ComponentListItem.Key == ComponentLamp)
					{
						text = CallWebFunGetId("addLamber()");
						text2 = "StatusLight";
					}
					else if (ComponentListItem.Key == ComponentDataPanel)
					{
						text = CallWebFunGetId("addPanel()");
						text2 = "DataPanel";
					}
					else
					{
						if (!(ComponentListItem.Key == ComponentLabel))
						{
							return;
						}
						text = CallWebFunGetId("addText()");
						text2 = "TextLabel";
					}
					SetIsSaveFlag();
					AddModelTreeItem(text, ComponentListItem.Name, "Item", text2);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("Component_PreviewMouseUp(" + sender?.ToString() + "," + e?.ToString() + ")元件库鼠标抬起事件:新增一个元件 出现异常", exception);
		}
		ComponentMoveFlag = false;
		ComponentFirstSelectItemIndexFlag = -1;
		ComponentFirstChangeFlag = 1;
		(sender as ListBox).SelectedIndex = -1;
	}

	public void Component_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ComponentMoveFlag)
		{
			ListBox listBox = sender as ListBox;
			if (ComponentFirstChangeFlag == 1)
			{
				ComponentFirstSelectItemIndexFlag = listBox.SelectedIndex;
				ComponentFirstChangeFlag = 0;
			}
			else if (ComponentFirstChangeFlag == 0)
			{
				listBox.SelectedIndex = ComponentFirstSelectItemIndexFlag;
			}
		}
	}

	public void ResourceScrollViewer_Loaded(object sender, RoutedEventArgs e)
	{
		resourceScrollViewer = sender as ScrollViewer;
	}

	public void ResourceTreeView_Loaded(object sender, RoutedEventArgs e)
	{
		resourceTreeView = sender as TreeView;
	}

	public void ResourceTreeViewItem_Selected(object sender, RoutedEventArgs e)
	{
		if (e.OriginalSource is FrameworkElement frameworkElement)
		{
			CurrentResourceTreeItem = frameworkElement.DataContext as TDTreeItem;
		}
	}

	public void ResourceTreeView_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!(e.OriginalSource is FrameworkElement frameworkElement) || !frameworkElement.DataContext.ToString().Contains("TreeItem"))
		{
			return;
		}
		SetIsSaveFlag();
		TDTreeItem tDTreeItem = (TDTreeItem)frameworkElement.DataContext;
		if (tDTreeItem != null)
		{
			resourceTreeView.ContextMenu = GetResourceItemRightContextMenu(tDTreeItem.ItemType);
			if (resourceTreeView.ContextMenu.Items.Count > 0)
			{
				resourceTreeView.ContextMenu.Visibility = Visibility.Visible;
			}
			else
			{
				resourceTreeView.ContextMenu.Visibility = Visibility.Collapsed;
			}
			e.Handled = true;
		}
	}

	public void ResourceTreeView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ResourceMoveFlag = true;
	}

	public void ResourceTreeView_PreviewMouseUp(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (CurrentResourceTreeItem != null)
			{
				Point position = e.GetPosition((IInputElement)ChromBrowser);
				if (ResourceMoveFlag && position.X > 0.0 && position.Y > 0.0)
				{
					StartStoryboard();
					SetIsSaveFlag();
					string text = RelativelyTDServerMaterialDirectory + CurrentResourceTreeItem.Name + ".obj";
					WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addObj", new object[1] { text });
					InputFlagList.Clear();
					InputFlagList.Add(2);
					InputFlagList.Add(CurrentResourceTreeItem.Name);
				}
			}
		}
		catch (Exception exception)
		{
			ResourceMoveFlag = false;
			ClearInputFlagList();
			StopStoryboard();
			SYCMessageBox.Show("素材添加失败！");
			SYCLog.Error("ResourceTreeView_PreviewMouseLeftButtonUp(" + sender?.ToString() + "," + e?.ToString() + ")素材鼠标抬起事件:新增一个素材 出现异常", exception);
		}
		ResourceMoveFlag = false;
	}

	private ContextMenu GetResourceItemRightContextMenu(string itemType)
	{
		ContextMenu contextMenu = new ContextMenu();
		contextMenu.Style = ContextMenuStyle;
		if (!(itemType == "projectresource"))
		{
			if (itemType == "projectitem")
			{
				contextMenu.Items.Add(ResourceMenuItemResetName("重命名"));
				contextMenu.Items.Add(ResourceMenuItemDelete("删除"));
			}
		}
		else
		{
			contextMenu.Items.Add(ResourceMenuItemAdd("导入"));
		}
		return contextMenu;
	}

	private MenuItem ResourceMenuItemAdd(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ImportResource;
		return menuItem;
	}

	private MenuItem ResourceMenuItemDelete(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += DeleteResource;
		return menuItem;
	}

	private MenuItem ResourceMenuItemResetName(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ResetNameResource;
		return menuItem;
	}

	public void ResetNameResource(object sender, RoutedEventArgs e)
	{
	}

	public void ImportResource(object sender, RoutedEventArgs e)
	{
		string text = FileHelper.OpenFileDialog("obj|*.obj");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string tDServerMaterialDirectory = TDServerMaterialDirectory;
		if (!Directory.Exists(tDServerMaterialDirectory))
		{
			Directory.CreateDirectory(tDServerMaterialDirectory);
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
		string fileName = Path.GetFileName(text);
		string text2 = tDServerMaterialDirectory + fileName;
		if (File.Exists(text2))
		{
			SYCMessageBox.Show($"导入失败，素材{fileName}已存在，可重命名后再尝试操作！");
			return;
		}
		try
		{
			File.Copy(text, text2, overwrite: true);
		}
		catch (Exception exception)
		{
			string text3 = $"复制{text}素材到{text2}失败！";
			SYCLog.Error(text3, exception);
			SYCMessageBox.Show("导入失败！" + text3);
			return;
		}
		TDTreeItem item = new TDTreeItem
		{
			Name = fileNameWithoutExtension,
			Path = text2,
			ItemType = "projectitem",
			Childern = new ObservableCollection<TDTreeItem>()
		};
		ProjectResource.Childern.Add(item);
	}

	public void DeleteResource(object sender, RoutedEventArgs e)
	{
		if (CurrentResourceTreeItem == null)
		{
			return;
		}
		string name = CurrentResourceTreeItem.Name;
		string text = TDServerMaterialDirectory + CurrentResourceTreeItem.Name + ".obj";
		if (SYCMessageBox.Show($"是否确认删除项目素材<{name}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			try
			{
				File.Delete(text);
			}
			catch (Exception exception)
			{
				string text2 = $"目录<{text}>删除<{name}>素材失败！";
				SYCLog.Error(text2, exception);
				SYCMessageBox.Show(text2);
				return;
			}
			TDTreeItem tDTreeItem = ProjectResource.Childern.SingleOrDefault((TDTreeItem l) => l.Name == name);
			if (tDTreeItem != null)
			{
				ProjectResource.Childern.Remove(tDTreeItem);
			}
		}
	}

	public bool CheckCanSaveProjectResourceName(string argName)
	{
		if (!string.IsNullOrEmpty(argName))
		{
			if (ProjectResource != null && ProjectResource.Childern.SingleOrDefault((TDTreeItem l) => l.Name == argName) != null)
			{
				SYCMessageBox.Show($"项目素材<{argName}>已存在，请重新命名！");
				return false;
			}
			return true;
		}
		SYCMessageBox.Show($"项目素材名称不能为空！");
		return false;
	}

	private void RefreshResourceTreeList()
	{
		if (ResourceTreeList != null)
		{
			ResourceTreeList.Clear();
			SystemResource = new TDTreeItem
			{
				Name = "系统素材",
				ItemType = "systemresource",
				Childern = new ObservableCollection<TDTreeItem>()
			};
			ResourceTreeList.Add(SystemResource);
			RefreshSystemResource();
			ProjectResource = new TDTreeItem
			{
				Name = "项目素材",
				ItemType = "projectresource",
				BI = ModelTree_FileBI,
				Childern = new ObservableCollection<TDTreeItem>()
			};
			ResourceTreeList.Add(ProjectResource);
			RefreshProjectResource();
		}
	}

	private void RefreshSystemResource()
	{
	}

	private void RefreshProjectResource()
	{
		if (ProjectResource == null)
		{
			return;
		}
		ProjectResource.Childern.Clear();
		string tDServerMaterialDirectory = TDServerMaterialDirectory;
		if (!Directory.Exists(tDServerMaterialDirectory))
		{
			Directory.CreateDirectory(tDServerMaterialDirectory);
		}
		foreach (FileInfo item2 in FileHelper.GetFile(tDServerMaterialDirectory, ".obj"))
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item2.FullName);
			fileNameWithoutExtension = GetResourceItemName(fileNameWithoutExtension);
			TDTreeItem item = new TDTreeItem
			{
				Name = fileNameWithoutExtension,
				Path = item2.FullName,
				ItemType = "projectitem",
				Childern = new ObservableCollection<TDTreeItem>()
			};
			ProjectResource.Childern.Add(item);
		}
	}

	public string GetResourceItemName(string name)
	{
		if (ProjectResource.Childern.SingleOrDefault((TDTreeItem l) => l.Name == name) != null)
		{
			int conut = 0;
			do
			{
				conut++;
			}
			while (ProjectResource.Childern.SingleOrDefault((TDTreeItem l) => l.Name == name + conut) != null);
			return name + conut;
		}
		return name;
	}

	public void InitView()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			TDDesignerItem tDDesignerItem = currentDesignerViewModel.TDDesignerItemList.SingleOrDefault((TDDesignerItem l) => l.ElementName == CurrentElementName);
			if (tDDesignerItem != null)
			{
				ModelTreeList.Clear();
				ModelTreeItem modelTreeItem = new ModelTreeItem
				{
					Id = RootId,
					TDID = RootId.ToString(),
					No = 0,
					BI = ModelTree_FileBI,
					Name = "Root",
					ItemType = new TypeAndNo
					{
						No = 0,
						Type = "Folder"
					},
					Parent = new ModelTreeItem
					{
						Id = Guid.Empty,
						No = 0,
						ItemType = new TypeAndNo
						{
							No = 0,
							Type = "Folder"
						}
					},
					Childern = new ObservableCollection<ModelTreeItem>()
				};
				SerializableListToTreeList(tDDesignerItem.xModelTreeList[0], modelTreeItem);
				ModelTreeList.Add(modelTreeItem);
				StatusLightList = tDDesignerItem.xStatusLightList;
				DataPanelList = tDDesignerItem.xDataPanelList;
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "clearScene()");
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "redrawNewScene()");
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "loadSceneElement1", new object[1] { tDDesignerItem.xTDTreeJson });
			}
		}
	}

	public void StartStoryboard()
	{
		AnimationGrid.BeginStoryboard(storyBoard);
		AnimationVisibility = Visibility.Visible;
	}

	public void StopStoryboard()
	{
		storyBoard.Stop();
		AnimationVisibility = Visibility.Collapsed;
	}

	public string CallWebFunGetId(string funName)
	{
		string result = null;
		Task<JavascriptResponse> task = ChromBrowser.GetBrowser().MainFrame.EvaluateScriptAsync(funName, "about:blank", 1, (TimeSpan?)null);
		task.Wait();
		if (task.Result.Result != null)
		{
			result = task.Result.Result.ToString();
		}
		return result;
	}

	public string ColorConvertToHexadecimal(string color)
	{
		string text = color.Substring(color.Length - 6, 6);
		return "0x" + text;
	}

	public void ClearDataPannelFlagList()
	{
		DataPannelFlagList.Clear();
		DataPannelFlagList.Add(0);
	}

	public void SetIsSaveFlag()
	{
		IsSaveFlag = 1;
	}

	public void Board_Loaded(object sender, RoutedEventArgs e)
	{
		border = sender as Border;
	}

	public void Cefsharp_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		ChromBrowser = (ChromiumWebBrowser)((sender is ChromiumWebBrowser) ? sender : null);
		try
		{
			if (!ChromBrowser.IsBrowserInitialized)
			{
				Action<string> argAction = (string a) =>
				{
					SetChartInitialized(a);
				};
				Action argAction2 = () =>
				{
					GetInitVariablesInfo();
				};
				Action<string> argAction3 = (string a) =>
				{
					ShowMessageBox(a);
				};
				Action<string> argAction4 = (string a) =>
				{
					GetIdFromWeb(a);
				};
				Action<string> argAction5 = (string a) =>
				{
					GetObjIdFromWeb(a);
				};
				Action<string, string> argAction6 = (string a, string b) =>
				{
					GetGroupIdFromWeb(a, b);
				};
				Action<string> argAction7 = (string a) =>
				{
					GetPanelIdFromWeb(a);
				};
				Action<string> argAction8 = (string a) =>
				{
					GetFlagIdFromWeb(a);
				};
				Action<string> argAction9 = (string a) =>
				{
					GetLoadIdFromWeb(a);
				};
				Action<string> argaction = (string a) =>
				{
					setTextIdFromWeb(a);
				};
				CefSharpSettings.LegacyJavascriptBindingEnabled = true;
				WebBrowserExtensions.RegisterJsObject((IWebBrowser)(object)ChromBrowser, "jsObj", (object)new CallbackObjectForJs(argAction, argAction2, argAction3, argAction4, argAction5, argAction6, argAction7, argAction8, argAction9, argaction), (BindingOptions)null);
				_ = AppDomain.CurrentDomain.BaseDirectory;
				ChromBrowser.Address = "http://localhost:8036/";
			}
		}
		catch (Exception)
		{
			Action<string> argAction10 = (string a) =>
			{
				SetChartInitialized(a);
			};
			Action argAction11 = () =>
			{
				GetInitVariablesInfo();
			};
			Action<string> argAction12 = (string a) =>
			{
				ShowMessageBox(a);
			};
			Action<string> argAction13 = (string a) =>
			{
				GetIdFromWeb(a);
			};
			Action<string> argAction14 = (string a) =>
			{
				GetObjIdFromWeb(a);
			};
			Action<string, string> argAction15 = (string a, string b) =>
			{
				GetGroupIdFromWeb(a, b);
			};
			Action<string> argAction16 = (string a) =>
			{
				GetPanelIdFromWeb(a);
			};
			Action<string> argAction17 = (string a) =>
			{
				GetFlagIdFromWeb(a);
			};
			Action<string> argAction18 = (string a) =>
			{
				GetLoadIdFromWeb(a);
			};
			Action<string> argaction2 = (string a) =>
			{
				setTextIdFromWeb(a);
			};
			ChromiumWebBrowser val = new ChromiumWebBrowser();
			border.Child = (UIElement)(object)val;
			WebBrowserExtensions.RegisterJsObject((IWebBrowser)(object)val, "jsObj", (object)new CallbackObjectForJs(argAction10, argAction11, argAction12, argAction13, argAction14, argAction15, argAction16, argAction17, argAction18, argaction2), (BindingOptions)null);
			_ = AppDomain.CurrentDomain.BaseDirectory;
			val.Address = "http://localhost:8036/";
			ChromBrowser = val;
		}
	}

	public void SetChartInitialized(string a)
	{
		Action method = () =>
		{
			SetChartInitialized1(a);
		};
		border.Dispatcher.BeginInvoke(method);
	}

	public void SetChartInitialized1(string string_Flag)
	{
		if (CurrentModelTreeItem == null)
		{
			return;
		}
		if (string_Flag == "1" && CurrentModelTreeItem.SignType == "DataPanel")
		{
			if (CurrentModelTreeItem.Remarks != null)
			{
				DataPanelItem datapanelitem = DataPanelList.SingleOrDefault((DataPanelItem l) => l.ID == CurrentModelTreeItem.TDID);
				DataPanelConfigViewModel dataPanelConfigViewModel = new DataPanelConfigViewModel(WindowManager, ViewManager, EventAggregator, CurrentElementName, datapanelitem);
				if (!(WindowManager.ShowDialog(dataPanelConfigViewModel) ?? true))
				{
					return;
				}
				StartStoryboard();
				DataPannelFlagList.Clear();
				DataPannelFlagList.Add(2);
				DataPannelFlagList.Add(CurrentModelTreeItem.TDID);
				DataPanelItem dataPanelItem = DataPanelList.SingleOrDefault((DataPanelItem l) => l.ID == CurrentModelTreeItem.TDID);
				if (dataPanelItem != null)
				{
					dataPanelItem.ParameterList.MaxDigits = dataPanelConfigViewModel.MaxDisplayDigits;
					dataPanelItem.ParameterList.TextColor = dataPanelConfigViewModel.TextColor;
					dataPanelItem.ParameterList.UnitColor = dataPanelConfigViewModel.UnitColor;
					dataPanelItem.ParameterList.VariableColor = dataPanelConfigViewModel.VariableColor;
					dataPanelItem.VariablelList.Clear();
					foreach (DataPanelConfigViewModel.DataListClass data in dataPanelConfigViewModel.DataList)
					{
						TDTextDataPanelVariable item = new TDTextDataPanelVariable
						{
							ID = data.ID.ToString(),
							DataText = data.DataText,
							Unit = data.Unit,
							VariableName = data.VariableName
						};
						dataPanelItem.VariablelList.Add(item);
					}
				}
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addPanelElement", new object[4] { CurrentModelTreeItem.TDID, dataPanelConfigViewModel.VariableJson, dataPanelConfigViewModel.ParameterJson, CurrentModelTreeItem.Remarks });
				return;
			}
			DataPanelConfigViewModel dataPanelConfigViewModel2 = new DataPanelConfigViewModel(WindowManager, ViewManager, EventAggregator, CurrentElementName, null);
			if (!(WindowManager.ShowDialog(dataPanelConfigViewModel2) ?? true))
			{
				return;
			}
			StartStoryboard();
			DataPannelFlagList.Clear();
			DataPannelFlagList.Add(1);
			DataPannelFlagList.Add(CurrentModelTreeItem.TDID);
			List<TDTextDataPanelVariable> list = new List<TDTextDataPanelVariable>();
			foreach (DataPanelConfigViewModel.DataListClass data2 in dataPanelConfigViewModel2.DataList)
			{
				TDTextDataPanelVariable item2 = new TDTextDataPanelVariable
				{
					ID = Guid.NewGuid().ToString(),
					DataText = data2.DataText,
					Unit = data2.Unit,
					VariableName = data2.VariableName
				};
				list.Add(item2);
			}
			DataPanelItem item3 = new DataPanelItem
			{
				ID = CurrentModelTreeItem.TDID,
				ParameterList = new TDTextDataPanelParameter
				{
					MaxDigits = dataPanelConfigViewModel2.MaxDisplayDigits,
					TextColor = dataPanelConfigViewModel2.TextColor,
					UnitColor = dataPanelConfigViewModel2.UnitColor,
					VariableColor = dataPanelConfigViewModel2.VariableColor
				},
				VariablelList = list
			};
			DataPannelFlagList.Add(item3);
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "addPanelElement", new object[3] { CurrentModelTreeItem.TDID, dataPanelConfigViewModel2.VariableJson, dataPanelConfigViewModel2.ParameterJson });
		}
		else
		{
			if (!(string_Flag == "2") || !(CurrentModelTreeItem.SignType == "StatusLight"))
			{
				return;
			}
			TDLight tDLight = StatusLightList.SingleOrDefault((TDLight l) => l.ID == CurrentModelTreeItem.Id.ToString());
			if (tDLight != null)
			{
				EllipseLampAnimationViewModel ellipseLampAnimationViewModel = new EllipseLampAnimationViewModel(WindowManager, ViewManager, EventAggregator, CurrentElementName, 2, tDLight);
				if (!(WindowManager.ShowDialog(ellipseLampAnimationViewModel) ?? true))
				{
					return;
				}
				string text = ColorConvertToHexadecimal(ellipseLampAnimationViewModel.DefaultStatusAnimationItemColor);
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "modifycolor", new object[2] { CurrentModelTreeItem.TDID, text });
				tDLight.DefaultColorItem.ColorType = ellipseLampAnimationViewModel.DefaultStatusAnimationItem.ColorType;
				tDLight.DefaultColorItem.Color = ellipseLampAnimationViewModel.DefaultStatusAnimationItemColor;
				tDLight.VariablelList.Clear();
				{
					foreach (EllipseLampAnimationViewModel.StatusTriggerItem trigger in ellipseLampAnimationViewModel.TriggerList)
					{
						tDLight.VariablelList.Add(new StatusAnimationItem
						{
							ID = trigger.ID,
							NO = trigger.NO,
							ElementName = trigger.ElementName,
							ColorType = trigger.ColorType,
							Color = trigger.Color,
							Condition = trigger.ComboBoxSelectItem,
							Compare = trigger.Compare,
							TagID = trigger.TagID,
							TagDataType = trigger.TagDataType,
							TagName = trigger.TagName
						});
					}
					return;
				}
			}
			EllipseLampAnimationViewModel ellipseLampAnimationViewModel2 = new EllipseLampAnimationViewModel(WindowManager, ViewManager, EventAggregator, CurrentElementName, 2, tDLight);
			if (!(WindowManager.ShowDialog(ellipseLampAnimationViewModel2) ?? true))
			{
				return;
			}
			string text2 = ColorConvertToHexadecimal(ellipseLampAnimationViewModel2.DefaultStatusAnimationItemColor);
			WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)ChromBrowser, "modifycolor", new object[2] { CurrentModelTreeItem.TDID, text2 });
			List<StatusAnimationItem> list2 = new List<StatusAnimationItem>();
			foreach (EllipseLampAnimationViewModel.StatusTriggerItem trigger2 in ellipseLampAnimationViewModel2.TriggerList)
			{
				list2.Add(new StatusAnimationItem
				{
					ID = trigger2.ID,
					NO = trigger2.NO,
					ElementName = trigger2.ElementName,
					ColorType = trigger2.ColorType,
					Color = trigger2.Color,
					Condition = trigger2.ComboBoxSelectItem,
					Compare = trigger2.Compare,
					TagID = trigger2.TagID,
					TagDataType = trigger2.TagDataType,
					TagName = trigger2.TagName
				});
			}
			ellipseLampAnimationViewModel2.DefaultStatusAnimationItem.Color = ellipseLampAnimationViewModel2.DefaultStatusAnimationItemColor;
			StatusLightList.Add(new TDLight
			{
				ID = CurrentModelTreeItem.Id.ToString(),
				LTDID = CurrentModelTreeItem.TDID,
				DefaultColorItem = ellipseLampAnimationViewModel2.DefaultStatusAnimationItem,
				VariablelList = list2
			});
		}
	}

	public void GetInitVariablesInfo()
	{
		Action method = () =>
		{
			GetInitVariablesInfo1();
		};
		border.Dispatcher.BeginInvoke(method);
	}

	public void GetInitVariablesInfo1()
	{
		MaterialSelectViewModel viewModel = new MaterialSelectViewModel();
		WindowManager.ShowDialog(viewModel);
	}

	public void ShowMessageBox(string aa)
	{
		SYCMessageBox.Show(aa);
	}

	public void GetIdFromWeb(string string_TDID)
	{
		if (InTreeFlag == 0)
		{
			SstSelectedNode(ModelTreeList, string_TDID);
			InClickFlag = 1;
		}
		InTreeFlag = 0;
	}

	public void GetObjIdFromWeb(string string_TDID)
	{
		try
		{
			if (InputFlagList == null)
			{
				return;
			}
			MainWindow.Dispatcher.BeginInvoke((Action)(() =>
			{
				if ((int)InputFlagList[0] == 1)
				{
					string text = InputFlagList[1].ToString();
					AddModelTreeItem(string_TDID, text, "InputItem", "ImportedObj");
					SYCMessageBox.Show(text + "导入成功");
				}
				if ((int)InputFlagList[0] == 2)
				{
					string text2 = InputFlagList[1].ToString();
					AddModelTreeItem(string_TDID, text2, "InputItem", "ProjectObj");
					SYCMessageBox.Show(text2 + "添加成功");
				}
				StopStoryboard();
				ClearInputFlagList();
			}));
		}
		catch (Exception)
		{
			StopStoryboard();
			SYCMessageBox.Show("导入失败！");
			SYCLog.Error("GetObjIdFromWeb(" + string_TDID + ")获取导入id出现异常");
		}
	}

	public void GetGroupIdFromWeb(string string_TDID, string string_Offset)
	{
		try
		{
			MainWindow.Dispatcher.BeginInvoke((Action)(() =>
			{
				if (string_TDID == "不能组合")
				{
					SYCMessageBox.Show("不能组合");
					StopStoryboard();
				}
				else
				{
					RecursivelyGetTreeNodes(ModelTreeList, MulSelectedList[0].Parent.Id);
					ModelTreeItem recursivelyGetTreeNodesItem = RecursivelyGetTreeNodesItem;
					ModelTreeItem modelTreeItem = NewModelTreeItem(recursivelyGetTreeNodesItem.Id, "Group", string_TDID, string_Offset);
					List<Guid> list = new List<Guid>();
					foreach (ModelTreeItem mulSelected in MulSelectedList)
					{
						mulSelected.Parent = modelTreeItem;
						list.Add(mulSelected.Id);
					}
					modelTreeItem.Childern.AddRange(MulSelectedList);
					recursivelyGetTreeNodesItem.Childern.Add(modelTreeItem);
					foreach (Guid id in list)
					{
						ModelTreeItem item = recursivelyGetTreeNodesItem.Childern.SingleOrDefault((ModelTreeItem l) => l.Id == id);
						recursivelyGetTreeNodesItem.Childern.Remove(item);
					}
					ReflashModelTreeNO(recursivelyGetTreeNodesItem.Id);
					ReflashModelTreeNO(modelTreeItem.Id);
					StopStoryboard();
					SYCMessageBox.Show("组合成功");
				}
			}));
		}
		catch (Exception)
		{
			StopStoryboard();
			SYCMessageBox.Show("组合失败！");
			SYCLog.Error("GetGroupIdFromWeb(" + string_TDID + ")获取组合id出现异常");
		}
	}

	public void GetPanelIdFromWeb(string string_TDID)
	{
		try
		{
			if (string.IsNullOrEmpty(string_TDID))
			{
				StopStoryboard();
				SYCMessageBox.Show("配置失败，请重新尝试！");
			}
			if (DataPannelFlagList == null)
			{
				return;
			}
			string[] IDlist = string_TDID.Split(',');
			string TextIDTD = IDlist[0];
			MainWindow.Dispatcher.BeginInvoke((Action)(() =>
			{
				if (CurrentModelTreeItem == null)
				{
					SYCLog.Info("GetPanelIdFromWeb(" + string_TDID + ")获取数据面板配置变量id方法中，当前选中项为空");
				}
				else
				{
					if ((int)DataPannelFlagList[0] == 1)
					{
						DataPanelItem item = DataPannelFlagList[2] as DataPanelItem;
						DataPanelList.Add(item);
						CurrentModelTreeItem.Remarks = TextIDTD;
						string itemName = GetItemName("文本组");
						int maxTypeNo = GetMaxTypeNo("TextItem", "文本组");
						ModelTreeItem item2 = new ModelTreeItem
						{
							Id = Guid.NewGuid(),
							TDID = TextIDTD,
							Childern = new ObservableCollection<ModelTreeItem>(),
							BI = ModelTree_ItemBI,
							No = 2,
							Name = itemName,
							Remarks = CurrentModelTreeItem.TDID,
							ItemType = new TypeAndNo
							{
								No = maxTypeNo,
								Type = "TextItem"
							},
							SignType = "TextGroup",
							Parent = CurrentModelTreeItem.Parent
						};
						List<ModelTreeItem> list = new List<ModelTreeItem>();
						foreach (ModelTreeItem item3 in CurrentModelTreeItem.Parent.Childern)
						{
							if (item3.Id == CurrentModelTreeItem.Id)
							{
								list.Add(item3);
								list.Add(item2);
							}
							else
							{
								list.Add(item3);
							}
						}
						int num = 0;
						foreach (ModelTreeItem item4 in list)
						{
							num = (item4.No = num + 1);
						}
						RecursivelyGetTreeNodes(ModelTreeList, CurrentModelTreeItem.Parent.Id);
						RecursivelyGetTreeNodesItem.Childern.Clear();
						foreach (ModelTreeItem item5 in list)
						{
							RecursivelyGetTreeNodesItem.Childern.Add(item5);
						}
					}
					else if ((int)DataPannelFlagList[0] == 2)
					{
						RecursivelyGetTreeNodesFromRemark(ModelTreeList, CurrentModelTreeItem.TDID);
						RecursivelyGetTreeNodesItemFromRemark.TDID = TextIDTD;
						CurrentModelTreeItem.Remarks = TextIDTD;
					}
					DataPanelItem dataPanelItem = DataPanelList.SingleOrDefault((DataPanelItem l) => l.ID == DataPannelFlagList[1].ToString());
					if (dataPanelItem != null)
					{
						dataPanelItem.TTDID = TextIDTD;
						int num3 = 1;
						foreach (TDTextDataPanelVariable variablel in dataPanelItem.VariablelList)
						{
							variablel.VTDID = IDlist[num3];
							num3++;
						}
					}
					StopStoryboard();
					ClearInputFlagList();
				}
			}));
		}
		catch (Exception)
		{
			ClearDataPannelFlagList();
			StopStoryboard();
			SYCMessageBox.Show("配置失败，请重新尝试！");
			SYCLog.Error("GetPanelIdFromWeb(" + string_TDID + ")获取数据面板配置变量id出现异常");
		}
	}

	public void GetFlagIdFromWeb(string string_TDID)
	{
		MainWindow.Dispatcher.BeginInvoke((Action)(() =>
		{
			InitView();
		}));
	}

	public void GetLoadIdFromWeb(string string_TDID)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_TDID))
			{
				List<string> jsonobjre = JsonConvert.DeserializeObject<List<string>>(string_TDID);
				AllModelTreeItemList.Clear();
				TraversingTreeName(ModelTreeList);
				int i;
				for (i = 0; i < jsonobjre.Count(); i += 2)
				{
					if (AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.TDID == jsonobjre[i]) != null)
					{
						RecursivelySetTreeNodesTDID(ModelTreeList, jsonobjre[i], jsonobjre[i + 1]);
					}
					DataPanelItem dataPanelItem = DataPanelList.SingleOrDefault((DataPanelItem l) => l.ID == jsonobjre[i]);
					if (dataPanelItem != null)
					{
						dataPanelItem.ID = jsonobjre[i + 1];
					}
					DataPanelItem dataPanelItem2 = DataPanelList.SingleOrDefault((DataPanelItem l) => l.TTDID == jsonobjre[i]);
					if (dataPanelItem2 != null)
					{
						dataPanelItem2.TTDID = jsonobjre[i + 1];
					}
					foreach (DataPanelItem dataPanel in DataPanelList)
					{
						TDTextDataPanelVariable tDTextDataPanelVariable = dataPanel.VariablelList.SingleOrDefault((TDTextDataPanelVariable l) => l.VTDID == jsonobjre[i]);
						if (tDTextDataPanelVariable != null)
						{
							tDTextDataPanelVariable.VTDID = jsonobjre[i + 1];
						}
					}
					TDLight tDLight = StatusLightList.SingleOrDefault((TDLight l) => l.LTDID == jsonobjre[i]);
					if (tDLight != null)
					{
						tDLight.LTDID = jsonobjre[i + 1];
					}
					if (AllModelTreeItemList.SingleOrDefault((ModelTreeItem l) => l.Remarks == jsonobjre[i]) != null)
					{
						RecursivelySetTreeNodesTDIDForRemarks(ModelTreeList, jsonobjre[i], jsonobjre[i + 1]);
					}
				}
			}
			else
			{
				SYCLog.Error("GetLoadIdFromWeb()初始化返回所有元素的tdid出现异常，返回值为空");
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("GetLoadIdFromWeb()初始化返回所有元素的tdid出现异常", exception);
		}
	}

	public void setTextIdFromWeb(string string_TDID)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_TDID))
			{
				string[] array = string_TDID.Split(',');
				RecursivelySetTreeNodesTDID(ModelTreeList, array[0], array[1]);
			}
			else
			{
				SYCLog.Error("setTextIdFromWeb()修改文本完成反馈新旧TDID出现异常，返回值为空");
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("setTextIdFromWeb()修改文本完成反馈新旧TDID出现异常", exception);
		}
	}

	public void RecursivelySetTreeNodesTDID(ObservableCollection<ModelTreeItem> list, string OldTDID, string NewTDID)
	{
		foreach (ModelTreeItem item in list)
		{
			if (item.TDID == OldTDID)
			{
				item.TDID = NewTDID;
				break;
			}
			if (item.Childern.Count > 0)
			{
				RecursivelySetTreeNodesTDID(item.Childern, OldTDID, NewTDID);
			}
		}
	}

	public void RecursivelySetTreeNodesTDIDForRemarks(ObservableCollection<ModelTreeItem> list, string OldTDID, string NewTDID)
	{
		foreach (ModelTreeItem item in list)
		{
			if (item.Remarks == OldTDID)
			{
				item.Remarks = NewTDID;
				break;
			}
			if (item.Childern.Count > 0)
			{
				RecursivelySetTreeNodesTDIDForRemarks(item.Childern, OldTDID, NewTDID);
			}
		}
	}
}
