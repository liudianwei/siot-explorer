using System;
using System.Linq;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class RedirectAttribute : Attribute
{
	public string[] Path { get; }

	public bool Override { get; }

	public RedirectAttribute(params string[] path)
		: this(@override: false, path)
	{
	}

	public RedirectAttribute(bool @override, params string[] path)
	{
		Path = path;
		Override = @override;
	}

	public RedirectAttribute(string path, char spliter, bool @override)
		: this(@override, path.Split(spliter))
	{
	}

	public string[] GetPath(string[] sourcePath)
	{
		if (Override)
		{
			return Path;
		}
		if (sourcePath != null)
		{
			return sourcePath.Concat(Path).ToArray();
		}
		return Path;
	}
}
