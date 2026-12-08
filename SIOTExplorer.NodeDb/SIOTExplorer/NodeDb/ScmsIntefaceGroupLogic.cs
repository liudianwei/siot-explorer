using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using Newtonsoft.Json;
using SYC.DBConnectionHelper;

namespace SIOTExplorer.NodeDb;

public class ScmsIntefaceGroupLogic : LogicBaseNodeLogic<ScmsIntefaceGroup, Guid>
{
	protected override Expression<Func<ScmsIntefaceGroup, Guid>> IdSelector => (ScmsIntefaceGroup e) => e.Id;

	protected override Func<ScmsIntefaceGroup, object> OrderBySelector => (ScmsIntefaceGroup e) => e.InsertTime;

	public ScmsIntefaceGroupLogic(Guid siotId)
		: base(siotId)
	{
	}

	public override bool IsUnique(ScmsIntefaceGroup entity, DbContext dbContext = null)
	{
		return FirstOrDefault((ScmsIntefaceGroup e) => e.Id != entity.Id && e.Name.Trim() == entity.Name.Trim(), simple: true, dbContext) == null;
	}

	public override void Save(IEnumerable<ScmsIntefaceGroup> entities, DbContext dbContext = null)
	{
		if (entities == null)
		{
			return;
		}
		foreach (ScmsIntefaceGroup item in entities)
		{
			if (item.IsMQTT)
			{
				if (item.MqttConfigurationObj != null)
				{
					item.Configuration = JsonConvert.SerializeObject(item.MqttConfigurationObj);
				}
			}
			else if (item.HttpConfigurationObj != null)
			{
				item.Configuration = JsonConvert.SerializeObject(item.HttpConfigurationObj);
			}
		}
		base.Save(entities, dbContext);
	}

	public override void Delete(IEnumerable<ScmsIntefaceGroup> entities, DbContext dbContext = null)
	{
		using (new SQLiteConnectionEx(ref dbContext, DbContext))
		{
			Guid[] groupIds = entities.Select((ScmsIntefaceGroup e) => e.Id).ToArray();
			BusinessSession.ScmsIntefaceHttpLogic.Delete(BusinessSession.ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => groupIds.Contains(e.GroupId), simple: true, dbContext), dbContext);
			base.Delete(entities, dbContext);
		}
	}

	public override void PostProcessing(IEnumerable<ScmsIntefaceGroup> entities)
	{
		foreach (ScmsIntefaceGroup item in entities)
		{
			if (item.IsMQTT)
			{
				try
				{
					item.MqttConfigurationObj = JsonConvert.DeserializeObject<IntefaceGroupMQTTConfiguration>(item.Configuration);
				}
				catch
				{
					item.MqttConfigurationObj = new IntefaceGroupMQTTConfiguration();
				}
			}
			else
			{
				try
				{
					item.HttpConfigurationObj = JsonConvert.DeserializeObject<IntefaceGroupHttpConfiguration>(item.Configuration);
				}
				catch
				{
					item.HttpConfigurationObj = new IntefaceGroupHttpConfiguration();
				}
			}
		}
	}
}
