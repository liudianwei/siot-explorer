using System;
using Chart.Model;
using Chart.Model.Helpers;
using Chart.Model.Identity;

namespace ProductFlow.Flushing.Condition;

[Serializable]
public abstract class ComparerConditionSetter : ConditionSetterBase, ICountable<int>
{
	public static readonly string DateFormatter = "yyyy-MM-dd";

	public static readonly string TimeFormatter = "HH-mm-ss";

	public static readonly string DateTimeFormatter = DateFormatter + " " + TimeFormatter;

	private int no;

	private StringValue comparerValue;

	private TypeCode typeCode;

	private TimeTypes timeType;

	private bool autoValueType;

	public TimeTypes TimeType
	{
		get
		{
			return timeType;
		}
		set
		{
			RaisePropertyChanged(ref timeType, value, "TimeType");
		}
	}

	public TypeCode TypeCode
	{
		get
		{
			return typeCode;
		}
		set
		{
			RaisePropertyChanged(ref typeCode, value, "TypeCode");
		}
	}

	public StringValue ComparerValue
	{
		get
		{
			return comparerValue;
		}
		set
		{
			RaisePropertyChanged(ref comparerValue, value, "ComparerValue");
			if (AutoValueType)
			{
				UpdateValueType();
			}
		}
	}

	public int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
		}
	}

	public bool AutoValueType
	{
		get
		{
			return autoValueType;
		}
		set
		{
			RaisePropertyChanged(ref autoValueType, value, "AutoValueType");
			UpdateValueType();
		}
	}

	public virtual void UpdateValueType()
	{
		if (ComparerValue == null)
		{
			TypeCode = TypeCode.Empty;
		}
		else if (ComparerValue.OriginValueType == OriginValueTypes.DateTime)
		{
			TypeCode = TypeCode.DateTime;
		}
		else if (ComparerValue.OriginValueType == OriginValueTypes.Decimal)
		{
			TypeCode = TypeCode.Decimal;
		}
		else if (ComparerValue.OriginValueType == OriginValueTypes.Long)
		{
			TypeCode = TypeCode.Int64;
		}
		else if (ComparerValue.OriginValueType == OriginValueTypes.ULong)
		{
			TypeCode = TypeCode.Int64;
		}
		else if (ComparerValue.OriginValueType == OriginValueTypes.String)
		{
			TypeCode = TypeCode.String;
		}
		else
		{
			TypeCode = TypeCode.Empty;
		}
	}

	protected override void OnExecute(IProductContentMakeContext context, string value)
	{
		if (ComparerValue == null || value == null)
		{
			return;
		}
		StringValue wrapValue = null;
		object wrap = ChangeType(value);
		if (wrap == null)
		{
			ParseException(context, value);
			return;
		}
		Type wrapType = wrap.GetType();
		if (TypeHelper.IsNumberType(wrapType) || TypeHelper.IsSingleType(wrapType))
		{
			OriginValueTypes valueType = OriginValueTypes.Decimal;
			if (TypeHelper.IsSingleType(wrapType))
			{
				valueType = OriginValueTypes.Decimal;
			}
			else if (TypeHelper.IsSignType(wrapType))
			{
				valueType = OriginValueTypes.Long;
			}
			else if (TypeHelper.IsUnSignType(wrapType))
			{
				valueType = OriginValueTypes.ULong;
			}
			wrapValue = new StringValue(wrap, valueType);
		}
		else if (wrapType.IsEquivalentTo(typeof(DateTime)))
		{
			string formatter = GetDateTimeFormatter();
			wrapValue = new StringValue((DateTime)wrap, formatter);
		}
		else if (wrapType.IsEquivalentTo(typeof(string)))
		{
			wrapValue = new StringValue((string)wrap);
		}
		RunExecute(context, wrapValue);
	}

	protected virtual void ParseException(IProductContentMakeContext context, string value)
	{
	}

	protected virtual void RunExecute(IProductContentMakeContext context, StringValue value)
	{
	}

	protected virtual object ChangeType(object value)
	{
		try
		{
			return TypeConvertHelper.ChangeType(value, TypeCode);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public string GetDateTimeFormatter()
	{
		return TimeType switch
		{
			TimeTypes.Date => DateFormatter, 
			TimeTypes.Time => TimeFormatter, 
			TimeTypes.DateTime => DateTimeFormatter, 
			_ => StringValue.DefaultFormatter, 
		};
	}
}
