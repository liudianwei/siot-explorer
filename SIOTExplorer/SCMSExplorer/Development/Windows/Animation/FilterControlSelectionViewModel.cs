using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Chart.Model.Identity.Filter;
using Prism.Mvvm;
using SCMSExplorerData;

namespace SCMSExplorer.Development.Windows.Animation;

public class FilterControlSelectionViewModel : BindableBase
{
	private readonly DesignerViewModel designerViewModel;

	private Visibility noVisibility;

	private FilterControlPickerCollection controlPicker;

	public Visibility NoVisibility
	{
		get
		{
			return noVisibility;
		}
		set
		{
			if (noVisibility != value)
			{
				noVisibility = value;
				RaisePropertyChanged("NoVisibility");
			}
		}
	}

	public FilterControlPickerCollection ControlPickers
	{
		get
		{
			return controlPicker;
		}
		set
		{
			if (!object.Equals(controlPicker, value))
			{
				if (controlPicker != null)
				{
					Close();
				}
				SetProperty(ref controlPicker, value, "ControlPickers");
				VisualPickers.Clear();
				if (value != null)
				{
					value.CollectionChanged += OnCollectionChanged;
					FlushVisualPickers();
				}
			}
		}
	}

	public FilterControlPickerCollection VisualPickers { get; }

	public IControlAdder ControlAdder
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ControlAdder);
			}
		}
	}

	public FilterControlSelectionViewModel()
	{
		designerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		VisualPickers = new FilterControlPickerCollection();
	}

	public void UpdatePickerSelectableControls(bool force = false)
	{
		foreach (FilterControlPicker controlPicker in ControlPickers)
		{
			FilterControl[] selectableControls = GetSelectableControls(controlPicker);
			FilterControl old = controlPicker.FilterControl;
			controlPicker.UpdateCanSelectFilterControls(selectableControls, force);
			if (old != null)
			{
				controlPicker.FilterControl = controlPicker.CanSelectFilterControls.FirstOrDefault((FilterControl c) => c.ElementName == old.ElementName);
				continue;
			}
			FilterControl filterControl = controlPicker.CanSelectFilterControls.FirstOrDefault();
			if (filterControl != null && !filterControl.IsSpecial)
			{
				controlPicker.FilterControl = controlPicker.CanSelectFilterControls.FirstOrDefault();
			}
		}
	}

	public FilterControl[] GetSelectableControls(FilterControlPicker picker, bool withNew = true)
	{
		DesignerViewModel vm = DevelopmentViewModel.CurrentDesignerViewModel;
		HashSet<string> existSet = new HashSet<string>(from x in vm.CurrentCanvas.Children.OfType<ContentControl>()
			select vm.GetContentControlName(x));
		List<FilterControl> list = new List<FilterControl>();
		if ((picker.ControlType & ControlTypes.ComboBox) != (ControlTypes)0L)
		{
			foreach (AssociateComboBoxItem item in vm.ComboBoxList.Where((AssociateComboBoxItem x) => existSet.Contains(x.ElementName)))
			{
				list.Add(new FilterControl
				{
					ElementName = item.ElementName
				});
			}
		}
		if ((picker.ControlType & ControlTypes.QueryButton) != (ControlTypes)0L)
		{
			foreach (QueryButtonItem item2 in vm.QueryButtonList.Where((QueryButtonItem x) => existSet.Contains(x.ElementName)))
			{
				list.Add(new FilterControl
				{
					ElementName = item2.ElementName
				});
			}
		}
		if ((picker.ControlType & ControlTypes.AssociateDateTimePicker) != (ControlTypes)0L)
		{
			foreach (AssociateDateTimePickerItem item3 in vm.AssociateDateTimePickerList.Where((AssociateDateTimePickerItem x) => existSet.Contains(x.ElementName)))
			{
				list.Add(new FilterControl
				{
					ElementName = item3.ElementName
				});
			}
		}
		if (withNew)
		{
			list.Add(new FilterControl
			{
				IsSpecial = true,
				ElementName = "+新增控件",
				SpecialMethod = () =>
				{
					string str = ControlAdder?.Raise(picker.ControlType);
					if (!string.IsNullOrEmpty(str))
					{
						picker.FilterControl = null;
						UpdatePickerSelectableControls(force: true);
						picker.FilterControl = picker.CanSelectFilterControls.FirstOrDefault((FilterControl c) => c.ElementName == str);
					}
					else
					{
						picker.FilterControl = null;
					}
				}
			});
		}
		return list.ToArray();
	}

	public void Close()
	{
		if (ControlPickers != null)
		{
			UnSubjectPicker(ControlPickers);
			ControlPickers.CollectionChanged -= OnCollectionChanged;
		}
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			IEnumerable<FilterControlPicker> pickers = e.NewItems.OfType<FilterControlPicker>();
			SubjectPicker(pickers);
		}
		else if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			IEnumerable<FilterControlPicker> pickers2 = e.OldItems.OfType<FilterControlPicker>();
			UnSubjectPicker(pickers2);
		}
	}

	private void SubjectPicker(IEnumerable<FilterControlPicker> pickers)
	{
		foreach (FilterControlPicker picker in pickers)
		{
			picker.PropertyChanged += Item_PropertyChanged;
		}
	}

	private void UnSubjectPicker(IEnumerable<FilterControlPicker> pickers)
	{
		foreach (FilterControlPicker picker in pickers)
		{
			picker.PropertyChanged -= Item_PropertyChanged;
		}
	}

	private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Visibility")
		{
			FlushVisualPickers();
		}
	}

	private void FlushVisualPickers()
	{
		VisualPickers.Clear();
		foreach (FilterControlPicker controlPicker in ControlPickers)
		{
			if (controlPicker.Visibility == Visibility.Visible)
			{
				VisualPickers.Add(controlPicker);
			}
		}
		VisualPickers.ReCalcNo();
	}

	public void UpdatePickerVisibility(FilterControlPickerTypes types)
	{
		if (ControlPickers == null)
		{
			throw new InvalidOperationException("当ControlPickers为空时，无法进行此操作");
		}
		ControlPickers.FlushVisibility(types);
		FlushVisualPickers();
	}
}
