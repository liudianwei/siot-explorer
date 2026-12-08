using System;

namespace DataService;

public sealed class ShortTag : ITag
{
	public ShortTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<short> _newvalue = _group.ReadInt16(_plcAddress, source);
		if (_newvalue.Value != _value.Int16)
		{
			Storage value = Storage.Empty;
			value.Int16 = _newvalue.Value;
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
		value.Int16 = _group.ReadInt16(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteInt16(_plcAddress, value.Int16);
	}

	public override int Write(object value)
	{
		short temp = _value.Int16;
		if (!(value is string str))
		{
			temp = Convert.ToInt16(value);
		}
		else if (!short.TryParse(str, out temp))
		{
			return -1;
		}
		int newtemp = (int)((double)temp / _vzoom);
		if (Math.Abs(newtemp) <= 32767)
		{
			temp = (short)((double)temp / _vzoom);
		}
		else if (newtemp > 32767)
		{
			temp = short.MaxValue;
		}
		else if (newtemp < -32768)
		{
			temp = short.MinValue;
		}
		return _group.WriteInt16(_plcAddress, temp);
	}

	public override string ToString()
	{
		return _value.Int16.ToString();
	}
}
