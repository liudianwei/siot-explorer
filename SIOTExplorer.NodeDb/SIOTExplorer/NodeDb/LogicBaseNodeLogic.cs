using System;
using System.Data.Entity;
using SYC.Common;
using SYC.DBConnectionHelper;

namespace SIOTExplorer.NodeDb;

public abstract class LogicBaseNodeLogic<T, TID> : LogicBase<T, TID> where T : EntityBase, new()
{
	public Guid SiotId { get; }

	public BusinessSession BusinessSession => BusinessSession.Instance(SiotId);

	public override DbContext DbContext => new NodeDbContext(SiotId);

	public LogicBaseNodeLogic(Guid siotId)
	{
		SiotId = siotId;
	}
}
