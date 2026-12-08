using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using SIOTExplorer.NodeDb;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class SystemVariableViewModel : Screen, IHandle<UpdateTabPages>, IHandle
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Guid ArrayId;

	private string ArrayName;

	private DataGrid DataGrid;

	private const string Mark = "UpdateSystemVariable";

	private readonly Guid _siotId;

	public SystemVariable CurrentAlarmDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentAlarmDataItem");
			}
		}
	}

	public ObservableCollection<SystemVariable> DataItems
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

	public SystemVariableViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, Guid ArrayId, string ArrayName, Guid siotId)
	{
		DataItems = new ObservableCollection<SystemVariable>();
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		argEventAggregator.Subscribe(this);
		this.ArrayId = ArrayId;
		this.ArrayName = ArrayName;
		_siotId = siotId;
		RefreshDataGridFromDB();
	}

	private void RefreshDataGridFromDB()
	{
		DataItems.Clear();
		List<scmsInnerVariable> list;
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			list = (from l in nodeDbContext.scmsInnerVariable.AsNoTracking()
				where l.vArrayId == ArrayId
				orderby l.vAddTime
				select l).ToList();
			nodeDbContext.scmsPLC.AsNoTracking().ToList();
		}
		for (int num = 0; num < list.Count; num++)
		{
			SystemVariable systemVariable = new SystemVariable();
			systemVariable.Number = num + 1;
			systemVariable.vId = list[num].vId;
			systemVariable.Name = list[num].vName;
			systemVariable.DataType = list[num].vDataType;
			systemVariable.Describe = list[num].vDesc;
			DataItems.Add(systemVariable);
		}
	}

	public void Handle(UpdateTabPages argMessage)
	{
		if (argMessage != null && argMessage.Mark == "UpdateSystemVariable")
		{
			RefreshDataGridFromDB();
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		DataGrid = sender as DataGrid;
	}

	public void DataGridNumber_Ascending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.Number
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}

	public void DataGridNumber_Descending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.Number descending
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}

	public void DataGridName_Ascending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.Name
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}

	public void DataGridName_Descending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.Name descending
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}

	public void DataGridDescription_Ascending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.Describe
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}

	public void DataGridDescription_Descending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.Describe descending
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}

	public void DataGridDataType_Ascending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.DataType
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}

	public void DataGridDataType_Descending()
	{
		IOrderedEnumerable<SystemVariable> collection = from u in DataItems.ToList()
			orderby u.DataType descending
			select u;
		DataItems = new ObservableCollection<SystemVariable>(collection);
	}
}
