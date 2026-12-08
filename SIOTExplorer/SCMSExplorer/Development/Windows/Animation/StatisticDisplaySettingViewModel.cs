using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using BaseDataBase;
using Chart.Model;
using Chart.Model.Identity.Filter;
using Prism.Mvvm;
using SCMSExplorer.Pages.Puppages;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class StatisticDisplaySettingViewModel : BindableBase
{
	private Visibility valueMethodVisisbility;

	private DescribableValue<ShiftsTypes> selectedShiftsType;

	private Visibility xAxisVisibility;

	public Visibility XAxisVisibility
	{
		get
		{
			return xAxisVisibility;
		}
		set
		{
			if (xAxisVisibility != value)
			{
				SetProperty(ref xAxisVisibility, value, "XAxisVisibility");
			}
		}
	}

	public DescribableValue<ShiftsTypes> SelectedShiftsType
	{
		get
		{
			return selectedShiftsType;
		}
		set
		{
			if (object.Equals(selectedShiftsType, value))
			{
				return;
			}
			SetProperty(ref selectedShiftsType, value, "SelectedShiftsType");
			if (value != null)
			{
				Data.ShiftName = value.Name;
				Data.ShiftsType = value.Value;
				if (value.Value == ShiftsTypes.New && WindowManager != null)
				{
					ShiftConfigViewModel viewModel = new ShiftConfigViewModel();
					WindowManager.ShowDialog(viewModel);
					FlushShifts();
				}
				FlushVisibility();
			}
		}
	}

	public Visibility ValueMethodVisisbility
	{
		get
		{
			return valueMethodVisisbility;
		}
		set
		{
			if (valueMethodVisisbility != value)
			{
				SetProperty(ref valueMethodVisisbility, value, "ValueMethodVisisbility");
			}
		}
	}

	public ComboBox ComboBox
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ComboBox);
			}
		}
	}

	public StatisticsData Data { get; }

	public IWindowManager WindowManager
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.WindowManager);
			}
		}
	}

	public bool IgnoreValueMethodVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.IgnoreValueMethodVisibility);
			}
		}
	}

	public ObservableCollection<DescribableValue<ShiftsTypes>> ShiftsProvider { get; }

	public ObservableCollection<DescribableValue<ValueMethods>> ValueMethods { get; }

	public event Action<FilterControlPickerTypes> FilterControlsUpdate;

	public StatisticDisplaySettingViewModel(StatisticsData data, IEnumerable<DescribableValue<ShiftsTypes>> shifts = null, IEnumerable<DescribableValue<ValueMethods>> valueMethods = null)
	{
		XAxisVisibility = Visibility.Visible;
		Data = data;
		ShiftsProvider = new ObservableCollection<DescribableValue<ShiftsTypes>>(shifts ?? KnowFilterSettings.TruckShiftsTypes);
		ValueMethods = new ObservableCollection<DescribableValue<ValueMethods>>(valueMethods ?? KnowFilterSettings.KnowStatisticValueMethods);
		data.PropertyChanged += Data_PropertyChanged;
		FlushShifts();
		if (data.ShiftsType != ShiftsTypes.All && data.ShiftsType != ShiftsTypes.WithControl && data.ShiftsType != ShiftsTypes.New)
		{
			SelectedShiftsType = ShiftsProvider.FirstOrDefault((DescribableValue<ShiftsTypes> s) => s.Name == data.ShiftName);
		}
		else
		{
			SelectedShiftsType = ShiftsProvider.FirstOrDefault((DescribableValue<ShiftsTypes> s) => s.Value == data.ShiftsType);
		}
		FlushVisibility();
	}

	private void Data_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ShiftsType" || e.PropertyName == "TimeSetting" || e.PropertyName == "XAxisSetting")
		{
			FlushVisibility();
		}
	}

	public void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ComboBox.SelectedItem is DescribableValue<ShiftsTypes> && ((DescribableValue<ShiftsTypes>)ComboBox.SelectedItem).Value == ShiftsTypes.New)
		{
			SelectedShiftsType = (DescribableValue<ShiftsTypes>)e.RemovedItems[0];
		}
	}

	public void FlushShifts()
	{
		DescribableValue<ShiftsTypes>[] shifts = null;
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			shifts = (from s in (from s in baseDbContext.scmsShifts.AsNoTracking()
					select new { s.sName, s.sId }).ToArray()
				select new DescribableValue<ShiftsTypes>(s.sName, (ShiftsTypes)s.sId)).ToArray();
		}
		DescribableValue<ShiftsTypes>[] array = ShiftsProvider.Where((DescribableValue<ShiftsTypes> s) => s.Value != ShiftsTypes.All && s.Value != ShiftsTypes.WithControl && s.Value != ShiftsTypes.New && !shifts.Any((DescribableValue<ShiftsTypes> sx) => sx.Value == s.Value)).ToArray();
		foreach (DescribableValue<ShiftsTypes> item in array)
		{
			ShiftsProvider.Remove(item);
		}
		int num2 = ShiftsProvider.Where((DescribableValue<ShiftsTypes> x) => x.Value == ShiftsTypes.New || x.Value == ShiftsTypes.WithControl).Count();
		array = shifts.Where((DescribableValue<ShiftsTypes> s) => !ShiftsProvider.Any((DescribableValue<ShiftsTypes> sx) => sx.Value == s.Value)).ToArray();
		foreach (DescribableValue<ShiftsTypes> item2 in array)
		{
			ShiftsProvider.Insert(ShiftsProvider.Count - num2, item2);
		}
	}

	public void FlushVisibility()
	{
		if (!IgnoreValueMethodVisibility)
		{
			ValueMethodVisisbility = ((Data.XAxisSetting != XAxisSettings.Variable) ? Visibility.Collapsed : Visibility.Visible);
		}
		FilterControlPickerTypes filterControlPickerTypes = KnowFilterSettings.StatisticPickerTypes;
		if (Data.TimeSetting != TimeSettings.WithControl)
		{
			filterControlPickerTypes &= (FilterControlPickerTypes)(-5L);
		}
		if (Data.ShiftsType != ShiftsTypes.WithControl)
		{
			filterControlPickerTypes &= (FilterControlPickerTypes)(-9L);
		}
		FilterControlsUpdate?.Invoke(filterControlPickerTypes);
	}

	public void Close()
	{
		Data.PropertyChanged -= Data_PropertyChanged;
	}
}
