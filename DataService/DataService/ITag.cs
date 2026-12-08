using System;

namespace DataService;

public abstract class ITag : IComparable<ITag>
{
	protected Guid _id;

	protected bool _active = true;

	protected QUALITIES _quality;

	protected Storage _value;

	protected DateTime _timeStamp = DateTime.MinValue;

	protected DeviceAddress _plcAddress;

	protected IGroup _group;

	protected string _plcaddress;

	protected string _name;

	protected double _vzoom;

	protected bool _isprocessdata;

	public ValueChangingEventHandler<Storage> ValueChanging;

	public ValueChangedEventHandler ValueChanged;

	public Guid ID => _id;

	public bool Active
	{
		get
		{
			return _active;
		}
		set
		{
			_group.SetActiveState(value, _id);
			_active = value;
		}
	}

	public QUALITIES Quality => _quality;

	public Storage Value => _value;

	public DateTime TimeStamp => _timeStamp;

	public DeviceAddress Address
	{
		get
		{
			return _plcAddress;
		}
		set
		{
			_plcAddress = value;
		}
	}

	public IGroup Parent => _group;

	public string PLCAddress => _plcaddress;

	public string Name => _name;

	public double Vzoom => _vzoom;

	public bool IsProcessData => _isprocessdata;

	protected ITag(Guid id, DeviceAddress address, IGroup group, string plcaddress, string name, double vzoom, bool isprocessdata)
	{
		_id = id;
		_plcAddress = address;
		_group = group;
		_plcaddress = plcaddress;
		_name = name;
		_vzoom = vzoom;
		_isprocessdata = isprocessdata;
	}

	public void Update(Storage newvalue, DateTime timeStamp, QUALITIES quality)
	{
		if (_timeStamp > timeStamp)
		{
			return;
		}
		if (ValueChanging != null)
		{
			ValueChanging(this, new ValueChangingEventArgs<Storage>(quality, _value, newvalue, _timeStamp, timeStamp));
		}
		_timeStamp = timeStamp;
		_quality = quality;
		if (quality == QUALITIES.QUALITY_GOOD)
		{
			_value = newvalue;
			if (ValueChanged != null)
			{
				ValueChanged(this, new ValueChangedEventArgs(_value));
			}
		}
	}

	public abstract bool Refresh(DataSource source = DataSource.Device);

	public abstract Storage Read(DataSource source = DataSource.Cache);

	protected abstract int InnerWrite(Storage value);

	public abstract int Write(object value);

	public int Write(Storage value, bool bForce)
	{
		return InnerWrite(value);
	}

	public bool DeviceStatError()
	{
		return _group.DeviceStatError();
	}

	public override int GetHashCode()
	{
		return _id.GetHashCode();
	}

	public int CompareTo(ITag other)
	{
		return _plcAddress.CompareTo(other._plcAddress);
	}
}
