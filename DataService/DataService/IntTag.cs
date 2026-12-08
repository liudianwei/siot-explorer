using System;

namespace DataService;

public sealed class IntTag : ITag
{
	public IntTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<int> _newvalue = _group.ReadInt32(_plcAddress, source);
		if (_newvalue.Value != _value.Int32)
		{
			Storage value = Storage.Empty;
			value.Int32 = _newvalue.Value;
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
		value.Int32 = _group.ReadInt32(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteInt32(_plcAddress, value.Int32);
	}

	public override int Write(object value)
	{
		int temp = _value.Int32;
		if (!(value is string str))
		{
			temp = Convert.ToInt32(value);
		}
		else if (!int.TryParse(str, out temp))
		{
			return -1;
		}
		long newtemp = (long)((double)temp / _vzoom);
		if (Math.Abs(newtemp) <= int.MaxValue)
		{
			temp = (int)((double)temp / _vzoom);
		}
		else if (newtemp > int.MaxValue)
		{
			temp = int.MaxValue;
		}
		else if (newtemp < int.MinValue)
		{
			temp = int.MinValue;
		}
		return _group.WriteInt32(_plcAddress, temp);
	}

	public override string ToString()
	{
		return _value.Int32.ToString();
	}
}
