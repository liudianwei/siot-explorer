using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using BaseDataBase;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using SCMSExplorer.Development;
using SCMSExplorerData;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Script;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class ScriptManageViewModel : AutoScreen
{
	private TextEditor TextEditor;

	public string EditorText;

	private Guid NodeId = Guid.Empty;

	private EventScriptItem EventScriptInfo = new EventScriptItem();

	private string ElementType;

	private string ElementName;

	private int TypeFlag = 1;

	private int EventType;

	private bool IsNewScript = true;

	private int OldTriggerTypeFlag = -1;

	public int TriggerTypeFlag = -1;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private List<string> ElementNameList;

	private Func<string, bool> CheckCanResetScriptNameFunc;

	public List<ControlPropertyClass> ControlPropertySetList;

	public List<ControlPropertyClass> ControlPropertyGetList;

	public List<ControlPropertyClass> ControlActionList;

	public ObservableCollection<SSRTreeItem> SSRTreeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SSRTreeList");
			}
		}
	}

	public string SearchText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SearchText");
			}
		}
	}

	public string ScriptName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ScriptName");
			}
		}
	}

	public string OldScriptName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("OldScriptName");
			}
		}
	}

	public ObservableCollection<KeyValueItem> TriggerTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TriggerTypeList");
			}
		}
	}

	public KeyValueItem TriggerTypeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TriggerTypeItem");
			}
		}
	}

	public Visibility PeriodTimeVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("PeriodTimeVisibility");
			}
		}
	}

	public string PeriodTime
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PeriodTime");
			}
		}
	}

	public Visibility SelectVariableVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("SelectVariableVisibility");
			}
		}
	}

	public string VariableNames
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("VariableNames");
			}
		}
	}

	public ScriptManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, Guid argNodeId)
	{
		SSRTreeList = new ObservableCollection<SSRTreeItem>();
		ElementNameList = new List<string>();
		TriggerTypeList = new ObservableCollection<KeyValueItem>();
		PeriodTimeVisibility = Visibility.Collapsed;
		PeriodTime = "100";
		SelectVariableVisibility = Visibility.Collapsed;
		ControlPropertySetList = new List<ControlPropertyClass>();
		ControlPropertyGetList = new List<ControlPropertyClass>();
		ControlActionList = new List<ControlPropertyClass>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		TriggerTypeList = new ObservableCollection<KeyValueItem>
		{
			new KeyValueItem
			{
				Key = "ProjectStart",
				Value = "项目启动时"
			},
			new KeyValueItem
			{
				Key = "ProjectEnd",
				Value = "项目结束时"
			},
			new KeyValueItem
			{
				Key = "PeriodicExecution",
				Value = "定周期执行"
			},
			new KeyValueItem
			{
				Key = "DataChanges",
				Value = "数据变化时"
			}
		};
		PeriodTime = "100";
		TypeFlag = 1;
		NodeId = argNodeId;
		JudgeVisibility();
		InitSSRTree();
	}

	public ScriptManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, bool argIsNewScript, int argEventType, string argElementName, string argElementType, EventScriptItem argEventScript, List<ElementItem> argElementList, Func<string, bool> argCheckCanResetScriptNameFunc)
	{
		SSRTreeList = new ObservableCollection<SSRTreeItem>();
		ElementNameList = new List<string>();
		TriggerTypeList = new ObservableCollection<KeyValueItem>();
		PeriodTimeVisibility = Visibility.Collapsed;
		PeriodTime = "100";
		SelectVariableVisibility = Visibility.Collapsed;
		ControlPropertySetList = new List<ControlPropertyClass>();
		ControlPropertyGetList = new List<ControlPropertyClass>();
		ControlActionList = new List<ControlPropertyClass>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ElementNameList = GetElementNameList(argElementList);
		CheckCanResetScriptNameFunc = argCheckCanResetScriptNameFunc;
		TypeFlag = 2;
		PeriodTime = "500";
		IsNewScript = argIsNewScript;
		EventType = argEventType;
		ElementName = argElementName;
		ElementType = argElementType;
		if (argEventScript != null)
		{
			EventScriptInfo = argEventScript;
		}
		if (EventType < 6)
		{
			TriggerTypeList = new ObservableCollection<KeyValueItem>
			{
				new KeyValueItem
				{
					Key = "MouseLeftButtonDown",
					Value = "按下鼠标左键"
				},
				new KeyValueItem
				{
					Key = "MouseLeftButtonUp",
					Value = "释放鼠标左键"
				},
				new KeyValueItem
				{
					Key = "MouseRightButtonDown",
					Value = "按下鼠标右键"
				},
				new KeyValueItem
				{
					Key = "MouseRightButtonUp",
					Value = "释放鼠标右键"
				},
				new KeyValueItem
				{
					Key = "MouseDoubleClick",
					Value = "鼠标双击"
				}
			};
		}
		else
		{
			TriggerTypeList = new ObservableCollection<KeyValueItem>
			{
				new KeyValueItem
				{
					Key = "InitView",
					Value = "画面加载时"
				},
				new KeyValueItem
				{
					Key = "ShowView",
					Value = "画面显示时"
				},
				new KeyValueItem
				{
					Key = "ExitView",
					Value = "画面退出时"
				}
			};
		}
		InitSSRTree();
	}

	public void TextEditor_Loaded(object sender, RoutedEventArgs e)
	{
		TextEditor = sender as TextEditor;
		if (TypeFlag == 1)
		{
			InitScriptInfo();
		}
		else
		{
			InitScriptInfo_Event();
		}
	}

	public void OpenScript()
	{
		string text = FileHelper.OpenFileDialog("*.vbs|*.vbs|*.txt|*.txt|All files(*.*)|*.*");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			if (File.Exists(text))
			{
				if (TextEditor != null)
				{
					TextEditor.Text = File.ReadAllText(text, Encoding.UTF8);
				}
			}
			else
			{
				SYCMessageBox.Show("文件不存在");
			}
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show($"打开文件<{text}>失败！");
			SYCLog.Error($"打开文件<{text}>失败", exception);
		}
	}

	public void SaveScript()
	{
		string text = FileHelper.SaveFileDialog("*.vbs|*.vbs|*.txt|*.txt|All files(*.*)|*.*");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			if (TextEditor != null)
			{
				File.WriteAllText(text, TextEditor.Text, Encoding.UTF8);
				SYCMessageBox.Show($"另存为文件<{text}>成功！");
			}
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show($"另存为文件<{text}>失败！");
			SYCLog.Error($"另存为文件<{text}>失败", exception);
		}
	}

	public void Cut()
	{
		if (TextEditor != null)
		{
			TextEditor.Cut();
		}
	}

	public void Copy()
	{
		if (TextEditor != null)
		{
			TextEditor.Copy();
		}
	}

	public void Paste()
	{
		if (TextEditor != null)
		{
			TextEditor.Paste();
		}
	}

	public void Undo()
	{
		if (TextEditor != null)
		{
			TextEditor.Undo();
		}
	}

	public void Redo()
	{
		if (TextEditor != null)
		{
			TextEditor.Redo();
		}
	}

	public void AddComment()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			TextEditor.SelectedText = "'" + TextEditor.SelectedText.Replace("\n", "\n'");
		}
	}

	public void CancelComment()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			string text = TextEditor.SelectedText;
			if (text.StartsWith("'"))
			{
				text = text.Remove(0, 1);
			}
			TextEditor.SelectedText = text.Replace("\n'", "\n");
		}
	}

	public void Indent()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			TextEditor.SelectedText = "\t" + TextEditor.SelectedText.Replace(Environment.NewLine, Environment.NewLine + "\t");
		}
	}

	public void Retract()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			string text = TextEditor.SelectedText;
			if (text.StartsWith("\t"))
			{
				text = text.Remove(0, 1);
			}
			TextEditor.SelectedText = text.Replace(Environment.NewLine + "\t", Environment.NewLine);
		}
	}

	public void OnSearchText(string argKeyword, bool argIsDown = true)
	{
		if (string.IsNullOrEmpty(argKeyword))
		{
			return;
		}
		string text = TextEditor.Text;
		if (!string.IsNullOrEmpty(text))
		{
			int caretOffset = TextEditor.CaretOffset;
			int length = argKeyword.Length;
			MatchCollection matchCollection = new Regex(argKeyword).Matches(text);
			int count = matchCollection.Count;
			if (count == 0)
			{
				SYCMessageBox.Show($"查找不到【{argKeyword}】关键字！");
				return;
			}
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				int index = matchCollection[i].Index;
				if (argIsDown)
				{
					if (i == 0)
					{
						num = index;
					}
					if (index >= caretOffset)
					{
						num = index;
						break;
					}
				}
				else
				{
					if (i > 0 && index >= caretOffset - length && num < caretOffset - length)
					{
						break;
					}
					num = index;
				}
			}
			TextEditor.SelectionStart = num;
			TextEditor.SelectionLength = length;
			TextEditor.CaretOffset = num + length;
		}
		else
		{
			SYCMessageBox.Show("操作无效，脚本为空！");
		}
	}

	public void SelectVariable()
	{
	}

	public void TriggerType_SelectionChanged()
	{
		if (TypeFlag == 1)
		{
			JudgeVisibility();
		}
		else if (EventType < 6)
		{
			if (TriggerTypeItem == TriggerTypeList[0])
			{
				TriggerTypeFlag = 0;
			}
			else if (TriggerTypeItem == TriggerTypeList[1])
			{
				TriggerTypeFlag = 1;
			}
			else if (TriggerTypeItem == TriggerTypeList[2])
			{
				TriggerTypeFlag = 2;
			}
			else if (TriggerTypeItem == TriggerTypeList[3])
			{
				TriggerTypeFlag = 3;
			}
			else if (TriggerTypeItem == TriggerTypeList[4])
			{
				TriggerTypeFlag = 4;
			}
		}
		else if (TriggerTypeItem == TriggerTypeList[0])
		{
			TriggerTypeFlag = 0;
			PeriodTimeVisibility = Visibility.Collapsed;
			SelectVariableVisibility = Visibility.Collapsed;
		}
		else if (TriggerTypeItem == TriggerTypeList[1])
		{
			TriggerTypeFlag = 1;
			PeriodTimeVisibility = Visibility.Visible;
			SelectVariableVisibility = Visibility.Collapsed;
		}
		else if (TriggerTypeItem == TriggerTypeList[2])
		{
			TriggerTypeFlag = 2;
			PeriodTimeVisibility = Visibility.Collapsed;
			SelectVariableVisibility = Visibility.Collapsed;
		}
	}

	public void SSRTreeViewItem_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		if (e.OriginalSource is FrameworkElement frameworkElement)
		{
			SSRTreeItem configuration = frameworkElement.DataContext as SSRTreeItem;
			SetConfiguration(configuration);
		}
	}

	private void SetConfiguration(SSRTreeItem argCurrentSSRTreeItem)
	{
		try
		{
			if (argCurrentSSRTreeItem.UniqueSign == "DataRead")
			{
				SetVariableReference("Read");
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "DataWrite")
			{
				SetVariableReference("Write");
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "Sqlite")
			{
				SetSqliteReference();
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "MySql")
			{
				SetMySqlReference();
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "Formula")
			{
				string selectedText = "call FS.Download(\"xx配方\")";
				TextEditor.SelectedText = selectedText;
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "Refresh")
			{
				string selectedText2 = $"call PR.Refresh(\"{ElementName}\")";
				TextEditor.SelectedText = selectedText2;
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "GetValue")
			{
				string selectedText3 = $"PR.GetCell(\"{ElementName}\", \"1\", \"2\")";
				TextEditor.SelectedText = selectedText3;
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "AlarmStyle")
			{
				string selectedText4 = string.Format("'报警消息样式\r\n\t'标题字体\r\n\tcall CP.SetProperty(\"{0}\", \"HeaderFontFamily\", \"思源黑体\")\r\n\t'标题加粗\r\n\tcall CP.SetProperty(\"{0}\", \"HeaderIsBlod\", \"false\")\r\n\t'标题下划线\r\n\tcall CP.SetProperty(\"{0}\", \"HeaderTextDecorations\", \"false\")\r\n\t'标题字号\r\n\tcall CP.SetProperty(\"{0}\", \"HeaderFontSize\", \"14\")\r\n\t'标题颜色\r\n\tcall CP.SetProperty(\"{0}\", \"HeaderForeground\", \"White\")\r\n\t'报警项填充颜色\r\n\tcall CP.SetProperty(\"{0}\", \"ItemBackground\", \"#0f2151\")", ElementName);
				TextEditor.SelectedText = selectedText4;
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "FlowPipeStyle")
			{
				string selectedText5 = string.Format("'管道样式\r\n\t'管道颜色\r\n\tcall CP.SetProperty(\"{0}\", \"Fill\", \"#D7D7D7\")\r\n\t'流动线段颜色\r\n\tcall CP.SetProperty(\"{0}\", \"LineStroke\", \"#AAAAAA\")", ElementName);
				TextEditor.SelectedText = selectedText5;
			}
			else if (argCurrentSSRTreeItem.UniqueSign == "TankStyle")
			{
				string selectedText6 = string.Format("'矩形填充样式\r\n\t'背景\r\n\tcall CP.SetProperty(\"{0}\", \"Fill\", \"#D5E5F4\")\r\n\t'填充颜色\r\n\tcall CP.SetProperty(\"{0}\", \"LiquidFill\", \"#16DAEA\")", ElementName);
				TextEditor.SelectedText = selectedText6;
			}
			else
			{
				if (TypeFlag != 2)
				{
					return;
				}
				if (argCurrentSSRTreeItem.ItemType == ItemType.SetViewProperty && argCurrentSSRTreeItem.UniqueSign != "SetViewProperty")
				{
					ControlPropertyClass controlPropertyClass = ControlPropertySetList.SingleOrDefault((ControlPropertyClass l) => l.Property == argCurrentSSRTreeItem.UniqueSign);
					if (controlPropertyClass != null)
					{
						SetControlProperty(controlPropertyClass.Property, controlPropertyClass.Parameter);
					}
				}
				else if (argCurrentSSRTreeItem.ItemType == ItemType.GetViewProperty && argCurrentSSRTreeItem.UniqueSign != "GetViewProperty")
				{
					ControlPropertyClass controlPropertyClass2 = ControlPropertyGetList.SingleOrDefault((ControlPropertyClass l) => l.Property == argCurrentSSRTreeItem.UniqueSign);
					if (controlPropertyClass2 != null)
					{
						GetControlProperty(controlPropertyClass2.Type, controlPropertyClass2.Property);
					}
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("SetConfiguration(" + argCurrentSSRTreeItem?.ToString() + ")切换选择节点时弹出不同配置出现错误", exception);
		}
	}

	public void SaveAndCloseWindow()
	{
		try
		{
			if (TextEditor != null)
			{
				if (string.IsNullOrWhiteSpace(ScriptName))
				{
					SYCMessageBox.Show("请输入脚本名称！");
					return;
				}
				if (TriggerTypeItem == null)
				{
					SYCMessageBox.Show("请选择触发类型！");
					return;
				}
				if (TypeFlag == 1)
				{
					_ = NodeId;
					using BaseDbContext baseDbContext = new BaseDbContext();
					if (ScriptName != OldScriptName)
					{
						if (baseDbContext.scmsTree.FirstOrDefault((scmsTree p) => p.nodeName == ScriptName && p.nodeType == "script") != null)
						{
							SYCMessageBox.Show($"脚本名称{ScriptName}已存在，请重新输入！");
							return;
						}
						scmsTree scmsTree2 = baseDbContext.scmsTree.FirstOrDefault((scmsTree p) => p.nodeId == NodeId);
						if (scmsTree2 != null)
						{
							scmsTree2.nodeName = ScriptName;
							baseDbContext.SaveChanges();
						}
					}
					if (TriggerTypeFlag == OldTriggerTypeFlag)
					{
						if (TriggerTypeItem == TriggerTypeList[0])
						{
							scmsScriptStart scmsScriptStart2 = baseDbContext.scmsScriptStart.SingleOrDefault((scmsScriptStart l) => l.sId == NodeId);
							if (scmsScriptStart2 == null)
							{
								baseDbContext.scmsScriptStart.Add(new scmsScriptStart
								{
									sId = NodeId,
									Script = TextEditor.Text,
									SortNo = 1
								});
							}
							else
							{
								scmsScriptStart2.Script = TextEditor.Text;
							}
						}
						else if (TriggerTypeItem == TriggerTypeList[1])
						{
							scmsScriptEnd scmsScriptEnd2 = baseDbContext.scmsScriptEnd.SingleOrDefault((scmsScriptEnd l) => l.eId == NodeId);
							if (scmsScriptEnd2 == null)
							{
								baseDbContext.scmsScriptEnd.Add(new scmsScriptEnd
								{
									eId = NodeId,
									Script = TextEditor.Text,
									SortNo = 1
								});
							}
							else
							{
								scmsScriptEnd2.Script = TextEditor.Text;
							}
						}
						else if (TriggerTypeItem == TriggerTypeList[2])
						{
							long result = 0L;
							if (!long.TryParse(PeriodTime, out result))
							{
								SYCMessageBox.Show("请输入定周期执行脚本的执行间隔！");
								return;
							}
							if (result < 100)
							{
								SYCMessageBox.Show("定周期执行脚本的执行间隔最小为100ms！");
								return;
							}
							if (result >= long.MaxValue)
							{
								SYCMessageBox.Show("定周期执行脚本的执行间隔最大为" + long.MaxValue + "ms！");
								return;
							}
							scmsScriptPeriodic scmsScriptPeriodic2 = baseDbContext.scmsScriptPeriodic.SingleOrDefault((scmsScriptPeriodic l) => l.pId == NodeId);
							if (scmsScriptPeriodic2 == null)
							{
								baseDbContext.scmsScriptPeriodic.Add(new scmsScriptPeriodic
								{
									pId = NodeId,
									Script = TextEditor.Text,
									SortNo = 1,
									pPeriod = result
								});
							}
							else
							{
								scmsScriptPeriodic2.Script = TextEditor.Text;
								scmsScriptPeriodic2.pPeriod = result;
							}
						}
						else if (TriggerTypeItem == TriggerTypeList[3])
						{
							if (string.IsNullOrWhiteSpace(VariableNames))
							{
								SYCMessageBox.Show("请选择数据变化时脚本的变量！");
								return;
							}
							scmsScriptDataChange scmsScriptDataChange2 = baseDbContext.scmsScriptDataChange.SingleOrDefault((scmsScriptDataChange l) => l.dId == NodeId);
							if (scmsScriptDataChange2 == null)
							{
								baseDbContext.scmsScriptDataChange.Add(new scmsScriptDataChange
								{
									dId = NodeId,
									Script = TextEditor.Text,
									SortNo = 1
								});
							}
							else
							{
								scmsScriptDataChange2.Script = TextEditor.Text;
								IQueryable<scmsScriptDCVariable> entities = baseDbContext.scmsScriptDCVariable.Where((scmsScriptDCVariable l) => l.dId == NodeId);
								baseDbContext.scmsScriptDCVariable.RemoveRange(entities);
							}
							string[] array = VariableNames.Split('；');
							List<scmsScriptDCVariable> list = new List<scmsScriptDCVariable>();
							string[] array2 = array;
							foreach (string variableName in array2)
							{
								list.Add(new scmsScriptDCVariable
								{
									Id = Guid.NewGuid(),
									dId = NodeId,
									VariableName = variableName
								});
							}
							baseDbContext.scmsScriptDCVariable.AddRange(list);
						}
					}
					else
					{
						if (OldTriggerTypeFlag == 0)
						{
							scmsScriptStart scmsScriptStart3 = baseDbContext.scmsScriptStart.SingleOrDefault((scmsScriptStart l) => l.sId == NodeId);
							if (scmsScriptStart3 != null)
							{
								baseDbContext.scmsScriptStart.Remove(scmsScriptStart3);
							}
						}
						else if (OldTriggerTypeFlag == 1)
						{
							scmsScriptEnd scmsScriptEnd3 = baseDbContext.scmsScriptEnd.SingleOrDefault((scmsScriptEnd l) => l.eId == NodeId);
							if (scmsScriptEnd3 != null)
							{
								baseDbContext.scmsScriptEnd.Remove(scmsScriptEnd3);
							}
						}
						else if (OldTriggerTypeFlag == 2)
						{
							scmsScriptPeriodic scmsScriptPeriodic3 = baseDbContext.scmsScriptPeriodic.SingleOrDefault((scmsScriptPeriodic l) => l.pId == NodeId);
							if (scmsScriptPeriodic3 != null)
							{
								baseDbContext.scmsScriptPeriodic.Remove(scmsScriptPeriodic3);
							}
						}
						else if (OldTriggerTypeFlag == 3)
						{
							scmsScriptDataChange scmsScriptDataChange3 = baseDbContext.scmsScriptDataChange.SingleOrDefault((scmsScriptDataChange l) => l.dId == NodeId);
							if (scmsScriptDataChange3 != null)
							{
								baseDbContext.scmsScriptDataChange.Remove(scmsScriptDataChange3);
								List<scmsScriptDCVariable> list2 = baseDbContext.scmsScriptDCVariable.Where((scmsScriptDCVariable l) => l.dId == NodeId).ToList();
								if (list2.Count > 0)
								{
									baseDbContext.scmsScriptDCVariable.RemoveRange(list2);
								}
							}
						}
						if (TriggerTypeFlag == 0)
						{
							baseDbContext.scmsScriptStart.Add(new scmsScriptStart
							{
								sId = NodeId,
								Script = TextEditor.Text,
								SortNo = 1
							});
						}
						else if (TriggerTypeFlag == 1)
						{
							baseDbContext.scmsScriptEnd.Add(new scmsScriptEnd
							{
								eId = NodeId,
								Script = TextEditor.Text,
								SortNo = 1
							});
						}
						else if (TriggerTypeFlag == 2)
						{
							long result2 = 0L;
							if (!long.TryParse(PeriodTime, out result2))
							{
								SYCMessageBox.Show("请输入定周期执行脚本的执行间隔！");
								return;
							}
							if (result2 < 100)
							{
								SYCMessageBox.Show("定周期执行脚本的执行间隔最小为100ms！");
								return;
							}
							if (result2 >= long.MaxValue)
							{
								SYCMessageBox.Show("定周期执行脚本的执行间隔最大为" + long.MaxValue + "ms！");
								return;
							}
							baseDbContext.scmsScriptPeriodic.Add(new scmsScriptPeriodic
							{
								pId = NodeId,
								Script = TextEditor.Text,
								SortNo = 1,
								pPeriod = result2
							});
						}
						else if (TriggerTypeFlag == 3)
						{
							if (string.IsNullOrWhiteSpace(VariableNames))
							{
								SYCMessageBox.Show("请选择数据变化时脚本的变量！");
								return;
							}
							baseDbContext.scmsScriptDataChange.Add(new scmsScriptDataChange
							{
								dId = NodeId,
								Script = TextEditor.Text,
								SortNo = 1
							});
							string[] array3 = VariableNames.Split('；');
							List<scmsScriptDCVariable> list3 = new List<scmsScriptDCVariable>();
							string[] array2 = array3;
							foreach (string variableName2 in array2)
							{
								list3.Add(new scmsScriptDCVariable
								{
									Id = Guid.NewGuid(),
									dId = NodeId,
									VariableName = variableName2
								});
							}
							baseDbContext.scmsScriptDCVariable.AddRange(list3);
						}
					}
					baseDbContext.SaveChanges();
				}
				else
				{
					if (CheckCanResetScriptNameFunc != null && !CheckCanResetScriptNameFunc(ScriptName))
					{
						SYCMessageBox.Show($"脚本名称{ScriptName}已存在，请重新输入！");
						return;
					}
					if (EventType == 7)
					{
						long result3 = 0L;
						if (!long.TryParse(PeriodTime, out result3))
						{
							SYCMessageBox.Show("请输入定周期执行脚本的执行间隔！");
							return;
						}
						if (result3 < 500)
						{
							SYCMessageBox.Show("定周期执行脚本的执行间隔最小为500ms！");
							return;
						}
						if (result3 >= long.MaxValue)
						{
							SYCMessageBox.Show("定周期执行脚本的执行间隔最大为" + long.MaxValue + "ms！");
							return;
						}
					}
				}
				EditorText = TextEditor.Text;
			}
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error("SaveAndCloseWindow()保存脚本信息失败", exception);
			SYCMessageBox.Show("保存失败！");
		}
	}

	public void Search()
	{
		OnSearchText(SearchText);
	}

	public void UpSearch()
	{
		OnSearchText(SearchText, argIsDown: false);
	}

	public void DownSearch()
	{
		OnSearchText(SearchText);
	}

	public void CheckVBS()
	{
		if (TextEditor != null)
		{
			string text = TextEditor.Text;
			ScriptError argScriptError = null;
			try
			{
				List<string> tagName = GetTagName();
				string pattern = "DA.Read[(][\\s]*?\\\"[\\S]+\\\"";
				foreach (Match item in Regex.Matches(text, pattern))
				{
					DocumentLine lineByOffset = TextEditor.Document.GetLineByOffset(item.Index);
					if (!TextEditor.Document.GetText(lineByOffset.Offset, lineByOffset.Length).Trim().StartsWith("'"))
					{
						pattern = "DA.Read[(][\\s]*?";
						string input = Regex.Replace(item.Value, pattern, "");
						pattern = "\\\"";
						input = Regex.Replace(input, pattern, "");
						if (!tagName.Contains(input))
						{
							argScriptError = new ScriptError
							{
								Description = $"【{input}】变量名不存在",
								Line = lineByOffset.LineNumber
							};
							throw new Exception();
						}
					}
				}
				pattern = "call[\\s]+DA.Write[(][\\s]*?\\\"[\\S]+\\\"";
				foreach (Match item2 in Regex.Matches(text, pattern))
				{
					DocumentLine lineByOffset2 = TextEditor.Document.GetLineByOffset(item2.Index);
					if (!TextEditor.Document.GetText(lineByOffset2.Offset, lineByOffset2.Length).TrimStart().StartsWith("'"))
					{
						pattern = "call[\\s]+DA.Write[(][\\s]*?\\\"";
						string input2 = Regex.Replace(item2.Value, pattern, "");
						pattern = "\\\"";
						input2 = Regex.Replace(input2, pattern, "");
						if (!tagName.Contains(input2))
						{
							argScriptError = new ScriptError
							{
								Description = $"【{input2}】变量名不存在",
								Line = lineByOffset2.LineNumber
							};
							throw new Exception();
						}
					}
				}
				pattern = "call[\\s]+CP.SetProperty[(][\\s]*?\\\"[\\S]+?\\\"";
				foreach (Match item3 in Regex.Matches(text, pattern))
				{
					DocumentLine lineByOffset3 = TextEditor.Document.GetLineByOffset(item3.Index);
					if (!TextEditor.Document.GetText(lineByOffset3.Offset, lineByOffset3.Length).Trim().StartsWith("'"))
					{
						pattern = "call[\\s]+CP.SetProperty[(][\\s]*?\\\"";
						string input3 = Regex.Replace(item3.Value, pattern, "");
						pattern = "\\\"";
						input3 = Regex.Replace(input3, pattern, "");
						if (!ElementNameList.Contains(input3))
						{
							argScriptError = new ScriptError
							{
								Description = $"【{input3}】控件名不存在",
								Line = lineByOffset3.LineNumber
							};
							throw new Exception();
						}
					}
				}
				pattern = "CP.GetProperty[(][\\s]*?\\\"[\\S]+?\\\"";
				foreach (Match item4 in Regex.Matches(text, pattern))
				{
					DocumentLine lineByOffset4 = TextEditor.Document.GetLineByOffset(item4.Index);
					if (!TextEditor.Document.GetText(lineByOffset4.Offset, lineByOffset4.Length).Trim().StartsWith("'"))
					{
						pattern = "CP.GetProperty[(][\\s]*?\\\"";
						string input4 = Regex.Replace(item4.Value, pattern, "");
						pattern = "\\\"";
						input4 = Regex.Replace(input4, pattern, "");
						if (!ElementNameList.Contains(input4))
						{
							argScriptError = new ScriptError
							{
								Description = $"【{input4}】控件名不存在",
								Line = lineByOffset4.LineNumber
							};
							throw new Exception();
						}
					}
				}
				pattern = "PR.GetCell[(][\\s]*?\\\"[\\S]+?\\\"";
				foreach (Match item5 in Regex.Matches(text, pattern))
				{
					DocumentLine lineByOffset5 = TextEditor.Document.GetLineByOffset(item5.Index);
					if (!TextEditor.Document.GetText(lineByOffset5.Offset, lineByOffset5.Length).Trim().StartsWith("'"))
					{
						pattern = "PR.GetCell[(][\\s]*?\\\"";
						string input5 = Regex.Replace(item5.Value, pattern, "");
						pattern = "\\\"";
						input5 = Regex.Replace(input5, pattern, "");
						if (!ElementNameList.Contains(input5))
						{
							argScriptError = new ScriptError
							{
								Description = $"【{input5}】控件名不存在",
								Line = lineByOffset5.LineNumber
							};
							throw new Exception();
						}
					}
				}
				pattern = "call[\\s]+PR.Refresh[(][\\s]*?\\\"[\\S]+?\\\"";
				foreach (Match item6 in Regex.Matches(text, pattern))
				{
					DocumentLine lineByOffset6 = TextEditor.Document.GetLineByOffset(item6.Index);
					if (!TextEditor.Document.GetText(lineByOffset6.Offset, lineByOffset6.Length).Trim().StartsWith("'"))
					{
						pattern = "call[\\s]+PR.Refresh[(][\\s]*?\\\"";
						string input6 = Regex.Replace(item6.Value, pattern, "");
						pattern = "\\\"";
						input6 = Regex.Replace(input6, pattern, "");
						if (!ElementNameList.Contains(input6))
						{
							argScriptError = new ScriptError
							{
								Description = $"【{input6}】控件名不存在",
								Line = lineByOffset6.LineNumber
							};
							throw new Exception();
						}
					}
				}
				pattern = "call[\\s]+CP.SetMove[(][\\s]*?\\\"[\\S]+?\\\"";
				foreach (Match item7 in Regex.Matches(text, pattern))
				{
					pattern = "call[\\s]+CP.SetMove[(][\\s]*?\\\"";
					string input7 = Regex.Replace(item7.Value, pattern, "");
					pattern = "\\\"";
					input7 = Regex.Replace(input7, pattern, "");
					if (!ElementNameList.Contains(input7))
					{
						DocumentLine lineByOffset7 = TextEditor.Document.GetLineByOffset(item7.Index);
						argScriptError = new ScriptError
						{
							Description = $"【{input7}】控件名不存在",
							Line = lineByOffset7.LineNumber
						};
						throw new Exception();
					}
				}
				pattern = "DA.Read[(][\\s]*?\\\"[\\S]+\\\"[\\s]*?[)]";
				text = Regex.Replace(text, pattern, " 1 ");
				pattern = "call[\\s]+DA.Write[(][\\s]*?\\\"[\\S]+\\\"[\\s]*?,[\\s]*?[\\S]+[\\s]*?[)]";
				text = Regex.Replace(text, pattern, " ");
				pattern = "call[\\s]+CP.SetProperty[(][\\s]*?\\\"[\\S]+?\\\"[\\s]*?,[\\s]*?\\\"[\\S]+?\\\"[\\s]*?,[\\s]*?[\\S]+?[\\s]*?[)]";
				text = Regex.Replace(text, pattern, " ");
				pattern = "CP.GetProperty[(][\\s]*?\\\"[\\S]+?\\\"[\\s]*?,[\\s]*?\\\"[\\S]+?\\\"[\\s]*?[)]";
				text = Regex.Replace(text, pattern, " 1 ");
				pattern = "call[\\s]+FS.Download[(][\\s]*?[\\S]+[\\s]*?[)]";
				text = Regex.Replace(text, pattern, " ");
				pattern = "call[\\s]+CP.SetMove[(][\\s]*?\\\"[\\S]+?\\\"[\\s]*?,[\\s]*?[\\S]+?[\\s]*?,[\\s]*?[\\S]+?[\\s]*?,[\\s]*?[\\S]+?[\\s]*?,[\\s]*?[\\S]+?[\\s]*?[)]";
				text = Regex.Replace(text, pattern, " ");
				text = text.Replace("PR.GetSelectCellReportName()", " \"\" ");
				text = text.Replace("PR.GetSelectCellRow()", " \"\" ");
				text = text.Replace("PR.GetSelectCellColumn()", " \"\" ");
				text = text.Replace("PR.GetSelectCellValue()", " \"\" ");
				pattern = "PR.GetCell[(][\\s]*?\\\"[\\S]+?\\\"[\\s]*?,[\\s]*?\\\"[\\S]+?\\\"[\\s]*?,[\\s]*?\\\"[\\S]+?\\\"[\\s]*?[)]";
				text = Regex.Replace(text, pattern, " \"\" ");
				pattern = "call[\\s]+PR.Refresh[(][\\s]*?\\\"[\\S]+?\\\"[\\s]*?[)]";
				text = Regex.Replace(text, pattern, "  ");
				if (!VBSScript.RunVBSScript(text, ref argScriptError))
				{
					throw new Exception("VBS Error");
				}
			}
			catch (Exception ex)
			{
				if (argScriptError != null)
				{
					DocumentLine lineByNumber = TextEditor.Document.GetLineByNumber(argScriptError.Line);
					string text2 = TextEditor.Document.GetText(lineByNumber.Offset, lineByNumber.Length);
					SYCMessageBox.Show($"语法校验不通过！\r\n\r\n错误描述：{argScriptError.Description}\r\n错误行：{argScriptError.Line}\r\n错误脚本：{text2}");
				}
				else
				{
					SYCMessageBox.Show("语法校验不通过！\r\n异常信息：" + ex.Message);
				}
				return;
			}
		}
		SYCMessageBox.Show("语法校验通过！");
	}

	private void InitScriptInfo()
	{
		if (TextEditor == null)
		{
			return;
		}
		_ = NodeId;
		if (!(NodeId != Guid.Empty))
		{
			return;
		}
		using BaseDbContext baseDbContext = new BaseDbContext();
		string text = "'程序入口\r\nfunction program()\r\n\r\n\r\nend function";
		scmsTree scmsTree2 = baseDbContext.scmsTree.SingleOrDefault((scmsTree l) => l.nodeId == NodeId);
		if (scmsTree2 != null)
		{
			string oldScriptName = (ScriptName = scmsTree2.nodeName);
			OldScriptName = oldScriptName;
			scmsScriptStart scmsScriptStart2 = baseDbContext.scmsScriptStart.SingleOrDefault((scmsScriptStart l) => l.sId == NodeId);
			if (scmsScriptStart2 != null)
			{
				OldTriggerTypeFlag = 0;
				TriggerTypeItem = TriggerTypeList[0];
				text = scmsScriptStart2.Script;
			}
			else
			{
				scmsScriptEnd scmsScriptEnd2 = baseDbContext.scmsScriptEnd.SingleOrDefault((scmsScriptEnd l) => l.eId == NodeId);
				if (scmsScriptEnd2 != null)
				{
					OldTriggerTypeFlag = 1;
					TriggerTypeItem = TriggerTypeList[1];
					text = scmsScriptEnd2.Script;
				}
				else
				{
					scmsScriptPeriodic scmsScriptPeriodic2 = baseDbContext.scmsScriptPeriodic.SingleOrDefault((scmsScriptPeriodic l) => l.pId == NodeId);
					if (scmsScriptPeriodic2 != null)
					{
						OldTriggerTypeFlag = 2;
						TriggerTypeItem = TriggerTypeList[2];
						PeriodTime = scmsScriptPeriodic2.pPeriod.ToString();
						text = scmsScriptPeriodic2.Script;
					}
					else
					{
						scmsScriptDataChange scmsScriptDataChange2 = baseDbContext.scmsScriptDataChange.SingleOrDefault((scmsScriptDataChange l) => l.dId == NodeId);
						if (scmsScriptDataChange2 != null)
						{
							OldTriggerTypeFlag = 3;
							TriggerTypeItem = TriggerTypeList[3];
							text = scmsScriptDataChange2.Script;
							List<scmsScriptDCVariable> list = baseDbContext.scmsScriptDCVariable.Where((scmsScriptDCVariable l) => l.dId == NodeId).ToList();
							if (list.Count > 0)
							{
								foreach (scmsScriptDCVariable item in list)
								{
									VariableNames = VariableNames + item.VariableName + "；";
								}
								VariableNames = VariableNames.Substring(0, VariableNames.Length - 1);
							}
						}
					}
				}
			}
			TextEditor.Text = text;
		}
		else
		{
			ScriptName = GetNewScriptName();
			OldTriggerTypeFlag = 0;
			TriggerTypeItem = TriggerTypeList[0];
			TextEditor.Text = text;
		}
	}

	private void InitScriptInfo_Event()
	{
		if (TextEditor != null)
		{
			string text = "'程序入口\r\nfunction program()\r\n\r\n\r\nend function";
			InitTriggerType_Event();
			if (!IsNewScript)
			{
				string oldScriptName = (ScriptName = EventScriptInfo.ScriptName);
				OldScriptName = oldScriptName;
				TextEditor.Text = EventScriptInfo.Script;
				PeriodTime = EventScriptInfo.Period.ToString();
			}
			else
			{
				ScriptName = GetNewScriptName();
				TextEditor.Text = text;
			}
		}
	}

	private void InitTriggerType_Event()
	{
		if (EventType != 0)
		{
			OldTriggerTypeFlag = EventType - 1;
			if (EventType < 6)
			{
				TriggerTypeItem = TriggerTypeList[EventType - 1];
			}
			else
			{
				TriggerTypeItem = TriggerTypeList[EventType - 6];
			}
		}
	}

	private void InitSSRTree()
	{
		ObservableCollection<SSRTreeItem> observableCollection = new ObservableCollection<SSRTreeItem>
		{
			new SSRTreeItem
			{
				Name = "变量引用",
				BI = "/Image/ScriptManage/VariableReference.png",
				ItemType = ItemType.VariableReference,
				UniqueSign = "VariableReference",
				Childern = new ObservableCollection<SSRTreeItem>
				{
					new SSRTreeItem
					{
						Name = "数据读取",
						BI = "/Image/ScriptManage/DataRead.png",
						ItemType = ItemType.VariableReference,
						UniqueSign = "DataRead"
					},
					new SSRTreeItem
					{
						Name = "数据写入",
						BI = "/Image/ScriptManage/DataWrite.png",
						ItemType = ItemType.VariableReference,
						UniqueSign = "DataWrite"
					}
				}
			},
			new SSRTreeItem
			{
				Name = "数据库引用",
				BI = "/Image/ScriptManage/DatabaseReference.png",
				ItemType = ItemType.DataBase,
				UniqueSign = "DatabaseReference",
				Childern = new ObservableCollection<SSRTreeItem>
				{
					new SSRTreeItem
					{
						Name = "Sqlite连接",
						BI = "/Image/ScriptManage/Sqlite.png",
						ItemType = ItemType.DataBase,
						UniqueSign = "Sqlite"
					},
					new SSRTreeItem
					{
						Name = "MySql连接",
						BI = "/Image/ScriptManage/MySql.png",
						ItemType = ItemType.DataBase,
						UniqueSign = "MySql"
					}
				}
			}
		};
		if (TypeFlag == 2)
		{
			InitControlPropertySetList();
			ObservableCollection<SSRTreeItem> observableCollection2 = new ObservableCollection<SSRTreeItem>();
			foreach (ControlPropertyClass controlPropertySet in ControlPropertySetList)
			{
				observableCollection2.Add(new SSRTreeItem
				{
					Name = controlPropertySet.Name,
					BI = "/Image/ScriptManage/" + controlPropertySet.Pic,
					ItemType = ItemType.SetViewProperty,
					UniqueSign = controlPropertySet.Property,
					Childern = new ObservableCollection<SSRTreeItem>()
				});
			}
			if (observableCollection2.Count > 0)
			{
				observableCollection.Add(new SSRTreeItem
				{
					Name = "控件属性设置",
					BI = "/Image/ScriptManage/SetViewProperty.png",
					ItemType = ItemType.SetViewProperty,
					UniqueSign = "SetViewProperty",
					Childern = observableCollection2
				});
			}
			InitControlPropertyGetList();
			ObservableCollection<SSRTreeItem> observableCollection3 = new ObservableCollection<SSRTreeItem>();
			foreach (ControlPropertyClass controlPropertyGet in ControlPropertyGetList)
			{
				observableCollection3.Add(new SSRTreeItem
				{
					Name = controlPropertyGet.Name,
					BI = "/Image/ScriptManage/" + controlPropertyGet.Pic,
					ItemType = ItemType.GetViewProperty,
					UniqueSign = controlPropertyGet.Property,
					Childern = new ObservableCollection<SSRTreeItem>()
				});
			}
			if (observableCollection3.Count > 0)
			{
				observableCollection.Add(new SSRTreeItem
				{
					Name = "控件属性获取",
					BI = "/Image/ScriptManage/GetViewProperty.png",
					ItemType = ItemType.GetViewProperty,
					UniqueSign = "GetViewProperty",
					Childern = observableCollection3
				});
			}
			InitControlActionList();
			ObservableCollection<SSRTreeItem> observableCollection4 = new ObservableCollection<SSRTreeItem>();
			foreach (ControlPropertyClass controlAction in ControlActionList)
			{
				observableCollection4.Add(new SSRTreeItem
				{
					Name = controlAction.Name,
					BI = "/Image/ScriptManage/" + controlAction.Pic,
					ItemType = ItemType.ViewAction,
					UniqueSign = controlAction.Property,
					Childern = new ObservableCollection<SSRTreeItem>()
				});
			}
			if (observableCollection4.Count > 0)
			{
				observableCollection.Add(new SSRTreeItem
				{
					Name = "控件动作执行",
					BI = "/Image/ScriptManage/ViewAction.png",
					ItemType = ItemType.ViewAction,
					UniqueSign = "ViewAction",
					Childern = observableCollection4
				});
			}
		}
		ObservableCollection<SSRTreeItem> observableCollection5 = new ObservableCollection<SSRTreeItem>();
		observableCollection5.Add(new SSRTreeItem
		{
			Name = "配方下发",
			BI = "/Image/ScriptManage/Formula.png",
			ItemType = ItemType.Function,
			UniqueSign = "Formula",
			Childern = new ObservableCollection<SSRTreeItem>()
		});
		if (observableCollection5.Count > 0)
		{
			observableCollection.Add(new SSRTreeItem
			{
				Name = "系统功能",
				BI = "/Image/ScriptManage/Function.png",
				ItemType = ItemType.Function,
				UniqueSign = "Function",
				Childern = observableCollection5
			});
		}
		SSRTreeList = observableCollection;
	}

	private void InitControlPropertySetList()
	{
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "线宽",
			Type = "Line",
			Pic = "LineWidth.png",
			Property = "StrokeThickness",
			Parameter = "5"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "是否为实线",
			Type = "Line",
			Pic = "SolidLine.png",
			Property = "IsSolidLine",
			Parameter = "true"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "边框颜色",
			Type = "Rectangle",
			Pic = "BorderColor.png",
			Property = "Stroke",
			Parameter = "#FF2C628B"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "填充颜色",
			Type = "Rectangle",
			Pic = "FillColor.png",
			Property = "Fill",
			Parameter = "Black"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "透明度",
			Type = "Rectangle",
			Pic = "Opacity.png",
			Property = "Opacity",
			Parameter = "0.5"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "相对路径",
			Type = "StaticImage",
			Pic = "RelativePath.png",
			Property = "Source",
			Parameter = "./development/imgs/test.view/edit.jpg"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "绝对路径",
			Type = "StaticImage",
			Pic = "AbsolutePath.png",
			Property = "Source2",
			Parameter = "D:/Image/working.gif"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "文本",
			Type = "StaticTextBlock",
			Pic = "Text.png",
			Property = "Text",
			Parameter = "点击"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "字体",
			Type = "StaticTextBlock",
			Pic = "Font.png",
			Property = "FontFamily",
			Parameter = "宋体"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "加粗",
			Type = "StaticTextBlock",
			Pic = "Bold.png",
			Property = "IsBlod",
			Parameter = "true"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "下划线",
			Type = "StaticTextBlock",
			Pic = "TextDecorations.png",
			Property = "TextDecorations",
			Parameter = "true"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "字号",
			Type = "StaticTextBlock",
			Pic = "FontSize.png",
			Property = "FontSize",
			Parameter = "22"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "字体颜色",
			Type = "StaticTextBlock",
			Pic = "Foreground.png",
			Property = "Foreground",
			Parameter = "Red"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "圆角",
			Type = "CornerButton",
			Pic = "Corner.png",
			Property = "CornerRadius",
			Parameter = "8"
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "报警消息样式",
			Type = "Alarm",
			Pic = "Alarm.png",
			Property = "AlarmStyle",
			Parameter = ""
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "管道样式",
			Type = "FlowPipe",
			Pic = "FlowPipe.png",
			Property = "FlowPipeStyle",
			Parameter = ""
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "矩形填充样式",
			Type = "Tank",
			Pic = "Tank.png",
			Property = "TankStyle",
			Parameter = ""
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "控件移动",
			Type = "Move",
			Pic = "Move.png",
			Property = "Move",
			Parameter = ""
		});
		ControlPropertySetList.Add(new ControlPropertyClass
		{
			Name = "是否可用",
			Type = "MatrixGrid",
			Pic = "IsEnabled.png",
			Property = "IsEnabled",
			Parameter = "true"
		});
	}

	private void InitControlPropertyGetList()
	{
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "下拉框值",
			Type = "ComboBox",
			Pic = "Combox.png",
			Property = "SelectedValue"
		});
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "时间选择器值",
			Type = "AssociateDateTimePicker",
			Pic = "DateTime.png",
			Property = "DateTime"
		});
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "文本输入值",
			Type = "TextImport",
			Pic = "InputText.png",
			Property = "InputText"
		});
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "选中报表名",
			Type = "ParameterReport",
			Pic = "SelectReportName.png",
			Property = "ReportName"
		});
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "选中行号",
			Type = "ParameterReport",
			Pic = "SelectRow.png",
			Property = "Row"
		});
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "选中列号",
			Type = "ParameterReport",
			Pic = "SelectColumn.png",
			Property = "Column"
		});
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "报表选中值",
			Type = "ParameterReport",
			Pic = "SelectReportValue.png",
			Property = "SelectValue"
		});
		ControlPropertyGetList.Add(new ControlPropertyClass
		{
			Name = "报表指定值",
			Type = "ParameterReport",
			Pic = "GetReportValue.png",
			Property = "GetValue"
		});
	}

	private void InitControlActionList()
	{
		ControlActionList.Add(new ControlPropertyClass
		{
			Name = "更新报表",
			Type = "ParameterReport",
			Pic = "RefreshReport.png",
			Property = "Refresh"
		});
	}

	private string GetNewScriptName()
	{
		try
		{
			if (TypeFlag == 1)
			{
				using (BaseDbContext baseDbContext = new BaseDbContext())
				{
					string defaultName = "脚本";
					int num = 1;
					Regex regex = new Regex("^" + defaultName + "[0-9]+$");
					scmsTree scmsTree2 = (from p in baseDbContext.scmsTree.Where((scmsTree p) => p.nodeName.StartsWith(defaultName)).ToList()
						where regex.IsMatch(p.nodeName)
						orderby int.Parse(p.nodeName.Replace(defaultName, string.Empty)) descending
						select p).FirstOrDefault();
					if (scmsTree2 != null)
					{
						num += int.Parse(scmsTree2.nodeName.Replace(defaultName, string.Empty));
						return $"{defaultName}{num}";
					}
					return $"{defaultName}{num}";
				}
			}
			if (CheckCanResetScriptNameFunc != null)
			{
				string arg = "脚本";
				int num2;
				for (num2 = 1; !CheckCanResetScriptNameFunc($"{arg}{num2}"); num2++)
				{
				}
				return $"{arg}{num2}";
			}
			return string.Empty;
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取脚本默认命名失败：", exception);
			return string.Empty;
		}
	}

	private List<string> GetTagName()
	{
		using (new BaseDbContext())
		{
			return new List<string>();
		}
	}

	private List<string> GetElementNameList(List<ElementItem> argElementList)
	{
		return argElementList.Select((ElementItem l) => l.EleName).ToList();
	}

	private void JudgeVisibility()
	{
		if (TriggerTypeItem == TriggerTypeList[0])
		{
			TriggerTypeFlag = 0;
			PeriodTimeVisibility = Visibility.Collapsed;
			SelectVariableVisibility = Visibility.Collapsed;
		}
		else if (TriggerTypeItem == TriggerTypeList[1])
		{
			TriggerTypeFlag = 1;
			PeriodTimeVisibility = Visibility.Collapsed;
			SelectVariableVisibility = Visibility.Collapsed;
		}
		else if (TriggerTypeItem == TriggerTypeList[2])
		{
			TriggerTypeFlag = 2;
			PeriodTimeVisibility = Visibility.Visible;
			SelectVariableVisibility = Visibility.Collapsed;
		}
		else if (TriggerTypeItem == TriggerTypeList[3])
		{
			TriggerTypeFlag = 3;
			PeriodTimeVisibility = Visibility.Collapsed;
			SelectVariableVisibility = Visibility.Visible;
		}
	}

	private void SetVariableReference(string argTxet)
	{
		CommonMultiVariableChoseViewModel commonMultiVariableChoseViewModel = new CommonMultiVariableChoseViewModel();
		if (WindowManager.ShowDialog(commonMultiVariableChoseViewModel) != true)
		{
			return;
		}
		string text = "";
		if (argTxet == "Write")
		{
			foreach (VariableDataItem variableSelectedItem in commonMultiVariableChoseViewModel.VariableSelectedItems)
			{
				text += $"call DA.Write(\"{variableSelectedItem.VariableName}\",0)\n";
			}
		}
		else
		{
			foreach (VariableDataItem variableSelectedItem2 in commonMultiVariableChoseViewModel.VariableSelectedItems)
			{
				text += $"DA.Read(\"{variableSelectedItem2.VariableName}\")\n";
			}
		}
		TextEditor.SelectedText = text;
	}

	private void SetSqliteReference()
	{
		ScriptDatabaseRefrenceViewModel scriptDatabaseRefrenceViewModel = new ScriptDatabaseRefrenceViewModel(1);
		if (WindowManager.ShowDialog(scriptDatabaseRefrenceViewModel) == true)
		{
			string filePath = scriptDatabaseRefrenceViewModel.FilePath;
			string selectedText = "'定义连接数据库变量\r\n\tDim Cnxn, strCnxn\r\n\tDim rs, strSQL\r\n\t'创建ADO连接数据库对象\r\n\tSet Cnxn = CreateObject(\"ADODB.Connection\")\r\n\t'数据库连接字符串\r\n\tstrCnxn = \"Provider=MSDASQL.1;Persist Security Info=False;Extended Properties=\"\"DSN=SQLite3 Datasource;Database=" + filePath + ";StepAPI=0;SyncPragma=NORMAL;NoTXN=0;Timeout=100000;ShortNames=0;LongNames=0;NoCreat=0;NoWCHAR=0;FKSupport=0;JournalMode=;OEMCP=0;LoadExt=;BigInt=0;JDConv=0;\"\"\"\r\n\t'打开数据库\r\n\tCnxn.Open strCnxn\r\n\t\r\n\t''创建接收查询结果的返回对象\r\n\t'Set rs = CreateObject(\"ADODB.Recordset\") \r\n\t''用户自定义查询语句\r\n\t'strSQL = \"select scmsusername from scmsuser\"\r\n\t''执行查询操作\r\n\t'Set rs = Cnxn.Execute(strSQL)\r\n\t''对返回结果进行操作\r\n\t'Dim res\r\n\t'If rs.BOF and rs.EOF Then \r\n\t'\tres = \"\"\r\n\t'else\r\n\t'\trs.MoveFirst\r\n\t'\tres = rs(\"scmsusername\")\r\n\t'End If \r\n\r\n\t'关闭清理数据库\r\n\tIf rs.State = adStateOpen then\r\n\t\trs.Close\r\n\tEnd If\r\n\tIf Cnxn.State = adStateOpen then\r\n\t\tCnxn.Close\r\n\tEnd If\r\n\tSet rs = Nothing\r\n\tSet Cnxn = Nothing\r\n";
			TextEditor.SelectedText = selectedText;
		}
	}

	private void SetMySqlReference()
	{
		ScriptDatabaseRefrenceViewModel scriptDatabaseRefrenceViewModel = new ScriptDatabaseRefrenceViewModel(2);
		if (WindowManager.ShowDialog(scriptDatabaseRefrenceViewModel) == true)
		{
			string server = scriptDatabaseRefrenceViewModel.Server;
			string user = scriptDatabaseRefrenceViewModel.User;
			string password = scriptDatabaseRefrenceViewModel.Password;
			string dataBase = scriptDatabaseRefrenceViewModel.DataBase;
			string selectedText = "'定义连接数据库变量\r\n\tDim Cnxn, strCnxn\r\n\tDim rs, strSQL\r\n\t'创建ADO连接数据库对象\r\n\tSet Cnxn = CreateObject(\"ADODB.Connection\")\r\n\t'数据库连接字符串\r\n\tstrCnxn = \"Provider=MSDASQL.1;Persist Security Info=True;Extended Properties=\"\"DSN=Mysql; SERVER=" + server + "; UID=" + user + "; PWD=" + password + "; DATABASE=" + dataBase + "; PORT=3306\"\"\"\r\n\t'打开数据库\r\n\tCnxn.Open strCnxn\r\n\t\r\n\t''创建接收查询结果的返回对象\r\n\t'Set rs = CreateObject(\"ADODB.Recordset\") \r\n\t''用户自定义查询语句\r\n\t'strSQL = \"select scmsusername from scmsuser\"\r\n\t''执行查询操作\r\n\t'Set rs = Cnxn.Execute(strSQL)\r\n\t''对返回结果进行操作\r\n\t'Dim res\r\n\t'If rs.BOF and rs.EOF Then \r\n\t'\tres = \"\"\r\n\t'else\r\n\t'\trs.MoveFirst\r\n\t'\tres = rs(\"scmsusername\")\r\n\t'End If \r\n\r\n\t'关闭清理数据库\r\n\tIf rs.State = adStateOpen then\r\n\t\trs.Close\r\n\tEnd If\r\n\tIf Cnxn.State = adStateOpen then\r\n\t\tCnxn.Close\r\n\tEnd If\r\n\tSet rs = Nothing\r\n\tSet Cnxn = Nothing\r\n";
			TextEditor.SelectedText = selectedText;
		}
	}

	private void SetControlProperty(string argProperty, string argParameter)
	{
		string empty = string.Empty;
		if (argProperty == "Move")
		{
			empty = "call CP.SetMove(\"" + ElementName + "\", 100, 200, 1, 1000)";
		}
		else
		{
			if (argProperty == "Source2")
			{
				argProperty = "Source";
			}
			empty = "call CP.SetProperty(\"" + ElementName + "\", \"" + argProperty + "\", \"" + argParameter + "\")";
		}
		TextEditor.SelectedText = empty;
	}

	private void GetControlProperty(string argType, string argProperty)
	{
		if (argProperty == "Source2")
		{
			argProperty = "Source";
		}
		string selectedText = string.Empty;
		if (argType == "ParameterReport")
		{
			switch (argProperty)
			{
			case "ReportName":
				selectedText = "PR.GetSelectCellReportName()";
				break;
			case "Row":
				selectedText = "PR.GetSelectCellRow()";
				break;
			case "Column":
				selectedText = "PR.GetSelectCellColumn()";
				break;
			case "SelectValue":
				selectedText = "PR.GetSelectCellValue()";
				break;
			}
		}
		else
		{
			selectedText = "CP.GetProperty(\"" + ElementName + "\", \"" + argProperty + "\")";
		}
		TextEditor.SelectedText = selectedText;
	}

	public void RefreshCommentSelectedText()
	{
		int selectionStart = TextEditor.SelectionStart;
		int offset = TextEditor.Document.GetLineByOffset(selectionStart).Offset;
		int offset2 = selectionStart + TextEditor.SelectionLength;
		DocumentLine lineByOffset = TextEditor.Document.GetLineByOffset(offset2);
		int offset3 = lineByOffset.Offset;
		TextEditor.SelectionStart = offset;
		TextEditor.SelectionLength = offset3 - offset + lineByOffset.Length;
		TextEditor.CaretOffset = offset3 + lineByOffset.Length;
	}
}
