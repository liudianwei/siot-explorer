using System;

namespace DataService;

public sealed class ByteTag : ITag
{
	public ByteTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<byte> _newvalue = _group.ReadByte(_plcAddress, source);
		if (_newvalue.Value != _value.Byte)
		{
			Storage value = Storage.Empty;
			value.Byte = _newvalue.Value;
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
		value.Byte = _group.ReadByte(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteByte(_plcAddress, value.Byte);
	}

	public override int Write(object value)
	{
		byte temp = _value.Byte;
		if (!(value is string str))
		{
			temp = Convert.ToByte(value);
		}
		else if (!byte.TryParse(str, out temp))
		{
			return -1;
		}
		int newtemp = (int)((double)(int)temp / _vzoom);
		if (Math.Abs(newtemp) <= 255)
		{
			temp = (byte)((double)(int)temp / _vzoom);
		}
		else if (newtemp > 255)
		{
			temp = byte.MaxValue;
		}
		else if (newtemp < 0)
		{
			temp = 0;
		}
		return _group.WriteByte(_plcAddress, temp);
	}

	public override string ToString()
	{
		return _value.Byte.ToString();
	}
}
