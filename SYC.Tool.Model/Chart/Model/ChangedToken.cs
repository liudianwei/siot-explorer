using System;
using System.Diagnostics;

namespace Chart.Model;

[DebuggerDisplay("Path:{string.Join(\".\",Path)} NewValue:{NewValue}")]
public struct ChangedToken : IChangedToken, IEquatable<IChangedToken>
{
	public static readonly string[] EmptyPath = new string[0];

	private readonly Lazy<string> joinPath;

	public bool IsEmpty
	{
		get
		{
			if (Path == null)
			{
				return Context == null;
			}
			return false;
		}
	}

	public string[] Path { get; set; }

	public string[] SourcePath { get; set; }

	public object NewValue { get; }

	public IPropertyChangedContext Context { get; }

	public bool Throw { get; set; }

	public ChangedToken(string[] path, string[] sourcePath, object newValue, IPropertyChangedContext context)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		Throw = false;
		Path = path;
		NewValue = newValue;
		SourcePath = sourcePath;
		joinPath = new Lazy<string>(() => (path != null) ? string.Join(string.Empty, path) : null);
		Context = context;
	}

	public override int GetHashCode()
	{
		return joinPath.Value?.GetHashCode() ?? (-1);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as IChangedToken);
	}

	public bool Equals(IChangedToken other)
	{
		if (other == null)
		{
			return false;
		}
		return GetHashCode() == other.GetHashCode();
	}
}
