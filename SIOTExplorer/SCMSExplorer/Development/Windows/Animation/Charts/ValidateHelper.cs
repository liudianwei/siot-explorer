using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pie.Data;
using SCMSExplorer.Pages;
using SCMSExplorerData;
using SCMSExplorerData.ControlEntities;
using SYC.CustomMessageBox;
using SYC.DataSetHelper;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public static class ValidateHelper
{
	public static VariableInfoBase ValidateVariableTypes(IEnumerable<VariableInfoBase> variables, IEnumerable<string> mustInlucdeTypes)
	{
		return null;
	}

	public static VariableInfoBase ValidateInnerVariables(IEnumerable<VariableInfoBase> variables)
	{
		return null;
	}

	public static string ValidateOutterVariables(IEnumerable<VariableInfoBase> variables, Guid setId)
	{
		return ValidateOutterVariables(variables.Select((VariableInfoBase x) => x.VariableName), setId);
	}

	public static string ValidateOutterVariables(IEnumerable<string> variables, Guid setId)
	{
		DataSetItem dataSetItem = ExternalDataHelper.GetDataSources(ShellViewModel.ProjectPath).Item2.FirstOrDefault((DataSetItem x) => x.ID == setId);
		if (dataSetItem == null)
		{
			throw new InvalidOperationException("不存在此数据集");
		}
		foreach (string item in variables)
		{
			if (!dataSetItem.Columns.Any((Column x) => x.Name == item))
			{
				return item;
			}
		}
		return null;
	}

	public static FilterControlPicker ValidateFilterControls(IEnumerable<FilterControlPicker> controls)
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		foreach (FilterControlPicker item in controls)
		{
			if (item.FilterControl == null)
			{
				return item;
			}
			ControlTypes controlType = item.ControlType;
			ControlTypes num = controlType - 1;
			if ((ulong)num <= 3uL)
			{
				switch ((int)num)
				{
				case 0:
					if (currentDesignerViewModel.QueryButtonList.Any((QueryButtonItem x) => x.ElementName == item.FilterControl.ElementName))
					{
						continue;
					}
					return item;
				case 1:
					if (currentDesignerViewModel.AssociateDateTimePickerList.Any((AssociateDateTimePickerItem x) => x.ElementName == item.FilterControl.ElementName))
					{
						continue;
					}
					return item;
				case 3:
					if (currentDesignerViewModel.ComboBoxList.Any((AssociateComboBoxItem x) => x.ElementName == item.FilterControl.ElementName))
					{
						continue;
					}
					return item;
				case 2:
					continue;
				}
			}
			switch (controlType)
			{
			case ControlTypes.AssociateNumerical:
				if (!currentDesignerViewModel.AssociateNumericalList.Any((AssociateNumericalEntity x) => x.ElementName == item.FilterControl.ElementName))
				{
					return item;
				}
				break;
			case ControlTypes.TextImport:
				if (!currentDesignerViewModel.TextImportList.Any((TextImportItem x) => x.ElementName == item.FilterControl.ElementName))
				{
					return item;
				}
				break;
			}
		}
		return null;
	}

	public static bool CheckFilterControls(IEnumerable<FilterControlPicker> controls)
	{
		FilterControlPicker filterControlPicker = ValidateFilterControls(controls);
		if (filterControlPicker != null)
		{
			SYCMessageBox.Show("筛选控件<" + filterControlPicker.SelectType + ">选择错误");
			return false;
		}
		return true;
	}

	public static ExternalFilterSetting ValidateExternalFilters(IEnumerable<ExternalFilterSetting> settings, Guid setId)
	{
		DataSetItem dataSetItem = ExternalDataHelper.GetDataSources(ShellViewModel.ProjectPath).Item2.FirstOrDefault((DataSetItem x) => x.ID == setId);
		if (dataSetItem == null)
		{
			throw new InvalidOperationException("不存在此数据集");
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		foreach (ExternalFilterSetting item in settings)
		{
			if (item.FilterControlValue == null)
			{
				return item;
			}
			if (!dataSetItem.Columns.Any((Column c) => c.Name == item.FilterFieldName))
			{
				return item;
			}
			switch (item.FilterType)
			{
			case FilterTypes.Date:
				if (!dataSetItem.Columns.Any((Column c) => c.DataType == typeof(DateTime).FullName) || !currentDesignerViewModel.AssociateDateTimePickerList.Any((AssociateDateTimePickerItem x) => x.ElementName == item.FilterControlValue.First) || !currentDesignerViewModel.AssociateDateTimePickerList.Any((AssociateDateTimePickerItem x) => x.ElementName == item.FilterControlValue.Second))
				{
					return item;
				}
				break;
			case FilterTypes.Text:
				if (!dataSetItem.Columns.Any((Column c) => c.DataType == typeof(string).FullName) || (!currentDesignerViewModel.TextImportList.Any((TextImportItem x) => x.ElementName == item.FilterControlValue.First) && !currentDesignerViewModel.ComboBoxList.Any((AssociateComboBoxItem x) => x.ElementName == item.FilterControlValue.First)))
				{
					return item;
				}
				break;
			case FilterTypes.Number:
				if (!dataSetItem.Columns.Any((Column c) => TypeHelper.IsNumberType(Type.GetType(c.DataType))) || !currentDesignerViewModel.AssociateNumericalList.Any((AssociateNumericalEntity x) => x.ElementName == item.FilterControlValue.First))
				{
					return item;
				}
				break;
			}
		}
		return null;
	}

	public static bool CheckAll<TElement, TVariable, TId>(TElement chart, IEnumerable<VariableInfoBase> specVariables = null) where TElement : ChartElement<TVariable, TId>, IMultipleDataElement, IMultipleDataStatus where TVariable : VariableInfoBase<TId>
	{
		VariableInfoBase[] includeVariables = specVariables?.ToArray() ?? chart.Variables.ToArray();
		VariableInfoBase[] array = (from x in includeVariables
			group x by x.VariableName into x
			where x.Count() > 1
			select x.First()).ToArray();
		for (int num = 0; num < includeVariables.Length; num++)
		{
			if (string.IsNullOrEmpty(includeVariables[num].DimensionName))
			{
				SYCMessageBox.Show($"保存失败，第[{num + 1}]行变量未配置");
				return false;
			}
		}
		VariableInfoBase[] array2 = (from x in includeVariables
			group x by x.DimensionName into x
			where x.Count() > 1
			select x.First()).ToArray();
		if (array2.Length != 0)
		{
			string text = string.Join(",", array2.Select((VariableInfoBase x) => x.DimensionName));
			SYCMessageBox.Show("图例名[" + text + "]重复配置");
			return false;
		}
		if (chart.DataSource == DataSourceTypes.External)
		{
			if (!chart.ExternalData.CheckDataSource())
			{
				SYCMessageBox.Show("请选择数据集");
				return false;
			}
			string text2 = ValidateOutterVariables(includeVariables, chart.ExternalData.DataSourceSet.ID);
			if (text2 != null)
			{
				SYCMessageBox.Show("变量配置<" + text2 + ">错误，此变量不存在数据集中");
				return false;
			}
			if (!(chart is PieChartElement))
			{
				string text3 = ValidateOutterVariables(chart.ExternalData.ExternalXAxisSettings.Select((ExternalXAxisSetting x) => x.Field), chart.ExternalData.DataSourceSet.ID);
				if (text3 != null)
				{
					SYCMessageBox.Show("X轴配置<" + text3 + ">错误，此变量不存在数据集中");
					return false;
				}
			}
			ExternalFilterSetting externalFilterSetting = ValidateExternalFilters(chart.ExternalData.FilterSettingItems, chart.ExternalData.DataSourceSet.ID);
			if (externalFilterSetting != null)
			{
				SYCMessageBox.Show("过滤设置<" + externalFilterSetting.FilterFieldName + ">错误或设置了错误的控件");
				return false;
			}
		}
		else
		{
			VariableInfoBase errorVariable = ValidateInnerVariables(includeVariables);
			if (errorVariable != null)
			{
				int num2 = (from x in Enumerable.Range(0, includeVariables.Count())
					where includeVariables[x] == errorVariable || string.IsNullOrEmpty(includeVariables[x].VariableName)
					select (x)).Take(1).FirstOrDefault();
				SYCMessageBox.Show($"保存失败,第[{num2 + 1}]行变量配置错误！");
				return false;
			}
			if (chart.DataSource != DataSourceTypes.Realy)
			{
				for (int num3 = 0; num3 < includeVariables.Length; num3++)
				{
					if (includeVariables[num3].VariableName.StartsWith("$"))
					{
						SYCMessageBox.Show($"保存失败,第[{num3 + 1}]行变量配置错误,非实时数据源不能配置系统变量");
						return false;
					}
				}
			}
			IEnumerable<string> mustInlucdeTypes = ProtocolDataType.GetNmericalDataType().Concat(ProtocolDataType.GetBoolDataType());
			errorVariable = ValidateVariableTypes(includeVariables, mustInlucdeTypes);
			if (errorVariable != null)
			{
				SYCMessageBox.Show(errorVariable.VariableName + "类型不匹配，请重新关联二进制、整数或浮点数类型的变量");
				return false;
			}
		}
		if (array.Length != 0)
		{
			string text4 = string.Join(",", array.Select((VariableInfoBase x) => x.VariableName));
			SYCMessageBox.Show("变量[" + text4 + "]重复配置");
			return false;
		}
		if (chart.DataSource == DataSourceTypes.Statistic && chart.StatisticsData.ShiftsType == ShiftsTypes.New)
		{
			SYCMessageBox.Show("请选择班次");
			return false;
		}
		if (chart is IAuxiliary)
		{
			IAuxiliary auxiliary = (IAuxiliary)chart;
			for (int num4 = 0; num4 < auxiliary.AuxiliaryLines.Count; num4++)
			{
				AuxiliaryLine auxiliaryLine = auxiliary.AuxiliaryLines[num4];
				if (auxiliaryLine.Type == AuxiliaryLineTypes.FromVariable && string.IsNullOrEmpty(auxiliaryLine.TargetVariableName))
				{
					SYCMessageBox.Show($"第[{num4 + 1}]条辅助线未配置计算的变量");
					return false;
				}
			}
		}
		return true;
	}
}
