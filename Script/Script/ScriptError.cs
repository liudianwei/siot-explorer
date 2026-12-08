namespace Script;

public class ScriptError
{
	public int Column { get; set; }

	public string Description { get; set; }

	public int Line { get; set; }

	public int Number { get; set; }

	public string Source { get; set; }

	public string Text { get; set; }
}
