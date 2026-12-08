using System;

namespace Chart.Pip;

public interface ILifeEntity
{
	Action Init { get; }

	Action Disposable { get; }
}
