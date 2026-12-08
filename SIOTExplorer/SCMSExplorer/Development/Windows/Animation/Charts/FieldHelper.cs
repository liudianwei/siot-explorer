using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Chart.Model.Helpers;
using Chart.Model.Identity.Filter;
using SCMSExplorer.Pages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.DataSetHelper;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public static class FieldHelper
{
	public static AssociateComboboxSelectDataSetViewModel SelectField(IWindowManager windowManager, IViewManager viewManager, Guid setId, FilterTypes? type, string defaultName, out bool ok)
	{
		ok = false;
		if (setId == Guid.Empty)
		{
			SYCMessageBox.Show("请先选择外部数据集");
			return null;
		}
		AssociateComboBoxSouceItem item = new AssociateComboBoxSouceItem();
		DataSetItem dataSetItem = ExternalDataHelper.GetDataSources(ExternalDataHelper.LoadZip(ShellViewModel.ProjectPath) ?? throw new InvalidOperationException("当前没有数据源")).Item2.FirstOrDefault((DataSetItem d) => d.ID == setId);
		if (dataSetItem == null)
		{
			throw new ArgumentException($"数据集合Id:{setId}不存在");
		}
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
			if (type.HasValue)
			{
				switch (type)
				{
				case FilterTypes.Date:
					if (column.DataType == typeof(DateTime).FullName)
					{
						list.Add(item2);
					}
					break;
				case FilterTypes.Number:
					if (TypeHelper.IsNumberType(Type.GetType(column.DataType)))
					{
						list.Add(item2);
					}
					break;
				case FilterTypes.Text:
					if (column.DataType == typeof(string).FullName)
					{
						list.Add(item2);
					}
					break;
				}
			}
			else
			{
				list.Add(item2);
			}
		}
		item.Childern = list;
		AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = new AssociateComboboxSelectDataSetViewModel(windowManager, viewManager, item, "选择外部数据集中的字段");
		AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass = associateComboboxSelectDataSetViewModel.TreeSouceList.FirstOrDefault((AssociateComboboxSelectDataSetClass d) => d.Id == item.Id);
		if (associateComboboxSelectDataSetClass == null && associateComboboxSelectDataSetViewModel.IsSysSet(item.Id))
		{
			AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass2 = associateComboboxSelectDataSetViewModel.TreeList.FirstOrDefault((AssociateComboboxSelectDataSetClass x) => x.Id == DataSourceItem.sysId);
			if (associateComboboxSelectDataSetClass2 != null)
			{
				associateComboboxSelectDataSetClass = associateComboboxSelectDataSetClass2.Childern.FirstOrDefault((AssociateComboboxSelectDataSetClass x) => x.Id == item.Id);
			}
		}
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
}
