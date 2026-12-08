using System;

namespace Chart.Pip;

public class LifeEntity : ILifeEntity
{
	public Action Init { get; set; }

	public Action Disposable { get; set; }
}
