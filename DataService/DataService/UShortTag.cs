using System;

namespace DataService;

public sealed class UShortTag : ITag
{
	public UShortTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		ItemData<ushort> _newvalue = _group.ReadUInt16(_plcAddress, source);
		if (_newvalue.Value != _value.UInt16)
		{
			Storage value = Storage.Empty;
			value.UInt16 = _newvalue.Value;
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
		value.UInt16 = _group.ReadUInt16(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteUInt16(_plcAddress, value.UInt16);
	}

	public override int Write(object value)
	{
		ushort temp = _value.UInt16;
		if (!(value is string str))
		{
			temp = Convert.ToUInt16(value);
		}
		else if (!ushort.TryParse(str, out temp))
		{
			return -1;
		}
		int newtemp = (int)((double)(int)temp / _vzoom);
		if (Math.Abs(newtemp) <= 65535)
		{
			temp = (ushort)((double)(int)temp / _vzoom);
		}
		else if (newtemp > 65535)
		{
			temp = ushort.MaxValue;
		}
		else if (newtemp < 0)
		{
			temp = 0;
		}
		return _group.WriteUInt16(_plcAddress, temp);
	}

	public override string ToString()
	{
		return _value.UInt16.ToString();
	}
}
