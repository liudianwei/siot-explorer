using System;
using System.Linq.Expressions;

namespace SIOTExplorer.NodeDb;

public class ScmsIntefaceTagLogic : LogicBaseNodeLogic<ScmsIntefaceTag, Guid>
{
	protected override Expression<Func<ScmsIntefaceTag, Guid>> IdSelector => (ScmsIntefaceTag e) => e.Id;

	public ScmsIntefaceTagLogic(Guid siotId)
		: base(siotId)
	{
	}
}
