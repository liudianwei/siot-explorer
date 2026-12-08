using System;

namespace Chart.Model;

public interface IChangedToken : IEquatable<IChangedToken>
{
	bool IsEmpty { get; }

	string[] Path { get; set; }

	string[] SourcePath { get; set; }

	object NewValue { get; }

	bool Throw { get; set; }

	IPropertyChangedContext Context { get; }
}
