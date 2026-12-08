using System;

namespace DataService;

public sealed class LongTag : ITag
{
	public LongTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<long> _newvalue = _group.ReadInt64(_plcAddress, source);
		if (_newvalue.Value != _value.Int64)
		{
			Storage value = Storage.Empty;
			value.Int64 = _newvalue.Value;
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
		value.Int64 = _group.ReadInt64(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteInt64(_plcAddress, value.Int64);
	}

	public override int Write(object value)
	{
		long temp = _value.Int64;
		if (!(value is string str))
		{
			temp = Convert.ToInt64(value);
		}
		else if (!long.TryParse(str, out temp))
		{
			return -1;
		}
		_timeStamp = DateTime.Now;
		return _group.WriteInt64(_plcAddress, temp);
	}

	public override string ToString()
	{
		return _value.Int64.ToString();
	}
}
