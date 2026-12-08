using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class BatchEditVariablesViewModel : AutoScreen
{
	private Guid _siotID;

	private DataItem _dataItem;

	private Tuple<Tuple<string, string>, IEnumerable<string>> selectedItem;

	public string DealType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DealType");
			}
		}
	}

	public ObservableCollection<string> ListDealTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListDealTypes");
			}
		}
	}

	public bool IsFrozenDealType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsFrozenDealType");
			}
		}
	}

	public string Step
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Step");
			}
		}
	}

	public object StartValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("StartValue");
			}
		}
	}

	public Tuple<Tuple<string, string>, IEnumerable<string>> SelectedItem
	{
		get
		{
			return selectedItem;
		}
		set
		{
			if (!object.Equals(selectedItem, value))
			{
				selectedItem = value;
				OnPropertyChanged("SelectedItem");
				if (selectedItem != null)
				{
					SelectedItemChanged();
				}
			}
		}
	}

	public ObservableCollection<Tuple<Tuple<string, string>, IEnumerable<string>>> ListItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListItems");
			}
		}
	}

	private void SelectedItemChanged()
	{
		StartValue = _dataItem.GetType().GetProperty(SelectedItem.Item1.Item1).GetValue(_dataItem, null);
		switch (SelectedItem.Item1.Item1)
		{
		case "Address":
		case "Interval":
		case "Zoom":
		case "Digit":
		case "StringLength":
		{
			IsFrozenDealType = false;
			if (StartValue == null || (StartValue != null && !double.TryParse(StartValue?.ToString(), out var _)) || (StartValue != null && StartValue.ToString().Length > 1 && StartValue.ToString().StartsWith("0")))
			{
				DealType = "相同";
				IsFrozenDealType = true;
			}
			break;
		}
		default:
			DealType = "相同";
			IsFrozenDealType = true;
			break;
		}
	}

	public BatchEditVariablesViewModel(Guid siotId, List<Tuple<Tuple<string, string>, IEnumerable<string>>> listItems, DataItem dataItem)
	{
		ListDealTypes = new ObservableCollection<string> { "相同", "递增", "递减" };
		_siotID = siotId;
		_dataItem = dataItem;
		if (listItems != null)
		{
			ListItems = new ObservableCollection<Tuple<Tuple<string, string>, IEnumerable<string>>>(listItems);
		}
		DealType = "递增";
		SelectedItem = ListItems.FirstOrDefault();
	}

	public void Confirm()
	{
		if (SelectedItem == null)
		{
			SYCMessageBox.Show("请选择修改属性！");
			return;
		}
		switch (SelectedItem.Item1.Item1)
		{
		case "Address":
		case "Interval":
		case "Zoom":
		case "Digit":
		case "StringLength":
			if (!(DealType == "相同"))
			{
				if (string.IsNullOrEmpty(Step))
				{
					SYCMessageBox.Show("间隔不能为空，请重新输入！");
					return;
				}
				if (!double.TryParse(Step, out var result))
				{
					SYCMessageBox.Show("间隔只能输入数字，请重新输入！");
					return;
				}
				if (SelectedItem.Item1.Item1 == "Interval" && (result < 10.0 || result > 10000.0))
				{
					SYCMessageBox.Show("间隔字段输入不正确，请输入10~10000之间10的倍数！");
					return;
				}
			}
			break;
		}
		RequestClose(true);
	}
}
