using System;
using System.Runtime.CompilerServices;
using SYC.Common;
using Stylet;

namespace SCMSExplorer.Model;

public class ConditionalSettingItemContext : PropertyChangedBase
{
	private ComboBoxItem<ConditionalEnum?> _conditional;

	public string VariableName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("VariableNameDisplay");
				NotifyOfPropertyChange("VariableName");
			}
		}
	}

	public ComboBoxItem<ConditionalEnum?> Conditional
	{
		get
		{
			return _conditional;
		}
		set
		{
			if (object.Equals(_conditional, value))
			{
				return;
			}
			_conditional = value;
			NotifyOfPropertyChange("Conditional");
			if (_conditional.Value == ConditionalEnum.DataChange)
			{
				Value = "-";
				ValueReadOnly = true;
				return;
			}
			if (ValueReadOnly)
			{
				Value = "";
			}
			ValueReadOnly = false;
		}
	}

	public string Value
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("Value");
			}
		}
	}

	public int Number
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("Number");
			}
		}
	}

	public bool ValueReadOnly
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("ValueReadOnly");
			}
		}
	}

	public string VariableNameDisplay
	{
		get
		{
			if (string.IsNullOrWhiteSpace(VariableName))
			{
				return "配置变量";
			}
			return VariableName;
		}
	}

	public string DataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("DataType");
			}
		}
	}

	public string ZoomStr
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("Zoom");
				NotifyOfPropertyChange("ZoomStr");
			}
		}
	}

	public double? Zoom
	{
		get
		{
			if (double.TryParse(ZoomStr, out var result))
			{
				return result;
			}
			return null;
		}
	}
}
