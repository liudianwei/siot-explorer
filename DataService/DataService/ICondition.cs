using System;
using System.Collections.Generic;

namespace DataService;

public abstract class ICondition : IEvent, IDisposable, IComparable<ICondition>, IEquatable<ICondition>
{
	public const string ALARMSTOP = "Alarm Clear";

	protected bool _enable;

	protected bool _ack;

	protected bool _active;

	protected int _id;

	protected DateTime _timeStamp;

	protected SubAlarmType _tempType;

	protected SubCondition[] _subConditions;

	protected ConditionType _conditionType;

	protected DateTime _lastAckTime;

	protected DateTime _condLastActive;

	protected DateTime _lastInactive;

	protected AlarmItem _current;

	protected SubAlarmType _activeSub;

	protected float _para;

	protected float _deadBand;

	protected int _delay;

	protected string _comment;

	protected string _source;

	public AlarmEventHandler AlarmActive;

	public EventHandler AlarmAck;

	public int ID
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return _enable;
		}
		set
		{
			_enable = value;
		}
	}

	public bool IsActived
	{
		get
		{
			return _active;
		}
		set
		{
			_active = value;
		}
	}

	public bool IsAcked
	{
		get
		{
			return _ack;
		}
		set
		{
			_ack = value;
			if (!_ack)
			{
				return;
			}
			_tempType = SubAlarmType.None;
			_lastAckTime = DateTime.Now;
			if (_ack && AlarmAck != null)
			{
				Delegate[] invocationList = AlarmAck.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					((EventHandler)invocationList[i]).BeginInvoke(this, EventArgs.Empty, null, null);
				}
			}
		}
	}

	public abstract AlarmType AlarmType { get; }

	public EventType EventType => EventType.ConditionEvent;

	public ConditionType ConditionType
	{
		get
		{
			return _conditionType;
		}
		set
		{
			_conditionType = value;
		}
	}

	public DateTime LastAckTime
	{
		get
		{
			return _lastAckTime;
		}
		set
		{
			_lastAckTime = value;
		}
	}

	public DateTime SubCondLastActive => _current.StartTime;

	public DateTime LastActive
	{
		get
		{
			return _condLastActive;
		}
		set
		{
			_condLastActive = value;
		}
	}

	public DateTime LastInactive
	{
		get
		{
			return _lastInactive;
		}
		set
		{
			_lastInactive = value;
		}
	}

	public SubAlarmType ActiveSubCondition
	{
		get
		{
			return _activeSub;
		}
		protected set
		{
			_activeSub = value;
		}
	}

	public Severity Severity => _current.Severity;

	public string Message => _current.AlarmText;

	public abstract string Value { get; }

	public float Para
	{
		get
		{
			return _para;
		}
		set
		{
			_para = value;
		}
	}

	public float DeadBand
	{
		get
		{
			return _deadBand;
		}
		set
		{
			_deadBand = value;
		}
	}

	public int Delay
	{
		get
		{
			return _delay;
		}
		set
		{
			_delay = value;
		}
	}

	public string Comment
	{
		get
		{
			return _comment;
		}
		set
		{
			_comment = value;
		}
	}

	public string Source => _source;

	public IList<SubCondition> SubConditions => _subConditions;

	protected ICondition(int id, ConditionType conditionType, string source, string comment, float para, float deadBand, int delay)
	{
		_id = id;
		_conditionType = conditionType;
		_para = para;
		_source = source;
		_comment = comment;
		_deadBand = deadBand;
		_delay = delay;
		_current = new AlarmItem();
	}

	public abstract bool AddSubCondition(SubCondition condition);

	public abstract bool RemoveSubCondition(SubCondition condition);

	protected abstract void OnActive(SubCondition condition, Storage value, DateTime timeStamp);

	protected abstract void OnInActive(Storage value);

	public int CompareTo(ICondition other)
	{
		int comp1 = ((int)Severity).CompareTo((int)other.Severity);
		if (comp1 != 0)
		{
			return -comp1;
		}
		return LastActive.CompareTo(other.LastActive);
	}

	public bool Equals(ICondition other)
	{
		if (other == null)
		{
			return false;
		}
		return _id == other._id;
	}

	public virtual void Dispose()
	{
		_current = null;
		AlarmAck = null;
		AlarmActive = null;
	}
}
