using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Chart.Model.Helpers;
using Chart.Model.Identity.Filter;
using Prism.Commands;
using Prism.Mvvm;
using SCMSExplorer.Pages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.DataSetHelper;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class ExternalDisplaySettingViewModel : BindableBase
{
	private readonly IWindowManager windowManager;

	private readonly IViewManager viewManager;

	private readonly IEventAggregator eventAggregator;

	public ExternalData Source { get; }

	public DelegateCommand AddFilterMethodCommand { get; }

	public DelegateCommand DeleteExternalFilterSettingCommand { get; }

	public DelegateCommand SelectFilterSettingCommand { get; }

	public DelegateCommand<ExternalFilterSetting> SelectFieldCommand { get; }

	public ExternalDisplaySettingViewModel(IWindowManager windowManager, IViewManager viewManager, IEventAggregator eventAggregator, ExternalData source)
	{
		this.eventAggregator = eventAggregator;
		this.windowManager = windowManager;
		this.viewManager = viewManager;
		Source = source;
		AddFilterMethodCommand = new DelegateCommand(AddFilterMethod);
		SelectFieldCommand = new DelegateCommand<ExternalFilterSetting>(SelectField);
		DeleteExternalFilterSettingCommand = new DelegateCommand(DeleteExternalFilterSetting);
		SelectFilterSettingCommand = new DelegateCommand(SelectFilterSetting);
	}

	public void AddFilterMethod()
	{
		Source.FilterSettingItems.Add(new ExternalFilterSetting
		{
			FilterFieldName = "field",
			FilterType = FilterTypes.Date
		});
	}

	public void DeleteExternalFilterSetting()
	{
		if (Source.CurrentExternalFilterSetting != null)
		{
			Source.FilterSettingItems.Remove(Source.CurrentExternalFilterSetting);
		}
	}

	public void SelectField(ExternalFilterSetting setting)
	{
		bool ok = false;
		AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = SelectField(setting.FilterType, setting.FilterFieldName, out ok);
		if (ok)
		{
			setting.FilterFieldName = associateComboboxSelectDataSetViewModel.SelectedItem.Name;
		}
	}

	public void SelectFilterSetting()
	{
		if (Source.CurrentExternalFilterSetting == null)
		{
			return;
		}
		ExternalFilterSetting currentExternalFilterSetting = Source.CurrentExternalFilterSetting;
		ExternalFieldChoseViewModel externalFieldChoseViewModel = new ExternalFieldChoseViewModel(currentExternalFilterSetting.FilterType, new DefaultControlAdder(windowManager, viewManager, eventAggregator, DefaultControlAdder.GetCountFromCurrentDesigner));
		if (currentExternalFilterSetting.FilterControlValue != null)
		{
			switch (currentExternalFilterSetting.FilterType)
			{
			case FilterTypes.Date:
				externalFieldChoseViewModel.SelectedBeginDateTime = new ControlData(currentExternalFilterSetting.FilterControlValue.First, ControlTypes.AssociateDateTimePicker);
				externalFieldChoseViewModel.SelectedEndDateTime = new ControlData(currentExternalFilterSetting.FilterControlValue.Second, ControlTypes.AssociateDateTimePicker);
				break;
			case FilterTypes.Text:
				externalFieldChoseViewModel.SelectedText = new ControlData(currentExternalFilterSetting.FilterControlValue.First, ControlTypes.TextImport);
				break;
			case FilterTypes.Number:
				externalFieldChoseViewModel.SelectedNumerical = new ControlData(currentExternalFilterSetting.FilterControlValue.First, ControlTypes.AssociateNumerical);
				break;
			}
		}
		if (!(windowManager.ShowDialog(externalFieldChoseViewModel) ?? true))
		{
			return;
		}
		switch (currentExternalFilterSetting.FilterType)
		{
		case FilterTypes.Date:
			if (externalFieldChoseViewModel.SelectedBeginDateTime != null && externalFieldChoseViewModel.SelectedEndDateTime != null && externalFieldChoseViewModel.SelectedBeginDateTime.Type != ControlTypes.UnKnow && externalFieldChoseViewModel.SelectedEndDateTime.Type != ControlTypes.UnKnow)
			{
				currentExternalFilterSetting.FilterControlValue = new FilterControlValue(ControlTypes.AssociateDateTimePicker)
				{
					First = externalFieldChoseViewModel.SelectedBeginDateTime?.Name,
					Second = externalFieldChoseViewModel.SelectedEndDateTime?.Name
				};
			}
			break;
		case FilterTypes.Text:
			if (externalFieldChoseViewModel.SelectedText != null && externalFieldChoseViewModel.SelectedText.Type != ControlTypes.UnKnow)
			{
				currentExternalFilterSetting.FilterControlValue = new FilterControlValue(externalFieldChoseViewModel.SelectedText.Type)
				{
					First = externalFieldChoseViewModel.SelectedText.Name
				};
			}
			break;
		case FilterTypes.Number:
			if (externalFieldChoseViewModel.SelectedNumerical != null && externalFieldChoseViewModel.SelectedNumerical.Type != ControlTypes.UnKnow)
			{
				currentExternalFilterSetting.FilterControlValue = new FilterControlValue(ControlTypes.AssociateNumerical)
				{
					First = externalFieldChoseViewModel.SelectedNumerical.Name
				};
			}
			break;
		case (FilterTypes)3:
			break;
		}
	}

	public bool SelectExtenalVariable(ref string variableName, out int decimalDigit, FilterTypes type)
	{
		decimalDigit = 0;
		if (Source.DataSourceSet == null)
		{
			SYCMessageBox.Show("请先选择外部数据源");
		}
		else
		{
			bool ok = false;
			AssociateComboboxSelectDataSetViewModel vm = SelectField(type, variableName, out ok);
			if (ok && !string.IsNullOrEmpty(vm.SelectedItem.Name))
			{
				variableName = vm.SelectedItem.Name;
				Type type2 = Type.GetType(Source.DataSourceSet.Columns.First((Column c) => c.Name == vm.SelectedItem.Name).DataType);
				if (type2.IsEquivalentTo(typeof(float)) || type2.IsEquivalentTo(typeof(double)) || type2.IsEquivalentTo(typeof(decimal)))
				{
					decimalDigit = 2;
				}
				else
				{
					decimalDigit = 0;
				}
				return true;
			}
		}
		return false;
	}

	private AssociateComboboxSelectDataSetViewModel SelectField(FilterTypes type, string defaultName, out bool ok)
	{
		ok = false;
		if (Source.DataSourceSet == null)
		{
			SYCMessageBox.Show("请先选择外部数据集");
			return null;
		}
		try
		{
			AssociateComboBoxSouceItem item = new AssociateComboBoxSouceItem();
			DataSetItem dataSetItem = ExternalDataHelper.GetDataSources(ExternalDataHelper.LoadZip(ShellViewModel.ProjectPath) ?? throw new InvalidOperationException("当前没有数据源")).Item2.First((DataSetItem d) =>
			{
				Guid iD = d.ID;
				Guid? guid = Source.DataSourceSet?.ID;
				return iD == guid;
			});
			item.Id = dataSetItem.ID;
			item.Name = dataSetItem.Name;
			List<AssociateComboBoxSouceItem> list = new List<AssociateComboBoxSouceItem>();
			int num = 0;
			foreach (Column column in dataSetItem.Columns)
			{
				AssociateComboBoxSouceItem item2 = new AssociateComboBoxSouceItem
				{
					No = num++,
					Id = Guid.NewGuid(),
					Name = column.Name,
					Childern = new List<AssociateComboBoxSouceItem>()
				};
				if ((type & FilterTypes.Date) != 0 && column.DataType == typeof(DateTime).FullName)
				{
					list.Add(item2);
				}
				if ((type & FilterTypes.Number) != 0 && TypeHelper.IsNumberType(Type.GetType(column.DataType)))
				{
					list.Add(item2);
				}
				if ((type & FilterTypes.Text) != 0 && column.DataType == typeof(string).FullName)
				{
					list.Add(item2);
				}
			}
			item.Childern = list;
			AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = new AssociateComboboxSelectDataSetViewModel(windowManager, viewManager, item, "选择外部数据集中的字段");
			AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass = associateComboboxSelectDataSetViewModel.TreeSouceList.FirstOrDefault((AssociateComboboxSelectDataSetClass d) => d.Id == item.Id);
			if (associateComboboxSelectDataSetClass == null)
			{
				ok = false;
				return null;
			}
			associateComboboxSelectDataSetClass.Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(associateComboboxSelectDataSetClass.Childern.Where((AssociateComboboxSelectDataSetClass c) => item.Childern.Any((AssociateComboBoxSouceItem x) => x.Name == c.Name)).ToArray());
			AssociateComboboxSelectDataSetClass[] collection = new AssociateComboboxSelectDataSetClass[1] { associateComboboxSelectDataSetClass };
			associateComboboxSelectDataSetViewModel.TreeSouceList = new ObservableCollection<AssociateComboboxSelectDataSetClass>(collection);
			associateComboboxSelectDataSetViewModel.TreeList = new ObservableCollection<AssociateComboboxSelectDataSetClass>(collection);
			associateComboboxSelectDataSetViewModel.DefaultSelect = defaultName;
			ok = windowManager.ShowDialog(associateComboboxSelectDataSetViewModel) == true;
			return associateComboboxSelectDataSetViewModel;
		}
		catch (Exception)
		{
			AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel2 = new AssociateComboboxSelectDataSetViewModel(windowManager, viewManager, null, "选择外部数据集中的字段");
			associateComboboxSelectDataSetViewModel2.TreeSouceList.Clear();
			associateComboboxSelectDataSetViewModel2.TreeList.Clear();
			ok = windowManager.ShowDialog(associateComboboxSelectDataSetViewModel2) == true;
			return null;
		}
	}
}
