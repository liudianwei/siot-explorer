using System.Collections.Generic;

namespace Chart.Model.Identity.Filter;

public static class FilterControlPickerMaker
{
	public static IEnumerable<FilterControlPicker> MakeControlPicker(FilterControlPickerTypes type)
	{
		if ((type & FilterControlPickerTypes.BeginTime) != FilterControlPickerTypes.None)
		{
			yield return new FilterControlPicker
			{
				ControlType = ControlTypes.AssociateDateTimePicker,
				Descript = "设置查询的开始时间",
				SelectType = "开始时间",
				PickerType = FilterControlPickerTypes.BeginTime
			};
		}
		if ((type & FilterControlPickerTypes.EndTime) != FilterControlPickerTypes.None)
		{
			yield return new FilterControlPicker
			{
				ControlType = ControlTypes.AssociateDateTimePicker,
				Descript = "设置查询的结束时间",
				SelectType = "结束时间",
				PickerType = FilterControlPickerTypes.EndTime
			};
		}
		if ((type & FilterControlPickerTypes.TimeUnit) != FilterControlPickerTypes.None)
		{
			yield return new FilterControlPicker
			{
				ControlType = ControlTypes.ComboBox,
				Descript = "设置查询的时间单位",
				SelectType = "时间单位",
				PickerType = FilterControlPickerTypes.TimeUnit
			};
		}
		if ((type & FilterControlPickerTypes.Shift) != FilterControlPickerTypes.None)
		{
			yield return new FilterControlPicker
			{
				ControlType = ControlTypes.ComboBox,
				Descript = "设置查询的班次选择维度",
				SelectType = "班次选择",
				PickerType = FilterControlPickerTypes.Shift
			};
		}
		if ((type & FilterControlPickerTypes.Query) != FilterControlPickerTypes.None)
		{
			yield return new FilterControlPicker
			{
				ControlType = ControlTypes.QueryButton,
				Descript = "图表查询触发",
				SelectType = "查询触发",
				PickerType = FilterControlPickerTypes.Query
			};
		}
	}
}
