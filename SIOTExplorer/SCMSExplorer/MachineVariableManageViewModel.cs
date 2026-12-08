using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ProtocalManagement;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer;

public class MachineVariableManageViewModel : AutoUCScreen, IHandle<UpdateTabPages>, IHandle
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid ArrayId;

	private DataGrid DataGrid;

	private readonly Guid _siotId;

	public string FileName;

	public static string MachineVariableMark { get; } = "UpdateMachineVariable";

	public MachineVariable CurrentDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentDataItem");
			}
		}
	}

	public ObservableCollection<MachineVariable> DataItems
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

	public MachineVariableManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, Guid ArrayId, Guid siotId, string fileName)
	{
		DataItems = new ObservableCollection<MachineVariable>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		this.ArrayId = ArrayId;
		argEventAggregator.Subscribe(this);
		_siotId = siotId;
		FileName = fileName;
		RefreshDataGridFromDB();
	}

	public void Handle(UpdateTabPages argMessage)
	{
		if (argMessage != null && argMessage.Mark == MachineVariableMark)
		{
			RefreshDataGridFromDB();
		}
	}

	private void RefreshDataGridFromDB()
	{
		DataItems.Clear();
		List<scmsVariable> list;
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			list = (from l in nodeDbContext.scmsVariable.AsNoTracking()
				where l.vArrayId == ArrayId
				orderby l.vAddTime
				select l).ToList();
			nodeDbContext.scmsPLC.AsNoTracking().ToList();
		}
		List<MachineVariable> machineVariables = MachineVariableHelper.GetMachineVariables(FileName);
		int i;
		for (i = 0; i < list.Count; i++)
		{
			MachineVariable machineVariable = new MachineVariable();
			machineVariable.GroupName = machineVariables?.FirstOrDefault((MachineVariable p) => p.Address == list[i].vAddress)?.GroupName ?? string.Empty;
			machineVariable.Number = i + 1;
			machineVariable.vId = list[i].vId;
			machineVariable.Name = list[i].vName;
			machineVariable.DataType = list[i].vDataType;
			machineVariable.Describe = list[i].vDesc;
			machineVariable.Address = list[i].vAddress;
			DataItems.Add(machineVariable);
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	public void PreviewLostKeyboardFocus_Name(object sender, KeyboardFocusChangedEventArgs e)
	{
		MachineVariable CurrentDataItem = (sender as TextBox)?.DataContext as MachineVariable;
		if (CurrentDataItem != null)
		{
			StartEdited();
			Guid id = CurrentDataItem.vId;
			string name = CurrentDataItem.Name;
			string name2 = (sender as TextBox)?.Text;
			string text = null;
			if (string.IsNullOrEmpty(name2))
			{
				text = "变量名不可为空，请重新输入！";
			}
			else if (!Regex.IsMatch(name2, "^[a-zA-Z_][A-Za-z0-9_.]*$"))
			{
				text = "变量名格式错误，只能输入字母、数字、下划线、点，且只能以字母或下划线开头，请重新输入！";
			}
			else
			{
				using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
				int num = nodeDbContext.scmsVariable.ToList().Count((scmsVariable l) => l.vName == name2 && l.vId != id);
				int num2 = nodeDbContext.scmsInnerVariable.ToList().Count((scmsInnerVariable l) => l.vName == name2 && l.vId != id);
				int num3 = DataItems.Count((MachineVariable l) => l.Name == name2 && l.vId != id);
				if (num > 0)
				{
					text = "变量名<" + name2 + ">在IO变量中已存在,请重新输入！";
				}
				else if (num2 > 0)
				{
					text = "变量名<" + name2 + ">在内部变量中已存在,请重新输入！";
				}
				else if (num3 > 0)
				{
					text = "变量名<" + name2 + ">已存在,请重新输入！";
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				SYCMessageBox.Show(text);
				CurrentDataItem.Name = name;
			}
			else
			{
				using (NodeDbContext nodeDbContext2 = new NodeDbContext(_siotId))
				{
					scmsVariable scmsVariable2 = nodeDbContext2.scmsVariable.FirstOrDefault((scmsVariable p) => p.vId == CurrentDataItem.vId);
					if (scmsVariable2 != null)
					{
						scmsVariable2.vName = name2;
					}
					nodeDbContext2.SaveChanges();
				}
				CurrentDataItem.Name = name2;
			}
		}
		FinishEdited();
	}

	public void PreviewLostKeyboardFocus_Describe(object sender, KeyboardFocusChangedEventArgs e)
	{
		MachineVariable CurrentDataItem = (sender as TextBox)?.DataContext as MachineVariable;
		if (CurrentDataItem != null)
		{
			StartEdited();
			using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
			scmsVariable scmsVariable2 = nodeDbContext.scmsVariable.FirstOrDefault((scmsVariable p) => p.vId == CurrentDataItem.vId);
			if (scmsVariable2 != null)
			{
				scmsVariable2.vDesc = CurrentDataItem.Describe;
			}
			nodeDbContext.SaveChanges();
		}
		FinishEdited();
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
}
