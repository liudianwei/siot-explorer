using System;

namespace DataService;

public sealed class FloatTag : ITag
{
	public FloatTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<float> _newvalue = _group.ReadFloat(_plcAddress, source);
		if (_newvalue.Value != _value.Float)
		{
			Storage value = Storage.Empty;
			value.Float = _newvalue.Value;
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
		value.Float = _group.ReadFloat(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteFloat(_plcAddress, value.Float);
	}

	public override int Write(object value)
	{
		float temp = _value.Float;
		if (!(value is string str))
		{
			temp = Convert.ToSingle(value);
		}
		else if (!float.TryParse(str, out temp))
		{
			return -1;
		}
		temp = (float)((double)temp / _vzoom);
		return _group.WriteFloat(_plcAddress, temp);
	}

	public override string ToString()
	{
		return _value.Float.ToString();
	}
}
