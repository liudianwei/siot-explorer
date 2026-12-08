using System;

namespace DataService;

public sealed class DoubleTag : ITag
{
	public DoubleTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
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
		value.Double = _group.ReadDouble(_plcAddress, source).Value;
		return value;
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteDouble(_plcAddress, value.Double);
	}

	public override int Write(object value)
	{
		double temp = _value.Double;
		if (!(value is string str))
		{
			temp = Convert.ToDouble(value);
		}
		else if (!double.TryParse(str, out temp))
		{
			return -1;
		}
		temp /= _vzoom;
		return _group.WriteDouble(_plcAddress, temp);
	}

	public override string ToString()
	{
		throw new NotImplementedException();
	}
}
