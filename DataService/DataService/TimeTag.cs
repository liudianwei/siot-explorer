using System;

namespace DataService;

public sealed class TimeTag : ITag
{
	private string _str;

	private string _recvstr;

	public string String
	{
		get
		{
			return _str;
		}
		set
		{
			_str = value;
		}
	}

	public string RecvStr
	{
		get
		{
			return _recvstr;
		}
		set
		{
			_recvstr = value;
		}
	}

	public TimeTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<DateTime> _newvalue = _group.ReadTime(_plcAddress, source);
		if (_newvalue.Value != _value.DateTime)
		{
			DateTime time = _newvalue.TimeStamp.ToDateTime();
			if (ValueChanging != null)
			{
				ValueChanging(this, new ValueChangingEventArgs<Storage>(_newvalue.Quality, _value, _value, _timeStamp, time));
			}
			_timeStamp = time;
			_quality = _newvalue.Quality;
			if (_quality == QUALITIES.QUALITY_GOOD)
			{
				_value.DateTime = _newvalue.Value;
				if (ValueChanged != null)
				{
					ValueChanged(this, new ValueChangedEventArgs(_value));
				}
			}
			return true;
		}
		return false;
	}

	public override Storage Read(DataSource source = DataSource.Cache)
	{
		Storage value = Storage.Empty;
		value.DateTime = _group.ReadTime(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteTime(_plcAddress, value.DateTime);
	}

	public override int Write(object value)
	{
		if (value == null)
		{
			return -1;
		}
		if (!(value is string str))
		{
			return -1;
		}
		if (!DateTime.TryParse(str, out var temp))
		{
			return -1;
		}
		return _group.WriteTime(_plcAddress, temp);
	}

	public override string ToString()
	{
		throw new NotImplementedException();
	}
}
