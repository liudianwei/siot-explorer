using System;
using System.Runtime.CompilerServices;
using SYC.Common;
using Stylet;

namespace SCMSExplorer.Model;

public class ConditionalSettingContext : PropertyChangedBase
{
	private ComboBoxItem<ConditionalTriggerType> triggerType;

	public ComboBoxItem<LogicalOperationEnum> GroupRelationship
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("GroupRelationship");
			}
		}
	}

	public ComboBoxItem<ConditionalTriggerType> TriggerType
	{
		get
		{
			return triggerType;
		}
		set
		{
			if (!object.Equals(triggerType, value))
			{
				triggerType = value;
				NotifyOfPropertyChange("TriggerType");
				NotifyOfPropertyChange("IsContinuanceType");
				NotifyOfPropertyChange("IsCumulativeType");
				NotifyOfPropertyChange("IsInstantType");
			}
		}
	}

	public int? TriggerValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("TriggerValue");
			}
		}
	}

	public ComboBoxItem<ConditionalTimeUnit> TriggerValueUnit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("TriggerValueUnit");
			}
		}
	}

	public bool IsInstantType => TriggerType.Value == ConditionalTriggerType.Instant;

	public bool IsContinuanceType => TriggerType.Value == ConditionalTriggerType.Continuance;

	public bool IsCumulativeType
	{
		get
		{
			if (TriggerType.Value != ConditionalTriggerType.CumulativeRise)
			{
				return TriggerType.Value == ConditionalTriggerType.CumulativeDecline;
			}
			return true;
		}
	}

	public int? RangeValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!Nullable.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("RangeValue");
			}
		}
	}

	public ComboBoxItem<ConditionalTimeUnit> RangeValueUnit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("RangeValueUnit");
			}
		}
	}

	public string GetTriggerValueUnitString()
	{
		if (TriggerType.Value == ConditionalTriggerType.Continuance)
		{
			return ConditionalTimeUnitConvert.ToString(TriggerValueUnit.Value);
		}
		if (TriggerType.Value == ConditionalTriggerType.CumulativeRise || TriggerType.Value == ConditionalTriggerType.CumulativeDecline)
		{
			return "count";
		}
		return null;
	}

	public string GetRangeValueUnitString()
	{
		if (TriggerType.Value == ConditionalTriggerType.CumulativeRise || TriggerType.Value == ConditionalTriggerType.CumulativeDecline)
		{
			return ConditionalTimeUnitConvert.ToString(RangeValueUnit.Value);
		}
		return null;
	}

	public bool ValidationCheck(out string msg)
	{
		msg = string.Empty;
		if (!IsInstantType && !TriggerValue.HasValue)
		{
			msg = "请输入触发值";
			return false;
		}
		if (IsCumulativeType && !RangeValue.HasValue)
		{
			msg = "请输入统计范围值";
			return false;
		}
		if (IsCumulativeType)
		{
			if (TriggerValue < 1 || TriggerValue > 999)
			{
				msg = "触发值范围为1-999";
				return false;
			}
			if ((RangeValueUnit.Value == ConditionalTimeUnit.Second || RangeValueUnit.Value == ConditionalTimeUnit.Minute) && (RangeValue < 1 || RangeValue > 999))
			{
				msg = "统计范围值范围为1-999";
				return false;
			}
			if (RangeValueUnit.Value == ConditionalTimeUnit.Hour && (RangeValue < 1 || RangeValue > 240))
			{
				msg = "统计范围值范围为1-240";
				return false;
			}
			if (RangeValueUnit.Value == ConditionalTimeUnit.Day && (RangeValue < 1 || RangeValue > 90))
			{
				msg = "统计范围值范围为1-90";
				return false;
			}
		}
		if (IsContinuanceType)
		{
			if ((TriggerValueUnit.Value == ConditionalTimeUnit.Second || TriggerValueUnit.Value == ConditionalTimeUnit.Minute) && (TriggerValue < 1 || TriggerValue > 999))
			{
				msg = "触发值范围为1-999";
				return false;
			}
			if (TriggerValueUnit.Value == ConditionalTimeUnit.Hour && (TriggerValue < 1 || TriggerValue > 240))
			{
				msg = "触发值范围为1-240";
				return false;
			}
			if (TriggerValueUnit.Value == ConditionalTimeUnit.Day && (TriggerValue < 1 || TriggerValue > 90))
			{
				msg = "触发值范围为1-90";
				return false;
			}
		}
		return true;
	}
}
