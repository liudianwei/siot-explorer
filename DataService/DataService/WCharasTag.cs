using System;

namespace DataService;

public sealed class WCharasTag : ITag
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

	public WCharasTag(Guid id, DeviceAddress addr, IGroup group, string plcaddress, string name = "", double vzoom = 1.0, bool isprocessdata = false)
		: base(id, addr, group, plcaddress, name, vzoom, isprocessdata)
	{
	}

	public override bool Refresh(DataSource source = DataSource.Device)
	{
		throw new NotImplementedException();
	}

	public override Storage Read(DataSource source = DataSource.Cache)
	{
		Storage empty = Storage.Empty;
		ItemData<string> result = _group.ReadWCharas(_plcAddress, source);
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
		return _group.WriteWCharas(_plcAddress, str);
	}

	protected override int InnerWrite(Storage value)
	{
		return _group.WriteWCharas(_plcAddress, _recvstr);
	}

	public override string ToString()
	{
		throw new NotImplementedException();
	}
}
