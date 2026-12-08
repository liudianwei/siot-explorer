using System.Collections.Generic;

namespace SIOTExplorer.NodeDb;

public class NodeTypes
{
	public const string String = "string";

	public const string Integer = "integer";

	public const string Boolean = "boolean";

	public const string Object = "object";

	public const string Array = "array";

	public static readonly List<string> AllNodeTypes = new List<string> { "array", "object", "string", "integer", "boolean" };
}
