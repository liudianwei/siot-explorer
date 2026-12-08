using System;

namespace DataService;

public sealed class BoolTag : ITag
{
	public BoolTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Cache)
	{
		ItemData<bool> _newvalue = _group.ReadBool(_plcAddress, source);
		if (_newvalue.Value != _value.Boolean)
		{
			Storage value = Storage.Empty;
			value.Boolean = _newvalue.Value;
			DateTime time = _newvalue.TimeStamp.ToDateTime();
			if (ValueChanging != null)
			{
				ValueChanging(this, new ValueChangingEventArgs<Storage>(_newvalue.Quality, _value, value, _timeStamp, time));
			}
			_timeStamp = time;
			_quality = _newvalue.Quality;
			if (_quality == QUALITIES.QUALITY_GOOD)
			{
				_value = value;
				if (ValueChanged != null)
				{
					ValueChanged(this, new ValueChangedEventArgs(value));
				}
			}
			return true;
		}
		return false;
	}

	public override Storage Read(DataSource source = DataSource.Cache)
	{
		Storage value = Storage.Empty;
		value.Boolean = _group.ReadBool(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteBit(_plcAddress, value.Boolean);
	}

	public override int Write(object value)
	{
		if (value == null)
		{
			return -1;
		}
		bool temp = _value.Boolean;
		if (value is bool)
		{
			temp = Convert.ToBoolean(value);
		}
		else
		{
			if (!(value is string))
			{
				return -1;
			}
			string str = value as string;
			double strValue = 0.0;
			if (double.TryParse(str, out strValue))
			{
				str = ((strValue == 0.0) ? "false" : "true");
			}
			if (!bool.TryParse(str, out temp))
			{
				return -1;
			}
		}
		return _group.WriteBit(_plcAddress, temp);
	}

	public override string ToString()
	{
		return _value.Boolean.ToString();
	}
}
