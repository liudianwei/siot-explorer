using System;

namespace SCMSExplorerData;

[Serializable]
public class EventScriptItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public string EventType { get; set; }

	public int NO { get; set; }

	public string ScriptName { get; set; }

	public int Period { get; set; } = 100;

	public string Script { get; set; }
}
