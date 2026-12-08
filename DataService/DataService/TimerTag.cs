using System;

namespace DataService;

public sealed class TimerTag : ITag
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

	public TimerTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<uint> _newvalue = _group.ReadUInt32(_plcAddress, source);
		if (_newvalue.Value != _value.UInt32)
		{
			Storage value = Storage.Empty;
			value.UInt32 = _newvalue.Value;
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
		value.UInt32 = _group.ReadUInt32(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteUInt32(_plcAddress, value.UInt32);
	}

	public override int Write(object value)
	{
		uint temp = _value.UInt32;
		if (!(value is string str))
		{
			temp = Convert.ToUInt32(value);
		}
		else if (!uint.TryParse(str, out temp))
		{
			return -1;
		}
		long newtemp = (long)((double)temp / _vzoom);
		if (Math.Abs(newtemp) <= uint.MaxValue)
		{
			temp = (uint)((double)temp / _vzoom);
		}
		else if (newtemp > uint.MaxValue)
		{
			temp = uint.MaxValue;
		}
		else if (newtemp < 0)
		{
			temp = 0u;
		}
		return _group.WriteUInt32(_plcAddress, temp);
	}

	public override string ToString()
	{
		throw new NotImplementedException();
	}
}
