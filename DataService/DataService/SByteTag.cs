using System;

namespace DataService;

public sealed class SByteTag : ITag
{
	public SByteTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		throw new NotImplementedException();
	}

	public override Storage Read(DataSource source = DataSource.Cache)
	{
		Storage value = Storage.Empty;
		value.SByte = _group.ReadSByte(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteSByte(_plcAddress, value.SByte);
	}

	public override int Write(object value)
	{
		sbyte temp = _value.SByte;
		if (!(value is string str))
		{
			temp = Convert.ToSByte(value);
		}
		else if (!sbyte.TryParse(str, out temp))
		{
			return -1;
		}
		int newtemp = (int)((double)temp / _vzoom);
		if (Math.Abs(newtemp) <= 127)
		{
			temp = (sbyte)((double)temp / _vzoom);
		}
		else if (newtemp > 127)
		{
			temp = sbyte.MaxValue;
		}
		else if (newtemp < -128)
		{
			temp = sbyte.MinValue;
		}
		return _group.WriteSByte(_plcAddress, temp);
	}

	public override string ToString()
	{
		return Value.SByte.ToString();
	}
}
