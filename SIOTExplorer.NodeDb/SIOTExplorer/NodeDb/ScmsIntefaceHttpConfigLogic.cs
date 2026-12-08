using System;
using System.Data.Entity;
using System.Linq.Expressions;

namespace SIOTExplorer.NodeDb;

public class ScmsIntefaceHttpConfigLogic : LogicBaseNodeLogic<ScmsIntefaceHttpConfig, Guid>
{
	protected override string[] KeepSpace => new string[1] { "Value" };

	protected override Expression<Func<ScmsIntefaceHttpConfig, Guid>> IdSelector => (ScmsIntefaceHttpConfig e) => e.Id;

	public ScmsIntefaceHttpConfigLogic(Guid siotId)
		: base(siotId)
	{
	}

	public override bool IsUnique(ScmsIntefaceHttpConfig entity, DbContext dbContext = null)
	{
		return FirstOrDefault((ScmsIntefaceHttpConfig e) => e.Id != entity.Id && e.IntefaceId == entity.IntefaceId && e.Key.Trim() == entity.Key.Trim() && e.Type == entity.Type, simple: true, dbContext) == null;
	}
}
