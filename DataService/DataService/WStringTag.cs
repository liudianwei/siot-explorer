using System;

namespace DataService;

public sealed class WStringTag : ITag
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

	public WStringTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<string> _newvalue = _group.ReadWString(_plcAddress, source);
		if (_newvalue.Value != _str)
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
				_str = _newvalue.Value;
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
		Storage empty = Storage.Empty;
		ItemData<string> result = _group.ReadWString(_plcAddress, source);
		if (result.Quality == QUALITIES.QUALITY_GOOD)
		{
			_str = result.Value;
		}
		return empty;
	}

	public override int Write(object value)
	{
		if (value == null)
		{
			return -1;
		}
		string str = ((value is string) ? ((string)value) : value.ToString());
		_timeStamp = DateTime.Now;
		return _group.WriteWString(_plcAddress, str);
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteWString(_plcAddress, _recvstr);
	}

	public override string ToString()
	{
		throw new NotImplementedException();
	}
}
