namespace DataService;

public struct SubCondition(SubAlarmType type, float threshold = 0f, Severity severity = Severity.Normal, string message = "", bool enabled = true)
{
	public bool IsEnabled = enabled;

	public SubAlarmType SubAlarmType = type;

	public Severity Severity = severity;

	public float Threshold = threshold;

	public string Message = message;

	public static readonly SubCondition Empty = new SubCondition(SubAlarmType.None, 0f, Severity.Normal, "正常", enabled: false);
}
