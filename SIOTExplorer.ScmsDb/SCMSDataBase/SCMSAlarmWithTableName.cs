using System;

namespace SCMSDataBase;

public class SCMSAlarmWithTableName
{
	public long ID { get; set; }

	public string AlarmTagName { get; set; }

	public string AlarmTagAddress { get; set; }

	public string AlarmType { get; set; }

	public string AlarmGroup { get; set; }

	public string AlarmMsg { get; set; }

	public string AlarmValue { get; set; }

	public string AlarmLevel { get; set; }

	public DateTime AlarmTime { get; set; }

	public DateTime? RecoverTime { get; set; }

	public DateTime? AckTime { get; set; }

	public string OperatorName { get; set; }

	public sbyte AlarmState { get; set; }

	public sbyte AckState { get; set; }

	public string AlarmDevice { get; set; }

	public string TableName { get; set; }
}
